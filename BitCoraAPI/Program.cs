using AutoMapper;
using BitCoraAPI.Data;
using BitCoraAPI.Helpers;
using BitCoraAPI.Mappings;
using BitCoraAPI.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);


// ======================================
// DATABASE
// ======================================

builder.Services.AddDbContext<BibliotecaDbContext>(options =>
{
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"));
});


// ======================================
// JWT SETTINGS
// ======================================

builder.Services.Configure<JwtSettings>(
    builder.Configuration.GetSection("Jwt"));

var jwtSection =
    builder.Configuration.GetSection("Jwt");

var jwtKey = jwtSection["Key"];


// ======================================
// AUTHENTICATION JWT
// ======================================

builder.Services
    .AddAuthentication(
        JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters =
            new TokenValidationParameters
            {
                ValidateIssuer = true,

                ValidateAudience = true,

                ValidateLifetime = true,

                ValidateIssuerSigningKey = true,

                ValidIssuer =
                    jwtSection["Issuer"],

                ValidAudience =
                    jwtSection["Audience"],

                IssuerSigningKey =
                    new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(jwtKey!))
            };
    });


// ======================================
// AUTHORIZATION
// ======================================

builder.Services.AddAuthorization();


// ======================================
// AUTOMAPPER
// ======================================

builder.Services.AddAutoMapper(cfg =>
{
}, typeof(MappingProfile).Assembly);


// ======================================
// SERVICES
// ======================================

builder.Services.AddScoped<IJwtService, JwtService>();

builder.Services.AddScoped<IAuthService, AuthService>();

builder.Services.AddScoped<IUsuarioService, UsuarioService>();

builder.Services.AddScoped<IPrestamoService, PrestamoService>();

builder.Services.AddScoped<IMultaService, MultaService>();

builder.Services.AddScoped<IResenaService, ResenaService>();

builder.Services.AddScoped<IDashboardService, DashboardService>();

/*
builder.Services.AddScoped<ILibroService, LibroService>();

builder.Services.AddScoped<IUsuarioService, UsuarioService>();

builder.Services.AddScoped<IPrestamoService, PrestamoService>();

builder.Services.AddScoped<IMultaService, MultaService>();

builder.Services.AddScoped<IResenaService, ResenaService>();

builder.Services.AddScoped<IDashboardService, DashboardService>();
*/

builder.Services.AddHttpContextAccessor();

builder.Services.AddScoped<
ILibroService,
LibroService>();
// ======================================
// CORS
// ======================================

builder.Services.AddCors(options =>
{
    options.AddPolicy(
        "AngularPolicy",
        policy =>
        {
            policy
                .WithOrigins(
                    "http://localhost:4200")
                .AllowAnyHeader()
                .AllowAnyMethod();
        });
});


// ======================================
// CONTROLLERS
// ======================================

builder.Services.AddControllers();


// ======================================
// SWAGGER
// ======================================

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen();




// ======================================
// BUILD
// ======================================

var app = builder.Build();


// ======================================
// SWAGGER
// ======================================

app.UseSwagger();

app.UseSwaggerUI();


// ======================================
// STATIC FILES
// ======================================

app.UseStaticFiles();


// ======================================
// HTTPS
// ======================================

app.UseHttpsRedirection();


// ======================================
// CORS
// ======================================

app.UseCors("AngularPolicy");


// ======================================
// AUTH
// ======================================

app.UseAuthentication();

app.UseAuthorization();


// ======================================
// CONTROLLERS
// ======================================

app.MapControllers();


// ======================================
// RUN
// ======================================

app.Run();