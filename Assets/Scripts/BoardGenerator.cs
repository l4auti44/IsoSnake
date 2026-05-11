using UnityEngine;

public class BoardGenerator : MonoBehaviour
{
    [SerializeField] private IsoGrid isoGrid;
    [SerializeField] private GameObject tilePrefab;

    [SerializeField] private int width = 10;
    [SerializeField] private int height = 10;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GenerateBoard();
    }

    private void GenerateBoard()
    {
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                Vector3 worldPos = isoGrid.IsoToWorld(x, y);
                Instantiate(tilePrefab, worldPos, Quaternion.identity, transform);
            }
        }
    }
}
