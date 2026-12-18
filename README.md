# Orbital Yard
A space platformer based on the Lantern Hollow class mechanics.

## Windows build
Extract Build/OrbitalYard-Windows-x64.zip from the submission. Open OrbitalYard.exe next to its data folder.

## Unity
Add Build/OrbitalYard or the cloned root to Unity Hub. Use Unity 6000.6.9f1 with Git and internet for first import. Open Assets/Scenes/Main.unity and press Play. Focus the Game view.

## Controls
A/D or arrows move. Space jumps. R restarts. Cross 18 sectors to the airlock. Jump over panels and gaps. Gold relays turn cyan. A fall returns Pip to the latest relay.

## Agent
The checkpoint controller is a model-based reflex agent because it remembers the furthest relay and uses that state on a fall.

## Tests
Window > General > Test Runner > EditMode > Run All. All 16 passed. RelayTests calls the controller with 6.7, 17.2 and 6.7. The saved position must stay at 17.2. Calling CheckRoute with 18.2 instead fails. A fixed timestep of 0.30 also fails the gap test. Restore 0.02 after testing.

## Placeholders
Pip, Panel and Door are supplied JPEG cutouts. Orbit is a replacement sky. Cell, drone, dish and tug are visual guides. Decks, relay lights, HUD and four tones are procedural. The editor cubes are hidden at runtime.