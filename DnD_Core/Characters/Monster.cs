namespace DnD_Combat.Core
{
    public abstract class Monster(int baseHp, int roll, int damageModifier, ISkill? skill, string type) :
        Combatant(1, baseHp, 0, roll, damageModifier, skill, type, null);

    public class Orc(ISkill? skill = null, int baseHp = 15, int roll = 12, int damageModifier = 3, string type = "Orc") :
        Monster(baseHp, roll, damageModifier, skill, type)
    {
        public override int Attack(Combatant opponent, List<Combatant>? party = null)
        {
            int DMG = GetDamage(), hit = opponent.CurrentHp - DMG;
            opponent.SetHp((hit <= 0) ? 0 : hit);

            if (opponent.CurrentHp == 0)
                opponent.Deck();

            return DMG;
        }
    }
}

// class Orc : public Dark
//{
//    const static int HP = 15;
//    const static int bonus = 3;

//public:
//	Orc(Skill * skill = nullptr) : Dark(HP, d12, bonus, skill, "Orc") { }

//virtual void attack(Warrior* w, Array<Light*>* party) override

//    {
//    SetColor(LightBlue, Black); cout << "Orc (HP: " << this->getHP() << ")"; SetColor(White, Black);
//    cout << " is attacking "; SetColor(Green, Black);
//    cout << w->getType() << " (HP: " << w->getHP() << ")\n"; SetColor(White, Black);

//		int DMG = getDamage(), hit = w->getHP() - DMG;
//		(hit <= 0) ? w->setHP(0) : w->setHP(hit);

//    cout << "Damage rolled: "; SetColor(LightRed, Black);
//    cout << "-" << DMG << endl; SetColor(White, Black);

//		if (skill && d20() > 12 && skillUsed == false && w->getHP() > 0)

//        {
//        skill->execute(this, w);
//        useSkill();
//    }
//}

//virtual ostream &print(ostream & out) const override
//	{
//		out << "Orc";
//return Dark::print(out);
//	}
//};
//class Skeleton : public Dark
//{
//	const static int HP = 13;
//const static int bonus = 2;

//public:
//	Skeleton(Skill * skill = nullptr) : Dark(HP, d6, bonus, skill, "Skeleton") { }

//virtual void attack(Warrior* w, Array<Light*>* party) override

//    {
//    SetColor(LightBlue, Black); cout << "Skeleton (HP: " << this->getHP() << ")"; SetColor(White, Black);
//    cout << " is attacking "; SetColor(Green, Black);
//    cout << w->getType() << " (HP: " << w->getHP() << ")\n"; SetColor(White, Black);

//		int DMG = getDamage(), hit = w->getHP() - DMG;
//		(hit <= 0) ? w->setHP(0) : w->setHP(hit);

//    cout << "Damage rolled: "; SetColor(LightRed, Black);
//    cout << "-" << DMG << endl; SetColor(White, Black);

//		if (skill && d20() > 12 && skillUsed == false && w->getHP() > 0)

//        {
//        skill->execute(this, w);
//        useSkill();
//    }
//}

//virtual ostream &print(ostream & out) const override
//	{
//		out << "Skeleton";
//return Dark::print(out);
//	}
//};
//class Zombie : public Dark
//{
//	const static int HP = 22;
//const static int bonus = 1;

//public:
//	Zombie(Skill * skill = nullptr) : Dark(HP, d6, bonus, skill, "Zombie") { }

//virtual void attack(Warrior* w, Array<Light*>* party) override

//    {
//    SetColor(LightBlue, Black); cout << "Zombie (HP: " << this->getHP() << ")"; SetColor(White, Black);
//    cout << " is attacking "; SetColor(Green, Black);
//    cout << w->getType() << " (HP: " << w->getHP() << ")\n"; SetColor(White, Black);

//		int DMG = getDamage(), hit = w->getHP() - DMG;
//		(hit <= 0) ? w->setHP(0) : w->setHP(hit);

//    cout << "Damage rolled: "; SetColor(LightRed, Black);
//    cout << "-" << DMG << endl; SetColor(White, Black);
//}

//virtual ostream &print(ostream & out) const override
//	{
//		out << "Zombie";
//return Dark::print(out);
//	}
//};
