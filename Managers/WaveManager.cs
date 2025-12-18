using System;
using System.Collections.Generic;
using System.Drawing;
using TowerDefenseGame.Models;

namespace TowerDefenseGame.Managers
{
    /// <summary>
    /// Manages enemy waves - spawning and difficulty scaling
    /// </summary>
    public class WaveManager
    {
        private int enemiesSpawnedThisWave;
        private int enemiesToSpawnThisWave;
        private DateTime lastSpawnTime;
        private double spawnInterval; // Seconds between enemy spawns
        private bool waveInProgress;
        private Random random;

        public bool WaveInProgress
        {
            get { return waveInProgress; }
        }

        public WaveManager()
        {
            random = new Random();
            ResetWave();
        }

        // Start a new wave
        public void StartWave(int waveNumber)
        {
            // Calculate wave difficulty
            enemiesToSpawnThisWave = 5 + (waveNumber * 2); // More enemies each wave
            spawnInterval = Math.Max(0.5, 2.0 - (waveNumber * 0.1)); // Faster spawns each wave
            
            enemiesSpawnedThisWave = 0;
            lastSpawnTime = DateTime.Now;
            waveInProgress = true;
        }

        // Update wave state and spawn enemies
        public void Update()
        {
            if (!waveInProgress) return;

            // Check if all enemies have been spawned
            if (enemiesSpawnedThisWave >= enemiesToSpawnThisWave)
            {
                // Check if all enemies are dead or reached end
                var enemies = GameManager.Instance.GetEnemies();
                if (enemies.Count == 0)
                {
                    waveInProgress = false;
                }
                return;
            }

            // Spawn enemies at intervals
            TimeSpan timeSinceLastSpawn = DateTime.Now - lastSpawnTime;
            if (timeSinceLastSpawn.TotalSeconds >= spawnInterval)
            {
                SpawnEnemy();
                lastSpawnTime = DateTime.Now;
            }
        }

        // Spawn a new enemy
        private void SpawnEnemy()
        {
            var waypoints = GameManager.Instance.GetPathWaypoints();
            if (waypoints.Count == 0) return;

            Point startPosition = waypoints[0];
            int currentWave = GameManager.Instance.CurrentWave;

            Enemy enemy = Enemy.CreateEnemy(currentWave, startPosition);
            
            // Vary enemy colors for visual variety
            Color[] colors = { Color.Orange, Color.OrangeRed, Color.Tomato, Color.Coral };
            enemy.EnemyColor = colors[random.Next(colors.Length)];

            GameManager.Instance.AddEnemy(enemy);
            enemiesSpawnedThisWave++;
        }

        // Reset wave state
        public void ResetWave()
        {
            enemiesSpawnedThisWave = 0;
            enemiesToSpawnThisWave = 0;
            waveInProgress = false;
            spawnInterval = 2.0;
        }

        // Check if wave can be started
        public bool CanStartWave()
        {
            return !waveInProgress;
        }
    }
}

