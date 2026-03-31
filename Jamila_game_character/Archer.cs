using System;
using System.Collections.Generic;
using System.Text;

namespace Jamila_game_character
{
    public class Archer : Character
    {
        public override void Attack(Character target)
        {
            int damage = 25;
            target.Health -= damage;
            Console.WriteLine($"{Name} shoots an arrow at {target.Name}, dealing {damage} damage!");
        }

    }
}
