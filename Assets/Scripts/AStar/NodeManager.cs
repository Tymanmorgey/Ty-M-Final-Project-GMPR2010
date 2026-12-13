using System.Collections.Generic;
using UnityEngine;

public class NodeManager : MonoBehaviour
{
    private Transform thisTransfrom;

    private AStar _aStar;

    private void Awake()
    {
        _aStar = new AStar();
    }

    [ContextMenu("Run All Nodes Find Conneted Node")]
    public void FindNodeParents()
    {
        thisTransfrom = transform;
        int Count = gameObject.transform.childCount;

        for(int i = 0; i < Count; i++)
        {
            if(transform.GetChild(i).TryGetComponent(out Node node))
            {
                node.FindNodeParents();
            }
            
        }
        Debug.Log("Find All Conneted Nodes Done");
    }


    public List<Node> FindPathToNode(Node firstNode,Node LastNode)
    {
        return _aStar.FindPath(firstNode, LastNode);
    }


    

}
