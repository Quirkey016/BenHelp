using System.Collections;
using UnityEngine;

public class RANDOM : MonoBehaviour
{
    public Material material;
    public Rigidbody rb;

    void Start()
    {
        material = GetComponent<MeshRenderer>().material;
        rb = GetComponent<Rigidbody>();
        material.color = Random.ColorHSV();
        StartCoroutine("ChangeColor");

    }
    
    IEnumerator ChangeColor()
    {
        material.color = Random.ColorHSV();
        transform.localScale = Vector3.one * Random.Range(0.1f,2f);
        transform.localRotation = Quaternion.Euler(Random.Range(0, 360), Random.Range(0, 360), Random.Range(0, 360));
        yield return new WaitForSeconds(Random.Range(0f, 6f));
        
        Vector3 randomDirection = Random.onUnitSphere;

        rb.AddForce(randomDirection * Random.Range(0f, 10f), ForceMode.Impulse);
   
        StartCoroutine("ChangeColor");
    }
}

