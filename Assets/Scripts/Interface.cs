using System;
using System.Runtime.InteropServices;
using UnityEngine;


public interface ICharger
{

}
public interface ICollectable
{
    
}

public interface IBuild
{
    public void AddToBuild();
    public bool IsBuildDone();
}

public interface IBreak
{

}

public interface ICollectionPile
{

}

public static class Iinterface
{

    private const string Charger = "ICharger";
    private const string Collectable = "ICollectable";

    private const string CollectionPile = "ICollectionPile";

    private const string Build = "IBuild";

    private const string Break = "IBreak";


    public static bool GetInterfaceOnObject(string interfacetype,GameObject check)
    {
        switch (interfacetype)
        {
            
            case Charger:
                if (check.TryGetComponent(out ICharger c1))
                    return true;
                return false;


            case Collectable:
                if (check.TryGetComponent(out ICollectable c2))
                    return true;
                return false;

            case CollectionPile:
                if (check.TryGetComponent(out ICollectionPile c3))
                    return true;
                return false;

            case Build:
                if (check.TryGetComponent(out IBuild c4))
                    return true;
                return false;

            case Break:
                if (check.TryGetComponent(out IBreak c5))
                    return true;
                return false;
        }
        Debug.LogWarning("that type of Interface Dose not exist");
        return false;
    }
}
