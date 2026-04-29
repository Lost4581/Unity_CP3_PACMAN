using UnityEngine;

using Transform = UnityEngine.Transform;
public class RedGhost : Ghost
{
    [Header("Преследование")]
    [SerializeField] private float chaseRadius = 5f;
    [SerializeField] private Transform player; 

    private bool isChasing = false;

    protected override void Start()
    {
        base.Start();
        if (player == null)
            player = GameObject.FindGameObjectWithTag("Player")?.GetComponent<UnityEngine.Transform>();
    }

    protected override Vector2 SelectDirection()
    {
        if (player == null) return GetRandomAvailableDirection(GetCurrentCellCenter());

        float dist = Vector2.Distance(transform.position, player.position);
        Vector2 cellCenter = GetCurrentCellCenter();

        if (dist <= chaseRadius)
        {
            isChasing = true;
            return GetDirectionTowards(player.position);
        }
        else
        {
            isChasing = false;
            return GetRandomAvailableDirection(cellCenter);
        }
    }
}