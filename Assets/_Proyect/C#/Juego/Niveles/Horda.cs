using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Vuforia;

[System.Serializable]
public class GrupoHorda
{
    public Personaje enemigo;
    public int cantidad = 1;
}

[System.Serializable]
public class Ronda
{
    public float duracion = 60f;
    public List<GrupoHorda> grupos = new List<GrupoHorda>();
}

public class Horda : MonoBehaviour
{
    public string nombre = "FOGATA";
    public List<Ronda> rondas = new List<Ronda>();
    public float radioAparicion = 0f;

    private Torre torre;
    private ObserverBehaviour imagen;
    private Coroutine rutina;
    private bool terminada = false;
    private int rondaActual = 0;
    private float tiempoRonda = 0f;

    private void Awake()
    {
        torre = GetComponentInChildren<Torre>(true);
        imagen = GetComponent<ObserverBehaviour>();
    }

    public void Iniciar()
    {
        Detener();
        terminada = false;
        rondaActual = 0;
        tiempoRonda = 0f;
        rutina = StartCoroutine(SacarRondas());
    }

    public void Detener()
    {
        if (rutina != null)
        {
            StopCoroutine(rutina);
            rutina = null;
        }
    }

    private IEnumerator SacarRondas()
    {
        for (int i = 0; i < rondas.Count; i++)
        {
            rondaActual = i + 1;

            foreach (GrupoHorda grupo in rondas[i].grupos)
            {
                for (int j = 0; j < grupo.cantidad; j++)
                {
                    Aparecer(grupo.enemigo);
                }
            }

            if (i < rondas.Count - 1)
            {
                tiempoRonda = rondas[i].duracion;
                while (tiempoRonda > 0f)
                {
                    tiempoRonda = tiempoRonda - Time.deltaTime;
                    yield return null;
                }
            }
        }

        tiempoRonda = 0f;
        while (EnemigosVivos() > 0)
        {
            yield return null;
        }

        terminada = true;
        rutina = null;
    }

    private void Aparecer(Personaje prefab)
    {
        Personaje nuevo = Instantiate(prefab, transform);
        nuevo.transform.localPosition = PuntoAlrededorDeTorre(Radio());
        nuevo.equipo = Equipo.Enemigo;
    }

    public Vector3 PuntoAlrededorDeTorre(float radio)
    {
        Vector2 punto = Random.insideUnitCircle.normalized * radio;
        Vector3 centro = torre.transform.localPosition;
        return new Vector3(centro.x + punto.x, centro.y, centro.z + punto.y);
    }

    public float Radio()
    {
        if (radioAparicion > 0f)
        {
            return radioAparicion;
        }

        ImageTargetBehaviour imageTarget = imagen as ImageTargetBehaviour;
        if (imageTarget != null)
        {
            return imageTarget.GetSize().x * 0.4f;
        }
        return 1f;
    }

    public int EnemigosVivos()
    {
        int cantidad = 0;
        foreach (Personaje personaje in Personaje.todos)
        {
            if (personaje.equipo == Equipo.Enemigo && !personaje.EstaMuerto() && personaje.transform.parent == transform)
            {
                cantidad++;
            }
        }
        return cantidad;
    }

    public bool SeVe()
    {
        return imagen != null && imagen.TargetStatus.Status == Status.TRACKED;
    }

    public Torre ObtenerTorre()
    {
        return torre;
    }

    public bool Terminada()
    {
        return terminada;
    }

    public int RondaActual()
    {
        return rondaActual;
    }

    public int TotalRondas()
    {
        return rondas.Count;
    }

    public float TiempoRonda()
    {
        return tiempoRonda;
    }
}
