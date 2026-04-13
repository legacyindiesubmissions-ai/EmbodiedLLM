using Godot;
using System;
using System.Threading.Tasks;

/// <summary>
/// The sense→think→act loop. Runs every cycle, sends body state to LLM,
/// applies motor commands. This is the experiment.
/// </summary>
public partial class GameLoop : Node
{
    [Export] public float CycleSeconds = 2.0f; // how often to think (seconds) — CPU inference is slow
    [Export] public string LlamaServerUrl = "http://127.0.0.1:8078";

    private BodyController _body;
    private BrainInterface _brain;
    private float _timer = 0f;
    private bool _thinking = false; // prevent overlapping inference
    private int _cycleCount = 0;
    private Label3D _statusLabel;
    private string _lastAction = "waiting...";
    private DateTime _startTime;

    // Logging
    private string _logPath;

    public override void _Ready()
    {
        _body = GetParent().GetNode<BodyController>("Body");
        _brain = new BrainInterface(LlamaServerUrl);
        _statusLabel = GetParent().GetNode<Label3D>("Label3D");
        _startTime = DateTime.Now;

        _logPath = System.IO.Path.Combine(
            System.IO.Path.GetDirectoryName(ProjectSettings.GlobalizePath("res://")),
            "observations",
            $"session_{DateTime.Now:yyyy-MM-dd_HHmmss}.log");

        System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(_logPath));
        Log("=== EMBODIED LLM EXPERIMENT START ===");
        Log($"Cycle interval: {CycleSeconds}s");
        Log($"LLM server: {LlamaServerUrl}");

        GD.Print("GameLoop ready. Cycle interval: " + CycleSeconds + "s");
        GD.Print("Waiting for LLM server at " + LlamaServerUrl);
    }

    public override void _Process(double delta)
    {
        _timer += (float)delta;

        // Update status display
        string status = $"Cycle #{_cycleCount} | {(_thinking ? "THINKING..." : _lastAction)}";
        if (_statusLabel != null)
            _statusLabel.Text = status;

        // Time for a new cycle?
        if (_timer >= CycleSeconds && !_thinking)
        {
            _timer = 0f;
            _ = RunCycleAsync();
        }
    }

    private async Task RunCycleAsync()
    {
        _thinking = true;
        _cycleCount++;

        try
        {
            // 1. SENSE — collect body state
            string sensoryState = _body.GetSensoryState();

            // 2. THINK — send to LLM, get motor commands
            var command = await _brain.ThinkAsync(sensoryState);

            if (command != null)
            {
                // 3. ACT — apply motor commands to body
                _body.ApplyMotorCommands(command.LeftHip, command.LeftKnee, command.RightHip, command.RightKnee,
                    command.LeftShoulder, command.RightShoulder, command.TorsoLean, command.TorsoTwist);

                _lastAction = command.ToString();
                Log($"[Cycle {_cycleCount}] State: pos=({_body.GlobalPosition.X:F1},{_body.GlobalPosition.Y:F1},{_body.GlobalPosition.Z:F1}) tilt={_body.TiltAngle:F0}deg ground={_body.OnGround} | Action: {command}");
            }
            else
            {
                _lastAction = "no response";
                Log($"[Cycle {_cycleCount}] LLM returned null — no action");
            }
        }
        catch (Exception ex)
        {
            _lastAction = $"error: {ex.Message}";
            Log($"[Cycle {_cycleCount}] ERROR: {ex.Message}");
            GD.PrintErr($"Cycle {_cycleCount} error: {ex.Message}");
        }

        _thinking = false;
    }

    private void Log(string msg)
    {
        string line = $"[{DateTime.Now:HH:mm:ss.fff}] {msg}";
        try
        {
            System.IO.File.AppendAllText(_logPath, line + "\n");
        }
        catch { }
        GD.Print(line);
    }
}
