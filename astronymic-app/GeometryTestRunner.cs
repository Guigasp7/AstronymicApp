using Godot;
using System;
using System.Collections.Generic;

public partial class GeometryTestRunner : Node
{
	private readonly CharacterGeometryValidator _validator =
		new CharacterGeometryValidator();

	private Star _starA = null!;
	private Star _starB = null!;
	private Star _starC = null!;
	private Star _starD = null!;

	private ReferenceFrame _referenceFrame = null!;
	private AstronymicCharacter _character = null!;
	private AstronymicCharacter _spaceCharacter = null!;
	private AstronymicCharacter _quadrilateralCharacter = null!;

	private readonly List<MeshInstance3D> _connectionLines =
		new List<MeshInstance3D>();

	private Label3D _testLabel = null!;

	private bool _showingSpaceTests = false;
	private bool _showingQuadrilateralTests = false;

	public override void _Ready()
	{
		CreateCamera();

		_referenceFrame = new ReferenceFrame();

		_starA = CreateStar(new Vector3(0.0f, 0.0f, 0.0f), Colors.Red);
		_starB = CreateStar(new Vector3(4.0f, 3.0f, 2.0f), Colors.Yellow);
		_starC = CreateStar(Vector3.Zero, Colors.Blue);
		_starD = CreateStar(Vector3.Zero, Colors.Cyan);

		_starD.Visible = false;

		_character = new AstronymicCharacter(
			CharacterStructure.Triangle,         _starA,         _starB,         new List<Star> { _starC });

		_spaceCharacter = new AstronymicCharacter(
			CharacterStructure.Space,         _starA,         _starB,         new List<Star> { _starC, _starD });

		_quadrilateralCharacter = new AstronymicCharacter(
			CharacterStructure.Quadrilateral,         _starA,         _starB,         new List<Star> { _starC, _starD });

		CreateReferenceFrameVisual(_referenceFrame);

		_testLabel = new Label3D();
		_testLabel.Position = new Vector3(1.5f, 5.0f, 1.5f);
		_testLabel.FontSize = 32;
		_testLabel.NoDepthTest = true;

		AddChild(_testLabel);

		RunDistanceTests();
		RunOrientationTests();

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

		AddLine(
			Vector3.Zero,
			referenceFrame.Right * axisLength,
			Colors.Red);

		AddLine(
			Vector3.Zero,
			referenceFrame.Up * axisLength,
			Colors.Green);

		AddLine(
			Vector3.Zero,
			referenceFrame.Forward * axisLength,
			Colors.Blue);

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

		immediateMesh.SurfaceBegin(
			Mesh.PrimitiveType.Lines,
			material);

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

		GD.Print(
			$"{(passed ? "PASS" : "FAIL")}: {testName} | " +
			$"Expected: {expected} | Actual: {actual}");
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
		}
	}

	private void ShowTriangleTest(int testNumber)
	{
		_showingSpaceTests = false;
		_showingQuadrilateralTests = false;
		_starD.Visible = false;

		bool expected = false;
		string testName = "";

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
				testName = "Secondary star at link height";
				break;

			default:
				return;
		}

		bool actual = expected
			? _validator.IsValidCharacterDefinition(_character, _referenceFrame)
			: _validator.IsValidCharacterPositioning(_character, _referenceFrame);

		DisplayTest(testNumber, testName, expected, actual);
	}

	private void ShowSpaceTest(int testNumber)
	{
		_showingSpaceTests = true;
		_showingQuadrilateralTests = false;
		_starD.Visible = true;

		bool expected = false;
		string testName = "";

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

				testName = "Secondary outside segment";
				break;

			case 5:
				_starC.GlobalPosition = new Vector3(2.0f, 1.6f, 1.0f);
				_starD.GlobalPosition = new Vector3(1.0f, -2.0f, 2.0f);

				testName = "Secondary too close to segment";
				break;

			case 6:
				_starC.GlobalPosition = new Vector3(2.0f, 1.5f, 1.0f);
				_starD.GlobalPosition = new Vector3(1.0f, -2.0f, 2.0f);

				testName = "Secondary at segment height";
				break;

			default:
				return;
		}

		bool actual = expected
			? _validator.IsValidCharacterDefinition(_spaceCharacter, _referenceFrame)
			: _validator.IsValidCharacterPositioning(_spaceCharacter, _referenceFrame);

		DisplayTest(testNumber + 4, testName, expected, actual);
	}

	private void ShowQuadrilateralTest(int testNumber)
	{
		_showingSpaceTests = false;
		_showingQuadrilateralTests = true;
		_starD.Visible = true;

		bool expected = false;
		string testName = "";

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

				testName = "Secondary outside segment";
				break;

			case 5:
				_starC.GlobalPosition = new Vector3(2.0f, 1.6f, 1.0f);
				_starD.GlobalPosition = new Vector3(2.0f, 2.0f, -1.0f);

				testName = "Secondary too close to segment";
				break;

			case 6:
				_starC.GlobalPosition = new Vector3(2.0f, 1.5f, 1.0f);
				_starD.GlobalPosition = new Vector3(2.0f, 2.0f, -1.0f);

				testName = "Secondary at segment height";
				break;

			default:
				return;
		}

		bool actual = expected
			? _validator.IsValidCharacterDefinition(_quadrilateralCharacter, _referenceFrame)
			: _validator.IsValidCharacterPositioning(_quadrilateralCharacter, _referenceFrame);

		DisplayTest(testNumber, testName, expected, actual);
	}

	private void RunDistanceTests()
	{
		Vector3 originalPositionA = _starA.GlobalPosition;
		Vector3 originalPositionB = _starB.GlobalPosition;
		Vector3 originalPositionC = _starC.GlobalPosition;
		Vector3 originalPositionD = _starD.GlobalPosition;

		_starA.GlobalPosition = Vector3.Zero;

		_starB.GlobalPosition = new Vector3(2.99f, 0.0f, 0.0f);
		ReportTest(
			"Distance below minimum",
			false,
			_validator.IsValidDistance(_starA, _starB));

		_starB.GlobalPosition = new Vector3(3.0f, 0.0f, 0.0f);
		ReportTest(
			"Distance at minimum",
			true,
			_validator.IsValidDistance(_starA, _starB));

		_starB.GlobalPosition = new Vector3(9.0f, 0.0f, 0.0f);
		ReportTest(
			"Distance within range",
			true,
			_validator.IsValidDistance(_starA, _starB));

		_starB.GlobalPosition = new Vector3(15.0f, 0.0f, 0.0f);
		ReportTest(
			"Distance at maximum",
			true,
			_validator.IsValidDistance(_starA, _starB));

		_starB.GlobalPosition = new Vector3(15.01f, 0.0f, 0.0f);
		ReportTest(
			"Distance above maximum",
			false,
			_validator.IsValidDistance(_starA, _starB));

		// Check that secondary stars are also separated sufficiently.
		_starA.GlobalPosition = new Vector3(0.0f, 0.0f, 0.0f);
		_starB.GlobalPosition = new Vector3(4.0f, 3.0f, 2.0f);
		_starC.GlobalPosition = new Vector3(0.0f, 3.0f, 0.0f);
		_starD.GlobalPosition = new Vector3(0.0f, 4.0f, 0.0f);

		ReportTest(
			"Secondary stars too close to each other",
			false,
			_validator.IsValidCharacterGeometry(_spaceCharacter));

		_starA.GlobalPosition = originalPositionA;
		_starB.GlobalPosition = originalPositionB;
		_starC.GlobalPosition = originalPositionC;
		_starD.GlobalPosition = originalPositionD;
	}

	private void RunOrientationTests()
	{
		Vector3 originalPositionA = _starA.GlobalPosition;
		Vector3 originalPositionB = _starB.GlobalPosition;

		_starA.GlobalPosition = Vector3.Zero;

		ReportOrientationTest(
			"Link aligned with Right",
			Vector3.Right,
			false);

		ReportOrientationTest(
			"Link aligned with Up",
			Vector3.Up,
			false);

		ReportOrientationTest(
			"Link aligned with Forward",
			Vector3.Forward,
			false);

		ReportOrientationTest(
			"Link 4 degrees from Right",
			GetDirectionAtAngle(4.0f),
			false);

		ReportOrientationTest(
			"Link 5 degrees from Right",
			GetDirectionAtAngle(5.0f),
			false);

		ReportOrientationTest(
			"Link 6 degrees from Right",
			GetDirectionAtAngle(6.0f),
			true);

		ReportOrientationTest(
			"Clearly diagonal link",
			new Vector3(1.0f, 1.0f, 1.0f),
			true);

		_starA.GlobalPosition = originalPositionA;
		_starB.GlobalPosition = originalPositionB;
	}

	private Vector3 GetDirectionAtAngle(float angleDegrees)
	{
		float angleRadians = Mathf.DegToRad(angleDegrees);

		return new Vector3(
			Mathf.Cos(angleRadians),
			Mathf.Sin(angleRadians),
			0.0f);
	}

	private void ReportOrientationTest(
		string testName,
		Vector3 direction,
		bool expected)
	{
		_starB.GlobalPosition =
			_starA.GlobalPosition + direction.Normalized() * 10.0f;

		bool actual = _validator.IsValidLinkOrientation(
			_starA,
			_starB,
			_referenceFrame);

		ReportTest(testName, expected, actual);
	}

	private void DisplayTest(int testNumber, string testName, bool expected, bool actual)
	{
		UpdateConnectionVisuals();

		_testLabel.Text =
			$"{testNumber}: {testName}\n" +
			$"Expected: {expected}\n" +
			$"Actual: {actual}\n" +
			(expected == actual ? "PASS" : "FAIL");

		ReportTest(testName, expected, actual);
	}

	private void UpdateConnectionVisuals()
	{
		foreach (MeshInstance3D line in _connectionLines)
			line.QueueFree();

		_connectionLines.Clear();

		Vector3 visualOffset = _referenceFrame.Up * 0.12f;

		if (_showingQuadrilateralTests)
		{
			_connectionLines.Add(AddLine(
				_starA.Position + visualOffset,
				_starC.Position + visualOffset,
				Colors.Cyan));

			_connectionLines.Add(AddLine(
				_starC.Position + visualOffset,
				_starD.Position + visualOffset,
				Colors.Cyan));

			_connectionLines.Add(AddLine(
				_starD.Position + visualOffset,
				_starB.Position + visualOffset,
				Colors.Cyan));

			_connectionLines.Add(AddLine(
				_starB.Position + visualOffset,
				_starA.Position + visualOffset,
				Colors.Cyan));
		}
		else if (_showingSpaceTests)
		{
			_connectionLines.Add(AddLine(
				_starA.Position + visualOffset,
				_starC.Position + visualOffset,
				Colors.Cyan));

			_connectionLines.Add(AddLine(
				_starC.Position + visualOffset,
				_starB.Position + visualOffset,
				Colors.Cyan));

			_connectionLines.Add(AddLine(
				_starB.Position + visualOffset,
				_starD.Position + visualOffset,
				Colors.Cyan));

			_connectionLines.Add(AddLine(
				_starD.Position + visualOffset,
				_starA.Position + visualOffset,
				Colors.Cyan));
		}
		else
		{
			_connectionLines.Add(AddLine(
				_starA.Position + visualOffset,
				_starB.Position + visualOffset,
				Colors.Cyan));

			_connectionLines.Add(AddLine(
				_starA.Position + visualOffset,
				_starC.Position + visualOffset,
				Colors.Cyan));

			_connectionLines.Add(AddLine(
				_starC.Position + visualOffset,
				_starB.Position + visualOffset,
				Colors.Cyan));
		}
	}
}
