using UnityEngine;

public class BarraVida : MonoBehaviour
{
    private Transform relleno;
    private float ancho;
    private float alto;
    private Color colorLleno;
    private Camera camara;

    public void Configurar(Transform transformRelleno, float anchoBarra, float altoBarra, Color colorBarraLlena)
    {
        relleno = transformRelleno;
        ancho = anchoBarra;
        alto = altoBarra;
        colorLleno = colorBarraLlena;
    }

    public void Actualizar(float porcentaje)
    {
        porcentaje = Mathf.Clamp01(porcentaje);

        float anchoActual = ancho * porcentaje;
        relleno.localScale = new Vector3(anchoActual, alto, 0.001f);
        relleno.localPosition = new Vector3(-ancho / 2f + anchoActual / 2f, 0f, -0.001f);

        Color color = porcentaje > 0.35f ? colorLleno : new Color(1f, 0.25f, 0.2f);
        relleno.GetComponent<Renderer>().material.color = color;
    }

    public void Mostrar(bool mostrar)
    {
        gameObject.SetActive(mostrar);
    }

    private void LateUpdate()
    {
        if (camara == null) camara = Camera.main;
        transform.rotation = camara.transform.rotation;
    }
}
