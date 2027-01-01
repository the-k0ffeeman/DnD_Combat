namespace DnD_Combat.Core
{
    public class Game(int friendlyPartySize, int hostilePartySize)
    {
        public readonly List<Combatant> friendly = new(friendlyPartySize);
        public readonly List<Combatant> hostile = new(hostilePartySize);
        public bool IsFinished { set; get; }

        public void Start()
        {
            for (int i = 0; i < friendlyPartySize; i++)
            {
                friendly.Add(new Fighter(1, new SecondWind()));
            }

            for (int i = 0; i < hostilePartySize; i++)
            {
                hostile.Add(new Orc(new AggressiveCharge()));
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