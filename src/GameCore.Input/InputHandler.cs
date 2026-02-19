
using System.Collections.Generic;
using GameCore.Pooling;
using Godot;

namespace GameCore.Input;

/// <summary>
/// An input abstraction using Godot's Input singleton allowing simulated state.
/// </summary>
public class InputHandler : IPoolable
{
    /// <summary>
    /// Looks up actions by their alias.
    /// </summary>
    private readonly Dictionary<string, InputAction> _actions = [];

    /// <summary>
    /// The list of current actions.
    /// </summary>
    public IReadOnlyCollection<string> Actions => _actions.Keys;

    /// <summary>
    /// If true, all user input will be disabled for this handler.
    /// </summary>
    public bool UserInputDisabled { get; set; }

    /// <summary>
    /// Adds an action.
    /// </summary>
    /// <param name="alias">The alias of the action.</param>
    /// <param name="actionId">The Godot input action id.</param>
    public void AddAction(string alias, StringName actionId)
    {
        InputAction action = Pool.Get<InputAction>();
        action.ActionId = actionId;

        if (!string.IsNullOrWhiteSpace(actionId))
            action.Deadzone = Godot.InputMap.ActionGetDeadzone(actionId);

        _actions.Add(alias, action);
    }

    /// <summary>
    /// Removes an action.
    /// </summary>
    /// <param name="alias">The alias of the action.</param>
    public void RemoveAction(string alias)
    {
        if (!_actions.TryGetValue(alias, out InputAction? action))
            return;

        _actions.Remove(alias);
        action.ReturnToPool();
    }

    /// <summary>
    /// Determines if an action has an associated action Id.
    /// </summary>
    /// <param name="alias">The alias of the action.</param>
    /// <returns>True if the action exists and has an associated action Id.</returns>
    public bool IsActionIdEmpty(string alias)
    {
        if (!_actions.TryGetValue(alias, out InputAction? action))
            return false;

        return action.ActionId.IsEmpty;
    }

    /// <summary>
    /// Clears all actions.
    /// </summary>
    public void Clear()
    {
        foreach (var action in _actions.Values)
            action.ReturnToPool();

        _actions.Clear();
        UserInputDisabled = false;
    }

    /// <summary>
    /// Clears the object when returning to the object pool.
    /// </summary>
    public void ClearObject()
    {
        Clear();
    }

    /// <summary>
    /// Resets all action state.
    /// </summary>
    public void Reset()
    {
        foreach (var action in _actions.Values)
            action.Reset();
    }

    /// <summary>
    /// Determines if the action is disabled.
    /// </summary>
    /// <param name="alias">The alias of the action.</param>
    /// <returns>True, if the action is disabled.</returns>
    public bool IsDisabled(string alias)
    {
        if (!_actions.TryGetValue(alias, out InputAction? action))
            return false;

        if (UserInputDisabled || action.UserInputDisabled || action.ActionId.IsEmpty)
            return true;

        return false;
    }

    /// <summary>
    /// <para>Get axis input by specifying two aliases: one negative and one positive.</para>
    /// <para>This is a shorthand for writing <c>GetStrength("positive_action") - GetStrength("negative_action")</c>.</para>
    /// </summary>
    /// <param name="negativeAlias">The negative action alias.</param>
    /// <param name="positiveAlias">The positive action alias.</param>
    /// <returns>The combined action strength.</returns>
    public float GetAxis(string negativeAlias, string positiveAlias)
    {
        return GetStrength(positiveAlias) - GetStrength(negativeAlias);
    }

    /// <summary>
    /// Gets the strength of an action between 0 and 1.
    /// </summary>
    /// <param name="alias">The alias of the action.</param>
    /// <returns>The action strength.</returns>
    public float GetStrength(string alias)
    {
        if (!_actions.TryGetValue(alias, out InputAction? action))
            return 0;

        if (action.SimStrength > 0)
            return action.SimStrength;

        if (UserInputDisabled || action.UserInputDisabled || action.ActionId.IsEmpty)
            return 0;

        return Godot.Input.GetActionStrength(action.ActionId);
    }

    /// <summary>
    /// <para>Returns <see langword="true"/> if you are pressing the action event.</para>
    /// </summary>
    /// <param name="alias">The alias of the action.</param>
    /// <returns>True, if the action is pressed.</returns>
    public bool IsPressed(string alias)
    {
        if (!_actions.TryGetValue(alias, out InputAction? action))
            return false;

        if (action.SimPressed)
            return true;

        if (UserInputDisabled || action.UserInputDisabled || action.ActionId.IsEmpty)
            return false;

        return Godot.Input.IsActionPressed(action.ActionId);
    }

    /// <summary>
    /// <para>Returns <see langword="true"/> when the user has <i>started</i> pressing the action event in the current frame or physics tick. It will only return <see langword="true"/> on the frame or tick that the user pressed down the button.</para>
    /// <para>This is useful for code that needs to run only once when an action is pressed, instead of every frame while it's pressed.</para>
    /// </summary>
    /// <param name="alias">The alias of the action.</param>
    /// <returns>True, if the action was just pressed.</returns>
    public bool IsJustPressed(string alias)
    {
        if (!_actions.TryGetValue(alias, out InputAction? action))
            return false;

        if (action.SimJustPressed)
            return true;

        if (UserInputDisabled || action.UserInputDisabled || action.ActionId.IsEmpty)
            return false;

        return Godot.Input.IsActionJustPressed(action.ActionId);
    }

    /// <summary>
    /// <para>Returns <see langword="true"/> when the user <i>stops</i> pressing the action event in the current frame or physics tick. It will only return <see langword="true"/> on the frame or tick that the user releases the button.</para>
    /// </summary>
    /// <param name="alias">The alias of the action.</param>
    /// <returns></returns>
    public bool IsJustReleased(string alias)
    {
        if (!_actions.TryGetValue(alias, out InputAction? action))
            return false;

        if (action.SimJustReleased)
            return true;

        if (UserInputDisabled || action.UserInputDisabled || action.ActionId.IsEmpty)
            return false;

        return Godot.Input.IsActionJustReleased(action.ActionId);
    }

    /// <summary>
    /// This will simulate pressing the specified action.
    /// </summary>
    /// <param name="alias">The alias of the action.</param>
    /// <param name="strength"></param>
    public void Press(string alias, float strength = 1f)
    {
        if (_actions.TryGetValue(alias, out InputAction? action))
            action.Press(strength);
    }

    /// <summary>
    /// If the specified action is already pressed, this will release it.
    /// </summary>
    /// <param name="alias">The alias of the action.</param>
    public void Release(string alias)
    {
        if (_actions.TryGetValue(alias, out InputAction? action))
            action.Release();
    }

    /// <summary>
    /// Resets the pressed state without triggering JustPressed or JustReleased.
    /// </summary>
    /// <param name="alias">The alias of the action.</param>
    public void Reset(string alias)
    {
        if (_actions.TryGetValue(alias, out InputAction? action))
            action.Reset();
    }

    /// <summary>
    /// Sets the disabled status of an action. If disabled, the user input will be ignored.
    /// </summary>
    /// <param name="alias">The alias of the action.</param>
    /// <param name="disabled">The disabled status to set.</param>
    public void SetActionDisabled(string alias, bool disabled)
    {
        if (_actions.TryGetValue(alias, out InputAction? action))
            action.UserInputDisabled = disabled;
    }
}