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

        static string FormLine(int length, char symbol = ' ') => new(symbol, length);

        public static void ShowEvent(string eventName, Combatant? combatant = null)
        {
            if (combatant == null)
            {
                int lineSize = ((eventName == "Win")) ? 20 : 8;
                int availableWidth = ConsoleSettings.WindowSize - 2 * ConsoleSettings.WindowSide;
                int padding = ConsoleSettings.WindowSide + (availableWidth - lineSize) / 2;

                if (eventName == "Win")
                {
                    Console.WriteLine(FormLine(padding) + "MISSION ACCOMPLISHED");
                    Console.ForegroundColor = ConsoleSettings.Win;
                    Console.WriteLine(FormLine(padding) + "       respect+");
                }
                else
                {
                    Console.ForegroundColor = ConsoleSettings.Lose;
                    Console.WriteLine(FormLine(padding) + "YOU DIED");
                }
            }
            else
            {
                int lineSize = ((eventName == "STARTED")) ? combatant!.Type.Length + 28 : 31;

                int availableWidth = ConsoleSettings.WindowSize - 2 * ConsoleSettings.WindowSide;
                int padding = ConsoleSettings.WindowSide + (availableWidth - lineSize) / 2;

                string header = $"BATTLE {eventName}";
                int centered = (lineSize - header.Length) / 2;

                Console.WriteLine(FormLine(padding) + FormLine(centered) + header);
                Console.WriteLine(FormLine(padding) + FormLine(lineSize, '-'));

                if (eventName == "STARTED")
                {
                    Console.Write(FormLine(padding) + "Enemy selected: ");
                    Console.ForegroundColor = ConsoleSettings.Monster;
                    ShowCombatantShort(combatant!);
                }
                else if (eventName == "ENDED")
                {
                    string message = combatant is Hero ? "YOU LOST!" : "YOU  WON!";
                    centered = (lineSize - message.Length) / 2;

                    Console.ForegroundColor = (combatant is Hero) ? ConsoleSettings.Lose : ConsoleSettings.Win;
                    Console.Write(FormLine(padding) + FormLine(centered) + message);
                }
            }
            Console.ForegroundColor = ConsoleSettings.Default;
            Console.WriteLine("\n");
        }

        public static void WriteMessage(string message)
        {
            Console.ForegroundColor = ConsoleSettings.Message;
            Console.WriteLine("\n" + FormLine(ConsoleSettings.WindowSide) + message);
            Console.ForegroundColor = ConsoleSettings.Default;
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
        public static void ShowFallen(Combatant combatant)
        {
            Console.ForegroundColor = combatant switch
            {
                Hero => ConsoleColor.Magenta,
                Monster => ConsoleColor.DarkGreen,
                _ => ConsoleSettings.Default,
            };
            Console.WriteLine($"{FormLine(ConsoleSettings.WindowSide) + combatant.Type} was defeated!");
            Console.ForegroundColor = ConsoleSettings.Default;
        }
        
        public static void ShowNewEncounter(Combatant target, List<Combatant> turns)
        {
            ShowEvent("STARTED", target);

            Console.Write(FormLine(ConsoleSettings.WindowSide) + "Turns for the battle rolled: ");
            foreach (Combatant combatant in turns)
            {
                Console.ForegroundColor = ColorText(combatant);
                Console.Write(combatant.Type);
                Console.ForegroundColor = ConsoleSettings.Default;
                if (combatant != turns.Last())
                {
                    Console.Write(" -> ");
                }
            }
            Console.WriteLine();
        }
        
        public static void ShowParty(List<Combatant> party, int x = -1, int y = -1)
        {
            if (x == -1) x = Console.GetCursorPosition().Left;
            if (y == -1) y = Console.GetCursorPosition().Top;

            for (int i = 0; i <= party.Count+1; i++)
            {
                Console.SetCursorPosition(x, y+i);
                Console.Write(new string(' ', 28));
            }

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
        public static void PrintParties(List<Combatant> friendly, List<Combatant> hostile)
        {
            ShowParty(friendly, ConsoleSettings.WindowSide, 1);
            ShowParty(hostile, ConsoleSettings.WindowSide + ConsoleSettings.RightColumn, 1);
        }

        public static void DeclareAttack(Combatant attacker, Combatant target)
        {
            Console.Write("\n" + FormLine(ConsoleSettings.WindowSide));
            ShowCombatantShort(attacker);
            Console.Write(" is attacking ");
            ShowCombatantShort(target);
            Console.WriteLine();
        }
        public static void ShowActionMenu()
        {
            Console.WriteLine(FormLine(ConsoleSettings.WindowSide) + "  [A]ttack  [S]kill");
        }
        public static void ShowBattleMenu()
        {
            Console.ForegroundColor = ConsoleSettings.Message;
            Console.WriteLine(FormLine(ConsoleSettings.WindowSide) + "Press any key to continue...");
            Console.ForegroundColor = ConsoleSettings.Default;
        }
        public static void ClearScreen(List<Combatant> friendly, List<Combatant> hostile)
        {
            Console.Clear();
            PrintParties(friendly, hostile);
            Console.SetCursorPosition(0, Math.Max(friendly.Count, hostile.Count) + 4);
        }

        public static void NormalAttack(Combatant attacker, Combatant target)
        {
            Console.Write("\n" + FormLine(ConsoleSettings.WindowSide));
            ShowCombatantType(attacker);
            Console.Write($" used {attacker.Weapon} on ");
            ShowCombatantType(target);
            Console.WriteLine();
        }
        public static void SkillAttack(Combatant attacker, Combatant target, Combatant? ally)
        {
            Console.Write($"{FormLine(ConsoleSettings.WindowSide)}Cast {attacker.Skill?.Name} -> ");
            switch (attacker.Skill)
            {
                case IDamage:
                    Console.ForegroundColor = ColorText(target);
                    ShowCombatantType(target);
                    break;
                case ITeam:
                    Console.ForegroundColor = ColorText(ally!);
                    ShowCombatantType(ally!);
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
            Console.Write(FormLine(ConsoleSettings.WindowSide) + "Damage rolled: ");
            Console.ForegroundColor = ConsoleSettings.Damage;
            Console.WriteLine($"-{damage}");
            Console.ForegroundColor = ConsoleSettings.Default;
        }
        public static void ShowHeal(int heal)
        {
            Console.Write(FormLine(ConsoleSettings.WindowSide) + "Health restored: ");
            Console.ForegroundColor = ConsoleSettings.Heal;
            Console.WriteLine($"+{heal}");
            Console.ForegroundColor = ConsoleSettings.Default;
        }
    }
}