using System;
using UnityEngine;
using Vuforia;

public class GestorRealidadAumentada : MonoBehaviour
{
    [Serializable]
    public class ObjetivoImagen
    {
        public string nombre;
        public Texture2D textura;
        public ImageTargetBehaviour comportamiento;
        public Transform contenido;
        public bool visible;
        public float tiempoSinVer;
    }

    [Tooltip("Orden obligatorio: 0 Fogata, 1 Cascada, 2 Montaña, 3 Cristales")]
    public ObjetivoImagen[] objetivos = new ObjetivoImagen[4];

    [Tooltip("Ancho real (impreso o en pantalla) de las imagenes, en metros.")]
    public float anchoImagenMetros = 0.2f;

    [Tooltip("Segundos que se espera antes de considerar perdida una imagen (evita parpadeos).")]
    public float tiempoGraciaPerdida = 0.4f;

    [Tooltip("Si esta activo, el estado EXTENDED_TRACKED cuenta como imagen visible.")]
    public bool contarSeguimientoExtendido = false;

    public event Action<int> AlEncontrarImagen;
    public event Action<int> AlPerderImagen;

    private void Start()
    {
        if (VuforiaApplication.Instance.IsRunning) CrearObjetivos();
        else VuforiaApplication.Instance.OnVuforiaStarted += CrearObjetivos;
    }

    private void CrearObjetivos()
    {
        VuforiaApplication.Instance.OnVuforiaStarted -= CrearObjetivos;

        for (int contador = 0; contador < objetivos.Length; contador++)
        {
            ObjetivoImagen objetivo = objetivos[contador];
            ImageTargetBehaviour imageTarget = ConstructorObjetivoRA.Crear(objetivo.textura, anchoImagenMetros, objetivo.nombre, out Transform contenido);
            if (imageTarget == null)
            {
                Debug.LogError("[RA] No se pudo crear el Image Target " + objetivo.nombre);
                continue;
            }
            imageTarget.OnTargetStatusChanged += AlCambiarEstado;
            objetivo.comportamiento = imageTarget;
            objetivo.contenido = contenido;
            Debug.Log("[RA] Image Target creado: " + objetivo.nombre);
        }
    }

    private void AjustarEscala(ObjetivoImagen objetivo)
    {
        ConstructorObjetivoRA.AjustarEscala(objetivo.comportamiento, objetivo.contenido, anchoImagenMetros);
    }

    private void AlCambiarEstado(ObserverBehaviour comportamiento, TargetStatus estado)
    {
        int indice = IndiceDe(comportamiento);
        ObjetivoImagen objetivo = objetivos[indice];

        bool ahoraVisible = estado.Status == Status.TRACKED ||
                            (contarSeguimientoExtendido && estado.Status == Status.EXTENDED_TRACKED);

        if (ahoraVisible)
        {
            objetivo.tiempoSinVer = 0f;
            if (!objetivo.visible) MarcarVisible(indice, true);
        }
    }

    private void Update()
    {
        for (int contador = 0; contador < objetivos.Length; contador++)
        {
            ObjetivoImagen objetivo = objetivos[contador];
            if (!objetivo.visible) continue;

            Status estadoVuforia = objetivo.comportamiento.TargetStatus.Status;
            bool sigueVisible = estadoVuforia == Status.TRACKED || (contarSeguimientoExtendido && estadoVuforia == Status.EXTENDED_TRACKED);
            if (sigueVisible)
            {
                objetivo.tiempoSinVer = 0f;
            }
            else
            {
                objetivo.tiempoSinVer += Time.unscaledDeltaTime;
                if (objetivo.tiempoSinVer >= tiempoGraciaPerdida) MarcarVisible(contador, false);
            }
        }
    }

    private void MarcarVisible(int indice, bool visible)
    {
        ObjetivoImagen objetivo = objetivos[indice];
        objetivo.visible = visible;
        objetivo.tiempoSinVer = 0f;
        if (visible) AjustarEscala(objetivo);
        objetivo.contenido.gameObject.SetActive(visible);

        if (visible) AlEncontrarImagen.Invoke(indice);
        else AlPerderImagen.Invoke(indice);
    }

    private int IndiceDe(ObserverBehaviour comportamiento)
    {
        for (int contador = 0; contador < objetivos.Length; contador++)
        {
            if (objetivos[contador].comportamiento == comportamiento) return contador;
        }
        return -1;
    }

    public bool EsVisible(int indice)
    {
        return objetivos[indice].visible;
    }

    public Transform ObtenerContenido(int indice)
    {
        return objetivos[indice].contenido;
    }

    public void LimpiarContenido(int indice)
    {
        Transform contenido = ObtenerContenido(indice);
        if (contenido == null) return;
        for (int contador = contenido.childCount - 1; contador >= 0; contador--) contenido.GetChild(contador).GetComponent<ObjetoReutilizable>().Guardar();
    }

    public void LimpiarTodo()
    {
        for (int contador = 0; contador < objetivos.Length; contador++) LimpiarContenido(contador);
    }
}
