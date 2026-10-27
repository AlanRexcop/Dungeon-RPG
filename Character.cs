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
    
    private readonly List<ISkill> _skills;
    public IReadOnlyList<ISkill> Skills => _skills;
    public int BurnDuration{get; set;}=-1; 

    public Character(string name, int maxHealth, int maxMana, int defense, int attackPower, List<ISkill> skills, bool isPlayerControlled = false)
    {
        Name = name;
        MaxHealth = maxHealth;
        Health = MaxHealth;
        MaxMana = maxMana;
        Mana = MaxMana;
        Defense = defense;
        AttackPower = attackPower;
        _skills = skills;
        IsPlayerControlled = isPlayerControlled;
    }

    public void ChangeHealth(int amount)
    {
        Health = Math.Clamp(Health + amount, 0, MaxHealth);
    }
    
    public int TakeDamage(int amount)
    {
        int actualDamage = Math.Min(Health, amount);
        Health -= actualDamage;
        return actualDamage;
    }

    public void ChangeMana(int amount)
    {
        Mana = Math.Clamp(Mana + amount, 0, MaxMana);
    }

    public bool ConsumeMana(int amount)
    {
        if(Mana >= amount)
        {
            ChangeMana(-amount);
            return true;
        }else return false;
    }
}

public static class CharacterCreator
{
    public static Character CreateGrunt()
    {
        return new Character("Grunt", 80, 15, 5, 10, [
            new SlashAttack(),
            new PierceSkill(),
            new FireballSkill()
        ], false);
    }

    public static Character CreatePlayer()
    {
        return new Character("Player A",100,25,10,15, [
            new SlashAttack(),
            new PierceSkill(),
            new FireballSkill()
        ], true);
    }
}

