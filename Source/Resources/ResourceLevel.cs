using Godot;
using System;

[GlobalClass]
public partial class ResourceLevel : Resource
{
    [Export] public string level_name;
    [Export] public PackedScene level_scene;

    public ResourceLevel(){}

    public ResourceLevel(string level_name,PackedScene level_scene)
    {
        this.level_name = level_name;
        this.level_scene = level_scene;
    }
}
