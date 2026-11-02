using System;

namespace WinFormsHierarchyDemo
{
  
   
    public class State
    {
       
        public string Name { get; set; }
        public string Capital { get; set; }
        public long Population { get; set; }

       
        public State()
        {
            Name = "Неизвестное государство";
            Capital = "Неуказана";
            Population = 0;
        }

        public State(string name, string capital, long population)
        {
            Name = name;
            Capital = capital;
            Population = population;
        }

        public virtual string GetDetailedInfo()
        {
            return $"[Государство]\r\nНазвание: {Name}\r\nСтолица: {Capital}\r\nНаселение: {Population:N0} чел.";
        }

        public string GetShortCode()
        {
            return $"STATE-{Name.Substring(0, Math.Min(3, Name.Length)).ToUpper()}";
        }

     
        public virtual void UpdatePopulation(long newPopulation)
        {
            Population = newPopulation;
        }

        public virtual void UpdatePopulation(double percentageChange)
        {
            Population = (long)(Population * (1 + percentageChange / 100.0));
        }

        public override string ToString()
        {
            return $"{Name} (Государство)";
        }
    }

  
    public class Country : State
    {
        public double Area { get; set; }

        public Country() : base()
        {
            Area = 0;
        }

        public Country(string name, string capital, long population, double area)
            : base(name, capital, population)
        {
            Area = area;
        }

        public override string GetDetailedInfo()
        {
            return $"{base.GetDetailedInfo()}\r\n[Свойства страны]\r\nПлощадь: {Area:N0} кв. км";
        }

  
        public new string GetShortCode()
        {
            return $"CNTR-{Name.Substring(0, Math.Min(3, Name.Length)).ToUpper()}";
        }

        public override string ToString()
        {
            return $"{Name} (Страна)";
        }
    }

  
    public class Kingdom : Country
    {
        public string MonarchName { get; set; }

      
        public Kingdom() : base()
        {
            MonarchName = "Неизвестный монарх";
        }

        public Kingdom(string name, string capital, long population, double area, string monarchName)
            : base(name, capital, population, area)
        {
            MonarchName = monarchName;
        }

     
        public override string GetDetailedInfo()
        {
            return $"{base.GetDetailedInfo()}\r\n[Монархия]\r\nПравящий монарх: {MonarchName}";
        }

       
        public new string GetShortCode()
        {
            return $"KING-{Name.Substring(0, Math.Min(3, Name.Length)).ToUpper()}";
        }

        public override string ToString()
        {
            return $"{Name} (Королевство)";
        }
    }
}