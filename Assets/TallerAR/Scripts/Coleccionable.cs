using UnityEngine;

/// <summary>
/// Pieza que gira sobre el escenario y se recoge cuando el jugador la toca.
/// Necesita un Collider con "Is Trigger" activado.
/// </summary>
public class Coleccionable : MonoBehaviour
{
    public float velocidadGiro = 120f;

    void Start()
    {
        if (ARGameManager.Instancia != null) ARGameManager.Instancia.Registrar();
    }

    void Update()
    {
        Vector3 eje = transform.parent != null ? transform.parent.up : Vector3.up;
        transform.Rotate(eje, velocidadGiro * Time.deltaTime, Space.World);
    }

    void OnTriggerEnter(Collider otro)
    {
        if (otro.GetComponentInParent<PlayerAR>() == null) return;

        if (ARGameManager.Instancia != null) ARGameManager.Instancia.Recolectar();
        Destroy(gameObject);
    }
}
