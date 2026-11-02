using System;

public class MyCollection
{
    private int[] data; // внутреннее хранилище

    public MyCollection(int size)
    {
        if (size <= 0)
            throw new ArgumentException("Размер должен быть положительным.");
        data = new int[size];
    }

    // Индексатор
    public int this[int index]
    {
        get
        {
            if (index < 0 || index >= data.Length)
                throw new IndexOutOfRangeException("Индекс вне диапазона.");
            return data[index];
        }
        set
        {
            if (index < 0 || index >= data.Length)
                throw new IndexOutOfRangeException("Индекс вне диапазона.");
            data[index] = value;
        }

    }


 
    public int Length => data.Length; // свойство для длины
}

class Program
{
    static void Main()
    {
        try
        {
            MyCollection collection = new MyCollection(5);

            // Запись значений через индексатор
            for (int i = 0; i < collection.Length; i++)
                collection[i] = i * 10;

            // Чтение значений через индексатор
            for (int i = 0; i < collection.Length; i++)
                Console.WriteLine($"Элемент {i}: {collection[i]}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
        }
    }
}
