using Microsoft.AspNetCore.Identity;
using OktaScim.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .AddNewtonsoftJson();  // Required for PATCH

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// User store (in memory)
builder.Services.AddSingleton<UserStore>();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();

app.Run();
