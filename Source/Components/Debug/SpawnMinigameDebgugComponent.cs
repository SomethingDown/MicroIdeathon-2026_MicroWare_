using Godot;
using System;

[GlobalClass]
public partial class SpawnMinigameDebgugComponent : Node
{
    [Export] private ResourceMinigame minigame_=null;
    public override void _Ready()
    {
        if (minigame_==null) return;
        EventsQueue.instance.Publish(new EventMinigameLoadRequest(minigame_));
    }
}
