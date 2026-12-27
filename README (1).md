# Slime Assignment

By Ketan Dinkar

A refined slime character with sprite strips, tested in a small 2D Unity scene.

## Controls

| Key | Action |
|---|---|
| Left and Right arrow keys | Move |
| Up arrow key | Jump |
| Hold Down arrow key | Lean |
| No key | Idle |

## Sprite strips

Each frame is 256 × 256 with a transparent background.

| File | Frames | Playback |
|---|---|---|
| slime_idle_6x256.png | 6 | 8 fps, loop |
| slime_move_8x256.png | 8 | 11 fps, loop |
| slime_lean_4x256.png | 4 | Play once and hold (speed set by leanTime) |
| slime_jump_8x256.png | 8 | 10 fps, once |

## Unity setup

1. Install the Input System package.
2. Import the strips as Sprite (Multiple) and slice them into 256 × 256 cells, pivot Bottom.
3. Create the data file with Create > Slime > Forms and add the frames.
4. Add SlimePlayer and SlimeController to the slime, then assign the Forms file.
5. Press Play.

## Scripts

- **SlimeForms:** scriptable object that stores the frames, fps and loop setting of each animation.
- **SlimePlayer:** changes the frames.
- **SlimeController:** reads the keys, moves the slime and picks the animation.

## AI use

The slime sprites were generated with Claude AI using code, and Claude helped write the Unity scripts.
