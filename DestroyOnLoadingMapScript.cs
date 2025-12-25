using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DestroyOnLoadingMapScript : MonoBehaviour
{
    // Start is called before the first frame update
    private void Start()
    {
        if (SceneManager.GetActiveScene().name == "LoadingMap2Intro")
        {
            this.gameObject.SetActive(false);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
