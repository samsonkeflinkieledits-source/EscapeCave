using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class StartMenu : MonoBehaviour
{
    public Image fadePanel;
    public float fadeDuration = 1f;
    public void PlayGame()
    {
        fadePanel.gameObject.SetActive(true);
        StartCoroutine(FadeAndLoad());
    }
    IEnumerator FadeAndLoad()
    {
        float t = 0;

        while (t < fadeDuration)
        {
            t += Time.deltaTime;

            Color c = fadePanel.color;
            c.a = Mathf.Lerp(0, 1, t / fadeDuration);
            fadePanel.color = c;

            yield return null;
        }

        SceneManager.LoadScene(0);
    }
    public void QuitGame()
    {
        Debug.Log("Quit Game");

        Application.Quit();

    }

}
