using UnityEngine;
using UnityEngine.SceneManagement;

public class WinCollider : MonoBehaviour
{
    [Header("Touch options")]
    [SerializeField] string requiredTag = "Player";

    public void ResetScene()
    {
        var s = SceneManager.GetActiveScene();
        SceneManager.LoadScene(s.buildIndex);
    }

    void OnCollisionEnter2D(Collision2D other)
    {
        if (other.collider.CompareTag(requiredTag)) ResetScene();
    }
}