using UnityEngine;
using UnityEngine.SceneManagement;

public class StartMenuController : MonoBehaviour
{

    public void OnStartClick()
    {
        SceneManager.LoadScene("SampleScene");
    }

}
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    