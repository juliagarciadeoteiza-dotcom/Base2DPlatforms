using UnityEngine;

public class PlayerRespawn : MonoBehaviour
{
    private Vector3 puntoGuardado;
    private Rigidbody2D rb;

    void Start()
    {
        puntoGuardado = transform.position;
        rb = GetComponent<Rigidbody2D>();
    }

    public void GuardarCheckpoint(Vector3 posicion)
    {
        puntoGuardado = posicion;
        Debug.Log("Posición guardada: " + puntoGuardado);
    }

    public void Respawn()
    {
        transform.position = puntoGuardado;

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
        }
    }
}
