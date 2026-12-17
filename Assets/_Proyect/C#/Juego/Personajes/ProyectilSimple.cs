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

        if (!TieneDestino())
        {
            gameObject.SetActive(false);
            return;
        }

        Vector3 destino = ObtenerDestino();
        transform.position = Vector3.MoveTowards(transform.position, destino, velocidad * Time.deltaTime);

        if (Vector3.Distance(transform.position, destino) < 0.005f)
        {
            Llegar();
        }
    }

    private bool TieneDestino()
    {
        if (haciaPunto)
        {
            return true;
        }
        if (objetivo != null && !objetivo.EstaMuerto())
        {
            return true;
        }
        return objetivo == null && torre != null;
    }

    private Vector3 ObtenerDestino()
    {
        if (haciaPunto)
        {
            return punto;
        }
        if (objetivo != null)
        {
            return objetivo.transform.position + Vector3.up * 0.02f;
        }
        return torre.transform.position + Vector3.up * 0.02f;
    }

    private void Llegar()
    {
        if (!haciaPunto)
        {
            HacerDanio();
        }
        gameObject.SetActive(false);
    }

    private void HacerDanio()
    {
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
    }
}
