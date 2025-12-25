using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DestroyEnemyTriggerScript : MonoBehaviour
{
    public GameObject[] DestroyEnemy;

    // Start is called before the first frame update
    void Start()
    {
        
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
            //GoalInObject.SetActive(true);
            //LoadNextLevelObject.SetActive(true);
            Destroy(DestroyEnemy[0]);
            Destroy(DestroyEnemy[1]);
            Destroy(DestroyEnemy[2]);
            Destroy(DestroyEnemy[3]);
            Destroy(DestroyEnemy[4]);
            Destroy(DestroyEnemy[5]);
            Destroy(DestroyEnemy[6]);
            Destroy(DestroyEnemy[7]);
            Destroy(DestroyEnemy[8]);
            //print("GoalIn");
        }
    }
}
