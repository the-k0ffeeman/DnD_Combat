# DnD Combat

A turn-based console combat game written in C#, inspired by Dungeons & Dragons.

The project explores simplified D&D-style combat mechanics, including dice rolls, character classes, monster abilities, healing, and turn order.

## Features

- Randomized parties of heroes and monsters
- Randomized turn order
- Normal attacks with dice-based damage
- Character-specific skills
- Healing and revival mechanics
- Coloured console interface
- Multiple consecutive encounters

## Characters

### Heroes

| Class | Weapon | Skill |
|-------|--------|-------|
| Fighter | Longsword | Second Wind |
| Ranger | Longbow | Cure Wounds |
| Wizard | Fire Bolt | Magic Missile |

### Monsters

| Monster | Skill |
|---------|-------|
| Orc | Aggressive Charge |
| Skeleton | Bone Volley |
| Zombie | Undead Fortitude |

## Getting Started

### Requirements

- Windows
- .NET 10 SDK

### Run the Game

Clone the repository:

```bash
git clone https://github.com/the-k0ffeeman/DnD_Combat/
cd DnD_Combat
```

Build the solution:

```bash
dotnet build
```

Run the console application:

```bash
dotnet run --project DnD_Console
```

## Controls

| Key | Action |
|-----|--------|
| A | Normal attack |
| S | Use skill |

Some skills require specific conditions to be met before they can be used.

## Project Structure

```text
DnD_Combat/
├── DnD_Core/
│   ├── Abilities/
│   ├── Characters/
│   ├── Combat/
│   ├── Dice.cs
│   └── Game.cs
├── DnD_Console/
│   ├── ConsoleRender.cs
│   ├── ConsoleSettings.cs
│   └── Program.cs
└── DnD_Combat.slnx
```

### DnD_Core

Contains the game mechanics, including characters, skills, dice rolls, and combat encounters.

### DnD_Console

Handles player input, console rendering, and the application entry point.

## Rules

The game uses simplified mechanics inspired by Dungeons & Dragons. Some abilities and combat rules are adapted for learning purposes.

## Previous Version

The original C++ version is available in the [DnD repository](https://github.com/the-k0ffeeman/DnD).

### Future ideas

- Implement more D&D 2024 combat mechanics.
- Develop a graphical interface using Godot.
- Explore local multiplayer battles.
