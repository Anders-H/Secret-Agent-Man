# Included library sources

These sources compile directly into SecretAgentMan.exe. No BroncoSettingsParser or FantasyGameNameGenerator NuGet/runtime dependency is required, and the original repositories are unchanged.

- BroncoSettingsParser 1.2.0, Anders Hesselbom: https://github.com/Anders-H/BroncoSettingsParser/tree/857eea30e9cddaad6b60afd867e269ddf6c8928a
- FantasyGameNameGenerator 1.3.0, Anders Hesselbom: https://github.com/Anders-H/FantasyGameNameGenerator/tree/834da696a46ee85b49c4426971964efe5ed29ecf

Both are distributed under Apache-2.0; see LICENSE-Apache-2.0.txt. Local changes add explicit using directives and replace range syntax, Dictionary.GetValueOrDefault/TryAdd and a string.Split overload with .NET Framework 4.8 equivalents. Name generation and settings parsing retain the original behavior.
