using Godot;
using System;

[GlobalClass]
public partial class MinigameObjective : Node2D
{
    [Signal] public delegate void ClearedEventHandler();

    public void Clear()
    {
        EventsQueue.instance.Publish(new EventMessage($"Objetcive cleared"));
        EmitSignal(SignalName.Cleared);

    }


}
