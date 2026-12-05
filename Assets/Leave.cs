using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.SceneManagement;

public class Leave : MonoBehaviour
{
    public float waitFor;
    public int scene;
     void Start()
     {
         
     }

     public IEnumerator leave()
     {
         waitFor = Random.Range(10f, 15f);
         yield return new WaitForSeconds(waitFor);
         SceneManager.LoadScene(scene);
     }
}
