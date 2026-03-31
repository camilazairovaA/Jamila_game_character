using System;
using System.Collections.Generic;
using System.Text;

namespace Jamila_game_character
{
   public class Heal: Skill
    {
        public override void UseSkill( Character character)
        {
            int heal = 20;
            character.Health += heal;
            Console.WriteLine($"heal used on {character.Name}, restoring {heal} health. Current health: {character.Health}");

        }
    }
}
