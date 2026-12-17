using UnityEngine;
using UnityEngine.UI;

public class UIRonda : MonoBehaviour
{
    public CambioNivel cambioNivel;
    public UIManager manager;

    public Text textoObjetivo;
    public Text textoTiempo;
    public Text textoNivel;
    public Text textoEnemigos;

    public GameObject[] soloEnCombate;

    private int ultimaRonda = 0;

    private void Update()
    {
        Horda horda = cambioNivel.HordaActual();
        bool enCombate = cambioNivel.EnCombate();
        int nivel = cambioNivel.Nivel() + 1;
        int totalNiveles = cambioNivel.TotalNiveles();

        foreach (GameObject objeto in soloEnCombate)
        {
            objeto.SetActive(enCombate);
        }

        if (enCombate)
        {
            textoObjetivo.text = horda.nombre + " - Ronda " + horda.RondaActual() + "/" + horda.TotalRondas();
        }
        else
        {
            textoObjetivo.text = "Busca: " + horda.nombre + " (" + nivel + "/" + totalNiveles + ")";
        }

        textoTiempo.text = "Siguiente ronda: " + FormatearTiempo(horda.TiempoRonda());
        textoNivel.text = "Nivel: " + nivel + "/" + totalNiveles;
        textoEnemigos.text = "Enemigos: " + horda.EnemigosVivos();

        if (!enCombate)
        {
            ultimaRonda = 0;
        }
        else if (horda.RondaActual() != ultimaRonda)
        {
            ultimaRonda = horda.RondaActual();
            if (ultimaRonda == horda.TotalRondas())
            {
                manager.MostrarMensaje("Ultima ronda " + ultimaRonda + "/" + horda.TotalRondas());
            }
            else
            {
                manager.MostrarMensaje("Ronda " + ultimaRonda + "/" + horda.TotalRondas());
            }
        }
    }

    private string FormatearTiempo(float segundos)
    {
        int enteros = Mathf.Max(0, Mathf.FloorToInt(segundos));
        int minutos = enteros / 60;
        int resto = enteros % 60;
        return minutos.ToString("00") + ":" + resto.ToString("00");
    }
}
