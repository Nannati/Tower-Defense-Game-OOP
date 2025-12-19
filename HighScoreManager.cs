using System;
using System.IO;
using System.Text.Json;

namespace TowerDefenseGame
{
    /// <summary>
    /// Manages high scores - saving and loading from file
    /// Demonstrates: File I/O, Serialization, Data Persistence
    /// </summary>
    public class HighScoreManager
    {
        private static HighScoreManager instance;
        private const string HIGH_SCORE_FILE = "highscores.json";

        // High score data
        public int HighestScore { get; private set; }
        public int HighestWave { get; private set; }
        public DateTime LastPlayed { get; private set; }

        // Singleton Instance
        public static HighScoreManager Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new HighScoreManager();
                }
                return instance;
            }
        }

        private HighScoreManager()
        {
            LoadHighScores();
        }

        /// <summary>
        /// Load high scores from file
        /// </summary>
        public void LoadHighScores()
        {
            try
            {
                if (File.Exists(HIGH_SCORE_FILE))
                {
                    string json = File.ReadAllText(HIGH_SCORE_FILE);
                    var data = JsonSerializer.Deserialize<HighScoreData>(json);

                    if (data != null)
                    {
                        HighestScore = data.HighestScore;
                        HighestWave = data.HighestWave;
                        LastPlayed = data.LastPlayed;
                    }
                }
                else
                {
                    // Default values for first time
                    HighestScore = 0;
                    HighestWave = 0;
                    LastPlayed = DateTime.Now;
                }
            }
            catch (Exception)
            {
                // If loading fails, use defaults
                HighestScore = 0;
                HighestWave = 0;
                LastPlayed = DateTime.Now;
            }
        }

        /// <summary>
        /// Save high scores to file
        /// </summary>
        public void SaveHighScores()
        {
            try
            {
                var data = new HighScoreData
                {
                    HighestScore = HighestScore,
                    HighestWave = HighestWave,
                    LastPlayed = LastPlayed
                };

                var options = new JsonSerializerOptions { WriteIndented = true };
                string json = JsonSerializer.Serialize(data, options);
                File.WriteAllText(HIGH_SCORE_FILE, json);
            }
            catch (Exception)
            {
                // Silently fail if can't save
            }
        }

        /// <summary>
        /// Check if current game beat any records and update
        /// </summary>
        /// <returns>True if any record was broken</returns>
        public bool UpdateHighScores(int score, int wave)
        {
            bool newRecord = false;

            if (score > HighestScore)
            {
                HighestScore = score;
                newRecord = true;
            }

            if (wave > HighestWave)
            {
                HighestWave = wave;
                newRecord = true;
            }

            LastPlayed = DateTime.Now;

            if (newRecord)
            {
                SaveHighScores();
            }

            return newRecord;
        }

        /// <summary>
        /// Reset all high scores (for debugging/testing)
        /// </summary>
        public void ResetHighScores()
        {
            HighestScore = 0;
            HighestWave = 0;
            LastPlayed = DateTime.Now;
            SaveHighScores();
        }
    }

    /// <summary>
    /// Data class for JSON serialization
    /// </summary>
    public class HighScoreData
    {
        public int HighestScore { get; set; }
        public int HighestWave { get; set; }
        public DateTime LastPlayed { get; set; }
    }
}

