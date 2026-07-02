using MailKit;
using MailKit.Net.Imap;
using Microsoft.Extensions.Logging;
using Microsoft.Windows.AppNotifications;
using Microsoft.Windows.AppNotifications.Builder;
using MimeKit;
using Quartz;
using System.Collections.Concurrent;

namespace BizmekaMailNotificator.Services
{
    public sealed class MailSyncTask(Configuration configuration, BlockingCollection<AppNotification> queue, ITaskScheduler taskScheduler, ILogger<MailSyncTask> logger) : AsyncTask
    {
        const string TASK_ID = "MailSyncTask";

        private bool disposedValue;

        public void Initialize()
        {
            taskScheduler.AddTask(TASK_ID, this, new CronExpression(configuration.SyncScheduleExpression));
        }

        public override async Task RunAsync(CancellationToken cancellationToken)
        {
            using ImapClient client = new ImapClient();
            await client.ConnectAsync("ezmail.bizmeka.com", 993, true, cancellationToken);
            await client.AuthenticateAsync(configuration.UserName, configuration.Password, cancellationToken);
            FolderAccess folderAccess = await client.Inbox.OpenAsync(FolderAccess.ReadOnly);

            IList<UniqueId> unread = await client.Inbox.SearchAsync(MailKit.Search.SearchQuery.NotSeen);
            IList<IMessageSummary> summaries = await client.Inbox.FetchAsync(unread, MessageSummaryItems.Envelope);
            logger.Information($"{summaries.Count} Mail Sync");

            foreach (IMessageSummary summary in summaries)
            {
                MimeMessage message = await client.Inbox.GetMessageAsync(summary.UniqueId);
                AppNotification notification = new AppNotificationBuilder().AddText("메일 수신 알림").AddText($"{message.Date:yyyy-MM-dd HH:mm:ss} {message.Subject}").BuildNotification();
                queue.TryAdd(notification, TimeSpan.FromSeconds(1));
            }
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
                taskScheduler.RemoveTask(TASK_ID);
                disposedValue = true;
            }
        }

        public override void Dispose()
        {
            // 이 코드를 변경하지 마세요. 'Dispose(bool disposing)' 메서드에 정리 코드를 입력합니다.
            Dispose(disposing: true);
            GC.SuppressFinalize(this);
        }
    }
}
