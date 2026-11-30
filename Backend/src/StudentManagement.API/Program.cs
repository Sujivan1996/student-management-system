using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using StudentManagement.API.Authentication;
using StudentManagement.BLL.Authentication;
using StudentManagement.DAL.Authentication;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

var jwtOptions = builder.Configuration.GetSection(JwtOptions.SectionName).Get<JwtOptions>()
    ?? throw new InvalidOperationException("Authentication:Jwt configuration is required.");
jwtOptions.EnsureValid();

var configuredUsers = builder.Configuration.GetSection("Authentication:Users").Get<List<ConfiguredUser>>()
    ?? throw new InvalidOperationException("Authentication:Users configuration is required.");

if (configuredUsers.Count == 0)
{
    throw new InvalidOperationException("At least one Authentication:Users account must be configured.");
}

var userStoreOptions = builder.Configuration.GetSection(UserStoreOptions.SectionName).Get<UserStoreOptions>()
    ?? throw new InvalidOperationException("Authentication:UserStore configuration is required.");
userStoreOptions.EnsureValid();
var userStorePath = Path.GetFullPath(userStoreOptions.Path, builder.Environment.ContentRootPath);

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddSingleton(jwtOptions);
builder.Services.AddSingleton<IUserAccountRepository>(new FileUserAccountRepository(userStorePath));
builder.Services.AddSingleton<IUserAuthenticationService>(
    serviceProvider => new ConfigurationUserAuthenticationService(
        configuredUsers,
        serviceProvider.GetRequiredService<IUserAccountRepository>()));
builder.Services.AddSingleton<IJwtTokenIssuer, JwtTokenIssuer>();
builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwtOptions.Issuer,
            ValidateAudience = true,
            ValidAudience = jwtOptions.Audience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.SigningKey)),
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromMinutes(1),
            NameClaimType = System.Security.Claims.ClaimTypes.Name,
            RoleClaimType = System.Security.Claims.ClaimTypes.Role,
        };
    });
builder.Services.AddAuthorization();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
