using UnityEngine;

public class Moneda : MonoBehaviour
{
    public Temporizador temporizador;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            temporizador.AñadirTiempo(10f);

            Destroy(gameObject);

            Debug.Log("+10 segundos");
        }
    }
}
