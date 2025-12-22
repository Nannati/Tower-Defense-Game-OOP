using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using TowerDefenseGame.Models;

namespace TowerDefenseGame.Managers
{
    /// <summary>
    /// Singleton Game Manager - Manages all game state
    /// </summary>
    public class GameManager
    {
        private static GameManager instance;
        private List<Tower> towers;
        private List<Enemy> enemies;
        private List<FloatingText> floatingTexts;
        private List<Point> pathWaypoints;
        private int gold;
        private int health;
        private int currentWave;
        private int score;
        private bool isGameOver;
        private Tower selectedTowerType;

        // Singleton Instance
        public static GameManager Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new GameManager();
                }
                return instance;
            }
        }

        // Properties
        public int Gold
        {
            get { return gold; }
            private set { gold = value; }
        }

        public int Health
        {
            get { return health; }
            private set { health = value; }
        }

        public int CurrentWave
        {
            get { return currentWave; }
            private set { currentWave = value; }
        }

        public int Score
        {
            get { return score; }
            private set { score = value; }
        }

        public bool IsGameOver
        {
            get { return isGameOver; }
            private set { isGameOver = value; }
        }

        public Tower SelectedTowerType
        {
            get { return selectedTowerType; }
            set { selectedTowerType = value; }
        }

        // Private constructor (Singleton)
        private GameManager()
        {
            towers = new List<Tower>();
            enemies = new List<Enemy>();
            floatingTexts = new List<FloatingText>();
            pathWaypoints = new List<Point>();
            InitializeGame();
        }

        // Initialize game state
        public void InitializeGame()
        {
            gold = 2000; // Starting gold
            health = 100; // Starting health
            currentWave = 0;
            score = 0;
            isGameOver = false;
            selectedTowerType = null;

            towers.Clear();
            enemies.Clear();
            
            // Create default path
            CreateDefaultPath();
        }

        // Create a default path for enemies
        private void CreateDefaultPath()
        {
            pathWaypoints.Clear();
            
            // Simple path from left to right with curves
            pathWaypoints.Add(new Point(50, 250));
            pathWaypoints.Add(new Point(200, 250));
            pathWaypoints.Add(new Point(200, 150));
            pathWaypoints.Add(new Point(350, 150));
            pathWaypoints.Add(new Point(350, 350));
            pathWaypoints.Add(new Point(500, 350));
            pathWaypoints.Add(new Point(500, 200));
            pathWaypoints.Add(new Point(700, 200));
            pathWaypoints.Add(new Point(700, 400));
            pathWaypoints.Add(new Point(950, 400));
        }

        // Get path waypoints
        public List<Point> GetPathWaypoints()
        {
            return new List<Point>(pathWaypoints);
        }

        // Add a tower at position
        public bool AddTower(Tower tower, Point position)
        {
            if (tower == null) return false;

            // Check if player has enough gold
            if (gold < tower.Price)
            {
                return false;
            }

            // Check if position is on path
            if (IsPositionOnPath(position))
            {
                return false;
            }

            // Check if too close to another tower
            foreach (var existingTower in towers)
            {
                double distance = Math.Sqrt(
                    Math.Pow(existingTower.Position.X - position.X, 2) +
                    Math.Pow(existingTower.Position.Y - position.Y, 2)
                );

                if (distance < 40) // Minimum distance between towers
                {
                    return false;
                }
            }

            tower.Position = position;
            towers.Add(tower);
            gold -= tower.Price;
            
            return true;
        }

        // Check if position is on the path
        private bool IsPositionOnPath(Point position)
        {
            const int pathWidth = 40;

            for (int i = 0; i < pathWaypoints.Count - 1; i++)
            {
                Point p1 = pathWaypoints[i];
                Point p2 = pathWaypoints[i + 1];

                // Calculate distance from point to line segment
                double distance = DistanceFromPointToLineSegment(position, p1, p2);

                if (distance < pathWidth)
                {
                    return true;
                }
            }

            return false;
        }

        // Calculate distance from point to line segment
        private double DistanceFromPointToLineSegment(Point p, Point lineStart, Point lineEnd)
        {
            double lengthSquared = Math.Pow(lineEnd.X - lineStart.X, 2) + Math.Pow(lineEnd.Y - lineStart.Y, 2);

            if (lengthSquared == 0)
            {
                return Math.Sqrt(Math.Pow(p.X - lineStart.X, 2) + Math.Pow(p.Y - lineStart.Y, 2));
            }

            double t = Math.Max(0, Math.Min(1,
                ((p.X - lineStart.X) * (lineEnd.X - lineStart.X) +
                 (p.Y - lineStart.Y) * (lineEnd.Y - lineStart.Y)) / lengthSquared));

            Point projection = new Point(
                (int)(lineStart.X + t * (lineEnd.X - lineStart.X)),
                (int)(lineStart.Y + t * (lineEnd.Y - lineStart.Y))
            );

            return Math.Sqrt(Math.Pow(p.X - projection.X, 2) + Math.Pow(p.Y - projection.Y, 2));
        }

        // Add enemy
        public void AddEnemy(Enemy enemy)
        {
            if (enemy != null)
            {
                enemies.Add(enemy);
            }
        }

        // Get all enemies
        public List<Enemy> GetEnemies()
        {
            return enemies;
        }

        // Get all towers
        public List<Tower> GetTowers()
        {
            return towers;
        }
        // Get all floating texts
        public List<FloatingText> GetFloatingTexts()
        {
            return floatingTexts;
        }

        // Add floating text manually (for special events)
        public void AddFloatingText(FloatingText floatingText)
        {
            if (floatingText != null)
            {
                floatingTexts.Add(floatingText);
            }
        }
        // Remove a tower (for selling)
        public bool RemoveTower(Tower tower)
        {
            if (tower != null && towers.Contains(tower))
            {
                towers.Remove(tower);
                return true;
            }
            return false;
        }

        // Update game state
        public void Update()
        {
            if (isGameOver) return;

            // Move enemies
            for (int i = enemies.Count - 1; i >= 0; i--)
            {
                Enemy enemy = enemies[i];
                enemy.Move(pathWaypoints);

                // Check if enemy reached the end
                if (enemy.ReachedEnd && enemy.IsAlive)
                {
                    health -= enemy.HealthDamage;
                    enemies.RemoveAt(i);
                    
                    if (health <= 0)
                    {
                        health = 0;
                        isGameOver = true;
                    }
                }
                // Remove dead enemies and give rewards
                else if (!enemy.IsAlive)
                {
                    // Create floating text for gold reward
                    Point textPosition = new Point(enemy.Position.X, enemy.Position.Y - 20);
                    floatingTexts.Add(FloatingText.CreateGoldText(enemy.GoldReward, textPosition));

                    gold += enemy.GoldReward;
                    score += enemy.GoldReward * 2;
                    enemies.RemoveAt(i);
                }
            }

            // Towers attack
            foreach (var tower in towers)
            {
                tower.Attack();
            }
            // Update floating texts
            for (int i = floatingTexts.Count - 1; i >= 0; i--)
            {
                floatingTexts[i].Update();

                // Remove finished floating texts
                if (floatingTexts[i].IsFinished)
                {
                    floatingTexts.RemoveAt(i);
                }
            }
        }

        // Start next wave
        public void StartNextWave()
        {
            if (isGameOver) return;
            
            currentWave++;
        }

        // Add gold (cheat/debug)
        public void AddGold(int amount)
        {
            gold += amount;
        }

        // Spend gold (for upgrades)
        public bool SpendGold(int amount)
        {
            if (gold >= amount)
            {
                gold -= amount;
                return true;
            }
            return false;
        }

        // Reset game
        public void ResetGame()
        {
            InitializeGame();
        }

        // Draw path
        public void DrawPath(Graphics g)
        {
            if (pathWaypoints.Count < 2) return;

            using (Pen pathPen = new Pen(Color.FromArgb(180, 150, 0), 44)) // Gold
            {
                pathPen.StartCap = System.Drawing.Drawing2D.LineCap.Round;
                pathPen.EndCap = System.Drawing.Drawing2D.LineCap.Round;
                pathPen.LineJoin = System.Drawing.Drawing2D.LineJoin.Round;

                for (int i = 0; i < pathWaypoints.Count - 1; i++)
                {
                    g.DrawLine(pathPen, pathWaypoints[i], pathWaypoints[i + 1]);
                }
            }

            // Draw path border (darker gold)
            using (Pen borderPen = new Pen(Color.FromArgb(180, 150, 0), 44)) // Darker gold
            {
                borderPen.StartCap = System.Drawing.Drawing2D.LineCap.Round;
                borderPen.EndCap = System.Drawing.Drawing2D.LineCap.Round;
                borderPen.LineJoin = System.Drawing.Drawing2D.LineJoin.Round;

                for (int i = 0; i < pathWaypoints.Count - 1; i++)
                {
                    g.DrawLine(borderPen, pathWaypoints[i], pathWaypoints[i + 1]);
                }
            }

            // Draw the path again on top
            using (Pen pathPen = new Pen(Color.FromArgb(139, 119, 101), 40)) // Dark tan
            {
                pathPen.StartCap = System.Drawing.Drawing2D.LineCap.Round;
                pathPen.EndCap = System.Drawing.Drawing2D.LineCap.Round;
                pathPen.LineJoin = System.Drawing.Drawing2D.LineJoin.Round;

                for (int i = 0; i < pathWaypoints.Count - 1; i++)
                {
                    g.DrawLine(pathPen, pathWaypoints[i], pathWaypoints[i + 1]);
                }
            }

            // Draw start and end markers
            using (SolidBrush startBrush = new SolidBrush(Color.Green))
            using (SolidBrush endBrush = new SolidBrush(Color.Red))
            {
                g.FillEllipse(startBrush, pathWaypoints[0].X - 10, pathWaypoints[0].Y - 10, 20, 20);
                g.FillEllipse(endBrush, 
                    pathWaypoints[pathWaypoints.Count - 1].X - 10, 
                    pathWaypoints[pathWaypoints.Count - 1].Y - 10, 20, 20);
            }
        }
    }
}

