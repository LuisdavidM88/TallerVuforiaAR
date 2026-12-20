# Taller: Vuforia AR

Experiencia sencilla de realidad aumentada hecha en Unity con Vuforia Engine. Al detectar un Image Target aparece un pequeño escenario sobre la imagen real; un personaje se mueve con un joystick virtual (Joystick Pack) y recoge piezas.

**Autor:** David Morales, Desarrollo de Videojuegos, UDLA

## Requisitos

- Unity 6 (o 2022.3 LTS)
- Vuforia Engine (paquete para Unity) con License Key básica del Vuforia Developer Portal
- Joystick Pack (Asset Store, gratuito)
- Webcam (Vuforia Configuration > Webcam > Camera Device)

## Configuración de Vuforia

1. License Manager: crear una licencia básica y copiar la License Key.
2. Target Manager: crear una base de datos tipo Device, agregar la imagen (Single Image) y descargarla en formato Unity Editor.
3. Importar el paquete de Vuforia Engine y luego el `.unitypackage` de la base de datos.
4. Vuforia Configuration: pegar la License Key y elegir la webcam.
5. Escena: borrar la Main Camera, agregar AR Camera e Image Target (Type: From Database).
6. AR Camera > Vuforia Behaviour > World Center Mode = SPECIFIC_TARGET, World Center = Image Target.

## Scripts

| Script | Función |
|---|---|
| `Scripts/PlayerAR.cs` | Mueve al jugador con el Fixed Joystick usando los ejes del Image Target, conserva la gravedad, lo orienta hacia donde camina y lo reubica si cae. |
| `Scripts/Coleccionable.cs` | Pieza que gira y se recoge con `OnTriggerEnter` al tocar al jugador. |
| `Scripts/ARGameManager.cs` | Cuenta las piezas y muestra el puntaje y los avisos en pantalla. |
| `Scripts/ARTargetEstado.cs` | Escucha `OnTargetStatusChanged` de Vuforia; si se pierde el marcador congela el Rigidbody del jugador y muestra un aviso. |
| `Editor/ConstructorEscenaAR.cs` | Menú **Taller AR > Construir escena**: arma el piso, los muros, el jugador (Rigidbody, gravedad, rotación congelada), las piezas, el Canvas con el Fixed Joystick, los textos y el GameManager sobre el Image Target. |

## Uso

1. Con el Image Target en la escena, ejecutar **Taller AR > Construir escena**.
2. Configurar World Center Mode (paso 6).
3. Play y mostrar la imagen a la webcam. Mover el joystick con el mouse.
