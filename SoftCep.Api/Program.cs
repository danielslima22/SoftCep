using AutoMapper;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.Extensions.DependencyInjection;
using Polly;
using Polly.Extensions.Http;
using SoftCep.Application.UseCases;
using SoftCep.Application.Validators;
using SoftCep.Infrastructure.Cache;
using SoftCep.Infrastructure.Persistence;
using SoftCep.Infrastructure.ViaCep;

var builder = WebApplication.CreateBuilder(args);

// básicos
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// cache
builder.Services.AddMemoryCache();
builder.Services.AddSingleton<ICacheService, MemoryCacheService>();

// policies
IAsyncPolicy<HttpResponseMessage> retryPolicy = HttpPolicyExtensions
    .HandleTransientHttpError()
    .WaitAndRetryAsync(3, retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)));

IAsyncPolicy<HttpResponseMessage> timeoutPolicy = Policy.TimeoutAsync<HttpResponseMessage>(TimeSpan.FromSeconds(10));

// HttpClient com handlers personalizados que aplicam as policies
builder.Services.AddHttpClient("viacep", client =>
{
    client.BaseAddress = new Uri("https://viacep.com.br/");
    client.DefaultRequestHeaders.Add("Accept", "application/json");
})
.AddHttpMessageHandler(() => new PolicyDelegatingHandler(retryPolicy))
.AddHttpMessageHandler(() => new PolicyDelegatingHandler(timeoutPolicy));



// DI
builder.Services.AddScoped<IViaCepClient, ViaCepClient>();
builder.Services.AddScoped<IConsultarCepUseCase, ConsultarCepUseCase>();
builder.Services.AddScoped<ISoftDbCloudRepository, SoftDbCloudRepository>();

// AutoMapper (registro moderno)
//builder.Services.AddAutoMapper(typeof(Program).Assembly);

// FluentValidation
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddValidatorsFromAssemblyContaining<ConsultarCepValidator>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "SoftCep API v1");
        c.RoutePrefix = "swagger";
    });
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();

// Permite que WebApplicationFactory<Program> encontre a entrada da aplicação nos testes
public partial class Program { }

