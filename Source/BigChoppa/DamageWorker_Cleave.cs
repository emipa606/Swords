using RimWorld;
using Verse;

namespace BigChoppa;

public class DamageWorker_Cleave : DamageWorker_AddInjury
{
    private const int MaxDistance = 4;

    private DamageDefCleave Def => def as DamageDefCleave;

    public override DamageResult Apply(DamageInfo dinfo, Thing thing)
    {
        if (dinfo.InstantPermanentInjury || dinfo.Instigator == null)
        {
            return base.Apply(dinfo, thing);
        }

        var cleaveAttacks = GetCleaveAttackCount(dinfo.Instigator);
        if (thing?.PositionHeld == null)
        {
            return base.Apply(dinfo, thing);
        }

        for (var i = 0; i < 8 && cleaveAttacks > 0; i++)
        {
            var cell = thing.PositionHeld + GenAdj.AdjacentCells[i];
            if ((dinfo.Instigator.Position - cell).LengthHorizontalSquared >= MaxDistance)
            {
                continue;
            }

            var things = cell.GetThingList(thing.Map);
            for (var j = 0; j < things.Count && cleaveAttacks > 0; j++)
            {
                if (things[j] is not Pawn pawn || pawn == dinfo.Instigator ||
                    pawn.Faction == dinfo.Instigator.Faction)
                {
                    continue;
                }

                cleaveAttacks--;
                pawn.TakeDamage(new DamageInfo(Def.cleaveDamage,
                    (int)(dinfo.Amount * Def.cleaveFactor), Def.armorPenetration, -1,
                    dinfo.Instigator));
            }
        }

        return base.Apply(dinfo, thing);
    }

    private static int GetCleaveAttackCount(Thing instigator)
    {
        if (instigator is not Pawn pawn)
        {
            return 1;
        }

        if (pawn.equipment?.Primary is { } weapon)
        {
            return (int)weapon.GetStatValue(StatDefOf.Mass);
        }

        return (int)pawn.BodySize;
    }
}