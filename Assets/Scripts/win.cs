using UnityEngine;

public class win : MonoBehaviour
{
    public GameObject panelVictoria;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            panelVictoria.SetActive(true);

            Time.timeScale = 0f;
        }
    }
}