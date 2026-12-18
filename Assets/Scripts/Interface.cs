using System;
using System.Runtime.InteropServices;
using UnityEngine;


public interface ICharger
{

}
public interface ICollectable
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


    public static bool GetInterfaceOnObject(string interfacetype,GameObject check)
    {
        switch (interfacetype)
        {
            
            case Charger:
                if (check.TryGetComponent(out ICharger component))
                    return true;
                return false;


            case Collectable:
                if (check.TryGetComponent(out ICollectable component1))
                    return true;
                return false;

            case CollectionPile:
                if (check.TryGetComponent(out ICollectionPile component2))
                    return true;
                return false;
        }
        Debug.LogWarning("that type of Interface Dose not exist");
        return false;
    }
}
