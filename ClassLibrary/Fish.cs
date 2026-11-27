using ClassLibrary;
using System;
using System.Reflection;

namespace ClassLibrary
{
    public class Fish : Animal
    {
        private bool isOceanic; 

        public bool IsOceanic
        {
            get => isOceanic;
            set => isOceanic = value;
        }

        public string HabitatType => isOceanic ? "Океанічна" : "Прісноводна";

        public Fish() : base()
        {
            isOceanic = false;
        }

        public Fish(int age, string gender, bool isOceanic) : base(age, gender)
        {
            this.isOceanic = isOceanic;
        }

        public Fish(int age, double weight, string gender, bool isOceanic) : base(age, weight, gender)
        {
            this.isOceanic = isOceanic;
        }

        public Fish(Fish other) : base(other)
        {
            isOceanic = other.isOceanic;
        }

        public void ChangeHabitatType(bool oceanic)
        {
            isOceanic = oceanic;
        }

        public void ToggleHabitatType()
        {
            isOceanic = !isOceanic;
        }

        public override void ShowInfo()
        {
            Console.WriteLine($"[Риба] Тип: {HabitatType}, Стать: {Gender}, Вік: {Age} р., Вага: {Weight:F2} кг");
        }

        public bool IsEqualTo(Fish other)
        {
            if (other == null) return false;
            return base.IsEqualTo(other) && isOceanic == other.isOceanic;
        }

        public override string ToString()
        {
            return $"Риба ({HabitatType}): {base.ToString()}";
        }
    }
}