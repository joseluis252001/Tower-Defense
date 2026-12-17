using UnityEngine;

public class UIMenu : MonoBehaviour
{
    [Header("UICanvas")]
    [SerializeField] private GameObject Menu;
    [SerializeField] private GameObject Juego;
    [SerializeField] private GameObject Instrucciones;

    private void Start()
    {
        Show(Menu);
        Hide(Juego);
        Hide(Instrucciones);
    }

    public void Jugar()
    {
        Hide(Menu);
        Show(Juego);
    }
    public void AbrirInstrucciones()
    {
        Hide(Menu);
        Show(Instrucciones);
    }

    public void CerrarInstrucciones()
    {
        Hide(Instrucciones);
        Show(Menu);
    }

    public void Salir()
    {
        Application.Quit(); 
    }

    public void Show(GameObject panel)
    {
        panel.SetActive(true);
    }

    public void Hide(GameObject panel)
    {
        panel.SetActive(false);
    }
}
