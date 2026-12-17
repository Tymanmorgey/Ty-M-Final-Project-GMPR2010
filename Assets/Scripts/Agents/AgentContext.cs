using System.Collections.Generic;
using UnityEngine;

public sealed  class AgentContext : MonoBehaviour
{
    public Transform CurrentObjective { get; set; }
    

    
    //public List<CardinalDirection> AvailableDirections { get; } = new();




    
    public void ClearPerception()
    {
        CurrentObjective = null;
    }
}
