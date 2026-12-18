using System.Collections.Generic;
using System.ComponentModel;
using Unity.VisualScripting;
using UnityEngine;
using static Objective;

public class ALLObjective :MonoBehaviour
{

    public static ALLObjective Instance;

    public List<Objective> AllTheObjective = new List<Objective>();


    private void Awake()
    {
        if(Instance != null)
        {
            Destroy(Instance);
            return;
        }

        Instance = this;
    }


    public Objective FindObjective(ObjectiveType objectiveType)
    {
        foreach (Objective objective in AllTheObjective)
        {
            if (objective.ThisobjectiveType == objectiveType)
            {
                if(objective.TryGetComponent(out Objective component))
                {
                    if (!component.ObjectiveNode.isCantUse)
                    {
                        Debug.Log("Found");
                        return component;
                    }
                }
            }
        }
        return null;
    }

    public Objective FindObjective(ObjectiveType objectiveType, string InterfaceString)
    {
        foreach (Objective objective in AllTheObjective)
        {
            if (objective.ThisobjectiveType == objectiveType)
            {
                if (Iinterface.GetInterfaceOnObject(InterfaceString, objective.gameObject))
                {
                    if (objective.ObjectiveNode.isCantUse) continue;
                    
                    Debug.Log("Found");
                    return objective;
                    

                }
                
                
            }
        }
        return null;
    }


    public void addThisObjective(GameObject Objective)
    {
        if(Objective.TryGetComponent(out Objective ob))
        {
            AllTheObjective.Add(ob);
        }
    }

    public void RemoveThisObjective(GameObject Objective)
    {
        if (Objective.TryGetComponent(out Objective ob))
        {
            if(AllTheObjective.Contains(ob))
                AllTheObjective.Remove(ob);
        }
    }

}
