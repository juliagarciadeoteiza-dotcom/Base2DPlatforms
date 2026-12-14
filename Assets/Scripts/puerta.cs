using UnityEngine;

public class puerta : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            inventario inventario = other.GetComponentInParent<inventario>();

            if (inventario != null && inventario.tieneLlave)
            {
                Debug.Log("Puerta abierta");

                Destroy(gameObject);
            }
            else
            {
                Debug.Log("Necesitas una llave");
            }
        }
    }
}
