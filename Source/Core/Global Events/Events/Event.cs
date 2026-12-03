using System;
using System.Collections.Generic;
using Godot;

public record Event
{
    public DateTime date_time { get; private set; }

    public Event()
    {
        date_time = DateTime.Now;
    }
}

public record EventMessage :Event
{
    public string message="";

    public EventMessage(string message_)
    {
        message = message_;
    }
}
