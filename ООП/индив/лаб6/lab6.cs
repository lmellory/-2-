using System;


public interface INamed { string Name { get; } }
public interface IOwnedByPlant { string PlantName { get; } }
public interface IManaged { string ManagerFullName { get; } }
public interface IEquipped { string[] EquipmentList { get; } }
public interface IProductProducer { string[] ProductsList { get; } }
public interface IStaffed { int WorkersCount { get; } }


public interface IReportable
{
    void DisplayDetails();
}

public interface ISummarizable
{
    void DisplayDetails();
}


public interface IWorkshop : INamed, IOwnedByPlant, IManaged, IEquipped, IProductProducer, IStaffed
{
}


public abstract class ProductionBase
{
    public string Location { get; set; } = "Главный корпус";

    public virtual string GetBaseInfo()
    {
        return $"Расположение: {Location}";
    }
}


public class Workshop : ProductionBase, IWorkshop, IReportable, ISummarizable, IComparable
{
    public string Name { get; }
    public string PlantName { get; }
    public string ManagerFullName { get; }
    public string[] EquipmentList { get; }
    public string[] ProductsList { get; }
    public int WorkersCount { get; }

    public Workshop(string name, string plantName, string managerFullName, string[] equipmentList, string[] productsList, int workersCount)
    {
        Name = name;
        PlantName = plantName;
        ManagerFullName = managerFullName;
        EquipmentList = equipmentList;
        ProductsList = productsList;
        WorkersCount = workersCount;
    }

    
    void IReportable.DisplayDetails()
    {
        Console.WriteLine($"[Отчет] Цех: {Name}, Завод: {PlantName}, Руководитель: {ManagerFullName}");
    }

    void ISummarizable.DisplayDetails()
    {
        Console.WriteLine($"[Сводка] Рабочих: {WorkersCount}, Единиц оборудования: {EquipmentList.Length}");
    }

    
    public string GetReportInfo()
    {
        IReportable rep = this;
        return $"[IReportable через кастинг] Цех '{Name}' на заводе '{PlantName}'";
    }

    public string GetSummaryInfo()
    {
        ISummarizable sum = this;
        return $"[ISummarizable через кастинг] Штат: {WorkersCount} чел., Изделий: {ProductsList.Length} видов";
    }

   
    public int CompareTo(object obj)
    {
        if (obj == null) return 1;
        if (obj is Workshop other)
        {
            return WorkersCount.CompareTo(other.WorkersCount);
        }
        throw new ArgumentException("Объект не является цехом");
    }
}


public class AutomatedWorkshop : ProductionBase, IWorkshop
{
    public string Name { get; }
    public string PlantName { get; }
    public string ManagerFullName { get; }
    public string[] EquipmentList { get; }
    public string[] ProductsList { get; }
    public int WorkersCount { get; }
    public int AutomationPercentage { get; }

    public AutomatedWorkshop(string name, string plantName, string managerFullName, string[] equipmentList, string[] productsList, int workersCount, int automationPercentage)
    {
        Name = name;
        PlantName = plantName;
        ManagerFullName = managerFullName;
        EquipmentList = equipmentList;
        ProductsList = productsList;
        WorkersCount = WorkersCount = workersCount;
        AutomationPercentage = automationPercentage;
    }

   
    public override string GetBaseInfo()
    {
        return $"{base.GetBaseInfo()} | Автоматизация: {AutomationPercentage}%";
    }
}