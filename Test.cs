static public class Test
{
    static bool Approximately(double a, double b, double eps = 0.0001)
        => Math.Abs(a - b) < eps;

    static bool testDamageFormula()
    {
        if (!Approximately(CombatManager.ResolveAttack(10, 10), 5)) return false;
        if (!Approximately(CombatManager.ResolveAttack(20, 10), 20.0*2/3.0)) return false;
        if (!Approximately(CombatManager.ResolveAttack(10, 20), 10.0/3.0)) return false;
        if (!Approximately(CombatManager.ResolveAttack(10, 100), 1)) return false;
        return true;
    }

    static bool TestBurnTicking()
    {
        var character = new Character("Dummy", 100, 10, 0, 10, []);
        character.BurnDuration = 1;

        // First tick: should deal damage and decrement to 0
        EffectResult effect = CombatManager.TickBurn(character);
        if (!effect.Tick || character.BurnDuration != 0 || character.Health == 100) return false;

        // Second tick: burn expired, should not tick
        EffectResult effectAgain = CombatManager.TickBurn(character);
        if (effectAgain.Tick) return false;

        return true;
    }

    static bool TestConsumeMana()
    {
        // Character initialized with 20/20 Mana
        var character = new Character("TestMage", 100, 20, 10, 10, []);

        // 1. Under mana: Spend 5 out of 20
        bool underSpend = character.ConsumeMana(5);
        if (!underSpend || character.Mana != 15) return false;

        // 2. Exact mana: Spend the remaining 15 down to 0
        bool exactSpend = character.ConsumeMana(15);
        if (!exactSpend || character.Mana != 0) return false;

        // 3. Over mana: Attempt to spend 5 with 0 mana available
        bool overSpend = character.ConsumeMana(5);
        // Must return false AND must NOT drop mana below 0
        if (overSpend || character.Mana != 0) return false;

        return true;
    }

    static bool TestHeal()
    {
        var character = new Character("TestHealer", 100, 20, 10, 10, []);

        // 1. Below max: heal 20 from 70 -> 90
        character.TakeDamage(30);
        int healedBelow = character.Heal(20);
        if (healedBelow != 20 || character.Health != 90) return false;

        // 2. Exactly at max: heal 10 from 90 -> 100
        int healedExact = character.Heal(10);
        if (healedExact != 10 || character.Health != 100) return false;

        // 3. Past max: heal 5 from 100 stays 100
        int healedPast = character.Heal(5);
        if (healedPast != 0 || character.Health != 100) return false;

        return true;
    }

    static bool TestRestoreMana()
    {
        var character = new Character("TestMage", 100, 20, 10, 10, []);

        // Start from 5 mana
        character.ConsumeMana(15);

        // 1. Below max: restore 10 from 5 -> 15
        int restoredBelow = character.RestoreMana(10);
        if (restoredBelow != 10 || character.Mana != 15) return false;

        // 2. Exactly at max: restore 5 from 15 -> 20
        int restoredExact = character.RestoreMana(5);
        if (restoredExact != 5 || character.Mana != 20) return false;

        // 3. Past max: restore 5 from 20 stays 20
        int restoredPast = character.RestoreMana(5);
        if (restoredPast != 0 || character.Mana != 20) return false;

        return true;
    }

    static bool TestAIController()
    {
        // 1. Contract: every call returns 0 or a valid usable 1-based index
        var character = CharacterCreator.CreateGrunt();
        var ai = new AIController(new Random(42));
        for (int i = 0; i < 100; i++)
        {
            int result = ai.GetInput(character);
            if (result < 0 || result > character.Skills.Count) return false; // test out of range
            if (result > 0 && !character.Skills[result - 1].CanUse(character)) return false;  // test usable skill only
        }

        // 2. No usable skills -> must return 0
        var broke = new Character("Broke", 100, 0, 10, 10, [ SkillRegistry.Pierce ]);
        var ai2 = new AIController(new Random(1));
        if (ai2.GetInput(broke) != 0) return false;

        return true;
    }

    static bool TestBattleOutcome()
    {
        var ui = new UIManager();
        var rng = new Random();
        // empty enemy list -> PlayerWins
        var player = CharacterCreator.CreatePlayer();
        var tm1 = new TurnManager(player, new List<Character>(), ui, rng);
        if (tm1.IsBattleConclude() != BattleOutcome.PlayerWins) return false;

        // dead player -> PlayerLoses
        // must be careful when changing how damage is taken here
        var player2 = CharacterCreator.CreatePlayer();
        player2.TakeDamage(player2.MaxHealth);
        var grunt = CharacterCreator.CreateGrunt();
        var tm2 = new TurnManager(player2, new List<Character> { grunt }, ui, rng);
        if (tm2.IsBattleConclude() != BattleOutcome.PlayerLoses) return false;

        // both alive -> InProgress
        var player3 = CharacterCreator.CreatePlayer();
        var grunt2 = CharacterCreator.CreateGrunt();
        var tm3 = new TurnManager(player3, new List<Character> { grunt2 }, ui, rng);
        if (tm3.IsBattleConclude() != BattleOutcome.InProgress) return false;

        return true;
    }

    static public bool RunTest()
    {
        if (!testDamageFormula())
        {
            Console.WriteLine("Tests Damage Formula failed. Exiting.");
            return false;
        }

        if (!TestBurnTicking())
        {
            Console.WriteLine("Tests Burn Ticking failed. Exiting.");
            return false;
        }

        if (!TestConsumeMana())
        {
            Console.WriteLine("Tests Consume Mana failed. Exiting.");
            return false;
        }

        if (!TestHeal())
        {
            Console.WriteLine("Tests Heal failed. Exiting.");
            return false;
        }

        if (!TestRestoreMana())
        {
            Console.WriteLine("Tests Restore Mana failed. Exiting.");
            return false;
        }

        if (!TestAIController())
        {
            Console.WriteLine("Tests AI Controller failed. Exiting.");
            return false;
        }

        if (!TestBattleOutcome())
        {
            Console.WriteLine("Tests Battle Outcome failed. Exiting.");
            return false;
        }
        return true;
    }
}