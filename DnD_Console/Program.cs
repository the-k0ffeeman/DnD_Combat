using DnD_Combat.Core;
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

            Game game = new (5, 2);
            game.Start();

            ConsoleRenderer.PrintParties(game.friendly, game.hostile);
            while (game.IsFinished == false)
            {
                (Combatant opponent, List<Combatant> turns) = CombatEncounter.StartEncounter(game.friendly, game.hostile);
                ConsoleRenderer.ShowNewEncounter(opponent, turns);

                int i = 0; Combatant? loser = null;
                while (CombatEncounter.IsFinished == false)
                {
                    Combatant attacker = turns[i];
                    if (attacker.Status != CombatEncounter.CombatantStatus.Active)
                    {
                        ConsoleRenderer.WriteMessage("Skipping turn of a fallen warrior.");
                        i = (i + 1) % turns.Count;
                        continue;
                    }
                    Combatant target = (turns[i] is Hero) ? opponent : game.friendly[Dice.Roll(game.friendly.Count) - 1];
                    
                    ConsoleRenderer.DeclareAttack(attacker, target);
                    CombatEncounter.CombatAction action = CombatEncounter.CombatAction.NotChosen;

                    int result; CombatEncounter.CombatAction move; Combatant? fallen, healed;
                    while (true)
                    {
                        if (attacker is Hero)
                        {
                            ConsoleRenderer.ShowActionMenu();
                            do
                            {
                                ConsoleKeyInfo key = Console.ReadKey(true);

                                action = key.Key switch
                                {
                                    ConsoleKey.A => CombatEncounter.CombatAction.Attack,
                                    ConsoleKey.S => CombatEncounter.CombatAction.Skill,
                                    _ => CombatEncounter.CombatAction.NotChosen
                                };

                                if (action == CombatEncounter.CombatAction.NotChosen)
                                {
                                    ConsoleRenderer.WriteMessage("Wrong key pressed. Try again.");
                                }
                            } while (action == CombatEncounter.CombatAction.NotChosen);
                        }

                        try
                        {
                            (result, move, fallen, healed) = CombatEncounter.SingleRun(attacker, target, action);
                            break;
                        }
                        catch (InvalidOperationException ex)
                        {
                            ConsoleRenderer.WriteMessage(ex.Message);

                            if (attacker is not Hero)
                            {
                                (result, move, fallen, healed) = CombatEncounter.SingleRun(attacker, target, CombatEncounter.CombatAction.Attack);
                                break;
                            }
                        }
                    }


                    switch (move)
                    {
                        case CombatEncounter.CombatAction.Attack:
                            ConsoleRenderer.NormalAttack(attacker, target);
                            ConsoleRenderer.ShowDamage(result);
                            break;
                        case CombatEncounter.CombatAction.Skill:
                            if (attacker.Skill != null)
                            {
                                ConsoleRenderer.SkillAttack(attacker, target, healed);
                                switch (attacker.Skill)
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
                            break;
                    }
                    if (fallen != null)
                    {
                        ConsoleRenderer.ShowFallen(fallen);
                    }

                    (int left, int top) = Console.GetCursorPosition();
                    ConsoleRenderer.PrintParties(game.friendly, game.hostile);
                    i = (i + 1) % turns.Count;
                    Console.SetCursorPosition(left, top);

                    if (CombatEncounter.IsFinished == true)
                    {
                        loser = fallen;
                    }
                }
                Console.WriteLine();
                ConsoleRenderer.ShowEvent("ENDED", loser);

                List<Combatant>? winners = game.FinishGame();
                if (winners != null)
                {
                    switch (winners[0])
                    {
                        case Hero:
                            ConsoleRenderer.ShowEvent("Win");
                            break;
                        case Monster:
                            ConsoleRenderer.ShowEvent("Lose");
                            break;
                        default:
                            throw new Exception("Unknown type.");
                    }
                }
                else
                {
                    ConsoleRenderer.ShowBattleMenu();
                    Console.ReadKey(true);
                    ConsoleRenderer.ClearScreen(game.friendly, game.hostile);
                }
            }

            Console.SetCursorPosition(0, 55);
        }
    }
}