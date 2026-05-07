namespace TrashChat.Services
{
    public class NotificationSender
    {
        private readonly INotificationService _notificationService;
        public NotificationSender(INotificationService notificationService)
        {
            _notificationService = notificationService;
        }
        public void Send(string message)
        {
            _notificationService.Send(message);
        }
    }
}
