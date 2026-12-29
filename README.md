# Secret Agent Man

A computerized video game in which you play a secret agent tasked with eliminating foreign spies.

Website: [https://secretagentman.80tal.se/](https://secretagentman.80tal.se/)

Engine: [RetroGame](https://github.com/Anders-H/RetroGame)

## Development and tests

The game, tools and tests target .NET Framework 4.8 on Windows. The game requires .NET Framework 4.8 and the DirectX audio components used by MonoGame WindowsDX; it does not require a .NET (Core) runtime.

Keep the RetroGame repository next to Secret-Agent-Man. The solution builds RetroGame through a project reference; its standard font is embedded in the library. BroncoSettingsParser and FantasyGameNameGenerator sources are included in the game under ThirdParty, with their license and source revisions, so those repositories and NuGet packages are not required.

Build with a modern .NET SDK and the .NET Framework 4.8 targeting pack:

`dotnet build SecretAgentMan/SecretAgentMan.sln --configuration Release -m:1`

MonoGame 3.8.0.1641 is used for .NET Framework compatibility. Its content builder runs through the SDK with runtime roll-forward enabled. This is a build-time tool only. The game executable uses the .NET Framework CLR.

Distribute the complete `SecretAgentMan/SecretAgentMan/bin/Release/net48` directory, including Content, native dependencies and the .exe.config file. The Inno Setup script packages this directory recursively. .NET Core single-file/self-contained publishing is no longer used.

Run the deterministic highscore tests with:

`dotnet test SecretAgentMan/sam_online_highscore_toolkit_tests/sam_online_highscore_toolkit_tests.csproj`

Run gameplay regressions on Windows with:

`dotnet test SecretAgentMan/SecretAgentMan.Tests/SecretAgentMan.Tests.csproj --configuration Release`

These tests use simulated HTTP responses and do not contact the live highscore server. Gameplay tests construct rooms without loading graphics assets.

Scene activation resumes the existing player and ammunition. Starting a new level resets room position, mission progress, level ticks and ammunition while retaining score, lives and accumulated civilian faults. Highscore requests run asynchronously; saves complete before refreshing the global list.
