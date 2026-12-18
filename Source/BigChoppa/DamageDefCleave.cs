using Verse;

namespace BigChoppa;

public class DamageDefCleave : DamageDef
{
    public readonly float cleaveFactor = 0.7f;
    public float armorPenetration;
    public DamageDef cleaveDamage;
}