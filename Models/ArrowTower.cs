using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using TowerDefenseGame.Managers;

namespace TowerDefenseGame.Models
{
    /// <summary>
    /// Arrow Tower - Single Target (Nearest Enemy)
    /// Demonstrates: INHERITANCE, POLYMORPHISM
    /// Specs: Damage=15, Range=150, Speed=1.0s, Price=100
    /// </summary>
    public class ArrowTower : Tower
    {
        public ArrowTower() : base(
            damage: 15,
            range: 150,
            attackSpeed: 1.0,
            price: 100,
            name: "Arrow",
            color: Color.DarkBlue)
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
                // Arrow Tower: Attack only the nearest enemy
                DealDamage(targets[0]);
                LastAttackTime = System.DateTime.Now;
            }
        }

        // Arrow Tower targets the NEAREST single enemy
        protected override List<Enemy> GetTargets(List<Enemy> enemies)
        {
            var enemiesInRange = enemies
                .Where(e => e.IsAlive && IsInRange(e))
                .OrderBy(e => GetDistanceToEnemy(e))
                .ToList();

            if (enemiesInRange.Count > 0)
            {
                return new List<Enemy> { enemiesInRange[0] }; // Single target
            }

            return new List<Enemy>();
        }

        private double GetDistanceToEnemy(Enemy enemy)
        {
            return System.Math.Sqrt(
                System.Math.Pow(enemy.Position.X - Position.X, 2) +
                System.Math.Pow(enemy.Position.Y - Position.Y, 2)
            );
        }

        // Custom draw for Arrow Tower
        public override void Draw(Graphics g)
        {
            // Draw range indicator with prominent border
            // Fill the range area
            using (SolidBrush fillBrush = new SolidBrush(Color.FromArgb(30, Color.DarkBlue)))
            {
                g.FillEllipse(fillBrush,
                    Position.X - Range,
                    Position.Y - Range,
                    Range * 2,
                    Range * 2);
            }

            // Draw outer glow effect
            using (Pen glowPen = new Pen(Color.FromArgb(60, Color.SlateGray), 4))
            {
                g.DrawEllipse(glowPen,
                    Position.X - Range - 1,
                    Position.Y - Range - 1,
                    Range * 2 + 2,
                    Range * 2 + 2);
            }

            // Draw main border
            using (Pen borderPen = new Pen(Color.FromArgb(200, Color.SlateGray), 3))
            {
                g.DrawEllipse(borderPen,
                    Position.X - Range,
                    Position.Y - Range,
                    Range * 2,
                    Range * 2);
            }

            // Draw tower body (triangle shape for arrow)
            Point[] trianglePoints = new Point[]
            {
                new Point(Position.X, Position.Y - 20),
                new Point(Position.X - 15, Position.Y + 15),
                new Point(Position.X + 15, Position.Y + 15)
            };

            using (SolidBrush brush = new SolidBrush(Color.SlateGray))
            {
                g.FillPolygon(brush, trianglePoints);
            }

            using (Pen borderPen = new Pen(Color.SlateGray, 2))
            {
                g.DrawPolygon(borderPen, trianglePoints);
            }

            // Draw "A" for Arrow
            using (Font font = new Font("Arial", 12, FontStyle.Bold))
            using (SolidBrush textBrush = new SolidBrush(Color.White))
            {
                StringFormat sf = new StringFormat();
                sf.Alignment = StringAlignment.Center;
                sf.LineAlignment = StringAlignment.Center;
                g.DrawString("A", font, textBrush, Position.X, Position.Y + 5, sf);
            }
        }
    }
}

