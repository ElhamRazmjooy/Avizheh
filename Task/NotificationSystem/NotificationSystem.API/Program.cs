using Mapster;
using Microsoft.EntityFrameworkCore;
using NotificationSystem.API.Mappings;
using NotificationSystem.Application.Notifications.DependencyInjection;
using NotificationSystem.Application.Notifications.Mappings;
using NotificationSystem.Application.Notifications.Settings;
using NotificationSystem.Infrastructure.Persistence;
using NotificationSystem.Infrastructure.Persistence.DependencyInjection;
using NotificationSystem.Infrastructure.Persistence.Mappings;
using NotificationSystem.Infrastructure.Sender.Settings;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<NotificationDbContext>(x => x.UseSqlServer(builder.Configuration
    .GetConnectionString("NotificationConnection")));
builder.Services.AddApplication();
builder.Services.AddInfrastructure();
var config = new TypeAdapterConfig();
MappingConfig.Register(config);
PersistenceMappingConfig.Register(config);
ApiMappingConfig.Register(config);
builder.Services.AddSingleton(config);
builder.Services.Configure<EmailSettings>(builder.Configuration.GetSection("EmailSettings"));
builder.Services.Configure<NotificationSettings>(builder.Configuration.GetSection("NotificationSetting"));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

