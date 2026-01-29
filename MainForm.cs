using System;
using System.Windows.Forms;

namespace AssistantDesktop
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }
        private void sendButton_Click(object sender, EventArgs e)
        {
            SendMessageFromInput();
        }

        private void SendMessageFromInput()
        {
            var input = inputTextBox.Text.Trim();
            if (string.IsNullOrEmpty(input))
            {
                statusLabel.Text = "请输入消息后发送。";
                return;
            }

            AppendChat("你: ", input);
            inputTextBox.Clear();
            statusLabel.Text = "正在生成回复...";

            // 简单示例回复逻辑 — 可替换为实际 AI 调用
            string reply;
            if (input.Contains("你好") || input.Contains("Hello") || input.Contains("hello"))
            {
                reply = "你好，我是桌面助理（C# 版）。这是一个最小示例。";
            }
            else
            {
                reply = "抱歉，我目前只能演示简单回复。";
            }

            AppendChat("助理: ", reply);
            statusLabel.Text = "就绪";
        }

        private void AppendChat(string who, string text)
        {
            if (string.IsNullOrEmpty(text)) return;
            chatHistory.SelectionStart = chatHistory.TextLength;
            chatHistory.SelectionColor = System.Drawing.Color.Blue;
            chatHistory.AppendText(who);
            chatHistory.SelectionColor = System.Drawing.Color.Black;
            chatHistory.AppendText(text + "\n\n");
            chatHistory.ScrollToCaret();
        }

        private void inputTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && !e.Shift)
            {
                e.SuppressKeyPress = true;
                SendMessageFromInput();
            }
        }
    }
}
