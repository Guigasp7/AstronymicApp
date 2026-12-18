using System.Collections.Generic;

public enum DistanceViolationType
{
	BelowMinimum,
	AboveMaximum
}

public class DistanceViolation : GeometryViolation
{
	public DistanceViolationType Type { get; }

	public float ActualDistance { get; }

	public float? ExpectedMinimum { get; }

	public float? ExpectedMaximum { get; }

	public AstronymicCharacter? RelatedCharacter { get; }

	public DistanceViolation(DistanceViolationType type, IReadOnlyList<Star> involvedStars, AstronymicCharacter character, float actualDistance, float? expectedMinimum = null, float? expectedMaximum = null, AstronymicCharacter? relatedCharacter = null) : base(involvedStars, character)
	{
		Type = type;
		ActualDistance = actualDistance;
		ExpectedMinimum = expectedMinimum;
		ExpectedMaximum = expectedMaximum;
		RelatedCharacter = relatedCharacter;
	}
}
