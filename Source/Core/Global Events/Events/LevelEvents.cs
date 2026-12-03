using Godot;

public record EventLevelLoadRequest : Event
{
    public ResourceLevel level_resource {get; private set;}

    public EventLevelLoadRequest(ResourceLevel level_resource)
    {
        this.level_resource = level_resource;
    }
}

public record EventLevelUnloadRequest : Event
{

}

public record EventLevelChanged : Event
{
    public Node2D level {get; private set;}

    public EventLevelChanged(Node2D level)
    {
        this.level = level;
    }
}

public record EventLevelContainerRequest : Event
{
    public Node2D level_container {get; private set;}

    public EventLevelContainerRequest(Node2D level_container)
    {
        this.level_container = level_container;
    }
}

public record EventLevelContainerChanged : Event
{
    public Node2D level_container {get; private set;}

    public EventLevelContainerChanged(Node2D level_container)
    {
        this.level_container = level_container;
    }
}