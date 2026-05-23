using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Problem2
{
    internal class Player
    {
        public float health;
        public float maxHealth;
        public float energy;
        public float maxEnergy;
        public float armor;
        public string name;
        public Stats stats;

        public Player(float h, float e,float a,string n)
        {
            health = h;
            maxHealth = h;
            energy = e;
            maxEnergy = e;
            armor = a;
            name = n;
        }

        public void UpdateHealth(float num)
        {
            health += num;
            if (health < 0)
            {
                health= 0;
            }
            if (health > maxHealth)
            {
                health = maxHealth;
            }
        }

        public void UpdateEnergy(float num)
        {
            energy += num;
            if (energy < 0)
            {
                energy = 0;
            }
            if (energy > maxEnergy)
            {
                energy = maxEnergy;
            }
        }

        public void UpdateArmor(float num)
        {
            armor += num;
            if (armor < 0)
            {
                armor = 0;
            }
            if (armor > 100)
            {
                armor = 100;
            }
        }

        public void LearnSkill(Stats skillStats)
        {
            stats = skillStats;
        }

        public string Attack(Player target)
        {
            string result="";
            if(stats==null)
            {
                result= name+ " has no skill to attack.";
                return result;
            }
            if (energy < stats.cost)
            {
                result= name + " attempted to use " + stats.name + " but didn't have enough energy!";
                return result;

            }
            UpdateEnergy(-stats.cost);
            float effectiveArmor = target.armor - stats.penetration;
            if (effectiveArmor < 0)
            {
                effectiveArmor = 0;
            }
            if (effectiveArmor > 100)
            {
                effectiveArmor = 100;
            }

            float damage = stats.damage * ((100 - effectiveArmor) / 100);

            target.UpdateHealth(-damage);
            if (stats.heal > 0)
            {
                UpdateHealth(stats.heal);
            }

            result = name+" used "+ stats.name + stats.description +" against "+ target.name +" doing "+ damage +" damage!";

            if (stats.heal > 0)
            {
                result +=  name+ " healed for "+ stats.heal+ " health!";
            }

            if (target.health <= 0)
            {
                result += target.name+" died.";
            }
            else
            {
                float hpPerc = (target.health / target.maxHealth) * 100;
                result += target.name +" is at "+ hpPerc + " % health.";
            }

            return result;
        }
    }
}