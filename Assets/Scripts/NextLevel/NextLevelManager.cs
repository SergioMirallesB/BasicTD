using UnityEngine;
using UnityEngine.SceneManagement;

public class NextLevelManager : MonoBehaviour
{

    

    public void OnNextLevel()
    {

        SceneManager.LoadScene(Random.Range(5,9));

    }

    public void OnMainMenu()
    {

        SceneManager.LoadScene(1);

    }


}
