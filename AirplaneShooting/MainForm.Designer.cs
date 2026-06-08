using System.Drawing;
using System.Windows.Forms;

namespace AirplaneShooting
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        private Panel panelMainMenu;
        private Panel panelRoomSetting;
        private GamePanel panelGame;
        private Label lblTitle;
        private Button btnSinglePlayer;
        private Button btnTwoPlayer;
        private Label lblHighScore;
        private Label lblHighScoreValue;
        private Label lblRoomTitle;
        private RadioButton rbHost;
        private RadioButton rbClient;
        private Label lblPort;
        private TextBox txtPort;
        private Label lblLocalIP;
        private Label lblLocalIPValue;
        private Label lblHostIP;
        private TextBox txtHostIP;
        private Button btnSubmit;
        private Button btnCancel;
        private Button btnBack;
        private Label lblConnecting;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();

            this.ClientSize = new Size(1024, 768);
            this.Text = "銀河前線";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.DoubleBuffered = true;

            // panelMainMenu
            this.panelMainMenu = new BufferedPanel();
            this.panelMainMenu.Dock = DockStyle.Fill;
            this.panelMainMenu.BackColor = Color.FromArgb(10, 10, 34);

            this.lblTitle = new Label();
            this.lblTitle.Text = "銀河前線";
            this.lblTitle.Font = FontLoader.CreatePixelFont(36);
            this.lblTitle.ForeColor = Color.FromArgb(0, 212, 255);
            this.lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            this.lblTitle.Size = new Size(600, 120);
            this.lblTitle.Location = new Point(212, 140);
            this.lblTitle.BackColor = Color.Transparent;
            this.panelMainMenu.Controls.Add(this.lblTitle);

            this.btnSinglePlayer = new Button();
            this.btnSinglePlayer.Text = "Single Player";
            this.btnSinglePlayer.Font = FontLoader.CreatePixelFont(24);
            this.btnSinglePlayer.Size = new Size(220, 55);
            this.btnSinglePlayer.Location = new Point(402, 305);
            this.btnSinglePlayer.FlatStyle = FlatStyle.Flat;
            this.btnSinglePlayer.BackColor = Color.FromArgb(15, 20, 45);
            this.btnSinglePlayer.ForeColor = Color.FromArgb(192, 200, 216);
            this.btnSinglePlayer.FlatAppearance.BorderColor = Color.FromArgb(0, 212, 255);
            this.btnSinglePlayer.FlatAppearance.BorderSize = 1;
            this.btnSinglePlayer.FlatAppearance.MouseOverBackColor = Color.FromArgb(20, 35, 65);
            this.btnSinglePlayer.Click += new System.EventHandler(this.BtnSinglePlayer_Click);
            this.panelMainMenu.Controls.Add(this.btnSinglePlayer);

            this.btnTwoPlayer = new Button();
            this.btnTwoPlayer.Text = "2 Player";
            this.btnTwoPlayer.Font = FontLoader.CreatePixelFont(24);
            this.btnTwoPlayer.Size = new Size(220, 55);
            this.btnTwoPlayer.Location = new Point(402, 375);
            this.btnTwoPlayer.FlatStyle = FlatStyle.Flat;
            this.btnTwoPlayer.BackColor = Color.FromArgb(15, 20, 45);
            this.btnTwoPlayer.ForeColor = Color.FromArgb(192, 200, 216);
            this.btnTwoPlayer.FlatAppearance.BorderColor = Color.FromArgb(0, 212, 255);
            this.btnTwoPlayer.FlatAppearance.BorderSize = 1;
            this.btnTwoPlayer.FlatAppearance.MouseOverBackColor = Color.FromArgb(20, 35, 65);
            this.btnTwoPlayer.Click += new System.EventHandler(this.BtnTwoPlayer_Click);
            this.panelMainMenu.Controls.Add(this.btnTwoPlayer);

            this.lblHighScore = new Label();
            this.lblHighScore.Text = "High Score:";
            this.lblHighScore.Font = FontLoader.CreatePixelFont(36);
            this.lblHighScore.ForeColor = Color.FromArgb(0, 212, 255);
            this.lblHighScore.Size = new Size(300, 60);
            this.lblHighScore.Location = new Point(262, 450);
            this.lblHighScore.TextAlign = ContentAlignment.MiddleRight;
            this.lblHighScore.BackColor = Color.Transparent;
            this.panelMainMenu.Controls.Add(this.lblHighScore);

            this.lblHighScoreValue = new Label();
            this.lblHighScoreValue.Text = "0";
            this.lblHighScoreValue.Font = FontLoader.CreatePixelFont(36);
            this.lblHighScoreValue.ForeColor = Color.FromArgb(0, 255, 136);
            this.lblHighScoreValue.TextAlign = ContentAlignment.MiddleLeft;
            this.lblHighScoreValue.Size = new Size(200, 60);
            this.lblHighScoreValue.Location = new Point(562, 450);
            this.lblHighScoreValue.BackColor = Color.Transparent;
            this.panelMainMenu.Controls.Add(this.lblHighScoreValue);

            // panelRoomSetting
            this.panelRoomSetting = new BufferedPanel();
            this.panelRoomSetting.Dock = DockStyle.Fill;
            this.panelRoomSetting.BackColor = Color.FromArgb(10, 10, 34);
            this.panelRoomSetting.Visible = false;

            this.lblRoomTitle = new Label();
            this.lblRoomTitle.Text = "連線設定";
            this.lblRoomTitle.Font = FontLoader.CreatePixelFont(36);
            this.lblRoomTitle.ForeColor = Color.FromArgb(0, 212, 255);
            this.lblRoomTitle.TextAlign = ContentAlignment.MiddleCenter;
            this.lblRoomTitle.Size = new Size(400, 60);
            this.lblRoomTitle.Location = new Point(312, 100);
            this.lblRoomTitle.BackColor = Color.Transparent;
            this.panelRoomSetting.Controls.Add(this.lblRoomTitle);

            this.rbHost = new RadioButton();
            this.rbHost.Text = "Host";
            this.rbHost.Font = FontLoader.CreatePixelFont(18);
            this.rbHost.ForeColor = Color.FromArgb(192, 200, 216);
            this.rbHost.Size = new Size(100, 35);
            this.rbHost.Location = new Point(402, 200);
            this.rbHost.CheckedChanged += new System.EventHandler(this.RbHost_CheckedChanged);
            this.panelRoomSetting.Controls.Add(this.rbHost);

            this.rbClient = new RadioButton();
            this.rbClient.Text = "Client";
            this.rbClient.Font = FontLoader.CreatePixelFont(18);
            this.rbClient.ForeColor = Color.FromArgb(192, 200, 216);
            this.rbClient.Size = new Size(100, 35);
            this.rbClient.Location = new Point(522, 200);
            this.panelRoomSetting.Controls.Add(this.rbClient);

            this.lblPort = new Label();
            this.lblPort.Text = "Port:";
            this.lblPort.Font = FontLoader.CreatePixelFont(18);
            this.lblPort.ForeColor = Color.FromArgb(192, 200, 216);
            this.lblPort.Size = new Size(80, 35);
            this.lblPort.Location = new Point(362, 258);
            this.lblPort.TextAlign = ContentAlignment.MiddleRight;
            this.panelRoomSetting.Controls.Add(this.lblPort);

            this.txtPort = new TextBox();
            this.txtPort.Text = "8888";
            this.txtPort.Font = FontLoader.CreatePixelFont(18);
            this.txtPort.Size = new Size(150, 35);
            this.txtPort.Location = new Point(450, 258);
            this.txtPort.BackColor = Color.FromArgb(8, 12, 30);
            this.txtPort.ForeColor = Color.FromArgb(0, 212, 255);
            this.txtPort.BorderStyle = BorderStyle.FixedSingle;
            this.panelRoomSetting.Controls.Add(this.txtPort);

            this.lblLocalIP = new Label();
            this.lblLocalIP.Text = "Local IP:";
            this.lblLocalIP.Font = FontLoader.CreatePixelFont(18);
            this.lblLocalIP.ForeColor = Color.FromArgb(192, 200, 216);
            this.lblLocalIP.Size = new Size(80, 35);
            this.lblLocalIP.Location = new Point(362, 310);
            this.lblLocalIP.TextAlign = ContentAlignment.MiddleRight;
            this.lblLocalIP.Visible = false;
            this.panelRoomSetting.Controls.Add(this.lblLocalIP);

            this.lblLocalIPValue = new Label();
            this.lblLocalIPValue.Text = "192.168.x.x";
            this.lblLocalIPValue.Font = FontLoader.CreatePixelFont(18);
            this.lblLocalIPValue.ForeColor = Color.FromArgb(0, 212, 255);
            this.lblLocalIPValue.Size = new Size(200, 35);
            this.lblLocalIPValue.Location = new Point(450, 310);
            this.lblLocalIPValue.Visible = false;
            this.panelRoomSetting.Controls.Add(this.lblLocalIPValue);

            this.lblHostIP = new Label();
            this.lblHostIP.Text = "Host IP:";
            this.lblHostIP.Font = FontLoader.CreatePixelFont(18);
            this.lblHostIP.ForeColor = Color.FromArgb(192, 200, 216);
            this.lblHostIP.Size = new Size(80, 35);
            this.lblHostIP.Location = new Point(362, 310);
            this.lblHostIP.TextAlign = ContentAlignment.MiddleRight;
            this.lblHostIP.Visible = false;
            this.panelRoomSetting.Controls.Add(this.lblHostIP);

            this.txtHostIP = new TextBox();
            this.txtHostIP.Text = "";
            this.txtHostIP.Font = FontLoader.CreatePixelFont(18);
            this.txtHostIP.Size = new Size(200, 35);
            this.txtHostIP.Location = new Point(450, 310);
            this.txtHostIP.Visible = false;
            this.txtHostIP.BackColor = Color.FromArgb(8, 12, 30);
            this.txtHostIP.ForeColor = Color.FromArgb(0, 212, 255);
            this.txtHostIP.BorderStyle = BorderStyle.FixedSingle;
            this.panelRoomSetting.Controls.Add(this.txtHostIP);

            this.btnSubmit = new Button();
            this.btnSubmit.Text = "Submit";
            this.btnSubmit.Font = FontLoader.CreatePixelFont(24);
            this.btnSubmit.Size = new Size(200, 55);
            this.btnSubmit.Location = new Point(412, 385);
            this.btnSubmit.FlatStyle = FlatStyle.Flat;
            this.btnSubmit.BackColor = Color.FromArgb(15, 20, 45);
            this.btnSubmit.ForeColor = Color.FromArgb(192, 200, 216);
            this.btnSubmit.FlatAppearance.BorderColor = Color.FromArgb(0, 212, 255);
            this.btnSubmit.FlatAppearance.BorderSize = 1;
            this.btnSubmit.FlatAppearance.MouseOverBackColor = Color.FromArgb(20, 35, 65);
            this.btnSubmit.Click += new System.EventHandler(this.BtnSubmit_Click);
            this.panelRoomSetting.Controls.Add(this.btnSubmit);

            this.btnCancel = new Button();
            this.btnCancel.Text = "Cancel";
            this.btnCancel.Font = FontLoader.CreatePixelFont(24);
            this.btnCancel.Size = new Size(200, 55);
            this.btnCancel.Location = new Point(412, 385);
            this.btnCancel.FlatStyle = FlatStyle.Flat;
            this.btnCancel.BackColor = Color.FromArgb(45, 15, 15);
            this.btnCancel.ForeColor = Color.FromArgb(255, 160, 160);
            this.btnCancel.FlatAppearance.BorderColor = Color.FromArgb(255, 80, 80);
            this.btnCancel.FlatAppearance.BorderSize = 1;
            this.btnCancel.FlatAppearance.MouseOverBackColor = Color.FromArgb(65, 20, 20);
            this.btnCancel.Visible = false;
            this.btnCancel.Click += new System.EventHandler(this.BtnCancel_Click);
            this.panelRoomSetting.Controls.Add(this.btnCancel);

            this.btnBack = new Button();
            this.btnBack.Text = "Back";
            this.btnBack.Font = FontLoader.CreatePixelFont(24);
            this.btnBack.Size = new Size(120, 45);
            this.btnBack.Location = new Point(452, 465);
            this.btnBack.FlatStyle = FlatStyle.Flat;
            this.btnBack.BackColor = Color.FromArgb(15, 20, 45);
            this.btnBack.ForeColor = Color.FromArgb(192, 200, 216);
            this.btnBack.FlatAppearance.BorderColor = Color.FromArgb(0, 212, 255);
            this.btnBack.FlatAppearance.BorderSize = 1;
            this.btnBack.FlatAppearance.MouseOverBackColor = Color.FromArgb(20, 35, 65);
            this.btnBack.Click += new System.EventHandler(this.BtnBack_Click);
            this.panelRoomSetting.Controls.Add(this.btnBack);

            this.lblConnecting = new Label();
            this.lblConnecting.Text = "Connecting...";
            this.lblConnecting.Font = FontLoader.CreatePixelFont(18);
            this.lblConnecting.ForeColor = Color.FromArgb(0, 212, 255);
            this.lblConnecting.Size = new Size(300, 35);
            this.lblConnecting.Location = new Point(362, 510);
            this.lblConnecting.TextAlign = ContentAlignment.MiddleCenter;
            this.lblConnecting.Visible = false;
            this.panelRoomSetting.Controls.Add(this.lblConnecting);

            // panelGame
            this.panelGame = new GamePanel();
            this.panelGame.Dock = DockStyle.Fill;
            this.panelGame.Visible = false;

            this.Controls.Add(this.panelGame);
            this.Controls.Add(this.panelRoomSetting);
            this.Controls.Add(this.panelMainMenu);
        }
    }
}
