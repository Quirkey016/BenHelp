using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StrangeWater : MonoBehaviour
{
    float rot;
    float posRot = 1f;
    float negRot = -1f;
    
    public float moveDistance = 3f;
    public float speed = 0.2f;
    public float waitTime;
    
    private Vector3 startPos;
    private Vector3 topPos;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        startPos = transform.position;
        topPos = startPos + Vector3.up * moveDistance;
        StartCoroutine(MoveSequence());
        StartCoroutine(changeDir());

    }
    // Update is called once per frame
    void Update()
    {
    
        // Multiply by Time.deltaTime for frame-rate independent rotation
        transform.Rotate(new Vector3(0, rot, 0) * Time.deltaTime);
    }

    private IEnumerator changeDir()
    {
        rot = -1;
        yield return new WaitForSeconds(Random.Range(1, 25));
        rot = 1;
        yield return new WaitForSeconds(Random.Range(1, 25));
        StartCoroutine(changeDir());

    }

private IEnumerator MoveSequence()
    {
        yield return MoveToPosition(topPos);
        waitTime = Random.Range(0, 3);
        yield return new WaitForSeconds(waitTime);
        yield return MoveToPosition(startPos);
        StartCoroutine(MoveSequence());

    }

private IEnumerator MoveToPosition(Vector3 target)
{
    while (Vector3.Distance(transform.position, target) > 0.001f)
    {
        transform.position = Vector3.MoveTowards(
            transform.position,
            target,
            speed * Time.deltaTime
        );
        yield return null;
    }

    transform.position = target;

}
}