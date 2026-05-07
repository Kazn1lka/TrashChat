namespace TrashChat.Services
{
    public interface ILoggingService
    {
        void LogInfo(string message);
        void LogError(string message);
        event Action<string> OnLogUpdate;
    }
}
