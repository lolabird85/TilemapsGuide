using UnityEngine;
using UnityEngine.Tilemaps;

public class ScriptExample : MonoBehaviour
{
    public GameObject Circle;
    
    void Start()
    {
        Tilemap tilemap = new Tilemap();
        tilemap.HasTile(Vector3Int.zero);
        Debug.Log(tilemap.GetTile(Vector3Int.zero));
        GetInstantiatedObject(Vector3Int.zero);
    }
    
    void Update()
    {
    }

    void GetInstantiatedObject(Vector3Int position)
    {
        Instantiate(Circle, position, Quaternion.identity);
        Debug.Log("Hi");
    }
}
