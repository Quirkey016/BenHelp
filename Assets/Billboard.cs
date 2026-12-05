using UnityEngine;

public class Billboard : MonoBehaviour
{
    public  GameObject cam;
    private void LateUpdate()
    {
        transform.LookAt(2 * transform.position - cam.transform.position);
        
    }
}
