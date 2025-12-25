using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemDropScript : MonoBehaviour
{
    private Rigidbody2D itemRB;

    public float dropForce = 5;

    public int scoreValue = 400;

    [SerializeField] private AudioSource collectionSoundEffect;

    // Start is called before the first frame update
    void Start()
    {
        itemRB = GetComponent<Rigidbody2D>();

        itemRB.AddForce(Vector2.up * dropForce, ForceMode2D.Impulse);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            LevelMoveScript.instance.AddScore(scoreValue);
            Destroy(gameObject);
        }
    }
}
