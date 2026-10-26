public record AttackResult(bool Success, int DamageDealt, string Action);
public record EffectResult(bool Tick, int DamageDealt, string EffectName);

public interface ISkill
{
    string Name { get; }
    int ManaCost { get; }
    AttackResult Execute(Character user, Character target);
    bool CanUse(Character user)
    {
        return user.Mana >= ManaCost;
    }
}
// might probably made an abstract for all basic skill where you only need to change some stat to make it different
// then we can support more complex skill
public class SlashAttack : ISkill
{

    public string Name => "Slash";
    public int ManaCost => 0;

    public AttackResult Execute(Character attacker, Character defender)
    {
        // we will let damage calculation live at float type, 
        // until when does it directly affect Health where we convert it back to int
        int damageReceive = (int)CombatManager.ResolveAttack(attacker.AttackPower, defender.Defense);
        int actualDamage = defender.TakeDamage(damageReceive); 
        return new AttackResult(true, actualDamage, Name);    
    }   
}

// a lower attack power move with piecing capability
public class PierceSkill : ISkill
{
    public string Name => "Pierce";
    public int ManaCost => 5;
    public AttackResult Execute(Character attacker, Character defender)
    {
        int actualDamage = 0;
        bool success = false;
        if (attacker.ConsumeMana(ManaCost))
        {
            int damageReceive = (int)CombatManager.ResolveAttack(attacker.AttackPower * 0.8 + 5, defender.Defense * 0.8);
            actualDamage = defender.TakeDamage(damageReceive);               
            success = true; 
        }
        return new AttackResult(success, actualDamage, Name);        
    }
}

// a burn attack with burn status effect
// at this point in the past I would think why need a system like this where I only need to change a few number to make a new skill, 
// so I invent a whole new stamina bar and add multiphase fancy skill with special target mechanic, and everything went south.
// maybe list of defender? since fireball explode.
public class FireballSkill : ISkill
{
    public string Name => "Fire ball";
    public int ManaCost => 10;
    public AttackResult Execute(Character attacker, Character defender)
    {
        int actualDamage = 0;
        bool success = false;
        if (attacker.ConsumeMana(ManaCost))
        {
            int damageReceive = (int)CombatManager.ResolveAttack(attacker.AttackPower * 1.2 + 10, defender.Defense);
            actualDamage = defender.TakeDamage(damageReceive);   
            defender.BurnDuration = Math.Max(5, defender.BurnDuration);            
            success = true; 
        }
        return new AttackResult(success, actualDamage, Name);        
    }
}

public class CombatManager
{
    public static double ResolveAttack(double attackPower, double defensePower)
    {
        double defenseRatio = defensePower/(defensePower+attackPower);
        double damageReceive = attackPower * (1.0 - defenseRatio);
        return Math.Max(damageReceive, 1);
    }

    // need ISkill? probably no for a small homework game with 3 skill
    // basic attack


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

