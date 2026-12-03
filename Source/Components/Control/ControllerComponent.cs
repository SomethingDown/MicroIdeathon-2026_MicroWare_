using Godot;
using System;

public partial class ControllerComponent : Node
{
    public virtual bool GetIsInteracting()
    {
        return false;
    }

    public virtual bool GetIsStoppedInteracting()
    {
        return false;
    }

    public virtual bool GetIsGrabbing()
    {
        return false;
    }

    public virtual bool GetIsStoppedGrabbing()
    {
        return false;
    }
    
}
