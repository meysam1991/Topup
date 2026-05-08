using BrokerPanel.Online.Api.Infrastructure.ExceptionHandling.Extensions;
using FluentValidation;
using Flurl.Http.Configuration;
using MassTransit;
using MediatR;
 
using Topup.Application.Common.Behaviours;
using Topup.Application.Consumers;
using Topup.Application.Interfaces;
using Topup.Application.Interfaces.Topup.Domain.Interfaces;
using Topup.Application.Topup.Application.Orchestrator;
using Topup.Application.V1.Shaparak.Commands.BuyBalance;
using Topup.Domain.Interface.Topup.Domain.Interfaces;
using Topup.Infrastructure;
using Topup.Infrastructure.ServiceAgents.Hamrah;
using Topup.Infrastructure.ServiceAgents.Shaparak;
using Topup.Infrastructure.ServiceAgents.Topup.Infrastructure.Services;

using Topup.Infrastructure.Topup.Infrastructure.Services;
using Topup.Shared;

var builder = WebApplication.CreateBuilder(args);

 
var appSettings = builder.Configuration.Get<AppSettings>();
builder.Services.AddSingleton(appSettings);
builder.Services.Configure<AppSettings>(builder.Configuration);

 
builder.Services.AddSingleton<TransactionStore>();

// ================================================
 
builder.Services.AddSingleton<IIdempotencyService, InMemoryIdempotencyService>();

 
builder.Services.AddSingleton<IFlurlClientCache>(sp =>
    new FlurlClientCache()
        .Add("ShaparakService", appSettings?.ShaparakBaseUrl ?? "https://localhost:44355")
        .Add("HamrahService", appSettings?.HamrahBaseUrl ?? "https://localhost:44356"));

 
builder.Services.AddScoped<IShaparakServiceAgent, ShaparakServiceAgent>();
builder.Services.AddScoped<IHamrahServiceAgent, HamrahServiceAgent>();

 
builder.Services.AddScoped<ISwitchServiceAgent, SwitchMockServiceAgent>();

 
 
//builder.Services.AddScoped<ITopupOrchestrator, TopupOrchestrator>();///میتوان از این هم استفاده کرد و نیازی به صف و.. نداره

 
builder.Services.AddValidatorsFromAssembly(typeof(BuyBalanceRequestHandler).Assembly);
builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssembly(typeof(BuyBalanceRequestHandler).Assembly);
    cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(ValidationBehaviour<,>));
});


builder.Services.AddMassTransit(x =>
{
    x.AddConsumer<CheckBalanceConsumer>();
    x.AddConsumer<BalanceCheckFailedConsumer>();
    x.AddConsumer<RefundFailedConsumer>();
    x.AddConsumer<DeadLetterConsumer>();

    x.UsingInMemory((context, cfg) =>
    {
        // صف اصلی
        cfg.ReceiveEndpoint("buy-balance-queue", e =>
        {
            e.ConfigureConsumer<CheckBalanceConsumer>(context);

            // فقط همین - ExpiresAfter رو حذف کن
            e.UseMessageRetry(r =>
            {
                r.Interval(3, TimeSpan.FromSeconds(5));
                r.Ignore<ValidationException>();
            });
        });

        // صف برگشت وجه
        cfg.ReceiveEndpoint("refund-queue", e =>
        {
            e.ConfigureConsumer<BalanceCheckFailedConsumer>(context);

            e.UseMessageRetry(r =>
            {
                r.Exponential(5, TimeSpan.FromSeconds(2), TimeSpan.FromSeconds(30), TimeSpan.FromSeconds(5));
            });
        });

        // صف Dead Letter
        cfg.ReceiveEndpoint("dead-letter-queue", e =>
        {
            e.ConfigureConsumer<DeadLetterConsumer>(context);
        });

        cfg.ConfigureEndpoints(context);
    });
});

builder.Services.AddHostedService<MassTransitHostedService>();

 
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "Topup Service API",
        Version = "v1",
        Description = "سرویس شارژ فوری همراه اول با پشتیبانی از Switch",
        Contact = new Microsoft.OpenApi.Models.OpenApiContact
        {
            Name = "Support",
            Email = "support@topup.com"
        }
    });
});

 

var app = builder.Build();

 

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Topup API V1");
        c.RoutePrefix = string.Empty;
    });
}

app.UseHttpsRedirection();
app.UseCors("AllowAll");
app.UseAuthorization();
app.MapControllers();

// Exception Handling
app.UseApiExceptionHandling();
 

app.Run();

 