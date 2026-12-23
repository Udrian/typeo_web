# typeo_web

The TypeO homepage, hosted on [typeo.typedeaf.com](https://typeo.typedeaf.com). An ASP.NET Core
(Razor Pages) site with a landing page, about, download, getting started, a module guide and a
generated API documentation browser for every TypeO module version, and a tutorial area.

## Projects

| Project | Description |
| --- | --- |
| [src/TypeO.Web](src/TypeO.Web) | The website. Serves the pages and the documentation browser. |
| [src/TypeO.Web.Docs](src/TypeO.Web.Docs) | Shared models for the generated documentation JSON and the module registry. |
| [src/TypeO.Web.DocGen](src/TypeO.Web.DocGen) | Command line tool that generates the documentation data. |

## Running locally

```sh
dotnet run --project src/TypeO.Web
```

## Tutorials

The tutorial browser reads `src/TypeO.Web/tutorials.json`. Add chapters and their sections in the order they should appear;
each chapter and section needs a unique URL-safe slug within its parent. For example, the
following shows the structure of one chapter (replace all example content before publishing):

```json
{
  "chapters": [
    {
      "slug": "chapter-slug",
      "title": "Chapter title",
      "description": "What this chapter teaches.",
      "sections": [
        {
          "slug": "section-slug",
          "title": "Section title",
          "description": "What this section covers.",
          "steps": [
            {
              "title": "Step title",
              "instruction": "Instructions for this step.",
              "code": "Example code",
              "image": {
                "path": "~/tutorial-assets/chapter-slug/example.png",
                "alt": "Description of the image",
                "caption": "Optional caption"
              }
            }
          ]
        }
      ],
      "project": {
        "path": "~/tutorial-assets/chapter-slug/project.zip",
        "instructions": "How to extract, open and run the completed project locally."
      }
    }
  ]
}
```

`code`, `image`, and the image `caption` are optional; text and code are rendered as text, not
HTML. Store images and the complete project archive under `src/TypeO.Web/wwwroot/tutorial-assets`,
and reference them with `~/` paths. Include source files and any assets needed to run the project
in the archive, and describe its prerequisites and local run steps in `instructions`. Rebuild or
republish the site after changing the registry or assets.

The first chapter's downloadable project is maintained in
[`docs/tutorial-projects/FirstSteps`](docs/tutorial-projects/FirstSteps). After changing it,
recreate `src/TypeO.Web/wwwroot/tutorial-assets/first-steps/FirstSteps.zip` from the contents of
that folder, excluding build outputs and machine-specific module caches. Use portable `/`
separators for ZIP entry names so the archive can be extracted on Windows and Linux. For example,
from the repository root, with a clean source folder:

```sh
python -c "from pathlib import Path; from zipfile import ZipFile, ZIP_DEFLATED; root=Path('docs/tutorial-projects/FirstSteps'); z=ZipFile('src/TypeO.Web/wwwroot/tutorial-assets/first-steps/FirstSteps.zip','w',ZIP_DEFLATED); [z.write(p,p.relative_to(root).as_posix()) for p in sorted(root.rglob('*')) if p.is_file()]; z.close()"
```

The project includes
the editor-generated code and an initial C# project; TypeDitor resolves module references when
the `.typeo` file is opened.

Chapter 2's project is maintained in [`docs/tutorial-projects/DrawableShips`](docs/tutorial-projects/DrawableShips).
Package its contents in the same way as chapter 1 into
`src/TypeO.Web/wwwroot/tutorial-assets/drawable-ships/DrawableShips.zip`, excluding build outputs
and machine-specific module caches.

Chapter 3's project is maintained in [`docs/tutorial-projects/StarCollector`](docs/tutorial-projects/StarCollector).
Package its contents in the same way into
`src/TypeO.Web/wwwroot/tutorial-assets/star-collector/StarCollector.zip`, including the content
assets and their license but excluding build outputs and machine-specific module caches.

Chapter 4's project is maintained in [`docs/tutorial-projects/SignalSprint`](docs/tutorial-projects/SignalSprint).
Package it into `src/TypeO.Web/wwwroot/tutorial-assets/signal-sprint/SignalSprint.zip`, including
the component definitions, generated code, content and font license. Exclude build outputs,
editor caches, backups, local overrides and machine-specific project references.
The separate [`docs/tutorial-projects/SignalSprintStarter`](docs/tutorial-projects/SignalSprintStarter)
is the runnable starting point for the chapter; package it with the same exclusions as
`src/TypeO.Web/wwwroot/tutorial-assets/signal-sprint/SignalSprintStarter.zip`.
When changing the finished C# sources, update the corresponding full-file code blocks in
`tutorials.json` as well. `content/signal-sheet.png` is the artwork shared by
both projects; keep the tutorial's separate preview image in sync when replacing it.

## Module documentation

The documentation browser is driven by two things:

- **`src/TypeO.Web/modules.json`** — the registry of modules shown on the site. To add a new module
  in the future, add an entry here (name, GitHub owner/repo and a description); nothing else is needed.
- **`src/TypeO.Web/wwwroot/docs-data/{Module}/{version}.json`** — generated API documentation, one
  file per module version, committed to this repository.

### How documentation is generated

`TypeO.Web.DocGen update` lists the release tags (`x.y.z`) of every module repository and, for each
tag that has no documentation yet:

1. clones the repository at that tag (with the `typer` submodule),
2. runs `typer generate` to create the project files from `typeo.json`,
3. builds the non-test projects with `GenerateDocumentationFile`,
4. merges the compiled assemblies with the XML documentation into a JSON file.

```sh
# All modules, all missing versions
dotnet run --project src/TypeO.Web.DocGen -- update \
  --modules src/TypeO.Web/modules.json \
  --output src/TypeO.Web/wwwroot/docs-data

# From an already generated and built local checkout
dotnet run --project src/TypeO.Web.DocGen -- extract \
  --repo ../typed --output src/TypeO.Web/wwwroot/docs-data
```

Prerequisites for `update`: .NET SDK 10, git, Python 3 with `requests` installed.

### Automatic updates

The [update-docs workflow](.github/workflows/update-docs.yml) runs the generator and commits new
documentation. It triggers on:

- `repository_dispatch` (`module-release`) — sent by a module repository when a version tag is
  pushed. Copy [docs/notify-website-on-tag.yml](docs/notify-website-on-tag.yml) into a module
  repository to enable this.
- a daily schedule — fallback that picks up any tag without a dispatch,
- manual `workflow_dispatch` — optionally limited to a single module.

## Downloads

The download page links to the TypeDater release assets on
[Udrian/typedater](https://github.com/Udrian/typedater/releases). Expected asset names
(configured in `appsettings.json`): `TypeDater-win-x64.zip`, `TypeDater-win-x86.zip`,
`TypeDater-linux-x64.tar.gz`, downloaded via `releases/latest/download/`.

## Deploying

### Docker / Dockge

The repository ships a [Dockerfile](Dockerfile) and a Dockge-ready [compose.yaml](compose.yaml).
The [publish-image workflow](.github/workflows/publish-image.yml) builds and pushes
`ghcr.io/udrian/typeo-web:latest` on every push — including the automatic documentation
commits — so deploying an update is a pull + restart of the stack.

1. In Dockge, create a stack (e.g. `typeo-web`) and paste the contents of [compose.yaml](compose.yaml).
2. If the GHCR package is private, run `docker login ghcr.io` on the server first
   (or make the package public in the GitHub package settings).
3. Point the reverse proxy for `typeo.typedeaf.com` at port `8080` of the host; the container
   honors `X-Forwarded-*` headers (`ASPNETCORE_FORWARDEDHEADERS_ENABLED=true`).
4. When new documentation or site changes land, pull + restart the stack from the Dockge UI.

Alternatively the stack can build straight from the repository without a registry — see the
commented `build:` line in [compose.yaml](compose.yaml).

### Bare .NET

```sh
dotnet publish src/TypeO.Web -c Release
```

The publish output is a regular ASP.NET Core app (including `modules.json` and
`wwwroot/docs-data`) that can be hosted behind any reverse proxy on typeo.typedeaf.com.
