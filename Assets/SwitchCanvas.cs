using UnityEngine;

public class SwitchCanvas : MonoBehaviour
{
    [Header("Canvases para controlar")]
    public GameObject[] canvases;

    /// <summary>
    /// Activa el canvas en la posición index, desactiva los demás.
    /// </summary>
    /// <param name="index">Índice del canvas a mostrar</param>
    public void ShowCanvas(int index)
    {
        for (int i = 0; i < canvases.Length; i++)
        {
            canvases[i].SetActive(i == index);
        }
    }
}
