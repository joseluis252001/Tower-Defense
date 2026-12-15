using UnityEngine;
using UnityEngine.UI;

public class InterfazJuego : MonoBehaviour
{
    public GestorJuego gestor;

    [Header("Paneles")]
    public GameObject panelMenuPrincipal;
    public GameObject panelInstrucciones;
    public GameObject panelHUD;
    public GameObject grupoCombate;
    public GameObject panelPausa;
    public GameObject panelEncuentroCompletado;
    public GameObject panelDerrota;
    public GameObject panelVictoria;
    public GameObject panelTrackingPerdido;
    public GameObject panelMensaje;
    public GameObject mira;

    [Header("Textos del HUD")]
    public Text textoVida;
    public Image barraVida;
    public Text textoMonedas;
    public Text textoObjetivo;
    public Text textoTiempoTotal;
    public Text textoTiempoLimite;
    public Text textoPuntuacion;
    public Text textoMunicion;
    public Text textoEnemigos;

    [Header("Textos de paneles")]
    public Text textoMensaje;
    public Image iconoMensaje;
    public Sprite iconoInfo;
    public Sprite iconoAlerta;
    public Text textoTrackingPerdido;
    public Text textoEncuentroCompletado;
    public Text textoDerrota;
    public Text textoVictoria;

    [Header("Botones")]
    public Button botonJugar;
    public Button botonInstrucciones;
    public Button botonSalir;
    public Button botonCerrarInstrucciones;
    public Button botonComenzarEncuentro;
    public Button botonGuerrero;
    public Button botonArquero;
    public Button botonMago;
    public Button botonDisparar;
    public Button botonRecargar;
    public Button botonPausa;
    public Button botonContinuar;
    public Button botonMenuDesdePausa;
    public Button botonSiguienteObjetivo;
    public Button botonReintentar;
    public Button botonMenuDesdeDerrota;
    public Button botonJugarDeNuevo;
    public Button botonMenuDesdeVictoria;

    [Header("Textos de botones de compra")]
    public Text textoBotonGuerrero;
    public Text textoBotonArquero;
    public Text textoBotonMago;

    private float temporizadorMensaje;

    private void Awake()
    {
        botonJugar.onClick.AddListener(gestor.IniciarJuego);
        botonInstrucciones.onClick.AddListener(() => panelInstrucciones.SetActive(true));
        botonCerrarInstrucciones.onClick.AddListener(() => panelInstrucciones.SetActive(false));
        botonSalir.onClick.AddListener(gestor.Salir);
        botonComenzarEncuentro.onClick.AddListener(gestor.ComenzarEncuentro);
        botonGuerrero.onClick.AddListener(() => gestor.ComprarAliado(0));
        botonArquero.onClick.AddListener(() => gestor.ComprarAliado(1));
        botonMago.onClick.AddListener(() => gestor.ComprarAliado(2));
        botonDisparar.onClick.AddListener(gestor.disparo.Disparar);
        botonRecargar.onClick.AddListener(gestor.disparo.Recargar);
        botonPausa.onClick.AddListener(() => gestor.PausarMenu(true));
        botonContinuar.onClick.AddListener(() => gestor.PausarMenu(false));
        botonMenuDesdePausa.onClick.AddListener(gestor.IrAlMenuPrincipal);
        botonSiguienteObjetivo.onClick.AddListener(gestor.ContinuarSiguienteObjetivo);
        botonReintentar.onClick.AddListener(gestor.ReintentarEncuentro);
        botonMenuDesdeDerrota.onClick.AddListener(gestor.IrAlMenuPrincipal);
        botonJugarDeNuevo.onClick.AddListener(gestor.IniciarJuego);
        botonMenuDesdeVictoria.onClick.AddListener(gestor.IrAlMenuPrincipal);
    }

    private void Update()
    {
        if (temporizadorMensaje > 0f)
        {
            temporizadorMensaje -= Time.unscaledDeltaTime;
            if (temporizadorMensaje <= 0f) panelMensaje.SetActive(false);
        }
    }

    public void MostrarMenuPrincipal()
    {
        panelMenuPrincipal.SetActive(true);
        panelInstrucciones.SetActive(false);
        panelHUD.SetActive(false);
        panelPausa.SetActive(false);
        panelEncuentroCompletado.SetActive(false);
        panelDerrota.SetActive(false);
        panelVictoria.SetActive(false);
        panelTrackingPerdido.SetActive(false);
        panelMensaje.SetActive(false);
        botonComenzarEncuentro.gameObject.SetActive(false);
    }

    public void MostrarHUD()
    {
        panelMenuPrincipal.SetActive(false);
        panelInstrucciones.SetActive(false);
        panelEncuentroCompletado.SetActive(false);
        panelDerrota.SetActive(false);
        panelVictoria.SetActive(false);
        panelPausa.SetActive(false);
        panelHUD.SetActive(true);
        ActualizarHUD();
    }

    public void MostrarBotonComenzar(bool mostrar)
    {
        botonComenzarEncuentro.gameObject.SetActive(mostrar);
    }

    public void MostrarMensaje(string mensaje, float duracion, bool esAlerta = false)
    {
        textoMensaje.text = mensaje;
        iconoMensaje.sprite = esAlerta ? iconoAlerta : iconoInfo;
        panelMensaje.SetActive(true);
        temporizadorMensaje = duracion;
    }

    public void MostrarTrackingPerdido(bool mostrar, string texto)
    {
        panelTrackingPerdido.SetActive(mostrar);
        textoTrackingPerdido.text = texto;
    }

    public void MostrarPausa(bool mostrar)
    {
        panelPausa.SetActive(mostrar);
    }

    public void MostrarEncuentroCompletado(string texto)
    {
        panelTrackingPerdido.SetActive(false);
        panelEncuentroCompletado.SetActive(true);
        textoEncuentroCompletado.text = texto;
    }

    public void MostrarDerrota(string texto)
    {
        panelTrackingPerdido.SetActive(false);
        panelDerrota.SetActive(true);
        textoDerrota.text = texto;
    }

    public void MostrarVictoria(string texto)
    {
        panelTrackingPerdido.SetActive(false);
        panelHUD.SetActive(false);
        panelVictoria.SetActive(true);
        textoVictoria.text = texto;
    }

    public void ActualizarHUD()
    {
        if (!panelHUD.activeSelf) return;

        bool enCombate = gestor.estado == EstadoJuego.EnCombate;
        grupoCombate.SetActive(enCombate);
        mira.SetActive(enCombate && !gestor.pausadoPorTracking);

        BaseJugador torre = gestor.torre;
        float vida = torre != null ? torre.vidaActual : gestor.vidaTorre;
        textoVida.text = "Torre: " + Mathf.CeilToInt(vida) + "/" + Mathf.CeilToInt(gestor.vidaTorre);
        barraVida.fillAmount = vida / gestor.vidaTorre;

        textoMonedas.text = "Monedas: " + gestor.monedas;
        textoTiempoTotal.text = "Tiempo: " + GestorJuego.FormatearTiempo(gestor.tiempoTotal);
        textoEnemigos.text = "Enemigos: " + gestor.EnemigosRestantes();

        string nombre = gestor.NombreImagenActual();
        int numero = gestor.nivelActual + 1;
        switch (gestor.estado)
        {
            case EstadoJuego.BuscandoImagen: textoObjetivo.text = "Busca: " + nombre + " (" + numero + "/4)"; break;
            case EstadoJuego.ImagenLista: textoObjetivo.text = nombre + " lista"; break;
            case EstadoJuego.EnCombate: textoObjetivo.text = "Encuentro " + numero + "/4: " + nombre; break;
            case EstadoJuego.EncuentroCompletado: textoObjetivo.text = "Siguiente: " + nombre; break;
            default: textoObjetivo.text = ""; break;
        }

        float tiempoRestante = gestor.tiempoRestanteEncuentro;
        textoTiempoLimite.text = "Limite: " + GestorJuego.FormatearTiempo(tiempoRestante);
        textoTiempoLimite.color = tiempoRestante <= 15f && enCombate ? new Color(0.8f, 0.1f, 0.05f) : new Color(0.24f, 0.14f, 0.07f);

        SistemaDisparo disparo = gestor.disparo;
        textoPuntuacion.text = "Puntos: " + disparo.puntuacion;
        textoMunicion.text = disparo.recargando ? "Recargando " + Mathf.RoundToInt(disparo.progresoRecarga * 100f) + "%": "Balas: " + disparo.municionActual + "/" + disparo.capacidadCargador;
        botonDisparar.interactable = !disparo.recargando && disparo.municionActual > 0 && !gestor.pausadoPorTracking;
        botonRecargar.interactable = !disparo.recargando && disparo.municionActual < disparo.capacidadCargador && !gestor.pausadoPorTracking;

        ActualizarBotonCompra(botonGuerrero, textoBotonGuerrero, gestor.aliados[0]);
        ActualizarBotonCompra(botonArquero, textoBotonArquero, gestor.aliados[1]);
        ActualizarBotonCompra(botonMago, textoBotonMago, gestor.aliados[2]);
    }

    private void ActualizarBotonCompra(Button boton, Text texto, DatosUnidad datosUnidad)
    {
        boton.interactable = gestor.monedas >= datosUnidad.costo && gestor.CombateActivo();
        texto.text = datosUnidad.nombre + "\n" + datosUnidad.costo + " monedas";
    }
}
