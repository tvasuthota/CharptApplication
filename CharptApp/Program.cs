using CharptApp;
using CharptApp.Infra;
using SqlBulkHelpers;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngularDev",
        builder =>
        {
            builder.WithOrigins("http://localhost:4200")
                   .AllowAnyHeader()
                   .AllowAnyMethod();
        });
});
var configuration = new ConfigurationBuilder()
    .AddJsonFile($"appsettings.json")
     .AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", true, true)
    .Build();
AppSetting config = configuration.GetSection("AppSettings").Get<AppSetting>();
builder.Services.Configure<AppSetting>(configuration.GetSection("AppSettings"));
builder.Services.AddSingleton((s) =>
{
    return config;
});
builder.Services.AddScoped<ISqlBulkHelpersConnectionProvider>((s) =>
{
    AppSetting appSetting = s.GetRequiredService<AppSetting>();
    return new SqlBulkHelpersConnectionProvider(appSetting.ConnectionString);
});
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.SaveToken = true;
    options.RequireHttpsMetadata = false;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = false,
        ValidateAudience = false,
        ValidateIssuerSigningKey = true,
        ValidateLifetime = true,
        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes("this is my custom Secret key for authentication"))
    };
});

builder.Services.AddScoped<DBHelper>();
builder.Services.AddTransient<IAdminRepository, AdminRepository>();
builder.Services.AddTransient<IAdminServices, AdminServices>();
builder.Services.AddTransient<JWTService>();
builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("AllowAngularDev");
app.UseAuthentication(); 
app.UseAuthorization();
app.UseCustomMiddleware();
app.MapControllers();

app.Run();
