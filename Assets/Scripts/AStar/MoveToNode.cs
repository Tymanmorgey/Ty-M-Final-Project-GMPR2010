using UnityEngine;

public class MoveToNode : MonoBehaviour
{
    [SerializeField] Node moveTo;
    [SerializeField] float speed;


    private void Update()
    {

        MoveToNodemove();
    }

    private void MoveToNodemove()
    {

        float step = speed * Time.deltaTime; 

        transform.position = Vector3.MoveTowards(transform.position,moveTo.positions, step);
    }


}
