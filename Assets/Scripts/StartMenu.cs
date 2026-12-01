using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class StartMenu : MonoBehaviour
{
   

   
    public Image fadeImage;
    public float fadeDuration = 1f;

    public void PlayGame()
    {
        Debug.Log("Started");
        StartCoroutine(FadeAndLoad());
    }

    public void QuitGame()
    {
        StartCoroutine(FadeAndQuit());
    }

    IEnumerator FadeAndLoad()
    {
        yield return StartCoroutine(FadeToBlack());

        SceneManager.LoadScene(0);
    }

    IEnumerator FadeAndQuit()
    {
        yield return StartCoroutine(FadeToBlack());

        Application.Quit();

        // For testing in the editor
        Debug.Log("Quit Game");
    }

    IEnumerator FadeToBlack()
    {
        float timer = 0f;
        Color color = fadeImage.color;

        while (timer < fadeDuration)
        {
            timer += Time.deltaTime;

            color.a = Mathf.Lerp(0f, 1f, timer / fadeDuration);
            fadeImage.color = color;

            yield return null;
        }
    }
}


