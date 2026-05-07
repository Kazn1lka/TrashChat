namespace TrashChat.Services
{
    public class EmailService : INotificationService
    {
        private readonly ILoggingService _logger;
        public string Name => "Email";
        public EmailService(ILoggingService logger)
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
            if (new Random().Next(0,10) < 3) 
            {
                throw new Exception($"Сбой сервера {Name}! Попробуйте ещё раз.");
            }   
        }
    }
}
