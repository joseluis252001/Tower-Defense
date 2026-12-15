using UnityEngine;

public class BaseJugador : EntidadCombate
{
    public void Configurar(BarraVida barra)
    {
        bando = Bando.Jugador;
        radio = 0.06f;
        alturaCentro = 0.06f;
        barraVida = barra;
    }

    public void Preparar(float vida)
    {
        vidaMaxima = vida;
        RestaurarVida();
    }

    public void RestaurarVida()
    {
        vidaActual = vidaMaxima;
        barraVida.Actualizar(1f);
    }

    public void AlRecibirDanio()
    {
        GestorJuego.instancia.TorreDaniada();
    }

    public void Morir()
    {
        GestorJuego.instancia.Derrota("Tu torre fue destruida");
    }
}
