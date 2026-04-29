using UnityEngine;
using System.Collections.Generic;

public abstract class Ghost : MonoBehaviour
{
    [Header("Движение")]
    [SerializeField] protected float speed = 3f;
    [SerializeField] protected float cellSize = 1f;
    [SerializeField] protected Vector2 gridOffset = new Vector2(0.5f, 0.5f);
    [SerializeField] protected LayerMask wallLayer;

    [Header("Атака")]
    [SerializeField] protected LayerMask playerLayer;
    [SerializeField] protected float killDistance = 0.4f;

    protected Vector2 currentDirection = Vector2.zero;
    protected Vector2 bufferedDirection = Vector2.zero;
    protected Vector2 targetPosition;
    protected bool isMoving = false;
    protected Vector2 startPosition;
    protected Vector2 ghostStartPosition;

    protected virtual void Start()
    {
        SnapToGrid();
        startPosition = transform.position;
        ghostStartPosition = transform.position;
        targetPosition = transform.position;
    }

    protected virtual void Update()
    {
        if (!isMoving)
        {
            PickDirection();
        }
        Move();
        CheckPlayerCollision();
    }

    protected void PickDirection()
    {
        Vector2 cellCenter = GetCurrentCellCenter();
        Vector2 desiredDir = SelectDirection();

        // Пробуем выбранное направление
        if (IsDirectionFree(cellCenter, desiredDir) && desiredDir != Vector2.zero)
        {
            currentDirection = desiredDir;
            targetPosition = cellCenter + currentDirection * cellSize;
            isMoving = true;
            return;
        }

        // Если заблокировано — ищем любое доступное (БЕЗ запрета 180° в тупике)
        desiredDir = GetAnyAvailableDirection(cellCenter);

        if (desiredDir == Vector2.zero)
        {
            // Полный тупик — разворот на 180°
            desiredDir = -currentDirection;
            if (IsDirectionFree(cellCenter, desiredDir))
            {
                currentDirection = desiredDir;
                targetPosition = cellCenter + currentDirection * cellSize;
                isMoving = true;
            }
            else
            {
                isMoving = false;
            }
            return;
        }

        currentDirection = desiredDir;
        targetPosition = cellCenter + currentDirection * cellSize;
        isMoving = true;
    }

    protected abstract Vector2 SelectDirection();

    protected void Move()
    {
        if (!isMoving) return;

        Vector2 newPos = Vector2.MoveTowards(transform.position, targetPosition, speed * Time.deltaTime);
        transform.position = newPos;

        if (Vector2.Distance(newPos, targetPosition) < 0.001f)
        {
            transform.position = targetPosition;
            isMoving = false;
        }
    }

    protected void CheckPlayerCollision()
    {
        Collider2D player = Physics2D.OverlapCircle(transform.position, killDistance, playerLayer);

        if (player != null)
        {
            player.GetComponent<PlayerHealth>()?.TakeDamage();
        }
    }

    // Любое доступное направление (предпочитаем не разворачиваться, но в тупике разрешаем)
    protected Vector2 GetAnyAvailableDirection(Vector2 fromCenter)
    {
        Vector2[] allDirs = { Vector2.up, Vector2.down, Vector2.left, Vector2.right };
        var available = new List<Vector2>();
        var nonReverse = new List<Vector2>();

        foreach (var dir in allDirs)
        {
            if (!IsDirectionFree(fromCenter, dir)) continue;

            available.Add(dir);

            // Собираем направления, кроме разворота на 180°
            if (dir != -currentDirection)
                nonReverse.Add(dir);
        }

        // Если есть куда идти не назад — идём туда (предпочтение)
        if (nonReverse.Count > 0)
            return nonReverse[Random.Range(0, nonReverse.Count)];

        // Если только назад — разворачиваемся
        if (available.Count > 0)
            return available[0];

        // Некуда идти
        return Vector2.zero;
    }

    protected Vector2 GetRandomAvailableDirection(Vector2 fromCenter)
    {
        return GetAnyAvailableDirection(fromCenter);
    }

    protected bool IsDirectionFree(Vector2 fromCenter, Vector2 dir)
    {
        if (dir == Vector2.zero) return false;
        Vector2 checkPos = fromCenter + dir * cellSize;
        return Physics2D.OverlapBox(checkPos, new Vector2(0.9f, 0.9f), 0f, wallLayer) == null;
    }

    protected Vector2 GetDirectionTowards(Vector2 target)
    {
        Vector2 cellCenter = GetCurrentCellCenter();
        var dirs = GetAllFreeDirections(cellCenter);
        if (dirs.Count == 0) return Vector2.zero;

        Vector2 bestDir = dirs[0];
        float bestDist = float.MaxValue;

        foreach (var dir in dirs)
        {
            float dist = Vector2.Distance(cellCenter + dir * cellSize, target);
            if (dist < bestDist)
            {
                bestDist = dist;
                bestDir = dir;
            }
        }
        return bestDir;
    }

    protected Vector2 GetDirectionAway(Vector2 target)
    {
        Vector2 cellCenter = GetCurrentCellCenter();
        var dirs = GetAllFreeDirections(cellCenter);
        if (dirs.Count == 0) return Vector2.zero;

        Vector2 bestDir = dirs[0];
        float bestDist = float.MinValue;

        foreach (var dir in dirs)
        {
            float dist = Vector2.Distance(cellCenter + dir * cellSize, target);
            if (dist > bestDist)
            {
                bestDist = dist;
                bestDir = dir;
            }
        }
        return bestDir;
    }

    // Все свободные направления (включая разворот)
    protected List<Vector2> GetAllFreeDirections(Vector2 fromCenter)
    {
        Vector2[] allDirs = { Vector2.up, Vector2.down, Vector2.left, Vector2.right };
        var result = new List<Vector2>();

        foreach (var dir in allDirs)
        {
            if (IsDirectionFree(fromCenter, dir))
                result.Add(dir);
        }

        return result;
    }

    protected Vector2 GetCurrentCellCenter()
    {
        Vector2 pos = transform.position;
        return new Vector2(
            Mathf.Round((pos.x - gridOffset.x) / cellSize) * cellSize + gridOffset.x,
            Mathf.Round((pos.y - gridOffset.y) / cellSize) * cellSize + gridOffset.y
        );
    }

    protected void SnapToGrid()
    {
        Vector2 pos = transform.position;
        pos.x = Mathf.Round((pos.x - gridOffset.x) / cellSize) * cellSize + gridOffset.x;
        pos.y = Mathf.Round((pos.y - gridOffset.y) / cellSize) * cellSize + gridOffset.y;
        transform.position = pos;
    }

    public void ResetToStart()
    {
        transform.position = ghostStartPosition;
        SnapToGrid();
        currentDirection = Vector2.zero;
        bufferedDirection = Vector2.zero;
        isMoving = false;
        targetPosition = transform.position;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, killDistance);
    }
}