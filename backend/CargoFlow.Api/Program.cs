using CargoFlow.Api.Common;
using CargoFlow.Api.Common.Auth;
using CargoFlow.Api.Common.Tenancy;
using CargoFlow.Api.Features.Auth.Login;
using CargoFlow.Api.Features.Auth.Logout;
using CargoFlow.Api.Features.Auth.LogoutAll;
using CargoFlow.Api.Features.Auth.Refresh;
using CargoFlow.Api.Features.Auth.ChangePassword;
using CargoFlow.Api.Features.Platform.Tenants.CreateTenant;
using CargoFlow.Api.Features.Platform.Tenants.ChangeTenantStatus;
using CargoFlow.Api.Features.Platform.Tenants.ListTenants;
using CargoFlow.Api.Features.Users.CreateUser;
using CargoFlow.Api.Features.Users.ListUsers;
using CargoFlow.Api.Features.Warehouses.CreateWarehouse;
using CargoFlow.Api.Features.Warehouses.ListWarehouses;
using CargoFlow.Api.Persistence.Data;
using CargoFlow.Api.Persistence.Entities;
using CargoFlow.Api.Persistence.Seeding;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using System.Text;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddControllers()
    .AddJsonOptions(options =>
        options.JsonSerializerOptions.Converters.Add(
            new JsonStringEnumConverter()));

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ITenantContext, TenantContext>();

builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddSingleton<IPasswordHasher<User>, PasswordHasher<User>>();

builder.Services.AddOptions<JwtOptions>()
    .BindConfiguration(JwtOptions.SectionName)
    .ValidateDataAnnotations()
    .ValidateOnStart();

builder.Services.AddSingleton<TokenService>();
builder.Services.AddScoped<LoginHandler>();
builder.Services.AddScoped<CreateTenantHandler>();
builder.Services.AddScoped<ListTenantsHandler>();
builder.Services.AddScoped<ChangeTenantStatusHandler>();
builder.Services.AddScoped<RefreshHandler>();
builder.Services.AddScoped<LogoutHandler>();
builder.Services.AddScoped<LogoutAllHandler>();
builder.Services.AddScoped<CreateWarehouseHandler>();
builder.Services.AddScoped<ListWarehousesHandler>();
builder.Services.AddScoped<CreateUserHandler>();
builder.Services.AddScoped<ListUsersHandler>();
builder.Services.AddScoped<ChangePasswordHandler>();
builder.Services.AddSingleton<RefreshTokenCookie>();
builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options => options.MapInboundClaims = false);

builder.Services
    .AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
    .Configure<IOptions<JwtOptions>>((bearer, jwtOptions) =>
    {
        var jwt = jwtOptions.Value;

        bearer.TokenValidationParameters = new TokenValidationParameters
        {
            ValidIssuer = jwt.Issuer,
            ValidAudience = jwt.Audience,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwt.SigningKey)),
            NameClaimType = "sub",
            RoleClaimType = "role",
            ClockSkew = TimeSpan.FromSeconds(30)
        };
    });

builder.Services.AddAuthorizationBuilder()
    .AddPolicy(Policies.PlatformAdmin, policy =>
        policy.RequireClaim("account_type", nameof(AccountType.PlatformAdmin)));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT"
    });

    options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("Bearer", document)] = []
    });
});

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options => options.EnablePersistAuthorization());
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

await app.SeedPlatformAdminAsync();
app.Run();
