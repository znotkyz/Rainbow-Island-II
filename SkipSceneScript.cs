using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SkipSceneScript : MonoBehaviour
{
    [SerializeField] private string sceneNextToLoad;

    [SerializeField] private string sceneBackToLoad;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.N))
        {
            SceneManager.LoadScene(sceneNextToLoad);
        }

        if (Input.GetKeyDown(KeyCode.B))
        {
            SceneManager.LoadScene(sceneBackToLoad);
        }

    }
}
