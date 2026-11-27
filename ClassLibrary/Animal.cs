using System;

namespace ClassLibrary
{
    public class Animal
    {
        protected int age;
        protected double weight;
        protected string gender;

        public int Age
        {
            get => age;
            set
            {
                if (value < 0)
                    throw new ArgumentOutOfRangeException(nameof(Age), "Вік не може бути від'ємним.");
                age = value;
            }
        }

        public double Weight
        {
            get => weight;
            set
            {
                if (value <= 0)
                    throw new ArgumentOutOfRangeException(nameof(Weight), "Вага повинна бути більшою за 0.");
                weight = value;
            }
        }

        public string Gender
        {
            get => gender;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Стать не може бути порожньою.", nameof(Gender));
                gender = value.Trim();
            }
        }

        public Animal()
        {
            age = 1;
            weight = 1.0;
            gender = "Невідомо";
        }

        public Animal(int age, string gender)
        {
            Age = age;
            Gender = gender;
            weight = 1.0;
        }

        public Animal(int age, double weight, string gender)
        {
            Age = age;
            Weight = weight;
            Gender = gender;
        }

        public Animal(Animal other)
        {
            if (other == null)
                throw new ArgumentNullException(nameof(other));

            age = other.age;
            weight = other.weight;
            gender = other.gender;
        }

        public void ChangeAge(int deltaYears)
        {
            int newAge = age + deltaYears;
            if (newAge < 0)
                throw new ArgumentOutOfRangeException(nameof(deltaYears), "Вік після зміни не може бути від'ємним.");
            age = newAge;
        }

        public void ChangeWeight(double deltaKg)
        {
            double newWeight = weight + deltaKg;
            if (newWeight <= 0)
                throw new ArgumentOutOfRangeException(nameof(deltaKg), "Вага після зміни повинна бути більшою за 0.");
            weight = newWeight;
        }

        public virtual void ShowInfo()
        {
            Console.WriteLine($"[Тварина] Стать: {Gender}, Вік: {Age} р., Вага: {Weight:F2} кг");
        }

        public virtual bool IsEqualTo(Animal other)
        {
            if (other == null) return false;
            return age == other.age &&
                   Math.Abs(weight - other.weight) < 1e-6 &&
                   string.Equals(gender, other.gender, StringComparison.OrdinalIgnoreCase);
        }

        public override string ToString()
        {
            return $"{Gender}, вік: {Age} р., вага: {Weight:F2} кг";
        }
    }
}