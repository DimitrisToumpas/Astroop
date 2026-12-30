  using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public void StartGame()
    {
        SceneManager.LoadScene("Game"); // το όνομα της σκηνής του παιχνιδιού σου
    }

    public void ResumeGame() 
    {
        
        //gameObject.SetActive(false); // Κλείνει το μενού

    }

    public void QuitGame()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}