using Chatty.Api.Hubs;
using Chatty.Api.Services;
using Microsoft.AspNetCore.SignalR;
var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddSignalR()
    .AddHubOptions<ChatHub>(options =>
    {
    });

builder.Services.AddSingleton<IUserIdProvider, CustomUserIdProvider>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

if (string.IsNullOrEmpty(connectionString))
{
    throw new InvalidOperationException("Connection string 'DefaultConnection' was not found or is empty.");
}

builder.Services.AddSingleton<DalSerivce>(provider => new DalSerivce(connectionString));


// Add CORS services to the container
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactFrontend",
        builder =>
        {
            builder.WithOrigins("http://localhost:3000", "https://localhost:7105") // The URL of the React app
                   .AllowAnyHeader()
                   .AllowAnyMethod()
                   .AllowCredentials();
        });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Use the CORS policy
app.UseCors("AllowReactFrontend");
app.UseAuthorization();
app.MapHub<ChatHub>("/chathub");
app.MapControllers();

app.Run();
