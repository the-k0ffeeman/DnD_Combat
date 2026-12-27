namespace DnD_Combat.Core
{
    public class Monster : Combatant
    {

    }

    public class Orc : Monster
    {

    }
}


// class Dark : public Warrior
//{
//public:
//	Dark(int HP, int(*roll)(), int bonus, Skill * skill, String type) : Warrior(HP, roll, bonus, skill, type) { }

//virtual ostream &print(ostream & out) const override
//	{
//		out << "      ";
//return Warrior::print(out);
//	}
//};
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
