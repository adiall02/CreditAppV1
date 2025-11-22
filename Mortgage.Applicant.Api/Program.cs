using Mortgage.Applicant.Core.Models.Abstractions;
using Mortgage.Applicant.Infrastructure.Messaging;
using Mortgage.Applicant.Services.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddMemoryCache();

builder.Services.AddScoped<IDraftService, DraftService>();
builder.Services.AddScoped<IRateService, RateService>();
builder.Services.AddScoped<ISubmitService, SubmitService>();
builder.Services.AddScoped<IUserDataService, UserDataService>();
builder.Services.AddSingleton<IQueuePublisher, QueuePublisher>();

builder.Services.Configure<QueueOptions>(builder.Configuration.GetSection("QueueOptions"));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();

app.Run();