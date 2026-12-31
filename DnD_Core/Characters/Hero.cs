namespace DnD_Combat.Core
{
    public abstract class Hero(int level, int baseHp, int increase, int roll, int damageModifier, ISkill? skill, string type, string weapon) :
        Combatant(level, baseHp, increase, roll, damageModifier, skill, type, weapon);

    public class Fighter(int level, ISkill? skill = null,
                         int baseHp = 12,
                         int increase = 8,
                         int roll = 8,
                         int damageModifier = 3,
                         string type = "Fighter",
                         string weapon = "Longsword") :
                         Hero(level, baseHp, increase, roll, damageModifier, skill, type, weapon);

    public class  Ranger(int level, ISkill? skill = null,
                         int baseHp = 12,
                         int increase = 8,
                         int roll = 8,
                         int damageModifier = 3,
                         string type = "Ranger",
                         string weapon = "Longbow") :
                         Hero(level, baseHp, increase, roll, damageModifier, skill, type, weapon);

    public class  Wizard(int level, ISkill? skill = null,
                         int baseHp = 8,
                         int increase = 6,
                         int roll = 10,
                         int damageModifier = 0,
                         string type = "Wizard",
                         string weapon = "Fire Bolt") :
                         Hero(level, baseHp, increase, roll, damageModifier, skill, type, weapon);
}