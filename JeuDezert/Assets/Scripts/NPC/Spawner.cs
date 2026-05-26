using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Tilemaps;


public class Spawner : MonoBehaviour
{

    [Header("CONFIG")]
    public static bool CanSpawn;
    [Header("TILE_MAP")]
    [SerializeField] private Tilemap tileMap;
    [SerializeField] private List<Vector3Int> liste;

    [Header("Prefabs")]
    [SerializeField] private GameObject Zombies;
    private float seconds;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
        liste = new List<Vector3Int>();
        liste.Clear();
        BoundsInt bounds = tileMap.cellBounds;
        foreach (Vector3Int pos in bounds.allPositionsWithin)
        {
            TileBase tile = tileMap.GetTile(pos);
            if(tile != null)
            {
                liste.Add(pos);
                //Debug.Log("Tile trouvé à " + pos);
            }
            
        }

        seconds = 0;
        CanSpawn = true;
        
    }

    // Update is called once per frame
    void Update()
    {

        if (!Controller.IsInHouse && CanSpawn)
        {            
            seconds += Time.deltaTime;
            if(seconds >= 5)
            {
                Instantiate(Zombies, liste[Random.Range(0, liste.Count)], Zombies.transform.rotation);
                seconds = 0;
            }
        }


        
    }
}
