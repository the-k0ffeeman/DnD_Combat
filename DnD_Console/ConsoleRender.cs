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

        static string FormLine(int length, char symbol = ' ')
        {
            string line = "";
            for (int i = 0; i < length; i++)
            {
                line += symbol;
            }
            return line;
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
            Console.Write($"{combatant.Type} (HP: {combatant.CurrentHp,2}/{combatant.MaxHp,2})");
            Console.ForegroundColor = ConsoleSettings.Default;
        }
        public static void ShowCombatantType(Combatant combatant)
        {
            Console.ForegroundColor = ColorText(combatant);
            Console.Write($"{combatant.Type}");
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
                    Console.WriteLine("-------   MONSTERS   -------");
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
            Console.WriteLine("\n");
        }

        public static void ShowNewEncounter(List<Combatant> party, Combatant target, int[] turns)
        {
            int LineSize = target.Type.Length + 28;
            int padding = (ConsoleSettings.WindowSize - LineSize) / 2;
            string header = "        BATTLE ";
            if ((ConsoleSettings.WindowSize - LineSize) % 2 == 1) { padding--; header += " "; }
            header += "STARTED";

            Console.WriteLine(FormLine(padding) + header);
            Console.WriteLine(FormLine(padding) + FormLine(LineSize, '-'));
            Console.Write(FormLine(padding) + "Enemy selected: ");
            Console.ForegroundColor = ConsoleSettings.Monster;
            ShowCombatantShort(target);
            Console.ForegroundColor = ConsoleSettings.Default;
            Console.WriteLine("\n");

            Console.Write("Turnes for the battle rolled: ");
            int i = 0;
            while (i < turns.Length)
            {
                Combatant combatant = (turns[i] == party.Count) ? target : party[turns[i]]; i++;
                Console.ForegroundColor = ColorText(combatant);
                Console.Write(combatant.Type);
                Console.ForegroundColor = ConsoleSettings.Default;
                if (i < turns.Length)
                {
                    Console.Write(" -> ");
                }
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
            ShowCombatantType(attacker);
            Console.Write($" used {attacker.Weapon} on ");
            ShowCombatantType(target);
            Console.WriteLine();
        }
        public static void SkillAttack(Combatant attacker, Combatant target)
        {
            Console.Write($"Cast {attacker.Skill?.Name} -> ");
            switch (attacker.Skill)
            {
                case IDamage:
                    Console.ForegroundColor = ColorText(target);
                    ShowCombatantType(target);
                    break;
                case IHeal:
                    Console.ForegroundColor = ColorText(attacker);
                    ShowCombatantType(attacker);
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