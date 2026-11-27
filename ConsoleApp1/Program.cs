using ClassLibrary;
using ClassLibrary;
using System;
using System.Text;

namespace Lab8ConsoleApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            while (true)
            {
                Console.Clear();
                Console.WriteLine("========== ЛАБОРАТОРНА РОБОТА №8 (ВАРІАНТ 4) ==========");
                Console.WriteLine("1. Продемонструвати конструктори та ShowInfo");
                Console.WriteLine("2. Змінити властивості тварин (Animal, Fish, Bird)");
                Console.WriteLine("3. Порівняти тварин");
                Console.WriteLine("4. Продемонструвати Fraction");
                Console.WriteLine("0. Вихід");
                Console.Write("Оберіть пункт: ");

                string choice = Console.ReadLine()?.Trim();

                try
                {
                    switch (choice)
                    {
                        case "1":
                            Console.Clear();
                            DemonstrateConstructorsAndShowInfo();
                            break;
                        case "2":
                            Console.Clear();
                            ChangeAnimalProperties();
                            break;
                        case "3":
                            Console.Clear();
                            CompareAnimals();
                            break;
                        case "4":
                            Console.Clear();
                            DemonstrateFraction();
                            break;
                        case "0":
                            return;
                        default:
                            Console.WriteLine("Невірний вибір пункту меню.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Помилка: {ex.Message}");
                }

                Console.WriteLine("\nНатисніть будь-яку клавішу для повернення до меню...");
                Console.ReadKey();
            }
        }

        static void DemonstrateConstructorsAndShowInfo()
        {
            Console.WriteLine("=== КОНСТРУКТОРИ КЛАСІВ ANIMAL, FISH, BIRD ===");

            Animal aDefault = new Animal();
            Animal aParam1 = new Animal(3, "Самець");
            Animal aParam2 = new Animal(5, 14.5, "Самка");
            Animal aCopy = new Animal(aParam2);

            Fish fDefault = new Fish();
            Fish fParam1 = new Fish(2, "Самець", true);
            Fish fParam2 = new Fish(4, 2.8, "Самка", false);
            Fish fCopy = new Fish(fParam2);

            Bird bDefault = new Bird();
            Bird bParam1 = new Bird(1, "Самка", true);
            Bird bParam2 = new Bird(6, 4.1, "Самець", false);
            Bird bCopy = new Bird(bParam2);

            Console.WriteLine("\n--- Окремі об'єкти ---");
            Console.WriteLine($"Animal (за замовчуванням): {aDefault}");
            Console.WriteLine($"Animal (2 параметри):       {aParam1}");
            Console.WriteLine($"Animal (3 параметри):       {aParam2}");
            Console.WriteLine($"Animal (копія):             {aCopy}");

            Console.WriteLine($"Fish (за замовчуванням):   {fDefault}");
            Console.WriteLine($"Fish (3 параметри):         {fParam1}");
            Console.WriteLine($"Fish (4 параметри):         {fParam2}");
            Console.WriteLine($"Fish (копія):               {fCopy}");

            Console.WriteLine($"Bird (за замовчуванням):   {bDefault}");
            Console.WriteLine($"Bird (3 параметри):         {bParam1}");
            Console.WriteLine($"Bird (4 параметри):         {bParam2}");
            Console.WriteLine($"Bird (копія):               {bCopy}");

            Console.WriteLine("\n=== МАСИВ ПОХІДНИХ ОБ'ЄКТІВ ТА ВІРТУАЛЬНИЙ МЕТОД ShowInfo() ===");
            Animal[] animals = new Animal[]
            {
                fDefault,
                fParam1,
                fParam2,
                bDefault,
                bParam1,
                bParam2
            };

            foreach (Animal animal in animals)
            {
                animal.ShowInfo();
            }
        }

        static void ChangeAnimalProperties()
        {
            Console.WriteLine("=== ЗМІНА ВЛАСТИВОСТЕЙ ТВАРИН ===");

            Animal animal = new Animal(2, 5.0, "Самець");
            Console.WriteLine($"Початковий Animal: {animal}");
            animal.ChangeAge(3);
            animal.ChangeWeight(2.5);
            Console.WriteLine($"Після зміни віку (+3) та ваги (+2.5): {animal}");

            Fish fish = new Fish(1, 0.8, "Самка", false);
            Console.WriteLine($"\nПочатковий Fish: {fish}");
            fish.ChangeHabitatType(true);
            fish.ChangeAge(1);
            fish.ChangeWeight(0.4);
            Console.WriteLine($"Після зміни типу (океанічна), віку (+1) та ваги (+0.4): {fish}");

            Bird bird = new Bird(3, 1.2, "Самець", false);
            Console.WriteLine($"\nПочатковий Bird: {bird}");
            bird.ChangeFlightAbility(true);
            bird.ChangeAge(2);
            bird.ChangeWeight(0.3);
            Console.WriteLine($"Після зміни властивості (літає), віку (+2) та ваги (+0.3): {bird}");
        }

        static void CompareAnimals()
        {
            Console.WriteLine("=== ПОРІВНЯННЯ ТВАРИН ===");

            Animal a1 = new Animal(4, 10.0, "Самка");
            Animal a2 = new Animal(a1);
            Animal a3 = new Animal(2, 6.5, "Самець");
            Console.WriteLine($"Animal a1 та копія a2 однакові: {a1.IsEqualTo(a2)}");
            Console.WriteLine($"Animal a1 та інший a3 однакові: {a1.IsEqualTo(a3)}");

            Fish f1 = new Fish(3, 2.2, "Самець", true);
            Fish f2 = new Fish(f1);
            Fish f3 = new Fish(3, 2.2, "Самець", false);
            Console.WriteLine($"\nFish f1 та копія f2 однакові: {f1.IsEqualTo(f2)}");
            Console.WriteLine($"Fish f1 та f3 (інший тип) однакові: {f1.IsEqualTo(f3)}");

            Bird b1 = new Bird(5, 3.4, "Самка", true);
            Bird b2 = new Bird(b1);
            Bird b3 = new Bird(5, 3.4, "Самка", false);
            Console.WriteLine($"\nBird b1 та копія b2 однакові: {b1.IsEqualTo(b2)}");
            Console.WriteLine($"Bird b1 та b3 (не літає) однакові: {b1.IsEqualTo(b3)}");
        }

        static void DemonstrateFraction()
        {
            Console.WriteLine("=== КОНСТРУКТОРИ, СКОРОЧЕННЯ ТА ToString() ===");
            Fraction f1 = new Fraction();
            Fraction f2 = new Fraction(6);
            Fraction f3 = new Fraction(24, 110);
            Fraction f4 = new Fraction(3, 4);
            Fraction fCopy = new Fraction(f3);

            Console.WriteLine($"За замовчуванням: {f1}");
            Console.WriteLine($"1 параметр (6):   {f2}");
            Console.WriteLine($"24/110 скорочено: {f3}");
            Console.WriteLine($"3/4:              {f4}");
            Console.WriteLine($"Копія f3:         {fCopy}");

            Console.WriteLine("\n=== ПРИВЕДЕННЯ ТИПУ ДО double ===");
            Console.WriteLine($"(double){f3} = {(double)f3:F4}");
            Console.WriteLine($"(double){f4} = {(double)f4:F4}");

            Console.WriteLine("\n=== БІНАРНІ АРИФМЕТИЧНІ ОПЕРАЦІЇ ===");
            Console.WriteLine($"{f3} + {f4} = {f3 + f4}");
            Console.WriteLine($"{f4} - {f3} = {f4 - f3}");
            Console.WriteLine($"{f3} * {f4} = {f3 * f4}");
            Console.WriteLine($"{f4} / {f3} = {f4 / f3}");

            Console.WriteLine("\n=== УНАРНІ ОПЕРАЦІЇ ===");
            Console.WriteLine($"+({f3}) = {+f3}");
            try
            {
                Console.WriteLine($"-({f3}) = {-f3}");
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"-({f3}): {ex.Message}");
            }

            Console.WriteLine("\n=== ОПЕРАЦІЇ ПОРІВНЯННЯ ===");
            Console.WriteLine($"{f3} == {fCopy} : {f3 == fCopy}");
            Console.WriteLine($"{f3} != {f4}  : {f3 != f4}");
            Console.WriteLine($"{f4} > {f3}   : {f4 > f3}");
            Console.WriteLine($"{f3} < {f4}   : {f3 < f4}");
            Console.WriteLine($"{f3} >= {fCopy} : {f3 >= fCopy}");
            Console.WriteLine($"{f3} <= {f4}  : {f3 <= f4}");
        }
    }
}