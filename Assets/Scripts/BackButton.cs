using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class BackButton : MonoBehaviour
{
    public string targetScene = "MainMenu";

    void Start()
    {
        GetComponent<Button>()?.onClick.AddListener(() =>
            SceneManager.LoadScene(targetScene));
    }
}