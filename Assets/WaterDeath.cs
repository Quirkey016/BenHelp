using UnityEngine;
using UnityEngine.SceneManagement;

public class WaterDeath : MonoBehaviour
{
    public LayerMask player;
    public int scene;
    private void OnTriggerEnter(Collider other)
    {
        

        if (other.gameObject.layer == player)
        {
            SceneManager.LoadScene(scene);
        }
    }
}
