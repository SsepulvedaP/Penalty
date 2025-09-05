using UnityEngine;

public class UIController : MonoBehaviour
{
    [Header("Referencias a Canvases")]
    public GameObject canvasMenu;
    public GameObject timeBonusCanvas;

    /// <summary>
    /// Llamar desde el botón: apaga CanvasMenu y enciende Time‑Bonus.
    /// </summary>
    public void ShowTimeBonus()
    {
        canvasMenu.SetActive(false);
        timeBonusCanvas.SetActive(true);
    }
}
