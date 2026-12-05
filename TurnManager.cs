public enum BattleOutcome { InProgress, PlayerWins, PlayerLoses };

public class TurnManager(Character player, List<Character> enemies, UIManager UI, Random rng)
{
    Character Player = player;
    List<Character> Enemies = enemies.ToList();
    UIManager uIManager = UI;
    PlayerController playerController = new PlayerController(UI.ReadLine);
    AIController aiController = new AIController(rng);

    const int TurnDelayTime = 1000;

    // orchestrating what UI show and how a turn run.
    public void RunTurn(Character activeCharacter)
    {
        // apply status to player
        // this is really hard to loop(apply effect -> show UI animation), cant wrap my head around yet
        // this part here could be refactor to pre input combat event, right now only use for status so abstract tick burn into combat event is a bit premature
        var effect = CombatManager.TickBurn(activeCharacter);
        // duct tape fix
        if (effect is not null)
            uIManager.showCombatEvent(effect);

        if(activeCharacter.Health <= 0) // check if dead after burning
        {
            uIManager.showDead(activeCharacter);
            return;
        }

        // take player input, which skill he chose
        while(true){
            int skillChoice = GetAction(activeCharacter);

            if (skillChoice == 0)
            {
                uIManager.showSkipTurn(activeCharacter);
                return;
            }
            Skill skill = activeCharacter.Skills[skillChoice-1];
            List<Character>? targets = GetTarget(activeCharacter, skill.Targeting); // should i make this return index? kinda want to avoid null
            if(targets is null)continue;
            // hmm... this a bit hard to do. last time I would just do this without thinking about how to pass message to UI properly
            // the UI I want is, player use fireball -> enemy A receive X damage -> enemy B receive X damage
            // properly need to turn attack result into a list...
            var result = skill.Execute(activeCharacter, targets, rng);  
            uIManager.showSkillResult(result); // if need to upgrade to console graphic with animation, can make a fire command here that log animation and the time it fire. UI manager can then iterate all the event and play the correct frame and animation 
            
            // check enemy dead, here turn manager have to know player state, not very clear but work for now
            // should move this logic else where, in case of aoe.
            // -> idk, work for aoe now
            foreach (var t in targets)
            {
                if (t.Health <= 0)
                    uIManager.showDead(t);
            }
            break;
        }
    }

    public void gameloop()
    {
        List<int> turnOrder = Enumerable.Range(0, Enemies.Count + 1).ToList();

        while (IsBattleConclude() == BattleOutcome.InProgress)
        {
            Shuffle(turnOrder);
            foreach (int idx in turnOrder)
            {
                if (IsBattleConclude() != BattleOutcome.InProgress)
                    break;

                if (idx == 0)
                {
                    uIManager.showCombatStatus(Player, Enemies);
                    RunTurn(Player);
                }
                else if (Enemies[idx - 1].Health > 0)
                {
                    RunTurn(Enemies[idx - 1]);
                    uIManager.Pause(TurnDelayTime);
                }
            }
        }

        // this probably fine, since this function only handle battle loop and fire win loss condition
        // probably still clean.
        if (IsBattleConclude() == BattleOutcome.PlayerLoses)
        {
            uIManager.showLoss(Player);
        }
        else
        {
            uIManager.showVictory(Player);
        }
        uIManager.WaitForExit();
    }

    // Fisher-Yates shuffle using the built-in Random
    private void Shuffle(List<int> list)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int j = rng.Next(i + 1);
            (list[i], list[j]) = (list[j], list[i]);
        }
    }

    // choosing target logic can be here later, input is support to be player input to target specific enemy later
    public List<Character>? GetTarget(Character activeCharacter, TargetingMode mode) // similar to getAction, should be fine for now, they return different type now anyway
    {
        if (activeCharacter.IsPlayerControlled)
        // have potential to become god class...
        {
            List<Character>targetable = Enemies.Where(e => e.Health > 0).ToList();
            if(mode is TargetingMode.AllEnemies)
            {
                // logic for aoe skill, return list of all enemy.
                // UI still show 0 for cancel, 1 for confirm.
                int target = uIManager.PromptChoice(
                    () => uIManager.showMultiTarget(targetable),
                    () => playerController.GetInput(0, 1));
                if (target == 0) return null;
                return targetable;
            }
            else
            {
                int single = uIManager.PromptChoice(
                    () => uIManager.showTarget(targetable),
                    () => playerController.GetInput(0, targetable.Count));
                if (single == 0) return null;
                return [targetable[single - 1]];
            }

        }
        else
        {
            return [aiController.GetTarget([Player])]; // need AI target choosing later
        }
    }
    // I seems to have a habit of writting many small function now, that come from me have to refactor a huge research codebase
    // idk if fire UI signal from here is good, i'm kinda try to avoid let PlayerController handle it, but this bloat turnManager
    // it okay, design choice, avoid
    public int GetAction(Character activeCharacter)
    {
        if(activeCharacter.IsPlayerControlled)
        {
            // need player state or skill list data to do skill menu. 
            // but passing player state to UI might be bad. the player stat is not final and might need change depend on gameplay tuning
            // might be a better idea to declare an interface function to pass the needed data.
            // -> we don't need that much guard if the list is read only, or change to pass the usable skill list from here. but not need now.
            return uIManager.PromptChoice(
                () => uIManager.showActionList(activeCharacter),
                () => playerController.GetInput(0, activeCharacter.Skills.Count));
        }
        else
        {
            return aiController.GetInput(activeCharacter);
        }
    }

    // dummy code, later might replace with check all team member on each side
    // also check special case if damage reflect make out of turn dead too
    // nah, that domain logic, let this handle checking health only
    public BattleOutcome IsBattleConclude()
    {
        // battle ends when player is dead or all enemies are dead
        if (Player.Health <= 0) return BattleOutcome.PlayerLoses;
        if (Enemies.All(e => e.Health <= 0)) return BattleOutcome.PlayerWins;
        return BattleOutcome.InProgress;
    }
}
// should player controller know about player state and UI manager?
// maybe thinking in a way that Controller send a signal notify that UI should show prompt for player
// so here, a signal is just a function call from PlayerController
// so PlayerController and TurnManager should use the same UIManager.
// nah, playerInput should not be concern with UI
public class PlayerController(Func<string?> ReadInput)
{
    // get player int input, reject if different type or out of range, reflect in status
    // 0 success, 1 for different type, 2 for out of range
    // probably need enum here, status number is not readable.
    public (int input, int status) GetInput(int min, int max)
    {
        string? input;
        int status=0;
        do {
            // idk the clean way here, follow AI suggestion. but also later I want to implement event driven input anyway.
            input = ReadInput();
        }while (string.IsNullOrWhiteSpace(input));

        if(!int.TryParse(input, out int result))
        {
            return (0,1);
        }

        if(result < min || result > max)
        {
            status = 2;
        }
        return (result, status);
    }
}

// check possible enemy move, then random from them
public class AIController(Random rng)
{
    // don't know how random class work in C#, maybe add a weighted probability for each skill later?
    // or state logic
    // if want easy debug then this should be stateless class. and strict control on what the AI can see maybe?
    public int GetInput(Character character)
    {
        var usable = character.Skills
            .Select((skill, index) => (skill, index))
            .Where(pair => pair.skill.CanUse(character))
            .ToList();
        if (usable.Count == 0) return 0;
        return usable[rng.Next(usable.Count)].index + 1;
    }

    public Character GetTarget(List<Character> targetable)
    {
        return targetable[rng.Next(targetable.Count)];
    }
}