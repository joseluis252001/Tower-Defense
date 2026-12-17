using UnityEngine;

public class UIPausa : MonoBehaviour
{
    [Header("Paneles")]
    [SerializeField] private GameObject Pausa;
    [SerializeField] private GameObject Juego;
    [SerializeField] private GameObject Menu;

    [Header("Para reiniciar la partida")]
    [SerializeField] private UIManager manager;

    public void Pausar()
    {
        Show(Pausa);
        Time.timeScale = 0f;
    }

    public void CerrarPausa()
    {
        Hide(Pausa);
        Time.timeScale = 1f;
    }

    public void VolverAMenu()
    {
        Hide(Pausa);
        Hide(Juego);
        Show(Menu);
        manager.ReiniciarPartida();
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