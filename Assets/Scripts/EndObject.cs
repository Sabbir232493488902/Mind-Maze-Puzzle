
using UnityEngine;
using UnityEngine.SceneManagement;

public class EndObject : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            int nextScene = SceneManager.GetActiveScene().buildIndex + 1;

            if (nextScene < SceneManager.sceneCountInBuildSettings)
            {
                SceneManager.LoadScene(nextScene);
            }
            else
            {
                if (GameUI.Instance != null)
                    GameUI.Instance.ShowWin();
            }
        }
    }
}
