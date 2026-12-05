// need combat state, eg player state.
public class UIManager(Character player, List<Character> enemies)
{
    private readonly List<string> _combatLog = new();
    public IReadOnlyList<string> CombatLog => _combatLog;
    public int consoleWidth = 50;
    public int logHeight = 30;

    private void drawTurnCombatLog()
    {
        int historyLen = CombatLog.Count;
        for(int i = 0; i < Math.Min(CombatLog.Count, logHeight); i++)
        {
            Console.SetCursorPosition(consoleWidth, i);
            Console.Write(CombatLog[i + Math.Max(historyLen - 30, 0)]);
        }
    }

    private void Log(string message)
    {
        Console.Clear();
        _combatLog.Add(message);
        showCombatStatus(player, enemies);
        drawTurnCombatLog();
        // Console.WriteLine(message);
    }
    // need player state
    // show player to input a number
    public string ReadLine() => Console.ReadLine() ?? string.Empty;

    public void showActionList(Character character) // the name is a bit confusing, make it bit hard to find where the skill is show
    {
        // stub for now, need skill interface to store character skill, then loop over it
        Console.WriteLine("0. skip");
        for (int i = 0; i < character.Skills.Count; i++)
        {
            string canUse = character.Skills[i].CanUse(character) ? "" : "[x mana]";
            Console.WriteLine($"{i + 1}. {character.Skills[i].Name} (MP: {character.Skills[i].ManaCost}) {canUse}");
        }
    }

    public void showMultiTarget(IReadOnlyList<Character> targets) 
    {
        Console.SetCursorPosition(0, 5+enemies.Count + player.Skills.Count);
        Console.WriteLine("0. cancel");
        foreach(var c in targets){
            Console.WriteLine($"{c.Name} (HP: {c.Health}/{c.MaxHealth})");
        }
        Console.WriteLine("0. cancel");
        Console.WriteLine("1. confirm");
    }
    
    // stub for now to make it require list of character
    // duplicate UI with showCombatStatus
    public void showTarget(IReadOnlyList<Character> targets) 
    {
        Console.SetCursorPosition(0, 5+enemies.Count + player.Skills.Count);
        Console.WriteLine("0. cancel");
        for (int i = 0; i < targets.Count; i++)
            Console.WriteLine($"{i + 1}. {targets[i].Name} (HP: {targets[i].Health}/{targets[i].MaxHealth})");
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

    public void showCombatEvent(CombatEvent combatEvent)
    {
        switch (combatEvent)
        {
            case CombatEvent.DamageEvent d:
                Log($"{d.Target.Name} took {d.Amount} damage!");
                break;
            case CombatEvent.HealEvent h:
                Log($"{h.Target.Name} healed for {h.Amount} HP!");
                break;
            case CombatEvent.StatusAppliedEvent s:
                Log($"{s.Target.Name} is afflicted with {s.Status} for {s.Duration} turn(s)!");
                break;
            case CombatEvent.StatusTickedEvent t:
                if (t.Damage > 0)
                    Log($"{t.Target.Name} took {t.Damage} {t.Status} damage!");
                else
                    Log($"{t.Target.Name}'s {t.Status} wore off.");
                break;
            case CombatEvent.DefeatedEvent d:
                Log($"{d.Target.Name} is defeated.");
                break;
            default:
                Log($"Unhandled combat event: {combatEvent}");
                break;
        }
    }

    public void showSkillResult(SkillResult result)
    {
        if (!result.Success)
        {
            string reason;
            if (string.IsNullOrWhiteSpace(result.FailureReason))
                reason = "unknown reason";
            else 
                reason = result.FailureReason;
            Log($"{result.Source.Name} failed to use {result.SkillName} ({reason}).");
            return;
        }

        Log($"{result.Source.Name} used {result.SkillName}!");
        foreach (var hit in result.Hits)
            showCombatEvent(hit);
    }

    public void Pause(int ms)
    {
        Thread.Sleep(ms);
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
    // design choice to show dead enemy
    public void showCombatStatus(Character Player, List<Character> Enemies)
    {
        player=Player;
        enemies=Enemies;
        Console.SetCursorPosition(0,0);
        Console.WriteLine($"""
        =================== COMBAT ===================
        {player.Name,-12} HP: {player.Health}/{player.MaxHealth} | MP: {player.Mana}/{player.MaxMana}
        ----------------------------------------------
        """);
        foreach (var e in enemies)
            Console.WriteLine($"{e.Name,-12} HP: {e.Health}/{e.MaxHealth}");
        Console.WriteLine("=============================================");
    }

    public void WaitForExit()
    {
        Console.WriteLine();
        Console.WriteLine("Press any key to exit...");
        Console.ReadKey(intercept: true);
    }

    public int PromptChoice(Action showPrompt, Func<(int input, int status)> getInput)
    {
        int input, status;
        do
        {
            Console.SetCursorPosition(0, 4+enemies.Count);
            showPrompt();
            (input, status) = getInput();
            showInputStatus(status);
        } while (status != 0);
        return input;
    }
}