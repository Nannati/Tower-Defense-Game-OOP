using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using TowerDefenseGame.Interfaces;

namespace TowerDefenseGame.Models
{
    /// <summary>
    /// Abstract base class for all towers
    /// Demonstrates: ABSTRACT CLASS, ENCAPSULATION
    /// Required by OOP project specifications
    /// </summary>
    public abstract class Tower : IAttackable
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

        // Draw the tower
        public virtual void Draw(Graphics g)
        {
            // Draw range indicator (semi-transparent circle)
            using (Pen rangePen = new Pen(Color.FromArgb(50, towerColor), 1))
            {
                g.DrawEllipse(rangePen,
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

            // Draw tower border
            using (Pen borderPen = new Pen(Color.Black, 2))
            {
                g.DrawRectangle(borderPen, position.X - 15, position.Y - 15, 30, 30);
            }

            // Draw tower name
            using (Font font = new Font("Arial", 8, FontStyle.Bold))
            using (SolidBrush textBrush = new SolidBrush(Color.White))
            {
                StringFormat sf = new StringFormat();
                sf.Alignment = StringAlignment.Center;
                sf.LineAlignment = StringAlignment.Center;
                g.DrawString(towerName.Substring(0, 1), font, textBrush,
                    new Rectangle(position.X - 15, position.Y - 15, 30, 30), sf);
            }
        }
    }
}

