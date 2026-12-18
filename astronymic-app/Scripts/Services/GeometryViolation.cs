
using System.Collections.Generic;

public abstract class GeometryViolation
{
	public IReadOnlyList<Star> InvolvedStars { get; }

	public AstronymicCharacter Character { get; }

	protected GeometryViolation(IReadOnlyList<Star> involvedStars, AstronymicCharacter character)
	{
		InvolvedStars = involvedStars;
		Character = character;
	}
}
