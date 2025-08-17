using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Serilog;
using System.Text;
using webapi.Commons;
using webapi.Context;
using webapi.Jwt;
using webapi.Repository;
using webapi.Services;

var builder = WebApplication.CreateBuilder(args);

// configur log
//Logger
Log.Logger = new LoggerConfiguration().MinimumLevel.Information().WriteTo.Console().WriteTo.File("log/logger.txt", rollingInterval: RollingInterval.Day)
    .CreateLogger();

/*Log.Logger = (Serilog.ILogger)new LoggerConfiguration().MinimumLevel.Debug().WriteTo.Console();*/
builder.Host.UseSerilog();

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

//Create Database
builder.Services.AddDbContext<MyDbContext>(option =>
{
    option.UseSqlServer(builder.Configuration.GetConnectionString("DefaultSQLConnection")).UseLoggerFactory(LoggerFactory.Create(builder => builder.AddFilter((category, level) => false))); ;
});

//inject DI
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IUserService, UserService>();

builder.Services.AddScoped<IJwtUtils, JwtUtils>();

//cấu hình Cross Origin
builder.Services.AddCors(option =>
{
    option.AddPolicy(name: "MyAllowSpecificOrigins",
        policy =>
        {
            policy
            //.AllowAnyOrigin()
            .WithOrigins("https://localhost:3000")
            .AllowAnyMethod()
            .AllowAnyHeader();
        });
});

//setting Jwt
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters()
    {

        ValidateIssuer = false,
        ValidateAudience = false,
        ValidateLifetime = false,
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(
           Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]))
    };
});

//Add Automaper
/*builder.Services.AddAutoMapper(typeof(Program));*/
builder.Services.AddAutoMapper(typeof(ApplicationMapper).Assembly);

var app = builder.Build();


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors("MyAllowSpecificOrigins");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
