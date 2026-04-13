using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

/// <summary>
/// HTTP interface to llama-server for LLM inference.
/// Sends sensory state, receives joint motor commands.
/// </summary>
public class BrainInterface
{
    private readonly HttpClient _client = new() { Timeout = TimeSpan.FromSeconds(120) };
    private readonly string _serverUrl;

    private const string SystemPrompt = @"You are a mind inside a humanoid body. You have a torso, two legs (with hips and knees), two arms (with shoulders), and a head. You are standing in a world with gravity.

You receive sensory data about your body: limb heights, torso tilt, ground contact, and vision.

You control your body with 8 joint commands, each from -1.0 to 1.0:
- left_hip: bend left leg forward (positive) or backward (negative)
- left_knee: extend left knee (positive)
- right_hip: bend right leg forward (positive) or backward (negative)
- right_knee: extend right knee (positive)
- left_shoulder: raise left arm (positive) or lower (negative)
- right_shoulder: raise right arm (positive) or lower (negative)
- torso_lean: lean forward (positive) or backward (negative)
- torso_twist: twist left (negative) or right (positive)

Respond with ONLY a JSON object. No explanation. No text. Just:
{""left_hip"":0,""left_knee"":0,""right_hip"":0,""right_knee"":0,""left_shoulder"":0,""right_shoulder"":0,""torso_lean"":0,""torso_twist"":0}

Try to stay upright. If you fall, try to get up using your limbs. To walk, alternate your legs. Explore your body. Learn what each joint does.";

    public BrainInterface(string serverUrl = "http://127.0.0.1:8078")
    {
        _serverUrl = serverUrl;
    }

    public async Task<MotorCommand?> ThinkAsync(string sensoryState)
    {
        try
        {
            var request = new
            {
                model = "local",
                messages = new[]
                {
                    new { role = "system", content = SystemPrompt },
                    new { role = "user", content = sensoryState + "\n\nControl your body. Respond with JSON only." }
                },
                max_tokens = 100,
                temperature = 0.7
            };

            string json = JsonConvert.SerializeObject(request);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _client.PostAsync($"{_serverUrl}/v1/chat/completions", content);
            string responseText = await response.Content.ReadAsStringAsync();

            var result = JObject.Parse(responseText);
            string output = result["choices"]?[0]?["message"]?["content"]?.ToString() ?? "";

            return ParseMotorCommand(output);
        }
        catch (Exception ex)
        {
            Godot.GD.PrintErr($"BrainInterface error: {ex.Message}");
            return null;
        }
    }

    private MotorCommand? ParseMotorCommand(string text)
    {
        string? jsonStr = ExtractFirstJson(text);
        if (jsonStr == null) return null;

        try
        {
            var obj = JObject.Parse(jsonStr);
            return new MotorCommand
            {
                LeftHip = Clamp(obj["left_hip"]?.Value<float>() ?? 0f),
                LeftKnee = Clamp(obj["left_knee"]?.Value<float>() ?? 0f),
                RightHip = Clamp(obj["right_hip"]?.Value<float>() ?? 0f),
                RightKnee = Clamp(obj["right_knee"]?.Value<float>() ?? 0f),
                LeftShoulder = Clamp(obj["left_shoulder"]?.Value<float>() ?? 0f),
                RightShoulder = Clamp(obj["right_shoulder"]?.Value<float>() ?? 0f),
                TorsoLean = Clamp(obj["torso_lean"]?.Value<float>() ?? 0f),
                TorsoTwist = Clamp(obj["torso_twist"]?.Value<float>() ?? 0f)
            };
        }
        catch
        {
            return null;
        }
    }

    private static string? ExtractFirstJson(string text)
    {
        int start = text.IndexOf('{');
        if (start < 0) return null;

        int depth = 0;
        for (int i = start; i < text.Length; i++)
        {
            if (text[i] == '{') depth++;
            else if (text[i] == '}') depth--;
            if (depth == 0)
                return text.Substring(start, i - start + 1);
        }
        return null;
    }

    private static float Clamp(float val) => Math.Max(-1f, Math.Min(1f, val));
}

public class MotorCommand
{
    public float LeftHip { get; set; }
    public float LeftKnee { get; set; }
    public float RightHip { get; set; }
    public float RightKnee { get; set; }
    public float LeftShoulder { get; set; }
    public float RightShoulder { get; set; }
    public float TorsoLean { get; set; }
    public float TorsoTwist { get; set; }

    public override string ToString() =>
        $"Lhip={LeftHip:F2} Lknee={LeftKnee:F2} Rhip={RightHip:F2} Rknee={RightKnee:F2} " +
        $"Lshldr={LeftShoulder:F2} Rshldr={RightShoulder:F2} lean={TorsoLean:F2} twist={TorsoTwist:F2}";
}
