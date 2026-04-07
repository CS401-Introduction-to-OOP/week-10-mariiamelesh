using System;

namespace Practice10
{
    public enum EventType 
    { 
        Kill, 
        Pinch, 
        Dance 
    }

    public class Event
    {
        public int Turn { get; set; }
        public string Desc { get; set; }
        public EventType Type { get; set; }
        
        public Character Target { get; set; }

        public Event(int turn, string desc, EventType eventType, Character target)
        {
            Turn = turn;
            Desc = desc;
            Type = eventType;
            Target = target;
        }

        public void Apply()
        {
            if (Target == null)
            {
                Console.WriteLine("Event has no target to apply effects to.");
                return;
            }

            switch (Type)
            {
                case EventType.Kill:
                    Console.WriteLine($"[EVENT] {Target.Name} was instantly killed!");
                    Target.HP = 0;
                    Target.CurrentState = State.Dead;
                    break;

                case EventType.Pinch:
                    Console.WriteLine($"[EVENT] {Target.Name} got pinched! (-20 HP)");
                    Target.HP -= 20;
                    
                    if (Target.HP <= 0)
                    {
                        Target.HP = 0;
                        Target.CurrentState = State.Dead;
                    }
                    else
                    {
                        Target.CurrentState = State.Damaged;
                    }
                    break;

                case EventType.Dance:
                    Console.WriteLine($"[EVENT] {Target.Name} is dancing. Everyone is happy! (+5 Gold)");
                    Target.Gold += 5;
                    break;

                default:
                    Console.WriteLine("Unknown event type.");
                    break;
            }
        }

        public string GetEventSummary() => 
            $"Turn {Turn}: {Desc} | Type: {Type} | Target: {(Target != null ? Target.Name : "None")}";
    }
}