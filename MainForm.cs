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
            var input = inputTextBox.Text.Trim();
            if (string.IsNullOrEmpty(input))
            {
                responseLabel.Text = "请输入问题。";
                return;
            }

            if (input.Contains("你好") || input.Contains("Hello") || input.Contains("hello"))
            {
                responseLabel.Text = "你好，我是桌面助理（C# 版）。\n这是一个最小示例。";
            }
            else
            {
                responseLabel.Text = "抱歉，我只能演示简单问候。";
            }
        }
    }
}
