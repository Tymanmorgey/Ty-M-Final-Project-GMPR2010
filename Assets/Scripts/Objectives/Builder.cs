using UnityEngine;

public class Builder : MonoBehaviour,IBuild
{
    [SerializeField] int MaxBuild = 10;

    public int buildProgress = 0;

    Objective objective;

    

    private void Start()
    {
        objective = GetComponent<Objective>();
    }

    public void AddToBuild()
    {
        buildProgress++;
    }

    public bool IsBuildDone()
    {
        if (buildProgress >= MaxBuild) return true;
        //objective.ObjectiveNode.isCantUse = true;
        return false;
        
    }



}
