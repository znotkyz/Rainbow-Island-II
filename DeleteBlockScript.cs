using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeleteBlockScript : MonoBehaviour
{

    private void Awake()
    {
        StartCoroutine(waiter());
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    IEnumerator waiter()
    {
        yield return new WaitForSeconds(100);
        Object.Destroy(this.gameObject);
    }
}
