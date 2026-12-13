using UnityEngine;


[RequireComponent(typeof(AgentContext))]
public class AgentController : MonoBehaviour
{


    protected AgentContext agentContext;

    private void Awake()
    {
        agentContext = gameObject.GetComponent<AgentContext>();
    }






}
