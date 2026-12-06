using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor.Timeline.Actions;
using UnityEngine;
using UnityEngine.UIElements;

public class ProceduralGenerator : MonoBehaviour
{
    //Opciones
    public int seed = 12345;
    private System.Random rng;
    [Header("Configuration")]
    public int maxRooms = 1;
    public float maxSize = 10;
    public float minSize = 1;
    public int triesPerConnector = 5;
    //public List<Room> roomPrefabs;
    public Room roomPrefab; // Lo editamos en el código con min y max Size
    public LayerMask roomLayer;

    private List<Room> placedRooms = new();

    void Start()
    {
        rng = new System.Random(seed);
        if(maxRooms > 0)
            GenerateMap();
    }

    private void GenerateMap()
    {
        //Instanciar sala inicial
        Room firstRoom = Instantiate(roomPrefab, transform.position,transform.rotation, transform);
        placedRooms.Add(firstRoom);
        List<Connector> openConnectors = new(firstRoom.GetOpenConnectors());
        Debug.Log(openConnectors.Count);
        //Iterar creación de habitaciones hasta condición de salida
        while(placedRooms.Count < maxRooms && openConnectors.Count > 0)
        {

            int randomConnectorIndex = rng.Next(0,openConnectors.Count); 
            Debug.Log("Intentamos colocar habitación");
            bool roomPlaced = TryGenerateRoom(openConnectors[randomConnectorIndex]);
            openConnectors.RemoveAt(randomConnectorIndex);
            if (roomPlaced)
            {
                Room newRoom = placedRooms[^1]; // La última puesta
                openConnectors.AddRange(newRoom.GetOpenConnectors());
            }
        }
    }

    //Intenta generar otra habitación1
    //Si se tiene una lista de habitaciones, se comprueban todas las en orden aleatorio en busca de la primera viable.
    private bool TryGenerateRoom(Connector targetConnector)
    {
        Room room = Instantiate(roomPrefab, transform);
        int i = 0;
        bool isOverlapping = true;
        do
        {
            ResizeRoom(room);
            //Seleccionamos uno de sus conectores para hacer pivote y colocar la habitación junto al conector objetivo
            List<Connector> newConnectors = room.GetOpenConnectors();
            int connectorIndex = 0;
            // Intentamos todos los conectores
            do
            {
                Connector entryConnector = newConnectors[connectorIndex++];
                entryConnector.transform.SetParent(transform);
                room.transform.SetParent(entryConnector.transform);
                entryConnector.transform.SetPositionAndRotation(targetConnector.transform.position, targetConnector.transform.rotation * Quaternion.Euler(0,180f,0));
                room.transform.SetParent(transform);
                entryConnector.transform.SetParent(room.transform);

                Physics.SyncTransforms(); //Sincroniza transformaciones físicas antes de comprobar colisiones

                isOverlapping = CheckOverlap(room);
                if (!isOverlapping) // Todo bien
                {
                    targetConnector.isConnected = true;
                    entryConnector.isConnected = true;
                    placedRooms.Add(room);
                }
                else // Choca
                {
                    Debug.Log("La habitación Choca y se destruye");
                    Destroy(room); //Se limpia
                }

            } while(connectorIndex < newConnectors.Count && isOverlapping);
        }while(i < triesPerConnector && isOverlapping);
        return isOverlapping;
    }

    private void ResizeRoom(Room room)
    {
        float scaleX = (float) rng.NextDouble() * (maxSize-minSize) + minSize;
        float scaleZ = (float) rng.NextDouble() * (maxSize-minSize) + minSize;
        room.transform.localScale = new Vector3(scaleX, room.transform.localScale.y, scaleZ);

        // Hemos escalado todo el prefab de la habitación, incluidos los conectores, hay que revertir ese escalado para mantener la posición correcta
        Vector3 inverseScale = new(1f/scaleX, room.transform.localScale.y, 1f/scaleZ);
        foreach(Connector connector in room.connectors)
        {
            connector.transform.localScale = inverseScale;
        }
    }

    private bool CheckOverlap(Room room)
    {
        // Cogemos el collider de la habitación y lo ignoramos porque vamos a coger sus valores y rehacerlo pero solo que un 5% más pequeño
        BoxCollider bounds = room.roomBounds;
        Vector3 boundsCenterInWorldPosition = bounds.transform.TransformPoint(bounds.center);
        Vector3 boundsHalfSize = 0.5f * 0.95f * Vector3.Scale(bounds.size, bounds.transform.lossyScale);

        Collider[] hits = Physics.OverlapBox(boundsCenterInWorldPosition,boundsHalfSize, bounds.transform.rotation, roomLayer);

        bool hasOverlap = false;
        int i = 0;
        while (!hasOverlap && i < hits.Length)
        {
            if(hits[i++] != bounds) hasOverlap = true;
        }

        return hasOverlap;
    }

}
