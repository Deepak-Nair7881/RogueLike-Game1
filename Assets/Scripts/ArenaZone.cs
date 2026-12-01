using UnityEngine;

public class ArenaZone : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }
    public void OnTriggerEnter2D(Collider2D other)
    {
        if(other.CompareTag("Player"))
        {
            Camera.main.GetComponent<CameraMove>().setBounds(GetComponent<Collider2D>().bounds);
            Camera.main.GetComponent<CameraMove>().zoomOut();
            Camera.main.GetComponent<CameraMove>().snapToPlayer(other.transform.position);
        }
    }
    public void OnTriggerExit2D(Collider2D other)
    {
        if(other.CompareTag("Player"))
        {
            Camera.main.GetComponent<CameraMove>().setBounds(GetComponentInParent<Level>().tilemap);
            Camera.main.GetComponent<CameraMove>().zoomIn();
            Camera.main.GetComponent<CameraMove>().snapToPlayer(other.transform.position);
        }
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
