using System.ComponentModel;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Scripting;
#if UNITY_EDITOR
    using UnityEditor;
#endif

/**
 * CREDITS:
 * https://github.com/UltraStar-Deluxe/Play/blob/master/UltraStar%20Play/Assets/Common/Input/RepeatedHoldInteraction.cs
 */
/**
 * Fires immediately when the Control is actuated.
 * Afterward, (if still held down) waits for the initialPause to pass and then fires again.
 * Afterward, (if still held down) waits for the repeatedPause to pass and fires repeatedly.
 */
#if UNITY_EDITOR
    [InitializeOnLoad] // Automatically register in editor.
#endif
[Preserve]
[DisplayName("Repeated Hold")]
public class RepeatedHoldInteraction : IInputInteraction
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterAssembliesLoaded)]
    static void Init()
    {
        // Trigger static constructor
    }
    static RepeatedHoldInteraction()
    {
        InputSystem.RegisterInteraction<RepeatedHoldInteraction>();
    }

    private const float DefaultButtonPressPoint = 0.5f;

    public bool FireImmediately = true;

    public float InitialPause = 0.5f;
    public float RepeatedPause = 0.2f;

    public float PressPoint = 0.5f;

    private float InitialPauseOrDefault => InitialPause > 0.0 ? InitialPause : InputSystem.settings.defaultHoldTime;
    private float RepeatedPauseOrDefault => Accelerated(RepeatedPause > 0.0 ? RepeatedPause : InputSystem.settings.defaultHoldTime);
    private float PressPointOrDefault => PressPoint > 0.0 ? PressPoint : DefaultButtonPressPoint;

    private float _inputStartTime;
    private float _ignoreInputUntilTime;

    /// <inheritdoc />
    public void Process(ref InputInteractionContext context)
    {
        switch (context.phase)
        {
            case InputActionPhase.Waiting:
            case InputActionPhase.Canceled:
                if (context.ControlIsActuated(PressPointOrDefault)
                    && Time.time >= _ignoreInputUntilTime - 0.1f)
                {
                    context.Started();
                    if (FireImmediately)
                    {
                        context.PerformedAndStayStarted();
                    }
                    _ignoreInputUntilTime = Time.time + InitialPauseOrDefault;

                    // Check input again when the time elapsed or input changed.
                    context.SetTimeout(InitialPauseOrDefault);
                }

                _inputStartTime = 0;
                break;

            case InputActionPhase.Started:
                if (_inputStartTime <= 0)
                {
                    _inputStartTime = Time.time;
                }

                // ControlIsActuated can return false although the is non-zero. Thus, check both.
                float valueAsFloat = context.ReadValue<float>();
                if (valueAsFloat == 0
                    && !context.ControlIsActuated(PressPointOrDefault))
                {
                    Cancel(ref context);
                }
                else if (Time.time >= _ignoreInputUntilTime - 0.1f)
                {
                    // Perform action but stay in the started phase, because we want to fire again after durationOrDefault
                    context.PerformedAndStayStarted();
                    _ignoreInputUntilTime = Time.time + RepeatedPauseOrDefault;

                    // Check input again when the time elapsed or input changed.
                    context.SetTimeout(RepeatedPauseOrDefault);
                }
                break;

            case InputActionPhase.Performed:
                if (!context.ControlIsActuated(PressPointOrDefault))
                {
                    Cancel(ref context);
                }
                break;
            default:
                if (!context.ControlIsActuated(PressPointOrDefault))
                {
                    Cancel(ref context);
                }
                break;
        }
    }

    private void Cancel(ref InputInteractionContext context)
    {
        _ignoreInputUntilTime = 0;
        context.Canceled();
    }

    /// <inheritdoc />
    public void Reset()
    {
        // Method needed to implement interface
    }

    /**
     * Reduces the pause when holding down the navigation button for long time.
     */
    private float Accelerated(float pauseTimeInSeconds)
    {
        float inputDurationInSeconds = Time.time - _inputStartTime - InitialPause;
        if (inputDurationInSeconds > 16)
        {
            return pauseTimeInSeconds / 12;
        }

        if (inputDurationInSeconds > 12)
        {
            return pauseTimeInSeconds / 8;
        }

        if (inputDurationInSeconds > 6)
        {
            return pauseTimeInSeconds / 4;
        }

        if (inputDurationInSeconds > 3)
        {
            return pauseTimeInSeconds / 2;
        }

        return pauseTimeInSeconds;
    }
}