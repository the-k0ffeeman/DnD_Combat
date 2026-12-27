namespace DnD_Combat.Core
{
    public class Hero : Combatant
    {
    }

    public class Fighter : Hero
    {

    }
}

//class Light : public Warrior
//{
//protected:
//	int level = 1;

//public:
//	Light(int lvl, int baseHP, int increase, int(*roll)(), int bonus, Skill * skill, String type) : Warrior(lvl, baseHP, increase, roll, bonus, skill, type) { level = lvl; }

//virtual int getLevel() const final override { return level; }

//	virtual ostream &print(ostream & out) const override
//	{
//		out << "LVL " << level << ".";
//return Warrior::print(out);
//	}
//};
//class Fighter : public Light
//{
//    const static int baseHP = 12;
//    const static int increase = 8;
//    const static int bonus = 3;

//public:
//	Fighter(int lvl, Skill * skill = nullptr, String type = "Fighter") : Light(lvl, baseHP, increase, d8, bonus, skill, type) { }

//virtual void attack(Warrior* w, Array<Light*>* party) override

//    {
//    SetColor(Green, Black); cout << "Fighter (HP: " << this->getHP() << ")"; SetColor(White, Black);
//    cout << " is attacking "; SetColor(LightBlue, Black);
//    cout << w->getType() << " (HP: " << w->getHP() << ")"; SetColor(White, Black);
//    cout << " with a Longsword!\n";

//    cout << "[A]ttack   [S]kill\n"; bool action = false;

//		while (!action)

//        {
//        int key = _getch();
//        if (key == 'a' || key == 'A')
//        {
//            int DMG = getDamage(), hit = w->getHP() - DMG;
//            (hit <= 0) ? w->setHP(0) : w->setHP(hit);

//            cout << "Damage rolled: "; SetColor(LightRed, Black);
//            cout << "-" << DMG << endl; SetColor(White, Black);
//            action = true;
//        }
//        else if (key == 's' || key == 'S')
//        {
//            if (skill && skillUsed == false)
//            {
//                if (getHP() < getMaxHP())
//                {
//                    skill->execute(this, w);
//                    action = true;
//                    useSkill();
//                }
//                else
//                {
//                    cout << "Fighter is at full health.\n";
//                }
//            }
//            else
//            {
//                cout << "No skill availiable\n";
//            }
//        }
//    }
//}

//virtual ostream &print(ostream & out) const override
//	{
//		out << "Fighter";
//return Light::print(out);
//	}
//};
//class Ranger : public Light
//{
//	const static int baseHP = 12;
//const static int increase = 8;
//const static int bonus = 3;

//public:
//	Ranger(int lvl, Skill * skill = nullptr, String type = "Ranger") : Light(lvl, baseHP, increase, d8, bonus, skill, type) { }

//virtual void attack(Warrior* w, Array<Light*>* party) override

//    {
//    SetColor(Green, Black); cout << "Ranger (HP: " << this->getHP() << ")"; SetColor(White, Black);
//    cout << " is attacking "; SetColor(LightBlue, Black);
//    cout << w->getType() << " (HP: " << w->getHP() << ")"; SetColor(White, Black);
//    cout << " with a Longbow!\n";

//    cout << "[A]ttack   [S]kill\n"; bool action = false;

//		while (!action)

//        {
//        int key = _getch();
//        if (key == 'a' || key == 'A')
//        {
//            int DMG = getDamage(), hit = w->getHP() - DMG;
//            (hit <= 0) ? w->setHP(0) : w->setHP(hit);

//            cout << "Damage rolled: "; SetColor(LightRed, Black);
//            cout << "-" << DMG << endl; SetColor(White, Black);
//            action = true;
//        }
//        else if (key == 's' || key == 'S')
//        {
//            if (skill && skillUsed == false)
//            {
//                Array<Light*> injured;

//                for (int i = 0; i < party->getSize(); ++i)
//                {
//                    Light* member = (*party)[i];

//                    if (member->getHP() > 0 && member->getHP() < member->getMaxHP())
//                    {
//                        injured.add(member);
//                    }
//                }

//                if (injured.getSize() == 0)
//                {
//                    cout << "No living allies need healing.\n";
//                }
//                else
//                {
//                    Light* you = injured[rand() % injured.getSize()];
//                    skill->execute(this, w, you);
//                    useSkill();
//                    action = true;
//                }
//            }
//            else
//            {
//                cout << "No skill availiable\n";
//            }
//        }
//    }
//}

//virtual ostream &print(ostream & out) const override
//	{
//		out << "Ranger";
//return Light::print(out);
//	}
//};
//class Wizard : public Light
//{
//	const static int baseHP = 8;
//const static int increase = 6;
//const static int bonus = 0;

//public:
//	Wizard(int lvl, Skill * skill = nullptr, String type = "Wizard") : Light(lvl, baseHP, increase, d10, bonus, skill, type) { }

//virtual void attack(Warrior* w, Array<Light*>* party) override

//    {
//    SetColor(Green, Black); cout << "Wizard (HP: " << this->getHP() << ")"; SetColor(White, Black);
//    cout << " is attacking "; SetColor(LightBlue, Black);
//    cout << w->getType() << " (HP: " << w->getHP() << ")"; SetColor(White, Black);
//    cout << " with a Fire Bolt!\n";

//    cout << "[A]ttack   [S]kill\n"; bool action = false;

//		while (!action)

//        {
//        int key = _getch();
//        if (key == 'a' || key == 'A')
//        {
//            int DMG = getDamage(), hit = w->getHP() - DMG;
//            (hit <= 0) ? w->setHP(0) : w->setHP(hit);

//            cout << "Damage rolled: "; SetColor(LightRed, Black);
//            cout << "-" << DMG << endl; SetColor(White, Black);
//            action = true;
//        }
//        else if (key == 's' || key == 'S')
//        {
//            if (skill && skillUsed == false)
//            {
//                skill->execute(this, w);
//                action = true;
//                useSkill();
//            }
//            else
//            {
//                cout << "No skill availiable\n";
//            }
//        }
//    }
//}

//virtual ostream &print(ostream & out) const override
//	{
//		out << "Wizard";
//return Light::print(out);
//	}
//};
