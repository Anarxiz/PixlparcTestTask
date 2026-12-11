using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using PixlparcTestTask.Infrastructure;
using PixlparcTestTask.MailSender;

Console.OutputEncoding = Encoding.UTF8;

var builder = new HostApplicationBuilder(new HostApplicationBuilderSettings
{
    Args = args,
    ContentRootPath = AppContext.BaseDirectory
});

builder.Services.Configure<RabbitMqOptions>(
    builder.Configuration.GetRequiredSection(RabbitMqOptions.SectionName));
builder.Services.AddHostedService<MailSenderWorker>();

using var host = builder.Build();
await host.RunAsync();
