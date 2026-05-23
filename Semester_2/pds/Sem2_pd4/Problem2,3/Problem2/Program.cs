using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Problem2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Player> players = new List<Player>();
            List<Stats> stats = new List<Stats>();
            Menu(players,stats);
        }
        static void Menu(List<Player> players,List<Stats> stats)
        {
            int option;
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine(" <<< PLAY MAGICAL DUEL >>> ");
            Console.WriteLine("-------------------------------");
            Console.WriteLine("Choose one of the following options: ");
            Console.WriteLine("1. Add player. ");
            Console.WriteLine("2. Add skill statistics. ");
            Console.WriteLine("3. Display player info. ");
            Console.WriteLine("4. Learn a skill. ");
            Console.WriteLine("5. Attack. ");
            Console.WriteLine("6. Exit. ");
            Console.Write("Your option: ");
            option = int.Parse(Console.ReadLine());
            switch (option)
            {
                case 1:
                    AddPlayer(players);
                    break;
                case 2:
                    AddSkillStatistics(stats);
                    break;
                case 3:
                    DisplayPlayerInfo(players);
                    break;
                case 4:
                    LearnSkill(players,stats);
                    break;
                case 5:
                    Attack(players);
                    break;
                case 6:
                    return;
                default:
                    Console.WriteLine("Invalid option. Please try again.");
                    break;
                   
            }
            Menu(players, stats);
        }

    static void AddPlayer(List<Player> players)
        {
            Console.Write("Enter player name: ");
            string name = Console.ReadLine();
            Console.Write("Enter health: ");
            float health = float.Parse(Console.ReadLine());
            Console.Write("Enter energy: ");
            float energy = float.Parse(Console.ReadLine());
            Console.Write("Enter armor: ");
            float armor = float.Parse(Console.ReadLine());
            players.Add(new Player(health, energy, armor,name));
            Console.WriteLine("Player added successfully!");
        }

        static void AddSkillStatistics(List<Stats> stats)
        {
            Console.Write("Enter skill name: ");
            string name = Console.ReadLine();
            Console.Write("Enter damage: ");
            float damage = float.Parse(Console.ReadLine());
            Console.Write("Enter penetration: ");
            float penetration = float.Parse(Console.ReadLine());
            Console.Write("Enter heal: ");
            float heal = float.Parse(Console.ReadLine());
            Console.Write("Enter cost: ");
            float cost = float.Parse(Console.ReadLine());
            Console.Write("Enter description: ");
            string description = Console.ReadLine();
            stats.Add(new Stats(name, damage, description, penetration, cost, heal));
            Console.WriteLine("Skill added successfully!");
        }

        static void DisplayPlayerInfo(List<Player> players)
        {
            if (players.Count == 0)
            {
                Console.WriteLine("No players available.");
                return;
            }

            for(int i=0;i<players.Count;i++)
            {
                Console.WriteLine();
                Console.WriteLine("Player:" + players[i].name);
                Console.WriteLine("Health: " + players[i].health +" / " + players[i].maxHealth);
                Console.WriteLine("Energy: " + players[i].energy+ " / " + players[i].maxEnergy);
                Console.WriteLine("Armor: " + players[i].armor);
                if (players[i].stats != null)
                {
                    Console.WriteLine($"Skill: {players[i].stats.name}");
                }
                else
                {
                    Console.WriteLine("Skill: None");
                }
            }
        }

        static void LearnSkill(List<Player> players,List<Stats> stats)
        {
            if (players.Count == 0 || stats.Count == 0)
            {
                Console.WriteLine("No players or skills available.");
                return;
            }

            Console.Write("Enter player name: ");
            string playerName = Console.ReadLine();
            Console.Write("Enter skill name: ");
            string skillName = Console.ReadLine();

            Player player = players.Find(p => p.name == playerName);
            Stats skill = stats.Find(s => s.name == skillName);

            if (player == null || skill == null)
            {
                Console.WriteLine("Player or skill not found.");
                return;
            }

            player.LearnSkill(skill);
            Console.WriteLine(playerName + " learned " + skillName +" !");
        }

        static void Attack(List<Player> players)
        {
            if (players.Count < 2)
            {
                Console.WriteLine("Not enough players to attack.");
                return;
            }

            Console.Write("Enter attacker name: ");
            string attackerName = Console.ReadLine();
            Console.Write("Enter target name: ");
            string targetName = Console.ReadLine();

            Player attacker = players.Find(p => p.name == attackerName);
            Player target = players.Find(p => p.name == targetName);

            if (attacker == null || target == null)
            {
                Console.WriteLine("Attacker or target not found.");
                return;
            }
            string result = attacker.Attack(target);
            Console.WriteLine(result);
        }
    }
}   
