public enum Status{Burn, None} // expand later, not current concern
// still trying to wrap my head around this, status event got an enum, but damage event and heal event is left seperated.
// maybe it just domain specific that we don't really know about yet, where grouping effect and differentiate them with enum is find. but damage and heal is more general and should not be group?
// -> because Damage event and heal event will expand in the future into crit/overkill in the future.
public abstract record CombatEvent(Character Target) 
{    
    public sealed record DamageEvent(Character Target, int Amount) : CombatEvent(Target);
    public sealed record HealEvent  (Character Target, int Amount) : CombatEvent(Target);
    public sealed record StatusAppliedEvent(Character Target, Status Status, int Duration) : CombatEvent(Target);
    public sealed record StatusTickedEvent (Character Target, Status Status, int Damage)   : CombatEvent(Target);
    public sealed record DefeatedEvent(Character Target) : CombatEvent(Target);
}
// why do we want to abstract away combat event?
// abstract skill need abstract event, different effect like heal and damage need different signal

public record SkillResult(
    bool Success, Character Source, 
    string SkillName, IReadOnlyList<CombatEvent> Hits, 
    string? FailureReason = null
);

// public record AttackResult(bool Success, int DamageDealt, string Action, int Heal=0);
// public record EffectResult(bool Tick, int DamageDealt, string EffectName);

// i don't thing this scale very well, maybe a list of <enum, int>, so far only 2 effect so fine
// public record EffectOutcome(int Damage = 0, int Heal = 0);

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
    public SkillResult Execute(Character attacker, List<Character> defenders, Random rng)
    {
        bool success = false;
        string? failureReason = null;
        List<CombatEvent> events = new();
        if (attacker.ConsumeMana(ManaCost)) 
        {
            success = true;
            // surprisingly easy to do AoE, just add a loop lol
            foreach (var defender in defenders)
            {
                foreach (var effect in Effects)
                {
                    var outcome = effect.Apply(attacker, defender, rng);
                    events.Add(outcome);
                }
            }
        } else {
            failureReason = "Out of Mana!";
        }
        return new SkillResult(success, attacker, Name, events, failureReason);        
    }
}

public interface SkillEffect
// as far as I can get, this interface is for skill effect component. 
// determine what each component of a skill does.
{
    public CombatEvent Apply(Character user, Character target, Random rng);
}

public class DamageEffect(
    double attackScale, int flatAttackBonus,
    double defenseScale, int flatDefenseBonus
) : SkillEffect
{
    public CombatEvent Apply(Character user, Character target, Random rng)
    {
        double attack = user.AttackPower * attackScale + flatAttackBonus;
        double defense = target.Defense * defenseScale + flatDefenseBonus;
        int rawDamage = (int)CombatManager.ResolveAttack(attack, defense);
        int dealt = target.TakeDamage(rawDamage);
        return new CombatEvent.DamageEvent(target, dealt);
    }
}

// no UI notify the enemy has burn yet
public class ApplyBurnEffect(int duration) : SkillEffect
{
    public CombatEvent Apply(Character user, Character target, Random rng)
    {
        target.BurnDuration = Math.Max(duration, target.BurnDuration);
        return new CombatEvent.StatusAppliedEvent(target, Status.Burn, target.BurnDuration);
    }
}

// No UI for this too, also need to adjust targeting for this to work first.
public class HealEffect(int amount) : SkillEffect
{
    public CombatEvent Apply(Character user, Character target, Random rng)
    {
        int healed = target.Heal(amount);
        return new CombatEvent.HealEvent(target, healed);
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
    public static CombatEvent TickBurn(Character character)
    {
        if(character.BurnDuration > 0)
        {
            // maybe add a fire resistance stat in the future? could be a nice idea for equipment
            int damageReceive = (int)ResolveAttack(2, character.Defense*0.1);
            int actualDamage = character.TakeDamage(damageReceive);
            character.BurnDuration--;
            return new CombatEvent.StatusTickedEvent(character, Status.Burn, actualDamage);
        }
        return new CombatEvent.StatusTickedEvent(character, Status.None, 0);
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

