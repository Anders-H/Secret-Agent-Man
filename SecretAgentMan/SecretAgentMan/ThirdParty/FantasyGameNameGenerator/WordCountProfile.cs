// Source included from FantasyGameNameGenerator; see ThirdParty/README.md. Adapted for .NET Framework 4.8.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
namespace FantasyGameNameGenerator;

public enum WordCountProfile
{
    OneToThree,
    LikelyOneWordFiveAtMost,
    LikelyTwoWordsFiveAtMost,
    TwoToFourWords,
    TwoOrThreeWords
}