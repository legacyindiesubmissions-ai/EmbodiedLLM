using Godot;
using System;
using System.Collections.Generic;

/// <summary>
/// Controls the ragdoll body. Collects sensory state from all limbs and applies joint torques.
/// </summary>
public partial class BodyController : RigidBody3D
{
    // ── Limb references (set in _Ready) ──
    private RigidBody3D _head;
    private RigidBody3D _leftUpperLeg, _leftLowerLeg;
    private RigidBody3D _rightUpperLeg, _rightLowerLeg;
    private RigidBody3D _leftUpperArm, _leftLowerArm;
    private RigidBody3D _rightUpperArm, _rightLowerArm;

    // ── Raycasts for vision ──
    private RayCast3D _rayForward, _rayLeft, _rayRight, _rayDown;

    // ── State ──
    public bool OnGround { get; private set; }
    public float TiltAngle { get; private set; }

    public override void _Ready()
    {
        var root = GetParent();
        _head = root.GetNode<RigidBody3D>("Head");
        _leftUpperLeg = root.GetNode<RigidBody3D>("LeftUpperLeg");
        _leftLowerLeg = root.GetNode<RigidBody3D>("LeftLowerLeg");
        _rightUpperLeg = root.GetNode<RigidBody3D>("RightUpperLeg");
        _rightLowerLeg = root.GetNode<RigidBody3D>("RightLowerLeg");
        _leftUpperArm = root.GetNode<RigidBody3D>("LeftUpperArm");
        _leftLowerArm = root.GetNode<RigidBody3D>("LeftLowerArm");
        _rightUpperArm = root.GetNode<RigidBody3D>("RightUpperArm");
        _rightLowerArm = root.GetNode<RigidBody3D>("RightLowerArm");

        // Vision raycasts on torso
        _rayDown = new RayCast3D();
        _rayDown.TargetPosition = new Vector3(0, -3, 0);
        _rayDown.Enabled = true;
        AddChild(_rayDown);

        _rayForward = new RayCast3D();
        _rayForward.TargetPosition = new Vector3(0, 0, -10);
        _rayForward.Enabled = true;
        AddChild(_rayForward);

        _rayLeft = new RayCast3D();
        _rayLeft.TargetPosition = new Vector3(-5, 0, -5);
        _rayLeft.Enabled = true;
        AddChild(_rayLeft);

        _rayRight = new RayCast3D();
        _rayRight.TargetPosition = new Vector3(5, 0, -5);
        _rayRight.Enabled = true;
        AddChild(_rayRight);
    }

    public override void _PhysicsProcess(double delta)
    {
        OnGround = _rayDown.IsColliding() &&
            GlobalPosition.DistanceTo(_rayDown.GetCollisionPoint()) < 1.5f;

        Vector3 up = GlobalTransform.Basis.Y;
        TiltAngle = Mathf.RadToDeg(Mathf.Acos(Mathf.Clamp(up.Dot(Vector3.Up), -1f, 1f)));
    }

    private float GetLimbHeight(RigidBody3D limb)
    {
        return limb?.GlobalPosition.Y ?? 0f;
    }

    private bool IsLimbTouchingGround(RigidBody3D limb)
    {
        return limb != null && limb.GlobalPosition.Y < 0.2f;
    }

    /// <summary>
    /// Build sensory state text for the LLM — includes all limb positions and joint info.
    /// </summary>
    public string GetSensoryState()
    {
        var lines = new List<string>();
        lines.Add("=== BODY STATE ===");
        lines.Add($"Torso position: x={GlobalPosition.X:F1} y={GlobalPosition.Y:F1} z={GlobalPosition.Z:F1}");
        lines.Add($"Torso velocity: x={LinearVelocity.X:F1} y={LinearVelocity.Y:F1} z={LinearVelocity.Z:F1}");
        lines.Add($"Torso tilt: {TiltAngle:F0} degrees from upright");
        lines.Add($"On ground: {OnGround}");

        lines.Add("=== LIMBS ===");
        lines.Add($"Head height: {GetLimbHeight(_head):F2} | touching ground: {IsLimbTouchingGround(_head)}");
        lines.Add($"Left upper leg height: {GetLimbHeight(_leftUpperLeg):F2} | ground: {IsLimbTouchingGround(_leftUpperLeg)}");
        lines.Add($"Left lower leg height: {GetLimbHeight(_leftLowerLeg):F2} | ground: {IsLimbTouchingGround(_leftLowerLeg)}");
        lines.Add($"Right upper leg height: {GetLimbHeight(_rightUpperLeg):F2} | ground: {IsLimbTouchingGround(_rightUpperLeg)}");
        lines.Add($"Right lower leg height: {GetLimbHeight(_rightLowerLeg):F2} | ground: {IsLimbTouchingGround(_rightLowerLeg)}");
        lines.Add($"Left upper arm height: {GetLimbHeight(_leftUpperArm):F2} | ground: {IsLimbTouchingGround(_leftUpperArm)}");
        lines.Add($"Right upper arm height: {GetLimbHeight(_rightUpperArm):F2} | ground: {IsLimbTouchingGround(_rightUpperArm)}");

        lines.Add("=== VISION ===");
        if (_rayForward.IsColliding())
            lines.Add($"Forward: object at {GlobalPosition.DistanceTo(_rayForward.GetCollisionPoint()):F1}m");
        else
            lines.Add("Forward: clear");

        if (_rayDown.IsColliding())
            lines.Add($"Ground distance: {GlobalPosition.DistanceTo(_rayDown.GetCollisionPoint()):F2}m");
        else
            lines.Add("Ground: not detected (airborne)");

        return string.Join("\n", lines);
    }

    /// <summary>
    /// Apply motor commands as torques on joints.
    /// </summary>
    public void ApplyMotorCommands(float leftHip, float leftKnee, float rightHip, float rightKnee,
        float leftShoulder, float rightShoulder, float torsoLean, float torsoTwist)
    {
        float strength = 15f;

        // Leg torques — applied to upper legs
        if (_leftUpperLeg != null)
            _leftUpperLeg.ApplyTorque(new Vector3(leftHip * strength, 0, 0));
        if (_leftLowerLeg != null)
            _leftLowerLeg.ApplyTorque(new Vector3(leftKnee * strength, 0, 0));
        if (_rightUpperLeg != null)
            _rightUpperLeg.ApplyTorque(new Vector3(rightHip * strength, 0, 0));
        if (_rightLowerLeg != null)
            _rightLowerLeg.ApplyTorque(new Vector3(rightKnee * strength, 0, 0));

        // Arm torques
        if (_leftUpperArm != null)
            _leftUpperArm.ApplyTorque(new Vector3(leftShoulder * strength * 0.5f, 0, 0));
        if (_rightUpperArm != null)
            _rightUpperArm.ApplyTorque(new Vector3(rightShoulder * strength * 0.5f, 0, 0));

        // Torso control
        ApplyTorque(new Vector3(torsoLean * strength, torsoTwist * strength * 0.5f, 0));
    }
}
