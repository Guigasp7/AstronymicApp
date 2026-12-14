using Godot;
using System;
using System.Collections.Generic;

public partial class AstronymicGraph
{
    private readonly List<Star> _stars = new List<Star>();
    private readonly List<AstronymicCharacter> _characters = new List<AstronymicCharacter>();

    public IReadOnlyList<Star> Stars => _stars;
    public IReadOnlyList<AstronymicCharacter> Characters => _characters;

    public void AddStar(Star star)
    {
        if (_stars.Contains(star))
            return;

        _stars.Add(star);
    }

    public bool TryAddCharacter(AstronymicCharacter character)
    {
        if (!HasValidStructure(character))
            return false;

        if (!HasDistinctStars(character))
            return false;
            
        if (!ContainsAllCharacterStars(character))
            return false;

        if (!HasValidEndpointRoles(character))
            return false;

        if (!HasAvailableSecondaryStars(character))
            return false;

        _characters.Add(character);
        return true;
    }

    private bool HasValidStructure(AstronymicCharacter character)
    {
        int expectedSecondaryStarCount = 0;

        switch (character.Structure)
        {
            case CharacterStructure.Simple:
                expectedSecondaryStarCount = 0;
                break;

            case CharacterStructure.Triangle:
                expectedSecondaryStarCount = 1;
                break;

            case CharacterStructure.Space:
            case CharacterStructure.FourStarSequence:
                expectedSecondaryStarCount = 2;
                break;

            default:
                return false;
        }

        return character.SecondaryStars.Count == expectedSecondaryStarCount;
    }

    private bool HasDistinctStars(AstronymicCharacter character)
    {
        if (character.StartStar == character.EndStar)
            return false;

        foreach (Star secondaryStar in character.SecondaryStars)
        {
            if (secondaryStar == character.StartStar || secondaryStar == character.EndStar)
            {
                return false;
            }
        }

        for (int i = 0; i < character.SecondaryStars.Count; i++)
        {
            for (int j = i + 1; j < character.SecondaryStars.Count; j++)
            {
                if (character.SecondaryStars[i] == character.SecondaryStars[j])
                    return false;
            }
        }

        return true;
    }

    private bool HasValidEndpointRoles(AstronymicCharacter character)
    {
        foreach (AstronymicCharacter existingCharacter in _characters)
        {
            foreach (Star secondaryStar in existingCharacter.SecondaryStars)
            {
                if (secondaryStar == character.StartStar || secondaryStar == character.EndStar)
                {
                    return false;
                }
            }

            if (existingCharacter.EndStar == character.EndStar)
                return false;
        }

        return true;
    }

    private bool HasAvailableSecondaryStars(AstronymicCharacter character)
    {
        foreach (Star newSecondaryStar in character.SecondaryStars)
        {
            foreach (AstronymicCharacter existingCharacter in _characters)
            {
                if (existingCharacter.StartStar == newSecondaryStar || existingCharacter.EndStar == newSecondaryStar)
                {
                    return false;
                }

                foreach (Star existingSecondaryStar in existingCharacter.SecondaryStars)
                {
                    if (existingSecondaryStar == newSecondaryStar)
                        return false;
                }
            }
        }

        return true;
    }

    private bool ContainsAllCharacterStars(AstronymicCharacter character)
    {
        if (!_stars.Contains(character.StartStar) || !_stars.Contains(character.EndStar))
        {
            return false;
        }

        foreach (Star secondaryStar in character.SecondaryStars)
        {
            if (!_stars.Contains(secondaryStar))
                return false;
        }

        return true;
    }

    public bool RemoveStar(Star star)
    {
        if (IsStarUsedByCharacter(star))
            return false;

        return _stars.Remove(star);
    }

    private bool IsStarUsedByCharacter(Star star)
    {
        foreach (AstronymicCharacter character in _characters)
        {
            if (character.StartStar == star || character.EndStar == star)
            {
                return true;
            }

            foreach (Star secondaryStar in character.SecondaryStars)
            {
                if (secondaryStar == star)
                    return true;
            }
        }

        return false;
    }

    public bool RemoveCharacter(AstronymicCharacter character)
    {
        if (!_characters.Remove(character))
            return false;

        // Delete secondary stars.
        foreach (Star secondaryStar in character.SecondaryStars)
        {
            _stars.Remove(secondaryStar);
        }

        // Delete the start star if no remaining character uses it.
        if (!IsStarUsedByAnyCharacter(character.StartStar))
            _stars.Remove(character.StartStar);

        // Delete the end star if no remaining character uses it.
        if (!IsStarUsedByAnyCharacter(character.EndStar))
            _stars.Remove(character.EndStar);

        return true;
    }

    private bool IsStarUsedByAnyCharacter(Star star)
    {
        foreach (AstronymicCharacter character in _characters)
        {
            if (character.StartStar == star || character.EndStar == star)
            {
                return true;
            }

            foreach (Star secondaryStar in character.SecondaryStars)
            {
                if (secondaryStar == star)
                    return true;
            }
        }

        return false;
    }
}
