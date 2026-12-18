using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using TaskHub.Application.Common.Mappings;
using TaskHub.Application.Interfaces;
using TaskHub.Application.Services.TaskService;
using TaskHub.Application.Services.TaskService.Command.CompleteTask;
using TaskHub.Application.Services.TaskService.Command.CreateTask;
using TaskHub.Application.Services.TaskService.Command.UpdateTask;
using TaskHub.Application.Services.TaskService.Query.GetAllByUserIdAndState;
using TaskHub.Application.Services.TaskService.Query.GetAllTasks;
using TaskHub.Application.Services.TaskService.Query.GetTask;
using TaskHub.Application.Services.UserService.Auth.Command.ResendCode;
using TaskHub.Application.Services.UserService.Auth.Command.SignIn;
using TaskHub.Application.Services.UserService.Auth.Command.SignUp;
using TaskHub.Core.Model;
using TaskHub.Infrastructure.Data;
using TaskHub.Infrastructure.Data.Repository;
using TaskHub.Infrastructure.Services.Auth;
using TaskHub.MVC.HttpCookieService;
using TaskHub.MVC.Middleware;

// Look for a local .env in the working directory or the solution parent.
var envPath = new[] { Path.Combine(Directory.GetCurrentDirectory(), ".env"),
    Path.Combine(Directory.GetCurrentDirectory(), "..", ".env") }.FirstOrDefault(File.Exists);
if (envPath != null) TaskHub.MVC.Services.LocalEnv.Load(envPath);
var builder = WebApplication.CreateBuilder(args);


builder.Configuration.AddEnvironmentVariables();


// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<TaskHubContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string not found")));

builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<IRefreshTokenService, RefreshTokenService>();
builder.Services.AddScoped<IJwtService, JwtService>();
builder.Services.AddTransient<ITaskRepository, TaskRepository>();
builder.Services.AddTransient<IUserRepository, UserRepository>();
builder.Services.AddScoped<IPasswordHasher, PasswordHasher>();
builder.Services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
builder.Services.AddHttpClient<IEmailService, EmailService>(client =>
{
    client.Timeout = TimeSpan.FromSeconds(10);
});
builder.Services.AddScoped<IEmailVerificationRepository, EmailVerificationRepository>();

builder.Services.AddHttpClient();

builder.Services.AddTransient<CookieService>();
builder.Services.AddScoped<IValidator<SignUpCommand>, SignUpValidator>();
builder.Services.AddScoped<IValidator<SignInCommand>, SignInValidator>();
builder.Services.AddScoped<IValidator<CreateTaskCommand>, CreateTaskValidator>();
builder.Services.AddScoped<IValidator<UpdateTaskCommand>, UpdateTaskValidator>();
builder.Services.AddSingleton<PriorityService>();
builder.Services.AddSingleton<FirstTwoOptimizer>();
builder.Services.AddSingleton<TaskQueueService>();
builder.Services.AddSingleton<TaskStatisticsService>();



builder.Services.AddAutoMapper(cfg => { var key = builder.Configuration["AutoMapper:LicenseKey"]; if (!string.IsNullOrWhiteSpace(key)) cfg.LicenseKey = key; }, typeof(UserProfile), typeof(TaskProfile));

builder.Services.Configure<PBKDF2Section>(builder.Configuration.GetSection("PBKDF2"));


builder.Services.AddMediatR(cfg => { cfg.RegisterServicesFromAssemblyContaining<CreateTaskCommand>(); var key = builder.Configuration["MediatR:LicenseKey"]; if (!string.IsNullOrWhiteSpace(key)) cfg.LicenseKey = key; });

var jwtKey = builder.Configuration["JWT:Secret"] ?? throw new InvalidOperationException("Configure JWT:Secret.");
if (Encoding.UTF8.GetByteCount(jwtKey) < 32 || jwtKey.StartsWith("REPLACE_WITH_", StringComparison.Ordinal))
    throw new InvalidOperationException("JWT:Secret must be a private value containing at least 32 bytes.");
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
            ValidateLifetime = true,
            ValidateIssuer = false,
            ValidateAudience = false,
            ClockSkew = TimeSpan.Zero
        };

        options.Events = new JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                if (context.HttpContext.Items.ContainsKey(JwtRefreshMiddleware.RejectedAccessKey))
                    context.NoResult();
                else
                    context.Token = context.HttpContext.Items[JwtRefreshMiddleware.RefreshedAccessKey] as string
                        ?? context.Request.Cookies["jwt"];
                return Task.CompletedTask;
            },

            OnChallenge = context =>
            {
                context.HandleResponse();
                context.Response.Redirect("/Auth/SignIn");
                return Task.CompletedTask;
            }
        };
    });

builder.Services.AddAuthorization();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<TaskHubContext>();
    db.Database.Migrate();
}

app.MapGet("/", () => Results.Redirect("/Task/Index"));

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Task/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseMiddleware<JwtRefreshMiddleware>();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Task}/{action=Index}/{id?}");

app.Run();
