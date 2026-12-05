using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.SceneManagement;

public class Door : MonoBehaviour
{
    [SerializeField] private KeyCode key;

    [SerializeField] private bool isInRange;
    [SerializeField] private float range;
    [SerializeField] private LayerMask playerLayer;
    [SerializeField] private GameObject player;
    [SerializeField] private Transform origin;

    [SerializeField] private GameObject pressToOpenScreen;
    void OnDrawGizmos() // this draws gizmos for you to see
    {
        Gizmos.color = isInRange ? Color.green : Color.red;
        Gizmos.DrawWireSphere(origin.position, range);
    }

    private void Start()
    {
        pressToOpenScreen.SetActive(false);
    }
    // Update is called once per frame
    private void Update()
    {
        Interact();
        
        transform.LookAt(player.transform);
    }

    private void Interact()
    {
        isInRange = Physics.OverlapSphere(origin.position, range, playerLayer).Length > 0;


        switch (isInRange)
        {
            case true:
            {
                pressToOpenScreen.SetActive(true);
                if (Input.GetKeyDown(KeyCode.E))
                {
                    SceneManager.LoadScene(Random.Range(4, 6));

                }

                break;
            }
            case false:
                pressToOpenScreen.SetActive(false);
                break;
        }
    }

}
