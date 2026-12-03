using System;
using System.ComponentModel;
using System.IO;
using Godot;

[GlobalClass]
public partial class EventsDebugComponent :DebugComponent
{
    private Action<Event> action_=null;
    public override void _Ready()
    {
        action_= e =>
            {
                if (enabled)
                GD.Print($"Event resolved-[{e}]");
            };

        EventsBus.instance.Subscribe(
            action_
        );
    }

    public override void _ExitTree()
    {
        EventsBus.instance.Unsubscribe(action_);
    }
}