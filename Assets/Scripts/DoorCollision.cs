using UnityEngine;
using System.Collections.Generic;
public class DoorCollision : MonoBehaviour
{
    public LevelManager levelManager;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            LevelManager.instance.switchLevel();
            // Add your logic here for what happens when the player enters the door trigger
        }
    }
    
    // Update is called once per frame
    void Update()
    {
        
    }
}
