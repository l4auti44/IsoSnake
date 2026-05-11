using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class SnakeController : MonoBehaviour
{
    [SerializeField] private IsoGrid isoGrid;
    [SerializeField] private GameObject snakeSegmentPrefab;

    [SerializeField] private float moveTime = 0.25f;

    private Vector2Int direction = Vector2Int.right;

    private List<Vector2Int> bodyPositions = new List<Vector2Int>();
    private List<GameObject> bodyVisuals = new List<GameObject>();

    private float timer;

    private bool shouldGrow;

    private void Start()
    {
        // Snake inicial
        bodyPositions.Add(new Vector2Int(5, 5)); // cabeza
        bodyPositions.Add(new Vector2Int(4, 5)); // cuerpo
        bodyPositions.Add(new Vector2Int(3, 5)); // cola

        for (int i = 0; i < bodyPositions.Count; i++)
        {
            GameObject segment = Instantiate(
                snakeSegmentPrefab,
                isoGrid.IsoToWorld(bodyPositions[i].x, bodyPositions[i].y),
                Quaternion.identity,
                transform
            );

            bodyVisuals.Add(segment);
        }

        UpdateVisualPositions();
    }

    private void Update()
    {
        HandleInput();

        timer += Time.deltaTime;

        if (timer >= moveTime)
        {
            timer = 0f;
            Move();
        }
    }

    private void HandleInput()
    {
        var keyboard = Keyboard.current;
        if (keyboard == null) return;

        if (keyboard.wKey.wasPressedThisFrame && direction != Vector2Int.down)
        {
            direction = Vector2Int.up;
        }
        else if (keyboard.sKey.wasPressedThisFrame && direction != Vector2Int.up)
        {
            direction = Vector2Int.down;
        }
        else if (keyboard.aKey.wasPressedThisFrame && direction != Vector2Int.right)
        {
            direction = Vector2Int.left;
        }
        else if (keyboard.dKey.wasPressedThisFrame && direction != Vector2Int.left)
        {
            direction = Vector2Int.right;
        }
    }

    private void Move()
    {
        Vector2Int newHeadPosition = bodyPositions[0] + direction;

        // Agrego nueva cabeza
        bodyPositions.Insert(0, newHeadPosition);

        if (shouldGrow)
        {
            // Creo un visual nuevo para el nuevo segmento
            GameObject newSegment = Instantiate(
                snakeSegmentPrefab,
                isoGrid.IsoToWorld(newHeadPosition.x, newHeadPosition.y),
                Quaternion.identity,
                transform
            );

            bodyVisuals.Insert(0, newSegment);

            shouldGrow = false;
        }
        else
        {
            // Muevo el último visual al principio, en vez de destruir/instanciar
            GameObject tailVisual = bodyVisuals[bodyVisuals.Count - 1];
            bodyVisuals.RemoveAt(bodyVisuals.Count - 1);
            bodyVisuals.Insert(0, tailVisual);

            // Borro la última posición lógica
            bodyPositions.RemoveAt(bodyPositions.Count - 1);
        }

        UpdateVisualPositions();
    }

    private void UpdateVisualPositions()
    {
        for (int i = 0; i < bodyPositions.Count; i++)
        {
            Vector2Int gridPos = bodyPositions[i];
            Vector3 worldPos = isoGrid.IsoToWorld(gridPos.x, gridPos.y);

            bodyVisuals[i].transform.position = worldPos;
        }
    }

    public void Grow()
    {
        shouldGrow = true;
    }
}