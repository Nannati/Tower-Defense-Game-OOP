#nullable disable
using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using TowerDefenseGame.Managers;
using TowerDefenseGame.Models;

namespace TowerDefenseGame
{
    public partial class Form1 : Form
    {
        // Windows API for ProgressBar color control
        [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = false)]
        private static extern IntPtr SendMessage(IntPtr hWnd, uint Msg, IntPtr wParam, IntPtr lParam);

        // ProgressBar messages
        private const uint WM_USER = 0x0400;
        private const uint PBM_SETSTATE = WM_USER + 16;
        private const uint PBM_GETSTATE = WM_USER + 17;

        // ProgressBar states (colors)
        private const int PBST_NORMAL = 0x0001;  // Green
        private const int PBST_ERROR = 0x0002;   // Red
        private const int PBST_PAUSED = 0x0003;  // Yellow

        // UI Controls (You will create these in the Designer)
        private Panel pnlTop;
        private Panel pnlBottom;
        private PictureBox pbGameArea;
        private Label lblGold;
        private Label lblHealth;
        private Label lblWave;
        private Label lblScore;
        private Button btnArrowTower;
        private Button btnCannonTower;
        private Button btnMagicTower;
        private Button btnStartWave;
        private Button btnGameMenu;
        private ContextMenuStrip gameMenuStrip;

        // Health Bar Components (Professional HUD-style)
        private ProgressBar healthProgressBar;
        private Label lblHealthIcon;
        private Label lblHealthText;
        private Panel pnlHealthContainer;
        private System.Windows.Forms.Timer healthAnimationTimer;
        private int targetHealth;
        private int displayHealth;

        // Upgrade Panel UI
        private Panel pnlUpgradeMenu;
        private Label lblUpgradeTowerName;
        private Label lblUpgradeCurrentStats;
        private Label lblUpgradeNextStats;
        private Label lblUpgradeCost;
        private Button btnUpgrade;
        private Button btnSellTower;
        private Button btnCancelUpgrade;

        // Game Over Panel UI
        private Panel pnlGameOver;
        private Label lblGameOverTitle;
        private Label lblFinalScore;
        private Label lblWavesSurvived;
        private Label lblHighScore;
        private Label lblNewRecord;
        private Button btnTryAgain;

        // Game components
        private System.Windows.Forms.Timer gameTimer;
        private WaveManager waveManager;
        private Bitmap gameBuffer;
        private Graphics gameGraphics;
        private Tower selectedTowerForUpgrade;
        private bool isPaused;

        public Form1()
        {
            InitializeComponent();
            InitializeGame();
        }

        // Initialize game components
        private void InitializeGame()
        {
            // Initialize managers
            waveManager = new WaveManager();

            // Setup game timer (60 FPS)
            gameTimer = new System.Windows.Forms.Timer();
            gameTimer.Interval = 16; // ~60 FPS
            gameTimer.Tick += GameTimer_Tick;
            gameTimer.Start();

            // Create double buffer for smooth rendering
            if (pbGameArea != null)
            {
                gameBuffer = new Bitmap(pbGameArea.Width, pbGameArea.Height);
                gameGraphics = Graphics.FromImage(gameBuffer);
                gameGraphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            }
            // Initialize upgrade panel
            InitializeUpgradePanel();

            // Initialize game menu dropdown
            InitializeGameMenu();

            // Initialize game over panel
            InitializeGameOverPanel();

            // Initialize health bar
            InitializeHealthBar();

            // Initialize health values
            targetHealth = 100;
            displayHealth = 100;

            // Initialize pause state
            isPaused = false;

            UpdateUI();
        }
        // Initialize the upgrade panel UI
        private void InitializeUpgradePanel()
        {
            // Create upgrade panel
            pnlUpgradeMenu = new Panel();
            pnlUpgradeMenu.Size = new Size(300, 400);
            pnlUpgradeMenu.BackColor = Color.FromArgb(35, 35, 35);
            pnlUpgradeMenu.BorderStyle = BorderStyle.FixedSingle;
            pnlUpgradeMenu.Visible = false;

            // Position in center of game area (will be set dynamically when shown)
            if (pbGameArea != null)
            {
                pnlUpgradeMenu.Location = new Point(
                    (pbGameArea.Width - pnlUpgradeMenu.Width) / 2,
                    (pbGameArea.Height - pnlUpgradeMenu.Height) / 2);
            }

            // Tower Name Label
            lblUpgradeTowerName = new Label();
            lblUpgradeTowerName.Location = new Point(10, 10);
            lblUpgradeTowerName.Size = new Size(280, 30);
            lblUpgradeTowerName.Font = new Font("Arial", 14, FontStyle.Bold);
            lblUpgradeTowerName.TextAlign = ContentAlignment.MiddleCenter;
            lblUpgradeTowerName.BackColor = Color.FromArgb(0, 212, 255); // Cyan accent
            lblUpgradeTowerName.ForeColor = Color.Black;
            pnlUpgradeMenu.Controls.Add(lblUpgradeTowerName);

            // Current Stats Label
            lblUpgradeCurrentStats = new Label();
            lblUpgradeCurrentStats.Location = new Point(10, 50);
            lblUpgradeCurrentStats.Size = new Size(280, 80);
            lblUpgradeCurrentStats.Font = new Font("Arial", 10, FontStyle.Regular);
            lblUpgradeCurrentStats.BackColor = Color.FromArgb(45, 45, 45); // Dark gray
            lblUpgradeCurrentStats.ForeColor = Color.FromArgb(220, 220, 220);
            lblUpgradeCurrentStats.BorderStyle = BorderStyle.FixedSingle;
            pnlUpgradeMenu.Controls.Add(lblUpgradeCurrentStats);

            // Next Level Stats Label
            lblUpgradeNextStats = new Label();
            lblUpgradeNextStats.Location = new Point(10, 140);
            lblUpgradeNextStats.Size = new Size(280, 80);
            lblUpgradeNextStats.Font = new Font("Arial", 10, FontStyle.Regular);
            lblUpgradeNextStats.BackColor = Color.FromArgb(0, 100, 50); // Dark green
            lblUpgradeNextStats.ForeColor = Color.FromArgb(0, 255, 136);
            lblUpgradeNextStats.BorderStyle = BorderStyle.FixedSingle;
            pnlUpgradeMenu.Controls.Add(lblUpgradeNextStats);

            // Cost Label
            lblUpgradeCost = new Label();
            lblUpgradeCost.Location = new Point(10, 230);
            lblUpgradeCost.Size = new Size(280, 50);
            lblUpgradeCost.ForeColor = Color.FromArgb(220, 220, 220); // Light gray text
            lblUpgradeCost.BackColor = Color.Transparent;
            pnlUpgradeMenu.Controls.Add(lblUpgradeCost);

            // Upgrade Button
            btnUpgrade = new Button();
            btnUpgrade.Location = new Point(10, 290);
            btnUpgrade.Size = new Size(130, 40);
            btnUpgrade.Text = "UPGRADE";
            btnUpgrade.Font = new Font("Arial", 10, FontStyle.Bold);
            btnUpgrade.BackColor = Color.FromArgb(0, 180, 100); // Bright green
            btnUpgrade.ForeColor = Color.White;
            btnUpgrade.FlatStyle = FlatStyle.Flat;
            btnUpgrade.FlatAppearance.BorderSize = 0;
            btnUpgrade.Click += btnUpgrade_Click;
            pnlUpgradeMenu.Controls.Add(btnUpgrade);

            // Sell Tower Button (NEW)
            btnSellTower = new Button();
            btnSellTower.Location = new Point(160, 290);
            btnSellTower.Size = new Size(130, 40);
            btnSellTower.Text = "SELL";
            btnSellTower.Font = new Font("Arial", 10, FontStyle.Bold);
            btnSellTower.BackColor = Color.FromArgb(180, 100, 0); // Dark orange
            btnSellTower.ForeColor = Color.White;
            btnSellTower.FlatStyle = FlatStyle.Flat;
            btnSellTower.FlatAppearance.BorderSize = 0;
            btnSellTower.Click += btnSellTower_Click;
            pnlUpgradeMenu.Controls.Add(btnSellTower);

            // Cancel Button
            btnCancelUpgrade = new Button();
            btnCancelUpgrade.Location = new Point(10, 340);
            btnCancelUpgrade.Size = new Size(280, 40);
            btnCancelUpgrade.Text = "CANCEL";
            btnCancelUpgrade.Font = new Font("Arial", 11, FontStyle.Bold);
            btnCancelUpgrade.BackColor = Color.FromArgb(60, 60, 60); // Dark gray
            btnCancelUpgrade.ForeColor = Color.FromArgb(200, 200, 200); // Light gray text
            btnCancelUpgrade.FlatStyle = FlatStyle.Flat;
            btnCancelUpgrade.FlatAppearance.BorderSize = 0;
            btnCancelUpgrade.Click += btnCancelUpgrade_Click;
            pnlUpgradeMenu.Controls.Add(btnCancelUpgrade);

            // Add panel to the game area (on top)
            if (pbGameArea != null)
            {
                pbGameArea.Controls.Add(pnlUpgradeMenu);
                pnlUpgradeMenu.BringToFront();
            }
        }

        // Initialize the game over panel UI
        private void InitializeGameOverPanel()
        {
            // Panel dimensions
            int panelWidth = 550;
            int panelHeight = 460;

            // Create game over panel
            pnlGameOver = new Panel();
            pnlGameOver.Size = new Size(panelWidth, panelHeight);
            pnlGameOver.BackColor = Color.FromArgb(250, 20, 20, 20); // Almost black, semi-transparent
            pnlGameOver.BorderStyle = BorderStyle.FixedSingle;
            pnlGameOver.Visible = false;

            // Position in center of game area
            if (pbGameArea != null)
            {
                pnlGameOver.Location = new Point(
                   (pbGameArea.Width - panelWidth) / 2,
                    (pbGameArea.Height - panelHeight) / 8);

            }

            // Calculate centered X positions
            int labelWidth = panelWidth - 40; // 20px margin on each side
            int labelX = 20; // Left margin



            // Game Over Title Label
            lblGameOverTitle = new Label();
            lblGameOverTitle.Location = new Point(labelX, 15);
            lblGameOverTitle.Size = new Size(labelWidth, 55);
            lblGameOverTitle.Font = new Font("Arial", 32, FontStyle.Bold);
            lblGameOverTitle.TextAlign = ContentAlignment.MiddleCenter;
            lblGameOverTitle.ForeColor = Color.Red;
            lblGameOverTitle.BackColor = Color.Transparent;
            lblGameOverTitle.Text = "GAME OVER";
            pnlGameOver.Controls.Add(lblGameOverTitle);

            // Final Score Label
            lblFinalScore = new Label();
            lblFinalScore.Location = new Point(labelX, 75);
            lblFinalScore.Size = new Size(labelWidth, 45);
            lblFinalScore.Font = new Font("Arial", 22, FontStyle.Bold);
            lblFinalScore.TextAlign = ContentAlignment.MiddleCenter;
            lblFinalScore.ForeColor = Color.Gold;
            lblFinalScore.BackColor = Color.Transparent;
            lblFinalScore.Text = "Final Score: 0";
            pnlGameOver.Controls.Add(lblFinalScore);

            // Waves Survived Label
            lblWavesSurvived = new Label();
            lblWavesSurvived.Location = new Point(labelX, 125);
            lblWavesSurvived.Size = new Size(labelWidth, 45);
            lblWavesSurvived.Font = new Font("Arial", 22, FontStyle.Bold);
            lblWavesSurvived.TextAlign = ContentAlignment.MiddleCenter;
            lblWavesSurvived.ForeColor = Color.LightBlue;
            lblWavesSurvived.BackColor = Color.Transparent;
            lblWavesSurvived.Text = "Waves Survived: 0";
            pnlGameOver.Controls.Add(lblWavesSurvived);

            // Divider line(visual separator)

            Label lblDivider = new Label();
            lblDivider.Location = new Point(labelX + 80, 180);
            lblDivider.Size = new Size(labelWidth - 160, 2);
            lblDivider.BackColor = Color.FromArgb(120, 120, 120);
            pnlGameOver.Controls.Add(lblDivider);

            // High Score Label
            lblHighScore = new Label();
            lblHighScore.Location = new Point(labelX, 190);
            lblHighScore.Size = new Size(labelWidth, 65);
            lblHighScore.Font = new Font("Arial", 14, FontStyle.Regular);
            lblHighScore.TextAlign = ContentAlignment.MiddleCenter;
            lblHighScore.ForeColor = Color.Silver;
            lblHighScore.BackColor = Color.Transparent;
            lblHighScore.Text = "High Score: 0\nBest Wave: 0";
            pnlGameOver.Controls.Add(lblHighScore);

            // New Record Label (only shows when record broken)

            lblNewRecord = new Label();
            lblNewRecord.Location = new Point(labelX, 260);
            lblNewRecord.Size = new Size(labelWidth, 35);
            lblNewRecord.Font = new Font("Arial", 15, FontStyle.Bold);
            lblNewRecord.TextAlign = ContentAlignment.MiddleCenter;
            lblNewRecord.ForeColor = Color.Lime;
            lblNewRecord.BackColor = Color.Transparent;
            lblNewRecord.Text = "🎉 NEW RECORD! 🎉";
            lblNewRecord.Visible = false; // Hidden by default
            pnlGameOver.Controls.Add(lblNewRecord);

            // Try Again Button
            int buttonWidth = 220;
            int buttonHeight = 55;
            int buttonX = (panelWidth - buttonWidth) / 2;


            btnTryAgain = new Button();
            btnTryAgain.Location = new Point(buttonX, 340);
            btnTryAgain.Size = new Size(buttonWidth, buttonHeight);
            btnTryAgain.Text = "TRY AGAIN";
            btnTryAgain.Font = new Font("Arial", 16, FontStyle.Bold);
            btnTryAgain.BackColor = Color.FromArgb(0, 180, 0);
            btnTryAgain.ForeColor = Color.White;
            btnTryAgain.FlatStyle = FlatStyle.Flat;
            btnTryAgain.FlatAppearance.BorderSize = 0;
            btnTryAgain.Cursor = Cursors.Hand;
            btnTryAgain.Click += btnTryAgain_Click;
            pnlGameOver.Controls.Add(btnTryAgain);

            // Add panel to the game area (on top)
            if (pbGameArea != null)
            {
                pbGameArea.Controls.Add(pnlGameOver);
                pnlGameOver.BringToFront();
            }
        }


        /// <summary>
        /// Initialize the professional health bar HUD
        /// Creates a ProgressBar with color-changing capability and smooth animations
        /// </summary>
        private void InitializeHealthBar()
        {
            // Health Bar Container Panel (dark background for HUD effect)
            pnlHealthContainer = new Panel();
            pnlHealthContainer.Size = new Size(260, 35);
            pnlHealthContainer.BackColor = Color.FromArgb(29, 29, 29); // Dark HUD background
            pnlHealthContainer.BorderStyle = BorderStyle.FixedSingle;

            // Position next to Gold (not overlapping)
            // Positioned at X=270 to leave space for gold display
            pnlHealthContainer.Location = new Point(305, 20);

            // Health Icon Label (❤️)
            lblHealthIcon = new Label();
            lblHealthIcon.Text = "❤️";
            lblHealthIcon.Font = new Font("Segoe UI Emoji", 14, FontStyle.Regular);
            lblHealthIcon.Size = new Size(30, 30);
            lblHealthIcon.Location = new Point(5, 3);
            lblHealthIcon.BackColor = Color.Transparent;
            pnlHealthContainer.Controls.Add(lblHealthIcon);

            // ProgressBar for Health (modern continuous style)
            healthProgressBar = new ProgressBar();
            healthProgressBar.Location = new Point(40, 8);
            healthProgressBar.Size = new Size(150, 20);
            healthProgressBar.Minimum = 0;
            healthProgressBar.Maximum = 100;
            healthProgressBar.Value = 100;
            healthProgressBar.Style = ProgressBarStyle.Continuous;
            pnlHealthContainer.Controls.Add(healthProgressBar);

            // Set initial color to green
            SetProgressBarColor(healthProgressBar, PBST_NORMAL);

            // Health Text Label (shows "100/100 ")
            lblHealthText = new Label();
            lblHealthText.Text = "100/100";
            lblHealthText.Font = new Font("Arial", 10, FontStyle.Bold);
            lblHealthText.Size = new Size(63, 22);
            lblHealthText.Location = new Point(195, 8);
            lblHealthText.ForeColor = Color.White;
            lblHealthText.BackColor = Color.Transparent;
            lblHealthText.TextAlign = ContentAlignment.MiddleCenter;
            pnlHealthContainer.Controls.Add(lblHealthText);

            // Add health container to the form
            if (this.Controls.Contains(pnlTop))
            {
                // If you have a top panel, add it there
                pnlTop.Controls.Add(pnlHealthContainer);
            }
            else
            {
                // Otherwise add directly to form
                this.Controls.Add(pnlHealthContainer);
            }
            pnlHealthContainer.BringToFront();

            // Setup smooth animation timer
            healthAnimationTimer = new System.Windows.Forms.Timer();
            healthAnimationTimer.Interval = 16; // ~60 FPS for smooth animation
            healthAnimationTimer.Tick += HealthAnimationTimer_Tick;
        }

        /// <summary>
        /// Set ProgressBar color using Windows API
        /// </summary>
        /// <param name="progressBar">The ProgressBar control</param>
        /// <param name="state">Color state (PBST_NORMAL=Green, PBST_PAUSED=Yellow, PBST_ERROR=Red)</param>
        private void SetProgressBarColor(ProgressBar progressBar, int state)
        {
            if (progressBar != null && progressBar.IsHandleCreated)
            {
                SendMessage(progressBar.Handle, PBM_SETSTATE, new IntPtr(state), IntPtr.Zero);
            }
        }

        /// <summary>
        /// Smooth health animation timer
        /// Gradually changes displayed health for smooth visual feedback
        /// </summary>
        private void HealthAnimationTimer_Tick(object sender, EventArgs e)
        {
            if (displayHealth > targetHealth)
            {
                // Decrease health smoothly
                displayHealth = Math.Max(displayHealth - 2, targetHealth);
                UpdateHealthDisplay();

                if (displayHealth == targetHealth)
                {
                    healthAnimationTimer.Stop();
                }
            }
        }

        /// <summary>
        /// Update the health bar display
        /// Updates ProgressBar value, color, and text label
        /// </summary>
        private void UpdateHealthDisplay()
        {
            if (healthProgressBar == null || lblHealthText == null) return;

            // Update ProgressBar value (clamped to 0-100)
            int healthValue = Math.Max(0, Math.Min(100, displayHealth));
            healthProgressBar.Value = healthValue;

            // Update text label
            lblHealthText.Text = $"{healthValue}/100";

            // Update color based on health percentage
            float healthPercent = healthValue / 100f;

            if (healthPercent > 0.5f)
            {
                // Green (Normal) - Healthy
                SetProgressBarColor(healthProgressBar, PBST_NORMAL);
                lblHealthText.ForeColor = Color.LimeGreen;
            }
            else if (healthPercent > 0.25f)
            {
                // Yellow (Paused) - Warning
                SetProgressBarColor(healthProgressBar, PBST_PAUSED);
                lblHealthText.ForeColor = Color.Yellow;
            }
            else
            {
                // Red (Error) - Critical
                SetProgressBarColor(healthProgressBar, PBST_ERROR);
                lblHealthText.ForeColor = Color.Red;
            }
        }

        /// <summary>
        /// Apply damage to the player
        /// Reduces health, triggers animation, and updates display
        /// OOP: Encapsulates damage logic with validation
        /// </summary>
        /// <param name="amount">Amount of damage to apply (must be positive)</param>
        public void TakeDamage(int amount)
        {
            if (amount < 0) return; // Validation: ignore negative damage

            // Calculate new target health (never below 0)
            targetHealth = Math.Max(0, targetHealth - amount);

            // Start smooth animation
            if (!healthAnimationTimer.Enabled)
            {
                healthAnimationTimer.Start();
            }

            // Optional: Flash effect when taking damage
            FlashHealthBarRed();
        }

        /// <summary>
        /// Flash the health bar red briefly when damage is taken
        /// Provides immediate visual feedback
        /// </summary>
        private void FlashHealthBarRed()
        {
            if (pnlHealthContainer == null) return;

            // Store original color
            Color originalColor = pnlHealthContainer.BackColor;

            // Flash red
            pnlHealthContainer.BackColor = Color.FromArgb(100, 0, 0);

            // Create a one-time timer to restore original color
            System.Windows.Forms.Timer flashTimer = new System.Windows.Forms.Timer();
            flashTimer.Interval = 100; // Flash for 100ms
            flashTimer.Tick += (s, e) =>
            {
                pnlHealthContainer.BackColor = originalColor;
                flashTimer.Stop();
                flashTimer.Dispose();
            };
            flashTimer.Start();
        }



        // Game loop
        private void GameTimer_Tick(object sender, EventArgs e)
        {
            // Update game state
            GameManager.Instance.Update();
            waveManager.Update();

            // Update UI
            UpdateUI();

            // Render game
            RenderGame();

            // Check game over
            if (GameManager.Instance.IsGameOver)
            {
                gameTimer.Stop();
                ShowGameOverScreen(false); // false = defeat, true = victory
            }
        }

        // Update UI labels
        private void UpdateUI()
        {
            // Update Gold with emoji (Gold color)
            if (lblGold != null)
            {
                lblGold.ForeColor = Color.FromArgb(255, 215, 0); // Gold
                lblGold.BackColor = Color.Transparent;
                lblGold.Text = $"💰 Gold: {GameManager.Instance.Gold}";
            }
            // Update Health ProgressBar (Professional HUD-style)
            int currentHealth = GameManager.Instance.Health;

            // Sync with GameManager health
            if (targetHealth != currentHealth)
            {
                // Health changed, apply damage/healing
                if (currentHealth < targetHealth)
                {
                    // Taking damage
                    int damage = targetHealth - currentHealth;
                    TakeDamage(damage);
                }
                else
                {
                    // Healing (instant)
                    targetHealth = currentHealth;
                    displayHealth = currentHealth;
                    UpdateHealthDisplay();
                }
            }

            // Update Wave with emoji (Cyan accent color)
            if (lblWave != null)
            {
                lblWave.ForeColor = Color.FromArgb(0, 212, 255); // Cyan accent
                lblWave.BackColor = Color.Transparent;
                lblWave.Text = $"🌊 Wave: {GameManager.Instance.CurrentWave}";
            }

            // Update Score with emoji (Bright yellow color)
            if (lblScore != null)
            {
                lblScore.ForeColor = Color.FromArgb(255, 255, 100); // Bright yellow
                lblScore.BackColor = Color.Transparent;
                lblScore.Text = $"⭐ Score: {GameManager.Instance.Score}";
            }

            if (btnStartWave != null)
            {
                btnStartWave.Enabled = waveManager.CanStartWave();

                if (waveManager.WaveInProgress)
                {
                    btnStartWave.Text = "Wave in Progress";
                }
                else if (GameManager.Instance.CurrentWave == 0)
                {
                    btnStartWave.Text = "Start";
                }
                else
                {
                    btnStartWave.Text = "Start Next Wave";
                }
            }

            // Update tower button affordances
            if (btnArrowTower != null)
            {
                bool canAfford = GameManager.Instance.Gold >= 100;
                btnArrowTower.Enabled = canAfford;
                btnArrowTower.Text = canAfford ? "Arrow Tower\r\n🏹\r\n100 Gold" : "Arrow Tower\r\n🔒\r\n100 Gold";
                btnArrowTower.FlatStyle = FlatStyle.Flat;
         
            }

            if (btnCannonTower != null)
            {
                bool canAfford = GameManager.Instance.Gold >= 250;
                btnCannonTower.Enabled = canAfford;
                btnCannonTower.Text = canAfford ? "Cannon Tower\r\n💣\r\n250 Gold" : "Cannon Tower\r\n🔒\r\n250 Gold";
                btnCannonTower.FlatStyle = FlatStyle.Flat;
                
            }

            if (btnMagicTower != null)
            {
                bool canAfford = GameManager.Instance.Gold >= 200;
                btnMagicTower.Enabled = canAfford;;
                btnMagicTower.Text = canAfford ? "Magic Tower\r\n💫\r\n200 Gold" : "Magic Tower\r\n🔒\r\n200 Gold";
                btnMagicTower.FlatStyle = FlatStyle.Flat;
             
            }
        }

        // Render game graphics
        private void RenderGame()
        {
            if (gameGraphics == null || pbGameArea == null) return;

            // Clear screen with dark grey background (matches main menu)
            gameGraphics.Clear(Color.FromArgb(30, 30, 30));

            // Draw path
            GameManager.Instance.DrawPath(gameGraphics);

            // Draw towers
            foreach (var tower in GameManager.Instance.GetTowers())
            {
                tower.Draw(gameGraphics);
            }

            // Draw enemies
            foreach (var enemy in GameManager.Instance.GetEnemies())
            {
                enemy.Draw(gameGraphics);
            }

            // Draw floating texts (gold rewards, damage numbers, etc.)
            foreach (var floatingText in GameManager.Instance.GetFloatingTexts())
            {
                floatingText.Draw(gameGraphics);
            }

            // Draw selected tower preview
            if (GameManager.Instance.SelectedTowerType != null)
            {
                Point mousePos = pbGameArea.PointToClient(Cursor.Position);
                DrawTowerPreview(gameGraphics, mousePos);
            }

            // Copy buffer to screen
            if (pbGameArea.Image != null)
                pbGameArea.Image.Dispose();

            pbGameArea.Image = (Image)gameBuffer.Clone();
        }

        // Draw tower placement preview
        private void DrawTowerPreview(Graphics g, Point position)
        {
            var selectedTower = GameManager.Instance.SelectedTowerType;
            if (selectedTower == null) return;

            // Draw range indicator
            using (Pen rangePen = new Pen(Color.FromArgb(100, Color.LightBlue), 2))
            {
                g.DrawEllipse(rangePen,
                    position.X - selectedTower.GetRange(),
                    position.Y - selectedTower.GetRange(),
                    selectedTower.GetRange() * 2,
                    selectedTower.GetRange() * 2);
            }

            // Draw tower preview (semi-transparent)
            using (SolidBrush brush = new SolidBrush(Color.FromArgb(150, selectedTower.TowerColor)))
            {
                g.FillRectangle(brush, position.X - 15, position.Y - 15, 30, 30);
            }

            using (Pen borderPen = new Pen(Color.White, 2))
            {
                g.DrawRectangle(borderPen, position.X - 15, position.Y - 15, 30, 30);
            }
        }

        // Handle game area click (place tower or open upgrade menu)
        private void pbGameArea_Click(object sender, EventArgs e)
        {


            MouseEventArgs me = e as MouseEventArgs;
            if (me == null) return;

            Point clickPosition = me.Location;

            // First check if player clicked on an existing tower
            Tower clickedTower = GetTowerAtPosition(clickPosition);
            if (clickedTower != null)
            {
                // Show upgrade panel and pause game
                ShowUpgradePanel(clickedTower);
                GameManager.Instance.SelectedTowerType = null;
                ResetTowerButtonColors();
                return;
            }

            // If not clicking on a tower, check if placing a new tower
            if (GameManager.Instance.SelectedTowerType == null) return;


            // Create new tower instance
            Tower newTower = CreateTowerInstance(GameManager.Instance.SelectedTowerType);

            if (newTower != null)
            {
                bool success = GameManager.Instance.AddTower(newTower, clickPosition);

                if (!success)
                {
                    MessageBox.Show("Cannot place tower here!\n\n" +
                        "• Must not be on the path\n" +
                        "• Must not be too close to other towers\n" +
                        "• Must have enough gold",
                        "Invalid Placement", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }

            // Deselect tower type
            GameManager.Instance.SelectedTowerType = null;
            ResetTowerButtonColors();
        }

        // Create tower instance based on type
        private Tower CreateTowerInstance(Tower towerType)
        {
            if (towerType is ArrowTower)
                return new ArrowTower();
            else if (towerType is CannonTower)
                return new CannonTower();
            else if (towerType is MagicTower)
                return new MagicTower();

            return null;
        }
        // Get tower at clicked position
        private Tower GetTowerAtPosition(Point position)
        {
            foreach (var tower in GameManager.Instance.GetTowers())
            {
                // Check if click is within tower bounds (30x30 square)
                if (Math.Abs(tower.Position.X - position.X) <= 15 &&
                    Math.Abs(tower.Position.Y - position.Y) <= 15)
                {
                    return tower;
                }
            }
            return null;
        }

        // Show upgrade panel for clicked tower (PAUSES GAME)
        private void ShowUpgradePanel(Tower tower)
        {
            if (tower == null || pnlUpgradeMenu == null) return;

            // Store the selected tower
            selectedTowerForUpgrade = tower;

            // PAUSE the game timer (without updating pause button)
            if (gameTimer != null && !isPaused)
            {
                gameTimer.Stop();
            }

            // Update panel with tower information
            lblUpgradeTowerName.Text = tower.TowerName;
            // Calculate sell value (70% of total investment)

            int sellValue = CalculateTowerSellValue(tower);
            btnSellTower.Text = $"SELL (${sellValue})";

            // Current Stats
            lblUpgradeCurrentStats.Text =
                $"📊 CURRENT STATS:\n\n" +
                $"  Level: {tower.GetLevel()}\n" +
                $"  Damage: {tower.Damage}\n" +
                $"  Range: {tower.Range}\n" +
                $"  Attack Speed: {tower.AttackSpeed:F2}s";

            // Next Level Stats
            if (tower.CanUpgrade())
            {
                int nextLevel = tower.GetLevel() + 1;
                int nextDamage = (int)(tower.Damage * 1.25);
                int nextRange = (int)(tower.Range * 1.15);
                double nextSpeed = Math.Max(0.1, tower.AttackSpeed * 0.95);

                lblUpgradeNextStats.Text =
                    $"⬆️ NEXT LEVEL ({nextLevel}):\n\n" +
                    $"  Damage: {tower.Damage} → {nextDamage}\n" +
                    $"  Range: {tower.Range} → {nextRange}\n" +
                    $"  Attack Speed: {tower.AttackSpeed:F2}s → {nextSpeed:F2}s";

                int upgradeCost = tower.GetUpgradeCost();
                bool canAfford = GameManager.Instance.Gold >= upgradeCost;

                lblUpgradeCost.Text =
                    $"💰 Cost: ${upgradeCost}\n" +
                    $"Your Gold: ${GameManager.Instance.Gold}";
                lblUpgradeCost.ForeColor = canAfford ? Color.Green : Color.Red;

                btnUpgrade.Enabled = canAfford;
                btnUpgrade.Text = canAfford ? "UPGRADE" : "NOT ENOUGH GOLD";
            }
            else
            {
                lblUpgradeNextStats.Text =
                    $"⚠️ MAX LEVEL REACHED!\n\n" +
                    $"  This tower cannot be\n" +
                    $"  upgraded further.";
                lblUpgradeNextStats.BackColor = Color.LightCoral;

                lblUpgradeCost.Text = "Already at maximum level!";
                lblUpgradeCost.ForeColor = Color.Gray;

                btnUpgrade.Enabled = false;
                btnUpgrade.Text = "MAX LEVEL";
            }

            // Show the panel
            pnlUpgradeMenu.Visible = true;
            pnlUpgradeMenu.BringToFront();
        }

        // Upgrade button click handler
        private void btnUpgrade_Click(object sender, EventArgs e)
        {
            if (selectedTowerForUpgrade == null) return;

            int upgradeCost = selectedTowerForUpgrade.GetUpgradeCost();

            // Double check player has enough gold
            if (GameManager.Instance.Gold >= upgradeCost && selectedTowerForUpgrade.CanUpgrade())
            {
                // Perform upgrade
                if (selectedTowerForUpgrade.Upgrade())
                {
                    GameManager.Instance.SpendGold(upgradeCost);
                }
            }

            // Close panel and resume game
            CloseUpgradePanel();
        }

        // Sell Tower button click handler
        private void btnSellTower_Click(object sender, EventArgs e)
        {
            if (selectedTowerForUpgrade == null) return;

            // Calculate sell value (70% of total investment)
            int sellValue = CalculateTowerSellValue(selectedTowerForUpgrade);

            // Confirm sale
            var result = MessageBox.Show(
                $"Sell this {selectedTowerForUpgrade.TowerName}?\n\n" +
                $"You will receive: ${sellValue}\n" +
                $"(70% of total investment)",
                "Sell Tower",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // Create floating text for sell value

                Point textPosition = new Point(
                    selectedTowerForUpgrade.Position.X,
                    selectedTowerForUpgrade.Position.Y - 30);
                GameManager.Instance.AddFloatingText(
                    FloatingText.CreateGoldText(sellValue, textPosition));

                // Remove tower from game
                GameManager.Instance.RemoveTower(selectedTowerForUpgrade);

                // Refund money
                GameManager.Instance.AddGold(sellValue);

                // Close panel and resume game
                CloseUpgradePanel();
            }
        }

        // Calculate tower sell value (70% of total investment)
        private int CalculateTowerSellValue(Tower tower)
        {
            if (tower == null) return 0;

            // Base price
            int totalInvestment = tower.Price;

            // Add upgrade costs (each upgrade costs base price * level)
            int level = tower.GetLevel();
            for (int i = 1; i < level; i++)
            {
                totalInvestment += (int)(tower.Price * 0.5 * i);
            }

            // Return 70% of total investment
            return (int)(totalInvestment * 0.7);
        }

        // Cancel button click handler
        private void btnCancelUpgrade_Click(object sender, EventArgs e)
        {
            // Close panel and resume game
            CloseUpgradePanel();
        }

        // Close upgrade panel and RESUME game
        private void CloseUpgradePanel()
        {
            if (pnlUpgradeMenu != null)
            {
                pnlUpgradeMenu.Visible = false;
            }

            selectedTowerForUpgrade = null;
            // RESUME the game timer (only if not manually paused)
            if (gameTimer != null && !isPaused)
            {
                gameTimer.Start();
            }
        }

        // Pause the game timer
        private void PauseGame()
        {
            if (gameTimer != null && !isPaused)
            {
                gameTimer.Stop();
                isPaused = true;
                UpdatePauseButton();
            }
        }

        // Resume the game timer
        private void ResumeGame()
        {
            if (gameTimer != null && isPaused)
            {
                gameTimer.Start();
                isPaused = false;
                UpdatePauseButton();
            }
        }

        // Toggle pause/resume
        private void TogglePause()
        {
            if (isPaused)
            {
                ResumeGame();
            }
            else
            {
                PauseGame();
            }
        }

        // Initialize game menu dropdown
        private void InitializeGameMenu()
        {
            // Create context menu strip
            gameMenuStrip = new ContextMenuStrip();
            gameMenuStrip.BackColor = Color.FromArgb(45, 45, 48);
            gameMenuStrip.ForeColor = Color.White;
            gameMenuStrip.Font = new Font("Arial", 10F, FontStyle.Bold);

            // Resume/Pause menu item
            ToolStripMenuItem resumeMenuItem = new ToolStripMenuItem();
            resumeMenuItem.Name = "menuResume";
            resumeMenuItem.Text = "▶️ Resume";
            resumeMenuItem.Click += MenuResume_Click;
            gameMenuStrip.Items.Add(resumeMenuItem);

            // Separator
            gameMenuStrip.Items.Add(new ToolStripSeparator());

            // Restart menu item
            ToolStripMenuItem restartMenuItem = new ToolStripMenuItem();
            restartMenuItem.Text = "🔄 Restart Game";
            restartMenuItem.Click += MenuRestart_Click;
            gameMenuStrip.Items.Add(restartMenuItem);

            // Separator
            gameMenuStrip.Items.Add(new ToolStripSeparator());

            // Quit menu item
            ToolStripMenuItem quitMenuItem = new ToolStripMenuItem();
            quitMenuItem.Text = "❌ Quit to Menu";
            quitMenuItem.Click += MenuQuit_Click;
            gameMenuStrip.Items.Add(quitMenuItem);
        }

        // Update menu button text based on pause state
        private void UpdateGameMenuButton()
        {
            if (btnGameMenu != null)
            {
                if (isPaused)
                {
                    btnGameMenu.BackColor = Color.FromArgb(0, 180, 0); // Green when paused
                }
                else
                {
                    btnGameMenu.BackColor = Color.FromArgb(80, 80, 80); // Gray when playing
                }
            }

            // Update the resume menu item text
            if (gameMenuStrip != null)
            {
                var resumeItem = gameMenuStrip.Items["menuResume"] as ToolStripMenuItem;
                if (resumeItem != null)
                {
                    if (isPaused)
                    {
                        resumeItem.Text = "▶️ Resume";
                    }
                    else
                    {
                        resumeItem.Text = "⏸️ Pause";
                    }
                }
            }
        }

        // Update pause button text and color (kept for compatibility)
        private void UpdatePauseButton()
        {
            UpdateGameMenuButton();
        }

        // Game menu button click - show dropdown
        private void btnGameMenu_Click(object sender, EventArgs e)
        {
            // Update menu items before showing
            UpdateGameMenuButton();

            // Show the context menu below the button
            Point menuLocation = btnGameMenu.PointToScreen(new Point(0, btnGameMenu.Height));
            gameMenuStrip.Show(menuLocation);
        }

        // Menu item: Resume/Pause
        private void MenuResume_Click(object sender, EventArgs e)
        {
            TogglePause();

        }
        // Menu item: Restart
        private void MenuRestart_Click(object sender, EventArgs e)
        {
            // Confirm restart
            DialogResult result = MessageBox.Show(
                "Are you sure you want to restart the game? All progress will be lost.",
                "Restart Game",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                RestartGame();
            }
        }

        // Menu item: Quit
        private void MenuQuit_Click(object sender, EventArgs e)
        {
            // Confirm quit
            DialogResult result = MessageBox.Show(
                "Are you sure you want to quit to the main menu?",
                "Quit Game",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                this.Close();
            }
        }
        // Arrow Tower button click
        private void btnArrowTower_Click(object sender, EventArgs e)
        {
            GameManager.Instance.SelectedTowerType = new ArrowTower();
            HighlightSelectedButton(btnArrowTower);
        }

        // Cannon Tower button click
        private void btnCannonTower_Click(object sender, EventArgs e)
        {
            GameManager.Instance.SelectedTowerType = new CannonTower();
            HighlightSelectedButton(btnCannonTower);
        }

        // Magic Tower button click
        private void btnMagicTower_Click(object sender, EventArgs e)
        {
            GameManager.Instance.SelectedTowerType = new MagicTower();
            HighlightSelectedButton(btnMagicTower);
        }

        // Start Wave button click
        private void btnStartWave_Click(object sender, EventArgs e)
        {
            if (waveManager.CanStartWave())
            {
                GameManager.Instance.StartNextWave();
                waveManager.StartWave(GameManager.Instance.CurrentWave);
            }
        }

        // Highlight selected tower button
        private void HighlightSelectedButton(Button selectedButton)
        {
            ResetTowerButtonColors();
            selectedButton.BackColor = Color.WhiteSmoke;
        }

        // Reset tower button colors
        private void ResetTowerButtonColors()
        {
            if (btnArrowTower != null)
                btnArrowTower.BackColor = Color.SlateGray;

            if (btnCannonTower != null)
                btnCannonTower.BackColor = Color.LightBlue;

            if (btnMagicTower != null)
                btnMagicTower.BackColor = Color.DarkViolet;
        }


        // Show game over screen with custom panel
        private void ShowGameOverScreen(bool isVictory)

        {
            if (pnlGameOver == null) return;

            // Update title based on victory or defeat
            if (isVictory)
            {
                lblGameOverTitle.Text = "VICTORY!";
                lblGameOverTitle.ForeColor = Color.Gold;
            }
            else
            {
                lblGameOverTitle.Text = "GAME OVER";
                lblGameOverTitle.ForeColor = Color.Red;
            }

            // Calculate waves survived (CurrentWave - 1 because current wave wasn't completed)
            int wavesSurvived = Math.Max(0, GameManager.Instance.CurrentWave - 1);
            int finalScore = GameManager.Instance.Score;

            // Update score and waves labels
            lblFinalScore.Text = $"Final Score: {finalScore}";
            lblWavesSurvived.Text = $"Waves Survived: {wavesSurvived}";
            // Check and update high scores
            bool newRecord = HighScoreManager.Instance.UpdateHighScores(finalScore, wavesSurvived);

            // Display high scores
            lblHighScore.Text =
                $"━━━━━━━━━━━━━━━━━━━━\n" +
                $"🏆 High Score: {HighScoreManager.Instance.HighestScore}\n" +
                $"🌊 Best Wave: {HighScoreManager.Instance.HighestWave}";

            // Show new record message if applicable
            if (newRecord && lblNewRecord != null)
            {
                lblNewRecord.Visible = true;
            }
            else if (lblNewRecord != null)
            {
                lblNewRecord.Visible = false;
            }

            // Show the panel
            pnlGameOver.Visible = true;
            pnlGameOver.BringToFront();
        }


        // Try Again button click handler
        private void btnTryAgain_Click(object sender, EventArgs e)
        {
            RestartGame();
        }

        // Restart game(soft reset)
        private void RestartGame()
        {
            // Hide the game over panel
            if (pnlGameOver != null)
            {
                pnlGameOver.Visible = false;
            }

            // Reset game state (this resets health, gold, score, currentWave to starting values)
            GameManager.Instance.ResetGame();

            waveManager.ResetWave();

            // Reset health bar to full
            targetHealth = 100;
            displayHealth = 100;
            UpdateHealthDisplay();

            // Reset pause state
            isPaused = false;
            UpdatePauseButton();

            gameTimer.Start();

        }

        // Form closing
        protected override void OnFormClosing(FormClosingEventArgs e)

        {
            if (gameTimer != null)
                gameTimer.Stop();

            if (gameGraphics != null)
                gameGraphics.Dispose();


            if (gameBuffer != null)
                gameBuffer.Dispose();

            base.OnFormClosing(e);
        }

        private void lblGold_Click(object sender, EventArgs e)
        {

        }

        private void lblHealth_Click(object sender, EventArgs e)
        {

        }

        private void lblWave_Click(object sender, EventArgs e)
        {

        }

        private void lblScore_Click(object sender, EventArgs e)
        {

        }

    }
}

