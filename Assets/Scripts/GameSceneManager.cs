using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameSceneManager : MonoBehaviour
{
    public void ReloadLevel()
    {
        Debug.Log("ReloadLevel Called");
        StartCoroutine(ReloadLevelRoutine());
    }

    IEnumerator ReloadLevelRoutine()
    {
        Debug.Log("Waiting before reload...");
        yield return new WaitForSeconds(1f);

        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        Debug.Log("Reloading Scene: " + currentSceneIndex);

        SceneManager.LoadScene(currentSceneIndex);
    }
}