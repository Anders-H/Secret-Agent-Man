// Source included from BroncoSettingsParser; see ThirdParty/README.md. Adapted for .NET Framework 4.8.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
namespace BroncoSettingsParser;

public static class Tools
{
    public static DirectoryInfo ExeFolder =>
        new FileInfo(System.Reflection.Assembly.GetExecutingAssembly().Location).Directory!;
}