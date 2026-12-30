namespace DnD_Combat.Core
{
	public class CombatEncounter
    {
        public enum CombatAction
        {
            Attack, Skill
        }

        public bool IsFinished { get; private set; }

		public static (Combatant target, int[] turns) StartEncounter(List<Combatant> friendly, List<Combatant> hostile)
		{
            int[] turns = new int[friendly.Count + 1];

            for (int i = 0; i < turns.Length; i++)
            {
                turns[i] = i;
            }

            Random.Shared.Shuffle(turns);

            return (hostile[Dice.Roll(hostile.Count) - 1], turns);
		}

        public static int SingleRun(Combatant attacker, Combatant target, CombatAction action)
		{
            if (attacker is Hero)
            {
                switch (action)
                {
                    case CombatAction.Attack:
                        return attacker.Attack(target);
                    case CombatAction.Skill:
                        if (attacker.Skill != null)
                        {
                            return attacker.Skill switch
                            {
                                IDamage => attacker.Skill.Execute(attacker, target),
                                IHeal => attacker.Skill.Execute(attacker),
                                _ => throw new Exception(),
                            };
                        }
                        else
                        {
                            throw new InvalidOperationException("Attacker has no skill.");
                        }
                    default:
                        throw new ArgumentException("Wrong key pressed. Try again.");
                }
            }
            else
            {
                switch(Dice.Roll(4))
                {
                    case 2: case 4:
                        if (attacker.Skill != null)
                        {
                            return attacker.Skill switch
                            {
                                IDamage => attacker.Skill.Execute(attacker, target),
                                IHeal => attacker.Skill.Execute(attacker),
                                _ => throw new Exception(),
                            };
                        }
                        else
                        {
                            throw new InvalidOperationException("Attacker has no skill.");
                        }
                    case 1: case 3:
                        return attacker.Attack(target);
                }
            }

            throw new Exception();
        }
    }
}
// class Battle
//{
//    List<Light*> lights;
//    List<Dark*> darks;

//    int line = 0;

//public:
//	Battle(int party_size, int opponents)

//    {
//    Light* l = nullptr;
//    for (int i = 0; i < party_size; i++)
//    {
//        int rnd = rand() % L_TYPES;
//        switch (rnd)
//        {
//            case 0: l = new Fighter(1, new SecondWind); break;
//            case 1: l = new Ranger(1, new CureWounds); break;
//            case 2: l = new Wizard(1, new MagicMissile);
//        }
//        lights.push_back(l);
//    }

//    Dark* d = nullptr;
//    for (int i = 0; i < opponents; i++)
//    {
//        int rnd = rand() % D_TYPES;
//        switch (rnd)
//        {
//            case 0: d = new Orc(new AggressiveCharge); break;
//            case 1: d = new Skeleton(new BoneVolley); break;
//            case 2: d = new Zombie(new UndeadFortitude);
//        }
//        darks.push_back(d);
//    }

//    (party_size >= opponents) ? line = party_size : line = opponents;
//}

//~Battle()

//    {
//    for (int i = 0; i < lights.getSize(); i++)
//    {
//        delete lights[i];
//    }

//    for (int i = 0; i < darks.getSize(); i++)
//    {
//        delete darks[i];
//    }
//}

//void print() const
//	{
//		SetColor(LightGreen, Black);
//cout << "------   LIGHT   ------" << "          ";
//SetColor(Blue, Black);
//cout << "------   DARKS   ------\n";
//SetColor(Green, Black);
//lights.print();
//cout << endl;
//SetColor(LightBlue, Black);
//darks.print(33, 1);
//SetColor(White, Black);
//SetCursor(0, line + 2);
//	}

//	Warrior* fight(List<Light*>* party, Warrior* enemy)
//{
//    int partySize = party->getSize();
//    Array<Light*> fighters;
//    for (int i = 0; i < partySize; ++i)
//    {
//        Light* member = (*party)[i];
//        member->resetSkill();
//        fighters.add(member);
//    }
//    enemy->resetSkill();

//    Array<int> turns;
//    int count = 0;
//    while (count <= partySize)
//    {
//        int warrior_ind = rand() % (partySize + 1);

//        if (!turns.contains(warrior_ind))
//        {
//            turns.add(warrior_ind);
//            count++;
//        }
//    }

//    cout << "Turns for the battle rolled: ";
//    for (int i = 0; i < partySize; i++)
//    {
//        if (turns[i] == partySize) { SetColor(LightBlue, Black); cout << enemy->getType(); SetColor(White, Black); }
//        else { SetColor(Green, Black); cout << fighters[turns[i]]->getType(); SetColor(White, Black); }
//        cout << " -> ";
//    }
//    if (turns[partySize] == partySize) { SetColor(LightBlue, Black); cout << enemy->getType() << "\n\n"; SetColor(White, Black); }
//    else { SetColor(Green, Black); cout << fighters[turns[partySize]]->getType() << "\n\n"; SetColor(White, Black); }

//    Array<Light*> fallen;
//    auto deleteFallen = [&fallen]() // source: ChatGPT

//            {
//        for (int i = 0; i < fallen.getSize(); ++i)
//            delete fallen[i];
//    }
//    ;

//    while (party->getSize() > 0)
//    {
//        for (int turn = 0; turn <= partySize; turn++)
//        {
//            int warrior_ind = turns[turn];

//            if (warrior_ind == partySize) // Enemy's one turn this round
//            {
//                int target_ind = rand() % party->getSize();
//                Light* target = (*party)[target_ind];

//                enemy->attack(target);

//                if (target->getHP() == 0)
//                {
//                    SetColor(Red, Black);
//                    cout << target->getType() << " was taken down!\n";
//                    SetColor(White, Black);

//                    party->remove(target_ind);
//                    fallen.add(target);

//                    if (party->getSize() == 0)
//                    {
//                        deleteFallen();
//                        return nullptr;
//                    }
//                }

//                SetColor(Green, Black);
//                cout << "HP: " << target->getHP() << endl;
//            }
//            else // This Light character's scheduled turn
//            {
//                Light* member = fighters[warrior_ind];

//                // They might have been defeated earlier in this round.
//                if (member->getHP() > 0)
//                {
//                    int hpBeforeAttack = enemy->getHP();
//                    member->attack(enemy, &fighters);

//                    if (enemy->getHP() == 0)
//                    {
//                        bool revive = false;
//                        if (enemy->getType() == "Zombie")
//                        {
//                            if (enemy->getSkill() && enemy->isSkillUsed() == false)
//                            {
//                                enemy->setHP(hpBeforeAttack);
//                                enemy->getSkill()->execute(enemy, member);
//                                if (enemy->getHP() == 1)
//                                {
//                                    enemy->useSkill();
//                                    revive = true;
//                                }
//                                else
//                                {
//                                    cout << "Unlucky roll\n";
//                                }
//                            }
//                        }
//                        if (revive)
//                        {
//                            SetColor(Red, Black);
//                            cout << enemy->getType() << " is revived!\n";
//                            SetColor(White, Black);
//                        }
//                        else
//                        {
//                            SetColor(Red, Black);
//                            cout << enemy->getType() << " defeated!\n";
//                            SetColor(White, Black);

//                            deleteFallen();
//                            return enemy;
//                        }
//                    }

//                    SetColor(LightBlue, Black);
//                    cout << "HP: " << enemy->getHP() << endl;
//                }
//                else
//                {
//                    cout << "Skipping turn of a fallen warrior\n";
//                }
//            }

//            SetColor(DarkGray, Black);
//            system("pause"); SetColor(White, Black);
//        }
//    }

//    deleteFallen();
//    return nullptr;
//}

//void game()
//{
//    while (lights.getSize() > 0 && darks.getSize() > 0)
//    {
//        system("cls");
//        print();

//        int d_ind = rand() % darks.getSize();

//        cout << "\n\n    Battle  Started    \n";
//        cout << "-----------------------\n";
//        cout << "Enemy selected: "; SetColor(LightBlue, Black);
//        cout << darks[d_ind]->getType() << endl;
//        cout << "HP: " << darks[d_ind]->getHP() << "\n\n"; SetColor(White, Black);

//        Warrior* lost = fight(&lights, darks[d_ind]);

//        SetCursor(33, line + 4);
//        cout << "    Battle    Ended    "; SetCursor(33, line + 5);
//        cout << "-----------------------"; SetCursor(33, line + 6);
//        cout << darks[d_ind]; SetCursor(0, line + 8);

//        if (lost == darks[d_ind])
//        {
//            darks.remove(d_ind);
//            delete lost;
//        }

//        SetCursor(0, line + 7); SetColor(DarkGray, Black);
//        system("pause"); SetColor(White, Black);
//    }

//    system("cls");
//    if (lights.getSize() == 0)
//    {
//        SetColor(Red, Black); SetCursor(34, 5);
//        cout << "YOU DIED"; SetColor(DarkGray, Black); SetCursor(0, 11);
//    }
//    else
//    {
//        SetCursor(30, 5);
//        cout << "MISSION COMPLETE"; SetColor(Yellow, Black); SetCursor(34, 6);
//        cout << "respect+"; SetColor(DarkGray, Black); SetCursor(0, 11);
//    }
//}
//};