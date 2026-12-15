using UnityEngine;

public static class ConstructorUnidad
{
    public static Unidad Crear(DatosUnidad datos, Bando bando, Transform contenido, Vector3 posicionLocal, RuntimeAnimatorController controlador, BaseJugador torre)
    {
        string clave = bando + "_" + datos.nombre;
        GameObject raiz = ReservaObjetos.Sacar(clave, contenido, posicionLocal);
        if (raiz == null) raiz = CrearNueva(clave, datos, bando, contenido, posicionLocal, controlador);

        raiz.transform.localRotation = RotacionInicial(posicionLocal, bando);
        Unidad unidad = raiz.GetComponent<Unidad>();
        unidad.Preparar(torre);
        return unidad;
    }

    private static GameObject CrearNueva(string clave, DatosUnidad datos, Bando bando, Transform contenido, Vector3 posicionLocal, RuntimeAnimatorController controlador)
    {
        GameObject raiz = new GameObject(clave);
        raiz.transform.SetParent(contenido, false);
        raiz.transform.localPosition = posicionLocal;
        raiz.AddComponent<ObjetoReutilizable>().clave = clave;

        GameObject modelo = ConstructorModelo.Crear(raiz.transform, datos, controlador, out Animator animador);
        TinteMateriales tinte = new TinteMateriales(modelo, datos.aplicarTinte, datos.colorTinte);

        float altura = datos.alturaEnJuego;
        CapsuleCollider colisionador = raiz.AddComponent<CapsuleCollider>();
        colisionador.height = altura;
        colisionador.radius = altura * 0.28f;
        colisionador.center = new Vector3(0f, altura * 0.5f, 0f);

        Color colorBarra = bando == Bando.Jugador ? new Color(0.3f, 0.9f, 0.3f) : new Color(1f, 0.75f, 0.2f);
        BarraVida barra = ConstructorBarraVida.Crear(raiz.transform, altura * 1.15f, altura * 0.6f, colorBarra);

        raiz.AddComponent<Unidad>().Configurar(datos, bando, animador, tinte, colisionador, barra);
        return raiz;
    }

    private static Quaternion RotacionInicial(Vector3 posicion, Bando bando)
    {
        Vector3 haciaCentro = -new Vector3(posicion.x, 0f, posicion.z);
        if (bando == Bando.Jugador) haciaCentro = -haciaCentro;
        return haciaCentro.sqrMagnitude > 0.0001f ? Quaternion.LookRotation(haciaCentro) : Quaternion.identity;
    }

    public static Vector3 PosicionEnemigo(PatronAparicion patron)
    {
        if (patron == PatronAparicion.DesdeTodasPartes)
            patron = (PatronAparicion)Random.Range(0, 3);

        switch (patron)
        {
            case PatronAparicion.SobreLaImagen:
                return new Vector3(Random.Range(0.32f, 0.45f), 0f, Random.Range(-0.2f, 0.2f));

            case PatronAparicion.FrenteALaImagen:
                return new Vector3(Random.Range(-0.35f, 0.35f), 0f, -Random.Range(0.42f, 0.55f));

            default:
                float angulo = Random.Range(0f, Mathf.PI * 2f);
                return new Vector3(Mathf.Cos(angulo) * 0.62f, 0f, Mathf.Sin(angulo) * 0.45f);
        }
    }

    public static Vector3 PosicionAliado()
    {
        Vector2 puntoAleatorio = Random.insideUnitCircle.normalized * Random.Range(0.1f, 0.16f);
        return new Vector3(puntoAleatorio.x, 0f, puntoAleatorio.y);
    }
}
