using System;
using System.Drawing;

namespace TowerDefenseGame.Models
{
    /// <summary>
    /// Floating text animation - shows gold rewards, damage numbers, etc.
    /// Demonstrates: Animation, Visual Feedback
    /// </summary>
    public class FloatingText
    {
        // Properties
        public string Text { get; private set; }
        public Point Position { get; private set; }
        public Color TextColor { get; private set; }
        public float Opacity { get; private set; }
        public bool IsFinished { get; private set; }

        private float velocityY; // Upward speed
        private float lifetime; // How long the text has existed
        private float maxLifetime; // When to finish

        /// <summary>
        /// Constructor for floating text
        /// </summary>
        public FloatingText(string text, Point startPosition, Color color)
        {
            Text = text;
            Position = startPosition;
            TextColor = color;
            Opacity = 1.0f;
            IsFinished = false;

            velocityY = -2.0f; // Move upward (negative Y)
            lifetime = 0f;
            maxLifetime = 1.5f; // Exists for 1.5 seconds
        }

        /// <summary>
        /// Update the floating text animation
        /// </summary>
        public void Update()
        {
            if (IsFinished) return;

            // Move upward
            Position = new Point(Position.X, (int)(Position.Y + velocityY));

            // Slow down over time
            velocityY *= 0.96f;

            // Increase lifetime
            lifetime += 0.016f; // Approximately 60 FPS

            // Fade out over time
            float fadeProgress = lifetime / maxLifetime;
            Opacity = 1.0f - fadeProgress;

            // Mark as finished when time is up
            if (lifetime >= maxLifetime)
            {
                IsFinished = true;
                Opacity = 0f;
            }
        }

        /// <summary>
        /// Draw the floating text
        /// </summary>
        public void Draw(Graphics g)
        {
            if (IsFinished || Opacity <= 0) return;

            try
            {
                // Calculate alpha value (0-255)
                int alpha = (int)(Opacity * 255);
                alpha = Math.Max(0, Math.Min(255, alpha)); // Clamp to valid range

                // Create semi-transparent color
                Color drawColor = Color.FromArgb(alpha, TextColor);

                // Draw text with shadow for better visibility
                using (Font font = new Font("Arial", 14, FontStyle.Bold))
                using (SolidBrush shadowBrush = new SolidBrush(Color.FromArgb(alpha / 2, Color.Black)))
                using (SolidBrush textBrush = new SolidBrush(drawColor))
                {
                    // Measure text size for centering
                    SizeF textSize = g.MeasureString(Text, font);
                    float x = Position.X - (textSize.Width / 2);
                    float y = Position.Y - (textSize.Height / 2);

                    // Draw shadow (slightly offset)
                    g.DrawString(Text, font, shadowBrush, x + 2, y + 2);

                    // Draw main text
                    g.DrawString(Text, font, textBrush, x, y);
                }
            }
            catch
            {
                // Silently fail if drawing errors occur
            }
        }

        /// <summary>
        /// Factory method for gold reward text
        /// </summary>
        public static FloatingText CreateGoldText(int goldAmount, Point position)
        {
            return new FloatingText($"+${goldAmount}", position, Color.Gold);
        }

        /// <summary>
        /// Factory method for damage text
        /// </summary>
        public static FloatingText CreateDamageText(int damage, Point position)
        {
            return new FloatingText($"-{damage}", position, Color.OrangeRed);
        }

        /// <summary>
        /// Factory method for score text
        /// </summary>
        public static FloatingText CreateScoreText(int score, Point position)
        {
            return new FloatingText($"+{score}", position, Color.Yellow);
        }
    }
}

