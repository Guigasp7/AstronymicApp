using System.Collections.Generic;

public class PositioningViolation : GeometryViolation
{
	public PositioningViolationType Type { get; }

	public float? ProjectionParameter { get; }

	public float? ActualDistance { get; }

	public float? ExpectedMinimumDistance { get; }

	public PositioningViolation(PositioningViolationType type, IReadOnlyList<Star> involvedStars, AstronymicCharacter character, float? projectionParameter = null, float? actualDistance = null, float? expectedMinimumDistance = null) : base(involvedStars, character)
	{
		Type = type;
		ProjectionParameter = projectionParameter;
		ActualDistance = actualDistance;
		ExpectedMinimumDistance = expectedMinimumDistance;
	}
}
