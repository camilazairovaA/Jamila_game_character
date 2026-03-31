using System;
using System.Collections.Generic;
using System.Text;

namespace Jamila_game_character
{
    public class Warrior : Character
    {
        public override void Attack(Character target)
        { if (Health == 0)
            {
                Console.WriteLine($"{Name} is defeated and cannot attack.");
                return;
            }
            int damage = 40;
            target.Health -= damage;
            Console.WriteLine($"{Name} hits {target.Name} with sword, dealing {damage} damage! ");
        }
    }
}
