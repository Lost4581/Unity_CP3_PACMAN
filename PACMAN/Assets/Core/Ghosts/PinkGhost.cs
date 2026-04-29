using UnityEngine;

public class PinkGhost : Ghost
{
    protected override Vector2 SelectDirection()
    {
        // Всегда случайное доступное направление, никакой логики
        return GetRandomAvailableDirection(GetCurrentCellCenter());
    }
}