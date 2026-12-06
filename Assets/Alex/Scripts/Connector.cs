using UnityEngine;

public class Connector : MonoBehaviour
{
    [HideInInspector]
    public bool isConnected = false;
    void OnGizmoDraw()
    {
        Gizmos.color = isConnected? Color.red: Color.blue;
        Gizmos.DrawLine(transform.position,transform.forward*1.5f);
        Gizmos.DrawSphere(transform.position, 0.2f);
    }
}
