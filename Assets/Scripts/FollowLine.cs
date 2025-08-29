using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Xmanager))]
public class FollowLine : MonoBehaviour
{
    public ThetaMazePathLine mazePathLine;

    public float speed = 1.0f;

    public float fastSpeed = 0.1f;

    private Xmanager theX;
    private float startTime = 0;
    private float oldSpeed = 0;
    Vector3 startposition = Vector3.zero;
    private void Start()
    {
        theX = GetComponent<Xmanager>();
    }

    public void OnSpeedUp(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            oldSpeed = speed;
            speed = fastSpeed;
        }

        if(context.canceled)
        {
            speed = oldSpeed;
        }

    }

    void startNewWaypoint()
    {
        if (mazePathLine.lineRenderer.positionCount <= 0)
        {
            startTime = 0;
            return;
        }
        startTime = Time.time;
        startposition = mazePathLine.lineRenderer.GetPosition(1);
    }

    void updatePosition()
    {
        
        float distance = Vector3.Distance(startposition, mazePathLine.lineRenderer.GetPosition(1));
        float lerpPosition = (Time.time - startTime)/ distance/speed;
        if(lerpPosition >= 1)
        {
            Vector2Int newCell = mazePathLine.pathToCenter[1];
            mazePathLine.startCell = newCell;
            theX.currentCell = newCell;
            startNewWaypoint();
            return;
        }
        this.transform.position = Vector3.Lerp(startposition, mazePathLine.lineRenderer.GetPosition(1), lerpPosition);
        this.transform.rotation = Quaternion.LookRotation(-Vector3.forward);
    }

    private void LateUpdate()
    {
        if (GameManager.instance.gameRunning)
        {
            if (theX.currentCell == new Vector2Int(-1, 0))
                return;
            if (mazePathLine.pathToCenter == null || mazePathLine.pathToCenter.Count == 0)
            {
                //no path found! game over
                return;
            }
            if (startTime == 0)
            {
                startNewWaypoint();
            }
            else
            {
                updatePosition();
                mazePathLine.lineRenderer.SetPosition(0, this.transform.position);
            }
        }
        else
        {
            startNewWaypoint();
        }
    }
}
