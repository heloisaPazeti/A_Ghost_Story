# A Ghost Story

A 2D game made with Unity, developed both as a learning project and as a portfolio piece. The goal is to release a finished, playable demo.

> **Work in progress:** the current focus is on mechanics. Art and sound will come later, so everything you see is placeholder.

## Implemented

### Movement

- Free movement on the X and Y axes, using Unity’s Input System.
- Physics-based movement with `Rigidbody2D`, for smooth collisions.
- Movement is locked while a dialogue is running.

<!-- GIF: movement. Replace this line with: ![Movement](docs/gifs/movement.gif) -->

### Interaction

- A tip appears when the player touches an interactable object.
- New kinds of interaction can be added by extending the `Interactable` class.

<!-- GIF: interaction. Replace this line with: ![Interaction](docs/gifs/interaction.gif) -->

### Dialogue system

Built from scratch.

- Dialogues are written in JSON files.
- Actors are `ScriptableObject`s, each with its own font, font color and expression sprites.
- Typewriter effect, with adjustable speed for each line.
- Rich text support, such as bold, italic and underline.
- Press **X** to skip the typing effect or go to the next line.

<!-- GIF: dialogue. Replace this line with: ![Dialogue](docs/gifs/dialogue.gif) -->

## Planned

- [ ] Scene transitions
- [ ] Cutscenes
- [ ] Start and pause screens
- [ ] More types of interaction
- [ ] Several battle mechanics
- [ ] Art and sound

## Controls

| Action | Key |
|---|---|
| Move | WASD or arrow keys |
| Interact / advance dialogue | X |

## Running the project

1. Clone the repository.
2. Open it with Unity `6000.5.4f1`.
3. Open `Assets/Scenes/Hub.unity` and press Play.
