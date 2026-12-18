using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class AgentMovmentController : MonoBehaviour
{
    
    [SerializeField] float speed;
    [SerializeField] NodeManager _nodeManager;
    private AgentController agentController;

    public Node moveToNode;
    public Node StartToNode;

    private bool WaitingforPath = true;
    private Coroutine MovingCo;

    private void Awake()
    {
        agentController = gameObject.GetComponent<AgentController>();
    }



    void Start()
    {
        //MoveToNode(moveToNode);
        Invoke("Set", 3);
    }

    void Set()
    {
        WaitingforPath = false;

    }

    private void FixedUpdate()
    {
        if (WaitingforPath) return;

        agentController.CheckState();
    }
    //[ContextMenu("Move To Node")]
    //private void test()
    //{
    //    //MoveToNode(moveToNode);
    //}

    
    public void MoveToNode(Node endNode)
    {
        if (endNode.isCantUse) return;
        List<Node> path = _nodeManager.FindPathToNode(FindStartingNode(), endNode);
        if (path == null) return;

        
        if (MovingCo == null)
        {
            MovingCo = StartCoroutine(FollowPath(path));
        }

    }

    public void MoveToNode(Node endNode,bool stop)
    {
        if (endNode.isCantUse) return;
        List<Node> path = _nodeManager.FindPathToNode(FindStartingNode(), endNode);
        if (path == null) return;


        if (MovingCo == null)
        {
            this.StopAllCoroutines();
            MovingCo = StartCoroutine(FollowPath(path));
        }

    }
    private IEnumerator FollowPath(List<Node> Path)
    {
        Debug.Log("Start FollowPath ");
        Node LastNode = Path[Path.Count - 1];
        Node CurrentNode = Path[0];
        int nodePathindex = 0;
        while(Vector3.Distance(transform.position,LastNode.positions) >= 1f)
        {
            
            CurrentNode = Path[nodePathindex];
            yield return StartCoroutine(MoveToNextNode(CurrentNode));
            nodePathindex++;
            yield return null;
        }
        Debug.Log("end FollowPath ");
        MovingCo = null;
        yield return null;
    }
    private IEnumerator MoveToNextNode(Node node)
    {
        Debug.Log("Start MoveToNextNode ");
        while (Vector3.Distance(transform.position, node.positions) >= 0.7f)
        {
            float step = speed * Time.deltaTime;
            transform.position = Vector3.MoveTowards(transform.position,node.positions, step);
            yield return null;
        }
        Debug.Log("End MoveToNextNode ");
        yield return null;
    }

    public Node FindStartingNode()
    {
        //nodeCollider = gameObject.GetComponent<CapsuleCollider>();
        Vector3 center = transform.position;
        float radius = 10;
        List<Node> nodes = new List<Node>();

        Collider[] alloverlapColliders = Physics.OverlapSphere(center, radius);
        float ClosesNodeDis = 1000;
        Node ClosesNode = null;


        foreach (Collider collider in alloverlapColliders)
        {


            if (collider.gameObject.layer == 6)
            {
                if (collider.gameObject == this.gameObject) continue;
                if (collider.TryGetComponent(out Node node))
                {
                    Vector3 dir = (node.transform.position - transform.position).normalized;

                    if(Vector3.Distance(transform.position, node.transform.position) < ClosesNodeDis)
                    {
                        ClosesNode = node;
                        StartToNode = node;
                    }
                }
            }
        }
        return ClosesNode;
        

    }






}
