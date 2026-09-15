# Whisperwoods

**Whisperwoods** is a small first-person 3D exploration game made with **Unity 6** and **C#**. The game takes place in a stylized forest where the player can explore the environment, interact with different elf characters, collect items, and take part in simple activities around the world.

The main focus of the project was to create an interactive 3D environment that feels alive through characters, animations, sound, exploration, and small gameplay mechanics.

## Gameplay

The player is free to walk around the forest and discover different interactable objects and characters.

Some of the main features include:

* **First-person exploration** with movement, jumping and mouse-controlled camera
* **Interactive NPCs** with dialogue, animations and sound
* **Collectibles** hidden around the environment with an on-screen counter
* **Object interaction**, including doors and throwable objects
* **Basket minigame** where the player throws balls into baskets to earn collectibles
* **Animated NPC movement** that pauses while the player is talking to a character
* **Custom stylized environment** using terrain, materials, lighting and a toon shader
* **Main menu and pause menu**
* Environmental and character **sound effects**

## Controls

| Control     | Action                     |
| ----------- | -------------------------- |
| `W A S D`   | Move                       |
| `Mouse`     | Look around                |
| `Space`     | Jump                       |
| `E`         | Interact / pick up objects |
| Release `E` | Throw a held object        |

## Minigame

One of the activities in Whisperwoods is introduced by an NPC. The player is asked to pick up balls and throw them into the nearby baskets.

The game checks whether every basket contains a ball. Successfully completing the minigame rewards the player with **10 collectibles**. The NPC can also reset the balls so the player can try again.

## Built With

* **Unity 6.4.1f1**
* **C#**
* **Universal Render Pipeline (URP)**
* **Unity Input System**
* **TextMesh Pro**
* **Shader Graph**

## Running the Project

Clone the repository:

```bash
git clone https://github.com/lpl2302/whisperwoods.git
```

Then open **Unity Hub**, choose **Add project from disk**, select the cloned `whisperwoods` folder, and open it using **Unity 6**.

The main project content can be found inside the `Assets` folder, including the scenes, scripts, player, NPCs, sounds, materials and prefabs.

## Project Structure

```text
Assets/
├── Scenes/              # Game scenes
├── Scripts/             # Gameplay and interaction scripts
├── Player/              # Player-related assets
├── NPCs/                # Characters used in the world
├── Prefabs/             # Reusable game objects
├── Sounds/              # Audio used in the game
├── Materials/           # Environment materials
└── Imported assets/     # External assets used in the project
```

Whisperwoods was created as a compact 3D game project focused on combining environmental design with simple but meaningful player interactions.
