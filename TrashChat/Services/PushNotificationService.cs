using TrashChat.Services;

namespace TrashChat
{
    public class PushNotificationService : INotificationService
    {
        private readonly ILoggingService _logger;
        public string Name => "Push";
        public PushNotificationService(ILoggingService logger)
        {
            _logger = logger;
        }
        public void Send(string message)
        {
            SimulateRandomError();
            _logger.LogInfo($"Отправлено через {Name}: {message}");
        }
        private void SimulateRandomError()
        {
            if (new Random().Next(0, 10) < 3)
            {
                throw new Exception($"Сбой сервера {Name}! Попробуйте ещё раз.");
            }
        }
    }
}
