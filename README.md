# Unity Week 2 - 3D Maze

Walk from the green START tile to the red FINISH tile and pass six animated obstacles.

- **Unity version:** 6000.2.6f2 (URP)
- **Scene:** `Assets/Scenes/MazeScene.unity`
- **Player:** Unity Starter Assets - ThirdPerson (version: WRITE_VERSION_HERE)

## How to open
1. Clone the repository and open the folder in Unity Hub with Unity 6000.2.6f2.
2. Open `Assets/Scenes/MazeScene.unity` and press Play.

## Controls
Move: W A S D | Look: Mouse | Sprint: Left Shift | Jump: Space

## Scripts (`Assets/Scripts`)
- `ScalingObstacle` - cube grows and shrinks. Fields: `minScale`, `maxScale`, `scaleSpeed`, `animationEnabled`.
- `MovingObstacle` - cube moves between two points. Fields: `pointA`, `pointB`, `moveSpeed`, `animationEnabled`.
- `RotatingObstacle` - object rotates around an axis. Fields: `rotationAxis`, `rotationSpeed`, `animationEnabled`.

Each script is used on two objects with different Inspector values.
