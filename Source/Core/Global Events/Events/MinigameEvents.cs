using Godot;

public record EventMinigameLoadRequest : Event
{
    public ResourceMinigame minigame_resource {get; private set;}

    public EventMinigameLoadRequest(ResourceMinigame minigame_resource)
    {
        this.minigame_resource = minigame_resource;
    }
}

public record EventMinigameUnloadRequest : Event
{

}

public record EventMinigameChanged : Event
{
    public Node2D minigame {get; private set;}

    public EventMinigameChanged(Node2D minigame)
    {
        this.minigame = minigame;
    }
}

public record EventMinigameContainerRequest : Event
{
    public Node2D minigame_container {get; private set;}

    public EventMinigameContainerRequest(Node2D minigame_container)
    {
        this.minigame_container = minigame_container;
    }
}

public record EventMinigameContainerChanged : Event
{
    public Node2D minigame_container {get; private set;}

    public EventMinigameContainerChanged(Node2D minigame_container)
    {
        this.minigame_container = minigame_container;
    }
}