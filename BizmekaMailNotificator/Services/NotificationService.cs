using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Windows.AppNotifications;
using System.Collections.Concurrent;

namespace BizmekaMailNotificator.Services
{
    public sealed class NotificationService : IDisposable, IHostedService
    {
        private readonly IServiceProvider serviceProvider;
        private readonly CancellationTokenSource cts = new CancellationTokenSource();
        private readonly BlockingCollection<AppNotification> queue;

        private bool disposedValue;

        public NotificationService(BlockingCollection<AppNotification> queue, IServiceProvider serviceProvider, ILogger<NotificationService> logger)
        {
            this.queue = queue;
            this.serviceProvider = serviceProvider;

            AppNotificationManager.Default.NotificationInvoked += (sender, args) =>
            {
            };
        }

        public Task StartAsync(CancellationToken cancellationToken)
        {
            AppNotificationManager.Default.Register();

            MailSyncTask task = serviceProvider.GetRequiredService<MailSyncTask>();
            task.Initialize();

            ThreadPool.QueueUserWorkItem(Run);
            return Task.CompletedTask;
        }

        private void Run(object? state)
        {
            while(!cts.IsCancellationRequested)
            {
                if (queue.TryTake(out AppNotification? notification, TimeSpan.FromSeconds(1)))
                    AppNotificationManager.Default.Show(notification);
            }
        }

        public Task StopAsync(CancellationToken cancellationToken)
        {
            AppNotificationManager.Default.Unregister();

            return Task.CompletedTask;
        }

        private void Dispose(bool disposing)
        {
            if (!disposedValue)
            {
                if (disposing)
                {
                    // TODO: 관리형 상태(관리형 개체)를 삭제합니다.
                }

                // TODO: 비관리형 리소스(비관리형 개체)를 해제하고 종료자를 재정의합니다.
                // TODO: 큰 필드를 null로 설정합니다.
                cts.Cancel();
                cts.Dispose();

                disposedValue = true;
            }
        }

        // // TODO: 비관리형 리소스를 해제하는 코드가 'Dispose(bool disposing)'에 포함된 경우에만 종료자를 재정의합니다.
        // ~NotificationService()
        // {
        //     // 이 코드를 변경하지 마세요. 'Dispose(bool disposing)' 메서드에 정리 코드를 입력합니다.
        //     Dispose(disposing: false);
        // }

        public void Dispose()
        {
            // 이 코드를 변경하지 마세요. 'Dispose(bool disposing)' 메서드에 정리 코드를 입력합니다.
            Dispose(disposing: true);
            GC.SuppressFinalize(this);
        }
    }
}
