using UnityEngine;
using UnityEngine.UI;

public class Torre : MonoBehaviour
{
    [Header("Vida")]
    [SerializeField] private float vidaMaxima;
    private float vidaActual;

    [Header("UI (TablaVida)")]
    [SerializeField] private Image barraVida;
    [SerializeField] private Text textoVida;

    [Header("UI Manager")]
    [SerializeField] private UIManager manager;

    private void Start()
    {
        Restaurar();
    }

    public void RecibirDanio(float cantidad)
    {
         if (vidaActual <= 0f)
        {
            return;
        }
        vidaActual = vidaActual - cantidad;
        if (vidaActual < 0f)
        {
            vidaActual = 0f;
        }
       

        ActualizarUI();
        Debug.Log(name + " recibio " + cantidad + " de dano. Vida: " + vidaActual + "/" + vidaMaxima);

        if (vidaActual <= 0f)
        {
            manager.MostrarDerrota();
        }
        else
        {
            manager.AtacandoTorre();
        }
    }

    public void Restaurar()
    {
        vidaActual = vidaMaxima;
        ActualizarUI();
    }

    public bool EstaViva()
    {
        return vidaActual > 0f;
    }

    private void ActualizarUI()
    {
        barraVida.fillAmount = vidaActual / vidaMaxima;
        textoVida.text = "Torre: " + vidaActual + "/" + vidaMaxima;
    }

    [ContextMenu("Probar: recibir 50 de dano")]
    private void ProbarDanio()
    {
        RecibirDanio(50f);
    }
}
