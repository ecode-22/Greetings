using System;
using System.Drawing;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;

namespace Greetings
{
    public class MainForm : Form
    {
        private Label promptLabel;
        private TextBox nameTextBox;
        private Button greetButton;

        public MainForm()
        {
            Text = "Greeting App";
            ClientSize = new Size(360, 120);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;

            promptLabel = new Label { Text = "Enter your name:", Location = new Point(12, 18), AutoSize = true };
            nameTextBox = new TextBox { Location = new Point(120, 14), Width = 220 };
            greetButton = new Button { Text = "Greet", Location = new Point(240, 50), Width = 100 };

            greetButton.Click += GreetButton_Click;
            nameTextBox.KeyDown += NameTextBox_KeyDown;

            Controls.AddRange(new Control[] { promptLabel, nameTextBox, greetButton });
        }

        private void NameTextBox_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                ShowGreeting();
            }
        }

        private void GreetButton_Click(object? sender, EventArgs e) => ShowGreeting();

        private void ShowGreeting()
        {
            var name = nameTextBox.Text?.Trim();
            if (string.IsNullOrEmpty(name))
                MessageBox.Show("Please enter your name.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
            else
                MessageBox.Show($"Hello, {name}!", Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}