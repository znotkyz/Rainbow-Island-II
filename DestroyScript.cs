using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DestroyScript : MonoBehaviour
{


    // Start is called before the first frame update
    void Start()
    {
        GameObject Script = GameObject.FindGameObjectWithTag("LevelMove");
        if (Script)
            Destroy(Script);

        GameObject ScriptUI = GameObject.FindGameObjectWithTag("UIText");
        if (ScriptUI)
            Destroy(ScriptUI);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
