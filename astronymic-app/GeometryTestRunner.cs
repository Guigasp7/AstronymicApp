using Godot;
using System;
using System.Collections.Generic;
using System.Linq;

public partial class GeometryTestRunner : Node
{
	private readonly CharacterGeometryValidator _validator = new CharacterGeometryValidator();

	private Star _starA = null!;
	private Star _starB = null!;
	private Star _starC = null!;
	private Star _starD = null!;

	private ReferenceFrame _referenceFrame = null!;
	private AstronymicCharacter _character = null!;
	private AstronymicCharacter _spaceCharacter = null!;
	private AstronymicCharacter _quadrilateralCharacter = null!;

	private readonly List<MeshInstance3D> _connectionLines = new List<MeshInstance3D>();

	private Label3D _testLabel = null!;

	private bool _showingSpaceTests = false;
	private bool _showingQuadrilateralTests = false;
	private bool _showingOrientationTests = false;
	private bool _showingInterCharacterDistanceTest = false;
	private bool _showingUnconnectedStarDistanceTest = false;
	private bool _showingCharacterDistanceTest = false;

	public override void _Ready()
	{
		CreateCamera();

		_referenceFrame = new ReferenceFrame();

		_starA = CreateStar(new Vector3(0.0f, 0.0f, 0.0f), Colors.Red);
		_starB = CreateStar(new Vector3(4.0f, 3.0f, 2.0f), Colors.Yellow);
		_starC = CreateStar(Vector3.Zero, Colors.Blue);
		_starD = CreateStar(Vector3.Zero, Colors.Cyan);

		_starD.Visible = false;

		_character = new AstronymicCharacter(CharacterStructure.Triangle, _starA, _starB, new List<Star> { _starC });

		_spaceCharacter = new AstronymicCharacter(CharacterStructure.Space, _starA, _starB, new List<Star> { _starC, _starD });

		_quadrilateralCharacter = new AstronymicCharacter(CharacterStructure.Quadrilateral, _starA, _starB, new List<Star> { _starC, _starD });

		CreateReferenceFrameVisual(_referenceFrame);

		_testLabel = new Label3D();
		_testLabel.Position = new Vector3(1.5f, 5.0f, 1.5f);
		_testLabel.FontSize = 32;
		_testLabel.NoDepthTest = true;

		AddChild(_testLabel);

		ShowTriangleTest(1);
	}

	private void CreateCamera()
	{
		Camera3D camera = new Camera3D();

		AddChild(camera);

		camera.Position = new Vector3(5.5f, 4.0f, 9.5f);
		camera.LookAt(new Vector3(1.5f, 1.0f, 1.5f), Vector3.Up);
		camera.Current = true;
	}

	private Star CreateStar(Vector3 position, Color color)
	{
		Star star = new Star();

		AddChild(star);
		star.Position = position;

		SphereMesh sphereMesh = new SphereMesh();
		sphereMesh.Radius = Star.Diameter / 4.0f;
		sphereMesh.Height = Star.Diameter / 2.0f;

		StandardMaterial3D material = new StandardMaterial3D();
		material.AlbedoColor = color;
		material.ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded;

		MeshInstance3D meshInstance = new MeshInstance3D();
		meshInstance.Mesh = sphereMesh;
		meshInstance.MaterialOverride = material;

		star.AddChild(meshInstance);

		return star;
	}

	private void CreateReferenceFrameVisual(ReferenceFrame referenceFrame)
	{
		float axisLength = 6.0f;

		AddLine(Vector3.Zero, referenceFrame.Right * axisLength, Colors.Red);

		AddLine(Vector3.Zero, referenceFrame.Up * axisLength, Colors.Green);

		AddLine(Vector3.Zero, referenceFrame.Forward * axisLength, Colors.Blue);

		AddLabel("Right", referenceFrame.Right * (axisLength + 0.5f));
		AddLabel("Up", referenceFrame.Up * (axisLength + 0.5f));
		AddLabel("Forward", referenceFrame.Forward * (axisLength + 0.5f));
	}

	private MeshInstance3D AddLine(
		Vector3 start,
		Vector3 end,
		Color color)
	{
		StandardMaterial3D material = new StandardMaterial3D();
		material.ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded;
		material.AlbedoColor = color;

		ImmediateMesh immediateMesh = new ImmediateMesh();

		immediateMesh.SurfaceBegin(Mesh.PrimitiveType.Lines, material);

		immediateMesh.SurfaceAddVertex(start);
		immediateMesh.SurfaceAddVertex(end);

		immediateMesh.SurfaceEnd();

		MeshInstance3D line = new MeshInstance3D();
		line.Mesh = immediateMesh;

		AddChild(line);

		return line;
	}

	private void AddLabel(string text, Vector3 position)
	{
		Label3D label = new Label3D();

		label.Text = text;
		label.Position = position;
		label.FontSize = 32;

		AddChild(label);
	}

	private void ReportTest(string testName, bool expected, bool actual)
	{
		bool passed = expected == actual;

		GD.Print($"{(passed ? "PASS" : "FAIL")}: {testName} | " + $"Expected: {expected} | Actual: {actual}");
	}

	public override void _UnhandledInput(InputEvent @event)
	{
		if (@event is not InputEventKey keyEvent)
			return;

		if (!keyEvent.Pressed || keyEvent.Echo)
			return;

		switch (keyEvent.Keycode)
		{
			case Key.Key1:
			case Key.Key2:
			case Key.Key3:
			case Key.Key4:
				ShowTriangleTest((int)keyEvent.Keycode - (int)Key.Key0);
				break;

			case Key.Key5:
			case Key.Key6:
			case Key.Key7:
			case Key.Key8:
			case Key.Key9:
				ShowSpaceTest((int)keyEvent.Keycode - (int)Key.Key0 - 4);
				break;

			case Key.Key0:
				ShowSpaceTest(6);
				break;
			
			case Key.Q:
				ShowQuadrilateralTest(1);
				break;

			case Key.W:
				ShowQuadrilateralTest(2);
				break;

			case Key.E:
				ShowQuadrilateralTest(3);
				break;

			case Key.R:
				ShowQuadrilateralTest(4);
				break;

			case Key.T:
				ShowQuadrilateralTest(5);
				break;

			case Key.Y:
				ShowQuadrilateralTest(6);
				break;

			case Key.U:
				ShowOrientationTest(1);
				break;

			case Key.I:
				ShowOrientationTest(2);
				break;

			case Key.O:
				ShowOrientationTest(3);
				break;

			case Key.P:
				ShowOrientationTest(4);
				break;

			case Key.K:
				ShowOrientationTest(5);
				break;

			case Key.L:
				ShowOrientationTest(6);
				break;

			case Key.Semicolon:
				ShowOrientationTest(7);
				break;
			
			case Key.M:
				ShowInterCharacterDistanceTest();
				break;
			
			case Key.N:
				ShowUnconnectedStarDistanceTest();
				break;
			
			case Key.F1:
				ShowCharacterDistanceTest(1);
				break;

			case Key.F2:
				ShowCharacterDistanceTest(2);
				break;

			case Key.F3:
				ShowCharacterDistanceTest(3);
				break;

			case Key.F4:
				ShowCharacterDistanceTest(4);
				break;

			case Key.F5:
				ShowCharacterDistanceTest(5);
				break;

			case Key.F6:
				ShowCharacterDistanceTest(6);
				break;
		}
	}

	private void ShowTriangleTest(int testNumber)
	{
		_starA.GlobalPosition = new Vector3(0.0f, 0.0f, 0.0f);
		_starB.GlobalPosition = new Vector3(4.0f, 3.0f, 2.0f);

		_showingSpaceTests = false;
		_showingQuadrilateralTests = false;
		_starD.Visible = false;
		_showingInterCharacterDistanceTest = false;
		_showingUnconnectedStarDistanceTest = false;
		_showingCharacterDistanceTest = false;

		bool expected = false;
		string testName = "";
		PositioningViolationType expectedViolation = PositioningViolationType.OutsideSegment;

		switch (testNumber)
		{
			case 1:
				_starC.GlobalPosition = new Vector3(-1.0f, 2.0f, 2.0f);
				expected = true;
				testName = "Valid triangle";
				break;

			case 2:
				_starC.GlobalPosition = new Vector3(6.0f, 4.0f, 3.0f);
				testName = "Secondary star beyond end";
				break;

			case 3:
				_starC.GlobalPosition = new Vector3(-2.0f, -1.0f, -1.0f);
				testName = "Secondary star before start";
				break;

			case 4:
				_starC.GlobalPosition = new Vector3(2.0f, 1.5f, 1.0f);
				expectedViolation = PositioningViolationType.TooCloseToSegment;
				testName = "Secondary star at link height";
				break;

			default:
				return;
		}

		if (expected)
		{
			bool actual = _validator.IsValidCharacterDefinition(_character, _referenceFrame);

			DisplayTest(testNumber, testName, expected, actual);
		}
		else
		{
			// Keep the intended invalid position for the actual test.
			Vector3 testPosition = _starC.GlobalPosition;

			// Temporarily put the triangle in a valid configuration.
			_starC.GlobalPosition = new Vector3(-1.0f, 2.0f, 2.0f);

			AstronymicGraph graph = new AstronymicGraph();

			graph.AddStar(_starA);
			graph.AddStar(_starB);
			graph.AddStar(_starC);

			bool characterAdded = graph.TryAddCharacter(_character);

			if (!characterAdded)
			{
				GD.Print($"FAIL: {testName} | " + "Could not add valid triangle before testing positioning.");
				return;
			}

			// Now apply the invalid test position.
			_starC.GlobalPosition = testPosition;

			List<GeometryViolation> violations = _validator.GetPositioningViolations(graph, _referenceFrame);

			int positioningViolationCount = 0;

			foreach (GeometryViolation geometryViolation in violations)
			{
				if (geometryViolation is not PositioningViolation violation)
					continue;

				positioningViolationCount++;

				PrintPositioningViolation(violation);
			}

			bool passed = false;

			foreach (GeometryViolation geometryViolation in violations)
			{
				if (geometryViolation is PositioningViolation violation && violation.Type == expectedViolation)
				{
					passed = true;
					break;
				}
			}

			UpdateConnectionVisuals();

			_testLabel.Text = $"{testNumber}: {testName}\n" + $"Expected: {expectedViolation}\n" + $"Actual: {positioningViolationCount} violations\n" + (passed ? "PASS" : "FAIL");

			GD.Print($"{(passed ? "PASS" : "FAIL")}: {testName} | " + $"Expected: {expectedViolation} | " + $"Actual: {positioningViolationCount} violations");
		}
	}

	private void ShowSpaceTest(int testNumber)
	{
		_starA.GlobalPosition = new Vector3(0.0f, 0.0f, 0.0f);
		_starB.GlobalPosition = new Vector3(4.0f, 3.0f, 2.0f);

		_showingSpaceTests = true;
		_showingQuadrilateralTests = false;
		_starD.Visible = true;
		_showingInterCharacterDistanceTest = false;
		_showingUnconnectedStarDistanceTest = false;
		_showingCharacterDistanceTest = false;

		bool expected = false;
		string testName = "";
		PositioningViolationType expectedViolation = PositioningViolationType.IncorrectSideRelationship;

		switch (testNumber)
		{
			case 1:
				_starC.GlobalPosition = new Vector3(-1.0f, 2.0f, 2.0f);
				_starD.GlobalPosition = new Vector3(1.0f, -2.0f, 2.0f);

				expected = true;
				testName = "Valid space";
				break;

			case 2:
				_starC.GlobalPosition = new Vector3(-1.0f, 2.0f, 2.0f);
				_starD.GlobalPosition = new Vector3(1.0f, 3.0f, 2.0f);

				testName = "Both secondary stars above";
				break;

			case 3:
				_starC.GlobalPosition = new Vector3(2.0f, -1.0f, 2.0f);
				_starD.GlobalPosition = new Vector3(3.0f, 1.0f, 0.0f);

				testName = "Both secondary stars below";
				break;

			case 4:
				_starC.GlobalPosition = new Vector3(-1.0f, -2.0f, 4.0f);
				_starD.GlobalPosition = new Vector3(1.0f, -2.0f, 2.0f);

				expectedViolation = PositioningViolationType.OutsideSegment;
				testName = "Secondary outside segment";
				break;

			case 5:
				_starC.GlobalPosition = new Vector3(2.0f, 1.6f, 1.0f);
				_starD.GlobalPosition = new Vector3(1.0f, -2.0f, 2.0f);

				expectedViolation = PositioningViolationType.TooCloseToSegment;
				testName = "Secondary too close to segment";
				break;

			case 6:
				_starC.GlobalPosition = new Vector3(2.0f, 1.5f, 1.0f);
				_starD.GlobalPosition = new Vector3(1.0f, -2.0f, 2.0f);

				expectedViolation = PositioningViolationType.TooCloseToSegment;
				testName = "Secondary at segment height";
				break;

			default:
				return;
		}

		if (expected)
		{
			bool actual = _validator.IsValidCharacterDefinition(_spaceCharacter, _referenceFrame);

			DisplayTest(testNumber + 4, testName, expected, actual);
		}
		else
		{
			Vector3 testPositionC = _starC.GlobalPosition;
			Vector3 testPositionD = _starD.GlobalPosition;

			// Temporarily put the Space character in a valid configuration.
			_starC.GlobalPosition = new Vector3(-1.0f, 2.0f, 2.0f);
			_starD.GlobalPosition = new Vector3(1.0f, -2.0f, 2.0f);

			AstronymicGraph graph = new AstronymicGraph();

			graph.AddStar(_starA);
			graph.AddStar(_starB);
			graph.AddStar(_starC);
			graph.AddStar(_starD);

			bool characterAdded = graph.TryAddCharacter(_spaceCharacter);

			if (!characterAdded)
			{
				GD.Print($"FAIL: {testName} | " + "Could not add valid Space character before testing positioning.");
				return;
			}

			// Apply the selected test positions.
			_starC.GlobalPosition = testPositionC;
			_starD.GlobalPosition = testPositionD;

			List<GeometryViolation> violations = _validator.GetPositioningViolations(graph, _referenceFrame);

			int positioningViolationCount = 0;

			foreach (GeometryViolation geometryViolation in violations)
			{
				if (geometryViolation is not PositioningViolation violation)
					continue;

				positioningViolationCount++;

				PrintPositioningViolation(violation);
			}

			bool passed = false;

			foreach (GeometryViolation geometryViolation in violations)
			{
				if (geometryViolation is PositioningViolation violation && violation.Type == expectedViolation)
				{
					passed = true;
					break;
				}
			}

			UpdateConnectionVisuals();

			_testLabel.Text = $"{testNumber + 4}: {testName}\n" + $"Expected: {expectedViolation}\n" + $"Actual: {positioningViolationCount} violations\n" + (passed ? "PASS" : "FAIL");

			GD.Print($"{(passed ? "PASS" : "FAIL")}: {testName} | " + $"Expected: {expectedViolation} | " + $"Actual: {positioningViolationCount} violations");
		}
	}

	private void ShowQuadrilateralTest(int testNumber)
	{
		_starA.GlobalPosition = new Vector3(0.0f, 0.0f, 0.0f);
		_starB.GlobalPosition = new Vector3(4.0f, 3.0f, 2.0f);

		_showingSpaceTests = false;
		_showingQuadrilateralTests = true;
		_starD.Visible = true;
		_showingInterCharacterDistanceTest = false;
		_showingUnconnectedStarDistanceTest = false;
		_showingCharacterDistanceTest = false;

		bool expected = false;
		string testName = "";
		PositioningViolationType expectedViolation = PositioningViolationType.IncorrectSideRelationship;

		switch (testNumber)
		{
			case 1:
				_starC.GlobalPosition = new Vector3(-1.0f, 2.0f, 2.0f);
				_starD.GlobalPosition = new Vector3(2.0f, 2.0f, -1.0f);

				expected = true;
				testName = "Valid quadrilateral above";
				break;

			case 2:
				_starC.GlobalPosition = new Vector3(2.0f, -1.0f, 2.0f);
				_starD.GlobalPosition = new Vector3(3.0f, 1.0f, 0.0f);

				expected = true;
				testName = "Valid quadrilateral below";
				break;

			case 3:
				_starC.GlobalPosition = new Vector3(-1.0f, 2.0f, 2.0f);
				_starD.GlobalPosition = new Vector3(1.0f, -2.0f, 2.0f);

				testName = "Secondary stars on opposite sides";
				break;

			case 4:
				_starC.GlobalPosition = new Vector3(-1.0f, -2.0f, 4.0f);
				_starD.GlobalPosition = new Vector3(2.0f, 2.0f, -1.0f);

				expectedViolation = PositioningViolationType.OutsideSegment;
				testName = "Secondary outside segment";
				break;

			case 5:
				_starC.GlobalPosition = new Vector3(2.0f, 1.6f, 1.0f);
				_starD.GlobalPosition = new Vector3(2.0f, 2.0f, -1.0f);

				expectedViolation = PositioningViolationType.TooCloseToSegment;
				testName = "Secondary too close to segment";
				break;

			case 6:
				_starC.GlobalPosition = new Vector3(2.0f, 1.5f, 1.0f);
				_starD.GlobalPosition = new Vector3(2.0f, 2.0f, -1.0f);

				expectedViolation = PositioningViolationType.TooCloseToSegment;
				testName = "Secondary at segment height";
				break;

			default:
				return;
		}

		if (expected)
		{
			bool actual = _validator.IsValidCharacterDefinition(_quadrilateralCharacter, _referenceFrame);

			DisplayTest(testNumber, testName, expected, actual);
		}
		else
		{
			Vector3 testPositionC = _starC.GlobalPosition;
			Vector3 testPositionD = _starD.GlobalPosition;

			// Temporarily put the Quadrilateral in a valid configuration.
			_starC.GlobalPosition = new Vector3(-1.0f, 2.0f, 2.0f);
			_starD.GlobalPosition = new Vector3(2.0f, 2.0f, -1.0f);

			AstronymicGraph graph = new AstronymicGraph();

			graph.AddStar(_starA);
			graph.AddStar(_starB);
			graph.AddStar(_starC);
			graph.AddStar(_starD);

			bool characterAdded = graph.TryAddCharacter(_quadrilateralCharacter);

			if (!characterAdded)
			{
				GD.Print($"FAIL: {testName} | " + "Could not add valid Quadrilateral before testing positioning.");
				return;
			}

			// Apply the selected test positions.
			_starC.GlobalPosition = testPositionC;
			_starD.GlobalPosition = testPositionD;

			List<GeometryViolation> violations = _validator.GetPositioningViolations(graph, _referenceFrame);

			int positioningViolationCount = 0;

			foreach (GeometryViolation geometryViolation in violations)
			{
				if (geometryViolation is not PositioningViolation violation)
					continue;

				positioningViolationCount++;

				PrintPositioningViolation(violation);
			}

			bool passed = false;

			foreach (GeometryViolation geometryViolation in violations)
			{
				if (geometryViolation is PositioningViolation violation && violation.Type == expectedViolation)
				{
					passed = true;
					break;
				}
			}

			UpdateConnectionVisuals();

			_testLabel.Text = $"{testNumber}: {testName}\n" + $"Expected: {expectedViolation}\n" + $"Actual: {positioningViolationCount} violations\n" + (passed ? "PASS" : "FAIL");

			GD.Print($"{(passed ? "PASS" : "FAIL")}: {testName} | " + $"Expected: {expectedViolation} | " + $"Actual: {positioningViolationCount} violations");
		}
	}

	private void ShowOrientationTest(int testNumber)
	{
		_showingSpaceTests = false;
		_showingQuadrilateralTests = false;
		_showingInterCharacterDistanceTest = false;
		_showingUnconnectedStarDistanceTest = false;
		_showingCharacterDistanceTest = false;

		_starA.GlobalPosition = Vector3.Zero;
		_starC.GlobalPosition = new Vector3(1.0f, 4.0f, 5.0f);
		_starD.Visible = false;

		string testName = "";
		Vector3 direction = Vector3.Zero;
		bool expectedViolation = false;
		OrientationViolationType expectedType = OrientationViolationType.RightAxis;

		switch (testNumber)
		{
			case 1:
				testName = "Link aligned with Right";
				direction = Vector3.Right;
				expectedViolation = true;
				expectedType = OrientationViolationType.RightAxis;
				break;

			case 2:
				testName = "Link aligned with Up";
				direction = Vector3.Up;
				expectedViolation = true;
				expectedType = OrientationViolationType.UpAxis;
				break;

			case 3:
				testName = "Link aligned with Forward";
				direction = Vector3.Forward;
				expectedViolation = true;
				expectedType = OrientationViolationType.ForwardAxis;
				break;

			case 4:
				testName = "Link 4 degrees from Right";
				direction = GetDirectionAtAngle(4.0f);
				expectedViolation = true;
				expectedType = OrientationViolationType.RightAxis;
				break;

			case 5:
				testName = "Link 5 degrees from Right";
				direction = GetDirectionAtAngle(5.0f);
				expectedViolation = true;
				expectedType = OrientationViolationType.RightAxis;
				break;

			case 6:
				testName = "Link 6 degrees from Right";
				direction = GetDirectionAtAngle(6.0f);
				break;

			case 7:
				testName = "Clearly diagonal link";
				direction = new Vector3(1.0f, 1.0f, 1.0f);
				break;

			default:
				return;
		}

		// Start with a valid triangle so it can be added to the graph.
		_starB.GlobalPosition = new Vector3(4.0f, 3.0f, 2.0f);

		AstronymicGraph graph = new AstronymicGraph();

		graph.AddStar(_starA);
		graph.AddStar(_starB);
		graph.AddStar(_starC);

		if (!graph.TryAddCharacter(_character))
		{
			GD.PrintErr("Could not add the triangle character for orientation testing.");
			DisplayTest(testNumber, testName, expectedViolation, false);
			return;
		}

		// Now change the endpoint to the direction being tested.
		_starB.GlobalPosition = _starA.GlobalPosition + direction.Normalized() * 10.0f;

		List<GeometryViolation> violations = _validator.GetOrientationViolations(graph, _referenceFrame);

		bool foundExpectedViolation = false;

		foreach (GeometryViolation violation in violations)
		{
			if (violation is OrientationViolation orientationViolation)
			{
				PrintOrientationViolation(orientationViolation);

				if (orientationViolation.Type == expectedType && orientationViolation.InvolvedStars.Contains(_starA) && orientationViolation.InvolvedStars.Contains(_starB))
				{
					foundExpectedViolation = true;
				}
			}
		}

		bool expected = !expectedViolation;
		bool actual = violations.Count == 0;

		if (expectedViolation)
		{
			actual = actual && violations.Count == 1 && foundExpectedViolation;
		}

		DisplayTest(testNumber, testName, expected, actual);
	}

	private void ShowInterCharacterDistanceTest()
	{
		_showingSpaceTests = false;
		_showingQuadrilateralTests = false;
		_showingOrientationTests = false;
		_showingInterCharacterDistanceTest = true;
		_showingUnconnectedStarDistanceTest = false;
		_showingCharacterDistanceTest = false;

		_starD.Visible = true;

		// First character.
		_starA.GlobalPosition = Vector3.Zero;
		_starB.GlobalPosition = new Vector3(4.0f, 3.0f, 2.0f);

		// Second character, initially far enough away.
		_starC.GlobalPosition = new Vector3(20.0f, 0.0f, 0.0f);
		_starD.GlobalPosition = new Vector3(24.0f, 3.0f, 2.0f);

		AstronymicGraph graph = new AstronymicGraph();

		graph.AddStar(_starA);
		graph.AddStar(_starB);
		graph.AddStar(_starC);
		graph.AddStar(_starD);

		AstronymicCharacter characterA = new AstronymicCharacter(
			CharacterStructure.Simple,
			_starA,
			_starB,
			new List<Star>());

		AstronymicCharacter characterB = new AstronymicCharacter(
			CharacterStructure.Simple,
			_starC,
			_starD,
			new List<Star>());

		bool firstCharacterAdded = graph.TryAddCharacter(characterA);

		if (!firstCharacterAdded)
		{
			GD.PrintErr("Could not add the first character.");
			return;
		}

		bool secondCharacterAdded = graph.TryAddCharacter(characterB);

		if (!secondCharacterAdded)
		{
			GD.PrintErr("Could not add the second character.");
			return;
		}

		// Move the second character close to the first.
		_starC.GlobalPosition = new Vector3(0.0f, 1.0f, 0.0f);
		_starD.GlobalPosition = new Vector3(4.0f, 4.0f, 2.0f);

		List<GeometryViolation> violations =
			_validator.GetDistanceViolations(graph);

		int violationCount = 0;
		bool foundAC = false;
		bool foundBD = false;

		foreach (GeometryViolation geometryViolation in violations)
		{
			if (geometryViolation is not DistanceViolation violation)
				continue;

			violationCount++;
			PrintDistanceViolation(violation);

			bool isAC =
				violation.InvolvedStars.Count == 2 &&
				violation.InvolvedStars.Contains(_starA) &&
				violation.InvolvedStars.Contains(_starC);

			bool isBD =
				violation.InvolvedStars.Count == 2 &&
				violation.InvolvedStars.Contains(_starB) &&
				violation.InvolvedStars.Contains(_starD);

			bool correctViolation =
				violation.Type == DistanceViolationType.BelowMinimum &&
				Mathf.IsEqualApprox(violation.ActualDistance, 1.0f);

			if (correctViolation && isAC)
				foundAC = true;

			if (correctViolation && isBD)
				foundBD = true;
		}

		bool passed =
			violationCount == 2 &&
			foundAC &&
			foundBD;

		UpdateConnectionVisuals();

		_testLabel.Text =
			"Inter-character distance test\n" +
			"Expected: 2 BelowMinimum violations\n" +
			$"Actual: {violationCount} violations\n" +
			(passed ? "PASS" : "FAIL");

		GD.Print(
			$"{(passed ? "PASS" : "FAIL")}: Inter-character distances | " +
			$"Expected: 2 BelowMinimum violations | " +
			$"Actual: {violationCount} violations");
	}

	private void ShowUnconnectedStarDistanceTest()
	{
		_showingSpaceTests = false;
		_showingQuadrilateralTests = false;
		_showingOrientationTests = false;
		_showingInterCharacterDistanceTest = false;
		_showingUnconnectedStarDistanceTest = true;
		_showingCharacterDistanceTest = false;

		_starC.Visible = true;
		_starD.Visible = false;

		// Existing character.
		_starA.GlobalPosition = Vector3.Zero;
		_starB.GlobalPosition = new Vector3(4.0f, 3.0f, 2.0f);

		// Unconnected star, initially far away.
		_starC.GlobalPosition = new Vector3(20.0f, 0.0f, 0.0f);

		AstronymicGraph graph = new AstronymicGraph();

		graph.AddStar(_starA);
		graph.AddStar(_starB);
		graph.AddStar(_starC);

		AstronymicCharacter character = new AstronymicCharacter(
			CharacterStructure.Simple,
			_starA,
			_starB,
			new List<Star>());

		bool characterAdded = graph.TryAddCharacter(character);

		if (!characterAdded)
		{
			GD.PrintErr("Could not add the character.");
			return;
		}

		// Move the unconnected star too close to A.
		_starC.GlobalPosition = new Vector3(0.0f, 1.0f, 0.0f);

		List<GeometryViolation> violations =
			_validator.GetDistanceViolations(graph);

		int violationCount = 0;
		bool foundExpectedViolation = false;

		foreach (GeometryViolation geometryViolation in violations)
		{
			if (geometryViolation is not DistanceViolation violation)
				continue;

			violationCount++;
			PrintDistanceViolation(violation);

			bool isExpectedPair =
				violation.InvolvedStars.Count == 2 &&
				violation.InvolvedStars.Contains(_starA) &&
				violation.InvolvedStars.Contains(_starC);

			bool correctViolation =
				violation.Type == DistanceViolationType.BelowMinimum &&
				Mathf.IsEqualApprox(violation.ActualDistance, 1.0f);

			if (isExpectedPair && correctViolation)
				foundExpectedViolation = true;
		}

		bool passed = violationCount == 1 && foundExpectedViolation;

		UpdateConnectionVisuals();

		_testLabel.Text =
			"Unconnected star distance test\n" +
			"Expected: 1 BelowMinimum violation\n" +
			$"Actual: {violationCount} violations\n" +
			(passed ? "PASS" : "FAIL");

		GD.Print(
			$"{(passed ? "PASS" : "FAIL")}: Unconnected star distance | " +
			"Expected: 1 BelowMinimum violation | " +
			$"Actual: {violationCount} violations");
	}


	private void ShowCharacterDistanceTest(int testNumber)
	{
		_showingSpaceTests = false;
		_showingQuadrilateralTests = false;
		_showingOrientationTests = false;
		_showingInterCharacterDistanceTest = false;
		_showingUnconnectedStarDistanceTest = false;
		_showingCharacterDistanceTest = false;

		_starA.GlobalPosition = Vector3.Zero;
		_starB.GlobalPosition = new Vector3(4.0f, 3.0f, 2.0f);

		_starC.Visible = false;
		_starD.Visible = false;

		float distance = 0.0f;
		bool expected = false;
		string testName = "";

		switch (testNumber)
		{
			case 1:
				distance = 2.99f;
				expected = false;
				testName = "Distance below minimum";
				break;

			case 2:
				distance = 3.0f;
				expected = true;
				testName = "Distance at minimum";
				break;

			case 3:
				distance = 9.0f;
				expected = true;
				testName = "Distance within range";
				break;

			case 4:
				distance = 15.0f;
				expected = true;
				testName = "Distance at maximum";
				break;

			case 5:
				distance = 15.01f;
				expected = false;
				testName = "Distance above maximum";
				break;

			case 6:
			{
				_showingSpaceTests = true;
				_starC.Visible = true;
				_starD.Visible = true;

				_starC.GlobalPosition = new Vector3(-1.0f, 2.0f, 2.0f);
				_starD.GlobalPosition = new Vector3(1.0f, -2.0f, 2.0f);

				AstronymicGraph graph = new AstronymicGraph();

				graph.AddStar(_starA);
				graph.AddStar(_starB);
				graph.AddStar(_starC);
				graph.AddStar(_starD);

				bool characterAdded = graph.TryAddCharacter(_spaceCharacter);

				if (!characterAdded)
				{
					GD.PrintErr("Could not add valid Space character before testing distance.");
					return;
				}

				// Move the secondary stars too close to each other.
				_starC.GlobalPosition = new Vector3(0.0f, 3.0f, 0.0f);
				_starD.GlobalPosition = new Vector3(0.0f, 4.0f, 0.0f);

				List<GeometryViolation> violations =
					_validator.GetDistanceViolations(graph);

				int violationCount = 0;
				bool foundExpectedViolation = false;

				foreach (GeometryViolation geometryViolation in violations)
				{
					if (geometryViolation is not DistanceViolation violation)
						continue;

					violationCount++;
					PrintDistanceViolation(violation);

					bool isExpectedPair =
						violation.InvolvedStars.Count == 2 &&
						violation.InvolvedStars.Contains(_starC) &&
						violation.InvolvedStars.Contains(_starD);

					bool correctViolation =
						violation.Type == DistanceViolationType.BelowMinimum &&
						Mathf.IsEqualApprox(violation.ActualDistance, 1.0f);

					if (isExpectedPair && correctViolation)
						foundExpectedViolation = true;
				}

				bool passed = violationCount == 1 && foundExpectedViolation;

				UpdateConnectionVisuals();

				_testLabel.Text =
					"Secondary stars too close\n" +
					"Expected: 1 BelowMinimum violation\n" +
					$"Actual: {violationCount} violations\n" +
					(passed ? "PASS" : "FAIL");

				GD.Print(
					$"{(passed ? "PASS" : "FAIL")}: Secondary stars too close | " +
					"Expected: 1 BelowMinimum violation | " +
					$"Actual: {violationCount} violations");

				return;
			}

			default:
				return;
		}

		_showingCharacterDistanceTest = true;

		_starB.GlobalPosition = new Vector3(distance, 0.0f, 0.0f);

		bool actual = _validator.IsValidDistance(_starA, _starB);

		DisplayTest(testNumber, testName, expected, actual);
	}


	private Vector3 GetDirectionAtAngle(float angleDegrees)
	{
		float angleRadians = Mathf.DegToRad(angleDegrees);

		return new Vector3(Mathf.Cos(angleRadians), Mathf.Sin(angleRadians), 0.0f);
	}

	private void DisplayTest(int testNumber, string testName, bool expected, bool actual)
	{
		UpdateConnectionVisuals();

		_testLabel.Text = $"{testNumber}: {testName}\n" + $"Expected: {expected}\n" + $"Actual: {actual}\n" + (expected == actual ? "PASS" : "FAIL");

		ReportTest(testName, expected, actual);
	}

	private void UpdateConnectionVisuals()
	{
		foreach (MeshInstance3D line in _connectionLines)
			line.QueueFree();

		_connectionLines.Clear();

		Vector3 visualOffset = _referenceFrame.Up * 0.12f;


		if (_showingCharacterDistanceTest)
		{
			_connectionLines.Add(AddLine(
				_starA.Position + visualOffset,
				_starB.Position + visualOffset,
				Colors.Cyan));
		}
		else if (_showingUnconnectedStarDistanceTest)
		{
			_connectionLines.Add(AddLine(
				_starA.Position + visualOffset,
				_starB.Position + visualOffset,
				Colors.Cyan));
		}
		else if (_showingInterCharacterDistanceTest)
		{
			_connectionLines.Add(AddLine(
				_starA.Position + visualOffset,
				_starB.Position + visualOffset,
				Colors.Cyan));

			_connectionLines.Add(AddLine(
				_starC.Position + visualOffset,
				_starD.Position + visualOffset,
				Colors.Cyan));
		}
		else if (_showingQuadrilateralTests)
		{
			_connectionLines.Add(AddLine(_starA.Position + visualOffset, _starC.Position + visualOffset, Colors.Cyan));

			_connectionLines.Add(AddLine(_starC.Position + visualOffset, _starD.Position + visualOffset, Colors.Cyan));

			_connectionLines.Add(AddLine(_starD.Position + visualOffset, _starB.Position + visualOffset, Colors.Cyan));

			_connectionLines.Add(AddLine(_starB.Position + visualOffset, _starA.Position + visualOffset, Colors.Cyan));
		}
		else if (_showingSpaceTests)
		{
			_connectionLines.Add(AddLine(_starA.Position + visualOffset, _starC.Position + visualOffset, Colors.Cyan));

			_connectionLines.Add(AddLine(_starC.Position + visualOffset, _starB.Position + visualOffset, Colors.Cyan));

			_connectionLines.Add(AddLine(_starB.Position + visualOffset, _starD.Position + visualOffset, Colors.Cyan));

			_connectionLines.Add(AddLine(_starD.Position + visualOffset, _starA.Position + visualOffset, Colors.Cyan));
		}
		else
		{
			_connectionLines.Add(AddLine(_starA.Position + visualOffset, _starB.Position + visualOffset, Colors.Cyan));

			_connectionLines.Add(AddLine(_starA.Position + visualOffset, _starC.Position + visualOffset, Colors.Cyan));

			_connectionLines.Add(AddLine(_starC.Position + visualOffset, _starB.Position + visualOffset, Colors.Cyan));
		}
	}

	private string GetStarLabel(Star star)
	{
		if (star == _starA)
			return "A";

		if (star == _starB)
			return "B";

		if (star == _starC)
			return "C";

		if (star == _starD)
			return "D";

		return "Unknown";
	}

	private void PrintDistanceViolation(DistanceViolation violation)
	{
		string involvedStars = "";

		foreach (Star star in violation.InvolvedStars)
		{
			if (involvedStars.Length > 0)
				involvedStars += ", ";

			involvedStars += GetStarLabel(star);
		}

		GD.Print($"Distance violation: {violation.Type} | " + $"Character: {violation.Character.Structure} | " + $"Stars: {involvedStars} | " + $"Actual distance: {violation.ActualDistance:F2}");
	}

	private void PrintOrientationViolation(OrientationViolation violation)
	{
		string involvedStars = "";

		foreach (Star star in violation.InvolvedStars)
		{
			if (involvedStars.Length > 0)
				involvedStars += ", ";

			involvedStars += GetStarLabel(star);
		}

		GD.Print($"Orientation violation: {violation.Type} | " + $"Character: {violation.Character.Structure} | " + $"Stars: {involvedStars} | " + $"Actual angle: {violation.ActualAngleDegrees:F2}°");
	}

	private void PrintPositioningViolation(PositioningViolation violation)
	{
		string involvedStars = "";

		foreach (Star star in violation.InvolvedStars)
		{
			if (involvedStars.Length > 0)
				involvedStars += ", ";

			involvedStars += GetStarLabel(star);
		}

		GD.Print($"Positioning violation: {violation.Type} | " + $"Character: {violation.Character.Structure} | " + $"Stars: {involvedStars}");
	}
}
