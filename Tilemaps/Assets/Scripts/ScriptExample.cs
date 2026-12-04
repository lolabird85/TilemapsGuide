using UnityEngine;
using UnityEngine.Tilemaps;

public class ScriptExample : MonoBehaviour
{
    [SerializeField] private Tilemap _tilemap;
    // My circle prefab is named "SpawnedObj"
    [SerializeField] private GameObject _circle;
    
    void Start()
    {
        GetInstantiatedObject(new Vector3Int(0, 2, 0));
        GetInstantiatedObject(Vector3Int.zero);
        Debug.Log(_tilemap.HasTile(Vector3Int.zero));
        // Identifies object returned by method (returns SpawnedObj)
        Debug.Log(GetInstantiatedObject(Vector3Int.zero) + "at" + "(0,0,0)");
        Debug.Log(GetInstantiatedObject(new Vector3Int(0, 2, 0)) + "at" + "(0,2,0)");
    }

    // Creates SpawnedObj at tile at specified position
    private GameObject GetInstantiatedObject(Vector3Int position)
    {
        return Instantiate(_circle, position, Quaternion.identity);
    }
}
