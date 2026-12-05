using System;
using System.Drawing;
using System.Windows.Forms;

namespace Tipid
{
    public class RoundedInputBox : RoundedPanel
    {
        private readonly TextBox _textBox;
        private readonly Button _eyeButton;
        private bool _isPassword = false;
        private bool _revealed = false;

        public string TextValue
        {
            get => _textBox.Text;
            set => _textBox.Text = value;
        }

        public string Placeholder
        {
            get => _textBox.PlaceholderText;
            set => _textBox.PlaceholderText = value;
        }

        public bool IsPassword
        {
            get => _isPassword;
            set
            {
                _isPassword = value;
                _eyeButton.Visible = value;
                _textBox.UseSystemPasswordChar = value && !_revealed;
            }
        }

        public RoundedInputBox()
        {
            BorderRadius = 10;
            BorderSize = 1;
            BorderColor = Color.FromArgb(209, 213, 219);
            BackColor = Color.FromArgb(229, 231, 235);
            Padding = new Padding(12, 8, 10, 8);
            Size = new Size(340, 42);

            _eyeButton = new Button
            {
                Dock = DockStyle.Right,
                Width = 34,
                FlatStyle = FlatStyle.Flat,
                Text = "👁",
                Font = new Font("Segoe UI", 10F),
                ForeColor = Color.FromArgb(75, 85, 99),
                BackColor = Color.Transparent,
                Cursor = Cursors.Hand,
                Visible = false
            };
            _eyeButton.FlatAppearance.BorderSize = 0;
            _eyeButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(209, 213, 219);
            _eyeButton.Click += (s, e) =>
            {
                _revealed = !_revealed;
                _textBox.UseSystemPasswordChar = _isPassword && !_revealed;
                _eyeButton.Text = _revealed ? "🙈" : "👁";
            };

            _textBox = new TextBox
            {
                Dock = DockStyle.Fill,
                BorderStyle = BorderStyle.None,
                BackColor = Color.FromArgb(229, 231, 235),
                ForeColor = Color.FromArgb(17, 24, 39),
                Font = new Font("Segoe UI", 10.5F),
                Margin = new Padding(0, 4, 0, 0)
            };

            Controls.Add(_textBox);
            Controls.Add(_eyeButton);
        }
    }
}