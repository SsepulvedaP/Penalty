using UnityEngine;

// Coloca este script en tu cámara principal (la que ve el juego y la UI).
public class Aspecto : MonoBehaviour
{
    // La proporción de pantalla que queremos (ej. 1080 / 1920 = 0.5625)
    public float targetAspect = 9.0f / 16.0f;

    void Start()
    {
        // Obtenemos la cámara a la que está adjunto este script.
        Camera mainCamera = GetComponent<Camera>();

        // Obtenemos la proporción de la ventana actual del juego.
        float windowAspect = (float)Screen.width / (float)Screen.height;

        // Calculamos el factor de escala para ajustar nuestra vista.
        float scaleHeight = windowAspect / targetAspect;

        // Rectángulo que definirá el área de renderizado de la cámara.
        Rect cameraRect = mainCamera.rect;

        // Si la pantalla es más ancha de lo que necesitamos...
        if (scaleHeight < 1.0f)
        {
            cameraRect.width = scaleHeight;
            cameraRect.height = 1.0f;
            cameraRect.x = (1.0f - scaleHeight) / 2.0f;
            cameraRect.y = 0;
        }
        // Si la pantalla es más alta de lo que necesitamos (menos común en PC)...
        else
        {
            float scaleWidth = 1.0f / scaleHeight;
            cameraRect.width = 1.0f;
            cameraRect.height = scaleWidth;
            cameraRect.x = 0;
            cameraRect.y = (1.0f - scaleWidth) / 2.0f;
        }

        // Aplicamos el nuevo rectángulo a la cámara.
        mainCamera.rect = cameraRect;
    }
}