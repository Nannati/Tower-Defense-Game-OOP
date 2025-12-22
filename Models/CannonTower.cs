using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using TowerDefenseGame.Managers;

namespace TowerDefenseGame.Models
{
    /// <summary>
    /// Cannon Tower - Multi Target (All enemies in range)
    /// Demonstrates: INHERITANCE, POLYMORPHISM
    /// Specs: Damage=50, Range=120, Speed=3.0s, Price=250
    /// </summary>
    public class CannonTower : Tower
    {
        public CannonTower() : base(
            damage: 50,
            range: 120,
            attackSpeed: 3.0,
            price: 250,
            name: "Cannon",
            color: Color.Red)
        {
        }

        // POLYMORPHISM: Override abstract method with specific behavior
        public override void Attack()
        {
            if (!CanAttack()) return;

            var enemies = GameManager.Instance?.GetEnemies();
            if (enemies == null || enemies.Count == 0) return;

            var targets = GetTargets(enemies);
            if (targets.Count > 0)
            {
                // Cannon Tower: Attack ALL enemies in range
                foreach (var enemy in targets)
                {
                    DealDamage(enemy);
                }
                LastAttackTime = System.DateTime.Now;
            }
        }

        // Cannon Tower targets ALL enemies in range
        protected override List<Enemy> GetTargets(List<Enemy> enemies)
        {
            return enemies
                .Where(e => e.IsAlive && IsInRange(e))
                .ToList(); // All targets in range
        }

        // Custom draw for Cannon Tower
        public override void Draw(Graphics g)
        {
            // Draw range indicator with prominent border
            // Fill the range area
            using (SolidBrush fillBrush = new SolidBrush(Color.FromArgb(30, Color.Red)))
            {
                g.FillEllipse(fillBrush,
                    Position.X - Range,
                    Position.Y - Range,
                    Range * 2,
                    Range * 2);
            }

            // Draw outer glow effect
            using (Pen glowPen = new Pen(Color.FromArgb(60, Color.Red), 4))
            {
                g.DrawEllipse(glowPen,
                    Position.X - Range - 1,
                    Position.Y - Range - 1,
                    Range * 2 + 2,
                    Range * 2 + 2);
            }

            // Draw main border
            using (Pen borderPen = new Pen(Color.FromArgb(200, Color.Red), 3))
            {
                g.DrawEllipse(borderPen,
                    Position.X - Range,
                    Position.Y - Range,
                    Range * 2,
                    Range * 2);
            }

            // Draw tower body (circle for cannon)
            using (SolidBrush brush = new SolidBrush(Color.Red))
            {
                g.FillEllipse(brush, Position.X - 18, Position.Y - 18, 36, 36);
            }

            using (Pen borderPen = new Pen(Color.DarkRed, 2))
            {
                g.DrawEllipse(borderPen, Position.X - 18, Position.Y - 18, 36, 36);
            }

            // Draw cannon barrel
            using (SolidBrush barrelBrush = new SolidBrush(Color.DarkRed))
            {
                g.FillRectangle(barrelBrush, Position.X - 3, Position.Y - 25, 6, 15);
            }

            // Draw "C" for Cannon
            using (Font font = new Font("Arial", 12, FontStyle.Bold))
            using (SolidBrush textBrush = new SolidBrush(Color.White))
            {
                StringFormat sf = new StringFormat();
                sf.Alignment = StringAlignment.Center;
                sf.LineAlignment = StringAlignment.Center;
                g.DrawString("C", font, textBrush, Position.X, Position.Y, sf);
            }
        }
    }
}

