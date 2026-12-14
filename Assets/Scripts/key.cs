using UnityEngine;

public class key : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            inventario inventario = other.GetComponentInParent<inventario>();

            if (inventario != null)
            {
                inventario.tieneLlave = true;
                Destroy(gameObject);

                Debug.Log("Has conseguido la llave");
            }
        }
    }
}
