# 🚀 Asteroids in F#

A version of the classic arcade game Asteroids, written in F# with an object-oriented design. Fly the
ship around the screen, shoot the asteroids and avoid crashing into them. Big asteroids split into
smaller ones when they are hit, and you win when the sky is clear.

![F#](https://img.shields.io/badge/F%23-378BBA?style=flat-square&logo=fsharp&logoColor=white)
![.NET](https://img.shields.io/badge/.NET-512BD4?style=flat-square&logo=dotnet&logoColor=white)

## Controls

| Key | Action |
|---|---|
| ← → | Rotate the ship |
| ↑ | Accelerate |
| Space | Shoot |

## How it's built

- `Asteroids.fsi` is the signature file: it documents every type and member, so the module can be used
  without reading the implementation.
- `Asteroids.fs` holds the game objects: a common `gameObject` base with position, velocity, radius and
  circle-based intersection, and `asteroid`, `spaceship` and `bullet` on top of it. Asteroids `Split`
  into smaller ones when hit, bullets disappear after a short time, and nothing spawns on top of anything
  else.
- `Program.fs` runs the game loop with the DIKU.Canvas library: every timer tick the `game` object moves
  everything, checks bullet and asteroid collisions and redraws the screen, and the arrow keys and space
  bar change the state.
- Unit tests for creating and spawning asteroids and the spaceship run after the window closes.

## Run it

You need the .NET 9 SDK.

```bash
dotnet run
```

## Team

Group assignment in the Programming and Problem Solving course at the University of Copenhagen (2023)
by Sebastian, Marcus and Salim.
