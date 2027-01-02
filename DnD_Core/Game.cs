namespace DnD_Combat.Core
{
    public class Game(int friendlyPartySize, int hostilePartySize)
    {
        public readonly List<Combatant> friendly = new(friendlyPartySize);
        public readonly List<Combatant> hostile = new(hostilePartySize);
        public bool IsFinished { get; private set; }

        public void Start()
        {
            IsFinished = false;
            for (int i = 0; i < friendlyPartySize; i++)
            {
                switch (Dice.Roll(3))
                {
                    case 1:
                        friendly.Add(new Fighter(1, new SecondWind()));
                        break;
                    case 2:
                        friendly.Add(new Ranger(1, new CureWounds()));
                        break;
                    case 3:
                        friendly.Add(new Wizard(1, new MagicMissile()));
                        break;
                    default:
                        break;
                }
            }

            for (int i = 0; i < hostilePartySize; i++)
            {
                switch (Dice.Roll(3))
                {
                    case 1:
                        hostile.Add(new Orc(new AggressiveCharge()));
                        break;
                    case 2:
                        hostile.Add(new Skeleton(new BoneVolley()));
                        break;
                    case 3:
                        hostile.Add(new Zombie(new UndeadFortitude()));
                        break;
                    default:
                        break;
                }
            }
        }

        public List<Combatant>? FinishGame()
        {
            if (hostile.Count == 1 && hostile[0].CurrentHp == 0)
            {
                IsFinished = true;
                return friendly;
            }
            else if (friendly.Count == 1 && friendly[0].CurrentHp == 0)
            {
                IsFinished = true;
                return hostile;
            }
            return null;
        }
    }
}