using Godot;
using System;

[GlobalClass]
public partial class IAmMinigameContainer : Node
{
    public override void _EnterTree()
    {
        Node2D entity = this.GetEntity() as Node2D;
        if (entity == null) return;
        EventsQueue.instance.Publish(new EventMinigameContainerRequest(entity));
    }

    public override void _ExitTree()
    {
        EventsQueue.instance.Publish(new EventMinigameContainerRequest(null));
    }

}
