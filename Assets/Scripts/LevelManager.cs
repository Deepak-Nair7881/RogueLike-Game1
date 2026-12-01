using UnityEngine;
using System.Collections.Generic;
public class LevelManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public static LevelManager instance;
    public Rigidbody2D player;
    public List<Level> levels;
    public Level currentLevel;
    private Level previousLevel;
    private int currentLevelIndex = 0;
    private int previousLevelIndex = -1;
    public CameraMove cameraMove;
    public bool isTransitioning = false;

    void Awake()
    {
        instance=this;
    }

    void Start()
    {
        currentLevel=Instantiate(levels[currentLevelIndex],Vector3.zero,Quaternion.identity);
        cameraMove.setBounds(currentLevel.tilemap);
        cameraMove.snapToPlayer(currentLevel.spawnPoint.position);
    }
    // Update is called once per frame
    public void switchLevel()
    {
        previousLevelIndex=currentLevelIndex;
        previousLevel=currentLevel;
        currentLevelIndex++;
        currentLevel=Instantiate(levels[currentLevelIndex],Vector3.zero,Quaternion.identity);
        cameraMove.setBounds(currentLevel.tilemap);
        player.position=currentLevel.spawnPoint.position;
        cameraMove.snapToPlayer(currentLevel.spawnPoint.position);
        Destroy(previousLevel.gameObject);

    }
    void FixedUpdate()
    {
        
    }
}
