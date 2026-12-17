
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Node : MonoBehaviour
{
    public int gridX;
    public int gridY;

    public bool IsWall;
    public Vector3 positions;

    public Node[] connetedNodes;
    public Node parent;

    public bool isOpen;
    public bool isClosed;

    public float Gcost;
    public float Hcost;
    public float Fcost;

    private Vector3[] AllDir = { Vector3.forward, Vector3.back, Vector3.right, Vector3.left };


    private CapsuleCollider nodeCollider;

    [SerializeField] float _findConnetedRadius;

    public LayerMask layerMask;

    
    private void Awake()
    {
        positions = transform.position;
        nodeCollider = gameObject.GetComponent<CapsuleCollider>();
    }
    
    public void FindNodeParents(int Max)
    {

        nodeCollider = gameObject.GetComponent<CapsuleCollider>();
        Vector3 center = transform.position;
        float radius = _findConnetedRadius;
        List<Node> nodes = new List<Node>();

        Collider[] alloverlapColliders = Physics.OverlapSphere(center, radius);
        alloverlapColliders.Reverse();

        int Loops = 0;
        

        foreach (Collider collider in alloverlapColliders)
        {
            if (Loops >= Max) break;
            
            if (collider.gameObject.layer == 6)
            {
                if (collider.gameObject == this.gameObject) continue;
                if (collider.TryGetComponent(out Node node))
                {
                    Vector3 dir = (node.transform.position - transform.position).normalized;

                    if (!Physics.Raycast(gameObject.transform.position, dir, out RaycastHit hit, 15, layerMask))
                    {
                        nodes.Add(node);
                        Loops++;
                        //Debug.Log(hit.transform.name);

                    }

                    //index++;
                }
            }
        }
        connetedNodes = nodes.ToArray();

    }
    [ContextMenu("Find Conneted Node")]
    public void FindNodeParents()
    {
        int Max = 1;
        int Loops = 0;
        nodeCollider = gameObject.GetComponent<CapsuleCollider>();
        Vector3 center = transform.position;
        float radius = _findConnetedRadius;
        List<Node> nodes = new List<Node>();

        Collider[] alloverlapColliders = Physics.OverlapSphere(center, radius);
        alloverlapColliders.Reverse();


        foreach (Collider collider in alloverlapColliders)
        {
            if (Loops >= Max) break;

            if (collider.gameObject.layer == 6)
            {
                if (collider.gameObject == this.gameObject) continue;
                if (collider.TryGetComponent(out Node node))
                {
                    Vector3 dir = (node.transform.position - transform.position).normalized;

                    if (!Physics.Raycast(gameObject.transform.position, dir, out RaycastHit hit, 15, layerMask))
                    {
                        nodes.Add(node);
                        Loops++;
                        //Debug.Log(hit.transform.name);

                    }

                    //index++;
                }
            }
        }
        connetedNodes = nodes.ToArray();

    }

    public void SendOutPath()
    {

        

    }










    public float CalculateFCost()
    {
        Fcost = Gcost + Hcost;
        return Fcost;
    }

    public void ResetSearch()
    {
        Gcost = float.MaxValue;
        Hcost = 0;
        Fcost = float.MaxValue;
        isOpen = false;
        isClosed = false;
        parent = null;
    }


    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawSphere(transform.position, 1);

        foreach(Node node in connetedNodes)
        {
            if (node == null) continue;
            //Vector3 dir = (node.transform.position - transform.position).normalized;
            //Gizmos.DrawRay(transform.position, dir);
            Gizmos.DrawLine(transform.position, node.transform.position);
        }
    }


    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawSphere(transform.position, 1);

        foreach (Node node in connetedNodes)
        {
            if (node == null) continue;
            //Vector3 dir = (node.transform.position - transform.position).normalized;
            //Gizmos.DrawRay(transform.position, dir);
            Gizmos.DrawLine(transform.position, node.transform.position);
        }
    }

    

}
