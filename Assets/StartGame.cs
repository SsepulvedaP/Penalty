using UnityEngine;

public class StartGame : MonoBehaviour
{
    [SerializeField] private GameObject timerText;
    [SerializeField] private GameObject jBoca;
    [SerializeField] private GameObject jRiver;
    [SerializeField] private GameObject jIndependiente;
    [SerializeField] private GameObject jRacing;
    [SerializeField] private GameObject jSanLorenzo;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        timerText.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        validatorStartGame();
    }

    void validatorStartGame(){
        if(jBoca.activeSelf || jRiver.activeSelf || jIndependiente.activeSelf || jRacing.activeSelf || jSanLorenzo.activeSelf){
            timerText.SetActive(true);
        }   
    }
}
