
using Jamila_game_character;

class Program
{
    static void Main()
    {
        Warrior warrior = new Warrior();
        warrior.Name = "Jhon";
        warrior.Health = 100;

        Mage mage = new Mage();
        mage.Name = "Alice";
        mage.Health = 80;
        mage.Mana = 50;

        Archer archer = new Archer();
        archer.Name = "Gorge";
        archer.Health = 90;

        warrior .Attack(mage);
        mage.Attack(warrior);
        archer.Attack(warrior);

        Skill fireball = new Fireball();
        Skill heal = new Heal();
        Skill powerstrike = new PowerStrike();

        fireball.UseSkill(warrior);
        heal.UseSkill(mage);
        powerstrike.UseSkill(archer);
        Console.WriteLine();

        if (warrior.Health <= 0)
        {
            Console.WriteLine($"{warrior.Name} has been defeated!");
        }
        if (mage.Health <= 0)
        {
            Console.WriteLine($"{mage.Name} has been defeated!");
        }
        if(archer.Health <= 0)
        {
            Console.WriteLine($"{archer.Name} has been defeated!");
        }
        Console.WriteLine();
        Console.WriteLine("final health: ");
        Console.WriteLine($"{warrior.Name} Health: {warrior.Health}");
        Console.WriteLine($"{mage.Name} Health: {mage.Health}");
        Console.WriteLine($"{archer.Name} Health: {archer.Health}");
    }
}
