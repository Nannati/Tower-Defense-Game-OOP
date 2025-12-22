using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using TowerDefenseGame.Managers;

namespace TowerDefenseGame.Models
{
    /// <summary>
    /// Magic Tower - Multi Target (Nearest 5 enemies)
    /// Demonstrates: INHERITANCE, POLYMORPHISM
    /// Specs: Damage=25, Range=130, Speed=1.5s, Price=200
    /// </summary>
    public class MagicTower : Tower
    {
        private const int MAX_TARGETS = 5;

        public MagicTower() : base(
            damage: 25,
            range: 130,
            attackSpeed: 1.5,
            price: 200,
            name: "Magic",
            color: Color.Purple)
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
                // Magic Tower: Attack nearest 5 enemies
                foreach (var enemy in targets)
                {
                    DealDamage(enemy);
                }
                LastAttackTime = System.DateTime.Now;
            }
        }

        // Magic Tower targets the NEAREST 5 enemies
        protected override List<Enemy> GetTargets(List<Enemy> enemies)
        {
            return enemies
                .Where(e => e.IsAlive && IsInRange(e))
                .OrderBy(e => GetDistanceToEnemy(e))
                .Take(MAX_TARGETS) // Nearest 5
                .ToList();
        }

        private double GetDistanceToEnemy(Enemy enemy)
        {
            return System.Math.Sqrt(
                System.Math.Pow(enemy.Position.X - Position.X, 2) +
                System.Math.Pow(enemy.Position.Y - Position.Y, 2)
            );
        }

        // Custom draw for Magic Tower
        public override void Draw(Graphics g)
        {
            // Draw range indicator with prominent border
            // Fill the range area
            using (SolidBrush fillBrush = new SolidBrush(Color.FromArgb(30, Color.Purple)))
            {
                g.FillEllipse(fillBrush,
                    Position.X - Range,
                    Position.Y - Range,
                    Range * 2,
                    Range * 2);
            }

            // Draw outer glow effect
            using (Pen glowPen = new Pen(Color.FromArgb(60, Color.Purple), 4))
            {
                g.DrawEllipse(glowPen,
                    Position.X - Range - 1,
                    Position.Y - Range - 1,
                    Range * 2 + 2,
                    Range * 2 + 2);
            }

            // Draw main border
            using (Pen borderPen = new Pen(Color.FromArgb(200, Color.Purple), 3))
            {
                g.DrawEllipse(borderPen,
                    Position.X - Range,
                    Position.Y - Range,
                    Range * 2,
                    Range * 2);
            }

            // Draw tower body (star/diamond shape for magic)
            Point[] diamondPoints = new Point[]
            {
                new Point(Position.X, Position.Y - 20),
                new Point(Position.X + 15, Position.Y),
                new Point(Position.X, Position.Y + 20),
                new Point(Position.X - 15, Position.Y)
            };

            using (SolidBrush brush = new SolidBrush(Color.Purple))
            {
                g.FillPolygon(brush, diamondPoints);
            }

            using (Pen borderPen = new Pen(Color.DarkMagenta, 2))
            {
                g.DrawPolygon(borderPen, diamondPoints);
            }

            // Draw sparkles effect
            using (Pen sparklePen = new Pen(Color.Yellow, 2))
            {
                g.DrawLine(sparklePen, Position.X, Position.Y - 8, Position.X, Position.Y + 8);
                g.DrawLine(sparklePen, Position.X - 8, Position.Y, Position.X + 8, Position.Y);
            }

            // Draw "M" for Magic
            using (Font font = new Font("Arial", 12, FontStyle.Bold))
            using (SolidBrush textBrush = new SolidBrush(Color.White))
            {
                StringFormat sf = new StringFormat();
                sf.Alignment = StringAlignment.Center;
                sf.LineAlignment = StringAlignment.Center;
                g.DrawString("M", font, textBrush, Position.X, Position.Y, sf);
            }
        }
    }
}

