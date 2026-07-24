# Flappy Bird Clone

A Flappy Bird-inspired game developed in **Unity** as my first complete game development project. The objective is simple: guide the bird through the gaps between pipes while achieving the highest score possible.

## Features

* Classic Flappy Bird gameplay
* Score tracking
* Persistent high score using Unity `PlayerPrefs`
* Game Over screen
* Restart functionality
* Responsive controls using mouse click or spacebar
* Physics-based bird movement

## Built With

* **Unity**
* **C#**
* **Unity UI**
* **PlayerPrefs** (for saving the high score)

## Gameplay

* Click the mouse or press the **Space** key to make the bird flap.
* Avoid colliding with pipes and the ground.
* Earn one point for every obstacle successfully passed.
* Try to beat your highest score.

## Project Structure

```text
Assets/
├── Scenes/
│   ├── MainMenu
│   ├── Gameplay
│   └── GameOver
├── Scripts/
│   ├── Birdy.cs
│   ├── GameManager.cs
│   ├── ScoreCounter.cs
│   ├── PipeSpawner.cs
│   └── ...
├── Sprites/
├── Prefabs/
├── Animations/
└── Audio/
```

## Main Scripts

### Birdy.cs

Handles:

* Player input
* Bird movement
* Collision detection
* Score trigger detection
* Death sequence

### GameManager.cs

Responsible for:

* Current score
* Updating the in-game score UI
* Restarting the game
* Managing gameplay state

### ScoreCounter.cs

Responsible for:

* Loading the saved high score
* Updating the high score
* Saving the high score using `PlayerPrefs`

## How to Run

1. Clone the repository.
2. Open the project using Unity.
3. Open the main gameplay scene.
4. Press **Play** inside the Unity Editor.

## Future Improvements

* Sound effects and background music
* Multiple difficulty levels
* Animated menus
* Mobile-optimized UI
* Leaderboards
* Different bird skins
* Power-ups and achievements

## What I Learned

This project helped me gain experience with:

* Unity game development
* C# scripting
* Physics using Rigidbody2D
* Collision and trigger events
* Scene management
* Unity UI
* Saving data with PlayerPrefs
* Debugging and solving runtime errors
* Organizing game logic across multiple scripts

## Screenshots

<img width="398" height="737" alt="Screenshot 2026-07-24 at 12 16 06" src="https://github.com/user-attachments/assets/fce68bf2-592a-4cfe-b2d0-d2204c7f8dda" />
<img width="371" height="737" alt="Screenshot 2026-07-24 at 12 14 35" src="https://github.com/user-attachments/assets/d8b5b7f3-ef42-4ebe-abcf-43b7e60aad10" />


## License

Copyright © 2026 Doruk Ersoy. All rights reserved.

This project is the intellectual property of Doruk Ersoy and is provided for portfolio and educational purposes only. No part of this project may be copied, modified, distributed, or used commercially without prior written permission from the author.

