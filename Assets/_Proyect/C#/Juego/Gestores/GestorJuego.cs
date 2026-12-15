using System.Collections.Generic;
using UnityEngine;

public class GestorJuego : MonoBehaviour
{
    public static GestorJuego instancia;

    [Header("Referencias")]
    public GestorRealidadAumentada gestorRA;
    public InterfazJuego interfaz;
    public SistemaDisparo disparo;
    public RuntimeAnimatorController controladorAnimaciones;

    [Header("Unidades del jugador")]
    public DatosUnidad[] aliados;

    [Header("Tipos de enemigo")]
    public DatosUnidad[] enemigos;

    [Header("Encuentros (uno por imagen, en orden)")]
    public Encuentro[] encuentros;
    public string[] nombresImagenes = { "FOGATA", "CASCADA", "MONTAÑA", "CRISTALES" };

    [Header("Economia")]
    public int monedasIniciales = 120;
    public float monedasPorSegundo = 4f;
    public int maximoAliados = 10;

    [Header("Jugador")]
    public float vidaTorre = 400f;

    public EstadoJuego estado = EstadoJuego.MenuPrincipal;
    public int nivelActual;
    public int monedas;
    public float tiempoTotal;
    public float tiempoRestanteEncuentro;
    public bool pausadoPorTracking;
    public bool pausadoPorMenu;
    public int enemigosDerrotados;
    public BaseJugador torre;

    private int enemigosVivos;
    private int enemigosPorAparecer;
    private int aliadosVivos;
    private float acumuladorMonedas;
    private float tiempoEncuentro;
    private int monedasAlIniciarEncuentro;
    private bool cronometroCorriendo;
    private float temporizadorAvisoTorre;

    private class EstadoGrupo
    {
        public GrupoEnemigos grupo;
        public int aparecidos;
        public float siguienteAparicion;
    }
    private List<EstadoGrupo> grupos = new List<EstadoGrupo>();

    private void Awake()
    {
        instancia = this;
        Application.targetFrameRate = 60;
        Screen.sleepTimeout = SleepTimeout.NeverSleep;
    }

    private void Start()
    {
        gestorRA.AlEncontrarImagen += AlEncontrarImagen;
        gestorRA.AlPerderImagen += AlPerderImagen;
        IrAlMenuPrincipal();
    }

    private void Update()
    {
        float deltaTime = Time.deltaTime;

        if (cronometroCorriendo) tiempoTotal += deltaTime;
        if (temporizadorAvisoTorre > 0f) temporizadorAvisoTorre -= deltaTime;

        if (CombateActivo())
        {
            acumuladorMonedas += monedasPorSegundo * deltaTime;
            if (acumuladorMonedas >= 1f)
            {
                int monedasGanadas = Mathf.FloorToInt(acumuladorMonedas);
                monedas += monedasGanadas;
                acumuladorMonedas -= monedasGanadas;
            }

            tiempoRestanteEncuentro -= deltaTime;
            if (tiempoRestanteEncuentro <= 0f)
            {
                tiempoRestanteEncuentro = 0f;
                Derrota("Se acabo el tiempo");
                return;
            }

            tiempoEncuentro += deltaTime;
            ActualizarApariciones();

            if (enemigosPorAparecer <= 0 && enemigosVivos <= 0) CompletarEncuentro();
        }

        interfaz.ActualizarHUD();
    }

    public void IrAlMenuPrincipal()
    {
        Time.timeScale = 1f;
        pausadoPorMenu = false;
        pausadoPorTracking = false;
        cronometroCorriendo = false;
        LimpiarEncuentro();
        estado = EstadoJuego.MenuPrincipal;
        interfaz.MostrarMenuPrincipal();
    }

    public void IniciarJuego()
    {
        Time.timeScale = 1f;
        pausadoPorMenu = false;
        pausadoPorTracking = false;
        LimpiarEncuentro();

        nivelActual = 0;
        monedas = monedasIniciales;
        tiempoTotal = 0f;
        enemigosDerrotados = 0;
        cronometroCorriendo = true;
        disparo.Reiniciar(true);

        interfaz.MostrarHUD();
        IrABuscarImagen();
    }

    private void IrABuscarImagen()
    {
        estado = EstadoJuego.BuscandoImagen;
        pausadoPorTracking = false;
        interfaz.MostrarBotonComenzar(false);
        interfaz.MostrarTrackingPerdido(false, "");
        interfaz.MostrarMensaje("Busca la imagen de la " + NombreImagenActual() + " (" + (nivelActual + 1) + "/4)", 3f);

        if (gestorRA.EsVisible(nivelActual)) AlEncontrarImagen(nivelActual);
    }

    private void AlEncontrarImagen(int indice)
    {
        if (estado == EstadoJuego.MenuPrincipal || estado == EstadoJuego.VictoriaFinal) return;

        if (indice != nivelActual)
        {
            string nombre = nombresImagenes[indice];
            if (indice < nivelActual)
                interfaz.MostrarMensaje("Ya completaste la " + nombre + ". Ahora busca la " + NombreImagenActual() + ".", 3f, true);
            else
                interfaz.MostrarMensaje("Este objetivo (" + nombre + ") todavia no esta disponible. Completa primero el objetivo anterior.", 3.5f, true);
            return;
        }

        if (estado == EstadoJuego.BuscandoImagen)
        {
            estado = EstadoJuego.ImagenLista;
            PrepararTorre();
            interfaz.MostrarBotonComenzar(true);
            interfaz.MostrarMensaje("Encontraste la " + NombreImagenActual() + ". Presiona COMENZAR", 3f);
        }
        else if (estado == EstadoJuego.EnCombate && pausadoPorTracking)
        {
            pausadoPorTracking = false;
            interfaz.MostrarTrackingPerdido(false, "");
            interfaz.MostrarMensaje("Imagen recuperada. Continua el combate", 1.5f);
        }
    }

    private void AlPerderImagen(int indice)
    {
        if (indice != nivelActual) return;

        if (estado == EstadoJuego.ImagenLista)
        {
            estado = EstadoJuego.BuscandoImagen;
            interfaz.MostrarBotonComenzar(false);
            interfaz.MostrarMensaje("Se perdio la imagen. Vuelve a apuntar a la " + NombreImagenActual(), 2.5f);
        }
        else if (estado == EstadoJuego.EnCombate)
        {
            pausadoPorTracking = true;
            interfaz.MostrarTrackingPerdido(true, "Se perdio la imagen de la " + NombreImagenActual() +
                                                   ".\nEl combate esta en pausa.\nVuelve a apuntar a la imagen.");
        }
    }

    public int EnemigosRestantes()
    {
        return enemigosVivos + enemigosPorAparecer;
    }

    public bool CombateActivo()
    {
        return estado == EstadoJuego.EnCombate && !pausadoPorTracking && !pausadoPorMenu;
    }

    public string NombreImagenActual()
    {
        return nombresImagenes[nivelActual];
    }

    private Transform ContenidoActual()
    {
        return gestorRA.ObtenerContenido(nivelActual);
    }

    private void PrepararTorre()
    {
        if (torre == null || torre.transform.parent != ContenidoActual())
        {
            torre = ConstructorTorre.Crear(ContenidoActual(), vidaTorre);
        }
        torre.RestaurarVida();
    }

    public void ComenzarEncuentro()
    {
        if (estado != EstadoJuego.ImagenLista) return;

        Encuentro encuentro = encuentros[nivelActual];

        PrepararTorre();
        grupos.Clear();
        enemigosPorAparecer = 0;
        foreach (GrupoEnemigos grupoEnemigos in encuentro.grupos)
        {
            grupos.Add(new EstadoGrupo { grupo = grupoEnemigos, aparecidos = 0, siguienteAparicion = grupoEnemigos.retrasoInicial });
            enemigosPorAparecer += grupoEnemigos.cantidad;
        }
        enemigosVivos = 0;
        aliadosVivos = 0;
        tiempoEncuentro = 0f;
        acumuladorMonedas = 0f;
        tiempoRestanteEncuentro = encuentro.tiempoLimite;
        monedasAlIniciarEncuentro = monedas;
        pausadoPorTracking = false;
        disparo.Reiniciar(false);

        estado = EstadoJuego.EnCombate;
        interfaz.MostrarBotonComenzar(false);
        interfaz.MostrarHUD();
        interfaz.MostrarMensaje("Encuentro " + (nivelActual + 1) + ": " + encuentro.nombre + "\nDefiende tu torre", 2.5f);
    }

    private void ActualizarApariciones()
    {
        foreach (EstadoGrupo estadoGrupo in grupos)
        {
            if (estadoGrupo.aparecidos >= estadoGrupo.grupo.cantidad) continue;
            if (tiempoEncuentro < estadoGrupo.siguienteAparicion) continue;

            AparecerEnemigo(estadoGrupo.grupo.tipoEnemigo);
            estadoGrupo.aparecidos++;
            estadoGrupo.siguienteAparicion = tiempoEncuentro + estadoGrupo.grupo.intervalo;
        }
    }

    private void AparecerEnemigo(int tipo)
    {
        Vector3 posicion = ConstructorUnidad.PosicionEnemigo(encuentros[nivelActual].patron);
        ConstructorUnidad.Crear(enemigos[tipo], Bando.Enemigo, ContenidoActual(), posicion, controladorAnimaciones, torre);
        enemigosPorAparecer--;
        enemigosVivos++;

        if (tipo == enemigos.Length - 1 && enemigos.Length > 3)
            interfaz.MostrarMensaje("Aparecio el " + enemigos[tipo].nombre, 2.5f, true);
    }

    public void ComprarAliado(int tipo)
    {
        if (!CombateActivo()) return;
        DatosUnidad datosUnidad = aliados[tipo];

        if (aliadosVivos >= maximoAliados)
        {
            interfaz.MostrarMensaje("Maximo de " + maximoAliados + " aliados en el campo", 1.5f, true);
            return;
        }
        if (monedas < datosUnidad.costo)
        {
            interfaz.MostrarMensaje("No tienes monedas suficientes (" + datosUnidad.costo + ")", 1.5f, true);
            return;
        }

        monedas -= datosUnidad.costo;
        ConstructorUnidad.Crear(datosUnidad, Bando.Jugador, ContenidoActual(), ConstructorUnidad.PosicionAliado(), controladorAnimaciones, torre);
        aliadosVivos++;
    }

    public void EnemigoDerrotado(Unidad enemigo, bool porJugador)
    {
        enemigosVivos--;
        enemigosDerrotados++;
        monedas += enemigo.datos.recompensa;
        disparo.RegistrarEliminacion(porJugador);
    }

    public void AliadoDerrotado(Unidad aliado)
    {
        aliadosVivos--;
    }

    public void TorreDaniada()
    {
        if (temporizadorAvisoTorre > 0f) return;
        temporizadorAvisoTorre = 4f;
        interfaz.MostrarMensaje("Estan atacando tu torre", 1.5f, true);
    }

    private void CompletarEncuentro()
    {
        Encuentro encuentro = encuentros[nivelActual];
        int bonoTiempo = Mathf.FloorToInt(tiempoRestanteEncuentro);
        monedas += bonoTiempo;
        disparo.SumarPuntos(bonoTiempo * 10);

        if (nivelActual >= encuentros.Length - 1)
        {
            estado = EstadoJuego.VictoriaFinal;
            cronometroCorriendo = false;
            interfaz.MostrarVictoria(TextoVictoria());
            return;
        }

        string completado = encuentro.nombre;
        nivelActual++;
        estado = EstadoJuego.EncuentroCompletado;
        interfaz.MostrarEncuentroCompletado(
            "Completaste " + completado + "\n\n" +
            "Bono por tiempo: +" + bonoTiempo + " monedas\n" +
            "Siguiente objetivo: " + NombreImagenActual() + " (" + (nivelActual + 1) + "/4)");
    }

    private string TextoVictoria()
    {
        string texto = "Completaste los 4 encuentros\n\n";
        texto += "Tiempo total: " + FormatearTiempo(tiempoTotal) + "\n";
        texto += "Puntuacion: " + disparo.puntuacion + "\n";
        texto += "Enemigos derrotados: " + enemigosDerrotados;
        return texto;
    }

    public void ContinuarSiguienteObjetivo()
    {
        if (estado != EstadoJuego.EncuentroCompletado) return;
        LimpiarEncuentro();
        interfaz.MostrarHUD();
        IrABuscarImagen();
    }

    public void Derrota(string motivo)
    {
        if (estado != EstadoJuego.EnCombate) return;
        estado = EstadoJuego.Derrota;
        interfaz.MostrarDerrota(motivo + "\n\nEncuentro: " + encuentros[nivelActual].nombre);
    }

    public void ReintentarEncuentro()
    {
        if (estado != EstadoJuego.Derrota) return;
        LimpiarEncuentro();
        monedas = monedasAlIniciarEncuentro;
        interfaz.MostrarHUD();
        IrABuscarImagen();
    }

    public void PausarMenu(bool pausar)
    {
        if (estado == EstadoJuego.MenuPrincipal) return;
        pausadoPorMenu = pausar;
        Time.timeScale = pausar ? 0f : 1f;
        interfaz.MostrarPausa(pausar);
    }

    public void Salir()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private void LimpiarEncuentro()
    {
        gestorRA.LimpiarTodo();
        torre = null;
        grupos.Clear();
        enemigosVivos = 0;
        enemigosPorAparecer = 0;
        aliadosVivos = 0;
    }

    public static string FormatearTiempo(float segundos)
    {
        int segundosEnteros = Mathf.Max(0, Mathf.FloorToInt(segundos));
        return (segundosEnteros / 60).ToString("00") + ":" + (segundosEnteros % 60).ToString("00");
    }
}
