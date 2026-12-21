# 🤾 Handball Shooting Challenge

A first-person 3D handball game developed in Unity and C#. The player takes the role of a handball shooter and competes in two challenges that test accuracy, shooting power, positioning and decision-making.

The project was developed as an academic game development assignment, combining interactive 3D gameplay, physics, procedural scene construction and a computer-controlled goalkeeper.

## Game Modes

### 🎯 Target Challenge

Shoot at targets positioned inside the handball goal.

- Complete the challenge within 10 shots.
- Score points by hitting targets with different values.
- Aim for a total of 500 points.
- Take advantage of bonus targets to increase your score.

### 🧤 Goalkeeper Challenge

Try to score against an autonomous goalkeeper that reacts to the player's position and incoming shots.

- Move across the court to create different shooting angles.
- Adjust your aim and shot power to beat the goalkeeper.
- Score at least 7 goals out of 10 attempts to win.
- The goalkeeper can move laterally, advance or retreat, and perform different arm and leg save movements.

## Controls

| Input | Action |
| --- | --- |
| W, A, S, D | Move the player |
| Mouse | Look around and aim |
| Left Shift | Sprint |
| F | Pick up or drop the ball |
| Left mouse button (hold) | Charge shot power |
| Left mouse button (release) | Throw the ball |
| G / H | Rotate the held ball |
| R | Reset the ball |
| Esc | Pause the game |

## Main Features

- First-person camera and player movement.
- Interactive ball pickup, holding and throwing.
- Variable shooting power and physics-based ball movement.
- Two distinct challenge modes with scoring, shot counters and victory/defeat conditions.
- Predictive goalkeeper AI with multiple defensive poses.
- Main menu, instructions, pause menu and results screen.
- Sound effects, background music and visual feedback for gameplay events.
- Procedurally constructed handball arena, goals and interactive targets.

## Goalkeeper Artificial Intelligence

The goalkeeper uses **rule-based predictive AI**, rather than a trained machine learning model.

Its behaviour follows four main steps:

1. **Track the shooter:** adjust position and orientation according to the player's location.
2. **Predict the shot:** estimate the position at which the ball will reach the goalkeeper using its initial position, velocity and gravity.
3. **Choose a defensive response:** classify the predicted impact point into left, centre or right, and high, middle or low zones, then select an appropriate save pose.
4. **Execute the save:** move the goalkeeper and adjust its arms and legs to try to intercept the ball.

The prediction uses the standard projectile motion equation:

```text
p(t) = p₀ + v₀t + ½gt²
```

where `p₀` is the ball's initial position, `v₀` is its initial velocity, `g` is gravity and `t` is elapsed flight time.

A reaction delay and a probability of selecting the correct defensive response introduce variability. A correct AI decision does not guarantee a save: the result also depends on the physical interaction between the ball and the goalkeeper.

## Physics System

Unity's built-in 3D physics system handles the ball and its collisions.

- **Rigidbody:** controls the ball's physical motion after release.
- **Gravity:** influences the trajectory of a shot.
- **Colliders:** detect physical contact with the court, goal, targets and goalkeeper.
- **Kinematic Rigidbody:** allows the ball to be held by the player and allows the goalkeeper's moving physical hitboxes to follow its body.
- **Projectile prediction:** combines mathematical calculations with physics-based gameplay.

The goalkeeper's body hitboxes follow its animated pose, allowing its arms, legs and torso to participate in physical saves.

## Project Architecture

The gameplay is divided into C# scripts with separate responsibilities.

| Script | Responsibility |
| --- | --- |
| `ShooterPlayerController.cs` | First-person movement, camera and sprinting |
| `ShooterBallInteraction.cs` | Ball detection, pickup, drop and rotation |
| `ShootingBallController.cs` | Ball state and physics |
| `ShooterShootingController.cs` | Shot charging, aiming and release |
| `AIKeeperController.cs` | Goalkeeper tracking, trajectory prediction and save decisions |
| `AIKeeperPoseController.cs` | Defensive body, arm and leg poses |
| `AIKeeperBodyColliders.cs` | Physical hitboxes that follow the goalkeeper's pose |
| `AIKeeperHitbox.cs` | Reports ball contact with the goalkeeper |
| `TargetChallengeManager.cs` | Target challenge rules, scoring and progression |
| `GoalkeeperChallengeManager.cs` | Goal, save and miss detection; challenge results |
| `ShootingTarget.cs` | Target hit detection |
| `GameModeManager.cs` / `GameSettings.cs` | Game mode selection and configuration |
| `MainMenuController.cs` | Main menu navigation |
| `ChallengePauseResults.cs` | Pause, results and restart functionality |
| `HSCFeedback.cs` / `HSCBallImpact.cs` | Audio and visual feedback |

Editor scripts such as `ShootingArenaBuilder.cs` and `ShootingGoalBuilder.cs` construct scene objects inside Unity. Other components, including interactive targets, UI elements and goalkeeper hitboxes, can be generated during gameplay.

## Technologies Used

- **Game engine:** Unity 6
- **Programming language:** C#
- **Rendering:** Universal Render Pipeline (URP)
- **Physics:** Unity 3D Physics (Rigidbody and Collider components)
- **Character animation:** Unity Animator and procedural bone rotations
- **Game AI:** Rule-based decisions and mathematical trajectory prediction

## Getting Started

### Requirements

- Unity Hub
- Unity Editor 6 (use the exact editor version listed in `ProjectSettings/ProjectVersion.txt`)
- The Unity packages and assets required by the project

### Run the Game

1. Clone or download this repository.
2. Open Unity Hub and select **Add > Add project from disk**.
3. Select the project folder containing `Assets`, `Packages` and `ProjectSettings`.
4. Open the project using the required Unity Editor version and allow Unity to import the assets and restore its packages.
5. Open the main menu scene in the Unity Editor.
6. Press **Play** and select either Target Challenge or Goalkeeper Challenge.

For a standalone build, open **File > Build Profiles**, include the main menu and gameplay scenes in the scene list, select your target platform and build the project. Make sure the main menu is the initial scene.
