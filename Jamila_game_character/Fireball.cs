using System;
using System.Collections.Generic;
using System.Text;

namespace Jamila_game_character
{
    public class Fireball : Skill
    {
        public override void UseSkill(Character character)
        {
            int damage = 35;
            character.Health -= damage;
            Console.WriteLine($"fireball used on {character.Name}, causing {damage} damage. Remaining health: {character.Health}");
        }
    }
}