# SAD Character Creator

A fan-made character and team creator for the PC game **Stranded: Alien Dawn**. Design individual survivors, or build a whole team by playing through their preparation years and the journey to the planet. Then export the result as a companion mod for the game.

## Web version

The team builder runs in your browser with nothing to install:

**https://sirsmuggler.github.io/SAD-CharacterCreator/**

- Create a team, choose yearly activities, handle events, buy equipment and go through boarding.
- Your team is saved automatically in your browser. You can also download it as a JSON file and load it again later.
- The exported mod is downloaded as a ZIP file. Extract it into the game's mod folder.

## Desktop version

The Windows desktop application (WinForms, .NET 10) contains everything in the web version, plus:

- Creating single characters.
- Editors for the base data: attributes, traits, activities, equipment, events, scenarios and more.

To build a self-contained executable, run `build.bat`, or open `SAD Character Creator.slnx` in Visual Studio.

## Project structure

| Project | Description |
|---|---|
| `SAD Character Creator.csproj` | Windows desktop application |
| `SAD.Core` | Shared models and game logic, used by both applications |
| `SAD.Web` | Blazor WebAssembly team builder, deployed to GitHub Pages |
| `data/` | Base data (JSON) and mod templates (Lua), shared by both applications |

## AI disclosure

I came up with all of the functionality in this app: the features, game logic, rules and overall design. However, most of the code was generated with AI coding assistants, then reviewed, tested and adjusted by me.

I have my reservations about AI use, but latley I have been "heavily ecouraged" to use it by my employer. This project is my way of learning how to use AI for coding and at the same time make something fun for a game I like.

## License

This project is licensed under the [GNU General Public License v3.0](LICENSE).

Built with [.NET](https://dotnet.microsoft.com/) and Blazor, (c) .NET Foundation and Contributors, used under the [MIT License](https://github.com/dotnet/runtime/blob/main/LICENSE.TXT). The .NET runtime and libraries are included in the published web and desktop builds.

## Disclaimer

This is an unofficial fan project. It is not affiliated with or endorsed by Haemimont Games or Paradox Interactive. *Stranded: Alien Dawn* and related names are trademarks of their respective owners.
