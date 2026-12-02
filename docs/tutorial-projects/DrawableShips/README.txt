DrawableShips - tutorial chapter 2

Install TypeDitor, the .NET 10 SDK, Git and Python 3 (with requests for typer).
Extract this archive to a writable folder. In TypeDitor's project window, choose
"Open project file..." and select DrawableShips.typeo. Allow the editor to resolve
and build the pinned modules. Open DrawableShips.Entities.Ship to inspect its
drawable children, and use Build > Run Project to launch the game.

The editable code is DrawableShips/Entities/Ship.cs. The component and scene
definitions are under TypeO/components. TypeDitor regenerates TypeO/code and
Program.cs; do not edit the generated code. The C# project and solution start
without machine-specific module paths: TypeDitor resolves them on opening.

The game shows two ships, each made of six drawable shapes. Their Speed
properties are different, so they move at different speeds and wrap around.
