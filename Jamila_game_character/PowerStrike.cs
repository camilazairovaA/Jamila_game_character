using System;
using System.Collections.Generic;
using System.Text;

namespace Jamila_game_character
{
    public class PowerStrike : Skill
    {
        public override void UseSkill(Character character)
        {
          int damage = 60;
            character.Health -= damage;
            Console.WriteLine($"powerstrike used on {character.Name}, causing {damage} damage.Remaining health: {character.Health}");
        }
    }
}
