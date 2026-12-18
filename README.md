# Orbital Yard
Based on the Lantern Hollow class starter with a space theme.

## Run
Extract the folder. Add Build/OrbitalYard or the cloned root to Unity Hub. Use Unity 6000.6.9f1 with Git and internet for the first import. Open Assets/Scenes/Main.unity and press Play. Click the Game view. A/D or arrows move, Space jumps and R restarts.

## Goal
Cross 18 sectors to the airlock. Jump over panels and gaps. Gold relays turn cyan. Falling returns Pip to the latest relay.

## Agent
The checkpoint controller is a model-based reflex agent because it remembers the furthest relay and uses that state on a fall.

## Tests
Window > General > Test Runner > EditMode > Run All. 15 tests passed. Changing the fixed timestep from 0.02 to 0.30 makes the gap test fail. Restore 0.02 after testing.

## Placeholders
Pip, Panel and Door are supplied JPEG cutouts. Orbit is a replacement background. The newly generated cell, drone, dish and tug are visual guides. Decks, relay lights, HUD and four tones are procedural. The editor cubes are hidden at runtime.