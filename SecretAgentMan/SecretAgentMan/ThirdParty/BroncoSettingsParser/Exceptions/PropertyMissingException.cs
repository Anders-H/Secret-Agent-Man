// Source included from BroncoSettingsParser; see ThirdParty/README.md. Adapted for .NET Framework 4.8.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
namespace BroncoSettingsParser.Exceptions;

public class PropertyMissingException : BroncoParsingException
{
    public PropertyMissingException(string message) : base(message)
    {
    }
}