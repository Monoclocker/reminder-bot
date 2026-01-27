using GoodMorningBot;

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddHostedService<TelegramService>();

var host = builder.Build();
host.Run();