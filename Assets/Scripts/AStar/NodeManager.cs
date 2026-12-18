using System.Collections.Generic;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class NodeManager : MonoBehaviour
{

    public static NodeManager _instance;
    [SerializeField] int MaxConnection;
    
    public List<Node> CurrentPath;

    public List<Node> ExtraNodes = new List<Node>();
    

    private AStar _aStar;

    private void Awake()
    {
        if(_instance != null)
        {
            Destroy(gameObject);
            return;
        }

        _instance = this;
        
        _aStar = new AStar(this);
        //FindNodeParents();
    }
    private void Start()
    {
        FindNodeParents();
    }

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
        for(int i = 0; i < ExtraNodes.Count; i++)
        {
            ExtraNodes[i].FindNodeParents(MaxConnection);
        }
        //foreach(Node node in ExtraNodes)
        //{
        //    node.FindNodeParents(MaxConnection);
        //}
        Debug.Log("Find All Conneted Nodes Done");
    }


    public List<Node> FindPathToNode(Node firstNode,Node LastNode)
    {
        //CurrentPath.Clear();
        //CurrentPath = _aStar.FindPath(firstNode, LastNode);
        //return CurrentPath;
        return _aStar.FindPath(firstNode, LastNode);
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
        for (int i = 0; i < ExtraNodes.Count; i++)
        {
            ExtraNodes[i].ResetSearch();
        }
        //foreach (Node node in ExtraNodes)
        //{
        //    node.ResetSearch();
        //}
    }

    public void addNode(Node node)
    {
        //if (ExtraNodes.Count == 0) return;
        if (ExtraNodes.Contains(node)) return;

        ExtraNodes.Add(node);
        //node.transform.parent = gameObject.transform;
    }




}
