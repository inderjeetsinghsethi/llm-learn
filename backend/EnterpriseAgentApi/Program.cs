using System;
using System.IO;
using System.Reflection;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using EnterpriseAgentApi.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// Register HR and E-commerce Services
builder.Services.AddScoped<IHrService, HrService>();
builder.Services.AddScoped<IEcommerceService, EcommerceService>();

// Configure Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new()
    {
        Title = "EnterpriseAgentApi",
        Version = "v1",
        Description = "Backend API data source for a ReAct-based LangGraph agent system."
    });

    // Configure Swagger to use XML comments
    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
    {
        options.IncludeXmlComments(xmlPath);
    }
});

var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "EnterpriseAgentApi v1");
    c.RoutePrefix = "swagger";
});

app.UseAuthorization();

// Redirect root URL to Swagger Documentation
app.MapGet("/", () => Results.Redirect("/swagger"));

app.MapControllers();

app.Run();
