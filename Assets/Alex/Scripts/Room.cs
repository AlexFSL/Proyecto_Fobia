using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Room : MonoBehaviour
{
    [HideInInspector]
    public List<Connector> connectors;
    public BoxCollider roomBounds;

    void Awake()
    {
        connectors = transform.GetComponentsInChildren<Connector>().ToList();
        //Debug.Log("Una sala tiene " + connectors.Count + " conectores");
    }
    public List<Connector> GetOpenConnectors()
    {
        List<Connector> open = new();
        foreach(Connector connector in connectors)
            if (!connector.isConnected) open.Add(connector); 

        return open;
    }

}
