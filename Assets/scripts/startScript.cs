using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.UI;
using Unity.VisualScripting;
public class startScript : MonoBehaviour
{
    public TMP_Text loading;
    public RawImage menuBack;

    public RawImage loadingback;

    public Button strt;

    public Button quit;

    void Start()
    {
        menuBack.gameObject.SetActive(true);
        loadingback.gameObject.SetActive(false);
        loading.gameObject.SetActive(false);
        strt.gameObject.SetActive(true);
        quit.gameObject.SetActive(true);
    }

    public void startGame()
    {
        menuBack.gameObject.SetActive(false);
        loadingback.gameObject.SetActive(true);
        loading.gameObject.SetActive(true);
        strt.gameObject.SetActive(false);
        quit.gameObject.SetActive(false);
        SceneManager.LoadScene("city");
    }

    public void exitGame()
    {
        Application.Quit();
    }
}
