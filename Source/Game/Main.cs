using Godot;
using System;

public partial class Main : Node2D
{
    public override void _Ready()
    {
        EventsQueue.instance.Publish(new EventLevelLoadRequest(new ResourceLevel("Hello",GD.Load<PackedScene>("res://Scenes/MainRoom.tscn"))));
    }

}
