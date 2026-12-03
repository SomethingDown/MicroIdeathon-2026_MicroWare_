using Godot;
using Godot.Collections;
using System;
using System.Linq;
using System.Security.Cryptography.X509Certificates;

[GlobalClass]
public partial class MinigamePlaylistManager : Node
{
    [Export] private Array<ResourceMinigame> minigames_ = new Array<ResourceMinigame>();

    public override void _Ready()
    {
        EventsBus.instance.Subscribe(OnEvent);
        MinigameLoadNext();
    }

    public void OnEvent(Event e)
    {
        switch (e)
        {
            case EventMinigameChanged e_:
                if (e_.minigame==null) break;
                MinigameComponent mc = e_.minigame.GetComponentInEntity<MinigameComponent>();
                if (mc==null) break;
                mc.Terminated += ()=>{MinigameFinished(e_.minigame);};
                break;

            default:
            break;
        }
    }

    private void MinigameLoadNext()
    {
        ResourceMinigame mg = null;
        if(minigames_.Count>0) mg = minigames_.PickRandom();
        if (mg!=null)
        {
            EventsQueue.instance.Publish(new EventMinigameLoadRequest(mg));
            minigames_.Remove(mg);
        }
        else
        {
            EventsQueue.instance.Publish(new EventMessage($"Minigames playlist is finished!"));
        }
    }

    private void MinigameFinished(Node mg_entity)
    {
        EventsQueue.instance.Publish(new EventMessage($"Loading next minigame"));
        MinigameLoadNext();
    }


}
