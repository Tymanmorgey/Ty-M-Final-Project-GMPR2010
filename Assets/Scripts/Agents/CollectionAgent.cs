using UnityEngine;

public class CollectionAgent : AgentController
{

    public enum CollectorSubJobType{  }

    public bool IsHoldingObject = false, IsMovingToHoldObject = false;

    public GameObject HoldingObject = null;

    public bool MovingToPile = false;




    public override void SetState()
    {
        if(agentContext.BatterPower < 10)
        {
            currentAgentStates = AgentStates.Charging;
            MoveToCharger();
            return;

        }

        if (MovingToPile)
        {
            if (AgentAtDestination(agentContext.CurrentObjective))
            {
                DoTask2();
                MovingToPile = false;
            }
        }

        

        if (IsHoldingObject && !MovingToPile)
        {
            MovingToPile = SetDestination(Objective.ObjectiveType.Collect, "ICollectionPile");
            
            return;
        }

        if (!IsHoldingObject)
        {
            if (!IsMovingToHoldObject)
            {
                 
                 if(SetDestination(Objective.ObjectiveType.Collect, "ICollectable"))
                 {

                    IsMovingToHoldObject = true;
                 }
                return;
            }
            if (AgentAtDestination(agentContext.CurrentObjective))
            {
                DoTask1();
            }

            return;
        }
        





    }


    // Pick Up Objective
    public override void DoTask1()
    {
        if (!AgentAtDestination(agentContext.CurrentObjective)) return;
        HoldingObject = agentContext.CurrentObjective.gameObject;
        agentContext.CurrentObjective.CantUsesNodeInPath(true);
        IsHoldingObject = HoldingObject;
        IsMovingToHoldObject = false;

        //HoldingObject.transform.position = transform.position;

        agentContext.CurrentObjective = null;

    }

    // move To CollectionPile
    public override void DoTask2()
    {
        HoldingObject = null;
        IsHoldingObject = HoldingObject;


        agentContext.CurrentObjective = null;

    }
}
