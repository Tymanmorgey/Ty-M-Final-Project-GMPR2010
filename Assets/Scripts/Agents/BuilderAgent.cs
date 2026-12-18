using System.Collections;
using UnityEngine;
using static AgentController;

public class BuilderAgent : AgentController
{
    public enum CollectorSubJobType { }

    public bool IsMovingToBuild, IsMovingToCollectionPile;

    public bool HasMaterial;

    public bool IsBuilding;

    public Coroutine Cooldown;




   


    public override void SetState()
    {
        currentAgentStates = AgentStates.Working;
        if (agentContext.BatterPower < 10)
        {
            currentAgentStates = AgentStates.MovingToCharger;
            //MoveToCharger();
            return;
        }

        if (IsBuilding)
        {
            DoTask1();
            return;
        }


        // move to CollectionPile

        if(!IsMovingToCollectionPile && !HasMaterial)
        {
            if(SetDestination(Objective.ObjectiveType.Collect, "ICollectionPile",false))
            {
                IsMovingToCollectionPile = true;
            }
            return;
        }
        else if (IsMovingToCollectionPile)
        {
            if (AgentAtDestination(agentContext.CurrentObjective))
            {
                DoTask2();
                IsMovingToCollectionPile = false;
            }
            return;
        }

        


        if(!IsMovingToBuild && HasMaterial)
        {
            if(SetDestination(Objective.ObjectiveType.Build, "IBuild", false))
            {
                IsMovingToBuild = true;
                return;
            }
            IsMovingToBuild = false;
        }

        if (IsMovingToBuild)
        {
            if (AgentAtDestination(agentContext.CurrentObjective))
            {
                IsBuilding = true;
                IsMovingToBuild = false;
            }
            return;
        }
    }


    // Pick Up Objective
    public override void DoTask1()
    {
        IBuild building = agentContext.CurrentObjective.GetComponent<IBuild>();
        building.AddToBuild();

        if (!building.IsBuildDone()) return;


        IsBuilding = false;
        HasMaterial = false;
    }

    // move To CollectionPile
    public override void DoTask2()
    {


        // TODO:   make collection pile Hold Materal to check if its full

        HasMaterial = true;




        

    }

    private bool StartCoolDown(float time)
    {
        if(Cooldown == null)
        {
            Cooldown = StartCoroutine(CoolDown(time));
            return true;
        }
        return false;
    }

    public IEnumerator CoolDown(float time)
    {

        yield return new WaitForSeconds(time);
        Cooldown = null;
    }
}
