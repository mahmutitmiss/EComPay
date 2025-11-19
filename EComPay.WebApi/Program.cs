using EComPay.Application;
using EComPay.Application.FluentValidators;
using EComPay.Infrastructure;
using EComPay.WebApi.Middleware;
using FluentValidation;
using FluentValidation.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddControllers();


builder.Services
    .AddEndpointsApiExplorer()
    .AddSwaggerGen(opt =>
    {
        opt.SwaggerDoc("v1", new()
        {
            Title = "EComPay.API",
            Version = "v1",
            Description = "Payment & Balance Integration API"
        });
    });

builder.Services.ApplicationModule();
builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddValidatorsFromAssembly(typeof(OrderValidator).Assembly);

builder.Services.AddCors(policy =>
{
    policy.AddPolicy("Open", cfg =>
    {
        cfg.SetIsOriginAllowed(_ => true)
           .AllowAnyMethod()
           .AllowAnyHeader();
    });
});

var app = builder.Build();

// Swagger UI
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("Open");
app.UseMiddleware<GlobalExceptionMiddleware>();

app.MapControllers();

app.Run();
