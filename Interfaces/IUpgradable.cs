namespace TowerDefenseGame.Interfaces
{
    /// <summary>
    /// Interface for objects that can be upgraded
    /// Optional interface for future enhancements
    /// </summary>
    public interface IUpgradable
    {
        /// <summary>
        /// Upgrade this object to the next level
        /// </summary>
        bool Upgrade();

        /// <summary>
        /// Get the current level of this object
        /// </summary>
        int GetLevel();

        /// <summary>
        /// Get the cost to upgrade to next level
        /// </summary>
        int GetUpgradeCost();

        /// <summary>
        /// Check if this object can be upgraded
        /// </summary>
        bool CanUpgrade();
    }
}

