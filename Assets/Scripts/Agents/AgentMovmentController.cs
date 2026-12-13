using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class AgentMovmentController : MonoBehaviour
{
    [SerializeField] Node moveToNode;
    [SerializeField] Node StartToNode;
    [SerializeField] float speed;
    [SerializeField] NodeManager _nodeManager;

    


    void Start()
    {
        //MoveToNode(moveToNode);
    }

    private void FixedUpdate()
    {
        //MoveToNode(moveToNode);
    }
    [ContextMenu("Move To Node")]
    private void test()
    {
        MoveToNode(moveToNode);
    }
    private void MoveToNode(Node endNode)
    {
        List<Node> path = _nodeManager.FindPathToNode(StartToNode,endNode);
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






}
