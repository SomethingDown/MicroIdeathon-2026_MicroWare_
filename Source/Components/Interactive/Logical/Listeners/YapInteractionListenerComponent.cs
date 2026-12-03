using Godot;
using System;

[GlobalClass]
public partial class YapInteractionListenerComponent : InteractionListenerComponent
{
    public override void OnInteractionInitiated(Node entity)
    {
        EventsQueue.instance.Publish(new EventMessage("interaction init"));

    }

}
