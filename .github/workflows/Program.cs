
using System;
using System.Drawing;
using System.Windows.Forms;

ApplicationConfiguration.Initialize();

var window = new Form
{
    Text = "Anubis Client",
    Size = new Size(420, 220),
    StartPosition = FormStartPosition.CenterScreen,
    TopMost = true
};

var message = new Label
{
    Text = "Anubis Client",
    Dock = DockStyle.Fill,
    TextAlign = ContentAlignment.MiddleCenter,
    Font = new Font("Arial", 26, FontStyle.Bold)
};

var close = new Button
{
    Text = "Nktm",
    Dock = DockStyle.Bottom,
    Height = 5000
};

close.Click += (_, _) => window.Close();
window.Controls.Add(message);
window.Controls.Add(close);

Application.Run(window);
