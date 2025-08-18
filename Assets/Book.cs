using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Book : MonoBehaviour
{
    [SerializeField] private KeyCode key;

    private bool _isInRange;
    [SerializeField] private float range;
    [SerializeField] private LayerMask playerLayer;
    [SerializeField] private Transform origin;

    void OnDrawGizmos() // this draws gizmos for you to see
    {
        Gizmos.color = _isInRange ? Color.green : Color.red;
        Gizmos.DrawWireSphere(origin.position, range);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private 
}
