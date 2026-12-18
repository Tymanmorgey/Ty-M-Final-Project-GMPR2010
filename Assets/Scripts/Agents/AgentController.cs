using UnityEngine;
using static Objective;


[RequireComponent(typeof(AgentContext))]
[RequireComponent(typeof(AgentMovmentController))]
public class AgentController : MonoBehaviour
{

    public enum AgentType { None,Colloctor,Builder,Breaker}
  

    public enum AgentStates {Wait,Working,MovingToCharger,Charging}

    public AgentStates currentAgentStates = AgentStates.Wait;

    protected AgentContext agentContext;
    protected AgentMovmentController agentMovmentController;

    

    private void Awake()
    {
        agentContext = gameObject.GetComponent<AgentContext>();
        agentMovmentController = gameObject.GetComponent<AgentMovmentController>();
    }
    private void Start()
    {
        
    }


    public void CheckState()
    {
        if (currentAgentStates == AgentStates.Wait || currentAgentStates == AgentStates.Working)
        {
            SetState();
        }
        if(currentAgentStates == AgentStates.MovingToCharger)
        {
            MoveToCharger();
        }

    }

    // this Will Dicide Where it will Move
    public virtual void SetState()
    {

    }
    //Set What Node To Move
    public bool SetDestination(ObjectiveType objectiveType, string Iinterfacetype,bool stopAll)
    {
        if(JobNode(objectiveType, Iinterfacetype) == null)
        {
            return false;
        }
        Node node = JobNode(objectiveType, Iinterfacetype);
        if (node.isCantUse || node == null) return false;
        agentContext.CurrentObjective = node.transform.parent.gameObject.GetComponent<Objective>();
        if (stopAll)
            agentMovmentController.MoveToNode(node,stopAll);
        else
            agentMovmentController.MoveToNode(node);
        return true;
    }

    // is the Agent Close To there Destination
    protected bool AgentAtDestination(Objective objective)
    {
        if (objective == false) return false;
        if(Vector3.Distance(transform.position, objective.ObjectiveNode.positions) >= 0.7f)
        {
            return false;
        }

        return true;
    }

    private Node JobNode(ObjectiveType objectiveType, string Iinterfacetype)
    {
        Objective ob = ALLObjective.Instance.FindObjective(objectiveType, Iinterfacetype);
        if (ob == null) return null;
        return ob.ObjectiveNode;
    }


    protected void MoveToCharger()
    {
        if (currentAgentStates == AgentStates.MovingToCharger && !agentContext.MovingToCharger)
        {
            SetDestination(ObjectiveType.Charger, "ICharger", true);
            agentContext.MovingToCharger = true;

            return;
        }
        if (AgentAtDestination(agentContext.CurrentObjective))
        {
            agentContext.BatterPower = agentContext.BatterPower = 100;
            currentAgentStates = AgentStates.Wait;
            agentContext.MovingToCharger = false;
        }


        
    }



    public virtual void DoTask1()
    {

    }
    public virtual void DoTask2()
    {

    }

















}





