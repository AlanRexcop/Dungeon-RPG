public class Character
{
    public string Name="No Name";
    public int Health{get; private set;} =100;
    public int MaxHealth {get; private set;} =100;
    public int Mana{get; private set;}=20;
    public int MaxMana{get; private set;}=20;
    public int Defense{get; private set;}=10;
    public int AttackPower{get; private set;}=10;
    public bool IsPlayerControlled { get; set; }
    
    private readonly List<Skill> _skills;
    public IReadOnlyList<Skill> Skills => _skills;
    public int BurnDuration{get; set;}=0; 

    public Character(string name, int maxHealth, int maxMana, int defense, int attackPower, List<Skill> skills, bool isPlayerControlled = false)
    {
        Name = name;
        MaxHealth = maxHealth;
        Health = MaxHealth;
        MaxMana = maxMana;
        Mana = MaxMana;
        Defense = defense;
        AttackPower = attackPower;
        _skills = skills.ToList();  // copy skill list
        IsPlayerControlled = isPlayerControlled;
    }

    public int Heal(int amount)
    {
        int before = Health;
        Health = Math.Min(MaxHealth, Health + amount);
        return Health - before;
    }
    
    public int TakeDamage(int amount)
    {
        int actualDamage = Math.Min(Health, amount);
        Health -= actualDamage;
        return actualDamage;
    }

    public int RestoreMana(int amount)
    {
        int before = Mana;
        Mana = Math.Min(MaxMana, Mana + amount);
        return Mana - before;
    }

    public bool ConsumeMana(int amount)
    {
        if(Mana >= amount)
        {
            Mana -= amount;
            return true;
        }else return false;
    }

    // idk if it worth making this function, since I doubt it going to change for some functionality in the future
    // hide the query logic for readability maybe? idk
    public IReadOnlyList<Skill> GetUsableSkill()
    {
        return _skills.Where(s => s.CanUse(this)).ToList();
    }
}

public static class CharacterCreator
{
    public static Character CreateGrunt()
    {
        return new Character("Grunt", 80, 15, 5, 10, [
            SkillRegistry.Slash,
            SkillRegistry.Pierce,
            SkillRegistry.Fireball
        ], false);
    }

    public static Character CreatePlayer()
    {
        return new Character("Player A",100,25,10,15, [
            SkillRegistry.Slash,
            SkillRegistry.Pierce,
            SkillRegistry.Fireball
        ], true);
    }
}

