using UnityEngine;

public class DoBook : MonoBehaviour
{
    [SerializeField] private KeyCode key;

    [SerializeField] private bool isInRange;
    [SerializeField] private float range;
    [SerializeField] private LayerMask playerLayer;
    [SerializeField] private Transform origin;
public Leave leave;
    [SerializeField] private GameObject pressToOpenScreen;

    void OnDrawGizmos() // this draws gizmos for you to see
    {
        Gizmos.color = isInRange ? Color.green : Color.red;
        Gizmos.DrawWireSphere(origin.position, range);
    }

    private void Start()
    {
        pressToOpenScreen.SetActive(false);
        key = KeyCode.E;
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
                    StartCoroutine(leave.leave());
                }

                break;
            }
            case false:
                pressToOpenScreen.gameObject.SetActive(false);
                break;
        }
    }

}
