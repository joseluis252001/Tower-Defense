using UnityEngine;

public static class ConstructorModelo
{
    public static GameObject Crear(Transform padre, DatosUnidad datos, RuntimeAnimatorController controlador,
                                   out Animator animador)
    {
        GameObject modelo = Object.Instantiate(datos.prefab, padre);
        modelo.name = "Modelo";
        modelo.transform.localPosition = Vector3.zero;
        modelo.transform.localRotation = Quaternion.identity;

        float factor = datos.alturaEnJuego / datos.alturaModelo;
        modelo.transform.localScale = datos.prefab.transform.localScale * factor;

        foreach (Collider colisionador in modelo.GetComponentsInChildren<Collider>()) colisionador.enabled = false;

        animador = modelo.GetComponentInChildren<Animator>();
        animador.runtimeAnimatorController = controlador;
        animador.applyRootMotion = false;
        animador.cullingMode = AnimatorCullingMode.AlwaysAnimate;
        animador.keepAnimatorStateOnDisable = true;

        return modelo;
    }
}
