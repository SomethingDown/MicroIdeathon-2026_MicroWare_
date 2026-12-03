using Godot;
using System;

public partial class InteractionListenerComponent : Node
{
    [Export] public Interaction interaction;

    public override void _EnterTree()
    {
        interaction.InteractionInitiated += OnInteractionInitiated;
        interaction.InteractionCanceled += OnInteractionCanceled;    
    }



    public virtual void OnInteractionInitiated(Node entity)
    {
        
    }

    public virtual void OnInteractionCanceled(Node entity)
    {
        
    }
}
