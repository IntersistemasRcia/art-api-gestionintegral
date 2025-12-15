using APIArt.core.Contracts;
using APIArt.core.Models;
using APIArt.logic.Persistence;
using APIArt.logic.Services;
using APIArt.Mapping;
using APIArt.Middleware;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using System.Reflection;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

//Context
builder.Services.AddDbContext<APIArtDbContext>(x =>
{
    x.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});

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
