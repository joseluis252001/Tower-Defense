using UnityEngine;

public class Proyectil : MonoBehaviour
{
    private EntidadCombate objetivo;
    private EntidadCombate atacante;
    private Bando bandoAtacante;
    private float danio;
    private float velocidad;
    private float radioArea;
    private Vector3 destino;
    private float vidaRestante;

    public void Configurar(EntidadCombate elAtacante, EntidadCombate elObjetivo, float elDanio, float radioDelArea, float laVelocidad)
    {
        atacante = elAtacante;
        bandoAtacante = elAtacante.bando;
        objetivo = elObjetivo;
        danio = elDanio;
        radioArea = radioDelArea;
        velocidad = laVelocidad;
        destino = elObjetivo.CentroLocal();
        vidaRestante = 4f;
    }

    private void Update()
    {
        if (!GestorJuego.instancia.CombateActivo()) return;

        vidaRestante -= Time.deltaTime;
        if (vidaRestante <= 0f)
        {
            GetComponent<ObjetoReutilizable>().Guardar();
            return;
        }

        if (objetivo != null && objetivo.EstaVivo()) destino = objetivo.CentroLocal();

        transform.localPosition = Vector3.MoveTowards(transform.localPosition, destino, velocidad * Time.deltaTime);
        if (Vector3.Distance(transform.localPosition, destino) < 0.01f) Impactar();
    }

    private void Impactar()
    {
        if (radioArea > 0f)
        {
            DanioEnArea();
        }
        else if (objetivo != null && objetivo.EstaVivo())
        {
            objetivo.RecibirDanio(danio, atacante);
        }

        GetComponent<ObjetoReutilizable>().Guardar();
    }

    private void DanioEnArea()
    {
        Vector3 centro = new Vector3(destino.x, 0f, destino.z);
        foreach (EntidadCombate entidad in EntidadCombate.Todas.ToArray())
        {
            if (entidad.bando == bandoAtacante || !entidad.EstaVivo()) continue;
            if (entidad.transform.parent != transform.parent) continue;
            if (Vector3.Distance(entidad.PosicionPlano(), centro) <= radioArea + entidad.radio) entidad.RecibirDanio(danio, atacante);
        }
    }
}
