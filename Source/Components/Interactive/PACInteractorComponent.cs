using Godot;
using System;
using System.Linq;
using System.Runtime.Serialization;

[GlobalClass]
public partial class PACInteractorComponent : Node
{
    private ControllerComponent controller_;
    private PACInteractableDetectorComponent interactable_detector_;

    //I will do the selection logic here sadly
    //Also i will ignore mulitple interactions just one interaction i guess
    //I do not watn to implement an interactions menu and all...
    private Node interactable_entity_=null;

    public override void _Ready()
    {
        controller_ = this.GetComponent<ControllerComponent>();
        if (controller_==null) return;
        
        interactable_detector_ = this.GetComponent<PACInteractableDetectorComponent>();
        if (interactable_detector_==null) return;

        interactable_detector_.InteractableEntered += i=>
        {
            if(interactable_entity_==null) SetInteractableEntity(i);
        };
        interactable_detector_.InteractableExited += i=>
        {
            if(i==interactable_entity_) ClearInteractalbeEntity();
        };
    }

    public override void _PhysicsProcess(double delta)
    {
        if (controller_==null || interactable_detector_ == null) return;

        if (interactable_entity_ == null) return;

        InteractableComponent i_c = interactable_entity_.GetComponentInEntity<InteractableComponent>();
        Interaction interaction = i_c.interactions.FirstOrDefault();

        if (interaction==null) return;

        if (controller_.GetIsInteracting())
        {
            interaction.Enter(this.GetEntity());
        }
        else if (controller_.GetIsStoppedInteracting())
        {
            interaction.Exit(this.GetEntity());
        }//This is not safe but i will keep as is
    }


    private void SetInteractableEntity(Node inter)
    {
        interactable_entity_ = inter;

        InteractableComponent i_c = interactable_entity_.GetComponentInEntity<InteractableComponent>();
        i_c.Select();
    }

    private void ClearInteractalbeEntity()
    {
        InteractableComponent i_c = interactable_entity_.GetComponentInEntity<InteractableComponent>();
        Interaction interaction = i_c.interactions.FirstOrDefault();
        i_c.Unselect();
        if (interaction!=null) interaction.Exit(this.GetEntity());

        interactable_entity_ = null;
    }
}
