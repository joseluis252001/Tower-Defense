using System.Collections.Generic;
using UnityEngine;

public static class ReservaObjetos
{
    private static Dictionary<string, Stack<ObjetoReutilizable>> reservas = new Dictionary<string, Stack<ObjetoReutilizable>>();
    private static Transform contenedor;

    public static GameObject Sacar(string clave, Transform padre, Vector3 posicionLocal)
    {
        if (contenedor == null) reservas.Clear();
        if (!reservas.TryGetValue(clave, out Stack<ObjetoReutilizable> pila) || pila.Count == 0) return null;

        ObjetoReutilizable objeto = pila.Pop();
        objeto.transform.SetParent(padre, false);
        objeto.transform.localPosition = posicionLocal;
        objeto.gameObject.SetActive(true);
        return objeto.gameObject;
    }

    public static void Guardar(ObjetoReutilizable objeto)
    {
        if (contenedor == null)
        {
            contenedor = new GameObject("ReservaObjetos").transform;
            reservas.Clear();
        }

        objeto.gameObject.SetActive(false);
        objeto.transform.SetParent(contenedor, false);

        if (!reservas.TryGetValue(objeto.clave, out Stack<ObjetoReutilizable> pila))
        {
            pila = new Stack<ObjetoReutilizable>();
            reservas[objeto.clave] = pila;
        }
        pila.Push(objeto);
    }
}
