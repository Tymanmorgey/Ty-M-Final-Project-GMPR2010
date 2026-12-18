using Mono.Cecil;
using System.Collections.Generic;
using UnityEngine;

public class Objective : MonoBehaviour
{
    public enum ObjectiveType { NONE,Collect,Break,Build,Charger}
    [Space]
    public ObjectiveType ThisobjectiveType = ObjectiveType.NONE;
    [Space]

    
    

    public Node ObjectiveNode;
    [SerializeField] float _findNodeRadius;
    public LayerMask layerMask;

    private Vector3 Location;
    
    public Vector3 GetLocation { get => Location; }



    private void Awake()
    {
        
    }
    void Start()
    {
        Location = gameObject.transform.position;
        if(ObjectiveNode == null)
            FindNode();
        ALLObjective.Instance.addThisObjective(gameObject);



    }


    

    public void FindNode()
    {
        //nodeCollider = gameObject.GetComponent<CapsuleCollider>();
        Vector3 center = transform.position;
        float radius = _findNodeRadius;
        List<Node> nodes = new List<Node>();

        Collider[] alloverlapColliders = Physics.OverlapSphere(center, radius);


        foreach (Collider collider in alloverlapColliders)
        {


            if (collider.gameObject.layer == 6)
            {
                if (collider.gameObject == this.gameObject) continue;
                if (collider.TryGetComponent(out Node node))
                {
                    ObjectiveNode = node;
                    break;
                    //Vector3 dir = (node.transform.position - transform.position).normalized;

                    //if (!Physics.Raycast(gameObject.transform.position, dir, out RaycastHit hit, 15, layerMask))
                    //{
                    //    ObjectiveNode = node;
                    //    break;


                    //    //Debug.Log(hit.transform.name);

                    //}

                    //index++;
                }
            }
        }

    }

    public void CantUsesNodeInPath(bool b)
    {
        // true means A* can't Uses this Node in pathFinding;
        ObjectiveNode.isCantUse = b;
    }
}
