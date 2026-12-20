using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Lleva la cuenta de piezas recogidas y muestra los avisos en pantalla.
/// </summary>
public class ARGameManager : MonoBehaviour
{
    public static ARGameManager Instancia { get; private set; }

    public Text textoPuntaje;
    public Text textoAviso;

    int total;
    int recogidos;
    bool completado;

    void Awake()
    {
        Instancia = this;
    }

    void Start()
    {
        Actualizar();
    }

    public void Registrar()
    {
        total++;
        Actualizar();
    }

    public void Recolectar()
    {
        recogidos++;
        Actualizar();

        if (recogidos >= total && textoAviso != null)
        {
            completado = true;
            textoAviso.text = "¡Recogiste todas las piezas!";
            textoAviso.enabled = true;
        }
    }

    // La llama ARTargetEstado cuando el marcador se pierde o se encuentra
    public void MostrarAviso(bool mostrar)
    {
        if (completado || textoAviso == null) return;
        textoAviso.text = "Apunta la cámara al marcador";
        textoAviso.enabled = mostrar;
    }

    void Actualizar()
    {
        if (textoPuntaje != null) textoPuntaje.text = $"Piezas: {recogidos} / {total}";
    }
}
