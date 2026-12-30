using DnD_Combat.Core;
using System.ComponentModel;
using System.Text;

namespace DnD_Combat.ConsoleApp
{
    internal class Program
    {
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;
            Console.Title = "D&D Combat";
            Console.BackgroundColor = ConsoleSettings.Background;
            Console.ForegroundColor = ConsoleSettings.Default;
            Console.CursorVisible = false;
            Console.SetWindowSize(ConsoleSettings.WindowSize, 63);
            Console.SetBufferSize(ConsoleSettings.WindowSize, 63);
            Console.Clear();

            Game game = new (2, 1);
            game.Start();

            ConsoleRenderer.PrintParties(game.friendly, game.hostile);
            (Combatant target, int[] turns) = CombatEncounter.StartEncounter(game.friendly, game.hostile);
            ConsoleRenderer.ShowNewEncounter(game.friendly, target, turns);
            ConsoleRenderer.DeclareAttack(game.friendly[turns[0]], target);
            ConsoleRenderer.ShowActionMenu();
            Combatant fighter = game.friendly[turns[0]];
            ConsoleKeyInfo key = Console.ReadKey(true);
            CombatEncounter.CombatAction action = key.Key switch
            {
                ConsoleKey.A => CombatEncounter.CombatAction.Attack,
                ConsoleKey.S => CombatEncounter.CombatAction.Skill,
                _ => throw new ArgumentException("Wrong key pressed.")
            };
            int result = CombatEncounter.SingleRun(fighter, target, action);
            switch (action)
            {
                case CombatEncounter.CombatAction.Attack:
                    ConsoleRenderer.NormalAttack(fighter, target);
                    ConsoleRenderer.ShowDamage(result);
                    break;
                case CombatEncounter.CombatAction.Skill:
                    if (fighter.Skill != null)
                    {
                        ConsoleRenderer.SkillAttack(fighter, target);
                        switch (fighter.Skill)
                        {
                            case IDamage:
                                ConsoleRenderer.ShowDamage(result);
                                break;
                            case IHeal:
                                ConsoleRenderer.ShowHeal(result);
                                break;
                            default:
                                break;
                        }
                    }
                    break;
                default:
                    Console.WriteLine("Wrong key pressed. Try again.");
                    break;
            }
            ConsoleRenderer.PrintParties(game.friendly, game.hostile);

            Console.SetCursorPosition(0, 50);
        }
    }
}