using eCommerce.API.Middleware;
using eCommerce.Core;
using eCommerse.Infrastructure;
using Scalar.AspNetCore;
using Microsoft.AspNetCore.OpenApi;

var builder = WebApplication.CreateBuilder(args);

//registering the services 
builder.Services.AddCore();
builder.Services.AddInfrastructure();

builder.Services.AddControllers();

//swagger/openapi support

//builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddCors(options => options.AddPolicy("Microservice", policy =>
{
    policy.WithOrigins()
    .AllowAnyHeader()
    .AllowAnyMethod()
    .AllowCredentials();
}));

//builder.Services.AddCors(options => options.AddDefaultPolicy( policy =>
//{
//    policy.WithOrigins()
//    .AllowAnyHeader()
//    .AllowAnyMethod()
//    .AllowCredentials();
//}));

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

//app.MapSwagger("/openapi/{documentName}.json");
//app.MapScalarApiReference();


//Exception middleware
app.UseExceptiomHandlerMiddleware();

app.UseHttpsRedirection();

app.UseRouting();

app.UseCors("Microservice");

//app.UseCors();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();
