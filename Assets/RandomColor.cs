using UnityEngine;

public class RandomColor : MonoBehaviour
{
    public Material material;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        material = GetComponent<MeshRenderer>().material;
        material.color = Random.ColorHSV();
    }

   
}
