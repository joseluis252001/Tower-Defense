using UnityEngine;

public class DireccionBala : MonoBehaviour
{
    private const float Duracion = 0.12f;
    private Vector3 inicio;
    private Vector3 fin;
    private float tiempo;

    public void Configurar(Vector3 desde, Vector3 hasta)
    {
        inicio = desde;
        fin = hasta;
        tiempo = 0f;
    }

    private void Update()
    {
        tiempo += Time.deltaTime;
        transform.position = Vector3.Lerp(inicio, fin, tiempo / Duracion);
        if (tiempo >= Duracion) GetComponent<ObjetoReutilizable>().Guardar();
    }
}
