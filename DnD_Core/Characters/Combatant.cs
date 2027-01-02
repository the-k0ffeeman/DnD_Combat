using static DnD_Combat.Core.CombatEncounter;

namespace DnD_Combat.Core
{
    /// <summary>
    /// Represents a combatant and its shared combat characteristics.
    /// </summary>
    /// <param name="level">The combatant's level.</param>
    /// <param name="baseHp">The maximum HP at level 1.</param>
    /// <param name="increase">The HP gained per level after level 1.</param>
    /// <param name="roll">The number of sides on the damage die.</param>
    /// <param name="damageModifier">The fixed value added to the damage roll.</param>
    /// <param name="skill">The combatant's skill, if any.</param>
    /// <param name="type">The combatant's type, such as Fighter or Orc.</param>
    public abstract class Combatant(int level, int baseHp, int increase, int roll, int damageModifier, ISkill? skill, string type, string? weapon, CombatantStatus status = CombatantStatus.Active)
    {
        public          string Type { get; } = type;
        public CombatantStatus Status { get; private set; } = status;
        public             int MaxHp { get; } = baseHp + (increase * (level - 1));
        public             int CurrentHp { get; private set; } = baseHp + (increase * (level - 1));
        public             int DiceRoll { get; } = roll;
        public             int Level { get; private set; } = level;
        readonly           int damageModifier = damageModifier;
        public         string? Weapon { get; } = weapon;
        public         ISkill? Skill { get; } = skill;
        bool skillUsed = false;

        /// <summary>
        /// Sets the current HP within the valid range.
        /// </summary>
        /// <param name="newHp">The new HP, from 0 to MaxHp inclusive.</param>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Thrown when newHp is outside the valid range.
        /// </exception>
        public void SetHp(int newHp)
        {
            if (newHp < 0 || newHp > MaxHp)
                throw new ArgumentOutOfRangeException(nameof(newHp), "Invalid HP value.");

            CurrentHp = newHp;
        }

        public void SetUnconscious() { Status = CombatantStatus.Unconscious; }
        public void         Revive() { Status = CombatantStatus.Active; }
        public void        SetDead() { Status = CombatantStatus.Dead; }

        /// <summary>
        /// Rolls the combatant's damage dice and adds the damage modifier.
        /// </summary>
        /// <returns>The calculated damage amount.</returns>
        public int GetDamage() => Dice.Roll(DiceRoll) + damageModifier;

        public bool IsSkillUsed => skillUsed;
        public void UseSkill()   { skillUsed = true; }
        public void ResetSkill() { skillUsed = false; }

        public virtual int Attack(Combatant opponent)
        {
            int damage = GetDamage();
            opponent.SetHp(Math.Max(0, opponent.CurrentHp - damage));

            if (opponent.CurrentHp == 0)
                opponent.SetUnconscious();

            return damage;
        }
    }
}