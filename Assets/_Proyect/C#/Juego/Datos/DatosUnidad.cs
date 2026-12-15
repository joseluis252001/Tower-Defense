using System;
using UnityEngine;

[Serializable]
public class DatosUnidad
{
    [Header("General")]
    public string nombre = "Unidad";
    public GameObject prefab;
    [Tooltip("Altura del modelo original (se mide sola si es 0).")]
    public float alturaModelo = 0f;
    [Tooltip("Altura de la unidad en el juego, en anchos de imagen.")]
    public float alturaEnJuego = 0.13f;

    [Header("Combate")]
    public float vida = 100f;
    public float danio = 10f;
    public float velocidad = 0.12f;
    public float rangoAtaque = 0.06f;
    public float rangoDeteccion = 0.3f;
    public float tiempoEntreAtaques = 1f;
    public TipoAtaque tipoAtaque = TipoAtaque.CuerpoACuerpo;
    [Tooltip("Si es mayor a 0, el proyectil hace daño en area.")]
    public float radioArea = 0f;
    public bool inmuneAlAturdimiento = false;

    [Header("Animaciones (nombres de estado del controlador)")]
    public string animacionMovimiento = "Caminar";
    public string animacionAtaque = "AtaqueEspada";

    [Header("Economia")]
    public int costo = 0;
    public int recompensa = 0;

    [Header("Aspecto")]
    public bool aplicarTinte = false;
    public Color colorTinte = Color.white;
    public Color colorProyectil = Color.yellow;
}
