# The Last Frontier

A mobile portrait shooter. A convoy of robots winds along a desert road toward your reactor. Hold your finger on the screen to fire the turret and break the convoy apart before it gets there.

<p align="center">
  <img src="Docs/Screenshots/menu.jpg" width="220" alt="Main menu">
  <img src="Docs/Screenshots/gameplay.jpg" width="220" alt="Chain reaction in battle">
  <img src="Docs/Screenshots/reactor.jpg" width="220" alt="Reactor destroyed">
  <img src="Docs/Screenshots/victory.jpg" width="220" alt="Victory screen">
</p>

## How to play

- **Hold** anywhere on the screen to shoot. **Drag** to aim; the turret follows your finger.
- Every hit damages one robot. A destroyed robot drops out, and the rest of the convoy keeps moving.
- One robot in each convoy is the **weak point**, marked with a yellow frame. When it explodes, it also damages its neighbours and can set off a **chain reaction**.
- **You win** when every robot in every wave is destroyed.
- **You lose** the moment any robot reaches the reactor. The reactor blows up and the level is over.
- After a win or a loss, **Retry** restarts the level instantly.

## Waves and levels

Each level sends several waves, and every new convoy is tougher and faster than the last. The bar at the top shows the current wave.

| Level | Name | Waves |
|---|---|---|
| 1 | Desert Outpost | 3 |
| 2 | Red Canyon | 3 |
| 3 | Scorched Pass | 4 |

Pick a level in the main menu with the arrows.

## Coins and boosters

Destroying robots earns coins. Spend them during battle on the three cards at the bottom of the screen; each card can be upgraded.

| Booster | What it does |
|---|---|
| **Cannon** | Raises the damage of every turret shot. |
| **Rocket** | Every few seconds, fires a rocket at the convoy. It hits one robot hard and splashes the robots next to it. Upgrades make it hit harder and fire more often. |
| **Tesla** | Every few seconds, strikes the convoy with lightning. Upgrades make it stronger. |

## Tutorial

On the first run a short tutorial shows how to shoot, points at the reactor you defend, and slows time down to show the weak point.

## Settings

Music, sound effects, master volume and vibration can be changed from the main menu, during battle and from the result screen. Going to the background pauses the game.

## Running the project

Open the `The Last Frontier/` folder in **Unity 6000.3.15f1**, open the `Bootstrap` scene and press Play. The game is made for portrait phones.
