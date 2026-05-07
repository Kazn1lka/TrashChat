using TrashChat.Services;

namespace TrashChat
{
    public partial class MainForm : Form
    {
        private readonly IEnumerable<INotificationService> _notificationServices;
        private readonly ILoggingService _logger;
        public MainForm(IEnumerable<INotificationService> notificationServices, ILoggingService logger)
        {
            InitializeComponent();
            _notificationServices = notificationServices;
            _logger = logger;
            _logger.OnLogUpdate += UpdateLogUI;
            comboBoxType.DataSource = _notificationServices.Select(s => s.Name).ToList();
        }
        private void UpdateLogUI(string logMessage)
        {
            if (loggerRichTextBox.InvokeRequired)
            {
                loggerRichTextBox.Invoke(new Action(() => UpdateLogUI(logMessage)));
            }
            else
            {
                loggerRichTextBox.AppendText(logMessage + Environment.NewLine);
                loggerRichTextBox.SelectionStart = loggerRichTextBox.Text.Length;
                loggerRichTextBox.ScrollToCaret();

            }
        }

        private void sendButton_Click(object sender, EventArgs e)
        {
            string message = messageBox.Text;
            if (string.IsNullOrWhiteSpace(message))
            {
                _logger.LogError("Попытка отправки пустого сообщения");
                MessageBox.Show("Сообщение не может быть пустым!", "Ошибкс", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (message.ToLower().Contains("пасхалко"))
            {
                MessageBox.Show("ВЫ ОБАРУЖИЛИ ПАСХАЛКУ", "Пасхалка", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            string selectedType = comboBoxType.SelectedItem.ToString();
            var selectedService = _notificationServices.First(s => s.Name == selectedType);
            var senderInstance = new NotificationSender(selectedService);
            try
            {
                senderInstance.Send(message);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Ошибка отправки ({selectedType}): {ex.Message}");
                MessageBox.Show(ex.Message, "Сбой сервера", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
