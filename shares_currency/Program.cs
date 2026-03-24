using Microsoft.EntityFrameworkCore;
using shares_currency.DB;
using shares_currency.DTO;
using shares_currency.Entities;
using shares_currency.Interfaces;
using shares_currency.Rest_API;
using shares_currency.Services;
using shares_currency.Websockets_API;
using static shares_currency.Services.InstrumentService;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddHttpClient();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddScoped<IInstrumentService, InstrumentService>();
builder.Services.AddScoped<IInstrumentApiService, InstrumentApiService>();
builder.Services.AddScoped<IInstrumentParser, InstrumentParser>();
builder.Services.AddSingleton<WebSocketService>();
builder.Services.AddSingleton<WebsocketClientAPI>();
builder.Services.Configure<WebSocketSubscriptionOptions>(builder.Configuration.GetSection("WebSocketSubscription"));
builder.Services.AddHostedService<WebsocketClientAPI>();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddSingleton<IPriceCache, PriceCache>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
}

app.UseSwagger();
app.UseSwaggerUI();
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.UseWebSockets();

AssetsImportEndpoint.Map(app);

app.Run();
