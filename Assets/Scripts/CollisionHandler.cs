using UnityEngine;

public class CollisionHandler : MonoBehaviour
{
    [SerializeField] GameObject destroyedVFX;

    GameSceneManager gameSceneManager;
    bool hasCrashed = false;

    private void Start()
    {
        gameSceneManager = FindFirstObjectByType<GameSceneManager>();

        if (gameSceneManager == null)
        {
            Debug.LogError("GameSceneManager NOT FOUND!");
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Collision Happened with: " + other.name);

        if (hasCrashed) return;

        hasCrashed = true;

        if (destroyedVFX != null)
        {
            Instantiate(destroyedVFX, transform.position, Quaternion.identity);
        }

        if (gameSceneManager != null)
        {
            gameSceneManager.ReloadLevel();
        }
    }
}