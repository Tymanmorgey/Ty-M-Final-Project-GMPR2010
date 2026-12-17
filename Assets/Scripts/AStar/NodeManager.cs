using System.Collections.Generic;
using UnityEngine;

public class NodeManager : MonoBehaviour
{
    [SerializeField] int MaxConnection;
    
    public List<Node> CurrentPath;
    

    private AStar _aStar;

    private void Awake()
    {
        
        _aStar = new AStar(this);
        FindNodeParents();
    }
    //private void Start()
    //{
        
    //}

    [ContextMenu("Run All Nodes Find Conneted Node")]
    public void FindNodeParents()
    {
        
        int Count = gameObject.transform.childCount;
        

        for(int i = 0; i < Count; i++)
        {
            if(transform.GetChild(i).TryGetComponent(out Node node))
            {
                node.FindNodeParents(MaxConnection);
            }
            
        }
        Debug.Log("Find All Conneted Nodes Done");
    }


    public List<Node> FindPathToNode(Node firstNode,Node LastNode)
    {
        CurrentPath.Clear();
        CurrentPath = _aStar.FindPath(firstNode, LastNode);
        return CurrentPath;
    }

    public void ResetNodesSearch()
    {
        
        int Count = gameObject.transform.childCount;

        for (int i = 0; i < Count; i++)
        {

            if (transform.GetChild(i).TryGetComponent(out Node node))
            {
                node.ResetSearch();
            }

        }
    }




}
