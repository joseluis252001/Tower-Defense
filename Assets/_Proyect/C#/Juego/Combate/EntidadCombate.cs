using System.Collections.Generic;
using UnityEngine;

public class EntidadCombate : MonoBehaviour
{
    public static List<EntidadCombate> Todas = new List<EntidadCombate>();

    [Header("Entidad de combate")]
    public Bando bando;
    public float vidaMaxima = 100f;
    public float vidaActual = 100f;
    [Tooltip("Radio del cuerpo, en anchos de imagen.")]
    public float radio = 0.025f;
    [Tooltip("Altura del centro del cuerpo (para apuntar proyectiles).")]
    public float alturaCentro = 0.06f;

    public BarraVida barraVida;

    public bool EstaVivo()
    {
        return vidaActual > 0f;
    }

    public Vector3 PosicionPlano()
    {
        Vector3 posicion = transform.localPosition;
        return new Vector3(posicion.x, 0f, posicion.z);
    }

    public Vector3 CentroLocal()
    {
        return transform.localPosition + Vector3.up * alturaCentro;
    }

    public void OnEnable()
    {
        Todas.Add(this);
    }

    public void OnDisable()
    {
        Todas.Remove(this);
    }

    public float DistanciaA(EntidadCombate otra)
    {
        return Vector3.Distance(PosicionPlano(), otra.PosicionPlano());
    }

    public float DistanciaBordeA(EntidadCombate otra)
    {
        return DistanciaA(otra) - radio - otra.radio;
    }

    public void RecibirDanio(float cantidad, EntidadCombate atacante)
    {
        if (!EstaVivo()) return;

        vidaActual = Mathf.Max(0f, vidaActual - cantidad);
        barraVida.Actualizar(vidaActual / vidaMaxima);

        Unidad unidad = GetComponent<Unidad>();
        BaseJugador torre = GetComponent<BaseJugador>();

        if (unidad != null) unidad.AlRecibirDanio(atacante);
        if (torre != null) torre.AlRecibirDanio();

        if (vidaActual <= 0f)
        {
            if (unidad != null) unidad.Morir(atacante);
            if (torre != null) torre.Morir();
        }
    }

    public EntidadCombate BuscarEnemigoCercano(float radioBusqueda)
    {
        EntidadCombate mejor = null;
        float mejorDistancia = radioBusqueda;

        for (int contador = 0; contador < Todas.Count; contador++)
        {
            EntidadCombate entidad = Todas[contador];
            if (entidad == this || entidad.bando == bando || !entidad.EstaVivo()) continue;
            if (!entidad.isActiveAndEnabled || entidad.transform.parent != transform.parent) continue;

            float distancia = DistanciaBordeA(entidad);
            if (distancia < mejorDistancia)
            {
                mejorDistancia = distancia;
                mejor = entidad;
            }
        }
        return mejor;
    }
}
