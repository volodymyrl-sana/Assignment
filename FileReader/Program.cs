using FileReader.Contracts;
using FileReader.Decorators;
using FileReader.Middleware;
using FileReader.Options;
using FileReader.Services;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((ctx, cfg) =>
    cfg.ReadFrom.Configuration(ctx.Configuration)
       .Enrich.FromLogContext());

builder.Services.AddControllers();
builder.Services.AddMemoryCache();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services
    .AddOptions<DataServiceOptions>()
    .BindConfiguration(DataServiceOptions.SectionName)
    .ValidateDataAnnotations()
    .ValidateOnStart();

builder.Services
    .AddOptions<ErrorHandlingOptions>()
    .BindConfiguration(ErrorHandlingOptions.SectionName)
    .ValidateOnStart();

builder.Services.AddSingleton<IDataService>(sp =>
{
    var options       = sp.GetRequiredService<IOptions<DataServiceOptions>>();
    var env           = sp.GetRequiredService<IHostEnvironment>();
    var cache         = sp.GetRequiredService<IMemoryCache>();
    var cachingLogger = sp.GetRequiredService<ILogger<CachingDataServiceDecorator>>();
    var loggingLogger = sp.GetRequiredService<ILogger<LoggingDataServiceDecorator>>();

    IDataService service = new FileDataService(options, env);
    service = new CachingDataServiceDecorator(service, cache, cachingLogger, options);
    service = new LoggingDataServiceDecorator(service, loggingLogger, options);

    return service;
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "FileReader API v1"));
}

app.UseMiddleware<GlobalExceptionHandlingMiddleware>();

app.UseHttpsRedirection();
app.MapControllers();

app.Run();
