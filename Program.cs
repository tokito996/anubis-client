
using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

ApplicationConfiguration.Initialize();

for (int i = 1; i <= 5000; i++)
{
    var window = new Form
    {
        Text = $"Anubis Client #{i}",
        Size = new Size(420, 220),
        StartPosition = FormStartPosition.CenterScreen,
        TopMost = true
    };

    var message = new Label
    {
        Text = $"Anubis Client — Fenêtre {i}/5000",
        Dock = DockStyle.Fill,
        TextAlign = ContentAlignment.MiddleCenter,
        Font = new Font("Arial", 16, FontStyle.Bold)
    };

    var close = new Button
    {
        Text = "Nktm",
        Dock = DockStyle.Bottom,
        Height = 45
    };

    close.Click += (_, _) => window.Close();
    window.Controls.Add(message);
    window.Controls.Add(close);

    window.Show();
    await Task.Delay(100);
}
Application.Run();
