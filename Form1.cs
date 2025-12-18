using System;
using System.Drawing;
using System.Windows.Forms;
using TowerDefenseGame.Managers;
using TowerDefenseGame.Models;

namespace TowerDefenseGame
{
    public partial class Form1 : Form
    {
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

        // Upgrade Panel UI
        private Panel pnlUpgradeMenu;
        private Label lblUpgradeTowerName;
        private Label lblUpgradeCurrentStats;
        private Label lblUpgradeNextStats;
        private Label lblUpgradeCost;
        private Button btnUpgrade;
        private Button btnCancelUpgrade;


        // Game components
        private System.Windows.Forms.Timer gameTimer;
        private WaveManager waveManager;
        private Bitmap gameBuffer;
        private Graphics gameGraphics;
        private Tower selectedTowerForUpgrade;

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

            UpdateUI();
        }
        // Initialize the upgrade panel UI
        private void InitializeUpgradePanel()
        {
            // Create upgrade panel
            pnlUpgradeMenu = new Panel();
            pnlUpgradeMenu.Size = new Size(300, 350);
            pnlUpgradeMenu.BackColor = Color.FromArgb(240, 240, 240);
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
            lblUpgradeTowerName.BackColor = Color.DarkSlateGray;
            lblUpgradeTowerName.ForeColor = Color.White;
            pnlUpgradeMenu.Controls.Add(lblUpgradeTowerName);

            // Current Stats Label
            lblUpgradeCurrentStats = new Label();
            lblUpgradeCurrentStats.Location = new Point(10, 50);
            lblUpgradeCurrentStats.Size = new Size(280, 80);
            lblUpgradeCurrentStats.Font = new Font("Arial", 10, FontStyle.Regular);
            lblUpgradeCurrentStats.BackColor = Color.White;
            lblUpgradeCurrentStats.BorderStyle = BorderStyle.FixedSingle;
            pnlUpgradeMenu.Controls.Add(lblUpgradeCurrentStats);

            // Next Level Stats Label
            lblUpgradeNextStats = new Label();
            lblUpgradeNextStats.Location = new Point(10, 140);
            lblUpgradeNextStats.Size = new Size(280, 80);
            lblUpgradeNextStats.Font = new Font("Arial", 10, FontStyle.Regular);
            lblUpgradeNextStats.BackColor = Color.LightGreen;
            lblUpgradeNextStats.BorderStyle = BorderStyle.FixedSingle;
            pnlUpgradeMenu.Controls.Add(lblUpgradeNextStats);

            // Cost Label
            lblUpgradeCost = new Label();
            lblUpgradeCost.Location = new Point(10, 230);
            lblUpgradeCost.Size = new Size(280, 50);
            lblUpgradeCost.Font = new Font("Arial", 11, FontStyle.Bold);
            lblUpgradeCost.TextAlign = ContentAlignment.MiddleCenter;
            pnlUpgradeMenu.Controls.Add(lblUpgradeCost);

            // Upgrade Button
            btnUpgrade = new Button();
            btnUpgrade.Location = new Point(10, 290);
            btnUpgrade.Size = new Size(130, 45);
            btnUpgrade.Text = "UPGRADE";
            btnUpgrade.Font = new Font("Arial", 11, FontStyle.Bold);
            btnUpgrade.BackColor = Color.Gold;
            btnUpgrade.FlatStyle = FlatStyle.Flat;
            btnUpgrade.Click += btnUpgrade_Click;
            pnlUpgradeMenu.Controls.Add(btnUpgrade);

            // Cancel Button
            btnCancelUpgrade = new Button();
            btnCancelUpgrade.Location = new Point(160, 290);
            btnCancelUpgrade.Size = new Size(130, 45);
            btnCancelUpgrade.Text = "CANCEL";
            btnCancelUpgrade.Font = new Font("Arial", 11, FontStyle.Bold);
            btnCancelUpgrade.BackColor = Color.LightGray;
            btnCancelUpgrade.FlatStyle = FlatStyle.Flat;
            btnCancelUpgrade.Click += btnCancelUpgrade_Click;
            pnlUpgradeMenu.Controls.Add(btnCancelUpgrade);

            // Add panel to the game area (on top)
            if (pbGameArea != null)
            {
                pbGameArea.Controls.Add(pnlUpgradeMenu);
                pnlUpgradeMenu.BringToFront();
            }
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
                ShowGameOver();
            }
        }

        // Update UI labels
        private void UpdateUI()
        {
            if (lblGold != null)
                lblGold.Text = $"Gold: {GameManager.Instance.Gold}";

            if (lblHealth != null)
                lblHealth.Text = $"Health: {GameManager.Instance.Health}";

            if (lblWave != null)
                lblWave.Text = $"Wave: {GameManager.Instance.CurrentWave}";

            if (lblScore != null)
                lblScore.Text = $"Score: {GameManager.Instance.Score}";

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
                btnArrowTower.Enabled = GameManager.Instance.Gold >= 100;

            if (btnCannonTower != null)
                btnCannonTower.Enabled = GameManager.Instance.Gold >= 250;

            if (btnMagicTower != null)
                btnMagicTower.Enabled = GameManager.Instance.Gold >= 200;
        }

        // Render game graphics
        private void RenderGame()
        {
            if (gameGraphics == null || pbGameArea == null) return;

            // Clear screen
            gameGraphics.Clear(Color.ForestGreen);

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

            // PAUSE the game timer
            PauseGame();

            // Update panel with tower information
            lblUpgradeTowerName.Text = tower.TowerName;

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

            // RESUME the game timer
            ResumeGame();
        }

        // Pause the game timer
        private void PauseGame()
        {
            if (gameTimer != null)
            {
                gameTimer.Stop();
            }
        }

        // Resume the game timer
        private void ResumeGame()
        {
            if (gameTimer != null)
            {
                gameTimer.Start();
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
            selectedButton.BackColor = Color.Blue;
        }

        // Reset tower button colors
        private void ResetTowerButtonColors()
        {
            if (btnArrowTower != null)
                btnArrowTower.BackColor = Color.Green;

            if (btnCannonTower != null)
                btnCannonTower.BackColor = Color.Red;

            if (btnMagicTower != null)
                btnMagicTower.BackColor = Color.Purple;
        }

        // Show game over message
        private void ShowGameOver()
        {
            var result = MessageBox.Show(
                $"                                   \n" +
                $"          GAME OVER!               \n" +
                $"                                   \n\n" +
                $"🏆  Final Score: {GameManager.Instance.Score}\n" +
                $"⚔️  Waves Survived: {GameManager.Instance.CurrentWave - 1}\n\n" +
                $"───────────────────────────────────\n\n" +
                $"      Do you want to play again?",
                "💀 Tower Defense - Game Over",
                MessageBoxButtons.YesNo,
                   MessageBoxIcon.Exclamation);

            if (result == DialogResult.Yes)
            {
                RestartGame();
            }
            else
            {
                Application.Exit();
            }
        }

        // Restart game
        private void RestartGame()
        {
            GameManager.Instance.ResetGame();
            waveManager.ResetWave();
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
    }
}

