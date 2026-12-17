using UnityEngine;

public class UIJuegoInicio : MonoBehaviour
{
    [Header("Paneles")]
    [SerializeField] private GameObject botonComenzar;

    public void Comenzar()
    {
        Hide(botonComenzar);
    }
    public void MostrarComenzar()
    {
        Show(botonComenzar);
    }

    private void Show(GameObject panel)
    {
        panel.SetActive(true);
    }

    private void Hide(GameObject panel)
    {
        panel.SetActive(false);
    }
}