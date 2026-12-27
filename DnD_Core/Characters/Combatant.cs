namespace DnD_Combat.Core
{
    public abstract class Combatant
    {
        public string Type { get; }
        public int MaxHp { get; }
        public int CurrentHp { get; private set; }
    }
}

//class Warrior
//{
//    int HP;
//    int maxHP;
//    int(*roll)();
//    int bonus;
//    String type;

//protected:
//	//List<Skill*> skills;
//	Skill* skill;
//bool skillUsed = false;

//public:
//	Warrior(int HP, int(*roll)(), int bonus, Skill * skill = nullptr, String type = "")

//    {
//    this->HP = maxHP = HP;
//    this->roll = roll;
//    this->bonus = bonus;
//    this->skill = skill;
//    this->type = type;
//}
//Warrior(int lvl, int baseHP, int increase, int(*roll)(), int bonus, Skill * skill = nullptr, String type = "")

//    {
//    this->HP = maxHP = baseHP + (increase * (lvl - 1));
//    this->roll = roll;
//    this->bonus = bonus;
//    this->skill = skill;
//    this->type = type;
//}

//virtual ~Warrior()

//    {
//    if (skill)
//    {
//        delete skill;
//    }
//}

//int getHP()        const { return HP; }
//	int getMaxHP()     const { return maxHP; }
//	int getDamage()    const { return roll() + bonus; }
//	String getType()   const { return type; }
//	Skill* getSkill()  const { return skill; }
//	bool isSkillUsed() const { return skillUsed; }

//	void setHP(int h)
//{
//    assert(h >= 0 && h <= maxHP);
//    HP = h;
//}

//void useSkill() { skillUsed = true; }
//void resetSkill() { skillUsed = false; }

//virtual void attack(Warrior* w, Array<Light*>* party = nullptr) = 0;
//virtual int getLevel() const { return 0; }

//	friend ostream& operator<<(ostream& out, const Warrior* w);
//virtual ostream &print(ostream & out) const
//	{
//		out << " HP: " << setw(2) << right << setfill(' ') << HP << endl;
//return out;
//	}
//};

//ostream & operator <<(ostream& out, const Warrior* w)
//{
//	out << setw(10) << left << setfill('.');
//    return w->print(out);
//}