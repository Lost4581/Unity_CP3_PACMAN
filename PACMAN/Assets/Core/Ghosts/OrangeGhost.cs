using UnityEngine;

public class OrangeGhost : Ghost
{
    [Header("Маршрут патруля")]
    [SerializeField] private Transform[] waypoints; // Перетаскивай сюда пустые объекты из сцены

    private int currentWaypoint = 0;

    protected override void Start()
    {
        base.Start();

        // Если точки не назначены — строим квадрат вокруг старта
        if (waypoints == null || waypoints.Length == 0)
        {
            Debug.LogWarning("Оранжевый призрак: не назначены waypoints, строю квадрат вокруг старта");
            BuildDefaultRoute();
        }
    }

    void BuildDefaultRoute()
    {
        Vector2 start = transform.position;
        GameObject wp1 = new GameObject("WP_Orange_1"); wp1.transform.position = start + Vector2.right * 3;
        GameObject wp2 = new GameObject("WP_Orange_2"); wp2.transform.position = start + new Vector2(3, 3);
        GameObject wp3 = new GameObject("WP_Orange_3"); wp3.transform.position = start + Vector2.up * 3;

        waypoints = new Transform[] { wp1.transform, wp2.transform, wp3.transform };
    }

    protected override Vector2 SelectDirection()
    {
        Vector2 cellCenter = GetCurrentCellCenter();
        Vector2 target = waypoints[currentWaypoint].position;

        // Если достигли точки (или очень близко) — переключаем на следующую
        if (Vector2.Distance(cellCenter, target) < 0.1f)
        {
            currentWaypoint = (currentWaypoint + 1) % waypoints.Length;
            target = waypoints[currentWaypoint].position;
        }

        // Идём к текущей точке маршрута
        return GetDirectionTowards(target);
    }

    void OnDrawGizmosSelected()
    {
        // Рисуем маршрут линиями в редакторе
        if (waypoints == null || waypoints.Length == 0) return;

        Gizmos.color = Color.yellow;
        for (int i = 0; i < waypoints.Length; i++)
        {
            if (waypoints[i] == null) continue;

            Vector3 pos = waypoints[i].position;
            Gizmos.DrawWireSphere(pos, 0.2f);

            Vector3 next = waypoints[(i + 1) % waypoints.Length].position;
            Gizmos.DrawLine(pos, next);
        }
    }
}