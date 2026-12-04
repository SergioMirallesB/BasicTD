using UnityEngine;
using UnityEngine.SceneManagement;

public class NextLevelManager : MonoBehaviour
{

    

    public void OnNextLevel()
    {

        SceneManager.LoadScene(StaticController.GetPersistentData().lastCompletedLevel + 5);

    }

    public void OnMainMenu()
    {

        SceneManager.LoadScene(1);

    }


}
