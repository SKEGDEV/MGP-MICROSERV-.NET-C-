using BUCKET_API;
using BUCKET_API.APPLICATION.Helpers;
using BUCKET_API.APPLICATION.Services;
using BUCKET_API.CORE.Dictionaries;
using BUCKET_API.CORE.Interfaces;
using BUCKET_API.INFRASTRUCTURE.FilesManagement;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<IBucketService, BucketService>();
builder.Services.AddScoped<IFilesManagementService, FilesManagementService>();
builder.Services.AddScoped<IHelper, FilesHelper>();
builder.Services.AddScoped<ErrorDictionary>();
builder.Services.AddScoped<SuccessDictionary>();
builder.Services.Configure<Settings>(builder.Configuration.GetSection("Settings"));
builder.Services.AddSingleton<ISetttings>(sp =>
    sp.GetRequiredService<Microsoft.Extensions.Options.IOptions<Settings>>().Value);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
