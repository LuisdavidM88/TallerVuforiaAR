using UnityEngine;

/// <summary>
/// Mueve al personaje sobre el Image Target con el Fixed Joystick (Joystick Pack).
/// Las direcciones se toman de los ejes del Image Target, así el movimiento
/// queda alineado con el marcador real y no con la cámara.
/// </summary>
[RequireComponent(typeof(Rigidbody))]
public class PlayerAR : MonoBehaviour
{
    [Header("Referencias")]
    public Joystick joystick;        // Fixed Joystick del Canvas
    public Transform referencia;     // Image Target de Vuforia

    [Header("Movimiento")]
    public float tamanoEscenario = 1f;   // ancho del Image Target en unidades de Unity
    public float velocidad = 0.5f;       // escenarios recorridos por segundo
    public float velocidadGiro = 720f;   // grados por segundo

    Rigidbody rb;
    Vector3 posicionInicial;
    Quaternion rotacionInicial;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        posicionInicial = transform.localPosition;
        rotacionInicial = transform.localRotation;
    }

    void FixedUpdate()
    {
        // Mientras el marcador no se ve, el Rigidbody queda congelado (ARTargetEstado).
        if (rb.isKinematic || joystick == null || referencia == null) return;

        // Dirección del joystick proyectada sobre el plano del Image Target
        Vector3 direccion = referencia.right * joystick.Horizontal + referencia.forward * joystick.Vertical;
        if (direccion.sqrMagnitude > 1f) direccion.Normalize();

        // Se conserva la componente vertical para que la gravedad siga actuando
        Vector3 vertical = Vector3.Project(Velocidad, referencia.up);
        Velocidad = direccion * velocidad * tamanoEscenario + vertical;

        // El personaje mira hacia donde camina
        if (direccion.sqrMagnitude > 0.01f)
        {
            Quaternion objetivo = Quaternion.LookRotation(direccion, referencia.up);
            rb.MoveRotation(Quaternion.RotateTowards(rb.rotation, objetivo, velocidadGiro * Time.fixedDeltaTime));
        }

        // Si cae fuera del escenario, vuelve al centro
        float altura = Vector3.Dot(rb.position - referencia.position, referencia.up);
        if (altura < -tamanoEscenario * 0.5f) Reaparecer();
    }

    public void Reaparecer()
    {
        transform.localPosition = posicionInicial;
        transform.localRotation = rotacionInicial;
        rb.position = transform.position;
        rb.rotation = transform.rotation;
        Velocidad = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
    }

    // Unity 6 renombró Rigidbody.velocity a linearVelocity
    Vector3 Velocidad
    {
        get
        {
#if UNITY_6000_0_OR_NEWER
            return rb.linearVelocity;
#else
            return rb.velocity;
#endif
        }
        set
        {
#if UNITY_6000_0_OR_NEWER
            rb.linearVelocity = value;
#else
            rb.velocity = value;
#endif
        }
    }
}
