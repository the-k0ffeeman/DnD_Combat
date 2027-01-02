namespace DnD_Combat.Core
{
	public class CombatEncounter
    {
        public enum CombatantStatus
        {
            Active, Unconscious, Dead
        }
        public enum CombatAction
        {
            NotChosen, Attack, Skill
        }

        static List<Combatant>? friendly;
        static List<Combatant>? hostile;
        static List<Combatant>? fallen;
        static List<Combatant>? turns;

        static public bool IsFinished { get; private set; }

        static void ResetSkills()
        {
            foreach (Combatant combatant in friendly!)
            {
                combatant.ResetSkill();
            }
            foreach (Combatant combatant in hostile!)
            {
                combatant.ResetSkill();
            }
        }

        static bool FinishEncounter(Combatant combatant)
        {
            if (combatant.CurrentHp == 0)
            {
                if (combatant.Skill is IRevive && !combatant.IsSkillUsed)
                {
                    if (combatant.Skill.Execute(combatant) == 1)
                    {
                        return false;
                    }
                    else
                    {
                        if (hostile!.Count > 1)
                            hostile.Remove(combatant);
                        fallen!.Clear();
                        ResetSkills();
                        return true;
                    }
                }

                fallen!.Add(combatant);
                if (combatant is Monster)
                {
                    if (hostile!.Count > 1)
                        hostile.Remove(combatant);
                    fallen.Clear();
                    ResetSkills();
                    return true;
                }
                else
                {
                    if (friendly!.Count > 1)
                    {
                        friendly.Remove(combatant);
                        return false;
                    }
                    fallen.Clear();
                    ResetSkills();
                    return true;
                }
            }
            return false;
        }

        static Combatant? FindInjured(List<Combatant> party)
        {
            List<Combatant> injured = [];
            foreach (Combatant combatant in party)
            {
                if (combatant.CurrentHp < combatant.MaxHp && combatant.Status == CombatantStatus.Active)
                {
                    injured.Add(combatant);
                }
            }

            return (injured.Count > 0) ? injured[Dice.Roll(injured.Count) - 1] : null;
        }

        static void Shuffle<T>(List<T> list)
        {
            for (int i = list.Count - 1; i > 0; i--)
            {
                int j = Random.Shared.Next(i + 1);

                (list[i], list[j]) = (list[j], list[i]);
            }
        }
        public static (Combatant opponent, List<Combatant> turns) StartEncounter(List<Combatant> friendly, List<Combatant> hostile)
		{
            CombatEncounter.friendly = friendly;
            CombatEncounter.hostile = hostile;
            fallen = [];

            IsFinished = false;
            turns = new (friendly.Count + 1);
            Combatant opponent = hostile[Dice.Roll(hostile.Count) - 1];

            turns.Add(opponent);
            for (int i = 0; i < friendly.Count; i++)
                turns.Add(friendly[i]);
            
            Shuffle(turns);

            return (opponent, turns);
		}

        public static (int points, CombatAction action, Combatant? fallen, Combatant? healed) SingleRun(Combatant attacker, Combatant target, CombatAction action)
		{
            if (action == CombatAction.NotChosen)
            {
                action = Dice.Roll(4) switch
                {
                    1 => CombatAction.Attack,
                    2 => CombatAction.Skill,
                    3 => CombatAction.Attack,
                    4 => CombatAction.Skill,
                    _ => throw new InvalidOperationException()
                };
            }

            int points; Combatant? ally = null;
            switch (action)
            {
                case CombatAction.Attack:
                    points = attacker.Attack(target);
                    break;
                case CombatAction.Skill:
                    if (attacker.Skill != null)
                    {
                        if (attacker.Skill is ITeam)
                        {
                            ally = ((attacker is Hero) ? FindInjured(friendly!) : FindInjured(hostile!)) ?? throw new InvalidOperationException("No allies need healing.");
                            points = attacker.Skill.Execute(attacker, ally);
                            break;
                        }
                        points = attacker.Skill switch
                        {
                            IDamage => attacker.Skill.Execute(attacker, target),
                            IHeal => attacker.Skill.Execute(attacker),
                            IRevive => throw new InvalidOperationException("Revival cannot be used as a normal action."),
                            _ => throw new InvalidOperationException("Skill has no identifier."),
                        };
                    }
                    else
                    {
                        throw new InvalidOperationException("Attacker has no skill.");
                    }
                    break;
                default: throw new InvalidOperationException("Couldn't use a skill.");
            }

            IsFinished = FinishEncounter(target);
            
            return (points, action, (target.CurrentHp == 0) ? target : null, ally);
        }
    }
}