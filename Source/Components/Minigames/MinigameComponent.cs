using Godot;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

[GlobalClass]
public partial class MinigameComponent : Node2D
{
    [Export] private float time_to_terminate_ = 10.0f;
    private float time_left_;

    [Signal] public delegate void TerminatedEventHandler(); 
    public List<MinigameObjective> objectives = new List<MinigameObjective>();
    private bool terminated = false;
    public override void _Ready()
    {
        GetChildren().ToList().ForEach(
            c =>
            {
                if (c is MinigameObjective m) 
                {
                    m.Cleared += ()=>
                    {
                        objectives.Remove(m);
                        if (objectives.Count<=0)
                        {
                            EventsQueue.instance.Publish(new EventMessage($"Minigame cleared"));
                            Terminate();
                        }
                    };
                    objectives.Add(m);
                }
            }
        );
        time_left_ = time_to_terminate_;
    }


    public override void _PhysicsProcess(double delta)
    {
        if (terminated) return; 
        time_left_ -= (float)delta;
        if (time_left_<=0)
        {
            Terminate();
        }
    }

    private void Terminate()
    {
        terminated = true;
        EmitSignal(SignalName.Terminated);
    }


}
