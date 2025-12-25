using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GoalInLoadScript : MonoBehaviour
{
    public GameObject GoalInObject;

    public GameObject LoadNextLevelObject;

    public GameObject trigger;

    public GameObject[] DestroyEnemy;


    // Start is called before the first frame update
    void Start()
    {
        GoalInObject.SetActive(false);
        LoadNextLevelObject.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Player")
        {
            //GoalIn();
            GoalInObject.SetActive(true);
            LoadNextLevelObject.SetActive(true);
            Destroy(DestroyEnemy[0]);
            Destroy(DestroyEnemy[1]);
            Destroy(DestroyEnemy[2]);
            Destroy(DestroyEnemy[3]);
            Destroy(DestroyEnemy[4]);
            Destroy(DestroyEnemy[5]);
            Destroy(DestroyEnemy[6]);
            Destroy(DestroyEnemy[7]);
            Destroy(DestroyEnemy[8]);
            Destroy(DestroyEnemy[9]);
            Destroy(DestroyEnemy[10]);
            print("GoalIn");
        }
    }

    /*IEnumerator GoalIn()
    {
        yield return new WaitForSeconds(.4f);
        GoalInObject.SetActive(true);
        //yield return new WaitForSeconds(5);
        //LoadNextLevelObject.SetActive(true);
    }*/
}
