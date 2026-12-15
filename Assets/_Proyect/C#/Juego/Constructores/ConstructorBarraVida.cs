using UnityEngine;

public static class ConstructorBarraVida
{
    public static BarraVida Crear(Transform padre, float altura, float ancho, Color colorLleno)
    {
        GameObject gameObject = new GameObject("BarraVida");
        gameObject.transform.SetParent(padre, false);
        gameObject.transform.localPosition = new Vector3(0f, altura, 0f);

        float alto = ancho * 0.14f;
        float altoRelleno = alto * 0.75f;

        ConstructorPrimitivas.Crear(PrimitiveType.Cube, "Fondo", gameObject.transform,
            Vector3.zero, new Vector3(ancho, alto, 0.001f), Color.black);

        GameObject relleno = ConstructorPrimitivas.Crear(PrimitiveType.Cube, "Relleno", gameObject.transform,
            new Vector3(0f, 0f, -0.001f), new Vector3(ancho, altoRelleno, 0.001f), colorLleno);

        BarraVida barra = gameObject.AddComponent<BarraVida>();
        barra.Configurar(relleno.transform, ancho, altoRelleno, colorLleno);
        return barra;
    }
}
