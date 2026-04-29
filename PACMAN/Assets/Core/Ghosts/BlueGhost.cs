using UnityEngine;

using Transform = UnityEngine.Transform;
public class BlueGhost : Ghost
{
    [Header("Паранойя")]
    [SerializeField] private float chaseRadius = 5f;
    [SerializeField] private float attackChance = 0.3f;
    [SerializeField] private Transform player;

    private bool isFleeing = false;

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
            isFleeing = true;

            if (Random.value <= attackChance)
            {
                return GetDirectionTowards(player.position);
            }
            else
            {
                return GetDirectionAway(player.position);
            }
        }
        else
        {
            isFleeing = false;
            return GetRandomAvailableDirection(cellCenter);
        }
    }
}