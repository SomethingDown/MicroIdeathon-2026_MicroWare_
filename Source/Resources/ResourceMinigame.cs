using Godot;
using System;

[GlobalClass]
public partial class ResourceMinigame : Resource
{
    [Export] public string minigame_name;
    [Export] public PackedScene minigame_scene;

    public ResourceMinigame(){}

    public ResourceMinigame(string minigame_name,PackedScene minigame_scene)
    {
        this.minigame_name = minigame_name;
        this.minigame_scene = minigame_scene;
    }
}
