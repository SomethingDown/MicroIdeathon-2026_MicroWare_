using Godot;
using System;

[GlobalClass]
public partial class PACGrabberComponent : Node
{
    [Export] public float followSpeed = 15f;

    private ControllerComponent controller_;
    private PACInteractableDetectorComponent detector_;
    private Node2D hovered_;
    private Node2D held_;
    private GrabableComponent heldGrab_;

    public override void _Ready()
    {
        detector_ = this.GetComponent<PACInteractableDetectorComponent>();
        if (detector_ == null) return;

        controller_ = this.GetComponent<ControllerComponent>();
        if (controller_ == null) return;

        detector_.InteractableEntered += n =>
        {
            if (n is Node2D entity && entity.GetComponentInEntity<GrabableComponent>() != null)
                hovered_ = entity;
        };

        detector_.InteractableExited += n =>
        {
            if (n == hovered_) hovered_ = null;
        };
    }

public override void _Input(InputEvent e)
{
    if (controller_.GetIsGrabbing() && hovered_ != null)
    {
        held_ = hovered_;
        heldGrab_ = held_.GetComponentInEntity<GrabableComponent>();
    }
    else if (controller_.GetIsStoppedGrabbing())
    {
        held_ = null;
        heldGrab_ = null;
    }
}

    public override void _PhysicsProcess(double delta)
    {
        if (!IsInstanceValid(held_)) held_ = null;

        if (held_ == null || !held_.IsInsideTree()) return;

        float weight = Mathf.Clamp(followSpeed * (float)delta / heldGrab_.weight, 0f, 1f);
        held_.GlobalPosition = held_.GlobalPosition.Lerp(held_.GetGlobalMousePosition(), weight);
    }
}