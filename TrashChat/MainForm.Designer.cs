namespace TrashChat
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            ChatNameLabel = new Label();
            messageBox = new TextBox();
            HelpLabel = new Label();
            comboBoxType = new ComboBox();
            label1 = new Label();
            sendButton = new Button();
            loggerRichTextBox = new RichTextBox();
            logoPicture = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)logoPicture).BeginInit();
            SuspendLayout();
            // 
            // ChatNameLabel
            // 
            ChatNameLabel.Anchor = AnchorStyles.Top;
            ChatNameLabel.AutoSize = true;
            ChatNameLabel.Font = new Font("Segoe UI", 45F);
            ChatNameLabel.Location = new Point(616, 9);
            ChatNameLabel.Name = "ChatNameLabel";
            ChatNameLabel.Size = new Size(719, 159);
            ChatNameLabel.TabIndex = 0;
            ChatNameLabel.Text = "TRASH TALK";
            // 
            // messageBox
            // 
            messageBox.Anchor = AnchorStyles.Top | AnchorStyles.Bottom;
            messageBox.Font = new Font("Segoe UI", 14F);
            messageBox.Location = new Point(684, 443);
            messageBox.Name = "messageBox";
            messageBox.Size = new Size(592, 57);
            messageBox.TabIndex = 1;
            // 
            // HelpLabel
            // 
            HelpLabel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom;
            HelpLabel.AutoSize = true;
            HelpLabel.Font = new Font("Segoe UI", 11F);
            HelpLabel.Location = new Point(822, 531);
            HelpLabel.Name = "HelpLabel";
            HelpLabel.Size = new Size(316, 41);
            HelpLabel.TabIndex = 2;
            HelpLabel.Text = "Введите ваш message";
            // 
            // comboBoxType
            // 
            comboBoxType.Anchor = AnchorStyles.Left;
            comboBoxType.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxType.FormattingEnabled = true;
            comboBoxType.Location = new Point(56, 853);
            comboBoxType.Name = "comboBoxType";
            comboBoxType.Size = new Size(280, 40);
            comboBoxType.TabIndex = 3;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Left;
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F);
            label1.Location = new Point(31, 796);
            label1.Name = "label1";
            label1.Size = new Size(323, 32);
            label1.TabIndex = 4;
            label1.Text = "Выберите тип уведомления";
            // 
            // sendButton
            // 
            sendButton.Anchor = AnchorStyles.Top;
            sendButton.Location = new Point(859, 623);
            sendButton.Name = "sendButton";
            sendButton.Size = new Size(219, 90);
            sendButton.TabIndex = 5;
            sendButton.Text = "Отправить уведомление???\r\n\r\n";
            sendButton.UseVisualStyleBackColor = true;
            sendButton.Click += sendButton_Click;
            // 
            // loggerRichTextBox
            // 
            loggerRichTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            loggerRichTextBox.Location = new Point(1437, 53);
            loggerRichTextBox.Name = "loggerRichTextBox";
            loggerRichTextBox.ReadOnly = true;
            loggerRichTextBox.Size = new Size(465, 945);
            loggerRichTextBox.TabIndex = 6;
            loggerRichTextBox.Text = "";
            // 
            // logoPicture
            // 
            logoPicture.Image = Properties.Resources.d988deb7a010bf68944f65201420245b;
            logoPicture.Location = new Point(31, 162);
            logoPicture.Name = "logoPicture";
            logoPicture.Size = new Size(478, 379);
            logoPicture.SizeMode = PictureBoxSizeMode.Zoom;
            logoPicture.TabIndex = 7;
            logoPicture.TabStop = false;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1931, 1065);
            Controls.Add(logoPicture);
            Controls.Add(loggerRichTextBox);
            Controls.Add(sendButton);
            Controls.Add(label1);
            Controls.Add(comboBoxType);
            Controls.Add(HelpLabel);
            Controls.Add(messageBox);
            Controls.Add(ChatNameLabel);
            Name = "MainForm";
            Text = "Главная";
            ((System.ComponentModel.ISupportInitialize)logoPicture).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label ChatNameLabel;
        private TextBox messageBox;
        private Label HelpLabel;
        private ComboBox comboBoxType;
        private Label label1;
        private Button sendButton;
        private RichTextBox loggerRichTextBox;
        private PictureBox logoPicture;
    }
}
