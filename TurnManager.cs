public class TurnManager(Character player, Character enemy, UIManager UI)
{
    Character Player = player, Enemy = enemy;
    CombatManager combatManager = new CombatManager();
    UIManager uIManager = UI;
    PlayerController playerController = new PlayerController(UI.ReadLine);
    AIController aiController = new AIController();

    // orchestrating what UI show and how a turn run.
    public void RunTurn(bool isPlayerTurn)
    {
        Character activeCharacter;
        if(isPlayerTurn) {
			uIManager.showCombatStatus(Player, Enemy);
			activeCharacter = Player;
		}
        else activeCharacter = Enemy;

        // apply status to player
        // this is really hard to loop(apply effect -> show UI animation), cant wrap my head around yet
        EffectResult effect = CombatManager.TickBurn(activeCharacter);
        uIManager.showEffect(activeCharacter, effect);

        if(activeCharacter.Health <= 0) // check if dead after burning
        {
            uIManager.showDead(activeCharacter);
            return;
        }

        // take player input, which skill he chose
        int skillChoice = GetInput(isPlayerTurn);
        int targetChoice = 0; // stub
        // apply to enemy
        Character target = GetTarget(isPlayerTurn, targetChoice);
        // suddenly an interface here come in handy

        if (skillChoice == 0)
		{
			uIManager.showSkipTurn(activeCharacter);
		}
		else
		{
        	ISkill skill = activeCharacter.Skills[skillChoice-1];
            AttackResult result = skill.Execute(activeCharacter, target);
            uIManager.showAction(activeCharacter, target, result); // if need to upgrade to console graphic with animation, can make a fire command here that log animation and the time it fire. UI manager can then iterate all the event and play the correct frame and animation 
            // old me would probably... (after checking old code, kinda ew, drop it was a good idea)
            // so old me would probably define a function interface of how to construct the action string in the skill class, 
            // then pass it back here then pass to UI for printing, but then I havent define a UI class yet so console writeline we go
            // it seems old me dont like the idea of a class create solely to pass data here, since that is a hassle to old me. 
            // what was I thinking back then?
            // He think that do the thing right when the data is created is shorter and less code than passing it around. in someway that true but it make it very hard to reason across the many layer in a system

		}

        // check enemy dead, here turn manager have to know player state, not very clear but work for now
        if(target.Health <= 0)
        {
            uIManager.showDead(target);
        }
    }

    public void gameloop()
    {
        bool isPlayerTurn = true;
        while (!isBattleConclude(isPlayerTurn))
        {
            RunTurn(isPlayerTurn);
            isPlayerTurn = !isPlayerTurn;

        }

        // this probably fine, since this function only handle battle loop and fire win loss condition
        // probably still clean.
        if (Player.Health <= 0)
        {
            uIManager.showLoss(Player);
        }
        else
        {
            uIManager.showVictory(Player);
        }
        uIManager.WaitForExit();
    }

    // choosing target logic can be here later, input is support to be player input to target specific enemy later
    public Character GetTarget(bool isPlayerTurn, int input)
    {
        if(isPlayerTurn)
            return Enemy;
        else
            return Player;
    }
    // I seems to have a habit of writting many small function now, that come from me have to refactor a huge research codebase
    // idk if fire UI signal from here is good, i'm kinda try to avoid let PlayerController handle it, but this bloat turnManager
    public int GetInput(bool isPlayerTurn)
    {
        if(isPlayerTurn)
        {
            int input, status;
            do{
                // need player state or skill list data to do skill menu. 
                // but passing player state to UI might be bad. the player stat is not final and might need change depend on gameplay tuning
                // might be a better idea to declare an interface function to pass the needed data.
				uIManager.showPromptInt(Player);
                (input, status) = playerController.GetInput(0, Player.Skills.Count());
                uIManager.showInputStatus(status);
            }while (status != 0);
            return input;
        }
        else
        {
            return aiController.GetInput(Enemy);
        }
    }

    public bool isBattleConclude(bool isPlayerTurn)
    {
        // dummy code, later might replace with check all team member on each side
        // also check special case if damage reflect make out of turn dead too
        return Player.Health <= 0 || Enemy.Health <= 0;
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
    public (int input, int status) GetInput(int min, int max)
    {
        string input;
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
public class AIController
{
    // dummy code for now
    public int GetInput(Character character)
    {
        return 1;
    }
}