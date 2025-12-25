using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class GameControllerScript : MonoBehaviour
{
    private Animator anim;

    Vector2 startpos;

    SpriteRenderer spriteRenderer;

    private LevelMoveScript levelMoveScript;

    // Start is called before the first frame update

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        anim = GetComponent<Animator>();

        startpos = transform.position;

        levelMoveScript = FindObjectOfType<LevelMoveScript>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy"))
        {
            Die();

            //Destroy(gameObject);
        }
    }

    void Die()
    {
        StartCoroutine(Respawn(0.5f));
    }

    IEnumerator Respawn(float duration)
    {
       // spriteRenderer.enabled = false;
        yield return new WaitForSeconds(duration);
        transform.position = startpos;
        LevelMoveScript.score = 0;
        LevelMoveScript.scoreText.text = "0";
        //spriteRenderer.enabled = true;
    }
}
