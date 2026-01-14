using Quartz;
using ReminderBot.Jobs;
using ReminderBot.Options;
using ReminderBot.Services;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.Configure<BotOptions>(
    builder.Configuration.GetSection("Bot"));

builder.Services.Configure<NotificationOptions>(
    builder.Configuration.GetSection("Notification"));

TimeOnly time = builder
    .Configuration
    .GetSection("Notification")
    .GetValue<TimeOnly>("Time");

builder.Services.AddQuartz(q =>
{
    q.SchedulerId = "ReminderBotScheduler";
    
    q.UseSimpleTypeLoader();
    q.UseInMemoryStore();
    q.UseDefaultThreadPool(tp =>
    {
        tp.MaxConcurrency = 10;
    });

    q.ScheduleJob<ChatNotificationJob>(trigger =>
        trigger.StartNow()
            .WithCronSchedule(CronScheduleBuilder.DailyAtHourAndMinute(time.Hour, time.Minute))); 
});

builder.Services.AddQuartzHostedService(options =>
{
    options.WaitForJobsToComplete = true;
});

builder.Services.AddSingleton<ChatRegistry>();
builder.Services.AddSingleton<Bot>();
builder.Services.AddHostedService(sp => sp.GetRequiredService<Bot>());

var host = builder.Build();
host.Run();