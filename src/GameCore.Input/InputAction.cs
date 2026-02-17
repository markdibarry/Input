using System;
using GameCore.Pooling;
using Godot;

namespace GameCore.Input;

internal class InputAction : IPoolable
{
    public StringName ActionId { get; set; } = null!;
    public float Deadzone { get; set; } = 0.5f;
    public bool SimJustPressed { get; set; }
    public bool SimJustReleased { get; set; }
    public float SimStrength { get; set; }
    public bool UserInputDisabled { get; set; }
    public bool SimPressed => SimStrength > Deadzone;

    public void Press(float strength = 1f)
    {
        bool wasPressed = SimPressed;
        SimStrength = Math.Clamp(strength, 0, 1);

        if (!wasPressed && SimPressed)
        {
            SimJustPressed = true;
            InputHandlers.AddActionToClear(this);
        }
        else if (wasPressed && !SimPressed)
        {
            SimJustReleased = true;
            InputHandlers.AddActionToClear(this);
        }
    }

    public void Release()
    {
        if (SimPressed)
        {
            SimJustReleased = true;
            InputHandlers.AddActionToClear(this);
        }

        SimStrength = 0;
    }

    public void Reset()
    {
        SimStrength = 0;
        SimJustPressed = false;
        SimJustReleased = false;
    }

    public void ClearOneTimeActions()
    {
        SimJustReleased = false;
        SimJustPressed = false;
    }

    public void ClearObject()
    {
        Reset();
        Deadzone = 0.5f;
        ActionId = null!;
        UserInputDisabled = false;
    }
}
