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

        MostrarSoloEnCombate(enCombate);
        EscribirTextos(horda, enCombate);
        AvisarCambioDeRonda(horda, enCombate);
    }

    private void MostrarSoloEnCombate(bool enCombate)
    {
        foreach (GameObject objeto in soloEnCombate)
        {
            objeto.SetActive(enCombate);
        }
    }

    private void EscribirTextos(Horda horda, bool enCombate)
    {
        int nivel = cambioNivel.Nivel() + 1;
        int totalNiveles = cambioNivel.TotalNiveles();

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
    }

    private void AvisarCambioDeRonda(Horda horda, bool enCombate)
    {
        if (!enCombate)
        {
            ultimaRonda = 0;
            return;
        }

        if (horda.RondaActual() == ultimaRonda)
        {
            return;
        }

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

    private string FormatearTiempo(float segundos)
    {
        int enteros = Mathf.Max(0, Mathf.FloorToInt(segundos));
        int minutos = enteros / 60;
        int resto = enteros % 60;
        return minutos.ToString("00") + ":" + resto.ToString("00");
    }
}
