using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    [Header("Paneles")]
    [SerializeField] private GameObject Juego;
    [SerializeField] private GameObject AsaltoCompletado;
    [SerializeField] private GameObject Derrota;
    [SerializeField] private GameObject Victoria;
    [SerializeField] private GameObject Mensaje;

    [Header("Mensaje")]
    [SerializeField] private Text TextoMensaje;
    [SerializeField] private float duracionMensaje;

    private float tiempoMensaje = 0f;

    private void Start()
    {
        Hide(AsaltoCompletado);
        Hide(Derrota);
        Hide(Victoria);
        Hide(Mensaje);
    }

    private void Update()
    {
        if (tiempoMensaje > 0f)
        {
            ContarTiempoDelMensaje();
        }
    }

    private void ContarTiempoDelMensaje()
    {
        tiempoMensaje -= Time.unscaledDeltaTime;
        if (tiempoMensaje <= 0f)
        {
            Hide(Mensaje);
        }
    }

    public void MostrarAsaltoCompletado()
    {
        Hide(Mensaje);
        Show(AsaltoCompletado);
    }

    public void MostrarDerrota()
    {
        Hide(Mensaje);
        Show(Derrota);
    }

    public void MostrarVictoria()
    {
        Hide(Mensaje);
        Hide(Juego);
        Show(Victoria);
    }

    public void AtacandoTorre()
    {
        MostrarMensaje("");
    }

    public void MostrarMensaje(string texto)
    {
        if (TextoMensaje != null) TextoMensaje.text = texto;
        Show(Mensaje);
        tiempoMensaje = duracionMensaje;
    }

    public void CerrarPaneles()
    {
        Hide(AsaltoCompletado);
        Hide(Derrota);
        Hide(Victoria);
        Hide(Mensaje);
    }

    public void ReiniciarPartida()
    {
        Time.timeScale = 1f;
        CerrarPaneles();
        Personaje[] personajes = FindObjectsByType<Personaje>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        foreach (Personaje personaje in personajes)
        {
            personaje.gameObject.SetActive(false);
        }
        Torre[] torres = FindObjectsByType<Torre>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        foreach (Torre torre in torres)
        {
            torre.Restaurar();
        }
        Horda[] hordas = FindObjectsByType<Horda>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        foreach (Horda horda in hordas)
        {
            horda.Detener();
        }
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
