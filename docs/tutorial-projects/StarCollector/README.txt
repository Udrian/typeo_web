StarCollector - tutorial chapter 3

Install TypeDitor, the .NET 10 SDK, Git and Python 3 (with requests for typer).
Extract this archive to a writable folder and open StarCollector.typeo in
TypeDitor. Allow the editor to resolve and build the pinned modules.

Choose Build > Run Project. The window uses a 1024 x 768 play area.

On the menu click the button or press Enter. Aim with the mouse, use W to
accelerate, S to brake and A/D to accelerate sideways. Turning the ship does
not change its existing velocity. Hold the left mouse button to shoot the
enemy ships and avoid their orange bullets. Touch five stars within 45 seconds;
you have three lives. The ship wraps around the window edges.
Press R to restart after a win or loss, or Escape to return to the menu.

Editable code is under StarCollector/Entities, StarCollector/Scenes and
StarCollector/StarCollectorGame.cs.
TypeO/components contains editor definitions; TypeO/code is generated.
The textures and font are in content. The Lato font is distributed under the
SIL Open Font License; see content/Lato-OFL.txt.
