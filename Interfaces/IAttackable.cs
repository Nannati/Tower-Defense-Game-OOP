using System.Drawing;

namespace TowerDefenseGame.Interfaces
{
    /// <summary>
    /// Interface for objects that can attack enemies
    /// Required by OOP project specifications
    /// </summary>
    public interface IAttackable
    {
        /// <summary>
        /// Execute attack on enemies within range
        /// </summary>
        void Attack();

        /// <summary>
        /// Check if the attackable object can attack now
        /// </summary>
        bool CanAttack();

        /// <summary>
        /// Get the attack range of this object
        /// </summary>
        int GetRange();

        /// <summary>
        /// Get the position of this attackable object
        /// </summary>
        Point GetPosition();
    }
}

