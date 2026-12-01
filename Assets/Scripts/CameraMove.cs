using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.Rendering.Universal;
public class CameraMove : MonoBehaviour
{
    public Transform player;
    // public Tilemap tilemap;
    private Vector2 mapMin,mapMax;
    private float resolutionX,resolutionY;
    private PixelPerfectCamera pixelPerfectCamera;
    private Vector3 cameraVelocity;
    private Vector3 targetPosition;
    public float smoothTime = 0.25f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        pixelPerfectCamera = GetComponent<PixelPerfectCamera>();
        targetPosition = transform.position;
        resolutionX = pixelPerfectCamera.refResolutionX;
        resolutionY = pixelPerfectCamera.refResolutionY;
    }
    public void setBounds(Tilemap tilemap)
    {
        tilemap.CompressBounds();
        BoundsInt bounds= tilemap.cellBounds;
        mapMin = tilemap.CellToWorld(bounds.min);
        mapMax = tilemap.CellToWorld(bounds.max);
        
    }
    public void setBounds(Bounds bounds)
    {
        mapMin = bounds.min;
        mapMax = bounds.max;
    }
    public void zoomOut()
    {
        pixelPerfectCamera.refResolutionX = Mathf.RoundToInt(resolutionX * 2f);
        pixelPerfectCamera.refResolutionY = Mathf.RoundToInt(resolutionY * 2f);
    }
    public void zoomIn()
    {
        pixelPerfectCamera.refResolutionX =  Mathf.RoundToInt(resolutionX);
        pixelPerfectCamera.refResolutionY = Mathf.RoundToInt(resolutionY);
    }
    public void snapToPlayer(Vector2 target)
    {
        transform.position=new Vector3(target.x,target.y,transform.position.z);
        targetPosition = transform.position;
        cameraVelocity = Vector3.zero;

    }
    // Update is called once per frame
    void LateUpdate()
    {
        if(Mathf.Abs(player.transform.position.y-transform.position.y) > 1.82f)
        {
            targetPosition.y = player.transform.position.y;
        }if(Mathf.Abs(transform.position.x-player.transform.position.x) > 3.2f)
        {
            targetPosition.x = player.transform.position.x;
        }
        float halfH=Camera.main.orthographicSize;
        float halfW=halfH*Camera.main.aspect;
        targetPosition.x=Mathf.Clamp(targetPosition.x,mapMin.x+halfW,mapMax.x-halfW);
        targetPosition.y=Mathf.Clamp(targetPosition.y,mapMin.y+halfH,mapMax.y-halfH);
        transform.position = Vector3.SmoothDamp(transform.position, targetPosition, ref cameraVelocity, smoothTime);
    }
}
