using UnityEngine;

public static class ConstructorEfectos
{
    public static Proyectil CrearProyectil(EntidadCombate atacante, EntidadCombate objetivo, float danio,
                                           float radioArea, Color color, float tamano, float velocidad)
    {
        Transform contenido = atacante.transform.parent;
        Vector3 inicio = atacante.CentroLocal() + Vector3.up * atacante.alturaCentro * 0.3f;

        GameObject gameObject = ReservaObjetos.Sacar("Proyectil", contenido, inicio);
        if (gameObject == null) gameObject = CrearEsfera("Proyectil", contenido, inicio);

        gameObject.transform.localScale = Vector3.one * tamano;
        gameObject.GetComponent<Renderer>().material.color = color;

        Proyectil proyectil = gameObject.GetComponent<Proyectil>();
        if (proyectil == null) proyectil = gameObject.AddComponent<Proyectil>();
        proyectil.Configurar(atacante, objetivo, danio, radioArea, velocidad);
        return proyectil;
    }

    public static void CrearDireccionBala(Vector3 desde, Vector3 hasta, Color color)
    {
        GameObject gameObject = ReservaObjetos.Sacar("DireccionBala", null, Vector3.zero);
        if (gameObject == null) gameObject = CrearEsfera("DireccionBala", null, Vector3.zero);

        gameObject.transform.position = desde;
        gameObject.transform.localScale = Vector3.one * 0.008f;
        gameObject.GetComponent<Renderer>().material.color = color;

        DireccionBala bala = gameObject.GetComponent<DireccionBala>();
        if (bala == null) bala = gameObject.AddComponent<DireccionBala>();
        bala.Configurar(desde, hasta);
    }

    private static GameObject CrearEsfera(string clave, Transform padre, Vector3 posicionLocal)
    {
        GameObject gameObject = ConstructorPrimitivas.Crear(PrimitiveType.Sphere, clave, padre, posicionLocal, Vector3.one, Color.white);
        gameObject.AddComponent<ObjetoReutilizable>().clave = clave;
        return gameObject;
    }
}
