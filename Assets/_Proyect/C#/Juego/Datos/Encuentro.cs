using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class Encuentro
{
    public string nombre = "Encuentro";
    public PatronAparicion patron = PatronAparicion.SobreLaImagen;
    [Tooltip("Tiempo limite en segundos para ganar el encuentro.")]
    public float tiempoLimite = 90f;
    public List<GrupoEnemigos> grupos = new List<GrupoEnemigos>();
}

[Serializable]
public class GrupoEnemigos
{
    [Tooltip("Indice dentro de la lista de enemigos del GestorJuego.")]
    public int tipoEnemigo = 0;
    public int cantidad = 3;
    [Tooltip("Segundos desde que empieza el encuentro.")]
    public float retrasoInicial = 2f;
    [Tooltip("Segundos entre cada enemigo del grupo.")]
    public float intervalo = 2f;

    public GrupoEnemigos() { }

    public GrupoEnemigos(int tipo, int cantidad, float retraso, float intervalo)
    {
        tipoEnemigo = tipo;
        this.cantidad = cantidad;
        retrasoInicial = retraso;
        this.intervalo = intervalo;
    }
}
