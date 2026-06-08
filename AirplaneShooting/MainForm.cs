using System;
using System.Drawing;
using System.IO;
using System.Net;
using System.Windows.Forms;

namespace AirplaneShooting
{
    public class BufferedPanel : Panel
    {
        public BufferedPanel()
        {
            DoubleBuffered = true;
        }
    }

    public class GamePanel : BufferedPanel
    {
        public GamePanel()
        {
            BackColor = Color.Black;
        }
    }

    public partial class MainForm : Form
    {
        public GameEngine GameEngine { get; private set; }
        public NetworkManager NetworkManager { get; private set; }
        public GamePanel GamePanel { get { return panelGame; } }

        private const string HighScoreFile = "highscore.txt";
        private float starOffset = 0;
        private Random starRand = new Random();
        private Point[] stars;
        private Point[] largeMenuStars;
        private Timer clientInputTimer;
        private Timer connectionTimeoutTimer;
        private Label lblError;
        private DateTime lastNetReceiveTime;
        private DateTime lastClientInputTime;
        private bool localKeyW, localKeyA, localKeyS, localKeyD, localKeySpace;

        public MainForm()
        {
            InitializeComponent();
            GameEngine = new GameEngine(this);
            NetworkManager = new NetworkManager(this);
            this.KeyPreview = true;
            this.KeyDown += OnKeyDown;
            this.KeyUp += OnKeyUp;
            panelGame.Paint += OnGamePanelPaint;
            panelMainMenu.Paint += OnMainMenuPaint;
            stars = GenerateStars(60);
            largeMenuStars = GenerateStars(25);
            LoadHighScore();

            lblError = new Label();
            lblError.Font = FontLoader.CreatePixelFont(18);
            lblError.ForeColor = Color.Red;
            lblError.Size = new Size(400, 35);
            lblError.Location = new Point(312, 548);
            lblError.TextAlign = ContentAlignment.MiddleCenter;
            lblError.Visible = false;
            panelRoomSetting.Controls.Add(lblError);

            clientInputTimer = new Timer();
            clientInputTimer.Interval = 16;
            clientInputTimer.Tick += OnClientInputTick;

            connectionTimeoutTimer = new Timer();
            connectionTimeoutTimer.Interval = 5000;
            connectionTimeoutTimer.Tick += OnConnectionTimeout;

            GameEngine.OnUpdated += OnGameEngineUpdated;
            NetworkManager.OnClientJoined += OnNetClientJoined;
            NetworkManager.OnJoinAccepted += OnNetJoinAccepted;
            NetworkManager.OnGameStateData += OnNetGameStateReceived;
            NetworkManager.OnInputReceived += OnNetInputReceived;
            NetworkManager.OnDisconnected += OnNetDisconnected;
        }

        private Point[] GenerateStars(int count)
        {
            var pts = new Point[count];
            for (int i = 0; i < count; i++)
                pts[i] = new Point(starRand.Next(this.ClientSize.Width), starRand.Next(this.ClientSize.Height));
            return pts;
        }

        private void LoadHighScore()
        {
            try
            {
                if (File.Exists(HighScoreFile))
                {
                    string text = File.ReadAllText(HighScoreFile);
                    if (int.TryParse(text.Trim(), out int hs))
                        lblHighScoreValue.Text = hs.ToString();
                }
            }
            catch { }
        }

        private void SaveHighScore(int score)
        {
            try
            {
                int current = 0;
                if (File.Exists(HighScoreFile))
                    int.TryParse(File.ReadAllText(HighScoreFile).Trim(), out current);
                if (score > current)
                    File.WriteAllText(HighScoreFile, score.ToString());
            }
            catch { }
        }

        public void SwitchToPanel(Panel panel)
        {
            SuspendLayout();
            panel.Visible = true;
            panel.BringToFront();
            panelMainMenu.Visible = (panel == panelMainMenu);
            panelRoomSetting.Visible = (panel == panelRoomSetting);
            panelGame.Visible = (panel == panelGame);
            ResumeLayout();
        }

        public void InvalidateGamePanel()
        {
            if (panelGame.Visible)
                panelGame.Invalidate();
        }

        private void OnMainMenuPaint(object sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            // Gradient background (60-30-10: 60% dominant)
            using (var bg = new System.Drawing.Drawing2D.LinearGradientBrush(
                new Point(0, 0), new Point(0, this.ClientSize.Height),
                Color.FromArgb(10, 10, 34), Color.FromArgb(25, 12, 55)))
                g.FillRectangle(bg, 0, 0, this.ClientSize.Width, this.ClientSize.Height);

            starOffset += 0.5f;
            if (starOffset > this.ClientSize.Height) starOffset -= this.ClientSize.Height;

            // Small stars (slow)
            foreach (var pt in stars)
            {
                float y = (pt.Y + starOffset) % this.ClientSize.Height;
                int bright = 60 + (pt.X % 100);
                using (var brush = new SolidBrush(Color.FromArgb(bright, bright, bright)))
                    g.FillRectangle(brush, pt.X, y, 1, 1);
            }
            // Large stars (fast)
            foreach (var pt in largeMenuStars)
            {
                float y = (pt.Y + starOffset * 2) % this.ClientSize.Height;
                int bright = 150 + (pt.X % 80);
                using (var brush = new SolidBrush(Color.FromArgb(bright, bright, bright)))
                    g.FillRectangle(brush, pt.X, y, 2, 2);
            }
        }

        private void OnGamePanelPaint(object sender, PaintEventArgs e)
        {
            GameEngine.Render(e.Graphics);
        }

        private void OnKeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                if (GameEngine.State.IsGameOver || GameEngine.IsDisconnected)
                {
                    if (GameEngine.State.IsGameOver)
                        SaveHighScore(GameEngine.State.Players[0].Score);
                    connectionTimeoutTimer.Stop();
                    GameEngine.Stop();
                    clientInputTimer.Stop();
                    NetworkManager.Stop();
                    LoadHighScore();
                    this.ClientSize = new Size(GameEngine.GameWidth, GameEngine.GameHeight);
                    GameEngine.SetGameWidth(GameEngine.GameWidth);
                    SwitchToPanel(panelMainMenu);
                    return;
                }
            }
            GameEngine.SetKeyState(e.KeyCode, true);
            switch (e.KeyCode)
            {
                case Keys.W: localKeyW = true; break;
                case Keys.A: localKeyA = true; break;
                case Keys.S: localKeyS = true; break;
                case Keys.D: localKeyD = true; break;
                case Keys.Space: localKeySpace = true; break;
            }
            e.Handled = true;
        }

        private void OnKeyUp(object sender, KeyEventArgs e)
        {
            GameEngine.SetKeyState(e.KeyCode, false);
            switch (e.KeyCode)
            {
                case Keys.W: localKeyW = false; break;
                case Keys.A: localKeyA = false; break;
                case Keys.S: localKeyS = false; break;
                case Keys.D: localKeyD = false; break;
                case Keys.Space: localKeySpace = false; break;
            }
            e.Handled = true;
        }

        private void BtnSinglePlayer_Click(object sender, EventArgs e)
        {
            this.ClientSize = new Size(GameEngine.SinglePlayerWidth, GameEngine.GameHeight);
            GameEngine.SetGameWidth(GameEngine.SinglePlayerWidth);
            SwitchToPanel(panelGame);
            GameEngine.Start();
        }

        private void BtnTwoPlayer_Click(object sender, EventArgs e)
        {
            SwitchToPanel(panelRoomSetting);
        }

        private void RbHost_CheckedChanged(object sender, EventArgs e)
        {
            bool isHost = rbHost.Checked;
            lblLocalIP.Visible = isHost;
            lblLocalIPValue.Visible = isHost;
            txtHostIP.Visible = !isHost;
            lblHostIP.Visible = !isHost;

            if (isHost)
            {
                try
                {
                    var host = Dns.GetHostEntry(Dns.GetHostName());
                    foreach (var ip in host.AddressList)
                    {
                        if (ip.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)
                        {
                            lblLocalIPValue.Text = ip.ToString();
                            break;
                        }
                    }
                }
                catch
                {
                    lblLocalIPValue.Text = "127.0.0.1";
                }
            }
        }

        private void SetConnectingState(bool connecting)
        {
            btnSubmit.Visible = !connecting;
            btnCancel.Visible = connecting;
        }

        private void BtnSubmit_Click(object sender, EventArgs e)
        {
            lblError.Visible = false;

            if (!int.TryParse(txtPort.Text, out int port) || port < 1024 || port > 65535)
            {
                ShowError("Invalid port. Use 1024-65535.");
                return;
            }

            if (rbHost.Checked)
            {
                lblConnecting.Text = "Waiting for client...";
                lblConnecting.Visible = true;
                btnSubmit.Enabled = false;
                SetConnectingState(true);
                NetworkManager.StartHost(port);
            }
            else if (rbClient.Checked)
            {
                string hostIP = txtHostIP.Text.Trim();
                if (string.IsNullOrEmpty(hostIP))
                {
                    ShowError("Please enter Host IP address.");
                    return;
                }
                if (!System.Net.IPAddress.TryParse(hostIP, out _))
                {
                    ShowError("Invalid IP address format.");
                    return;
                }

                lblConnecting.Text = "Connecting...";
                lblConnecting.Visible = true;
                btnSubmit.Enabled = false;
                SetConnectingState(true);
                NetworkManager.StartClient(hostIP, port);
                connectionTimeoutTimer.Start();
            }
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            connectionTimeoutTimer.Stop();
            lblConnecting.Visible = false;
            btnSubmit.Enabled = true;
            SetConnectingState(false);
            NetworkManager.Stop();
        }

        private void ShowError(string message)
        {
            lblError.Text = message;
            lblError.Visible = true;
        }

        private void OnConnectionTimeout(object sender, EventArgs e)
        {
            connectionTimeoutTimer.Stop();
            if (!NetworkManager.IsConnected)
            {
                ShowError("Connection failed. No host responding.");
                lblConnecting.Visible = false;
                btnSubmit.Enabled = true;
                SetConnectingState(false);
                NetworkManager.Stop();
            }
        }

        private void OnGameEngineUpdated()
        {
            if (NetworkManager.IsHost && NetworkManager.IsConnected)
            {
                if (!GameEngine.IsDisconnected && (DateTime.Now - lastClientInputTime).TotalSeconds > 2)
                    GameEngine.IsDisconnected = true;

                byte[] data = NetworkManager.SerializeGameState(GameEngine.State);
                NetworkManager.SendGameState(data);
            }
        }

        private void OnClientInputTick(object sender, EventArgs e)
        {
            byte flags = NetworkManager.SerializeInput(localKeyW, localKeyA, localKeyS, localKeyD, localKeySpace);
            NetworkManager.SendInput(flags);

            if ((DateTime.Now - lastNetReceiveTime).TotalSeconds > 2)
            {
                GameEngine.IsDisconnected = true;
                clientInputTimer.Stop();
            }
        }

        private void OnNetClientJoined(int playerID, int lives)
        {
            lblConnecting.Visible = false;
            btnSubmit.Enabled = true;
            GameEngine.IsHostMode = true;
            GameEngine.IsDisconnected = false;
            GameEngine.AddClientPlayer();
            lastClientInputTime = DateTime.Now;
            SwitchToPanel(panelGame);
            GameEngine.Start();
        }

        private void OnNetJoinAccepted()
        {
            connectionTimeoutTimer.Stop();
            lblConnecting.Visible = false;
            btnSubmit.Enabled = true;
            GameEngine.IsHostMode = false;
            lastNetReceiveTime = DateTime.Now;
            SwitchToPanel(panelGame);
            clientInputTimer.Start();
        }

        private void OnNetGameStateReceived(byte[] data)
        {
            lastNetReceiveTime = DateTime.Now;
            GameEngine.IsDisconnected = false;
            var received = NetworkManager.DeserializeGameState(data);
            GameEngine.ApplyReceivedState(received);
            this.InvalidateGamePanel();
        }

        private void OnNetInputReceived(byte keyFlags)
        {
            lastClientInputTime = DateTime.Now;
            GameEngine.SetClientInput(keyFlags);
        }

        private void OnNetDisconnected()
        {
            connectionTimeoutTimer.Stop();
            lblConnecting.Visible = false;
            btnSubmit.Enabled = true;
            SetConnectingState(false);
            GameEngine.IsDisconnected = true;
            clientInputTimer.Stop();
        }

        private void BtnBack_Click(object sender, EventArgs e)
        {
            connectionTimeoutTimer.Stop();
            lblError.Visible = false;
            SetConnectingState(false);
            GameEngine.Stop();
            clientInputTimer.Stop();
            NetworkManager.Stop();
            this.ClientSize = new Size(GameEngine.GameWidth, GameEngine.GameHeight);
            GameEngine.SetGameWidth(GameEngine.GameWidth);
            SwitchToPanel(panelMainMenu);
        }
    }
}
