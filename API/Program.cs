using Business.Services;
using DataAccess;
using DataAccess.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using System.Reflection;
using Serilog;
using Microsoft.AspNetCore.Builder;
using System;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using FluentValidation;
using Microsoft.Extensions.Logging;
using Business.Validators;
using Business.Interfaces;
using API.Middlewares;


try
{
    Log.Information("Host starting...");

    var builder = WebApplication.CreateBuilder(args);


    builder.Services.AddControllers();
    builder.Services.AddAuthorization();
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen();


    builder.Services.AddDbContext<JujuTestContext>(options =>
        options.UseSqlServer(builder.Configuration.GetConnectionString("Development")));
    // 1. Capa de Datos (Registro Genérico)
    builder.Services.AddScoped(typeof(IBaseModel<>), typeof(BaseModel<>));

    // 2. Capa de Negocio (Servicios específicos)
    builder.Services.AddScoped<ICustomerService, CustomerService>();
    builder.Services.AddScoped<IPostService, PostService>();

    builder.Services.AddValidatorsFromAssemblyContaining<CustomerValidator>();
    builder.Services.AddValidatorsFromAssemblyContaining<PostValidator>();

    builder.Services.AddHttpContextAccessor();
    builder.Services.AddDistributedMemoryCache();
    builder.Services.AddSession(options =>
    {
        options.IdleTimeout = TimeSpan.FromMinutes(30);
        options.Cookie.HttpOnly = true;
    });


    var app = builder.Build();

    // --- PIPELINE DE MIDDLEWARE ---
    app.UseMiddleware<ExceptionMiddleware>();
    if (app.Environment.IsDevelopment())
    {
        app.UseDeveloperExceptionPage();
        app.UseSwagger();
        app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "TestAPI v1"));
    }

    app.UseCors(options => options.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
    app.UseHttpsRedirection();
    app.UseSession();
    app.UseAuthentication();
    app.UseAuthorization();

    app.MapControllers();

    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Host terminated unexpectedly");
    throw;
}
finally
{
    Log.CloseAndFlush();
}