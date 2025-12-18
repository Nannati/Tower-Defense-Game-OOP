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

        // Game components
        private System.Windows.Forms.Timer gameTimer;
        private WaveManager waveManager;
        private Bitmap gameBuffer;
        private Graphics gameGraphics;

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

            UpdateUI();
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

        // Handle game area click (place tower)
        private void pbGameArea_Click(object sender, EventArgs e)
        {
            if (GameManager.Instance.SelectedTowerType == null) return;

            MouseEventArgs me = e as MouseEventArgs;
            if (me == null) return;

            Point clickPosition = me.Location;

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

