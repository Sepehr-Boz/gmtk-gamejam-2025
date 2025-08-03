using UnityEngine;
using UnityEngine.SceneManagement;


public class EndMenu : MonoBehaviour{
    public void PlayAgain(){
        SceneManager.LoadScene("Game");
    }

    public void MainMenu(){
        SceneManager.LoadScene("StartMenu");
    }
}