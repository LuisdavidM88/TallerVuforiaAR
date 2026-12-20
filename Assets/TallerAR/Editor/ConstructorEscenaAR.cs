using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;
using UnityEngine.UI;
using Vuforia;

/// <summary>
/// Menú "Taller AR > Construir escena".
/// Arma todo el contenido virtual sobre el Image Target que ya exista en la escena:
/// piso, muros, jugador con Rigidbody, piezas coleccionables, Canvas con el
/// Fixed Joystick, textos de puntaje/aviso y el GameManager.
/// Se puede ejecutar varias veces: borra lo anterior y lo vuelve a crear.
/// </summary>
public static class ConstructorEscenaAR
{
    const string CarpetaRaiz = "Assets/TallerAR";
    const string CarpetaMateriales = "Assets/TallerAR/Materiales";

    [MenuItem("Taller AR/Construir escena")]
    public static void Construir()
    {
        var imageTarget = Object.FindFirstObjectByType<ImageTargetBehaviour>();
        if (imageTarget == null)
        {
            EditorUtility.DisplayDialog("Taller AR",
                "No hay un Image Target en la escena.\n\nAgrégalo con GameObject > Vuforia Engine > Image Target, " +
                "elige tu base de datos e imagen, y vuelve a ejecutar este menú.", "OK");
            return;
        }

        Transform target = imageTarget.transform;

        // 1. Limpiar lo creado antes
        var anterior = target.Find("EscenarioAR");
        if (anterior != null) Object.DestroyImmediate(anterior.gameObject);
        foreach (var nombre in new[] { "CanvasAR", "GameManagerAR" })
        {
            var go = GameObject.Find(nombre);
            if (go != null) Object.DestroyImmediate(go);
        }

        // 2. Tamaño real del marcador en la escena
        Vector2 medida = MedirTarget(imageTarget);
        float ancho = medida.x, largo = medida.y;
        float s = Mathf.Min(ancho, largo);

        // 3. Materiales
        Material matPiso = CrearMaterial("Piso", new Color(0.22f, 0.55f, 0.35f));
        Material matMuro = CrearMaterial("Muro", new Color(0.35f, 0.35f, 0.4f));
        Material matJugador = CrearMaterial("Jugador", new Color(0.15f, 0.45f, 0.95f));
        Material matFrente = CrearMaterial("Frente", Color.white);
        Material matPieza = CrearMaterial("Pieza", new Color(1f, 0.8f, 0.1f));

        // 4. Escenario (hijo del Image Target)
        var escenario = new GameObject("EscenarioAR");
        escenario.transform.SetParent(target, false);
        Transform e = escenario.transform;

        float grosor = 0.02f * s;
        Crear(PrimitiveType.Cube, "Piso", e, target,
              new Vector3(0, -grosor / 2f, 0), Quaternion.identity,
              new Vector3(ancho, grosor, largo), matPiso);

        float alturaMuro = 0.08f * s;
        Crear(PrimitiveType.Cube, "MuroNorte", e, target, new Vector3(0, alturaMuro / 2f, largo / 2f), Quaternion.identity, new Vector3(ancho, alturaMuro, grosor), matMuro);
        Crear(PrimitiveType.Cube, "MuroSur", e, target, new Vector3(0, alturaMuro / 2f, -largo / 2f), Quaternion.identity, new Vector3(ancho, alturaMuro, grosor), matMuro);
        Crear(PrimitiveType.Cube, "MuroEste", e, target, new Vector3(ancho / 2f, alturaMuro / 2f, 0), Quaternion.identity, new Vector3(grosor, alturaMuro, largo), matMuro);
        Crear(PrimitiveType.Cube, "MuroOeste", e, target, new Vector3(-ancho / 2f, alturaMuro / 2f, 0), Quaternion.identity, new Vector3(grosor, alturaMuro, largo), matMuro);

        // Jugador: cápsula con Rigidbody, gravedad y rotaciones congeladas
        float escalaJugador = 0.08f * s; // altura total = 2 * escala
        var jugador = Crear(PrimitiveType.Capsule, "Player", e, target,
                            new Vector3(0, escalaJugador * 1.3f, 0), Quaternion.identity,
                            Vector3.one * escalaJugador, matJugador);
        jugador.tag = "Player";

        var frente = GameObject.CreatePrimitive(PrimitiveType.Cube);
        frente.name = "Frente";
        Object.DestroyImmediate(frente.GetComponent<Collider>());
        frente.transform.SetParent(jugador.transform, false);
        frente.transform.localPosition = new Vector3(0f, 0.45f, 0.45f);
        frente.transform.localScale = Vector3.one * 0.3f;
        frente.GetComponent<Renderer>().sharedMaterial = matFrente;

        var rb = jugador.AddComponent<Rigidbody>();
        rb.mass = 1f;
        rb.useGravity = true;
        rb.constraints = RigidbodyConstraints.FreezeRotation;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;

        var player = jugador.AddComponent<PlayerAR>();
        player.referencia = target;
        player.tamanoEscenario = s;

        // Piezas coleccionables
        Vector2[] puntos =
        {
            new Vector2( 0.32f,  0.30f), new Vector2(-0.32f,  0.30f),
            new Vector2( 0.32f, -0.30f), new Vector2(-0.32f, -0.30f),
            new Vector2( 0.00f,  0.38f), new Vector2( 0.00f, -0.38f)
        };
        float tamPieza = 0.05f * s;
        for (int i = 0; i < puntos.Length; i++)
        {
            var pieza = Crear(PrimitiveType.Cube, "Pieza_" + (i + 1), e, target,
                              new Vector3(puntos[i].x * ancho, tamPieza * 1.4f, puntos[i].y * largo),
                              Quaternion.Euler(45f, 0f, 35.26f),
                              Vector3.one * tamPieza, matPieza);
            pieza.GetComponent<Collider>().isTrigger = true;
            pieza.AddComponent<Coleccionable>();
        }

        // 5. Interfaz: Canvas, Fixed Joystick y textos
        var canvasGO = new GameObject("CanvasAR", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        var canvas = canvasGO.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var escalador = canvasGO.GetComponent<CanvasScaler>();
        escalador.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        escalador.referenceResolution = new Vector2(1920, 1080);
        escalador.matchWidthOrHeight = 0.5f;

        if (Object.FindFirstObjectByType<EventSystem>() == null)
        {
            var es = new GameObject("EventSystem", typeof(EventSystem));
#if ENABLE_INPUT_SYSTEM
            es.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
#else
            es.AddComponent<StandaloneInputModule>();
#endif
            Undo.RegisterCreatedObjectUndo(es, "EventSystem");
        }

        Joystick joystick = InstanciarFixedJoystick(canvasGO.transform);
        player.joystick = joystick;

        Text puntaje = CrearTexto("TextoPuntaje", canvasGO.transform, new Vector2(0f, 1f),
                                  new Vector2(40f, -40f), new Vector2(0f, 1f), 48, TextAnchor.UpperLeft, "Piezas: 0 / 0");
        Text aviso = CrearTexto("TextoAviso", canvasGO.transform, new Vector2(0.5f, 1f),
                                new Vector2(0f, -140f), new Vector2(0.5f, 1f), 56, TextAnchor.UpperCenter, "Apunta la cámara al marcador");

        // 6. GameManager
        var gmGO = new GameObject("GameManagerAR");
        var gm = gmGO.AddComponent<ARGameManager>();
        gm.textoPuntaje = puntaje;
        gm.textoAviso = aviso;

        // 7. Estado del marcador en el Image Target
        var estado = imageTarget.GetComponent<ARTargetEstado>();
        if (estado == null) estado = imageTarget.gameObject.AddComponent<ARTargetEstado>();
        estado.jugador = rb;

        Undo.RegisterCreatedObjectUndo(escenario, "Escenario AR");
        Undo.RegisterCreatedObjectUndo(canvasGO, "Canvas AR");
        Undo.RegisterCreatedObjectUndo(gmGO, "GameManager AR");
        EditorUtility.SetDirty(imageTarget.gameObject);
        EditorSceneManager.MarkSceneDirty(imageTarget.gameObject.scene);
        AssetDatabase.SaveAssets();
        Selection.activeGameObject = escenario;

        string extra = joystick == null
            ? "\n\nATENCIÓN: no se encontró el prefab \"Fixed Joystick\". Importa el Joystick Pack desde el Asset Store y vuelve a ejecutar el menú."
            : "";
        EditorUtility.DisplayDialog("Taller AR",
            $"Escena construida sobre \"{imageTarget.name}\" ({ancho:0.###} x {largo:0.###}).\n\n" +
            "Falta un paso manual: selecciona ARCamera > Vuforia Behaviour > World Center Mode = SPECIFIC_TARGET " +
            "y arrastra el Image Target al campo World Center. Guarda la escena (Ctrl+S)." + extra, "OK");
    }

    // ---------- Utilidades ----------

    static Vector2 MedirTarget(ImageTargetBehaviour it)
    {
        var renderers = it.GetComponentsInChildren<Renderer>(true);
        if (renderers.Length > 0)
        {
            Bounds b = renderers[0].bounds;
            foreach (var r in renderers) b.Encapsulate(r.bounds);
            if (b.size.x > 0.0001f && b.size.z > 0.0001f) return new Vector2(b.size.x, b.size.z);
        }
        return Vector2.one; // valor por defecto si no se puede medir
    }

    static GameObject Crear(PrimitiveType tipo, string nombre, Transform padre, Transform target,
                            Vector3 posicionMundo, Quaternion rotacion, Vector3 escalaMundo, Material mat)
    {
        var go = GameObject.CreatePrimitive(tipo);
        go.name = nombre;
        go.transform.SetParent(padre, false);
        go.transform.position = target.position + target.rotation * posicionMundo;
        go.transform.rotation = target.rotation * rotacion;
        Vector3 ls = padre.lossyScale;
        go.transform.localScale = new Vector3(escalaMundo.x / ls.x, escalaMundo.y / ls.y, escalaMundo.z / ls.z);
        go.GetComponent<Renderer>().sharedMaterial = mat;
        return go;
    }

    static Material CrearMaterial(string nombre, Color color)
    {
        if (!AssetDatabase.IsValidFolder(CarpetaRaiz)) AssetDatabase.CreateFolder("Assets", "TallerAR");
        if (!AssetDatabase.IsValidFolder(CarpetaMateriales)) AssetDatabase.CreateFolder(CarpetaRaiz, "Materiales");

        string ruta = $"{CarpetaMateriales}/{nombre}.mat";
        var mat = AssetDatabase.LoadAssetAtPath<Material>(ruta);
        if (mat == null)
        {
            Shader shader = GraphicsSettings.currentRenderPipeline != null
                ? Shader.Find("Universal Render Pipeline/Lit")
                : Shader.Find("Standard");
            if (shader == null) shader = Shader.Find("Standard");
            mat = new Material(shader);
            AssetDatabase.CreateAsset(mat, ruta);
        }
        mat.color = color;
        EditorUtility.SetDirty(mat);
        return mat;
    }

    static Joystick InstanciarFixedJoystick(Transform canvas)
    {
        foreach (string guid in AssetDatabase.FindAssets("Fixed Joystick t:Prefab"))
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(AssetDatabase.GUIDToAssetPath(guid));
            if (prefab == null || prefab.GetComponent<FixedJoystick>() == null) continue;

            var instancia = (GameObject)PrefabUtility.InstantiatePrefab(prefab, canvas);
            var rt = instancia.GetComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.zero;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = new Vector2(260f, 260f);
            return instancia.GetComponent<Joystick>();
        }
        return null;
    }

    static Text CrearTexto(string nombre, Transform padre, Vector2 ancla, Vector2 posicion, Vector2 pivote,
                           int tamano, TextAnchor alineacion, string contenido)
    {
        var go = new GameObject(nombre, typeof(RectTransform), typeof(Text), typeof(Outline));
        go.transform.SetParent(padre, false);
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = ancla;
        rt.anchorMax = ancla;
        rt.pivot = pivote;
        rt.anchoredPosition = posicion;
        rt.sizeDelta = new Vector2(1000f, 90f);

        var texto = go.GetComponent<Text>();
        texto.font = FuenteBase();
        texto.fontSize = tamano;
        texto.alignment = alineacion;
        texto.color = Color.white;
        texto.text = contenido;
        texto.raycastTarget = false;
        go.GetComponent<Outline>().effectDistance = new Vector2(2f, -2f);
        return texto;
    }

    static Font FuenteBase()
    {
        try { return Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"); }
        catch { return Resources.GetBuiltinResource<Font>("Arial.ttf"); }
    }
}
