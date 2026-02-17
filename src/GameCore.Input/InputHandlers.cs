using System.Collections.Generic;

namespace GameCore.Input;

/// <summary>
/// A static class for managing InputHandlers.
/// </summary>
public static class InputHandlers
{
    private static readonly Queue<InputAction> s_pendingActionsToClear = [];
    private static readonly Dictionary<string, InputHandler> s_handlers = [];

    /// <summary>
    /// The current handlers.
    /// </summary>
    public static IReadOnlyDictionary<string, InputHandler> Handlers => s_handlers;

    /// <summary>
    /// Adds an InputHandler associated with the provided handler id.
    /// </summary>
    /// <param name="handlerId">The handler id.</param>
    /// <param name="handler">The InputHandler.</param>
    public static void AddHandler(string handlerId, InputHandler handler)
    {
        s_handlers.Add(handlerId, handler);
    }

    /// <summary>
    /// Removes the InputHandler associated with the provided handler Id.
    /// </summary>
    /// <param name="handlerId">The handler id.</param>
    /// <returns>True, if the handler was removed.</returns>
    public static bool RemoveHandler(string handlerId)
    {
        return s_handlers.Remove(handlerId);
    }

    /// <summary>
    /// Gets the handler associated with the provided handler Id.
    /// </summary>
    /// <param name="handlerId">The handler id.</param>
    /// <returns>The InputHandler, if found. Otherwise, null.</returns>
    public static InputHandler? GetHandler(string handlerId)
    {
        s_handlers.TryGetValue(handlerId, out InputHandler? handler);
        return handler;
    }

    /// <summary>
    /// Clears any action's Just Pressed and Just Released flags.
    /// To be called by the _Process() method.
    /// </summary>
    public static void Process()
    {
        while (s_pendingActionsToClear.Count > 0)
        {
            var action = s_pendingActionsToClear.Dequeue();
            action.ClearOneTimeActions();
        }
    }

    internal static void AddActionToClear(InputAction action)
    {
        s_pendingActionsToClear.Enqueue(action);
    }
}