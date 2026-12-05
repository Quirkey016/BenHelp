using UnityEngine;
using UnityEngine.SceneManagement;

public class WaterDeath : MonoBehaviour
{
    public LayerMask player;
    public int scene;
    private void OnTriggerEnter(Collider other)
    {
        Debug.Log(other.gameObject.name);

        if (other.gameObject.name == "First Person Controller")
        {
            SceneManager.LoadScene(scene);
            Debug.Log(SceneManager.GetActiveScene().name);
        }
    }
}
