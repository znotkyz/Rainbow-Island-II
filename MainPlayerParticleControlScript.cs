using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MainPlayerParticleControlScript : MonoBehaviour
{
    public Transform sparkle;

    // Start is called before the first frame update
    void Start()
    {
        sparkle.GetComponent<ParticleSystem>().Stop();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Collectable")
        {
            sparkle.GetComponent<ParticleSystem>().Play();

            StartCoroutine(stopSparkles());
        }

        if (collision.tag == "RedDiamond")
        {
            sparkle.GetComponent<ParticleSystem>().Play();

            StartCoroutine(stopSparkles());
        }
    }

    IEnumerator stopSparkles()
    {
        yield return new WaitForSeconds(2f);

        sparkle.GetComponent<ParticleSystem>().Stop();
    }
}
