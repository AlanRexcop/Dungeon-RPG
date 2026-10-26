// need combat state, eg player state.
public class UIManager
{
    private readonly List<string> _combatLog = new();
    public IReadOnlyList<string> CombatLog => _combatLog;

    private void Log(string message)
    {
        _combatLog.Add(message);
        Console.WriteLine(message);
    }
    // need player state
    // show player to input a number
    public string ReadLine() => Console.ReadLine() ?? string.Empty;

    public void showPromptInt(Character character) // the name is a bit confusing, make it bit hard to find where the skill is show
    {
        // stub for now, need skill interface to store character skill, then loop over it
        Console.WriteLine("0. skip");
        for (int i = 0; i < character.Skills.Count; i++)
        {
            string canUse = character.Skills[i].CanUse(character) ? "[x]" : "";
            Console.WriteLine($"{i + 1}. {character.Skills[i].Name} (MP: {character.Skills[i].ManaCost}) {canUse}");
        }
    }

    public void showInputStatus(int status)
    {
        // through whole status here and let UIManager decide on what to do, can change to show dialog when input success later if needed.
        switch (status)
        {
            case 1:
                Console.WriteLine("Need to input a number");
                break;
            case 2:
                Console.WriteLine("input out of range!");
                break;
        }
    }
    public void showEffect(Character character, EffectResult effect)
    {
        if(effect.Tick)
            Log($"{character.Name} took {effect.DamageDealt} {effect.EffectName} damage!");
    }

    public void showAction(Character doer, Character receiver, AttackResult result)
    {
        if(result.Success)
        	Log($"{doer.Name} used {result.Action} on {receiver.Name} for {result.DamageDealt} damage!");
		else
            // probably need skill or combat manager to throw out why the action fail too. was it miss, block, ineffective or out of resource (mana, stamina later on)
        	Log($"{doer.Name} fail to used {result.Action} on {receiver.Name}");
    }

    // deadcode right now, no one use it
    public void showNotEnoughMana(Character character)
    {
        Log(character.Name + " dont have enough mana!");
    }

    public void showDead(Character character)
    {
        Log(character.Name + " is defeated.");
    }

    public void showVictory(Character character)
    {
        Log(character.Name + " win!");
    }

    public void showLoss(Character character)
    {
        Log(character.Name + " lose!!");
    }

    public void showSkipTurn(Character character)
    {
        Log(character.Name + " skip turn.");
    }
	// properly need a proper struct to wrap combat status here
	public void showCombatStatus(Character Player, Character Enemy)
	{
		Console.WriteLine($"""
        =================== COMBAT ===================
        {Player.Name,-12} HP: {Player.Health}/{Player.MaxHealth} | MP: {Player.Mana}/{Player.MaxMana}
        {Enemy.Name,-12} HP: {Enemy.Health}/{Enemy.MaxHealth} 
        ==============================================
        """);
	}
    public void WaitForExit()
    {
        Console.WriteLine();
        Console.WriteLine("Press any key to exit...");
        Console.ReadKey(intercept: true);
    }
}