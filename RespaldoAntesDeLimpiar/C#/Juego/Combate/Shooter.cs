using UnityEngine;
using UnityEngine.UI;

public class Shooter : MonoBehaviour
{
    public Camera camara;
    public CambioNivel cambioNivel;
    public Monedas monedas;
    public GameObject bala;
    public Text textoBalas;

    public float danio = 20f;
    public float danioEspalda = 25f;
    public float velocidadBala = 30f;
    public float distanciaMaxima = 1000f;
    public int puntosPorImpacto = 10;
    public int capacidad = 8;
    public float tiempoRecarga = 1.5f;
    public float tiempoEntreDisparos = 0.25f;

    private int balas;
    private bool recargando = false;
    private float tiempoParaRecargar = 0f;
    private float tiempoParaDisparar = 0f;

    private void Start()
    {
        Reiniciar();
    }

    private void Update()
    {
        if (tiempoParaDisparar > 0f)
        {
            tiempoParaDisparar = tiempoParaDisparar - Time.deltaTime;
        }

        if (recargando)
        {
            tiempoParaRecargar = tiempoParaRecargar - Time.deltaTime;
            if (tiempoParaRecargar <= 0f)
            {
                recargando = false;
                balas = capacidad;
            }
        }

        ActualizarTexto();
    }

    public void Reiniciar()
    {
        balas = capacidad;
        recargando = false;
        tiempoParaDisparar = 0f;
        ActualizarTexto();
    }

    public void Disparar()
    {
        if (!cambioNivel.EnCombate() || Time.timeScale == 0f)
        {
            return;
        }

        if (recargando || tiempoParaDisparar > 0f)
        {
            return;
        }

        if (balas <= 0)
        {
            Recargar();
            return;
        }

        balas--;
        tiempoParaDisparar = tiempoEntreDisparos;

        Ray rayo = camara.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        Vector3 salida = camara.transform.position + camara.transform.forward * 0.05f;
        ProyectilSimple proyectil = CrearBala(salida);

        RaycastHit golpe;
        if (Physics.Raycast(rayo, out golpe, distanciaMaxima))
        {
            Personaje enemigo = golpe.collider.GetComponentInParent<Personaje>();
            if (enemigo != null && enemigo.equipo == Equipo.Enemigo && !enemigo.EstaMuerto())
            {
                proyectil.Lanzar(null, enemigo, null, CalcularDanio(enemigo));
                monedas.SumarPuntos(puntosPorImpacto);
            }
            else
            {
                proyectil.LanzarAPunto(golpe.point);
            }
        }
        else
        {
            proyectil.LanzarAPunto(rayo.origin + rayo.direction * distanciaMaxima);
        }

        if (balas <= 0)
        {
            Recargar();
        }
    }

    public void Recargar()
    {
        if (recargando || balas == capacidad)
        {
            return;
        }

        recargando = true;
        tiempoParaRecargar = tiempoRecarga;
    }

    private ProyectilSimple CrearBala(Vector3 salida)
    {
        GameObject nueva = Instantiate(bala, salida, Quaternion.identity);
        ProyectilSimple proyectil = nueva.GetComponent<ProyectilSimple>();
        proyectil.velocidad = velocidadBala;
        return proyectil;
    }

    private float CalcularDanio(Personaje enemigo)
    {
        Vector3 haciaCamara = camara.transform.position - enemigo.transform.position;
        haciaCamara.y = 0f;

        if (Vector3.Dot(enemigo.transform.forward, haciaCamara.normalized) < 0f)
        {
            return danioEspalda;
        }
        return danio;
    }

    private void ActualizarTexto()
    {
        if (textoBalas == null)
        {
            return;
        }

        if (recargando)
        {
            textoBalas.text = "Recargando...";
        }
        else
        {
            textoBalas.text = "Balas: " + balas + "/" + capacidad;
        }
    }
}
