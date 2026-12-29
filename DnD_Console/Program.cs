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
            //Console.SetWindowSize(30, 15);
            //Console.SetBufferSize(30, 15);
            Console.Clear();
            //Random rnd = new();

            //Console.WriteLine(Dice.Roll(20));

            Combatant fighter = new Fighter(1, new SecondWind());
            Combatant orc = new Orc();

            List<Combatant> heroes   = [ new Fighter(2), fighter ];
            List<Combatant> monsters = [ new Orc(), orc ];

            ConsoleRenderer.PrintParties(heroes, monsters);
            ConsoleRenderer.DeclareAttack(fighter, orc);
            ConsoleRenderer.ShowActionMenu();
            ConsoleKeyInfo key = Console.ReadKey(true);
            switch (key.Key)
            {
                case ConsoleKey.A:
                    ConsoleRenderer.NormalAttack(fighter, orc);
                    ConsoleRenderer.ShowDamage(fighter.Attack(orc));
                    break;
                case ConsoleKey.S:
                    if (fighter.Skill != null)
                    {
                        ConsoleRenderer.SkillAttack(fighter, orc);
                        switch (fighter.Skill)
                        {
                            case IDamage:
                                ConsoleRenderer.ShowDamage(fighter.Skill.Execute(orc));
                                break;
                            case IHeal:
                                ConsoleRenderer.ShowHeal(fighter.Skill.Execute(fighter));
                                break;
                            default:
                                break;
                        }
                    }
                    break;
                default:
                    throw new Exception();
            }
            ConsoleRenderer.PrintParties(heroes, monsters);

            //ConsoleRenderer.ShowCombatant(fighter);
            //ConsoleRenderer.ShowCombatant(orc);
            //ConsoleRenderer.ShowActionMenu();

            //ConsoleKey key = Console.ReadKey(true).Key;

            //if (key == ConsoleKey.A)
            //{
            //    int damage = fighter.Attack(orc);
            //    ConsoleRenderer.ShowAttack(damage);
            //    ConsoleRenderer.ShowCombatant(orc);
            //}
            //else if (key == ConsoleKey.S && fighter.Skill != null)
            //{
            //    int heal = fighter.Skill.Execute(fighter);
            //    Console.WriteLine(heal);
            //}

            Console.SetCursorPosition(0, 20);
        }
    }
}