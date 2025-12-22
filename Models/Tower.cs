using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using Microsoft.VisualBasic.Logging;
using TowerDefenseGame.Interfaces;

namespace TowerDefenseGame.Models
{
    /// <summary>
    /// Abstract base class for all towers
    /// Demonstrates: ABSTRACT CLASS, ENCAPSULATION
    /// Required by OOP project specifications
    /// </summary>
    public abstract class Tower : IAttackable, IUpgradable
    {
        // ENCAPSULATION: Private fields with public properties
        private int damage;
        private int range;
        private double attackSpeed;
        private int price;
        private Point position;
        private DateTime lastAttackTime;
        private Color towerColor;
        private string towerName;
        private int level;
        private int baseDamage;
        private int baseRange;
        private const int MaxLevel = 5;

        // Public Properties (Encapsulation)
        public int Damage
        {
            get { return damage; }
            protected set { damage = value; }
        }

        public int Range
        {
            get { return range; }
            protected set { range = value; }
        }

        public double AttackSpeed
        {
            get { return attackSpeed; }
            protected set { attackSpeed = value; }
        }

        public int Price
        {
            get { return price; }
            protected set { price = value; }
        }

        public Point Position
        {
            get { return position; }
            set { position = value; }
        }

        public Color TowerColor
        {
            get { return towerColor; }
            protected set { towerColor = value; }
        }

        public string TowerName
        {
            get { return towerName; }
            protected set { towerName = value; }
        }

        public DateTime LastAttackTime
        {
            get { return lastAttackTime; }
            protected set { lastAttackTime = value; }
        }

        // Constructor
        protected Tower(int damage, int range, double attackSpeed, int price, string name, Color color)
        {
            this.damage = damage;
            this.range = range;
            this.attackSpeed = attackSpeed;
            this.price = price;
            this.towerName = name;
            this.towerColor = color;
            this.lastAttackTime = DateTime.MinValue;
            this.level = 1;
            this.baseDamage = damage;
            this.baseRange = range;
        }

        // POLYMORPHISM: Abstract method to be overridden by derived classes
        public abstract void Attack();

        // Abstract method for getting targets (different targeting logic per tower)
        protected abstract List<Enemy> GetTargets(List<Enemy> enemies);

        // IAttackable interface implementation
        public bool CanAttack()
        {
            TimeSpan timeSinceLastAttack = DateTime.Now - lastAttackTime;
            return timeSinceLastAttack.TotalSeconds >= attackSpeed;
        }

        public int GetRange()
        {
            return range;
        }

        public Point GetPosition()
        {
            return position;
        }

        // Helper method: Check if enemy is in range
        protected bool IsInRange(Enemy enemy)
        {
            if (enemy == null) return false;

            double distance = Math.Sqrt(
                Math.Pow(enemy.Position.X - position.X, 2) +
                Math.Pow(enemy.Position.Y - position.Y, 2)
            );

            return distance <= range;
        }

        // Helper method: Deal damage to an enemy
        protected void DealDamage(Enemy enemy)
        {
            if (enemy != null && enemy.IsAlive)
            {
                enemy.TakeDamage(damage);
            }
        }

       //Draw the tower using Paint event logic
        public virtual void Draw(Graphics g)
        {
            // Draw range indicator with prominent border
            // Fill the range area with semi-transparent color
            using (SolidBrush fillBrush = new SolidBrush(Color.FromArgb(30, towerColor)))
            {
                g.FillEllipse(fillBrush,
                    position.X - range,
                    position.Y - range,
                    range * 2,
                    range * 2);
            }

            // Draw outer glow effect for depth
            using (Pen glowPen = new Pen(Color.FromArgb(60, Color.Red), 4))
            {
                g.DrawEllipse(glowPen,
                    position.X - range - 1,
                    position.Y - range - 1,
                    range * 2 + 2,
                    range * 2 + 2);
            }

            // Draw main border (bright and visible like in the image)
            using (Pen borderPen = new Pen(Color.FromArgb(200, Color.LimeGreen), 3))

            {
                g.DrawEllipse(borderPen, 
                    position.X - range,
                    position.Y - range,
                    range * 2,
                    range * 2);
            }

            // Draw tower body
            using (SolidBrush brush = new SolidBrush(towerColor))
            {
                g.FillRectangle(brush, position.X - 15, position.Y - 15, 30, 30);
            }

            // Draw colored border based on level (stronger towers = brighter borders)
            Color borderColor = GetBorderColorByLevel();
            int borderWidth = level > 1 ? 3 : 2;

            using (Pen borderPen = new Pen(borderColor, borderWidth))
            {
                g.DrawRectangle(borderPen, position.X - 15, position.Y - 15, 30, 30);
            }

            // Draw tower name/icon
            using (Font font = new Font("Arial", 8, FontStyle.Bold))
            using (SolidBrush textBrush = new SolidBrush(Color.White))
            {
                StringFormat sf = new StringFormat();
                sf.Alignment = StringAlignment.Center;
                sf.LineAlignment = StringAlignment.Center;
                g.DrawString(towerName.Substring(0, 1), font, textBrush,
                    new Rectangle(position.X - 15, position.Y - 15, 30, 30), sf);
            }

            // Draw level indicator text on top of tower
            if (level > 1)
            {
                using (Font font = new Font("Arial", 9, FontStyle.Bold))
                using (SolidBrush textBrush = new SolidBrush(Color.Yellow))
                using (SolidBrush shadowBrush = new SolidBrush(Color.Black))
                {
                    string levelText = $"Lv {level}";

                    // Draw shadow for better readability
                    g.DrawString(levelText, font, shadowBrush, position.X - 11, position.Y + 19);

                    // Draw level text
                    g.DrawString(levelText, font, textBrush, position.X - 12, position.Y + 18);
                }
    }
}
        // Get border color based on tower level
        private Color GetBorderColorByLevel()
        {
            switch (level)
            {
                case 1:
                    return Color.Black;          // Level 1: Black (default)
                case 2:
                    return Color.Yellow;         // Level 2: Yellow
                case 3:
                    return Color.Red;            // Level 3: Red
                case 4:
                    return Color.Purple;         // Level 4: Purple
                case 5:
                    return Color.Gold;           // Level 5: Gold (MAX)
                default:
                    return Color.Black;
            }
        }

        // IUpgradable interface implementation
        public bool Upgrade()
        {
            if (!CanUpgrade())
                return false;

            level++;

            // Increase stats by 25% per level
            damage = (int)(baseDamage * (1 + (level - 1) * 0.25));
            range = (int)(baseRange * (1 + (level - 1) * 0.15));

            // Slightly increase attack speed (reduce cooldown)
            attackSpeed = Math.Max(0.1, attackSpeed * 0.95);

            // Change tower color based on level
            UpdateTowerColorByLevel();

            return true;
        }

        // Update tower color based on level
        private void UpdateTowerColorByLevel()
        {
            // Get the base color and make it progressively brighter/more saturated
            int r = towerColor.R;
            int g = towerColor.G;
            int b = towerColor.B;

            // Increase brightness and saturation based on level
            float brightnessBoost = 1.0f + (level - 1) * 0.15f; // 15% brighter per level

            r = Math.Min(255, (int)(r * brightnessBoost));
            g = Math.Min(255, (int)(g * brightnessBoost));
            b = Math.Min(255, (int)(b * brightnessBoost));

            towerColor = Color.FromArgb(r, g, b);
        }

        public int GetLevel()
        {
            return level;
        }

        public int GetUpgradeCost()
        {
            // Cost increases exponentially: 50% of base price per level
            return (int)(price * 0.5 * level);
        }

        public bool CanUpgrade()
        {
            return level < MaxLevel;
        }
    }
}


