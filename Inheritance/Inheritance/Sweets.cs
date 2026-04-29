using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inheritance
{
    public class Sweet
    {
        public static Random rnd = new Random();
        public int Weight = 0;

        public virtual String GetInfo()
        {
            var str = String.Format("\nВес: {0}", this.Weight);
            return str;
        }
    }

    public enum ChocolateType { dark, milk };

    public class Chocolate : Sweet
    {
        public int TilesCount = 0;
        public bool Filling = false;
        public ChocolateType type = ChocolateType.dark;

        public override String GetInfo()
        {
            var str = "Шоколадка";
            str += base.GetInfo();
            str += String.Format("\nКоличество плиток: {0}", this.TilesCount);
            str += String.Format("\nНаличие начинки: {0}", this.Filling);
            str += String.Format("\nТип: {0}", this.type);
            return str;
        }

        public static Chocolate Generate()
        {
            return new Chocolate
            {
                Weight = rnd.Next() % 300,
                TilesCount = 5 + rnd.Next() % 20,
                Filling = rnd.Next() % 2 == 0,
                type = (ChocolateType)rnd.Next(2)
            };
        }
    }

    public enum BakeryType { bun, pie, cheesecake };

    public class Bakery : Sweet
    {
        public BakeryType type = BakeryType.bun;
        public int EnergyValue = 0;

        public override String GetInfo()
        {
            var str = "Выпечка";
            str += base.GetInfo();
            str += String.Format("\nТип: {0}", this.type);
            str += String.Format("\nЭнергетическая ценность: {0}", this.EnergyValue);
            return str;
        }

        public static Bakery Generate()
        {
            return new Bakery
            {
                Weight = rnd.Next() % 300,
                EnergyValue = rnd.Next() % 100,
                type = (BakeryType)rnd.Next(3)
            };
        }
    }

    public enum FruitType { apple, orange, banana, peach };

    public class Fruit : Sweet
    {
        public int Ripeness = 0;
        public FruitType type = FruitType.apple;

        public override String GetInfo()
        {
            var str = "Фрукт";
            str += base.GetInfo();
            str += String.Format("\nВид фрукта: {0}", this.type);
            str += String.Format("\nСпелость: {0}", this.Ripeness);
            return str;
        }

        public static Fruit Generate()
        {
            return new Fruit
            {
                Weight = rnd.Next() % 300,
                Ripeness = rnd.Next() % 100,
                type = (FruitType)rnd.Next(4)
            };
        }
    }
}