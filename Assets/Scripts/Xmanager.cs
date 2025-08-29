using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Xmanager : MonoBehaviour
{
    public ThetaMazeMesh maze;
    public ThetaMazePathLine mazePathLine;
    public Vector2Int currentCell = Vector2Int.zero;

    public float currentValue = 0;

    public float eatenValue = 0;

    public bool isRed = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    public void initX(Vector2Int cell)
    {
        currentCell = cell;
        transform.position = maze.CellToWorld(currentCell);
    }

    private void activateItem(Item item)
    {
        eatenValue = eatenValue + item.value;
        isRed = !item.isGood;
        maze.spawnedItems.Remove(item.originalCell);
        Destroy(item.gameObject);
    }
    // Update is called once per frame
    void Update()
    {
        if(currentCell == new Vector2Int(-1,0))
        {
            GameManager.instance.checkNextRound();
        }
       
        Vector2Int itemIndex = Vector2Int.zero;
        foreach(KeyValuePair<Vector2Int,Item> item in maze.spawnedItems)
        {
            if (item.Value.cell == currentCell && item.Value != GameManager.instance.characterController.currentlyCarrying) {
                itemIndex = item.Key;
                break;
            }
        }
        if(itemIndex != Vector2Int.zero)
        {
            activateItem(maze.spawnedItems[itemIndex]);
        }
        if (mazePathLine.pathToCenter != null)
        {
            float calculatedValue = eatenValue;
            foreach(Item spawnedItem in  maze.spawnedItems.Values)
            {
                if (mazePathLine.pathToCenter.Contains(spawnedItem.cell) && spawnedItem != GameManager.instance.characterController.currentlyCarrying)
                {
                    calculatedValue += spawnedItem.value;
                }
            }
            currentValue = calculatedValue;
        }
    }

  
}
