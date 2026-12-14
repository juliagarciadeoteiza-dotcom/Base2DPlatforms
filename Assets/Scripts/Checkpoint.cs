using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerRespawn respawn = other.GetComponentInParent<PlayerRespawn>();

            if (respawn != null)
            {
                Collider2D miCollider = GetComponent<Collider2D>();

                Vector3 posicion = miCollider.bounds.center;

                posicion.y += 0.7f;

                respawn.GuardarCheckpoint(posicion);

                Debug.Log("Checkpoint activado");
            }
        }
    }
}
