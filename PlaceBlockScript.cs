using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlaceBlockScript : MonoBehaviour
{
    public Transform playerReference;
    public Transform blockReference;
    public float blockDistance;

    // --

    private void Awake()
    {
        
    }

    // --
    void Start()
    {

    }
    // --
    void Update()
    {
        // Get Key Input
        if (Input.GetKeyDown(KeyCode.X))
        {
            // Call Instantiate Method
            InstantiateBlock();

        }
    }
    // --
    private void InstantiateBlock()
    {
        // Calculate Spawn Position
        Vector3 spawnPosition = playerReference.position + (playerReference.forward * blockDistance);
        // Instantiate Block Prefab
        Transform block = Instantiate(blockReference, spawnPosition, Quaternion.identity, transform);

    }
}
