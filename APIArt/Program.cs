using APIArt.core.Contracts;
using APIArt.core.Models;
using APIArt.logic.Features.Denuncias.Commands.Create;
using APIArt.logic.Persistence;
using APIArt.logic.Services;
using APIArt.Mapping;
using APIArt.Middleware;
using ArtApiGestionIntegral.core.Contracts;
using ArtApiGestionIntegral.logic.Features.Denuncias.Commands.Update;
using ArtApiGestionIntegral.logic.Services.Email;
using ArtApiGestionIntegral.logic.Validation;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using padron.Services;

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

//Autenticación por JWT
//builder.Services.AddHttpContextAccessor()
//    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(opt =>
//    {
//        opt.TokenValidationParameters = new TokenValidationParameters
//        {
//            ValidateIssuerSigningKey = true,
//            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"])),
//            ValidateLifetime = true,
//        };
//    });

//MediatR
foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
{
    builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblies(assembly));
}

//AutoMapper
builder.Services.AddAutoMapper(cfg => cfg.AddProfile<MappingProfile>());

builder.Services.AddControllers().AddNewtonsoftJson(); ;
builder.Services.AddEndpointsApiExplorer();

//Swagger
//builder.Services.AddSwaggerGen();
// Leer la configuración de Swagger
var swaggerEnabled = builder.Configuration.GetValue<bool>("Swagger:Enabled");

builder.Services.AddSwaggerGen();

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

//HttpContext accesible por fuera de los controllers
//builder.Services.AddHttpContextAccessor();

//ARCA
Environment.SetEnvironmentVariable("ARCA_FOLDER", builder.Configuration.GetSection("ARCA_Config:ARCA_FOLDER").Value);
builder.Services.AddSingleton<GetPersonaService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (swaggerEnabled)
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "API ART V1");
    });
}

app.UseMiddleware<ExceptionMiddleware>();
app.UseStatusCodePagesWithReExecute("/errors", "?code={0}");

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
