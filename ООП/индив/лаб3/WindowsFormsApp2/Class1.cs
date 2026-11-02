using System;
using System.Collections.Generic;

namespace WindowsFormsApp2
{
    public abstract class Item
    {
        public string Name { get; }
        public string Article { get; }

        protected Item(string name, string article)
        {
            Name = name;
            Article = article;
        }

        public override string ToString() => $"{Name} [{Article}]";
    }

    public class Supplier
    {
        private string _name;
        public string Name
        {
            get { return _name; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Название поставщика не может быть пустым");
                _name = value;
            }
        }
        public string Phone { get; set; }

        public Supplier(string name, string phone)
        {
            Name = name;
            Phone = phone;
        }

        public override string ToString() => $"{Name} ({Phone})";
    }

    public class Part : Item
    {
        public Supplier Supplier { get; set; }

        public Part(string name, string article, Supplier supplier)
            : base(name, article)
        {
            Supplier = supplier;
        }
    }

    public class Worker
    {
        public string FullName { get; }
        public string Position { get; set; }

        public Worker(string fullName, string position)
        {
            FullName = fullName;
            Position = position;
        }

        public override string ToString() => $"{FullName} — {Position}";
    }

    public class BomLine
    {
        public Part Part { get; }

        private int _quantity;
        public int Quantity
        {
            get { return _quantity; }
            set
            {
                if (value <= 0)
                    throw new ArgumentOutOfRangeException("value", "Количество должно быть больше 0");
                _quantity = value;
            }
        }

        public BomLine(Part part, int quantity)
        {
            Part = part;
            Quantity = quantity;
        }
    }

    public class Product : Item
    {
        public List<BomLine> Composition { get; } = new List<BomLine>();

        public Product(string name, string article) : base(name, article) { }

        public void AddPart(Part part, int quantity)
        {
            Composition.Add(new BomLine(part, quantity));
        }

        // индексатор: строка состава по артикулу комплектующего
        public BomLine this[string partArticle]
        {
            get
            {
                foreach (BomLine line in Composition)
                    if (line.Part.Article == partArticle) return line;
                return null;
            }
        }
    }

    public class Workshop
    {
        public string Name { get; }
        private List<Product> products = new List<Product>();
        private List<Worker> workers = new List<Worker>();
        private List<Part> parts = new List<Part>();

        public Workshop(string name) { Name = name; }

        public void AddProduct(Product p) { products.Add(p); }
        public void AddWorker(Worker w) { workers.Add(w); }
        public void AddPart(Part p) { parts.Add(p); }

        // индексатор: изделие по артикулу, null если нет
        public Product this[string article]
        {
            get
            {
                foreach (Product p in products)
                    if (p.Article == article) return p;
                return null;
            }
        }

        public List<Product> GetProducts() { return new List<Product>(products); }
        public List<Worker> GetWorkers() { return new List<Worker>(workers); }

        public List<(Part Part, int Quantity)> GetComposition(string productArticle)
        {
            Product product = this[productArticle];
            if (product == null)
                throw new KeyNotFoundException("Изделие не найдено: " + productArticle);

            var result = new List<(Part, int)>();
            foreach (BomLine line in product.Composition)
                result.Add((line.Part, line.Quantity));
            return result;
        }

        public List<Supplier> GetSuppliers()
        {
            var result = new List<Supplier>();
            foreach (Part part in parts)
                if (!result.Contains(part.Supplier))
                    result.Add(part.Supplier);
            return result;
        }

        public void ChangePosition(string fullName, string position)
        {
            foreach (Worker w in workers)
                if (w.FullName == fullName) { w.Position = position; return; }
            throw new KeyNotFoundException("Работник не найден: " + fullName);
        }

        public void ChangeQuantity(string productArticle, string partArticle, int quantity)
        {
            Product product = this[productArticle];
            if (product == null) throw new KeyNotFoundException("Изделие не найдено");
            BomLine line = product[partArticle];
            if (line == null) throw new KeyNotFoundException("Комплектующего нет в изделии");
            line.Quantity = quantity;
        }
    }

    public static class SampleData
    {
        public static Workshop Create()
        {
            var electro = new Supplier("Электро", "+373 533 00000");
            var bolt = new Part("Болт М6", "B-06", electro);
            var body = new Product("Корпус", "K-1");
            body.AddPart(bolt, 4);

            var workshop = new Workshop("Цех №1");
            workshop.AddPart(bolt);
            workshop.AddProduct(body);
            workshop.AddWorker(new Worker("Иванов И.И.", "Токарь"));
            return workshop;
        }
    }

    public static class Tests
    {
        private static void Check(List<string> log, bool condition, string title)
        {
            log.Add((condition ? "OK   " : "FAIL ") + title);
        }

        public static List<string> Run()
        {
            var log = new List<string>();
            Workshop workshop = SampleData.Create();

            var composition = workshop.GetComposition("K-1");
            Check(log, composition.Count == 1 && composition[0].Quantity == 4, "Состав изделия K-1");

            workshop.ChangePosition("Иванов И.И.", "Мастер");
            Check(log, workshop.GetWorkers()[0].Position == "Мастер", "Смена должности");

            bool caught = false;
            try { workshop.ChangeQuantity("K-1", "B-06", 0); }
            catch (ArgumentOutOfRangeException) { caught = true; }
            Check(log, caught, "Количество 0 отклоняется");

            caught = false;
            try { workshop.GetComposition("нет"); }
            catch (KeyNotFoundException) { caught = true; }
            Check(log, caught, "Несуществующее изделие");

            Check(log, workshop.GetSuppliers().Count == 1, "Поставщики без дублей");
            return log;
        }
    }
}