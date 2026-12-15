using UnityEngine;

public static class ConstructorPrimitivas
{
    public static GameObject Crear(PrimitiveType tipo, string nombre, Transform padre, Vector3 posicionLocal, Vector3 escala, Color color)
    {
        GameObject gameObject = GameObject.CreatePrimitive(tipo);
        gameObject.name = nombre;

        gameObject.GetComponent<Collider>().enabled = false;

        gameObject.transform.SetParent(padre, false);
        gameObject.transform.localPosition = posicionLocal;
        gameObject.transform.localScale = escala;

        Renderer rendererObjeto = gameObject.GetComponent<Renderer>();
        rendererObjeto.material.color = color;
        rendererObjeto.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        return gameObject;
    }
}
