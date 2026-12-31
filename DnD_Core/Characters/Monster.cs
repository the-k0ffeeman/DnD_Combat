namespace DnD_Combat.Core
{
    public abstract class Monster(int baseHp, int roll, int damageModifier, ISkill? skill, string type) :
        Combatant(1, baseHp, 0, roll, damageModifier, skill, type, "normal attack");

    public class      Orc(ISkill? skill = null,
                          int baseHp = 15,
                          int roll = 12,
                          int damageModifier = 3,
                          string type = "Orc") :
                          Monster(baseHp, roll, damageModifier, skill, type);

    public class Skeleton(ISkill? skill = null,
                          int baseHp = 13,
                          int roll = 6,
                          int damageModifier = 2,
                          string type = "Skeleton") :
                          Monster(baseHp, roll, damageModifier, skill, type);

    public class   Zombie(ISkill? skill = null,
                          int baseHp = 22,
                          int roll = 6,
                          int damageModifier = 1,
                          string type = "Zombie") :
                          Monster(baseHp, roll, damageModifier, skill, type);
}