using UnityEngine;
using Vuforia;

public class UIImagenPerdida : MonoBehaviour
{
    [Header("Paneles")]
    [SerializeField] private GameObject Perdida;
    [SerializeField] private GameObject Juego;
    [SerializeField] private GameObject Pausa;

    [Header("Imagenes de Vuforia")]
    [SerializeField] private ObserverBehaviour[] Imagenes;

    private bool pausado = false;

    private void Start()
    {
        Hide(Perdida);
    }

    private void Update()
    {
        if (Pausa.activeSelf)
        {
            return;
        }

        if (DebePausar())
        {
            if (!pausado) Pausar();
        }
        else
        {
            if (pausado) Reanudar();
        }
    }

    private bool DebePausar()
    {
        return Juego.activeSelf && !SeVeAlgunaImagen();
    }

    private bool SeVeAlgunaImagen()
    {
        foreach (ObserverBehaviour imagen in Imagenes)
        {
            if (imagen != null && imagen.TargetStatus.Status == Status.TRACKED)
            {
                return true;
            }
        }
        return false;
    }

    private void Pausar()
    {
        pausado = true;
        Show(Perdida);
        Time.timeScale = 0f;
    }

    private void Reanudar()
    {
        pausado = false;
        Hide(Perdida);
        Time.timeScale = 1f;
    }

    private void Show(GameObject panel)
    {
        panel.SetActive(true);
    }

    private void Hide(GameObject panel)
    {
        panel.SetActive(false);
    }
}
