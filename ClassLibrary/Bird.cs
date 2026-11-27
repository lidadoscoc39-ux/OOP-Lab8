using ClassLibrary;
using System;
using System.Reflection;

namespace ClassLibrary
{
    public class Bird : Animal
    {
        private bool canFly; 
        public bool CanFly
        {
            get => canFly;
            set => canFly = value;
        }

        public string FlightStatus => canFly ? "Літає" : "Не літає";

        public Bird() : base()
        {
            canFly = true;
        }

        public Bird(int age, string gender, bool canFly) : base(age, gender)
        {
            this.canFly = canFly;
        }

        public Bird(int age, double weight, string gender, bool canFly) : base(age, weight, gender)
        {
            this.canFly = canFly;
        }

        public Bird(Bird other) : base(other)
        {
            canFly = other.canFly;
        }

        public void ChangeFlightAbility(bool flying)
        {
            canFly = flying;
        }

        public void ToggleFlightAbility()
        {
            canFly = !canFly;
        }

        public override void ShowInfo()
        {
            Console.WriteLine($"[Птах] Здатність до польоту: {FlightStatus}, Стать: {Gender}, Вік: {Age} р., Вага: {Weight:F2} кг");
        }

        public bool IsEqualTo(Bird other)
        {
            if (other == null) return false;
            return base.IsEqualTo(other) && canFly == other.canFly;
        }

        public override string ToString()
        {
            return $"Птах ({FlightStatus}): {base.ToString()}";
        }
    }
}