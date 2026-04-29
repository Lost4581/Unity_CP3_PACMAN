using UnityEngine;
using UnityEngine.InputSystem;

public class PacManMovement : MonoBehaviour
{
    [Header("Движение")]
    [SerializeField] private float speed = 5f;
    [SerializeField] private float cellSize = 1f;
    [SerializeField] private LayerMask wallLayer;
    [SerializeField] private Vector2 gridOffset = new Vector2(0.5f, 0.5f);

    [Header("Input System")]
    [SerializeField] private InputActionAsset inputAsset;
    [SerializeField] private string actionMapName = "Player";
    [SerializeField] private string moveActionName = "Move";

    [Header("Сбор точек")]
    [SerializeField] private LayerMask pointsLayer;

    private InputAction moveAction;
    private Vector2 currentDirection = Vector2.zero;
    private Vector2 bufferedDirection = Vector2.zero;
    private Vector2 targetPosition;
    private bool isMoving = false;

    private readonly Vector2 hitboxSize = new Vector2(0.9f, 0.9f);

    void Awake()
    {
        if (inputAsset == null)
        {
            enabled = false;
            return;
        }

        var map = inputAsset.FindActionMap(actionMapName);
        if (map == null)
        {
            enabled = false;
            return;
        }

        moveAction = map.FindAction(moveActionName);
        if (moveAction == null)
        {

            enabled = false;
            return;
        }
    }
    void Start()
    {
        SnapToGrid();
        targetPosition = transform.position;
    }

    void OnEnable()
    {
        moveAction?.Enable();
    }

    void OnDisable() => moveAction?.Disable();
    
    void Update()
    {
        ReadInput();

        if (!isMoving)
        {
            PickNextDirection();
        }

        Move();
    }

    void ReadInput()
    {
        if (moveAction == null) return;

        Vector2 rawInput = moveAction.ReadValue<Vector2>();

        Vector2 input = rawInput;

        if (Mathf.Abs(input.x) > 0.01f && Mathf.Abs(input.y) > 0.01f)
        {
            if (Mathf.Abs(input.x) > Mathf.Abs(input.y))
                input = new Vector2(Mathf.Sign(input.x), 0);
            else
                input = new Vector2(0, Mathf.Sign(input.y));
        }
        else if (Mathf.Abs(input.x) > 0.01f)
        {
            input = new Vector2(Mathf.Sign(input.x), 0);
        }
        else if (Mathf.Abs(input.y) > 0.01f)
        {
            input = new Vector2(0, Mathf.Sign(input.y));
        }
        else
        {
            input = Vector2.zero;
        }

        if (input != Vector2.zero && input != currentDirection && input != bufferedDirection)
        {
            bufferedDirection = input;
        }
    }

    void PickNextDirection()
    {
        Vector2 cellCenter = GetCurrentCellCenter();

        if (bufferedDirection != Vector2.zero)
        {
            Vector2 checkPos = cellCenter + bufferedDirection * cellSize;
            bool canTurn = IsCellFree(checkPos);

            if (canTurn)
            {
                currentDirection = bufferedDirection;
                bufferedDirection = Vector2.zero;
                targetPosition = cellCenter + currentDirection * cellSize;
                isMoving = true;
                return;
            }
        }

        if (currentDirection != Vector2.zero)
        {
            Vector2 checkPos = cellCenter + currentDirection * cellSize;
            bool canMove = IsCellFree(checkPos);

            if (canMove)
            {
                targetPosition = cellCenter + currentDirection * cellSize;
                isMoving = true;
                return;
            }
        }

        currentDirection = Vector2.zero;
        bufferedDirection = Vector2.zero;
    }

    void Move()
    {
        if (!isMoving) return;

        Vector2 newPos = Vector2.MoveTowards(transform.position, targetPosition, speed * Time.deltaTime);
        transform.position = newPos;

        if (Vector2.Distance(newPos, targetPosition) < 0.001f)
        {
            transform.position = targetPosition;
            isMoving = false;
            CheckForPoint();
        }
    }

    bool IsCellFree(Vector2 cellCenter)
    {
        Collider2D hit = Physics2D.OverlapBox(cellCenter, hitboxSize, 0f, wallLayer);

        Color debugColor = hit ? Color.red : Color.green;
        Debug.DrawLine(transform.position, cellCenter, debugColor, 1f);

        Vector3 half = new Vector3(hitboxSize.x * 0.5f, hitboxSize.y * 0.5f, 0);
        Vector3 c = cellCenter;
        Debug.DrawLine(c + new Vector3(-half.x, -half.y), c + new Vector3(half.x, -half.y), debugColor, 1f);
        Debug.DrawLine(c + new Vector3(half.x, -half.y), c + new Vector3(half.x, half.y), debugColor, 1f);
        Debug.DrawLine(c + new Vector3(half.x, half.y), c + new Vector3(-half.x, half.y), debugColor, 1f);
        Debug.DrawLine(c + new Vector3(-half.x, half.y), c + new Vector3(-half.x, -half.y), debugColor, 1f);

        return hit == null;
    }

    Vector2 GetCurrentCellCenter()
    {
        Vector2 pos = transform.position;
        return new Vector2(
            Mathf.Round((pos.x - gridOffset.x) / cellSize) * cellSize + gridOffset.x,
            Mathf.Round((pos.y - gridOffset.y) / cellSize) * cellSize + gridOffset.y
        );
    }

    public void SnapToGrid()
    {
        Vector2 pos = transform.position;
        pos.x = Mathf.Round((pos.x - gridOffset.x) / cellSize) * cellSize + gridOffset.x;
        pos.y = Mathf.Round((pos.y - gridOffset.y) / cellSize) * cellSize + gridOffset.y;
        transform.position = pos;
    }
    void CheckForPoint()
    {
        Collider2D pointCollider = Physics2D.OverlapCircle(transform.position, 0.2f, pointsLayer);

        if (pointCollider != null)
        {
            Points point = pointCollider.GetComponent<Points>();
            point?.Collect();
        }
    }

    public void StopMovement()
    {
        currentDirection = Vector2.zero;
        bufferedDirection = Vector2.zero;
        isMoving = false;
        targetPosition = transform.position;
    }

    public void ResetToStart(Vector2 startPos)
    {
        StopMovement();
        transform.position = startPos;
        SnapToGrid();
    }
}