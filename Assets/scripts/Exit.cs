using UnityEngine;
using UnityEngine.SceneManagement;

public class Exit : MonoBehaviour
{

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Salir();
        }
    }

    public void Salir()
    {
        SceneManager.LoadScene("menu");
    }
}
