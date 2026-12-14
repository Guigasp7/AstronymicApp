using Godot;
using System;
using System.Collections.Generic;

public partial class AstronymicCharacter
{
    public CharacterStructure Structure { get; }

    public Star StartStar { get; }
    public Star EndStar { get; }

    public IReadOnlyList<Star> SecondaryStars { get; }

    public AstronymicCharacter(CharacterStructure structure, Star startStar, Star endStar, List<Star> secondaryStars)
    {
        Structure = structure;
        StartStar = startStar;
        EndStar = endStar;
        SecondaryStars = new List<Star>(secondaryStars);
    }
}
