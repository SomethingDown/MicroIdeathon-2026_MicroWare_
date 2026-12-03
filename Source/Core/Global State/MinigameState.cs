using Godot;
using System;

public class MinigameState
{
    static private MinigameState instance_ = new MinigameState();
    static public MinigameState instance => instance_;

    public Node2D minigame_container;


}
