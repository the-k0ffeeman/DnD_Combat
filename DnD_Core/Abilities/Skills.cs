namespace DnD_Combat.Core
{
    public interface ISkill
    {
        public string Name { get; }

        /// <summary>
        /// Applies the effect of this skill.
        /// </summary>
        /// <param name="user">The combatant using the skill.</param>
        /// <param name="combatant">The enemy targeted by the skill or the ally receiving support, if applicable.</param>
        /// <exception cref="InvalidOperationException">
        /// Thrown when skill cannot be used.
        /// </exception>
        int Execute(Combatant user, Combatant? combatant = null);

        static void HitCheck(Combatant combatant, int hit)
        {
            combatant.SetHp((hit <= 0) ? 0 : hit);
            if (combatant.CurrentHp == 0)
                combatant.SetUnconscious();
        }

        static int HealthCheck(Combatant combatant, int newHp)
        {
            if (newHp > combatant.MaxHp)
                newHp = combatant.MaxHp;
            combatant.SetHp(newHp);
            return newHp;
        }
    }

    public interface IHeal;
    public interface IDamage;
    public interface ITeam;
    public interface IRevive;

    public class SecondWind : ISkill, IHeal
    {
        public string Name { get; } = "Second Wind";

        public virtual int Execute(Combatant user, Combatant? combatant = null)
        {
            if (user.IsSkillUsed)
                throw new InvalidOperationException("The skill was used before.");
            else if (user.CurrentHp == user.MaxHp)
                throw new InvalidOperationException("No healing needed.");
            user.UseSkill();

            int oldHp = user.CurrentHp, newHp = oldHp + Dice.Roll(10) + user.Level;

            newHp = ISkill.HealthCheck(user, newHp);

            return newHp - oldHp;
        }
    }

    public class CureWounds : ISkill, IHeal, ITeam
    {
        public string Name { get; } = "Cure Wounds";

        public virtual int Execute(Combatant user, Combatant? combatant = null)
        {
            if (user.IsSkillUsed)
                throw new InvalidOperationException("The skill was used before.");
            else if (combatant!.CurrentHp == combatant.MaxHp)
                throw new InvalidOperationException("No healing needed.");
            user.UseSkill();

            int oldHp = combatant.CurrentHp, newHp = oldHp + Dice.Roll(8) + user.Level;

            newHp = ISkill.HealthCheck(combatant, newHp);

            return newHp - oldHp;
        }
    }

    public class MagicMissile : ISkill, IDamage
    {
        public string Name { get; } = "Magic Missile";

        public virtual int Execute(Combatant user, Combatant? combatant = null)
        {
            if (user.IsSkillUsed)
                throw new InvalidOperationException("The skill was used before.");
            user.UseSkill();

            int damage = Dice.Roll(4) + Dice.Roll(4) + Dice.Roll(4) + 3, hit = combatant!.CurrentHp - damage;

            ISkill.HitCheck(combatant, hit);

            return damage;
        }
    };

    public class AggressiveCharge : ISkill, IDamage
    {
        public string Name { get; } = "Aggressive Charge";

        public virtual int Execute(Combatant user, Combatant? combatant = null)
        {
            if (user.IsSkillUsed)
                throw new InvalidOperationException("The skill was used before.");
            user.UseSkill();

            int damage = Dice.Roll(6), hit = combatant!.CurrentHp - damage;

            ISkill.HitCheck(combatant, hit);

            return damage;
        }
    };

    public class BoneVolley : ISkill, IDamage
    {
        public string Name { get; } = "Bone Volley";

        public virtual int Execute(Combatant user, Combatant? combatant = null)
        {
            if (user.IsSkillUsed)
                throw new InvalidOperationException("The skill was used before.");
            user.UseSkill();

            int damage = Dice.Roll(6) + Dice.Roll(6), hit = combatant!.CurrentHp - damage;

            ISkill.HitCheck(combatant, hit);

            return damage;
        }
    };

    public class UndeadFortitude : ISkill, IRevive
    {
        public string Name { get; } = "Undead Fortitude";

        public virtual int Execute(Combatant user, Combatant? combatant = null)
        {
            if (user.IsSkillUsed)
                throw new InvalidOperationException("The skill was used before.");
            user.UseSkill();

            if (Dice.Roll(20) >= 13)
            {
                user.Revive();
                user.SetHp(1);
                return 1;
            }
            else
            {
                return -1;
            }
        }
    };
}