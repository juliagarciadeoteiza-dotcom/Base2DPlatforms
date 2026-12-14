using TMPro;
using UnityEngine;

public class Temporizador : MonoBehaviour
{
    public float tiempo = 60f;
    public TMP_Text textoTiempo;
    public GameObject panelDerrota;

    void Update()
    {
        if (tiempo > 0)
        {
            tiempo -= Time.deltaTime;

            int minutos = Mathf.FloorToInt(tiempo / 60);
            int segundos = Mathf.FloorToInt(tiempo % 60);

            textoTiempo.text = string.Format("{0:00}:{1:00}", minutos, segundos);
        }
        else
        {
            tiempo = 0;
            textoTiempo.text = "00:00";

            panelDerrota.SetActive(true);

            Time.timeScale = 0f;
        }
    }

    public void AñadirTiempo(float segundos)
    {
        tiempo += segundos;
    }
}