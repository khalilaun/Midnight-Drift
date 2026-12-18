# Midnight Drift
**Night racing on three city circuits** · Unity 6 · C# · Khalil Aun

**[Download for Mac](https://github.com/khalilaun/Midnight-Drift/releases/download/v1.0.0/Midnight-Drift-Mac.zip)** · Unzip and open the app. Unity is not required.

Pick a car, choose a circuit and race two laps. Chain controlled slides through corners to build drift XP.

<a href="./Gameplay.png?raw=true"><img src="./Gameplay.png" alt="Midnight Drift gameplay" width="720"></a>

[Open full-resolution gameplay screenshot](./Gameplay.png?raw=true)

## How to play

Open the garage to choose a car and paint. Select a circuit, start the race and accelerate after the countdown. Hold the handbrake as you turn, then straighten out to regain grip.

| Control | Action |
| --- | --- |
| W / S | Accelerate or brake |
| A / D | Steer |
| Space | Handbrake |
| R | Reset the car |
| Esc | Pause |

## How it works

I track where the car points separately from where it travels. Pulling the handbrake slows the rate at which those angles converge. Speed, the angle of the slide and the combo multiplier determine drift points.

[Read the implementation in Midnight.cs](Midnight.cs)

## Run the project

1. [Download the Unity project](Midnight-Drift.zip) and extract it.
2. In Unity Hub, select **Add project from disk** and choose the extracted folder containing `Assets`, `Packages` and `ProjectSettings`.
3. Open with Unity **6000.3.26f1** and let the packages import.
4. Open `Assets/Midnight.unity` and press **Play**.

The C# files above are included for quick review. The ZIP contains the full project with its scene, scripts, assets and settings.

## Screenshots

<a href="./Menu.png?raw=true"><img src="./Menu.png" alt="Midnight Drift menu" width="720"></a>

<a href="./Customization.png?raw=true"><img src="./Customization.png" alt="Customization options" width="720"></a>
