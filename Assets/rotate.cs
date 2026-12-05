using UnityEngine;

public class rotate : MonoBehaviour
{
    private float rot = 0.5f;


    // Update is called once per frame
    void Update()
    {
        transform.Rotate(new Vector3(rot, 0, 0) * Time.deltaTime);
    }
}
