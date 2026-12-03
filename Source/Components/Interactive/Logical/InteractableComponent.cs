using Godot;
using System;
using System.Collections.Generic;
using System.Linq;

[GlobalClass]
public partial class InteractableComponent : Node
{
    [Signal] public delegate void SelectedEventHandler();
    
    [Signal] public delegate void UnselectedEventHandler();
    
    public List<Interaction> interactions;
    public override void _Ready()
    {
       interactions = GetChildren().OfType<Interaction>().ToList();
    }

    public void Select()
    {
        EmitSignal(SignalName.Selected);
    }

    public void Unselect()
    {
        EmitSignal(SignalName.Unselected);
    }


}
