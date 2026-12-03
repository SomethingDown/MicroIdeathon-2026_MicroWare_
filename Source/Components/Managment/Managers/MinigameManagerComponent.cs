using Godot;
using System;
using System.Linq;

[GlobalClass]
public partial class MinigameManagerComponent : Node
{

    private Node2D minigame_container
    {
        get => MinigameState.instance.minigame_container;
        set => MinigameState.instance.minigame_container=value;
    }

    public override void _Ready()
    {
        EventsBus.instance.Subscribe(OnEvent);
    }
    public override void _ExitTree()
    {
        EventsBus.instance.Unsubscribe(OnEvent);
    }


    public void OnEvent(Event e)
    {
        if (e is EventMinigameLoadRequest minigame_load_event)
        {
            LoadNewMinigame(minigame_load_event.minigame_resource);
        }
        else if (e is EventMinigameUnloadRequest)
        {
            UnloadMinigame();
        }
        else if (e is EventMinigameContainerRequest minigame_container_event)
        {
            SetMinigameContainer(minigame_container_event.minigame_container);
        }
        
    }

    public void LoadNewMinigame(ResourceMinigame minigame_resource)
    {
        if (minigame_resource == null) return;

        Node2D minigame = minigame_resource.minigame_scene.Instantiate<Node2D>();

        if (minigame == null) return;

        UnloadMinigame();
        minigame_container?.AddChild(minigame);
        EventsQueue.instance.Publish(new EventMinigameChanged(minigame));
    }

    public void UnloadMinigame()
    {
        minigame_container?.GetChildren().ToList().ForEach(m=>{if(m is not IAmMinigameContainer){minigame_container.RemoveChild(m);m.QueueFree();}});
        EventsQueue.instance.Publish(new EventMinigameChanged(null));
    }

    public void SetMinigameContainer(Node2D container)
    {
        minigame_container = container;
        EventsQueue.instance.Publish(new EventMinigameContainerChanged(container));
    }

}