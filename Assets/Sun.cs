using System.Collections;
using UnityEngine;

public class Sun : MonoBehaviour
{

    public Light dl;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Random.InitState(617837557);
        StartCoroutine("ChangeColor");
    }

    IEnumerator  ChangeColor()
    {
        yield return new WaitForSeconds(1.5f);
        dl.color = new Color(Random.Range(0F,1F), Random.Range(0, 1F), Random.Range(0, 1F));
        transform.rotation = Quaternion.Euler(Random.Range(0, 360), Random.Range(0, 360), Random.Range(0, 360));
        dl.intensity = Random.Range(0f, 100f);
        dl.colorTemperature = Random.Range(1500, 20000f);
        StartCoroutine("ChangeColor");
    }
}
