namespace TrashChat.Services
{
    public class LoggingService : ILoggingService 
    {
        public event Action<string> OnLogUpdate;
        private readonly string _logFilePath = "app_logs.txt";

        private void WriteLog(string level, string message)
        {
            string logEntry = $"[{DateTime.Now:HH:mm:ss}] [{level}] {message}";
            File.AppendAllText(_logFilePath, logEntry + Environment.NewLine);
            OnLogUpdate?.Invoke(logEntry);
        }
        public void LogInfo(string message) => WriteLog("INFO", message);
        public void LogError(string message) => WriteLog("ERROR", message);
    }
}
