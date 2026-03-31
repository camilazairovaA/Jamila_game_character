using System;
using System.Collections.Generic;
using System.Text;

namespace Jamila_game_character
{
    public class Character
    {
        private string name;
        private int health;
        private int mana;
        private int level;

        public string Name
        {
            get { return name; }
            set { name = value; }
        }
        public int Health
        {
            get { return health; }
            set
            {
                if (value < 0)
                {
                    health = 0;
                }
                else
                {
                    health = value;
                }
            }
        }

           public int Mana
        {
            get { return mana; }
            set
            {
                if (value < 0)
                {
                    mana = 0;
                }
                else
                {
                    mana = value;
                }
            }
        }
            public int Level
        {
            get { return level; }
            set {level = value; }
        }

        public virtual void Attack(Character target)
        { Console.WriteLine("character attacks");
            }
    }
}
