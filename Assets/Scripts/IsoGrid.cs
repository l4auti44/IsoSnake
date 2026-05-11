using UnityEngine;

public class IsoGrid : MonoBehaviour
{
    [SerializeField] private float tileWidth = 1f;
    [SerializeField] private float tileHeight = 0.5f;

    public Vector3 IsoToWorld(int x, int y)
    {
        float worldX = (x - y) * (tileWidth / 2f);
        float worldY = (x + y) * (tileHeight / 2f);
        return new Vector3(worldX, worldY, 0f);
    }
}
