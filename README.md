# Shatter Shards
[![Download Game](https://img.shields.io/badge/Download-Windows%20v1.0.0-2ea44f?style=for-the-badge&logo=github)](https://github.com/PRATYAKSHA-PRASAD/Shatter_Shards/releases/download/v1.0.0/Shatter-Shards-Windows-v1.0.0.zip)

**Platform:** Windows | **Size:** 34.71 MB | **Version:** 1.0.0

Extract the ZIP and run `Shatter Shards.exe`. Press `Alt + Enter` to toggle fullscreen.
**Unity · C# · 3D Arcade Game**  
Pratyaksha Prasad · IIT Patna · November 2025

Time each throw to hit the moving bottles. One hit on a danger bottle ends the round. Break as many regular bottles as you can, then beat your time to win a tie.

![A rock in flight towards a row of moving bottles](screenshots/gameplay.jpg)

## Features

- Physics-based projectile mechanics
- Moving targets with collision detection
- Limited ammunition and danger bottles
- Real-time score and time tracking
- Persistent local leaderboard
- Menu navigation and replay functionality

## How to Play

1. Select **Start Game**, enter your name and press **Play**.
2. Each round begins with **11 rocks**.
3. Left-click to throw a rock straight ahead. Time your throw as the bottles move past.
4. Avoid the differently marked danger bottles.
5. Break as many regular bottles as possible.
6. In case of a tie, the player with the shorter completion time ranks higher.

## Screen Gallery

Select a screenshot to see it at full size.

| Main Menu | Instructions |
| --- | --- |
| [![Start screen](screenshots/menu.jpg)](screenshots/menu.jpg) | [![How to play and ranking rules](screenshots/instructions.jpg)](screenshots/instructions.jpg) |
| **Game Over** | **Local Leaderboard** |
| [![Round score and elapsed time](screenshots/game-over.jpg)](screenshots/game-over.jpg) | [![Scores ranked by bottles broken and time](screenshots/leaderboard.jpg)](screenshots/leaderboard.jpg) |

## Technical Implementation

### Projectile Mechanics

[RockSpawner](Scripts/RockSpawner.cs) creates a rock in front of the camera, applies a physics impulse and updates the remaining throw count.

### Target Movement and Collision Detection

[BottleMovement](Scripts/BottleMovement.cs) controls the moving targets. [RockBreak](Scripts/RockBreak.cs) handles impacts and projectile cleanup.

[BottleBreak](Scripts/BottleBreak.cs) checks collision tags. A regular hit disables the bottle's collider and renderer immediately, preventing repeated scoring during delayed destruction. A danger hit ends the round.

### Score Management and Data Persistence

[GameManager](Scripts/GameManager.cs) tracks broken bottles and elapsed time.

[LeaderboardManager](Scripts/LeaderboardManager.cs) sorts scores from highest to lowest, breaks ties using the shorter time and saves results locally using Unity PlayerPrefs.

### UI and Scene Management

[StartScreenManager](Scripts/StartScreenManager.cs) and [GameOverManager](Scripts/GameOverManager.cs) handle the menu and replay flow.

## Technologies Used

- Unity
- C#
- Unity Physics (Rigidbody and Colliders)
- Unity PlayerPrefs

## Known Issues

- The in-game instructions mention 15 rocks, while the current version provides 11 rocks per round.

## Repository Contents

This public portfolio contains eight gameplay scripts and screenshots from a recorded playthrough.

The editable Unity project, scenes, prefabs and third-party assets are maintained separately. The scripts alone cannot run the game.

## Developer

**Pratyaksha Prasad**  
Indian Institute of Technology Patna
