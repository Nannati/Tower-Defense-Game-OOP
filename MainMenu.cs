using System;
using System.Drawing;
using System.Windows.Forms;

namespace TowerDefenseGame
{
    /// <summary>
    /// Main Menu Form - Entry point for the game
    /// Features: Stylish buttons with hover effects, game navigation
    /// </summary>
    public class MainMenu : Form
    {
        // UI Components
        private Label lblTitle;
        private Button btnStartGame;
        private Button btnHowToPlay;
        private Button btnExit;

        // Colors
        private readonly Color darkButtonColor = Color.FromArgb(45, 45, 48);
        private readonly Color hoverColor = Color.FromArgb(255, 215, 0); // Gold
        private readonly Color textColor = Color.White;

        public MainMenu()
        {
            InitializeComponent();
            SetupUI();

            // Handle form resize to keep elements centered
            this.Resize += MainMenu_Resize;
        }

        private void MainMenu_Resize(object sender, EventArgs e)
        {
            // Recalculate positions when form is resized
            if (lblTitle != null && btnStartGame != null)
            {
                int formWidth = this.ClientSize.Width;
                int formHeight = this.ClientSize.Height;

                // Re-center title
                lblTitle.Location = new Point((formWidth - lblTitle.Width) / 2, lblTitle.Location.Y);

                // Re-center buttons
                int buttonX = (formWidth - btnStartGame.Width) / 2;
                btnStartGame.Location = new Point(buttonX, btnStartGame.Location.Y);
                btnHowToPlay.Location = new Point(buttonX, btnHowToPlay.Location.Y);
                btnExit.Location = new Point(buttonX, btnExit.Location.Y);

                // Re-center footer
                foreach (Control ctrl in this.Controls)
                {
                    if (ctrl is Label && ctrl.Text.Contains("©"))
                    {
                        ctrl.Location = new Point((formWidth - ctrl.Width) / 2, formHeight - 40);
                    }
                }
            }
        }

        private void InitializeComponent()
        {
            SuspendLayout();
            // 
            // MainMenu
            // 
            BackColor = Color.FromArgb(30, 30, 30);
            ClientSize = new Size(1048, 540);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "MainMenu";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Tower Defense - Main Menu";
            Load += MainMenu_Load;
            ResumeLayout(false);
        }

        private void SetupUI()
        {
            // Calculate center positions based on form client size
            int formWidth = this.ClientSize.Width;
            int formHeight = this.ClientSize.Height;


            // ============================================
            // TITLE LABEL - "TOWER DEFENSE"
            // ============================================
            
            int titleWidth = 700;
            int titleHeight = 100;
            int titleX = (formWidth - titleWidth) / 2;
            int titleY = 60;

            lblTitle = new Label();
            lblTitle.Text = "🏰 TOWER DEFENSE 🏰";
            lblTitle.Font = new Font("Arial", 42, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(255, 215, 0); // Gold
            lblTitle.AutoSize = false;
            lblTitle.Size = new Size(titleWidth, titleHeight);
            lblTitle.Location = new Point(titleX, titleY);
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;

            // Add shadow effect with second label
            Label lblTitleShadow = new Label();
            lblTitleShadow.Text = "🏰 TOWER DEFENSE 🏰";
            lblTitleShadow.Font = new Font("Arial", 42, FontStyle.Bold);
            lblTitleShadow.ForeColor = Color.FromArgb(20, 20, 20);
            lblTitleShadow.AutoSize = false;
            lblTitleShadow.Size = new Size(titleWidth, titleHeight);
            lblTitleShadow.Location = new Point(titleX + 3, titleY + 3);
            lblTitleShadow.TextAlign = ContentAlignment.MiddleCenter;

            this.Controls.Add(lblTitleShadow);
            this.Controls.Add(lblTitle);
            lblTitle.BringToFront();

            // ============================================
            // START GAME BUTTON
            // ============================================
            int buttonWidth = 300;
            int buttonHeight = 60;
            int buttonX = (formWidth - buttonWidth) / 2;
            int buttonSpacing = 80; // Space between buttons
            int firstButtonY = 220; // Starting Y position for first button

            // START GAME BUTTON
            btnStartGame = CreateStyledButton("▶ START GAME", new Point(buttonX, firstButtonY));
            btnStartGame.Click += BtnStartGame_Click;
            this.Controls.Add(btnStartGame);

            // ============================================
            // HOW TO PLAY BUTTON
            // ============================================
            btnHowToPlay = CreateStyledButton("📖 HOW TO PLAY", new Point(buttonX, firstButtonY + buttonSpacing));
            btnHowToPlay.Click += BtnHowToPlay_Click;
            this.Controls.Add(btnHowToPlay);

            // ============================================
            // EXIT BUTTON
            // ============================================
            btnExit = CreateStyledButton("❌ EXIT", new Point(buttonX, firstButtonY + (buttonSpacing * 2)));
            btnExit.Click += BtnExit_Click;
            this.Controls.Add(btnExit);

            // ============================================
            // FOOTER LABEL
            // ============================================
            Label lblFooter = new Label();
            lblFooter.Text = "© 2025 | OOP Tower Defense Game";
            lblFooter.Font = new Font("Arial", 9, FontStyle.Italic);
            lblFooter.ForeColor = Color.Gray;
            lblFooter.AutoSize = true;
            this.Controls.Add(lblFooter);

            // Center footer after adding it (so AutoSize calculates width)
            lblFooter.Location = new Point((formWidth - lblFooter.Width) / 2, formHeight - 40);
        }

        /// <summary>
        /// Creates a stylish button with hover effects
        /// </summary>
        private Button CreateStyledButton(string text, Point location)
        {
            Button btn = new Button();
            btn.Text = text;
            btn.Size = new Size(300, 60);
            btn.Location = location;
            btn.Font = new Font("Arial", 16, FontStyle.Bold);
            btn.ForeColor = textColor;
            btn.BackColor = darkButtonColor;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 2;
            btn.FlatAppearance.BorderColor = Color.FromArgb(100, 100, 100);
            btn.Cursor = Cursors.Hand;

            // Add hover effects
            btn.MouseEnter += Button_MouseEnter;
            btn.MouseLeave += Button_MouseLeave;

            return btn;
        }

        // ============================================
        // HOVER EFFECTS
        // ============================================

        private void Button_MouseEnter(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            if (btn != null)
            {
                btn.BackColor = hoverColor;
                btn.ForeColor = Color.Black;
                btn.FlatAppearance.BorderColor = Color.White;
            }
        }

        private void Button_MouseLeave(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            if (btn != null)
            {
                btn.BackColor = darkButtonColor;
                btn.ForeColor = textColor;
                btn.FlatAppearance.BorderColor = Color.FromArgb(100, 100, 100);
            }
        }

        // ============================================
        // BUTTON CLICK HANDLERS
        // ============================================

        /// <summary>
        /// Start Game - Opens Form1 (the actual game)
        /// </summary>
        private void BtnStartGame_Click(object sender, EventArgs e)
        {
            // Hide the main menu
            this.Hide();

            // Create and show the game form
            Form1 gameForm = new Form1();

            // When game form closes, shut down entire application
            gameForm.FormClosed += (s, args) => Application.Exit();

            gameForm.Show();
        }

        /// <summary>
        /// How to Play - Shows game instructions
        /// </summary>
        private void BtnHowToPlay_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "🎮 HOW TO PLAY TOWER DEFENSE\n\n" +
                "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n" +
                "🎯 OBJECTIVE:\n" +
                "   Stop enemies from reaching the end of the path!\n\n" +
                "🏰 TOWERS:\n" +
                "   • Arrow Tower ($100) - Fast, light damage\n" +
                "   • Magic Tower ($200) - Medium speed, magic damage\n" +
                "   • Cannon Tower ($250) - Slow, heavy damage\n\n" +
                "📍 PLACING TOWERS:\n" +
                "   1. Click a tower button at the bottom\n" +
                "   2. Click on the green field (not on the path!)\n" +
                "   3. Tower is placed if you have enough gold\n\n" +
                "⬆️ UPGRADING TOWERS:\n" +
                "   1. Click on any placed tower\n" +
                "   2. Upgrade panel appears (game pauses)\n" +
                "   3. Click [UPGRADE] to improve stats\n" +
                "   4. Towers get colored borders when upgraded!\n\n" +
                "🌊 WAVES:\n" +
                "   • Click 'Start Wave' button to begin\n" +
                "   • Defeat all enemies to earn gold\n" +
                "   • Each wave gets harder!\n\n" +
                "💰 GOLD:\n" +
                "   • Earn gold by defeating enemies\n" +
                "   • Use gold to buy and upgrade towers\n\n" +
                "❤️ HEALTH:\n" +
                "   • You have 100 health\n" +
                "   • Lose health when enemies reach the end\n" +
                "   • Game over at 0 health!\n\n" +
                "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n" +
                "Good luck, Commander! 🎖️",
                "How to Play",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        /// <summary>
        /// Exit - Closes the application
        /// </summary>
        private void BtnExit_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show(
                "Are you sure you want to exit?",
                "Exit Game",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void MainMenu_Load(object sender, EventArgs e)
        {

        }
    }
}

