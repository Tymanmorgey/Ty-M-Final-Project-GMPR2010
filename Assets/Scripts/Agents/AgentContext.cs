using System.Collections.Generic;
using UnityEngine;

public sealed  class AgentContext : MonoBehaviour
{
    public Transform VisiblePlayer { get; set; }
    public Transform VisibleSword { get; set; }
    public Transform VisibleChest { get; set; }
    public Transform VisableCoin { get; set; }

    
    //public List<CardinalDirection> AvailableDirections { get; } = new();




    
    public void ClearPerception()
    {
        VisiblePlayer = null;
        VisibleSword = null;
        VisibleChest = null;
    }
}
