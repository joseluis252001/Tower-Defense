using UnityEngine;

public static class ConstructorTorre
{
    private static Color Piedra = new Color(0.45f, 0.42f, 0.4f);
    private static Color PiedraClara = new Color(0.55f, 0.5f, 0.45f);
    private static Color PiedraAlmena = new Color(0.5f, 0.46f, 0.42f);
    private static Color ColorCristal = new Color(0.3f, 0.8f, 1f);

    public static BaseJugador Crear(Transform contenido, float vida)
    {
        GameObject raiz = ReservaObjetos.Sacar("Torre", contenido, Vector3.zero);
        if (raiz == null) raiz = CrearNueva(contenido);

        BaseJugador torre = raiz.GetComponent<BaseJugador>();
        torre.Preparar(vida);
        return torre;
    }

    private static GameObject CrearNueva(Transform contenido)
    {
        GameObject raiz = new GameObject("TorreJugador");
        raiz.transform.SetParent(contenido, false);
        raiz.AddComponent<ObjetoReutilizable>().clave = "Torre";

        Transform transformTorre = raiz.transform;
        ConstructorPrimitivas.Crear(PrimitiveType.Cylinder, "Pedestal", transformTorre, new Vector3(0f, 0.015f, 0f), new Vector3(0.13f, 0.015f, 0.13f), Piedra);
        ConstructorPrimitivas.Crear(PrimitiveType.Cylinder, "Columna", transformTorre, new Vector3(0f, 0.06f, 0f), new Vector3(0.07f, 0.035f, 0.07f), PiedraClara);
        for (int contador = 0; contador < 4; contador++)
        {
            float angulo = contador * Mathf.PI * 0.5f;
            Vector3 posicion = new Vector3(Mathf.Cos(angulo) * 0.03f, 0.1f, Mathf.Sin(angulo) * 0.03f);
            ConstructorPrimitivas.Crear(PrimitiveType.Cube, "Almena", transformTorre, posicion, Vector3.one * 0.018f, PiedraAlmena);
        }

        GameObject cristal = ConstructorPrimitivas.Crear(PrimitiveType.Cube, "Cristal", transformTorre, new Vector3(0f, 0.14f, 0f), Vector3.one * 0.03f, ColorCristal);
        cristal.transform.localRotation = Quaternion.Euler(45f, 0f, 45f);

        BarraVida barra = ConstructorBarraVida.Crear(transformTorre, 0.2f, 0.14f, new Color(0.3f, 0.9f, 0.3f));

        raiz.AddComponent<BaseJugador>().Configurar(barra);
        return raiz;
    }
}
