using Common.Application;
using Common.Application.FileUtil.Interfaces;
using Common.Application.FileUtil.Services;
using Common.AspNetCore.MiddleWares;
using Newtonsoft.Json;
using Shop.Config;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
IServiceCollection services;
var connectionstring = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.RegisterShopDependency(builder.Configuration.GetConnectionString("DefaultConnection"));
CommonBootstrapper.Init(builder.Services);
builder.Services.AddTransient<ILocalFileService, LocalFileService>();
builder.Services.AddControllers()
    .AddNewtonsoftJson(options =>
    {
        options.SerializerSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;
    });

var app = builder.Build();

// Configure the HTTP request pipeline.

app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();

app.UseAuthorization();
//ApiCustomExceptionHandlerMiddlewareExtensions.UseApiCustomExceptionHandler(app);
app.UseApiCustomExceptionHandler();
app.MapControllers();

app.Run();
