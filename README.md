# Game Engine Scripting: Mechanic Recreation
In this project I used Unity to recreate multiple core gameplay mechanics from the asymmetrical horror game, Dead By Daylight, over the course of a semester. The playable executable file is found under InstallableGameBuild.zip, above this file.

## Recreated Mechanics
In the game Dead By Daylight, there are two roles, the 'Survivors' and the 'Killer. The mechanics I chose to recreate were from the games Killer role, from which you can choose multiple unique characters. The character I chose to recreate the mechanics of is called 'The Judgement'. Alongside the recreated mechanics, there is also a testing range in order for players to destroy targets in as little time as possible, creating a small bit of gameplay.

Below are the list of mechanics I recreated:

### Basic Attack Mechanic
This mechanic functions as follows: When the player left-clicks, they attack in an area in front of them. After attacking, there is a small delay in which the player is slowed and cannot attack again. If a Survivor is hit by the attack, a longer cooldown occurs. As an extension of this mechanic, the player can also hold the left-click to lunge before their swing. This speeds the player up until either the player releases the mouse button, or a specific time lunging is met, after which the player swings like normal.

### Special Attack Mechanic
This mechanic functions as follows: When the player holds right-click, a circular indicator appears moving in the direction the player is looking. As the player looks around, the indicator will change direction to travel in the same direction that the player is looking in. While holding right-click, the player can press left-click to 'cast' the attack, summoning a pillar on the indicator. Once the pillar is summoned, its direction locks, and it will travel in a straight line for a few seconds. It is able to pass through walls and terrain, but is slowed down when doing so. After the beam is summoned, or if the player releases right-click before summoning, their movement is slowed, and they are unable to use the Special Attack again for 5 seconds.

### UI Display
Simple UI implementation. In the bottom left corner, there is an icon that represents the Special Attack ability, along with a red bar above the represents its charge. Once the Special Attack is used, the bar will disappear and slowly refill, signifying that the ability is on cooldown. In the game there is also a Start and End screen, along with a timer that tracks how long it takes for you to destroy all the targets in the level.
