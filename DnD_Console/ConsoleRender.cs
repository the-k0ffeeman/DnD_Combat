using DnD_Combat.Core;

namespace DnD_Combat.ConsoleApp
{
    public static class ConsoleRenderer
    {
        static ConsoleColor ColorText(Combatant combatant)
        {
            return combatant switch
            {
                Hero => ConsoleSettings.Hero,
                Monster => ConsoleSettings.Monster,
                _ => ConsoleSettings.Default,
            };
        }

        public static void ShowCombatant(Combatant combatant)
        {
            Console.ForegroundColor = ColorText(combatant);
            Console.WriteLine($"{combatant.Type.PadRight(10, '.')}LVL {combatant.Level}. | HP: {combatant.CurrentHp,2}/{combatant.MaxHp,-2}");
            Console.ForegroundColor = ConsoleSettings.Default;
        }
        public static void ShowCombatantShort(Combatant combatant)
        {
            Console.ForegroundColor = ColorText(combatant);
            Console.Write($"{combatant.Type} (HP: {combatant.CurrentHp,-2}/{combatant.MaxHp,2})");
            Console.ForegroundColor = ConsoleSettings.Default;
        }

        public static void ShowParty(List<Combatant> party, int x = -1, int y = -1)
        {
            if (x == -1) x = Console.GetCursorPosition().Left;
            if (y == -1) y = Console.GetCursorPosition().Top;

            Console.SetCursorPosition(x, y++);
            switch (party[0])
            {
                case Hero:
                    Console.ForegroundColor = ConsoleColor.DarkBlue;
                    Console.WriteLine("-------    HEROES    -------");
                    Console.ForegroundColor = ConsoleSettings.Hero;
                    break;
                case Monster:
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    Console.WriteLine("-------   MONSTERS   --------");
                    Console.ForegroundColor = ConsoleSettings.Monster;
                    break;
                default:
                    break;
            }
            foreach (Combatant combatant in party)
            {
                Console.SetCursorPosition(x, y++);
                ShowCombatant(combatant);
            }
            Console.WriteLine();
        }
        public static void PrintParties(List<Combatant> light, List<Combatant> dark)
        {
            ShowParty(light, 0, 0);
            ShowParty(dark, ConsoleSettings.RightColumn, 0);
        }

        public static void DeclareAttack(Combatant attacker, Combatant target)
        {
            ShowCombatantShort(attacker);
            Console.Write(" is attacking ");
            ShowCombatantShort(target);
            Console.WriteLine();
        }
        public static void ShowActionMenu()
        {
            Console.WriteLine("[A]ttack  [S]kill");
        }

        public static void NormalAttack(Combatant attacker, Combatant target)
        {
            ShowCombatantShort(attacker);
            Console.Write($" used {attacker.Weapon} on ");
            ShowCombatantShort(target);
            Console.WriteLine();
        }
        public static void SkillAttack(Combatant attacker, Combatant target)
        {
            Console.Write($"Cast {attacker.Skill?.Name} -> ");
            switch (attacker.Skill)
            {
                case IDamage:
                    Console.ForegroundColor = ColorText(target);
                    ShowCombatantShort(target);
                    break;
                case IHeal:
                    Console.ForegroundColor = ColorText(attacker);
                    ShowCombatantShort(attacker);
                    break;
                default:
                    break;
            }
            Console.WriteLine();
        }

        public static void ShowDamage(int damage)
        {
            Console.Write("Damage rolled: ");
            Console.ForegroundColor = ConsoleSettings.Damage;
            Console.WriteLine($"-{damage}");
            Console.ForegroundColor = ConsoleSettings.Default;
        }
        public static void ShowHeal(int heal)
        {
            Console.Write("Health restored: ");
            Console.ForegroundColor = ConsoleSettings.Heal;
            Console.WriteLine($"+{heal}");
            Console.ForegroundColor = ConsoleSettings.Default;
        }
    }
}