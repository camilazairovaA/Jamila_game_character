using System;
using System.Collections.Generic;
using System.Text;

namespace Jamila_game_character
{
    public class Mage : Character
    {
        public override void Attack(Character target)
        {
            int damage = 30;
            int manaCost = 20;
            if (Mana >= manaCost)
            {
                target.Health -= damage;
                Mana -= manaCost;
                Console.WriteLine($"{Name} casts a spell on {target.Name}, dealing {damage} damage!");
            }
            else
            {
                Console.WriteLine($"{Name} does not have enough mana to attack.");
            }
        }
    }
}
