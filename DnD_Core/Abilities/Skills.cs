using System.ComponentModel;

namespace DnD_Combat.Core
{
    public interface ISkill
    {
        public string Name { get; }

        /// <summary>
        /// Applies the effect of this skill.
        /// </summary>
        /// <param name="user">The combatant using the skill.</param>
        /// <param name="target">The enemy targeted by the skill, if applicable.</param>
        /// <param name="ally">The ally receiving support, if applicable.</param>
        int Execute(Combatant user, Combatant? combatant = null);
    }

    public interface IHeal;
    public interface IDamage;

    public class SecondWind : ISkill, IHeal
    {
        public string Name { get; } = "Second Wind";

        public virtual int Execute(Combatant user, Combatant? combatant = null)
        {
            if (user.IsSkillUsed)
                throw new InvalidOperationException("The skill was used. Skip.");
            user.UseSkill();

            int oldHp = user.CurrentHp, newHp = oldHp + Dice.Roll(10) + user.Level;

            if (newHp > user.MaxHp) 
                newHp = user.MaxHp;
            user.SetHp(newHp);

            return newHp - oldHp;
        }
    }

    public class AggressiveCharge : ISkill, IDamage
    {
        public string Name { get; } = "Aggressive Charge";

        public virtual int Execute(Combatant user, Combatant? combatant = null)
        {
            if (user.IsSkillUsed)
                throw new InvalidOperationException("The skill was used before. Skip.");
            user.UseSkill();

            int damage = Dice.Roll(6), hit = combatant!.CurrentHp - damage;

            combatant.SetHp((hit <= 0) ? 0 : hit);
            if (combatant.CurrentHp == 0)
                combatant.SetUnconcious();

            return damage;
        }
    };

    public class CureWounds : ISkill, IHeal
    {
        public string Name { get; } = "Cure Wounds";

        public virtual int Execute(Combatant user, Combatant? combatant = null)
        {
            if (user.IsSkillUsed)
                throw new InvalidOperationException("The skill was used. Skip.");
            user.UseSkill();

            int oldHp = combatant!.CurrentHp, newHp = oldHp + Dice.Roll(8) + user.Level;

            if (newHp > combatant.MaxHp)
                newHp = combatant.MaxHp;
            combatant.SetHp(newHp);

            return newHp - oldHp;
        }
    }

    public class MagicMissile : ISkill, IDamage
    {
        public string Name { get; } = "Magic Missile";

        public virtual int Execute(Combatant user, Combatant? combatant = null)
        {
            if (user.IsSkillUsed)
                throw new InvalidOperationException("The skill was used before. Skip.");
            user.UseSkill();

            int damage = Dice.Roll(4) + Dice.Roll(4) + Dice.Roll(4) + 3, hit = combatant!.CurrentHp - damage;

            combatant.SetHp((hit <= 0) ? 0 : hit);
            if (combatant.CurrentHp == 0)
                combatant.SetUnconcious();

            return damage;
        }
    };

    public class BoneVolley : ISkill, IDamage
    {
        public string Name { get; } = "Bone Volley";

        public virtual int Execute(Combatant user, Combatant? combatant = null)
        {
            if (user.IsSkillUsed)
                throw new InvalidOperationException("The skill was used before. Skip.");
            user.UseSkill();

            int damage = Dice.Roll(6) + Dice.Roll(6), hit = combatant!.CurrentHp - damage;

            combatant.SetHp((hit <= 0) ? 0 : hit);
            if (combatant.CurrentHp == 0)
                combatant.SetUnconcious();

            return damage;
        }
    };

    public class UndeadFortitude : ISkill, IHeal
    {
        public string Name { get; } = "Undead Fortitude";

        public virtual int Execute(Combatant user, Combatant? combatant = null)
        {
            if (user.IsSkillUsed)
                throw new InvalidOperationException("The skill was used. Skip.");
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