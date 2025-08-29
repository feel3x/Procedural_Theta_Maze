using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemGenerator : MonoBehaviour
{

    public ThetaMazeMesh maze;
    public GameObject goodItemPrefab;
    public GameObject badItemPrefab;

    public int amountGood = 10;
    public int amountBad = 10;

    public float chanceToSpawnOnPath = 0.1f;

   
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       
    }

    public void generateItems()
    {
        clearItems();


        //generate number items
        //generate good items
        for (int i = 0; i < amountGood- maze.spawnedItems.Count; i++)
        {
            //find an empty cell
            Vector2Int foundCell = Vector2Int.zero;
            while (foundCell == Vector2Int.zero || maze.spawnedItems.ContainsKey(foundCell) || foundCell.x < 4 || (GameManager.instance.mazePathLine.pathToCenter.Contains(foundCell) && Random.value > chanceToSpawnOnPath))
            {
                foundCell = new Vector2Int(Random.Range(1, maze.rings), Random.Range(1, maze.segments));
            }
            generateNumberItem(foundCell, true);
        }

        //generate good items
        //for (int i = 0; i < amountGood; i++)
        //{
        //    //find an empty cell
        //    Vector2Int foundCell = Vector2Int.zero;
        //    while(foundCell == Vector2Int.zero || maze.spawnedItems.ContainsKey(foundCell))
        //    {
        //        foundCell = new Vector2Int(Random.Range(1, maze.rings), Random.Range(1, maze.segments));
        //    }
        //    generateItem(foundCell, true);
        //}

        //generate bad items
        //for (int i = 0; i < amountBad; i++)
        //{
        //    //find an empty cell
        //    Vector2Int foundCell = Vector2Int.zero;
        //    while (foundCell == Vector2Int.zero || maze.spawnedItems.ContainsKey(foundCell))
        //    {
        //        foundCell = new Vector2Int(Random.Range(1, maze.rings), Random.Range(1, maze.segments));
        //    }
        //    generateItem(foundCell, false);
        //}
    }

    public void clearItems()
    {
        List<Vector2Int> itemsToRemove = new List<Vector2Int>();
        foreach (KeyValuePair<Vector2Int,Item> item in maze.spawnedItems)
        {
            //check if it's on the path of X
            if (!GameManager.instance.mazePathLine.pathToCenter.Contains(item.Value.cell) && GameManager.instance.characterController.currentlyCarrying != item.Value)
            {
                if (item.Value != null)
                {
                    itemsToRemove.Add(item.Key);
                    StartCoroutine(animateAndDestroy(item.Value.gameObject));
                }
            }
        }
        foreach(Vector2Int itemIndex in itemsToRemove)
        {
            maze.spawnedItems.Remove(itemIndex);
        } 
    }

    private IEnumerator animateAndDestroy(GameObject obj)
    {
        float timeStarted = Time.time;
        float timeAvailable = 1f;
        float timeElapsed = 0;
        while (timeElapsed < timeAvailable)
        {
            timeElapsed = Time.time - timeStarted;
            float lerp = timeElapsed / timeAvailable;

            obj.gameObject.transform.localScale = Vector3.Lerp(Vector3.one, Vector3.zero, lerp);
            yield return null;
        }

        Destroy(obj.gameObject);    
    }

    private void generateItem(Vector2Int cell, bool isGood)
    {
        GameObject newItem = Instantiate(isGood ? goodItemPrefab : badItemPrefab, maze.transform);
        newItem.transform.localPosition = maze.CellToWorld(cell);
        Item newItemProperties = newItem.AddComponent<Item>();
        newItemProperties.cell = cell;
        newItemProperties.originalCell = cell;
        newItemProperties.isGood = isGood;

        maze.spawnedItems.Add(cell, newItemProperties);
    }

    private void generateNumberItem(Vector2Int cell, bool isGood)
    {
        int randomNumber = 0;
        while (randomNumber == 0)
        {
            randomNumber = Random.Range(-9, 10);
        }
        GameObject newItem = Instantiate(randomNumber>0 ? goodItemPrefab : badItemPrefab, maze.transform);
        newItem.transform.localPosition = maze.CellToWorld(cell);
        Item newItemProperties = newItem.AddComponent<Item>();
        newItemProperties.cell = cell;
        newItemProperties.originalCell = cell;
        newItemProperties.isGood = randomNumber > 0;
        newItemProperties.setValue(randomNumber);

        maze.spawnedItems.Add(cell, newItemProperties);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
