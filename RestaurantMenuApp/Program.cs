using Application.Interface;
using Application.Mapping;
using Application.Services;
using Domain.Interface;
using FluentValidation;
using Infrastructure.Data;
using Infrastructure.Mapping;
using Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using RestaurantMenuApp.Mapping;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<RestaurantMenuAppContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("DataBaseConnection"));
});
builder.Services.AddScoped<IRestaurantMenuApp, RestaurantMenuAppService>();
builder.Services.AddScoped<IRestaurantMenuAppDomain, RestaurantMenuAppRepositories>();

builder.Services.AddValidatorsFromAssemblyContaining<Program>();

builder.Services.AddAutoMapper(typeof(RestaurantMenuAppMapping));
builder.Services.AddAutoMapper(typeof(AppProfile));
builder.Services.AddAutoMapper(typeof(InfMapping)); 

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();

app.MapControllers();

app.Run();
