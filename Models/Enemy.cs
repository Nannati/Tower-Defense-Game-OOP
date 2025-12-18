using System;
using System.Collections.Generic;
using System.Drawing;

namespace TowerDefenseGame.Models
{
    /// <summary>
    /// Enemy class - Moves along path and has health
    /// Demonstrates: ENCAPSULATION
    /// </summary>
    public class Enemy
    {
        // ENCAPSULATION: Private fields
        private int maxHealth;
        private int currentHealth;
        private int speed;
        private int goldReward;
        private int healthDamage;
        private Point position;
        private int currentWaypointIndex;
        private Color enemyColor;
        private bool isAlive;

        // Public Properties (Encapsulation)
        public int MaxHealth
        {
            get { return maxHealth; }
            private set { maxHealth = value; }
        }

        public int CurrentHealth
        {
            get { return currentHealth; }
            private set { currentHealth = value; }
        }

        public int Speed
        {
            get { return speed; }
            set { speed = value; }
        }

        public int GoldReward
        {
            get { return goldReward; }
            private set { goldReward = value; }
        }

        public int HealthDamage
        {
            get { return healthDamage; }
            private set { healthDamage = value; }
        }

        public Point Position
        {
            get { return position; }
            set { position = value; }
        }

        public int CurrentWaypointIndex
        {
            get { return currentWaypointIndex; }
            set { currentWaypointIndex = value; }
        }

        public Color EnemyColor
        {
            get { return enemyColor; }
            set { enemyColor = value; }
        }

        public bool IsAlive
        {
            get { return isAlive; }
            private set { isAlive = value; }
        }

        public bool ReachedEnd { get; set; }

        // Constructor
        public Enemy(int health, int speed, int goldReward, int healthDamage, Point startPosition)
        {
            this.maxHealth = health;
            this.currentHealth = health;
            this.speed = speed;
            this.goldReward = goldReward;
            this.healthDamage = healthDamage;
            this.position = startPosition;
            this.currentWaypointIndex = 0;
            this.isAlive = true;
            this.ReachedEnd = false;
            this.enemyColor = Color.Orange;
        }

        // Take damage from tower
        public void TakeDamage(int damage)
        {
            currentHealth -= damage;
            if (currentHealth <= 0)
            {
                currentHealth = 0;
                isAlive = false;
            }
        }

        // Move along the path
        public void Move(List<Point> waypoints)
        {
            if (!isAlive || ReachedEnd) return;

            if (currentWaypointIndex >= waypoints.Count)
            {
                ReachedEnd = true;
                return;
            }

            Point targetWaypoint = waypoints[currentWaypointIndex];

            // Calculate direction to waypoint
            int dx = targetWaypoint.X - position.X;
            int dy = targetWaypoint.Y - position.Y;
            double distance = Math.Sqrt(dx * dx + dy * dy);

            // If close enough to waypoint, move to next one
            if (distance < speed)
            {
                position = targetWaypoint;
                currentWaypointIndex++;
                
                if (currentWaypointIndex >= waypoints.Count)
                {
                    ReachedEnd = true;
                }
            }
            else
            {
                // Move towards waypoint
                double ratio = speed / distance;
                position = new Point(
                    (int)(position.X + dx * ratio),
                    (int)(position.Y + dy * ratio)
                );
            }
        }

        // Draw the enemy
        public void Draw(Graphics g)
        {
            if (!isAlive) return;

            // Enemy body
            using (SolidBrush brush = new SolidBrush(enemyColor))
            {
                g.FillEllipse(brush, position.X - 12, position.Y - 12, 24, 24);
            }

            // Enemy border
            using (Pen borderPen = new Pen(Color.Black, 2))
            {
                g.DrawEllipse(borderPen, position.X - 12, position.Y - 12, 24, 24);
            }

            // Health bar background
            g.FillRectangle(Brushes.Red, position.X - 15, position.Y - 20, 30, 4);

            // Health bar foreground
            float healthPercentage = (float)currentHealth / maxHealth;
            g.FillRectangle(Brushes.Green, position.X - 15, position.Y - 20, (int)(30 * healthPercentage), 4);
        }

        // Static factory method for creating enemies with wave scaling
        public static Enemy CreateEnemy(int wave, Point startPosition)
        {
            // Scale health, speed, and rewards based on wave number
            int health = 50 + (wave * 10);
            int speed = 2 + (wave / 3);
            int goldReward = 20 + (wave * 5);
            int healthDamage = 10 + (wave * 2);

            return new Enemy(health, speed, goldReward, healthDamage, startPosition);
        }
    }
}

