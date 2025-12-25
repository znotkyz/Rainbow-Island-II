using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GroundCheckScript : MonoBehaviour
{
    [SerializeField] private Transform rayCastOrigin;

    [SerializeField] private Transform playerFeet;

    [SerializeField] private LayerMask layerMask;

    //[SerializeField] private LayerMask rainbowMask;


    private RaycastHit2D Hit2D;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        GroundCheckMethod();
    }

    private void GroundCheckMethod()
    {
        Hit2D = Physics2D.Raycast(rayCastOrigin.position, -Vector2.up, 100f, layerMask);

        if (Hit2D != false)
        {
            Vector2 temp = playerFeet.position;

            temp.y = Hit2D.point.y;

            playerFeet.position = temp;
        }
    }

    /*private void GroundCheckMethod1()
    {
        Hit2D = Physics2D.Raycast(rayCastOrigin.position, -Vector2.up, 100f, rainbowMask);

        if (Hit2D != false)
        {
            Vector2 temp = playerFeet.position;

            temp.y = Hit2D.point.y;

            playerFeet.position = temp;
        }
    }*/
}
