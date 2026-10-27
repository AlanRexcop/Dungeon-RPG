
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
        var combat = new CombatManager();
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
        return true;
    }
}
