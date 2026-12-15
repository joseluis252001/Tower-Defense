using System.Collections.Generic;
using UnityEngine;

public class TinteMateriales
{
    private List<Material> materiales = new List<Material>();
    private List<Color> coloresBase = new List<Color>();

    public TinteMateriales(GameObject modelo, bool aplicarTinte, Color tinte)
    {
        foreach (Renderer rendererPieza in modelo.GetComponentsInChildren<Renderer>())
        {
            foreach (Material material in rendererPieza.materials)
            {
                Color colorMaterial = material.color;
                if (aplicarTinte) colorMaterial *= tinte;
                material.color = colorMaterial;
                materiales.Add(material);
                coloresBase.Add(colorMaterial);
            }
        }
    }

    public void PintarTodo(Color color)
    {
        foreach (Material material in materiales) material.color = color;
    }

    public void Restaurar()
    {
        for (int contador = 0; contador < materiales.Count; contador++) materiales[contador].color = coloresBase[contador];
    }
}
