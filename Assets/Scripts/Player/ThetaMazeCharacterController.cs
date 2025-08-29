using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;
using System.Xml.Serialization;

public class ThetaMazeCharacterController : MonoBehaviour
{
    [Header("References")]
    public ThetaMazeMesh mazeMesh;       // The maze

    [Header("Movement Settings")]
    public float moveSpeed = 5f;         // Speed when moving to next cell
    public float rotationSpeed = 10f;    // Smooth facing rotation

    public Animator animator;

    public ThetaMazePathLine pathLine;

    public GameObject poopPrefab;

    private Vector2Int currentCell;
    private Vector3 targetPosition;
    private Quaternion targetRotation;

    private bool isMoving = false;
    private bool startedMoving = false;
    private Vector2 moveInput; // From Input System

    public Item currentlyCarrying = null;

    private Dictionary<Vector2Int, GameObject> instantiatedPoops = new Dictionary<Vector2Int, GameObject>();

    // 0=inward, 1=clockwise, 2=outward, 3=counterclockwise
    private int facingIndex = 0;

    private void Start()
    {

    }

    public void initializeCharacterController(Vector2Int startCell)
    {
        clearPoops();
        currentCell = startCell;
        transform.position = CellToWorld(currentCell);
        targetPosition = transform.position;
        targetRotation = Quaternion.LookRotation(Vector3.zero - transform.position);
        
    }

    private void Update()
    {
        // Smooth movement to target cell
        if (isMoving)
        {
            if (!startedMoving)
            {
                startedMoving = true;
                //is called once when starting to move
                AudioManager.Instance?.PlaySFX("Walking");
            }
            movingSeconds += Time.deltaTime;
            animator.SetFloat("moveSpeed", 1);
            transform.position = Vector3.MoveTowards(transform.position, targetPosition, moveSpeed * Time.deltaTime);
            transform.rotation = Quaternion.Lerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);

            //carry number
            if (currentlyCarrying != null)
            {
                currentlyCarrying.gameObject.transform.position = transform.position + Vector3.up * 10;
                currentlyCarrying.cell = currentCell;
            }

            if (Vector3.Distance(transform.position, targetPosition) < 0.1f && Quaternion.Angle(transform.rotation, targetRotation) < 10f)
            {
                isMoving = false;
                startedMoving = false;
                animator.SetFloat("moveSpeed", 0);
                AudioManager.Instance?.PauseSFX("Walking");
            }


            
        }

        if(moveInput.magnitude > 0)
        {
            TryMove(moveInput);
        }
    }

    // Called by Input System: "Move" action (Vector2)
    public void OnMove(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            moveInput = context.ReadValue<Vector2>();
            TryMove(moveInput);
        }
        else if (context.canceled)
        {
            moveInput = Vector2.zero;
        }
    }

    public void OnGrab(InputAction.CallbackContext context)
    {
        if (context.performed)
        {

            Vector2Int grabCell = currentCell;
            Item foundItem = null;
            foreach (Item spawnedItem in mazeMesh.spawnedItems.Values)
            {
                if (spawnedItem.cell == grabCell && spawnedItem.cell != currentlyCarrying?.cell)
                {
                    foundItem = spawnedItem;
                }
            }

            if (currentlyCarrying != null)
            {
                //if carrying something drop it here
                currentlyCarrying.gameObject.transform.localPosition = mazeMesh.CellToWorld(currentCell);
                currentlyCarrying.cell = currentCell;
                currentlyCarrying.animation.enabled = true;
                if(!mazeMesh.spawnedItems.ContainsKey(currentCell))
                {
                   // mazeMesh.spawnedItems.Remove(currentlyCarrying.originalCell);
                   // mazeMesh.spawnedItems.Add(currentCell, currentlyCarrying);
                }
                AudioManager.Instance?.PlayOneShot("Drop");
                currentlyCarrying = null;
            }


            if (foundItem == null)
                return;
            currentlyCarrying = foundItem;
            currentlyCarrying.gameObject.transform.position = transform.position + Vector3.up * 10;
            currentlyCarrying.animation.enabled = false;
            currentlyCarrying.animation.gameObject.transform.localScale = Vector3.one;
            AudioManager.Instance?.PlayOneShot("Grab");
        }
    }

    public void OnPoop(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            Vector2Int poopCell = currentCell;

            if (pathLine.blockedCells.Contains(poopCell))
            {
                //eat it
                pathLine.blockedCells.Remove(poopCell);

                //run animation
                animator.SetTrigger("doPoop");

                //destroy GO
                if (instantiatedPoops.ContainsKey(poopCell)) {
                    GameObject toDestroy = instantiatedPoops[poopCell];
                    //remove from dict
                    instantiatedPoops.Remove(poopCell);

                    //then destroy
                    Destroy(toDestroy);
                        }
            }
            else
            {
                //poop here
                pathLine.blockedCells.Add(poopCell);

                //run animation
                animator.SetTrigger("doPoop");

                //Instantiate Poop GO
                GameObject newPoop = Instantiate(poopPrefab);
                newPoop.transform.position = pathLine.CellToWorld(poopCell);
                instantiatedPoops.Add(poopCell, newPoop);   
            }
        }
        else if (context.canceled)
        {
            Debug.Log("end trigger poop");
        }
    }

    private int oldMoveDir = 0;
    private float movingSeconds = 0;
    private void TryMove(Vector2 input)
    {
        

        // Convert input into local directions
        int move = 0;
        if (Mathf.Abs(input.y) > Mathf.Abs(input.x))
        {
            move = input.y > 0 ? 0 : 2; // forward/backward
        }
        else
        {
            move = input.x > 0 ? 1 : 3; // right/left
        }

        if (isMoving)
        {
            if (move != 0 && movingSeconds > 0.5f)
            {
                oldMoveDir = move;
            }
            return;
        }
        movingSeconds = 0;
        // Convert input relative to facingIndex
        int absoluteDir = (facingIndex + move) % 4;

        // Determine target cell based on absolute direction
        Vector2Int nextCell = currentCell;
        foreach (var n in GetNeighbors(currentCell))
        {
            switch (absoluteDir)
            {
                case 0: // inward
                    if (n.x < currentCell.x) nextCell = n;
                    break;
                case 2: // outward
                    if (n.x > currentCell.x) nextCell = n;
                    break;
                case 1: // clockwise
                    if ((n.y - currentCell.y + mazeMesh.segments) % mazeMesh.segments == 1) nextCell = n;
                    break;
                case 3: // counterclockwise
                    if ((currentCell.y - n.y + mazeMesh.segments) % mazeMesh.segments == 1) nextCell = n;
                    break;
            }
        }

        // Move if valid
        if (nextCell != currentCell && move == 0 && oldMoveDir == 0)
        {
           
                currentCell = nextCell;
                targetPosition = CellToWorld(currentCell);

                isMoving = true;
            
            // Update facing
            facingIndex = absoluteDir;
            targetRotation = FacingIndexToRotation(facingIndex);
        }
        else      
        {
            if (oldMoveDir == 0)
            {
                // Update facing
                facingIndex = absoluteDir;
            }
            else
            {
                facingIndex = (facingIndex + oldMoveDir) % 4;
                oldMoveDir = 0;
            }
            targetRotation = FacingIndexToRotation(facingIndex);

            isMoving = true;
        }
    }
    private Quaternion FacingIndexToRotation(int index)
    {
        // Convert polar facing (0=inward) to world rotation
        // Facing inward = look toward center
        Vector3 lookTarget;

        switch (index)
        {
            case 0: // inward
                lookTarget = mazeMesh.transform.position - transform.position;
                break;
            case 2: // outward
                lookTarget = transform.position - mazeMesh.transform.position;
                break;
            case 1: // clockwise
                lookTarget = Quaternion.Euler(0, 90, 0) * (mazeMesh.transform.position - transform.position);
                break;
            case 3: // counterclockwise
                lookTarget = Quaternion.Euler(0, -90, 0) * (mazeMesh.transform.position - transform.position);
                break;
            default:
                lookTarget = mazeMesh.transform.position - transform.position;
                break;
        }

        return Quaternion.LookRotation(lookTarget.normalized, Vector3.up);
    }

    private Vector2Int ChooseNeighborByDirection(List<Vector2Int> neighbors, Vector2Int dir)
    {
        foreach (var n in neighbors)
        {
            // Radial movement check
            if (dir.x != 0 && n.x - currentCell.x == dir.x)
                return n;

            // Angular movement check (wrap-around)
            if (dir.y != 0)
            {
                int delta = (n.y - currentCell.y + mazeMesh.segments) % mazeMesh.segments;
                if (dir.y == 1 && delta == 1)   // clockwise
                    return n;
                if (dir.y == -1 && delta == mazeMesh.segments - 1) // counter-clockwise
                    return n;
            }
        }
        return currentCell;
    }

    private Vector2Int MapDirection(Vector3 worldDir)
    {
        // Map to polar move: Up/Down = radial, Left/Right = angular
        // Forward/back = +/- in ring index, Right/Left = +/- in segment
        Vector3 local = transform.InverseTransformDirection(worldDir).normalized;

        Debug.Log(local);

        if (Mathf.Abs(local.z) > Mathf.Abs(local.x))
        {
            return new Vector2Int(local.z > 0 ? -1 : 1, 0); // forward = inward, backward = outward
        }
        else
        {
            return new Vector2Int(0, local.x > 0 ? 1 : -1); // right = clockwise, left = counter-clockwise
        }
    }
    private void clearPoops()
    {
        foreach (KeyValuePair<Vector2Int, GameObject> p in instantiatedPoops)
        {
            Destroy(p.Value);
        }
        instantiatedPoops.Clear();  
    }
    private Vector3 CellToWorld(Vector2Int cell)
    {
        if (cell.x == -1) return mazeMesh.transform.position;

        float ringSpacing = mazeMesh.ringSpacing;
        float radius = (cell.x + 0.5f) * ringSpacing;
        float angle = (360f / mazeMesh.segments) * (cell.y + 0.5f);
        float rad = angle * Mathf.Deg2Rad;

        return mazeMesh.transform.position + new Vector3(Mathf.Cos(rad) * radius, 0, Mathf.Sin(rad) * radius);
    }

    // Same neighbor logic from your pathfinding
    private IEnumerable<Vector2Int> GetNeighbors(Vector2Int cell)
    {
        List<Vector2Int> neighbors = new List<Vector2Int>();
        int r = cell.x;
        int s = cell.y;

        // Radial inward
        if (r > 0 && !mazeMesh.maze[r, s].wallInward && !mazeMesh.maze[r - 1, s].wallOutward)
            neighbors.Add(new Vector2Int(r - 1, s));

        // Radial outward
        if (r < mazeMesh.rings - 1 && !mazeMesh.maze[r, s].wallOutward && !mazeMesh.maze[r + 1, s].wallInward)
            neighbors.Add(new Vector2Int(r + 1, s));

        // Clockwise
        int sClockwise = (s + 1) % mazeMesh.segments;
        if (!mazeMesh.maze[r, s].wallClockwise && !mazeMesh.maze[r, sClockwise].wallCounterClockwise)
            neighbors.Add(new Vector2Int(r, sClockwise));

        // Counterclockwise
        int sCounter = (s - 1 + mazeMesh.segments) % mazeMesh.segments;
        if (!mazeMesh.maze[r, s].wallCounterClockwise && !mazeMesh.maze[r, sCounter].wallClockwise)
            neighbors.Add(new Vector2Int(r, sCounter));

        return neighbors;
    }
}
