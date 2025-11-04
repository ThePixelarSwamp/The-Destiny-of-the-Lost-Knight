using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuManager : MonoBehaviour
{
    public GameObject controlesPanel;
    public bool controlesUp = false;

    private void Start()
    {
        controlesPanel = GameObject.Find("Controles");
        if (controlesPanel != null)
        {
            controlesPanel.SetActive(false);
        }
    }
    
    public void CargarEscena(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

    public void Bttn_Exit()
    {
        Application.Quit();
    }
    
    public void Bttn_Controles_Activar()
    {
        controlesPanel.SetActive(true);
        controlesUp = true;
    }

    public void Bttn_Controles_Desactivar()
    {
        controlesPanel.SetActive(false);
        controlesUp = false;
    }

}
