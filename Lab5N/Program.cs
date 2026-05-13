using System;
using System.Collections.Generic;
using System.Linq;

namespace WeaponDecoratorFacade
{
    abstract class Weapon
    {
        protected string description = "Unknown Weapon";

        public virtual string GetDescription()
        {
            return description;
        }

        public abstract double Cost();
        public abstract double Weight();
        public abstract int Range();
        public abstract int Damage();

        public override string ToString()
        {
            return $"{GetDescription()}\n" +
                   $"Ціна: {Cost()}$\n" +
                   $"Вага: {Weight()} кг\n" +
                   $"Дальність: {Range()} м\n" +
                   $"Сила ураження: {Damage()}\n";
        }
    }

    class AssaultRifle : Weapon
    {
        public AssaultRifle()
        {
            description = "Автомат";
        }

        public override double Cost() => 1500;
        public override double Weight() => 4.0;
        public override int Range() => 500;
        public override int Damage() => 80;
    }

    class Pistol : Weapon
    {
        public Pistol()
        {
            description = "Пістолет";
        }

        public override double Cost() => 700;
        public override double Weight() => 1.2;
        public override int Range() => 100;
        public override int Damage() => 40;
    }

    class SniperRifle : Weapon
    {
        public SniperRifle()
        {
            description = "Автоматична гвинтівка";
        }

        public override double Cost() => 3000;
        public override double Weight() => 6.5;
        public override int Range() => 1200;
        public override int Damage() => 150;
    }

    abstract class AccessoryDecorator : Weapon
    {
        protected Weapon weapon;
    }

    class Scope : AccessoryDecorator
    {
        public Scope(Weapon weapon)
        {
            this.weapon = weapon;
        }

        public override string GetDescription()
        {
            return weapon.GetDescription() + ", Приціл";
        }

        public override double Cost() => weapon.Cost() + 300;
        public override double Weight() => weapon.Weight() + 0.8;
        public override int Range() => weapon.Range() + 200;
        public override int Damage() => weapon.Damage();
    }

    class Silencer : AccessoryDecorator
    {
        public Silencer(Weapon weapon)
        {
            this.weapon = weapon;
        }

        public override string GetDescription()
        {
            return weapon.GetDescription() + ", Глушник";
        }

        public override double Cost() => weapon.Cost() + 250;
        public override double Weight() => weapon.Weight() + 0.5;
        public override int Range() => weapon.Range();
        public override int Damage() => weapon.Damage() + 10;
    }

    class NightVision : AccessoryDecorator
    {
        public NightVision(Weapon weapon)
        {
            this.weapon = weapon;
        }

        public override string GetDescription()
        {
            return weapon.GetDescription() + ", Нічне бачення";
        }

        public override double Cost() => weapon.Cost() + 500;
        public override double Weight() => weapon.Weight() + 1.0;
        public override int Range() => weapon.Range() + 100;
        public override int Damage() => weapon.Damage();
    }

    class WeaponFacade
    {
        private List<Weapon> arsenal = new List<Weapon>();

        public Weapon CreateWeapon()
        {
            Console.WriteLine("Оберіть зброю:");
            Console.WriteLine("1 - Автомат");
            Console.WriteLine("2 - Пістолет");
            Console.WriteLine("3 - Автоматична гвинтівка");

            int choose = Convert.ToInt32(Console.ReadLine());

            Weapon weapon = null;

            switch (choose)
            {
                case 1:
                    weapon = new AssaultRifle();
                    break;

                case 2:
                    weapon = new Pistol();
                    break;

                case 3:
                    weapon = new SniperRifle();
                    break;
            }

            return weapon;
        }

        public Weapon AddAccessories(Weapon weapon)
        {
            bool flag = true;

            while (flag)
            {
                Console.WriteLine("\nДодати аксесуар:");
                Console.WriteLine("1 - Приціл");
                Console.WriteLine("2 - Глушник");
                Console.WriteLine("3 - Нічне бачення");
                Console.WriteLine("0 - Завершити");

                int choose = Convert.ToInt32(Console.ReadLine());

                switch (choose)
                {
                    case 1:
                        weapon = new Scope(weapon);
                        break;

                    case 2:
                        weapon = new Silencer(weapon);
                        break;

                    case 3:
                        weapon = new NightVision(weapon);
                        break;

                    case 0:
                        flag = false;
                        break;
                }

                if (weapon.Weight() > 10)
                {
                    Console.WriteLine("\nПеревищено допустиму вагу!");
                    Console.WriteLine("Останній аксесуар не рекомендується.");
                }
            }

            return weapon;
        }

        public void AddToArsenal(Weapon weapon)
        {
            arsenal.Add(weapon);
        }

        public void ShowArsenal()
        {
            Console.WriteLine("\n===== АРСЕНАЛ =====");

            foreach (var weapon in arsenal)
            {
                Console.WriteLine(weapon);
            }
        }

        public void ShowMostExpensive()
        {
            if (arsenal.Count == 0)
                return;

            Weapon maxWeapon = arsenal.OrderByDescending(w => w.Cost()).First();

            Console.WriteLine("\n===== НАЙДОРОЖЧИЙ КОМПЛЕКТ =====");
            Console.WriteLine(maxWeapon);
        }
    }

    class Program
    {

        static void Main(string[] args)
        {
            WeaponFacade facade = new WeaponFacade();

            bool work = true;

            while (work)
            {
                Console.WriteLine("\n1 - Створити комплект зброї");
                Console.WriteLine("2 - Показати арсенал");
                Console.WriteLine("3 - Найдорожчий комплект");
                Console.WriteLine("0 - Вихід");

                int choose = Convert.ToInt32(Console.ReadLine());

                switch (choose)
                {
                    case 1:
                        Weapon weapon = facade.CreateWeapon();
                        weapon = facade.AddAccessories(weapon);

                        facade.AddToArsenal(weapon);

                        Console.WriteLine("\nКомплект створено!");
                        Console.WriteLine(weapon);

                        break;

                    case 2:
                        facade.ShowArsenal();
                        break;

                    case 3:
                        facade.ShowMostExpensive();
                        break;

                    case 0:
                        work = false;
                        break;
                }
            }

            Console.ReadKey();
        }
    }
}