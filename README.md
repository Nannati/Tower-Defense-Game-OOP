# 🏰 Tower Defense Game - OOP Project

A tower defense game built with C# Windows Forms demonstrating Object-Oriented Programming principles.

> 🎓 **School project** for the Object-Oriented Programming course.

## 🎮 Game Features

- **3 Tower Types**: Arrow (single target), Cannon (area damage), Magic (multi-target)
- **Wave System**: Progressive difficulty with increasing enemies
- **Tower Upgrades**: Upgrade towers up to level 5
- **Economy System**: Earn gold by defeating enemies
- **Modern UI**: Dark theme with smooth animations and visual feedback

## 🛠️ OOP Concepts Demonstrated

### 1. **Abstraction**
- Abstract `Tower` class defines common behavior
- Cannot be instantiated directly

### 2. **Inheritance**
- `ArrowTower`, `CannonTower`, `MagicTower` extend `Tower`
- Inherit common properties and methods

### 3. **Polymorphism**
- Each tower overrides `Attack()` method with unique behavior
- Same method name, different implementations

### 4. **Encapsulation**
- Private fields with public properties
- Data hiding and controlled access

### 5. **Interfaces**
- `IAttackable` - Defines attack contract
- `IUpgradable` - Defines upgrade contract

### 6. **Design Patterns**
- Singleton pattern for `GameManager`

## 🎯 How to Play

1. Click **"Start"** to begin the first wave
2. Select a tower button (Arrow/Cannon/Magic)
3. Click on the game area to place the tower (not on the path!)
4. Towers automatically attack enemies in range
5. Earn gold by defeating enemies
6. Click on a tower to upgrade or sell it
7. Survive all waves to win!

## 📁 Project Structure

```
TowerDefenseGame/
├── Models/
│   ├── Tower.cs              (Abstract base class)
│   ├── ArrowTower.cs         (Single target)
│   ├── CannonTower.cs        (Area damage)
│   ├── MagicTower.cs         (Multi-target)
│   └── Enemy.cs              (Enemy class)
├── Interfaces/
│   ├── IAttackable.cs        (Attack contract)
│   └── IUpgradable.cs        (Upgrade contract)
├── Managers/
│   ├── GameManager.cs        (Singleton - game state)
│   └── WaveManager.cs        (Wave spawning)
├── Form1.cs                  (Main game window)
└── MainMenu.cs               (Entry screen)
```

## 🎨 Tower Types

### 🏹 Arrow Tower
- **Cost**: 100 gold
- **Damage**: 15
- **Range**: 150
- **Speed**: 1.0s
- **Target**: Nearest enemy

### 💣 Cannon Tower
- **Cost**: 250 gold
- **Damage**: 50
- **Range**: 120
- **Speed**: 3.0s
- **Target**: All enemies in range

### 💫 Magic Tower
- **Cost**: 200 gold
- **Damage**: 25
- **Range**: 130
- **Speed**: 1.5s
- **Target**: Nearest 5 enemies


## 💻 Technologies

- **Language**: C# (.NET Framework)
- **UI**: Windows Forms
- **Graphics**: GDI+ (System.Drawing)
- **Patterns**: Singleton, OOP principles

## 👨‍💻 Development

- **IDE**: Visual Studio 2022
- **Target Framework**: .NET Framework 4.7.2 or higher
- **Resolution**: 1000x640 pixels

## 🚀 Running the Project

1. Open `TowerDefenseGame.sln` in Visual Studio
2. Press **F5** or click **Start**
3. Enjoy the game!

## 📝 Notes

- Towers can only be placed on grass (not on the path)
- Enemies follow the gold path from start to finish
- Game ends when health reaches 0
- High scores are saved automatically

---

**Project**: OOP Tower Defense Game  
**Course**: Object-Oriented Programming  
**Year**: 2025-2026
**Author**: Natnael Nigussu Tilahun