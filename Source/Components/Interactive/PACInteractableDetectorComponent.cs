using Godot;
using System;

[GlobalClass]
public partial class PACInteractableDetectorComponent : Area2D
{

    [Signal] public delegate void InteractableEnteredEventHandler(Node n);
    [Signal] public delegate void InteractableExitedEventHandler(Node n);

    public override void _Ready()
    {
        CollisionMask = PhysicsLayers.Entities;
        AreaEntered+=a=>
        {
            if (a.GetComponent<InteractableComponent>()!=null)
            {
                EmitSignal(SignalName.InteractableEntered,a.GetEntity());
            }
        };
        
        AreaExited+=a=>{
            if (a.GetComponent<InteractableComponent>()!=null)
            {
                EmitSignal(SignalName.InteractableExited,a.GetEntity());
            }
            
            
        };
    }

    public override void _PhysicsProcess(double delta)
    {
        GlobalPosition=GetGlobalMousePosition();
    }
    


    
}
