using System.Collections.Generic;

public class OrientationViolation : GeometryViolation
{
	public OrientationViolationType Type { get; }

	public float ActualAngleDegrees { get; }

	public float AllowedToleranceDegrees { get; }

	public OrientationViolation(OrientationViolationType type, IReadOnlyList<Star> involvedStars, AstronymicCharacter character, float actualAngleDegrees, float allowedToleranceDegrees) : base(involvedStars, character)
	{
		Type = type;
		ActualAngleDegrees = actualAngleDegrees;
		AllowedToleranceDegrees = allowedToleranceDegrees;
	}
}
