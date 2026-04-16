using AUTH_API.APPLICATION.Services;
using AUTH_API.CORE.Dictionaries;
using AUTH_API.CORE.Interfaces.Application;
using AUTH_API.CORE.Interfaces.Infraestructure;
using AUTH_API.INFRAESTRUCTURE.Context;
using AUTH_API.INFRAESTRUCTURE.Crypto;
using AUTH_API.INFRAESTRUCTURE.Repositories;
using AUTH_API.Middlewares;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .ConfigureApiBehaviorOptions(options =>
    {
        options.InvalidModelStateResponseFactory = context =>
        {
            var valDict = context.HttpContext.RequestServices.GetRequiredService<ValidationDictionary>();
            var error = context.ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage)
                .FirstOrDefault() ?? "Validation failed";

            string message = error;
            if (error.StartsWith("VAL"))
            {
                message = valDict.GetError(error);
            }

            return new BadRequestObjectResult(new
            {
                Error = error,
                Message = message
            });
        };
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddSingleton<ErrorDictionary>();
builder.Services.AddSingleton<AuthDictionary>();
builder.Services.AddSingleton<ValidationDictionary>();

builder.Services.AddDbContext<DBContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection") ?? "Server=(localdb)\\MSSQLLocalDB;Database=AuthDB;Trusted_Connection=True;"));

builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<ISessionRepository, SessionRepository>();
builder.Services.AddScoped<ITokenRepository, TokenRepository>();
builder.Services.AddScoped<ITokenService, TokenService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<ICrypto, Crypto>();

var app = builder.Build();

app.UseMiddleware<ExceptionMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();
