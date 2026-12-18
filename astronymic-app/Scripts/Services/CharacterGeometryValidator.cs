using Godot;
using System;
using System.Collections.Generic;

public partial class CharacterGeometryValidator
{
	public float AxisAlignmentToleranceDegrees { get; private set; } = 5.0f;

	private const float MinimumCharacterDistance = 1.5f * (Star.Diameter + Star.Diameter);
	private const float MaximumCharacterDistance = 5.0f * MinimumCharacterDistance;
	private const float MinimumInterCharacterDistance = Star.Diameter + Star.Diameter;
	private const float MinimumSecondaryStarDistance = 1.5f * (Star.Diameter / 2.0f);

	private List<(Star, Star)> GetCharacterOrientationLinks(AstronymicCharacter character)
	{
		Star start = character.StartStar;
		Star end = character.EndStar;

		switch (character.Structure)
		{
			case CharacterStructure.Simple:
				return new List<(Star, Star) > {(start, end)};

			case CharacterStructure.Triangle:
			{
				Star secondary = character.SecondaryStars[0];

				return new List<(Star, Star) > {(start, end), (start, secondary), (secondary, end)};
			}

			case CharacterStructure.Space:
			{
				Star secondaryA = character.SecondaryStars[0];
				Star secondaryB = character.SecondaryStars[1];

				return new List<(Star, Star) > {(start, secondaryA), (secondaryA, end), (end, secondaryB), (secondaryB, start)};
			}

			case CharacterStructure.Quadrilateral:
			{
				Star secondaryA = character.SecondaryStars[0];
				Star secondaryB = character.SecondaryStars[1];

				return new List<(Star, Star) > {(start, end), (start, secondaryA), (secondaryA, secondaryB), (secondaryB, end)};
			}

			default:
				return new List<(Star, Star)>();
		}
	}

	public bool IsValidDistance(Star starA, Star starB)
	{
		float distance = starA.GlobalPosition.DistanceTo(starB.GlobalPosition);

		return distance >= MinimumCharacterDistance && distance <= MaximumCharacterDistance;
	}

	public bool IsValidCharacterGeometry(AstronymicCharacter character)
	{
		List<Star> stars = new List<Star>();

		stars.Add(character.StartStar);
		stars.Add(character.EndStar);

		foreach (Star secondaryStar in character.SecondaryStars)
		{
			stars.Add(secondaryStar);
		}

		for (int i = 0; i < stars.Count; i++)
		{
			for (int j = i + 1; j < stars.Count; j++)
			{
				if (!IsValidDistance(stars[i], stars[j]))
					return false;
			}
		}

		return true;
	}

	public bool IsValidGraphGeometry(AstronymicGraph graph)
	{
		for (int i = 0; i < graph.Characters.Count; i++)
		{
			for (int j = i + 1; j < graph.Characters.Count; j++)
			{
				AstronymicCharacter characterA = graph.Characters[i];
				AstronymicCharacter characterB = graph.Characters[j];

				if (!IsValidDistanceBetweenCharacters(characterA, characterB))
					return false;
			}
		}

		return true;
	}
	private bool IsValidDistanceBetweenCharacters(AstronymicCharacter characterA, AstronymicCharacter characterB)
	{
		List<Star> starsA = GetCharacterStars(characterA);
		List<Star> starsB = GetCharacterStars(characterB);

		foreach (Star starA in starsA)
		{
			foreach (Star starB in starsB)
			{
				if (starA == starB)
					continue;

				float distance = starA.GlobalPosition.DistanceTo(starB.GlobalPosition);
				if (distance < MinimumInterCharacterDistance)
					return false;
			}
		}

		return true;
	}

	private List<Star> GetCharacterStars(AstronymicCharacter character)
	{
		List<Star> stars = new List<Star>();

		stars.Add(character.StartStar);
		stars.Add(character.EndStar);

		foreach (Star secondaryStar in character.SecondaryStars)
		{
			stars.Add(secondaryStar);
		}

		return stars;
	}

	public bool IsValidCharacterAgainstGraph(AstronymicCharacter character, AstronymicGraph graph)
	{
		foreach (AstronymicCharacter existingCharacter in graph.Characters)
		{
			if (!IsValidDistanceBetweenCharacters(character, existingCharacter))
				return false;
		}

		return true;
	}

	public bool IsValidLinkOrientation(Star starA, Star starB, ReferenceFrame referenceFrame)
	{
		Vector3 direction = (starB.GlobalPosition - starA.GlobalPosition).Normalized();

		float minimumDot = Mathf.Cos(Mathf.DegToRad(AxisAlignmentToleranceDegrees));

		if (IsAlignedWithAxis(direction, referenceFrame.Right, minimumDot))
			return false;

		if (IsAlignedWithAxis(direction, referenceFrame.Up, minimumDot))
			return false;

		if (IsAlignedWithAxis(direction, referenceFrame.Forward, minimumDot))
			return false;

		return true;
	}

	private bool IsAlignedWithAxis(Vector3 direction, Vector3 axis, float minimumDot)
	{
		return Mathf.Abs(direction.Dot(axis)) >= minimumDot;
	}

	public bool IsValidCharacterLinkOrientations(AstronymicCharacter character, ReferenceFrame referenceFrame)
	{
		List<(Star, Star)> links = GetCharacterOrientationLinks(character);

		if (links.Count == 0)
			return false;

		foreach ((Star starA, Star starB) in links)
		{
			if (!IsValidLinkOrientation(starA, starB, referenceFrame))
				return false;
		}

		return true;
	}

	public bool IsValidCharacterDefinition(AstronymicCharacter character, ReferenceFrame referenceFrame)
	{
		if (!IsValidCharacterGeometry(character))
			return false;

		if (!IsValidCharacterLinkOrientations(character, referenceFrame))
			return false;

		if (!IsValidCharacterPositioning(character, referenceFrame))
			return false;

		return true;
	}

	private bool TryGetProjectionParameter(Vector3 point, Vector3 segmentStart, Vector3 segmentEnd, out float projectionParameter)
	{
		Vector3 segment = segmentEnd - segmentStart;
		float segmentLengthSquared = segment.LengthSquared();

		if (segmentLengthSquared < 0.0001f)
		{
			projectionParameter = 0.0f;
			return false;
		}

		Vector3 startToPoint = point - segmentStart;
		projectionParameter = startToPoint.Dot(segment) / segmentLengthSquared;

		return true;
	}

	public bool IsValidCharacterPositioning(AstronymicCharacter character, ReferenceFrame referenceFrame)
	{
		switch (character.Structure)
		{
			case CharacterStructure.Simple:
				return true;

			case CharacterStructure.Triangle:
				return GetTriangleSecondaryPositioningViolation(character.SecondaryStars[0], character.StartStar, character.EndStar, character, referenceFrame) == null;

			case CharacterStructure.Space:
				return GetTwoSecondaryPositioningViolations(character, referenceFrame, false).Count == 0;

			case CharacterStructure.Quadrilateral:
				return GetTwoSecondaryPositioningViolations(character, referenceFrame, true).Count == 0;

			default:
				return false;
		}
	}

	private PositioningViolation? GetTriangleSecondaryPositioningViolation(Star secondary, Star start, Star end, AstronymicCharacter character, ReferenceFrame referenceFrame)
	{
		if (!TryGetProjectionParameter(secondary.GlobalPosition, start.GlobalPosition, end.GlobalPosition, out float projectionParameter))
			return null;

		if (projectionParameter <= 0.0f || projectionParameter >= 1.0f)
		{
			return new PositioningViolation(PositioningViolationType.OutsideSegment, new List<Star> { secondary }, character, projectionParameter);
		}

		Vector3 segment = end.GlobalPosition - start.GlobalPosition;
		Vector3 projection = start.GlobalPosition + segment * projectionParameter;
		Vector3 displacement = secondary.GlobalPosition - projection;

		float actualDistance = displacement.Length();

		if (actualDistance < MinimumSecondaryStarDistance)
		{
			return new PositioningViolation(PositioningViolationType.TooCloseToSegment, new List<Star> { secondary }, character, projectionParameter, actualDistance, MinimumSecondaryStarDistance);
		}

		float verticalDisplacement = displacement.Dot(referenceFrame.Up);

		if (Mathf.Abs(verticalDisplacement) <= 0.0001f)
		{
			return new PositioningViolation(PositioningViolationType.NoVerticalDisplacement, new List<Star> { secondary }, character, projectionParameter, actualDistance);
		}

		return null;
	}

	private List<PositioningViolation> GetTwoSecondaryPositioningViolations(AstronymicCharacter character, ReferenceFrame referenceFrame, bool requireSameSide)
	{
		List<PositioningViolation> violations = new List<PositioningViolation>();

		Star start = character.StartStar;
		Star end = character.EndStar;

		Star secondaryA = character.SecondaryStars[0];
		Star secondaryB = character.SecondaryStars[1];

		PositioningViolation? violationA = GetSecondaryStarPositioningViolation(secondaryA, start, end, character, referenceFrame, out bool isAboveA);

		PositioningViolation? violationB = GetSecondaryStarPositioningViolation(secondaryB, start, end, character, referenceFrame, out bool isAboveB);

		if (violationA != null)
			violations.Add(violationA);

		if (violationB != null)
			violations.Add(violationB);

		if (violationA == null && violationB == null)
		{
			bool relationshipIsValid = requireSameSide ? isAboveA == isAboveB : isAboveA != isAboveB;

			if (!relationshipIsValid)
			{
				violations.Add(new PositioningViolation(PositioningViolationType.IncorrectSideRelationship, new List<Star> { secondaryA, secondaryB }, character));
			}
		}

		return violations;
	}

	private PositioningViolation? GetSecondaryStarPositioningViolation(Star secondary, Star start, Star end, AstronymicCharacter character, ReferenceFrame referenceFrame, out bool isAbove)
	{
		isAbove = false;

		if (!TryGetProjectionParameter(secondary.GlobalPosition, start.GlobalPosition, end.GlobalPosition, out float projectionParameter))
			return null;

		if (projectionParameter <= 0.0f || projectionParameter >= 1.0f)
		{
			return new PositioningViolation(PositioningViolationType.OutsideSegment, new List<Star> { secondary }, character, projectionParameter);
		}

		Vector3 segment = end.GlobalPosition - start.GlobalPosition;
		Vector3 projection = start.GlobalPosition + segment * projectionParameter;
		Vector3 displacement = secondary.GlobalPosition - projection;

		float actualDistance = displacement.Length();

		if (actualDistance < MinimumSecondaryStarDistance)
		{
			return new PositioningViolation(
				PositioningViolationType.TooCloseToSegment, new List<Star> { secondary }, character, projectionParameter, actualDistance, MinimumSecondaryStarDistance);
		}

		float verticalDisplacement = displacement.Dot(referenceFrame.Up);

		if (Mathf.Abs(verticalDisplacement) <= 0.0001f)
		{
			return new PositioningViolation(
				PositioningViolationType.NoVerticalDisplacement, new List<Star> { secondary }, character, projectionParameter, actualDistance);
		}

		isAbove = verticalDisplacement > 0.0f;

		return null;
	}

	public List<GeometryViolation> GetDistanceViolations(AstronymicGraph graph)
	{
		List<GeometryViolation> violations = new List<GeometryViolation>();

		CollectCharacterDistanceViolations(graph, violations);
		CollectUnconnectedStarDistanceViolations(graph, violations);

		return violations;
	}

	private void CollectCharacterDistanceViolations(AstronymicGraph graph, List<GeometryViolation> violations)
	{
		foreach (AstronymicCharacter character in graph.Characters)
		{
			List<Star> stars = GetCharacterStars(character);

			for (int i = 0; i < stars.Count; i++)
			{
				for (int j = i + 1; j < stars.Count; j++)
				{
					RegisterCharacterDistanceViolation(stars[i], stars[j], character, violations);
				}
			}
		}
	}

	private void CollectUnconnectedStarDistanceViolations(AstronymicGraph graph, List<GeometryViolation> violations)
	{
		foreach (Star unconnectedStar in graph.Stars)
		{
			bool belongsToCharacter = false;

			foreach (AstronymicCharacter character in graph.Characters)
			{
				List<Star> characterStars = GetCharacterStars(character);

				if (characterStars.Contains(unconnectedStar))
				{
					belongsToCharacter = true;
					break;
				}
			}

			if (belongsToCharacter)
				continue;

			foreach (AstronymicCharacter character in graph.Characters)
			{
				List<Star> characterStars = GetCharacterStars(character);

				foreach (Star characterStar in characterStars)
				{
					RegisterUnconnectedStarDistanceViolation(unconnectedStar, characterStar, character, violations);
				}
			}
		}
	}

	private void RegisterCharacterDistanceViolation(Star starA, Star starB, AstronymicCharacter character, List<GeometryViolation> violations)
	{
		float distance = starA.GlobalPosition.DistanceTo(starB.GlobalPosition);

		if (distance < MinimumCharacterDistance)
		{
			violations.Add(new DistanceViolation(DistanceViolationType.BelowMinimum, new List<Star> { starA, starB }, character, distance, expectedMinimum: MinimumCharacterDistance));
		}
		else if (distance > MaximumCharacterDistance)
		{
			violations.Add(new DistanceViolation(DistanceViolationType.AboveMaximum, new List<Star> { starA, starB }, character, distance, expectedMaximum: MaximumCharacterDistance));
		}
	}

	private void RegisterUnconnectedStarDistanceViolation(Star unconnectedStar, Star characterStar, AstronymicCharacter character, List<GeometryViolation> violations)
	{
		float distance = unconnectedStar.GlobalPosition.DistanceTo(characterStar.GlobalPosition);

		if (distance >= MinimumInterCharacterDistance)
			return;

		violations.Add(new DistanceViolation(DistanceViolationType.BelowMinimum, new List<Star> { unconnectedStar, characterStar }, character, distance, expectedMinimum: MinimumInterCharacterDistance, relatedCharacter: null));
	}
	public List<GeometryViolation> GetOrientationViolations(AstronymicGraph graph, ReferenceFrame referenceFrame)
	{
		List<GeometryViolation> violations = new List<GeometryViolation>();

		foreach (AstronymicCharacter character in graph.Characters)
		{
			CollectCharacterOrientationViolations(character, referenceFrame, violations);
		}

		return violations;
	}

	private void CollectCharacterOrientationViolations(AstronymicCharacter character, ReferenceFrame referenceFrame, List<GeometryViolation> violations)
	{
		List<(Star, Star)> links = GetCharacterOrientationLinks(character);

		foreach ((Star starA, Star starB) in links)
		{
			RegisterLinkOrientationViolation(starA, starB, character, referenceFrame, violations);
		}
	}

	private void RegisterLinkOrientationViolation(Star starA, Star starB, AstronymicCharacter character, ReferenceFrame referenceFrame, List<GeometryViolation> violations)
	{
		Vector3 direction = (starB.GlobalPosition - starA.GlobalPosition).Normalized();

		float dotRight = Mathf.Abs(direction.Dot(referenceFrame.Right));
		float dotUp = Mathf.Abs(direction.Dot(referenceFrame.Up));
		float dotForward = Mathf.Abs(direction.Dot(referenceFrame.Forward));

		float maximumDot = Mathf.Cos(Mathf.DegToRad(AxisAlignmentToleranceDegrees));

		OrientationViolationType type;
		float alignmentDot;

		if (dotRight >= maximumDot)
		{
			type = OrientationViolationType.RightAxis;
			alignmentDot = dotRight;
		}
		else if (dotUp >= maximumDot)
		{
			type = OrientationViolationType.UpAxis;
			alignmentDot = dotUp;
		}
		else if (dotForward >= maximumDot)
		{
			type = OrientationViolationType.ForwardAxis;
			alignmentDot = dotForward;
		}
		else
		{
			return;
		}

		float actualAngle = Mathf.RadToDeg(Mathf.Acos(alignmentDot));

		violations.Add(new OrientationViolation(type, new List<Star> { starA, starB }, character, actualAngle, AxisAlignmentToleranceDegrees));
	}

	public List<GeometryViolation> GetPositioningViolations(AstronymicGraph graph, ReferenceFrame referenceFrame)
	{
		List<GeometryViolation> violations = new List<GeometryViolation>();

		foreach (AstronymicCharacter character in graph.Characters)
		{
			CollectCharacterPositioningViolations(character, referenceFrame, violations);
		}

		return violations;
	}

	private void CollectCharacterPositioningViolations(AstronymicCharacter character, ReferenceFrame referenceFrame, List<GeometryViolation> violations)
	{
		Star start = character.StartStar;
		Star end = character.EndStar;

		switch (character.Structure)
		{
			case CharacterStructure.Simple:
				break;

			case CharacterStructure.Triangle:
				PositioningViolation? violation = GetTriangleSecondaryPositioningViolation(character.SecondaryStars[0], start, end, character, referenceFrame);
				
				if (violation != null)
					violations.Add(violation);

				break;

			case CharacterStructure.Space:
				violations.AddRange(GetTwoSecondaryPositioningViolations(character, referenceFrame, false));
				break;

			case CharacterStructure.Quadrilateral:
				violations.AddRange(GetTwoSecondaryPositioningViolations(character, referenceFrame, true));
				break;
		}
	}
}
