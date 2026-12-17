using UnityEngine;
using static Objective;


[RequireComponent(typeof(AgentContext))]
[RequireComponent(typeof(AgentMovmentController))]
public class AgentController : MonoBehaviour
{

    public enum AgentType { None,Colloctor,Builder,Breaker}
  

    public enum AgentStates {Wait, DoingJob,Charging}

    public AgentStates currentState = AgentStates.Wait;

    protected AgentContext agentContext;
    protected AgentMovmentController agentMovmentController;

    private void Awake()
    {
        agentContext = gameObject.GetComponent<AgentContext>();
        agentMovmentController = gameObject.GetComponent<AgentMovmentController>();
    }
    private void Start()
    {
        Invoke("SetDestination", 1);
    }

    // this Will Dicide Where it will Move
    public virtual void SetState()
    {

    }
    
    //Set What Node To Move
    public void SetDestination()
    {
        Node node = JobNode();
        agentMovmentController.MoveToNode(node);
    }

    private Node JobNode()
    {
         Objective ob = ALLObjective.Instance.FindObjective(ObjectiveType.Collect);
        return ob.ObjectiveNode;
    }






    //public enum AgentStates { Wait, DoingJob, Charging }




}





