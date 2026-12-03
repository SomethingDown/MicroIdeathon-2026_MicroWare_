using Godot;

[GlobalClass]
public partial class EntityAreaDetectorComponent : Area2D
{
    [Signal] public delegate void EntityEnteredEventHandler(Node entity);
    [Signal] public delegate void EntityExitedEventHandler(Node entity);

    public override void _Ready()
    {
        CollisionLayer = 0;
        CollisionMask = PhysicsLayers.Entities;
        Monitoring = true;
        Monitorable = false;

        AreaEntered += OnAreaEntered;
        AreaExited += OnAreaExited;
    }

    private void OnAreaEntered(Area2D area)
    {
        if (area is EntityAreaComponent c)
            EmitSignal(SignalName.EntityEntered, c.entity);
    }

    private void OnAreaExited(Area2D area)
    {
        if (area is EntityAreaComponent c)
            EmitSignal(SignalName.EntityExited, c.entity);
    }
}