using UnityEngine;

public class ProyectilSimple : MonoBehaviour
{
    public float velocidad;

    private Personaje atacante;
    private Personaje objetivo;
    private Torre torre;
    private float danio;
    private float tiempoVivo;
    private bool haciaPunto = false;
    private Vector3 punto;

    private void Awake()
    {
        Collider colision = GetComponent<Collider>();
        if (colision != null)
        {
            colision.enabled = false;
        }
    }

    public void Lanzar(Personaje quienLanza, Personaje aQuien, Torre laTorre, float cantidad)
    {
        atacante = quienLanza;
        objetivo = aQuien;
        torre = laTorre;
        danio = cantidad;
        haciaPunto = false;
    }

    public void LanzarAPunto(Vector3 destino)
    {
        punto = destino;
        haciaPunto = true;
    }

    private void Update()
    {
        tiempoVivo = tiempoVivo + Time.deltaTime;
        if (tiempoVivo >= 5f)
        {
            gameObject.SetActive(false);
            return;
        }

        Vector3 destino;
        if (haciaPunto)
        {
            destino = punto;
        }
        else if (objetivo != null && !objetivo.EstaMuerto())
        {
            destino = objetivo.transform.position + Vector3.up * 0.02f;
        }
        else if (objetivo == null && torre != null)
        {
            destino = torre.transform.position + Vector3.up * 0.02f;
        }
        else
        {
            gameObject.SetActive(false);
            return;
        }

        transform.position = Vector3.MoveTowards(transform.position, destino, velocidad * Time.deltaTime);

        if (Vector3.Distance(transform.position, destino) < 0.005f)
        {
            if (haciaPunto)
            {
                gameObject.SetActive(false);
                return;
            }

            if (atacante != null)
            {
                atacante.HacerDanio(objetivo, danio);
            }
            else if (objetivo != null)
            {
                objetivo.RecibirDanio(danio, null);
            }
            else if (torre != null)
            {
                torre.RecibirDanio(danio);
            }
            gameObject.SetActive(false);
        }
    }
}
