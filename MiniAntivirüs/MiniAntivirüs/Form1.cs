using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;
using System.Drawing;


namespace MiniAntivirus
{
    public class MainForm : Form
    {
        // UI
        private Button btnSelectFolder, btnScan;
        private Button btnStartProtection, btnStopProtection;
        private Button btnStartVirus, btnStopVirus;
        private TextBox txtFolder;
        private ListBox lstLog;

        // Gerçek zamanlı koruma
        private FileSystemWatcher watcher;

        // Virüs simülasyonu
        private System.Windows.Forms.Timer virusTimer;
        private int virusCounter = 0;
        private bool virusRunning = false;

        public MainForm()
        {
            InitializeUI();
        }


        private void InitializeUI()
        {
            Text = "Mini Antivirus";
            Width = 900;
            Height = 550;

            btnSelectFolder = new Button { Text = "Klasör Seç", Left = 10, Top = 10, Width = 100 };
            btnSelectFolder.Click += BtnSelectFolder_Click;

            txtFolder = new TextBox { Left = 120, Top = 12, Width = 500 };

            btnScan = new Button { Text = "Manuel Tara", Left = 630, Top = 10, Width = 120 };
            btnScan.Click += BtnScan_Click;

            btnStartProtection = new Button { Text = "Gerçek Zamanlı Başlat", Left = 10, Top = 45, Width = 180 };
            btnStartProtection.Click += BtnStartProtection_Click;

            btnStopProtection = new Button { Text = "Koruma Durdur", Left = 200, Top = 45, Width = 150 };
            btnStopProtection.Click += BtnStopProtection_Click;

            btnStartVirus = new Button { Text = "Virüs Başlat", Left = 370, Top = 45, Width = 120 };
            btnStartVirus.Click += BtnStartVirus_Click;

            btnStopVirus = new Button { Text = "Virüs Durdur", Left = 500, Top = 45, Width = 120 };
            btnStopVirus.Click += BtnStopVirus_Click;

            lstLog = new ListBox { Left = 10, Top = 85, Width = 860, Height = 420 };

            Controls.AddRange(new Control[]
            {
                btnSelectFolder, txtFolder, btnScan,
                btnStartProtection, btnStopProtection,
                btnStartVirus, btnStopVirus,
                lstLog
            });
        }

        // -------------------- KLASÖR SEÇ --------------------
        private void BtnSelectFolder_Click(object sender, EventArgs e)
        {
            using FolderBrowserDialog dialog = new FolderBrowserDialog();
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                txtFolder.Text = dialog.SelectedPath;
                Log($"Klasör seçildi: {txtFolder.Text}");
            }
        }

        // -------------------- MANUEL TARAMA --------------------
        private void BtnScan_Click(object sender, EventArgs e)
        {
            if (!Directory.Exists(txtFolder.Text))
            {
                MessageBox.Show("Geçerli bir klasör seçiniz.");
                return;
            }

            Log("Manuel tarama başladı...");
            foreach (var file in Directory.GetFiles(txtFolder.Text, "*.*", SearchOption.AllDirectories))
            {
                AnalyzeFile(file);
            }
            Log("Manuel tarama tamamlandı.");
        }

        // -------------------- GERÇEK ZAMANLI KORUMA --------------------
        private void BtnStartProtection_Click(object sender, EventArgs e)
        {
            if (!Directory.Exists(txtFolder.Text))
            {
                MessageBox.Show("Önce klasör seçiniz.");
                return;
            }

            watcher = new FileSystemWatcher(txtFolder.Text);
            watcher.Created += Watcher_Created;
            watcher.EnableRaisingEvents = true;

            Log("Gerçek zamanlı koruma AKTİF.");
        }

        private void BtnStopProtection_Click(object sender, EventArgs e)
        {
            watcher?.Dispose();
            watcher = null;
            Log("Gerçek zamanlı koruma DURDURULDU.");
        }

        private void Watcher_Created(object sender, FileSystemEventArgs e)
        {
            Invoke(new Action(() =>
            {
                Log($"[RT] Yeni dosya algılandı: {e.Name}");
                AnalyzeFile(e.FullPath);
            }));
        }

        // -------------------- VİRÜS SİMÜLASYONU --------------------
        private void BtnStartVirus_Click(object sender, EventArgs e)
        {
            if (!Directory.Exists(txtFolder.Text))
            {
                MessageBox.Show("Virüs simülasyonu için klasör seçiniz.");
                return;
            }

            if (virusRunning) return;

            virusTimer = new System.Windows.Forms.Timer();
            virusTimer.Interval = 2000;
            virusTimer.Tick += (s, args) => CreateVirusFile();
            virusTimer.Start();

            virusRunning = true;
            Log("Virüs simülasyonu BAŞLATILDI.");
        }

        private void BtnStopVirus_Click(object sender, EventArgs e)
        {
            virusTimer?.Dispose();
            virusRunning = false;
            Log("Virüs simülasyonu DURDURULDU.");
        }

        private void CreateVirusFile()
        {
            virusCounter++;
            string filePath = Path.Combine(txtFolder.Text, $"virus_copy_{virusCounter}.txt");

            File.WriteAllText(filePath,
                "This is a simulated malicious file.\n" +
                "simulated malicious activity\n" +
                DateTime.Now);

            Log($"[VİRÜS] Dosya üretildi: {Path.GetFileName(filePath)}");
        }

        // -------------------- DOSYA ANALİZİ --------------------
        private void AnalyzeFile(string filePath)
        {
            string fileName = Path.GetFileName(filePath);
            bool threatDetected = false;

            if (fileName.StartsWith("virus_copy_", StringComparison.OrdinalIgnoreCase))
            {
                Log($"[TEHLİKE] Şüpheli dosya adı: {fileName}");
                threatDetected = true;
            }

            try
            {
                string content = File.ReadAllText(filePath);
                if (content.Contains("simulated malicious"))
                {
                    Log($"[TEHLİKE] Şüpheli içerik tespit edildi: {fileName}");
                    threatDetected = true;
                }
            }
            catch
            {
                Log($"[BİLGİ] Dosya okunamadı: {fileName}");
            }

            if (threatDetected)
            {
                HandleThreat(filePath);
                return;
            }

            Log($"[TEMİZ] {fileName}");
        }

        // -------------------- TEHDİT MÜDAHALESİ --------------------
        private void HandleThreat(string filePath)
        {
            if (virusRunning)
            {
                virusTimer?.Dispose();
                virusRunning = false;
                Log("[AKSİYON] Virüs simülasyonu durduruldu.");
            }

            File.Delete(filePath);
            Log($"[AKSİYON] Zararlı dosya silindi: {Path.GetFileName(filePath)}");
        }

        // -------------------- LOG --------------------
        private void Log(string message)
        {
            lstLog.Items.Add($"{DateTime.Now:HH:mm:ss} - {message}");
            lstLog.TopIndex = lstLog.Items.Count - 1;
        }

        private void InitializeComponent()
        {

        }
    }
}
