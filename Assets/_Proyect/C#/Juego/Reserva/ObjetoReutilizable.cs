using UnityEngine;

public class ObjetoReutilizable : MonoBehaviour
{
    public string clave;

    public void Guardar()
    {
        ReservaObjetos.Guardar(this);
    }
}
