# Shatter Shards

**Unity · C# · 3D arcade game**  
Pratyaksha Prasad · IIT Patna · November 2025

Time each throw to hit the moving bottles. One hit on a danger bottle ends the round. Break as many regular bottles as you can, then beat your time to win a tie.

![A rock in flight towards a row of moving bottles](screenshots/gameplay.jpg)

## How to play

1. Select **Start Game**, enter your name and press **Play**.
2. Left-click to throw a rock straight ahead. Time your throw as the bottles move past.
3. Avoid the differently marked danger bottles. Check your score and elapsed time after the round.

## Screen gallery

Select a screenshot to see it at full size.

| Main menu | Instructions |
| --- | --- |
| [![Start screen](screenshots/menu.jpg)](screenshots/menu.jpg) | [![How to play and ranking rules](screenshots/instructions.jpg)](screenshots/instructions.jpg) |
| **Game over** | **Local leaderboard** |
| [![Round score and elapsed time](screenshots/game-over.jpg)](screenshots/game-over.jpg) | [![Scores ranked by bottles broken and time](screenshots/leaderboard.jpg)](screenshots/leaderboard.jpg) |

## How a throw becomes a score

- [RockSpawner](Scripts/RockSpawner.cs) creates a rock in front of the camera, applies a physics impulse and updates the remaining throw count.
- [BottleMovement](Scripts/BottleMovement.cs) controls the targets. [RockBreak](Scripts/RockBreak.cs) handles impacts and projectile cleanup.
- [BottleBreak](Scripts/BottleBreak.cs) checks collision tags. A regular hit disables the bottle’s collider and renderer immediately, preventing repeated scoring during delayed destruction. A danger hit ends the round.
- [GameManager](Scripts/GameManager.cs) tracks broken bottles and elapsed time. [LeaderboardManager](Scripts/LeaderboardManager.cs) sorts scores from highest to lowest, breaks ties using the shorter time and saves results locally with Unity PlayerPrefs.
- [StartScreenManager](Scripts/StartScreenManager.cs) and [GameOverManager](Scripts/GameOverManager.cs) handle the menu and replay flow.

## Repository contents

This public portfolio contains eight gameplay scripts and screenshots from a recorded playthrough. The editable Unity project, scenes, prefabs and third-party assets are kept separately. The scripts alone cannot run the game.
