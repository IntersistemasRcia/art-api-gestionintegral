using api.Mapping;
using api.Middleware;
using ArtApiGestionIntegral.core.Contracts;
using ArtApiGestionIntegral.logic.Services.Email;
using ArtApiGestionIntegral.logic.Validation;
using ArtApiGestionIntegral.Swagger;
using core.Contracts;
using core.Features.Denuncias.Commands.Create;
using core.Features.Denuncias.Commands.Update;
using core.Models;
using core.Persistence;
using core.Services;
using FluentValidation;
using infrastructure.Services;
using MediatR;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using padron.Services;
using System.Text;
using WkHtmlToPdfDotNet;
using WkHtmlToPdfDotNet.Contracts;

var builder = WebApplication.CreateBuilder(args);

//Context
builder.Services.AddDbContext<APIArtDbContext>(x =>
{
    x.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});

//DataConnection
builder.Services.AddScoped<IDataConnection, DataConnection>();

//UoW
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

//JWT
builder.Services.AddHttpContextAccessor();
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(opt =>
{
    opt.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"])),
        ValidateIssuer = false,
        ValidateAudience = false,
        ValidateLifetime = true,
    };

    // Eventos para depurar problemas de autenticación
    opt.Events = new JwtBearerEvents
    {
        OnMessageReceived = context =>
        {
            var authHeader = context.Request.Headers["Authorization"].FirstOrDefault();
            Console.WriteLine($"Authorization Header: {authHeader ?? "NO HEADER"}");
            return Task.CompletedTask;
        },
        OnAuthenticationFailed = context =>
        {
            Console.WriteLine($"Authentication failed: {context.Exception.Message}");
            Console.WriteLine($"Exception: {context.Exception}");
            return Task.CompletedTask;
        },
        OnTokenValidated = context =>
        {
            Console.WriteLine($"Token validated for: {context.Principal?.Identity?.Name}");
            return Task.CompletedTask;
        },
        OnChallenge = context =>
        {
            Console.WriteLine($"OnChallenge: {context.Error}, {context.ErrorDescription}");
            return Task.CompletedTask;
        }
    };
});

//MediatR
foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
{
    builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblies(assembly));
}

//AutoMapper
builder.Services.AddAutoMapper(cfg => cfg.AddProfile<MappingProfile>());

builder.Services.AddControllers(options =>
{
    if (builder.Environment.IsDevelopment())
    {
        options.Filters.Add(new AllowAnonymousFilter());
    }
    //else
    //{
    //    options.Filters.Add(new AuthorizeFilter(JwtBearerDefaults.AuthenticationScheme));
    //}
}).AddNewtonsoftJson();
builder.Services.AddEndpointsApiExplorer();

//Swagger
//builder.Services.AddSwaggerGen();
// Leer la configuración de Swagger
var swaggerEnabled = builder.Configuration.GetValue<bool>("Swagger:Enabled");

//Swagger/OpenAPI con esquema JWT Bearer
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "ART API Gestion Integral",
        Version = "v1"
    });

    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Ingresa: Bearer {tu token JWT}"
    });

    options.OperationFilter<SecurityRequirementsOperationFilter>();
    options.DocumentFilter<SecurityRequirementsDocumentFilter>();
});

//builder.Services.AddSwaggerGen();

//CORS
builder.Services.AddCors(opt =>
{
    opt.AddPolicy("CorsRule", rule =>
    {
        rule.AllowAnyHeader().AllowAnyMethod().AllowAnyOrigin();
    });
});

//Cache
builder.Services.AddSingleton<ICacheService, CacheService>();

//Validators
var assemblies = new[]
{
    typeof(DenunciaCreateValidator).Assembly,
    typeof(DenunciaUpdateValidator).Assembly,
    // Agrega aquí otros assemblies si tienes más validadores en otros proyectos
};
builder.Services.AddValidatorsFromAssemblies(assemblies);
builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));

//Email
builder.Services.AddTransient<IEmailService, EmailService>();

//ARCA
Environment.SetEnvironmentVariable("ARCA_FOLDER", builder.Configuration.GetSection("ARCA_Config:ARCA_FOLDER").Value);
builder.Services.AddScoped<GetPersonaService>();

builder.Services.AddScoped<IUsuarioService, UsuarioService>();
builder.Services.AddSingleton<IConverter>(new SynchronizedConverter(new PdfTools()));
builder.Services.AddScoped<IWkHtmlToPdfService, WkHtmlToPdfService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (swaggerEnabled)
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "API ART V1");
        options.ConfigObject.AdditionalItems["persistAuthorization"] = true;
    });
}

app.UseMiddleware<ExceptionMiddleware>();

app.UseStaticFiles(); // Servir archivos de wwwroot

app.UseAuthentication();
app.UseAuthorization();

app.UseCors("CorsRule");

app.MapControllers();

// Ensure DB created and migrations
using var serviceScope = app.Services.GetRequiredService<IServiceScopeFactory>().CreateScope();
using var context = serviceScope.ServiceProvider.GetService<APIArtDbContext>();
{
    context!.Database.Migrate();
}

app.Run();
