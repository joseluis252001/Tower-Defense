using UnityEngine;
using Vuforia;

public static class ConstructorObjetivoRA
{
    private const int TamanoMaximo = 1024;

    public static ImageTargetBehaviour Crear(Texture2D imagen, float anchoMetros, string nombre, out Transform contenido)
    {
        contenido = null;

        Texture2D textura = PrepararTextura(imagen);

        ImageTargetBehaviour objetivo = VuforiaBehaviour.Instance.ObserverFactory.CreateImageTarget(textura, anchoMetros, nombre);
        if (objetivo == null) return null;
        objetivo.gameObject.name = "ImageTarget_" + nombre;

        GameObject goContenido = new GameObject("Contenido_" + nombre);
        goContenido.transform.SetParent(objetivo.transform, false);
        contenido = goContenido.transform;
        AjustarEscala(objetivo, contenido, anchoMetros);
        goContenido.SetActive(false);

        return objetivo;
    }

    public static void AjustarEscala(ImageTargetBehaviour objetivo, Transform contenido, float anchoMetros)
    {
        float escalaPadre = Mathf.Max(0.0001f, objetivo.transform.lossyScale.x);
        contenido.localScale = Vector3.one * (anchoMetros / escalaPadre);
    }

    private static Texture2D PrepararTextura(Texture2D origen)
    {
        int ancho = origen.width;
        int alto = origen.height;
        if (Mathf.Max(ancho, alto) > TamanoMaximo)
        {
            float factor = (float)TamanoMaximo / Mathf.Max(ancho, alto);
            ancho = Mathf.RoundToInt(ancho * factor);
            alto = Mathf.RoundToInt(alto * factor);
        }

        RenderTexture texturaTemporal = RenderTexture.GetTemporary(ancho, alto, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
        Graphics.Blit(origen, texturaTemporal);

        RenderTexture anterior = RenderTexture.active;
        RenderTexture.active = texturaTemporal;
        Texture2D copia = new Texture2D(ancho, alto, TextureFormat.RGB24, false);
        copia.ReadPixels(new Rect(0, 0, ancho, alto), 0, 0);
        copia.Apply();
        RenderTexture.active = anterior;
        RenderTexture.ReleaseTemporary(texturaTemporal);

        return copia;
    }
}
