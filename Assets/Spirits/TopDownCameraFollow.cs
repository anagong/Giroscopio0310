using UnityEngine;

public class TopDownCameraFollow : MonoBehaviour
{
    public Transform target; //Sphere position
    public float heigth = 20f; // Distancia vertical
    public float smooth = 5f; // Quanto maior o valor, mais suave

    private Vector3 offset; // será usada para salvar o Y fix

    void Start()
    {
        offset = transform.position - target.position;
        offset.y = heigth;
    }

    void LateUpdate()
    {
        if (!target) return;

        Vector3 desiredPos = target.position + offset;
        desiredPos.y = heigth;

        transform.position = Vector3.Lerp(transform.position, desiredPos, Time.deltaTime * smooth);
    }
}
