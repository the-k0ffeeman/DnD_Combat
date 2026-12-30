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
        int Execute(Combatant user, Combatant? target = null, Combatant? ally = null);
    }

    public interface IHeal;
    public interface IDamage;

    public class SecondWind : ISkill, IHeal
    {
        public string Name { get; } = "Second Wind";

        public virtual int Execute(Combatant user, Combatant? target = null, Combatant? ally = null)
        {
            if (user.IsSkillUsed)
                throw new Exception("The skill was used. Skip.");
            user.UseSkill();

            int oldHp = user.CurrentHp, newHp = oldHp + Dice.Roll(10) + user.Level;

            if (newHp > user.MaxHp) 
                newHp = user.MaxHp;
            user.SetHp(newHp);

            return newHp - oldHp;
        }
    }
}

//class SecondWind : public Skill
//{
//public:
//	virtual void execute(Warrior* me, Warrior* w, Warrior* you) override;
//};//void SecondWind::execute(Warrior* me, Warrior* w, Warrior* you)
//{
//    cout << "Cast Second Wind -> "; SetColor(Green, Black);
//    cout << me->getType() << " (HP: " << me->getHP() << ")\n"; SetColor(White, Black);

//    int oldHP = me->getHP(), newHP = oldHP + d10() + me->getLevel();
//    if (newHP > me->getMaxHP()) { newHP = me->getMaxHP(); }
//    ;
//    me->setHP(newHP);

//    cout << "Health restored: "; SetColor(LightGreen, Black);
//    cout << "+" << newHP - oldHP << endl; SetColor(White, Black);
//}
//class CureWounds : public Skill
//{
//public:
//	virtual void execute(Warrior* me, Warrior* w, Warrior* you) override;
//};
//class MagicMissile : public Skill
//{
//public:
//	virtual void execute(Warrior* me, Warrior* w, Warrior* you) override;
//};
//class AggressiveCharge : public Skill
//{
//public:
//	virtual void execute(Warrior* me, Warrior* w, Warrior* you) override;
//};
//class BoneVolley : public Skill
//{
//public:
//	virtual void execute(Warrior* me, Warrior* w, Warrior* you) override;
//};
//class UndeadFortitude : public Skill
//{
//public:
//	virtual void execute(Warrior* me, Warrior* w, Warrior* you) override;
//};

//void CureWounds::execute(Warrior * me, Warrior * w, Warrior * you)
//{
//    cout << "Cast Cure Wounds -> "; SetColor(Green, Black);
//    cout << you->getType() << " (HP: " << you->getHP() << ")\n"; SetColor(White, Black);

//    int oldHP = you->getHP(), newHP = oldHP + d8() + me->getLevel();
//    if (newHP > you->getMaxHP()) { newHP = you->getMaxHP(); }
//    ;
//    you->setHP(newHP);

//    cout << "Health restored: "; SetColor(LightGreen, Black);
//    cout << "+" << newHP - oldHP << endl; SetColor(White, Black);
//}
//void MagicMissile::execute(Warrior * me, Warrior * w, Warrior * you)
//{
//    cout << "Cast Magic Missile -> "; SetColor(LightBlue, Black);
//    cout << w->getType() << " (HP: " << w->getHP() << ")\n"; SetColor(White, Black);

//    int DMG = d4() + d4() + d4() + 3, hit = w->getHP() - DMG;
//    (hit <= 0) ? w->setHP(0) : w->setHP(hit);

//    cout << "Damage rolled: "; SetColor(LightRed, Black);
//    cout << "-" << DMG << endl; SetColor(White, Black);
//}
//void AggressiveCharge::execute(Warrior * me, Warrior * w, Warrior * you)
//{
//    cout << "Aggressive Charge Called -> "; SetColor(Green, Black);
//    cout << w->getType() << " (HP: " << w->getHP() << ")\n"; SetColor(White, Black);

//    int DMG = d6(), hit = w->getHP() - DMG;
//    (hit <= 0) ? w->setHP(0) : w->setHP(hit);

//    cout << "Damage rolled: "; SetColor(LightRed, Black);
//    cout << "-" << DMG << endl; SetColor(White, Black);
//}
//void BoneVolley::execute(Warrior * me, Warrior * w, Warrior * you)
//{
//    cout << "Bone Volley Called -> "; SetColor(Green, Black);
//    cout << w->getType() << " (HP: " << w->getHP() << ")\n"; SetColor(White, Black);

//    int DMG = d6() + d6(), hit = w->getHP() - DMG;
//    (hit <= 0) ? w->setHP(0) : w->setHP(hit);

//    cout << "Damage rolled: "; SetColor(LightRed, Black);
//    cout << "-" << DMG << endl; SetColor(White, Black);
//}
//void UndeadFortitude::execute(Warrior * me, Warrior * w, Warrior * you)
//{
//    cout << "Undead Fortitude Called!\n";
//    (d20() >= me->getHP() + 5) ? me->setHP(1) : me->setHP(0);
//}