using Godot;
using System;


[GlobalClass]
public partial class PlayerControllerComponent : ControllerComponent
{
    public override bool GetIsInteracting()
    {
        return Input.IsActionJustPressed("right_mb");
    }

    public override bool GetIsStoppedInteracting()
    {
        return Input.IsActionJustReleased("right_mb");
    }


    public override bool GetIsGrabbing()
    {
        return Input.IsActionJustPressed("left_mb");
    }

    public override bool GetIsStoppedGrabbing()
    {
        return Input.IsActionJustReleased("left_mb");
    }
}
