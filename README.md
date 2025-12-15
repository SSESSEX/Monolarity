# Monolarity

A fast-paced 3D top-down shooter built with Unity, featuring tactical combat, AI enemies, and explosive action.

![Unity](https://img.shields.io/badge/Unity-2022.3+-black?logo=unity)
![C#](https://img.shields.io/badge/C%23-Language-blue?logo=c-sharp)
![Platform](https://img.shields.io/badge/Platform-PC-lightgrey)

## 📋 About

Monolarity is a tactical shooter game where players navigate through three challenging levels, battling against AI-controlled enemies with advanced movement and combat behaviors. The game features a progression system, multiple weapon types, and explosive throwable weapons.

### Key Features

- **Three Challenging Levels**: Progressive difficulty with unique enemy configurations
- **Advanced Enemy AI**: Multiple enemy types including standard, burst-fire, and auto-fire variants
- **Friendly AI Support**: Allied units that assist in combat
- **Dynamic Combat System**: 
  - Multiple weapons with different firing patterns
  - Throwable explosive weapons
  - Health and ammunition pickups
  - Headshot damage multipliers
- **Polished Audio**: Custom sound effects and dynamic music system
- **Smooth Transitions**: Professional scene transition system

## 🎮 Gameplay

### Controls
- **WASD**: Movement
- **Left Shift**: Sprint
- **Space**: Jump
- **Mouse**: Look around
- **Left Mouse Button**: Fire weapon
- **Q**: Switch weapons
- **G**: Throw explosive weapon
- **Escape**: Pause menu

### Enemy Types
1. **Standard Enemies**: Basic patrol and attack patterns
2. **Burst Fire Enemies**: Tactical burst shooting with cooldown
3. **Auto-Fire Enemies**: Continuous automatic fire with heat management

## 🛠️ Technical Details

### Built With
- **Engine**: Unity 2022.3+
- **Language**: C#
- **AI Navigation**: Unity NavMesh
- **Audio**: Unity Audio Mixer

### Architecture Highlights

**Game Management**
- Singleton pattern for core managers (GameManager, AudioManager, LevelManager)
- Scene transition system with fade effects
- Persistent game state across scenes

**Enemy AI**
- NavMesh-based pathfinding
- Building obstacle avoidance
- Dynamic targeting and engagement
- Weapon overheat mechanics for auto-fire enemies

**Audio System**
- Dynamic music transitions between scenes
- Volume control with mixer integration
- Pause-state audio ducking
- Positional 3D sound effects

**Player Systems**
- Character controller-based movement
- Raycast-based shooting
- Weapon switching system
- Health and ammunition management

## 📁 Project Structure

```
MonolarityFINAL/
├── Assets/
│   ├── Scripts/          # C# game logic
│   ├── Scenes/           # Game levels and menus
│   ├── Prefabs/          # Reusable game objects
│   ├── Materials/        # Textures and shaders
│   ├── Audio/            # Sound effects and music
│   └── Animations/       # Character and UI animations
├── ProjectSettings/      # Unity project configuration
└── Packages/            # Unity package dependencies
```

## 🎯 Development

### Key Systems Implemented

1. **Combat System**
   - Multi-weapon support with different fire rates
   - Bullet physics and collision detection
   - Damage system with headshot bonuses

2. **AI Behavior**
   - State-based enemy AI (patrol, chase, attack)
   - Dynamic obstacle avoidance
   - Line-of-sight checking
   - Coordinated friendly AI

3. **Level Management**
   - Enemy spawn system with wave control
   - Level completion detection
   - Scene progression logic

4. **User Interface**
   - Health and ammunition displays
   - Pause menu with volume controls
   - Damage indicator effects
   - Enemy kill counter

## 🚀 Getting Started

### Prerequisites
- Unity 2022.3 or later
- Basic understanding of Unity Editor

### Installation

1. Clone the repository
```bash
git clone https://github.com/yourusername/Monolarity.git
```

2. Open the project in Unity
   - Open Unity Hub
   - Click "Add" and select the `MonolarityFINAL` folder
   - Open the project

3. Open the Boot scene
   - Navigate to `Assets/Scenes/Boot.unity`
   - Press Play to start the game

### Build Instructions

1. Go to `File > Build Settings`
2. Ensure all scenes are added in the correct order:
   - Boot
   - MainMenu
   - Level01
   - Level02
   - Level03
   - FinalScreen
3. Select your target platform
4. Click "Build" or "Build and Run"

## 🎓 Learning Outcomes

This project demonstrates proficiency in:
- Unity game development workflow
- C# programming and OOP principles
- AI pathfinding and behavior design
- Game state management
- Audio system integration
- UI/UX implementation
- Scene management and transitions

## 📝 License

This project was created as a portfolio piece and learning exercise.

## 👤 Author

**Sheyi Shoyebi**
- University of Essex - Computer Games Graduate (2:1)
- Company: Disciples of Gaming Ltd
- LinkedIn: [linkedin.com/in/sheyi-shoyebi-2b9932259](https://www.linkedin.com/in/sheyi-shoyebi-2b9932259/)

## 🙏 Acknowledgments

- University of Essex Computer Games Program
- Unity Asset Store for 3D models and effects
- The game development community for learning resources

---

**Note**: This is a portfolio project demonstrating game development skills. It was created as part of academic and professional development in game programming.
