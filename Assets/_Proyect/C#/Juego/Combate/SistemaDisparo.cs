using UnityEngine;

public class SistemaDisparo : MonoBehaviour
{
    [Header("Disparo")]
    public float danioDisparo = 25f;
    public float tiempoEntreDisparos = 0.25f;
    [Tooltip("Ayuda para apuntar en el celular (metros).")]
    public float radioAyudaApuntado = 0.012f;
    public float distanciaMaxima = 10f;

    [Header("Municion")]
    public int capacidadCargador = 8;
    public float tiempoRecarga = 1.5f;

    [Header("Puntuacion")]
    public int puntosPorImpacto = 10;
    public int puntosPorEliminacion = 50;

    public int municionActual;
    public bool recargando;
    public float progresoRecarga;
    public int puntuacion;

    private float temporizadorDisparo;
    private float temporizadorRecarga;
    private Camera camara;

    private void Awake()
    {
        municionActual = capacidadCargador;
    }

    public void Reiniciar(bool reiniciarPuntuacion)
    {
        municionActual = capacidadCargador;
        recargando = false;
        progresoRecarga = 0f;
        if (reiniciarPuntuacion)
        {
            puntuacion = 0;
        }
    }

    private void Update()
    {
        if (temporizadorDisparo > 0f) temporizadorDisparo -= Time.deltaTime;

        if (recargando && GestorJuego.instancia.CombateActivo())
        {
            temporizadorRecarga -= Time.deltaTime;
            progresoRecarga = 1f - Mathf.Clamp01(temporizadorRecarga / tiempoRecarga);
            if (temporizadorRecarga <= 0f)
            {
                recargando = false;
                municionActual = capacidadCargador;
                progresoRecarga = 0f;
            }
        }
    }

    public void Recargar()
    {
        if (recargando || municionActual == capacidadCargador) return;
        if (!GestorJuego.instancia.CombateActivo()) return;
        recargando = true;
        temporizadorRecarga = tiempoRecarga;
        progresoRecarga = 0f;
    }

    public void Disparar()
    {
        GestorJuego gestor = GestorJuego.instancia;
        if (!gestor.CombateActivo()) return;

        if (recargando) return;
        if (municionActual <= 0)
        {
            gestor.interfaz.MostrarMensaje("Sin municion. Recarga", 1.2f);
            Recargar();
            return;
        }
        if (temporizadorDisparo > 0f) return;

        if (camara == null) camara = Camera.main;

        temporizadorDisparo = tiempoEntreDisparos;
        municionActual--;

        Ray rayo = camara.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        Unidad enemigo = BuscarEnemigoEnRayo(rayo, out Vector3 puntoImpacto);

        Vector3 origen = camara.transform.position + camara.transform.forward * 0.05f - camara.transform.up * 0.03f;

        if (enemigo != null)
        {
            puntuacion += puntosPorImpacto;
            enemigo.RecibirDanio(danioDisparo, null);
            ConstructorEfectos.CrearDireccionBala(origen, puntoImpacto, new Color(1f, 0.9f, 0.3f));
        }
        else
        {
            ConstructorEfectos.CrearDireccionBala(origen, camara.transform.position + rayo.direction * 1.5f, new Color(1f, 1f, 1f, 0.6f));
        }

        if (municionActual <= 0) Recargar();
    }

    public void RegistrarEliminacion(bool porJugador)
    {
        int puntos = porJugador ? puntosPorEliminacion : puntosPorEliminacion / 2;
        puntuacion += puntos;
    }

    public void SumarPuntos(int puntos)
    {
        puntuacion += puntos;
    }

    private Unidad BuscarEnemigoEnRayo(Ray rayo, out Vector3 punto)
    {
        punto = rayo.origin + rayo.direction * 1.5f;
        RaycastHit[] impactos = Physics.SphereCastAll(rayo, radioAyudaApuntado, distanciaMaxima, ~0, QueryTriggerInteraction.Collide);

        Unidad mejor = null;
        float mejorDistancia = float.MaxValue;
        foreach (RaycastHit impacto in impactos)
        {
            Unidad unidad = impacto.collider.GetComponentInParent<Unidad>();
            if (unidad == null || unidad.bando != Bando.Enemigo || !unidad.EstaVivo()) continue;
            if (impacto.distance < mejorDistancia)
            {
                mejorDistancia = impacto.distance;
                mejor = unidad;
                punto = impacto.point == Vector3.zero ? impacto.collider.bounds.center : impacto.point;
            }
        }
        return mejor;
    }
}
