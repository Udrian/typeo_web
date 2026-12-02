FirstSteps - tutorial chapter 1

Install TypeDitor, the .NET 10 SDK, Git and Python 3 (with requests for typer).
Extract this archive to a writable folder. In TypeDitor's project window, choose
"Open project file..." and select FirstSteps.typeo. Allow the editor to resolve
and build the pinned modules. Open FirstSteps.Entities.MovingBox to inspect the
component, and use Build > Run Project to launch the game.

The editable code is FirstSteps/Entities/MovingBox.cs. The component and scene
definitions are under TypeO/components. TypeDitor regenerates TypeO/code and
Program.cs; do not edit the generated code. The C# project and solution start
without machine-specific module paths: TypeDitor resolves them on opening.

The game draws a cyan square moving right and returning to its starting point.
