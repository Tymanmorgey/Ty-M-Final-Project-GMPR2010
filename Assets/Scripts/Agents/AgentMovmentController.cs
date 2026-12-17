using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class AgentMovmentController : MonoBehaviour
{
    [SerializeField] float speed;
    [SerializeField] NodeManager _nodeManager;


    public Node moveToNode;
    private Node StartToNode;


    


    void Start()
    {
        //MoveToNode(moveToNode);
    }

    private void FixedUpdate()
    {
        //MoveToNode(moveToNode);
    }
    //[ContextMenu("Move To Node")]
    //private void test()
    //{
    //    //MoveToNode(moveToNode);
    //}

    public void MoveToNode(Node endNode)
    {
        List<Node> path = _nodeManager.FindPathToNode(FindStartingNode(), endNode);
        StartCoroutine(FollowPath(path));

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
        yield return null;
    }
    private IEnumerator MoveToNextNode(Node node)
    {
        Debug.Log("Start MoveToNextNode ");
        while (Vector3.Distance(transform.position, node.positions) >= 0.5f)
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
                    }
                }
            }
        }
        return ClosesNode;
        

    }






}
