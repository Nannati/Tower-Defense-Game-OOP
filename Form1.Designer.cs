namespace TowerDefenseGame
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            pnlTop = new Panel();
            btnGameMenu = new Button();
            lblScore = new Label();
            lblWave = new Label();
            lblHealth = new Label();
            lblGold = new Label();
            pnlBottom = new Panel();
            btnStartWave = new Button();
            btnMagicTower = new Button();
            btnCannonTower = new Button();
            btnArrowTower = new Button();
            pbGameArea = new PictureBox();
            pnlTop.SuspendLayout();
            pnlBottom.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pbGameArea).BeginInit();
            SuspendLayout();
            // 
            // pnlTop
            // 
            pnlTop.BackColor = Color.FromArgb(64, 64, 64);
            pnlTop.Controls.Add(btnGameMenu);
            pnlTop.Controls.Add(lblScore);
            pnlTop.Controls.Add(lblWave);
            pnlTop.Controls.Add(lblHealth);
            pnlTop.Controls.Add(lblGold);
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Location = new Point(0, 0);
            pnlTop.Margin = new Padding(5, 6, 5, 6);
            pnlTop.Name = "pnlTop";
            pnlTop.Size = new Size(1726, 124);
            pnlTop.TabIndex = 0;
            // 
            // btnGameMenu
            // 
            btnGameMenu.BackColor = Color.FromArgb(80, 80, 80);
            btnGameMenu.Font = new Font("Arial", 10F, FontStyle.Bold);
            btnGameMenu.ForeColor = Color.White;
            btnGameMenu.Location = new Point(1515, 42);
            btnGameMenu.Name = "btnGameMenu";
            btnGameMenu.Size = new Size(120, 36);
            btnGameMenu.TabIndex = 4;
            btnGameMenu.Text = "☰ MENU ▼";
            btnGameMenu.UseVisualStyleBackColor = false;
            btnGameMenu.Click += btnGameMenu_Click;
            // 
            // lblScore
            // 
            lblScore.AutoSize = true;
            lblScore.Font = new Font("Segoe UI Emoji", 14F, FontStyle.Bold);
            lblScore.ForeColor = Color.Yellow;
            lblScore.Location = new Point(1241, 37);
            lblScore.Margin = new Padding(5, 0, 5, 0);
            lblScore.Name = "lblScore";
            lblScore.Size = new Size(171, 37);
            lblScore.TabIndex = 3;
            lblScore.Text = "⭐ Score: 0";
            lblScore.Click += lblScore_Click;
            // 
            // lblWave
            // 
            lblWave.AutoSize = true;
            lblWave.Font = new Font("Segoe UI Emoji", 14F, FontStyle.Bold);
            lblWave.ForeColor = Color.White;
            lblWave.Location = new Point(961, 37);
            lblWave.Margin = new Padding(5, 0, 5, 0);
            lblWave.Name = "lblWave";
            lblWave.Size = new Size(169, 37);
            lblWave.TabIndex = 2;
            lblWave.Text = "🌊 Wave: 1";
            lblWave.Click += lblWave_Click;
            // 
            // lblHealth
            // 
            lblHealth.AutoSize = true;
            lblHealth.Font = new Font("Arial", 14F, FontStyle.Bold);
            lblHealth.ForeColor = Color.LimeGreen;
            lblHealth.Location = new Point(433, 41);
            lblHealth.Margin = new Padding(5, 0, 5, 0);
            lblHealth.Name = "lblHealth";
            lblHealth.Size = new Size(208, 33);
            lblHealth.TabIndex = 1;
            lblHealth.Text = "❤️ Health: 100";
            lblHealth.Click += lblHealth_Click;
            // 
            // lblGold
            // 
            lblGold.AutoSize = true;
            lblGold.Font = new Font("Segoe UI Emoji", 14F, FontStyle.Bold);
            lblGold.ForeColor = Color.Orange;
            lblGold.Location = new Point(76, 45);
            lblGold.Margin = new Padding(5, 0, 5, 0);
            lblGold.Name = "lblGold";
            lblGold.Size = new Size(191, 37);
            lblGold.TabIndex = 0;
            lblGold.Text = "\U0001fa99 Gold: 200";
            lblGold.Click += lblGold_Click;
            // 
            // pnlBottom
            // 
            pnlBottom.BackColor = Color.FromArgb(64, 64, 64);
            pnlBottom.Controls.Add(btnStartWave);
            pnlBottom.Controls.Add(btnMagicTower);
            pnlBottom.Controls.Add(btnCannonTower);
            pnlBottom.Controls.Add(btnArrowTower);
            pnlBottom.Dock = DockStyle.Bottom;
            pnlBottom.Location = new Point(0, 1063);
            pnlBottom.Margin = new Padding(5, 6, 5, 6);
            pnlBottom.Name = "pnlBottom";
            pnlBottom.Size = new Size(1726, 168);
            pnlBottom.TabIndex = 1;
            // 
            // btnStartWave
            // 
            btnStartWave.BackColor = Color.LimeGreen;
            btnStartWave.Font = new Font("Arial", 12F, FontStyle.Bold);
            btnStartWave.Location = new Point(1304, 31);
            btnStartWave.Margin = new Padding(5, 6, 5, 6);
            btnStartWave.Name = "btnStartWave";
            btnStartWave.Size = new Size(300, 111);
            btnStartWave.TabIndex = 3;
            btnStartWave.Text = "Start Next Wave";
            btnStartWave.UseVisualStyleBackColor = false;
            btnStartWave.Click += btnStartWave_Click;
            // 
            // btnMagicTower
            // 
            btnMagicTower.BackColor = Color.MediumOrchid;
            btnMagicTower.BackgroundImage = (Image)resources.GetObject("btnMagicTower.BackgroundImage");
            btnMagicTower.BackgroundImageLayout = ImageLayout.Zoom;
            btnMagicTower.Font = new Font("Segoe UI Emoji", 10F, FontStyle.Bold);
            btnMagicTower.ForeColor = Color.Black;
            btnMagicTower.Location = new Point(732, 22);
            btnMagicTower.Margin = new Padding(5, 6, 5, 6);
            btnMagicTower.Name = "btnMagicTower";
            btnMagicTower.Size = new Size(318, 111);
            btnMagicTower.TabIndex = 2;
            btnMagicTower.Text = "Magic Tower\r\n💫\r\n200 Gold";
            btnMagicTower.TextAlign = ContentAlignment.MiddleLeft;
            btnMagicTower.UseVisualStyleBackColor = false;
            btnMagicTower.Click += btnMagicTower_Click;
            // 
            // btnCannonTower
            // 
            btnCannonTower.BackColor = Color.LightBlue;
            btnCannonTower.BackgroundImage = (Image)resources.GetObject("btnCannonTower.BackgroundImage");
            btnCannonTower.BackgroundImageLayout = ImageLayout.Zoom;
            btnCannonTower.Font = new Font("Segoe UI Emoji", 10F, FontStyle.Bold);
            btnCannonTower.ForeColor = Color.Black;
            btnCannonTower.Location = new Point(371, 22);
            btnCannonTower.Margin = new Padding(5, 6, 5, 6);
            btnCannonTower.Name = "btnCannonTower";
            btnCannonTower.Size = new Size(318, 111);
            btnCannonTower.TabIndex = 1;
            btnCannonTower.Text = "Cannon Tower\r\n💣\r\n250 Gold";
            btnCannonTower.TextAlign = ContentAlignment.MiddleLeft;
            btnCannonTower.UseVisualStyleBackColor = false;
            btnCannonTower.Click += btnCannonTower_Click;
            // 
            // btnArrowTower
            // 
            btnArrowTower.BackColor = Color.LightSteelBlue;
            btnArrowTower.BackgroundImage = (Image)resources.GetObject("btnArrowTower.BackgroundImage");
            btnArrowTower.BackgroundImageLayout = ImageLayout.Zoom;
            btnArrowTower.Font = new Font("Segoe UI Emoji", 10F, FontStyle.Bold);
            btnArrowTower.ForeColor = Color.Black;
            btnArrowTower.ImageAlign = ContentAlignment.TopCenter;
            btnArrowTower.Location = new Point(26, 22);
            btnArrowTower.Margin = new Padding(5, 6, 5, 6);
            btnArrowTower.Name = "btnArrowTower";
            btnArrowTower.Size = new Size(318, 111);
            btnArrowTower.TabIndex = 0;
            btnArrowTower.Text = "Arrow Tower\r\n🏹\r\n100 Gold";
            btnArrowTower.TextAlign = ContentAlignment.MiddleLeft;
            btnArrowTower.UseVisualStyleBackColor = false;
            btnArrowTower.Click += btnArrowTower_Click;
            // 
            // pbGameArea
            // 
            pbGameArea.BackColor = Color.FromArgb(30, 30, 30);
            pbGameArea.BackgroundImageLayout = ImageLayout.None;
            pbGameArea.Dock = DockStyle.Fill;
            pbGameArea.Location = new Point(0, 124);
            pbGameArea.Margin = new Padding(6, 7, 6, 7);
            pbGameArea.Name = "pbGameArea";
            pbGameArea.Size = new Size(1726, 939);
            pbGameArea.TabIndex = 2;
            pbGameArea.TabStop = false;
            pbGameArea.Click += pbGameArea_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1726, 1231);
            Controls.Add(pbGameArea);
            Controls.Add(pnlBottom);
            Controls.Add(pnlTop);
            FormBorderStyle = FormBorderStyle.SizableToolWindow;
            Margin = new Padding(5, 6, 5, 6);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Tower Defense Game - OOP Project 2025-2026";
            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            pnlBottom.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pbGameArea).EndInit();
            ResumeLayout(false);
        }

        #endregion
    }
}

