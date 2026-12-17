using UnityEngine;

[CreateAssetMenu(menuName = "Personajes/Datos Personaje")]
public class DatosPersonaje : ScriptableObject
{
    [Header("Identidad")]
    public TipoPersonaje tipo;
    public TipoPersonaje aguantaContra;

    [Header("Estadisticas")]
    public float vida;
    public float ataque;
    public float aguante;
    public float velocidadMovimiento;
    public float distanciaAtaque;
    public float rangoVision;
    public float velocidadAtaque;

    [Header("Ataque a distancia")]
    public GameObject proyectil;

    [Header("Dinero")]
    public int coste;
    public int recompensa;
}
