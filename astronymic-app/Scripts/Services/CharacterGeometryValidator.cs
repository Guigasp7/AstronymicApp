using Godot;
using System;
using System.Collections.Generic;

public partial class CharacterGeometryValidator
{
	public float AxisAlignmentToleranceDegrees { get; private set; } = 5.0f;

	public bool IsValidDistance(Star starA, Star starB)
	{
		float distance = starA.GlobalPosition.DistanceTo(starB.GlobalPosition);

		float minimumDistance = 1.5f * (Star.Diameter + Star.Diameter);
		float maximumDistance = 5.0f * minimumDistance;

		return distance >= minimumDistance && distance <= maximumDistance;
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
				float minimumDistance = Star.Diameter + Star.Diameter;

				if (distance < minimumDistance)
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
		Star start = character.StartStar;
		Star end = character.EndStar;

		switch (character.Structure)
		{
			case CharacterStructure.Simple:
				return IsValidLinkOrientation(start, end, referenceFrame);

			case CharacterStructure.Triangle:
				Star triangleStar = character.SecondaryStars[0];
				return IsValidLinkOrientation(start, end, referenceFrame) && IsValidLinkOrientation(start, triangleStar, referenceFrame) && IsValidLinkOrientation(triangleStar, end, referenceFrame);

			case CharacterStructure.Space:
				Star spaceStarA = character.SecondaryStars[0];
				Star spaceStarB = character.SecondaryStars[1];
				return IsValidLinkOrientation(start, spaceStarA, referenceFrame) && IsValidLinkOrientation(spaceStarA, end, referenceFrame) && IsValidLinkOrientation(end, spaceStarB, referenceFrame) && IsValidLinkOrientation(spaceStarB, start, referenceFrame);

			case CharacterStructure.Quadrilateral:
				Star quadrilateralStarA = character.SecondaryStars[0];
				Star quadrilateralStarB = character.SecondaryStars[1];
				return IsValidLinkOrientation(start, end, referenceFrame) && IsValidLinkOrientation(start, quadrilateralStarA, referenceFrame) && IsValidLinkOrientation(quadrilateralStarA, quadrilateralStarB, referenceFrame) && IsValidLinkOrientation(quadrilateralStarB, end, referenceFrame);

			default:
				return false;
		}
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
				return IsValidTrianglePositioning(character, referenceFrame);

			case CharacterStructure.Space:
				return IsValidSpacePositioning(character, referenceFrame);

			case CharacterStructure.Quadrilateral:
				return IsValidQuadrilateralPositioning(character, referenceFrame);

			default:
				return true;
		}
	}

	private bool IsValidTrianglePositioning(AstronymicCharacter character, ReferenceFrame referenceFrame)
	{
		Star start = character.StartStar;
		Star end = character.EndStar;
		Star secondary = character.SecondaryStars[0];

		if (!TryGetProjectionParameter(secondary.GlobalPosition, start.GlobalPosition, end.GlobalPosition, out float projectionParameter))
		{
			return false;
		}

		if (projectionParameter <= 0.0f || projectionParameter >= 1.0f)
		{
			return false;
		}

		Vector3 segment = end.GlobalPosition - start.GlobalPosition;
		Vector3 projection = start.GlobalPosition + segment * projectionParameter;
		Vector3 displacementFromLink = secondary.GlobalPosition - projection;
		float verticalDisplacement = displacementFromLink.Dot(referenceFrame.Up);

		return Mathf.Abs(verticalDisplacement) > 0.0001f;
	}

	private bool IsValidSpacePositioning(AstronymicCharacter character, ReferenceFrame referenceFrame)
	{
		Star start = character.StartStar;
		Star end = character.EndStar;

		Star secondaryA = character.SecondaryStars[0];
		Star secondaryB = character.SecondaryStars[1];

		if (!TryGetSecondaryStarSide(secondaryA, start, end, referenceFrame, out bool isAboveA))
		{
			return false;
		}

		if (!TryGetSecondaryStarSide(secondaryB, start, end, referenceFrame, out bool isAboveB))
		{
			return false;
		}

		// Secondary stars must be on opposite sides.
		return isAboveA != isAboveB;
	}

	private bool IsValidQuadrilateralPositioning(AstronymicCharacter character, ReferenceFrame referenceFrame)
	{
		Star start = character.StartStar;
		Star end = character.EndStar;

		Star secondaryA = character.SecondaryStars[0];
		Star secondaryB = character.SecondaryStars[1];

		if (!TryGetSecondaryStarSide(secondaryA, start, end, referenceFrame, out bool isAboveA))
		{
			return false;
		}

		if (!TryGetSecondaryStarSide(secondaryB, start, end, referenceFrame, out bool isAboveB))
		{
			return false;
		}

		// Secondary stars must be on the same side.
		return isAboveA == isAboveB;
	}

	private bool TryGetSecondaryStarSide(Star secondary, Star start, Star end, ReferenceFrame referenceFrame, out bool isAbove)
	{
		isAbove = false;

		if (!TryGetProjectionParameter(secondary.GlobalPosition, start.GlobalPosition, end.GlobalPosition, out float projectionParameter))
		{
			return false;
		}

		if (projectionParameter <= 0.0f || projectionParameter >= 1.0f)
			return false;

		Vector3 segment = end.GlobalPosition - start.GlobalPosition;
		Vector3 projection = start.GlobalPosition + segment * projectionParameter;
		Vector3 displacement = secondary.GlobalPosition - projection;

		float minimumDistance = 1.5f * (Star.Diameter / 2.0f);

		if (displacement.Length() < minimumDistance)
			return false;

		float verticalDisplacement = displacement.Dot(referenceFrame.Up);

		if (Mathf.Abs(verticalDisplacement) <= 0.0001f)
			return false;

		isAbove = verticalDisplacement > 0.0f;

		return true;
	}
}
