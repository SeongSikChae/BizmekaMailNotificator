using BizmekaMailNotificator.Services;
using CommandLine;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Windows.AppNotifications;
using Serilog;
using Serilog.Configuration;
using System.Collections.Concurrent;
using System.Configuration;

namespace BizmekaMailNotificator
{
    internal class Program
    {
        public sealed class CmdMain
        {
            [Option("config", Required = true, HelpText = "config file path")]
            public string ConfigFilePath { get; set; } = null!;

            [Option("log", Required = true, HelpText = "log dir path")]
            public string LogDirPath { get; set; } = null!;
        }

        static async Task Main(string[] args)
        {
            ParserResult<CmdMain> result = await Parser.Default.ParseArguments<CmdMain>(args)
                .WithParsedAsync(async cmdMain =>
                {
                    YamlDotNet.Serialization.Deserializer deserializer = new YamlDotNet.Serialization.Deserializer();
                    FileInfo configFileInfo = new FileInfo(cmdMain.ConfigFilePath);
                    string str = File.ReadAllText(configFileInfo.FullName);
                    Configuration? configuration = deserializer.Deserialize<Configuration>(str);
                    ConfigurationValidator.Validate(configuration);
                    IHost host = CreateHostApplication(args, cmdMain, configuration);
                    await RunAsync(host, cmdMain, configuration);
                });
        }

        private static IHost CreateHostApplication(string[] args, CmdMain cmdMain, Configuration configuration)
        {
            HostApplicationBuilder builder = new HostApplicationBuilder(new HostApplicationBuilderSettings
            {
                Args = args
            });

            builder.Logging.Services.AddSerilog(configureLogger =>
            {
                configureLogger
                .MinimumLevel.Information()
                .Enrich.WithCaller()
                .WriteTo.Console(
                    Serilog.Events.LogEventLevel.Information,
                    CallerEnricherOutputTemplate.Default
                )
                .WriteTo.File(
                    new DirectoryInfo(cmdMain.LogDirPath).FullName,
                    "bizmekaMailNotificator.log",
                    Serilog.Events.LogEventLevel.Information,
                    CallerEnricherOutputTemplate.Default,
                    rollingInterval: RollingInterval.Day,
                    retainedFileCountLimit: 12
                );
            });

            builder.Services.AddWindowsService();
            builder.Services.AddSingleton(configuration);
            builder.Services.AddSingleton<ITaskScheduler, DefaultTaskScheduler>();
            builder.Services.AddSingleton<MailSyncTask>();
            builder.Services.AddSingleton<BlockingCollection<AppNotification>>();
            builder.Services.AddHostedService<NotificationService>();

            return builder.Build();
        }

        private static async Task RunAsync(IHost host, CmdMain cmdMain, Configuration configuration)
        {
            await host.RunAsync();
        }
    }
}
