using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class HealthManagerScript : MonoBehaviour
{
    public static int health = 3;

    public Image[] hearts;

    public Sprite fullHeart;

    public Sprite emptyHeart;

    // Start is called before the first frame update
    private void Start()
    {
        /*if (SceneManager.GetActiveScene().name == "LoadingMap2Intro")
        {
            this.gameObject.SetActive(false);
        }*/
    }

    // Update is called once per frame
    void Update()
    {
        foreach (Image img in hearts)
        {
            img.sprite = emptyHeart;
        }
        for (int i = 0; i < health; i++)
        {
            hearts[i].sprite = fullHeart;
        }
    }
}
