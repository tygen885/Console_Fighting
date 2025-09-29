using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading;

namespace void_peregruzka
{
    internal class Program
    {
        static void Main(string[] args)
        {   
            bool gameOn = true, menu = true;

            int currentHealthPlayer = 10, maxHealthPlayer = 10,
                currentHealthEnemy = 10, maxHealthEnemy = 10,

                playerHealthPositionX = 2, playerHealthPositionY = 7,
                enemyHealthPositionX = 50, enemyHealthPositionY = 7,

                currentManaPlayer = 10, maxManaPlayer = 10,
                currentManaEnemy = 10, maxManaEnemy = 10,

                playerManaPositionX = 2, playerManaPositionY = 9,
                enemyManaPositionX = 50, enemyManaPositionY = 9,
                enemyChoice = 0,

                playerManaAttackOne = 1, playerManaAttackTwo = 2, playerManaAttackThree = 4,
                enemyManaAttackOne = 1, enemyManaAttackTwo = 2, enemyManaAttackThree = 4,

                playerAttackOne = 1, playerAttackTwo = 2, playerAttackThree = 4,
                enemyAttackOne = 1, enemyAttackTwo = 2, enemyAttackThree = 4;

            string attackNum = " ", menuChoice = " ";

            Random enemyChoiceArr = new Random();

            while(menu)
            {
                ConsoleColor defaultColorMenu = Console.BackgroundColor;
                Console.SetCursorPosition(15, 11);
                Console.BackgroundColor = ConsoleColor.Blue;
                Console.WriteLine("1 - Start Game");
                Console.SetCursorPosition(15, 13);
                Console.WriteLine("2 - Exit");
                Console.SetCursorPosition(15, 9);
                Console.BackgroundColor = defaultColorMenu;
                menuChoice = Console.ReadLine();
                switch (menuChoice)
                {
                    case "1":
                        while (gameOn)
                        {
                            Console.Clear();

                            enemyChoice = enemyChoiceArr.Next(1, 5);

                            HealthBarPlayer(currentHealthPlayer, maxHealthPlayer, playerHealthPositionX,
                                playerHealthPositionY, ConsoleColor.Red, ConsoleColor.DarkGray);

                            HealthBarEnemy(currentHealthEnemy, maxHealthEnemy, enemyHealthPositionX,
                                enemyHealthPositionY, ConsoleColor.Red, ConsoleColor.DarkGray);

                            ManaBarPlayer(currentManaPlayer, maxManaPlayer, playerManaPositionX, playerManaPositionY, ConsoleColor.Blue, ConsoleColor.DarkGray);

                            ManaBarEnemy(currentManaEnemy, maxManaEnemy, enemyManaPositionX, enemyManaPositionY, ConsoleColor.Blue, ConsoleColor.DarkGray);

                            Text();

                            if (currentHealthPlayer <= 0)
                            {
                                ConsoleColor defaultColor = Console.BackgroundColor;
                                Console.BackgroundColor = ConsoleColor.DarkGray;
                                Console.SetCursorPosition(25, 15);
                                Console.Write("Game Over!");
                                gameOn = false;
                                Console.SetCursorPosition(0, 0);
                                Console.BackgroundColor = defaultColor;
                            }

                            else if (currentHealthEnemy <= 0)
                            {
                                ConsoleColor defaultColor = Console.BackgroundColor;
                                Console.BackgroundColor = ConsoleColor.Red;
                                Console.SetCursorPosition(25, 15);
                                Console.Write("You Win!");
                                gameOn = false;
                                Console.SetCursorPosition(0, 0);
                                Console.BackgroundColor = defaultColor;
                            }

                            else if (currentManaPlayer <= 0 && currentManaEnemy <= 0)
                            {
                                ConsoleColor defaultColor = Console.BackgroundColor;
                                Console.BackgroundColor = ConsoleColor.DarkGray;
                                Console.SetCursorPosition(25, 15);
                                Console.WriteLine("Draw, nobody won :/");
                                gameOn = false;
                                Console.SetCursorPosition(0, 0);
                                Console.BackgroundColor = defaultColor;
                            }

                            else if (currentManaPlayer <= 0)
                            {
                                Thread.Sleep(1000);
                                EnemyAttack(ref enemyChoiceArr, ref enemyChoice, ref attackNum, ref currentManaEnemy, ref currentHealthPlayer,
                                    ref playerAttackOne, ref playerAttackTwo, ref playerAttackThree, ref playerManaAttackOne, ref playerManaAttackTwo, ref playerManaAttackThree);

                                Console.Clear();
                            }

                            else if (currentManaEnemy <= 0)
                            {
                                PlayerAttack(ref attackNum, ref enemyChoice, ref currentManaPlayer, ref currentHealthEnemy,
                                    ref playerAttackOne, ref playerAttackTwo, ref playerAttackThree, ref playerManaAttackOne, ref playerManaAttackTwo, ref playerManaAttackThree);

                                Console.Clear();
                            }

                            else
                            {
                                PlayerAttack(ref attackNum, ref enemyChoice, ref currentManaPlayer, ref currentHealthEnemy,
                                    ref playerAttackOne, ref playerAttackTwo, ref playerAttackThree, ref playerManaAttackOne, ref playerManaAttackTwo, ref playerManaAttackThree);

                                EnemyAttack(ref enemyChoiceArr, ref enemyChoice, ref attackNum, ref currentManaEnemy, ref currentHealthPlayer, ref enemyAttackOne, ref enemyAttackTwo, ref enemyAttackThree, ref enemyManaAttackOne, ref enemyManaAttackTwo, ref enemyManaAttackThree);
                            }
                        }
                        menu = false;
                        break;

                    case "2":
                        Console.Clear();
                        Console.SetCursorPosition(15, 9);
                        Console.WriteLine("Exit");
                        Console.SetCursorPosition(0, 0);
                        menu = false;
                        break;
                    default:
                        Console.WriteLine("Error");
                        break;
                }
            }
            

            
        }

        //static void Menu()
        //{
           
        //}

        static void HealthBarPlayer
            (int currentHealthPlayer, int maxHealthPlayer, int playerHealthPositionX,
            int playerHealthPositionY, ConsoleColor currentHealthColor, ConsoleColor maxHealthColor)
        {
            ConsoleColor defaultColor = Console.BackgroundColor;

            string health = "";
            for (int i = 0; i < currentHealthPlayer; i++)
            {
                health += " ";
            }

            Console.SetCursorPosition(playerHealthPositionX, playerHealthPositionY);
            Console.Write('[');
            Console.BackgroundColor = currentHealthColor;
            Console.Write(health);
            Console.BackgroundColor = defaultColor;

            health = "";
            for (int i = 0; i < maxHealthPlayer - currentHealthPlayer; i++)
            {
                health += " ";
            }
            Console.Write(health);
            Console.Write(']');

            Console.SetCursorPosition(2, 11);
            Console.WriteLine("Statistics: ");
            Console.SetCursorPosition(2, 13);
            Console.WriteLine($"Health: {currentHealthPlayer}");
            Console.SetCursorPosition(0, 0);

        }
        static void HealthBarEnemy
            (int currentHealthEnemy, int maxHealthEnemy, int enemyHealthPositionX,
            int enemyHealthPositionY, ConsoleColor currentHealthColor, ConsoleColor maxHealthColor)
        {
            ConsoleColor defaultColor = Console.BackgroundColor;

            string health = "";
            for (int i = 0; i < currentHealthEnemy; i++)
            {
                health += " ";
            }

            Console.SetCursorPosition(enemyHealthPositionX, enemyHealthPositionY);
            Console.Write('[');
            Console.BackgroundColor = currentHealthColor;
            Console.Write(health);
            Console.BackgroundColor = defaultColor;

            health = "";
            for (int i = 0; i < maxHealthEnemy - currentHealthEnemy; i++)
            {
                health += " ";
            }
            Console.Write(health);
            Console.Write(']');

            Console.SetCursorPosition(50, 11);
            Console.WriteLine($"Enemy's statistics: ");
            Console.SetCursorPosition(50, 13);
            Console.WriteLine($"Enemy's health: {currentHealthEnemy}");
            Console.SetCursorPosition(0, 0);
        }


        static void ManaBarPlayer(int currentManaPlayer, int maxManaPlayer, int playerManaPositionX,
            int playerManaPositionY, ConsoleColor currentManaPlayerColor, ConsoleColor maxManaPlayerColor)
        {
            ConsoleColor defaultColor = Console.BackgroundColor;

            string health = "";
            for (int i = 0; i < currentManaPlayer; i++)
            {
                health += " ";
            }

            Console.SetCursorPosition(playerManaPositionX, playerManaPositionY);
            Console.Write('[');
            Console.BackgroundColor = currentManaPlayerColor;
            Console.Write(health);
            Console.BackgroundColor = defaultColor;

            health = "";
            for (int i = 0; i < maxManaPlayer - currentManaPlayer; i++)
            {
                health += " ";
            }
            Console.Write(health);
            Console.Write(']');

            Console.SetCursorPosition(2, 14);
            Console.WriteLine($"Mana: {currentManaPlayer}");
            Console.SetCursorPosition(0, 0);
        }

        static void ManaBarEnemy(int currentManaEnemy, int maxManaEnemy, int enemyManaPositionX,
            int enemyManaPositionY, ConsoleColor currentManaEnemyColor, ConsoleColor maxManaEnemyColor)
        {

            ConsoleColor defaultColor = Console.BackgroundColor;

            string health = "";
            for (int i = 0; i < currentManaEnemy; i++)
            {
                health += " ";
            }

            Console.SetCursorPosition(enemyManaPositionX, enemyManaPositionY);
            Console.Write('[');
            Console.BackgroundColor = currentManaEnemyColor;
            Console.Write(health);
            Console.BackgroundColor = defaultColor;


            health = "";
            for (int i = 0; i < maxManaEnemy - currentManaEnemy; i++)
            {
                health += " ";
            }
            Console.Write(health);
            Console.Write(']');
            Console.SetCursorPosition(50, 14);
            Console.WriteLine($"Enemy's mana: {currentManaEnemy}");
            Console.SetCursorPosition(0, 0);
        }

        static void PlayerAttack(ref string attackNum, ref int enemyChoice, ref int currentManaPlayer, ref int currentHealthEnemy,
            ref int playerAttackOne, ref int playerAttackTwo, ref int playerAttackThree, ref int playerManaAttackOne, ref int playerManaAttackTwo, ref int playerManaAttackThree)
        {
            bool loopOpen = true;

            while (loopOpen)
            {
                Console.SetCursorPosition(2, 23);
                Console.Write("           ");
                InputText(ref attackNum);

                switch (attackNum)
                {
                    case "1":
                        if (currentManaPlayer >= playerManaAttackOne)
                        {

                            if (enemyChoice != 4)
                            {
                                currentManaPlayer -= playerManaAttackOne;
                                currentHealthEnemy -= playerAttackOne;
                            }
                            else if (enemyChoice == 4)
                            {
                                currentManaPlayer -= playerManaAttackOne;
                                
                            }
                            else
                            {
                                currentManaPlayer -= 0;
                                currentHealthEnemy -= 0;
                            }
                            loopOpen = false;
                        }

                        else
                        {
                            Console.SetCursorPosition(2, 22);
                            Console.WriteLine("You dont have enough mana for this technique.");
                        }
                        break;





                    case "2":
                        if (currentManaPlayer >= playerManaAttackTwo)
                        {

                            if (enemyChoice != 4)
                            {
                                currentManaPlayer -= playerManaAttackTwo;
                                currentHealthEnemy -= playerAttackTwo;
                            }
                            else if (enemyChoice == 4)
                            {
                                currentManaPlayer -= playerManaAttackTwo;

                            }
                            else
                            {
                                currentManaPlayer -= 0;
                                currentHealthEnemy -= 0;
                            }
                            loopOpen = false;
                        }

                        else
                        {
                            Console.SetCursorPosition(2, 22);
                            Console.WriteLine("You dont have enough mana for this technique.");
                        }
                        break;

                    case "3":
                        if (currentManaPlayer >= playerManaAttackThree)
                        {

                            if (enemyChoice != 4)
                            {
                                currentManaPlayer -= playerManaAttackThree;
                                currentHealthEnemy -= playerAttackThree;
                            }
                            else if (enemyChoice == 4)
                            {
                                currentManaPlayer -= playerManaAttackThree;

                            }
                            else
                            {
                                currentManaPlayer -= 0;
                                currentHealthEnemy -= 0;
                            }
                            loopOpen = false;
                        }

                        else
                        {
                            Console.SetCursorPosition(2, 22);
                            Console.WriteLine("You dont have enough mana for this technique.");
                        }
                        break;

                    case "4":

                        loopOpen = false;

                        break;

                    default:
                        Console.SetCursorPosition(2, 22);
                        Console.Write("There is no such technique. Repeat: ");
                        break;

                }

            }

        }

        static void EnemyAttack(ref Random enemyChoiceArr, ref int enemyChoice, ref string attackNum, ref int currentManaEnemy, ref int currentHealthPlayer,
            ref int enemyAttackOne, ref int enemyAttackTwo, ref int enemyAttackThree, ref int enemyManaAttackOne, ref int enemyManaAttackTwo, ref int enemyManaAttackThree)
        {
            int attachNumInt = Convert.ToInt32(attackNum);
            bool loopOpenSecond = true;

            while (loopOpenSecond)
            {

                enemyChoice = enemyChoiceArr.Next(1, 5);

                switch (enemyChoice)
                {
                    case 1:
                        if (currentManaEnemy >= enemyManaAttackOne)
                        {

                            if (attachNumInt != 4)
                            {
                                currentManaEnemy -= enemyManaAttackOne;
                                currentHealthPlayer -= enemyAttackOne;
                            }
                            else if (attachNumInt == 4)
                            {
                                currentManaEnemy -= enemyManaAttackOne;
                            }
                            else
                            {
                                currentManaEnemy -= 0;
                                currentHealthPlayer -= 0;
                            }
                            loopOpenSecond = false;
                        }

                        else
                        {
                            Console.SetCursorPosition(2, 22);
                            Console.WriteLine("Enemy doesn't have enough mana for this technique.");
                            loopOpenSecond = false;
                        }
                        break;

                    case 2:
                        if (currentManaEnemy >= enemyManaAttackTwo)
                        {

                            if (attachNumInt != 4)
                            {
                                currentManaEnemy -= enemyManaAttackTwo;
                                currentHealthPlayer -= enemyAttackTwo;
                            }
                            else if (attachNumInt == 4)
                            {
                                currentManaEnemy -= enemyManaAttackTwo;
                            }
                            else
                            {
                                currentManaEnemy -= 0;
                                currentHealthPlayer -= 0;
                            }
                            loopOpenSecond = false;
                        }
                        else
                        {
                            Console.SetCursorPosition(2, 22);
                            Console.WriteLine("Enemy doesn't have enough mana for this technique.");

                        }
                        break;

                    case 3:
                        if (currentManaEnemy >= enemyManaAttackThree)
                        {

                            if (attachNumInt != 4)
                            {
                                currentManaEnemy -= enemyManaAttackThree;
                                currentHealthPlayer -= enemyAttackThree;
                            }
                            else if (attachNumInt == 4)
                            {
                                currentManaEnemy -= enemyManaAttackThree;
                            }
                            else
                            {
                                currentManaEnemy -= 0;
                                currentHealthPlayer -= 0;
                            }
                            loopOpenSecond = false;
                        }

                        else
                        {
                            Console.SetCursorPosition(2, 22);
                            Console.WriteLine("Enemy doesn't have enough mana for this technique.");

                        }
                        break;

                    case 4:

                        loopOpenSecond = false;

                        break;

                    default:
                        Console.SetCursorPosition(2, 22);
                        Console.Write("Enemy: There is no such technique. Repeat: ");
                        break;
                }

            }

        }

        static void Text()
        {
            Console.SetCursorPosition(2, 16);

            Console.Write("1 - punch |1| \n  2 - kick |2| \n  3 - super punch |4| \n  4 - block |0|");
            Console.WriteLine();
            Console.SetCursorPosition(0, 0);

        }

        static void InputText(ref string attackNum)
        {
            Console.SetCursorPosition(2, 23);
            
            ConsoleColor defaultColor = Console.ForegroundColor;
            Console.ForegroundColor = ConsoleColor.Green;
            attackNum = Console.ReadLine();
            Console.ForegroundColor = defaultColor;
            

        }
        
    }

}

            
