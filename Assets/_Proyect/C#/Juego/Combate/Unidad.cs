using UnityEngine;

public class Unidad : EntidadCombate
{
    public DatosUnidad datos;

    private Animator animador;
    private TinteMateriales tinte;
    private CapsuleCollider colisionador;
    private BaseJugador torre;

    private EntidadCombate objetivo;
    private Vector3 puntoGuardia;
    private string animacionActual = "";
    private bool muerto;

    private float temporizadorAtaque;
    private float temporizadorImpacto = -1f;
    private float temporizadorBusqueda;
    private float temporizadorAturdido;
    private float temporizadorDestello;
    private float tiempoMuerto;
    private EntidadCombate objetivoDelGolpe;

    public void Configurar(DatosUnidad datosUnidad, Bando bandoUnidad, Animator animadorUnidad, TinteMateriales tinteUnidad, CapsuleCollider colisionadorUnidad, BarraVida barraUnidad)
    {
        datos = datosUnidad;
        bando = bandoUnidad;
        animador = animadorUnidad;
        tinte = tinteUnidad;
        colisionador = colisionadorUnidad;
        barraVida = barraUnidad;
        vidaMaxima = datosUnidad.vida;
        radio = datosUnidad.alturaEnJuego * 0.2f;
        alturaCentro = datosUnidad.alturaEnJuego * 0.5f;
    }

    public void Preparar(BaseJugador laTorre)
    {
        torre = laTorre;
        vidaActual = vidaMaxima;
        muerto = false;
        tiempoMuerto = 0f;
        objetivo = null;
        objetivoDelGolpe = null;
        puntoGuardia = PosicionPlano();
        temporizadorAtaque = Random.Range(0f, 0.4f);
        temporizadorImpacto = -1f;
        temporizadorBusqueda = 0f;
        temporizadorAturdido = 0f;
        temporizadorDestello = 0f;

        colisionador.enabled = true;
        barraVida.Mostrar(true);
        barraVida.Actualizar(1f);
        tinte.Restaurar();

        animador.Play("Detenerse", 0, 0f);
        animacionActual = "Detenerse";
    }

    private void Update()
    {
        float deltaTime = Time.deltaTime;

        if (muerto)
        {
            ActualizarMuerte(deltaTime);
            return;
        }

        ActualizarDestello(deltaTime);

        GestorJuego gestor = GestorJuego.instancia;
        if (!gestor.CombateActivo())
        {
            if (gestor.estado != EstadoJuego.EnCombate) ReproducirAnimacion("Detenerse");
            return;
        }

        ActualizarTemporizadores(deltaTime);
        if (temporizadorAturdido > 0f) return;

        temporizadorBusqueda -= deltaTime;
        if (temporizadorBusqueda <= 0f || objetivo == null || !objetivo.EstaVivo())
        {
            temporizadorBusqueda = 0.25f;
            objetivo = ElegirObjetivo();
        }

        if (objetivo != null) Pelear(deltaTime);
        else RegresarAGuardia(deltaTime);
    }

    private void ActualizarTemporizadores(float deltaTime)
    {
        if (temporizadorAtaque > 0f) temporizadorAtaque -= deltaTime;
        if (temporizadorAturdido > 0f) temporizadorAturdido -= deltaTime;

        if (temporizadorImpacto > 0f)
        {
            temporizadorImpacto -= deltaTime;
            if (temporizadorImpacto <= 0f) AplicarGolpe();
        }
    }

    private EntidadCombate ElegirObjetivo()
    {
        EntidadCombate cercano = BuscarEnemigoCercano(datos.rangoDeteccion);
        if (bando == Bando.Jugador) return cercano;

        if (cercano != null) return cercano;
        if (torre.EstaVivo()) return torre;
        return null;
    }

    private void Pelear(float deltaTime)
    {
        if (DistanciaBordeA(objetivo) > datos.rangoAtaque)
        {
            MoverHacia(objetivo.PosicionPlano(), deltaTime);
            ReproducirAnimacion(datos.animacionMovimiento);
        }
        else
        {
            Mirar(objetivo.PosicionPlano() - PosicionPlano(), deltaTime);
            if (temporizadorAtaque <= 0f) Atacar();
        }
    }

    private void RegresarAGuardia(float deltaTime)
    {
        if (Vector3.Distance(PosicionPlano(), puntoGuardia) > 0.02f)
        {
            MoverHacia(puntoGuardia, deltaTime);
            ReproducirAnimacion(datos.animacionMovimiento);
        }
        else
        {
            ReproducirAnimacion("Detenerse");
        }
    }

    private void MoverHacia(Vector3 destino, float deltaTime)
    {
        Vector3 direccion = destino - PosicionPlano();
        direccion.y = 0f;
        if (direccion.sqrMagnitude < 0.000001f) return;
        direccion.Normalize();

        Vector3 movimiento = direccion * datos.velocidad * deltaTime;
        transform.localPosition += movimiento;
        Mirar(direccion, deltaTime);
    }

    private void Mirar(Vector3 direccion, float deltaTime)
    {
        direccion.y = 0f;
        if (direccion.sqrMagnitude < 0.000001f) return;
        Quaternion deseada = Quaternion.LookRotation(direccion.normalized);
        transform.localRotation = Quaternion.Slerp(transform.localRotation, deseada, deltaTime * 10f);
    }

    private void Atacar()
    {
        temporizadorAtaque = datos.tiempoEntreAtaques;
        objetivoDelGolpe = objetivo;
        temporizadorImpacto = Mathf.Min(0.35f, datos.tiempoEntreAtaques * 0.4f);
        ReproducirAnimacion(datos.animacionAtaque, true);
    }

    private void AplicarGolpe()
    {
        if (objetivoDelGolpe == null || !objetivoDelGolpe.EstaVivo()) return;

        if (datos.tipoAtaque == TipoAtaque.CuerpoACuerpo)
        {
            objetivoDelGolpe.RecibirDanio(datos.danio, this);
        }
        else
        {
            float tamano = datos.radioArea > 0f ? 0.025f : 0.015f;
            ConstructorEfectos.CrearProyectil(this, objetivoDelGolpe, datos.danio, datos.radioArea, datos.colorProyectil, tamano, 0.9f);
        }
    }

    public void AlRecibirDanio(EntidadCombate atacante)
    {
        temporizadorDestello = 0.15f;
        tinte.PintarTodo(new Color(1f, 0.2f, 0.2f));

        if (datos.inmuneAlAturdimiento) return;
        temporizadorAturdido = 0.12f;

        Vector3 origen = atacante != null ? atacante.PosicionPlano() : PosicionPlano() - transform.forward * 0.1f;
        Vector3 empuje = PosicionPlano() - origen;
        empuje.y = 0f;
        if (empuje.sqrMagnitude > 0.000001f) transform.localPosition += empuje.normalized * 0.012f;
    }

    private void ActualizarDestello(float deltaTime)
    {
        if (temporizadorDestello <= 0f) return;
        temporizadorDestello -= deltaTime;
        if (temporizadorDestello <= 0f) tinte.Restaurar();
    }

    public void Morir(EntidadCombate atacante)
    {
        muerto = true;
        objetivo = null;
        temporizadorImpacto = -1f;
        colisionador.enabled = false;
        barraVida.Mostrar(false);
        tinte.Restaurar();
        ReproducirAnimacion("Morir", true);

        GestorJuego gestor = GestorJuego.instancia;
        if (bando == Bando.Enemigo) gestor.EnemigoDerrotado(this, atacante == null);
        else gestor.AliadoDerrotado(this);
    }

    private void ActualizarMuerte(float deltaTime)
    {
        if (GestorJuego.instancia.pausadoPorTracking) return;

        tiempoMuerto += deltaTime;
        if (tiempoMuerto > 1.8f) transform.localPosition += Vector3.down * deltaTime * 0.08f;
        if (tiempoMuerto > 3f) GetComponent<ObjetoReutilizable>().Guardar();
    }

    private void ReproducirAnimacion(string estado, bool reiniciar = false)
    {
        if (!reiniciar && animacionActual == estado) return;

        int hash = Animator.StringToHash(estado);
        if (!animador.HasState(0, hash)) return;

        animador.CrossFadeInFixedTime(hash, 0.12f, 0, 0f);
        animacionActual = estado;
    }
}
