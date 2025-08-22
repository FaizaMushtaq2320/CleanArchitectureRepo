using Application.Interface;
using Application.Services;
using Infrastructure.Data;
using Infrastructure.Repositroy;
using Microsoft.EntityFrameworkCore;
using MiddlewareServices;

var builder = WebApplication.CreateBuilder(args);

builder.Services.ConfigureDbContext<EnrollDbContext>(options => options.UseInMemoryDatabase("EnrollDb"));
builder.Services.AddScoped<IEnrollCourseInterface, EnrollCourseService>();
builder.Services.AddScoped<IEnrollCourseRepositryInterface, EnrollRepository>();
// Add services to the container.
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
app.UseMiddleware<ExecptionHandlingMiddlewear>();





app.Run();

