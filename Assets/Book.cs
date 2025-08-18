using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public class Book : MonoBehaviour
{
    [SerializeField] private KeyCode key;

    [SerializeField] private bool isInRange;
    [SerializeField] private float range;
    [SerializeField] private LayerMask playerLayer;
    [SerializeField] private Transform origin;

    [SerializeField] private GameObject pressToOpenScreen;
    [SerializeField] private GameObject diaryEntry;

    void OnDrawGizmos() // this draws gizmos for you to see
    {
        Gizmos.color = isInRange ? Color.green : Color.red;
        Gizmos.DrawWireSphere(origin.position, range);
    }

    private void Start()
    {
        pressToOpenScreen.SetActive(false);
        diaryEntry.SetActive(false);
    }
    // Update is called once per frame
    private void Update()
    {
        Interact();
    }

    private void Interact()
    {
        isInRange = Physics.OverlapSphere(origin.position, range, playerLayer).Length > 0;


        switch (isInRange)
        {
            case true:
            {
                pressToOpenScreen.gameObject.SetActive(true);
                if (Input.GetKeyDown(key))
                {
                    pressToOpenScreen.gameObject.SetActive(false);
                    diaryEntry.SetActive(true);
                }

                break;
            }
            case false:
                pressToOpenScreen.gameObject.SetActive(false);
                diaryEntry.gameObject.SetActive(false);
                break;
        }
    }

}
