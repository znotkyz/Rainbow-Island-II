using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class ShowPickupScript : MonoBehaviour
{
    private InventoryScript inventory;

    public GameObject itemButton;

    // Start is called before the first frame update
    private void Start()
    {
      inventory = GameObject.FindGameObjectWithTag("LevelMove").GetComponent<InventoryScript>();
    }

    // Update is called once per frame
    void Update()
    {
       
    }

    public void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            for (int i = 0; i < inventory.slots.Length; i++)
            {
                if (inventory.isFull[i] == false)
                { // check whether the slot is EMPTY

                    inventory.isFull[i] = true;

                    //Instantiate(effect, transform.position, Quaternion.identity);

                    //inventory.items[i] = 1; // makes sure that the slot is now considered FULL

                    Instantiate(itemButton, inventory.slots[i].transform, false); // spawn the button so that the player can interact with it

                    Destroy(gameObject);
                    break;
                }
            }
        }
    }

    /*public void ResetItem()
    {
        if (HealthManagerScript.health == 0)
        {
            inventory.slots[0].SetActive(true);
        }
    }*/
}
