using System.Text;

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
    }
}