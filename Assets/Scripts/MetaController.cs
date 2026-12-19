using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;


public class MetaController : MonoBehaviour
{
    [SerializeField] Button continueButton;
    [SerializeField] CanvasGroup panel;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Time.timeScale = 1f;
        panel.alpha = 0;
        panel.interactable = false;
        panel.blocksRaycasts = false;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (GameObject.FindGameObjectWithTag("Ball"))
        {
            Time.timeScale = 0f;
            panel.alpha = 1;
            panel.interactable = true;
            panel.blocksRaycasts = true;
        }
    }

    public void Repetir()
    {
        SceneManager.LoadScene("Test");
    }

}
