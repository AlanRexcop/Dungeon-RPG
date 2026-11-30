public record AttackResult(bool Success, int DamageDealt, string Action);
public record EffectResult(bool Tick, int DamageDealt, string EffectName);

// i don't thing this scale very well, maybe a list of <enum, int>, so far only 2 effect so fine
public record EffectOutcome(int Damage = 0, int Heal = 0);

// it start to get complex...
public enum TargetingMode { SingleEnemy, AllEnemies, Self, SingleAlly }

public class Skill
{
    public string Name { get; }
    public int ManaCost { get; }
    public TargetingMode Targeting { get; }
    public IReadOnlyList<SkillEffect> Effects { get; }
    
    public Skill(string name, int manaCost, TargetingMode targeting, List<SkillEffect> effects)
    {
        Name = name;
        ManaCost = manaCost;
        Targeting = targeting;
        Effects = effects.ToList(); // defensive copy
    }

    public bool CanUse(Character user)
    {
        return user.Mana >= ManaCost;
    }
    public AttackResult Execute(Character attacker, Character defender, Random rng)
    {
        bool success = false;
        int totalDamage = 0, totalHeal = 0;
        if (attacker.ConsumeMana(ManaCost))
        {
            success = true;
            foreach (var effect in Effects)
            {
                var outcome = effect.Apply(attacker, defender, rng);
                totalDamage += outcome.Damage;
                totalHeal += outcome.Heal;
            }
        }
        return new AttackResult(success, totalDamage, Name);        
    }
}

public interface SkillEffect
{
    public EffectOutcome Apply(Character user, Character target, Random rng);
}

public class DamageEffect(
    double attackScale, int flatAttackBonus,
    double defenseScale, int flatDefenseBonus
) : SkillEffect
{
    public EffectOutcome Apply(Character user, Character target, Random rng)
    {
        double attack = user.AttackPower * attackScale + flatAttackBonus;
        double defense = target.Defense * defenseScale + flatDefenseBonus;
        int rawDamage = (int)CombatManager.ResolveAttack(attack, defense);
        int dealt = target.TakeDamage(rawDamage);
        return new EffectOutcome(Damage: dealt);
    }
}

// no UI notify the enemy has burn yet
public class ApplyBurnEffect(int duration) : SkillEffect
{
    public EffectOutcome Apply(Character user, Character target, Random rng)
    {
        target.BurnDuration = Math.Max(duration, target.BurnDuration);
        return new EffectOutcome();
    }
}

// No UI for this too, also need to adjust targeting for this to work first.
public class HealEffect(int amount) : SkillEffect
{
    public EffectOutcome Apply(Character user, Character target, Random rng)
    {
        int healed = target.Heal(amount);
        return new EffectOutcome(Heal: healed);
    }
}

public class CombatManager
// sometime I wonder what this class do
// right now it domain layer, damage calculation logic and effect logic.
{
    public static double ResolveAttack(double attackPower, double defensePower)
    {
        double defenseRatio = defensePower/(defensePower+attackPower);
        double damageReceive = attackPower * (1.0 - defenseRatio);
        return Math.Max(damageReceive, 1);
    }

    // initially I put the check burn duration inside turn manager, but it probably better put it here.
    public static EffectResult TickBurn(Character character)
    {
        int actualDamage = 0;
        bool tick = false;
        if(character.BurnDuration > 0)
        {
            // maybe add a fire resistance stat in the future? could be a nice idea for equipment
            int damageReceive = (int)ResolveAttack(2, character.Defense*0.1);
            actualDamage = character.TakeDamage(damageReceive);
            character.BurnDuration--;
            tick = true;
        }
        return new EffectResult(tick, actualDamage, "Burn");
    }
}

public class SkillRegistry
{
    public static readonly Skill Slash = new("Slash", 0, TargetingMode.SingleEnemy,
        [ new DamageEffect(1.0, 0, 1.0, 0) ]);

    public static readonly Skill Pierce = new("Pierce", 5, TargetingMode.SingleEnemy,
        [ new DamageEffect(0.8, 5, 0.8, 0) ]);

    public static readonly Skill Fireball = new("Fire ball", 10, TargetingMode.AllEnemies,
        [ new DamageEffect(1.2, 10, 1.0, 0), new ApplyBurnEffect(5) ]);

    // need to update targeting first...
    // public static Skill CreateHeal()
    // {
    //     return new Skill("Heal", 8, TargetingMode.SingleAlly,
    //         [ new HealEffect(20) ]);
    // }
}

