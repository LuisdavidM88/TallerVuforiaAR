using UnityEngine;
using Vuforia;

/// <summary>
/// Va en el Image Target. Escucha el estado de seguimiento de Vuforia:
/// cuando el marcador se pierde congela al jugador (para que no caiga, ya que
/// Vuforia apaga los colliders del escenario) y muestra un aviso.
/// </summary>
[RequireComponent(typeof(ObserverBehaviour))]
public class ARTargetEstado : MonoBehaviour
{
    public Rigidbody jugador;

    ObserverBehaviour observer;

    void Awake()
    {
        observer = GetComponent<ObserverBehaviour>();
        observer.OnTargetStatusChanged += AlCambiarEstado;
    }

    void Start()
    {
        Aplicar(EsVisible(observer.TargetStatus));
    }

    void OnDestroy()
    {
        if (observer != null) observer.OnTargetStatusChanged -= AlCambiarEstado;
    }

    void AlCambiarEstado(ObserverBehaviour comportamiento, TargetStatus estado)
    {
        Aplicar(EsVisible(estado));
    }

    static bool EsVisible(TargetStatus estado)
    {
        return estado.Status == Status.TRACKED || estado.Status == Status.EXTENDED_TRACKED;
    }

    void Aplicar(bool visible)
    {
        if (jugador != null) jugador.isKinematic = !visible;
        if (ARGameManager.Instancia != null) ARGameManager.Instancia.MostrarAviso(!visible);
    }
}
