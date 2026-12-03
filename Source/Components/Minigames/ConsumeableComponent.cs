using Godot;
using System;


[GlobalClass]
public partial class ConsumeableComponent : Node
{
    public void Consume()
    {
        OnConsumed();
    }

    public virtual void OnConsumed()
    {
        EventsQueue.instance.Publish(new EventMessage("I AM CONSUMED"));
    }
}
