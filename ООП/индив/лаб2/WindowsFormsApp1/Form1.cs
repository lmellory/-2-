using System.Collections.Generic;

namespace ShipCatalogApp
{
    public class Ship
    {
        public string Name { get; set; }
        public int Year { get; set; }
        public string Place { get; set; }
        public double Displacement { get; set; }
        public string ShipType { get; set; }
        public string Port { get; set; }
        public double CargoCapacity { get; set; }
        public Dictionary<string, int> Passengers { get; set; }
        public double FuelEco { get; set; }
        public double FuelMax { get; set; }
        public double FuelReserve { get; set; }

        public Ship(string name, int year, string place, double displacement, string shipType,
                    string port, double cargoCapacity, int p1, int p2, int p3,
                    double fuelEco, double fuelMax, double fuelReserve)
        {
            Name = name;
            Year = year;
            Place = place;
            Displacement = displacement;
            ShipType = shipType;
            Port = port;
            CargoCapacity = cargoCapacity;
            Passengers = new Dictionary<string, int> { { "1st", p1 }, { "2nd", p2 }, { "3rd", p3 } };
            FuelEco = fuelEco;
            FuelMax = fuelMax;
            FuelReserve = fuelReserve;
        }

        public double CalculateTripCost(double distance, double fuelPrice, string mode = "eco", double speedKmH = 20)
        {
            double hours = distance / speedKmH;
            double days = hours / 24;
            double dailyFuel = (mode == "eco") ? FuelEco : FuelMax;
            return dailyFuel * days * fuelPrice;
        }
    }

    public class ShipRepository
    {
        private List<Ship> ships;

       
        public ShipRepository()
        {
            ships = new List<Ship>
        {
            new Ship("Победа", 2015, "Санкт-Петербург", 12000, "Пассажирский", "Санкт-Петербург", 500, 50, 150, 300, 10, 18, 200),
            new Ship("Океан", 2018, "Гданьск", 15000, "Грузопассажирский", "Владивосток", 2500, 20, 50, 100, 12, 22, 250),
            new Ship("Морской Волк", 2010, "Херсон", 8000, "Грузовой", "Новороссийск", 5000, 0, 0, 0, 8, 14, 150),
            new Ship("Аврора", 2012, "Николаев", 10000, "Пассажирский", "Сочи", 300, 100, 200, 400, 11, 19, 220),
            new Ship("Северный", 2019, "Выборг", 6000, "Танкер", "Мурманск", 4500, 0, 0, 0, 7, 13, 130),
            new Ship("Альбатрос", 2016, "Керчь", 9500, "Пассажирский", "Севастополь", 400, 40, 100, 250, 9, 16, 180),
            new Ship("Бриз", 2020, "Робертсон", 11000, "Контейнеровоз", "Калининград", 6000, 0, 0, 0, 13, 23, 300),
            new Ship("Шторм", 2014, "Санкт-Петербург", 13000, "Ледокол", "Архангельск", 2000, 10, 20, 30, 15, 25, 400),
            new Ship("Меридиан", 2017, "Гданьск", 14000, "Грузопассажирский", "Владивосток", 3000, 30, 70, 150, 11, 20, 240),
            new Ship("Нептун", 2021, "Николаев", 16000, "Круизный лайнер", "Санкт-Петербург", 1000, 200, 300, 500, 14, 24, 350)
        };
        }

        
        public Ship this[int index]
        {
            get
            {
                return ships[index];
            }
            set
            {
                ships[index] = value;
            }
        }

       
        public int Count
        {
            get
            {
                return ships.Count;
            }
        }

        public Ship FindByName(string name)
        {
            for (int i = 0; i < ships.Count; i++)
            {
                if (ships[i].Name == name)
                {
                    return ships[i];
                }
            }

            return null;
        }
        public static List<Ship> GetDatabase()
        {
            ShipRepository repository = new ShipRepository();
            return repository.ships;
        }
    }
}