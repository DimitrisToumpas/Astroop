using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public void StartGame()
    {
        StartCoroutine(StartAfterSound());
        //SceneManager.LoadScene("Game"); // το όνομα της σκηνής του παιχνιδιού σου
    }

    public void ResumeGame() 
    {
        
        //gameObject.SetActive(false); // Κλείνει το μενού

    }

    public void QuitGame()
    {
        StartCoroutine(QuitAfterSound());
    }

    public IEnumerator QuitAfterSound()
    {
        yield return new WaitForSecondsRealtime(0.3f);
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    IEnumerator StartAfterSound()
    {
        yield return new WaitForSecondsRealtime(0.3f);
        SceneManager.LoadScene("Game");
    }

}