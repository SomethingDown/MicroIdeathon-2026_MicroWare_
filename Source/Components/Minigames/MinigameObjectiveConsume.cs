using Godot;
using System;
using System.Collections.Generic;
using System.Linq;

[GlobalClass]
public partial class MinigameObjectiveConsume : MinigameObjective
{
    [Signal] public delegate void ConsumedEventHandler();
    
    public EntityAreaDetectorComponent entity_detector;
    public List<Node2D> consumables = new List<Node2D>();

    public override void _Ready()
    {

        entity_detector = this.GetComponentInEntity<EntityAreaDetectorComponent>();

        if (entity_detector == null) return;

        GetChildren().ToList().ForEach(
            n=>
            {
                if (n.GetComponentInEntity<ConsumeableComponent>() != null)
                {
                    if (n is Node2D n2) consumables.Add(n2);
                }
            });

        entity_detector.EntityEntered += e=>
        {
            Node2D e2d = e as Node2D;
            if (e2d == null) return;
            
            if (consumables.Contains(e2d))
            {
                
                ConsumeableComponent c = e2d.GetComponentInEntity<ConsumeableComponent>();
                c.Consume();
                consumables.Remove(e2d);
                if (consumables.Count <= 0)
                {
                    Clear();
                }
            }
        };
        entity_detector.EntityExited += e=>
        {
            
        };
    }


}
