using System;
using System.Globalization;
using LitJson;
using Robot;
using Unity.XR.PXR;
using UnityEngine;

public class HapticFeedbackReceiver : MonoBehaviour
{
    private const string FunctionName = "haptic";

    private void OnEnable()
    {
        TcpHandler.ReceiveFunctionEvent += OnReceiveFunction;
    }

    private void OnDisable()
    {
        TcpHandler.ReceiveFunctionEvent -= OnReceiveFunction;
    }

    private void OnReceiveFunction(string functionName, string value)
    {
        if (!string.Equals(functionName, FunctionName, StringComparison.Ordinal))
        {
            return;
        }

        try
        {
            JsonData command = JsonMapper.ToObject(value);
            if (!command.ContainsKey("hand") || !command.ContainsKey("amplitude") ||
                !command.ContainsKey("duration_ms") || !command.ContainsKey("frequency_hz"))
            {
                Debug.LogWarning("Ignoring haptic command with missing fields.");
                return;
            }

            string hand = command["hand"].ToString().ToLowerInvariant();
            if (!float.TryParse(command["amplitude"].ToString(), NumberStyles.Float,
                    CultureInfo.InvariantCulture, out float amplitude) ||
                !int.TryParse(command["duration_ms"].ToString(), NumberStyles.Integer,
                    CultureInfo.InvariantCulture, out int durationMs) ||
                !int.TryParse(command["frequency_hz"].ToString(), NumberStyles.Integer,
                    CultureInfo.InvariantCulture, out int frequencyHz))
            {
                Debug.LogWarning("Ignoring haptic command with invalid numeric fields.");
                return;
            }

            PXR_Input.VibrateType target;
            switch (hand)
            {
                case "left":
                    target = PXR_Input.VibrateType.LeftController;
                    break;
                case "right":
                    target = PXR_Input.VibrateType.RightController;
                    break;
                case "both":
                    target = PXR_Input.VibrateType.BothController;
                    break;
                default:
                    Debug.LogWarning("Ignoring haptic command with unknown hand: " + hand);
                    return;
            }

            PXR_Input.SendHapticImpulse(
                target,
                Mathf.Clamp01(amplitude),
                Mathf.Clamp(durationMs, 0, 65535),
                Mathf.Clamp(frequencyHz, 50, 500));
        }
        catch (Exception exception)
        {
            Debug.LogWarning("Ignoring malformed haptic command: " + exception.Message);
        }
    }
}
