using System.Collections.Generic;
using UnityEngine;

public class Personaje : MonoBehaviour
{
    public DatosPersonaje datos;
    public Equipo equipo;

    [Header("Solo enemigos")]
    public Torre torre;

    public static List<Personaje> todos = new List<Personaje>();

    private float vidaActual;
    private bool muerto = false;
    private bool yaMeAtacaron = false;
    private float tiempoParaAtacar = 0f;
    private float tiempoMuerto = 0f;

    private Personaje objetivo; 
    private Animator animator;

    private void Awake()
    {
        animator = GetComponentInChildren<Animator>();
    }

    private void OnEnable()
    {
        todos.Add(this);
    }

    private void OnDisable()
    {
        todos.Remove(this);
    }

    private void Start()
    {
        vidaActual = datos.vida;

        if (equipo == Equipo.Enemigo && torre == null && transform.parent != null)
        {
            torre = transform.parent.GetComponentInChildren<Torre>();
        }
    }

    private void Update()
    {
        if (muerto)
        {
            EsperarParaDesaparecer();
            return;
        }

        OlvidarObjetivoMuerto();
        BuscarObjetivoSiSoyAliado();

        if (!TengoAdondeIr())
        {
            Quieto();
            return;
        }

        Vector3 destino = ObtenerDestino();

        if (DistanciaPlano(destino) > datos.distanciaAtaque)
        {
            Caminar(destino);
        }
        else
        {
            Pelear(destino);
        }
    }

    private void EsperarParaDesaparecer()
    {
        tiempoMuerto = tiempoMuerto + Time.deltaTime;
        if (tiempoMuerto >= 3f)
        {
            gameObject.SetActive(false);
        }
    }

    private void OlvidarObjetivoMuerto()
    {
        if (objetivo != null && objetivo.EstaMuerto())
        {
            objetivo = null;
        }
    }

    private void BuscarObjetivoSiSoyAliado()
    {
        if (equipo == Equipo.Aliado && objetivo == null)
        {
            objetivo = BuscarEnemigoCercano();
        }
    }

    private bool TengoAdondeIr()
    {
        if (objetivo != null)
        {
            return true;
        }
        return equipo == Equipo.Enemigo && torre != null && torre.EstaViva();
    }

    private Vector3 ObtenerDestino()
    {
        if (objetivo != null)
        {
            return objetivo.transform.position;
        }
        return torre.transform.position;
    }

    private void Pelear(Vector3 destino)
    {
        Quieto();
        Mirar(destino);
        tiempoParaAtacar = tiempoParaAtacar - Time.deltaTime;
        if (tiempoParaAtacar <= 0f)
        {
            Atacar();
            tiempoParaAtacar = datos.velocidadAtaque;
        }
    }

    private void Caminar(Vector3 destino)
    {
        destino.y = transform.position.y;
        transform.position = Vector3.MoveTowards(transform.position, destino, datos.velocidadMovimiento * Time.deltaTime);
        Mirar(destino);
        animator.SetFloat("Velocidad", 0.5f);
    }

    private void Quieto()
    {
        animator.SetFloat("Velocidad", 0f);
    }

    private void Mirar(Vector3 destino)
    {
        destino.y = transform.position.y;
        if (destino != transform.position)
        {
            transform.LookAt(destino);
        }
    }

    private float DistanciaPlano(Vector3 destino)
    {
        destino.y = transform.position.y;
        return Vector3.Distance(transform.position, destino);
    }

    private void Atacar()
    {
        animator.SetTrigger("Atacar");

        if (datos.proyectil != null)
        {
            Vector3 salida = transform.position + Vector3.up * 0.02f;
            GameObject nuevo = Instantiate(datos.proyectil, salida, Quaternion.identity, transform.parent);
            ProyectilSimple bala = nuevo.GetComponent<ProyectilSimple>();
            if (bala != null)
            {
                bala.Lanzar(this, objetivo, torre, datos.ataque);
                return;
            }
            nuevo.SetActive(false);
        }

        HacerDanio(objetivo, datos.ataque);
    }

    public void HacerDanio(Personaje victima, float danio)
    {
        if (victima != null)
        {
            victima.RecibirDanio(danio, this);
        }
        else if (torre != null)
        {
            torre.RecibirDanio(danio);
        }
    }

    public void RecibirDanio(float danio, Personaje atacante)
    {
        if (muerto)
        {
            return;
        }

        if (atacante != null && atacante.datos.tipo == datos.aguantaContra)
        {
            danio = danio - datos.aguante;
            if (danio < 0f)
            {
                danio = 0f;
            }
        }

        vidaActual = vidaActual - danio;

        if (equipo == Equipo.Enemigo && !yaMeAtacaron && atacante != null)
        {
            yaMeAtacaron = true;
            objetivo = atacante;
        }

        if (vidaActual <= 0f)
        {
            Morir();
        }
    }

    private void Morir()
    {
        muerto = true;
        vidaActual = 0f;
        animator.SetBool("Muerto", true);  
        todos.Remove(this); 

        if (equipo == Equipo.Enemigo)
        {
            Debug.Log(name + " murio. Recompensa: " + datos.recompensa);
            Monedas monedas = FindFirstObjectByType<Monedas>();
            if (monedas != null)
            {
                monedas.EnemigoDerrotado(datos.recompensa);
            }
        }

    }

    public bool EstaMuerto()
    {
        return muerto;
    }

    private Personaje BuscarEnemigoCercano()
    {
        Personaje mejor = null;
        float mejorDistancia = datos.rangoVision;

        foreach (Personaje otro in todos)
        {
            if (otro.equipo == equipo || otro.EstaMuerto())
            {
                continue;
            }

            float distancia = DistanciaPlano(otro.transform.position);
            if (distancia <= mejorDistancia)
            {
                mejorDistancia = distancia;
                mejor = otro;
            }
        }
        return mejor;
    }
}
