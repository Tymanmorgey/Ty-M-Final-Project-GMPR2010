using System.Collections.Generic;
using UnityEngine;

public sealed  class AgentContext : MonoBehaviour
{
    public GameObject CurrentObjectivePos { get; set; }

    public Objective CurrentObjective { get; set; }

    public Objective Objective;

    public int BatterPower = 100;

    public bool MovingToCharger;

    private void Awake()
    {
        BatterPower = 100;
    }
    private void Update()
    {
        Objective = CurrentObjective;
    }



    //public List<CardinalDirection> AvailableDirections { get; } = new();





    public void ClearPerception()
    {
        CurrentObjective = null;
    }

    public void DrainPower(int Amount)
    {
        
        BatterPower = Mathf.Clamp(BatterPower, 1, 100) - Amount;
    }

    public void AddPower(int Amount)
    {
        BatterPower = Mathf.Clamp(BatterPower, 1, 100) + Amount;
    }
}
