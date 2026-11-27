namespace YMH219.KeyEventLogger;

public partial class Form1 : Form
{
    private readonly ListBox eventList = new();
    private readonly Label statusLabel = new();
    private readonly Button startButton = new();
    private readonly Button stopButton = new();
    private readonly Button clearButton = new();
    private readonly Button saveButton = new();
    private bool isRecording;

    public Form1()
    {
        InitializeComponent();
        BuildInterface();
        KeyPreview = true;
        KeyDown += Form1_KeyDown;
        SetRecordingState(false);
    }

    private void BuildInterface()
    {
        Text = "YMH219 - Key Event Logger (Eğitsel)";
        ClientSize = new Size(780, 560);
        MinimumSize = new Size(700, 480);
        StartPosition = FormStartPosition.CenterScreen;

        var header = new Panel
        {
            Dock = DockStyle.Top,
            Height = 95,
            BackColor = Color.FromArgb(35, 55, 80)
        };

        var titleLabel = new Label
        {
            AutoSize = true,
            Text = "Klavye Olayları - Eğitim Uygulaması",
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 16, FontStyle.Bold),
            Location = new Point(20, 12)
        };

        var infoLabel = new Label
        {
            AutoSize = true,
            Text = "Yalnızca bu pencere aktifken basılan tuşlar gösterilir.",
            ForeColor = Color.Gainsboro,
            Location = new Point(22, 50)
        };

        statusLabel.AutoSize = true;
        statusLabel.Font = new Font("Segoe UI", 10, FontStyle.Bold);
        statusLabel.Location = new Point(575, 22);

        header.Controls.AddRange([titleLabel, infoLabel, statusLabel]);

        var controlsPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 55,
            Padding = new Padding(12, 10, 12, 5),
            BackColor = Color.FromArgb(238, 242, 247)
        };

        ConfigureButton(startButton, "Başlat", Color.SeaGreen);
        ConfigureButton(stopButton, "Durdur", Color.IndianRed);
        ConfigureButton(clearButton, "Temizle", Color.SteelBlue);
        ConfigureButton(saveButton, "TXT Kaydet", Color.DarkGoldenrod);
        startButton.Click += (_, _) => SetRecordingState(true);
        stopButton.Click += (_, _) => SetRecordingState(false);
        clearButton.Click += (_, _) => eventList.Items.Clear();
        saveButton.Click += SaveButton_Click;
        controlsPanel.Controls.AddRange([startButton, stopButton, clearButton, saveButton]);

        eventList.Dock = DockStyle.Fill;
        eventList.Font = new Font("Consolas", 11);
        eventList.IntegralHeight = false;
        eventList.HorizontalScrollbar = true;
        eventList.BackColor = Color.White;

        Controls.Add(eventList);
        Controls.Add(controlsPanel);
        Controls.Add(header);
    }

    private static void ConfigureButton(Button button, string text, Color color)
    {
        button.Text = text;
        button.AutoSize = true;
        button.Height = 32;
        button.Padding = new Padding(10, 0, 10, 0);
        button.BackColor = color;
        button.ForeColor = Color.White;
        button.FlatStyle = FlatStyle.Flat;
    }

    private void Form1_KeyDown(object? sender, KeyEventArgs e)
    {
        if (!isRecording) return;

        var timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");
        eventList.Items.Add($"{timestamp}  |  {e.KeyCode}  |  Modifiers: {e.Modifiers}");
        eventList.TopIndex = eventList.Items.Count - 1;
    }

    private void SetRecordingState(bool recording)
    {
        isRecording = recording;
        statusLabel.Text = recording ? "● KAYIT AKTİF" : "● KAYIT DURDU";
        statusLabel.ForeColor = recording ? Color.LightGreen : Color.LightCoral;
        startButton.Enabled = !recording;
        stopButton.Enabled = recording;
        ActiveControl = null;
        Focus();
    }

    private void SaveButton_Click(object? sender, EventArgs e)
    {
        using var dialog = new SaveFileDialog
        {
            Filter = "Metin dosyası (*.txt)|*.txt|Tüm dosyalar (*.*)|*.*",
            FileName = $"key-events-{DateTime.Now:yyyyMMdd-HHmmss}.txt",
            Title = "Kayıtları TXT olarak kaydet"
        };

        if (dialog.ShowDialog(this) != DialogResult.OK) return;

        try
        {
            File.WriteAllLines(dialog.FileName, eventList.Items.Cast<string>());
            MessageBox.Show(this, "Kayıtlar başarıyla kaydedildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (IOException exception)
        {
            MessageBox.Show(this, $"Dosya kaydedilemedi: {exception.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
