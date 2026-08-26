namespace ConsoleApp24;

using System.Collections.Generic;
using System.Threading;

class Container<T>
{
    private T value;

    public void Add(T item)
    {
        value = item;
    }

    public T Get()
    {
        return value;
    }
}

class Pair<TKey, TValue>
{
    public TKey Key { get; set; }
    public TValue Value { get; set; }

    public Pair(TKey key, TValue value)
    {
        Key = key;
        Value = value;
    }
}

class Repository<T>
{
    private List<T> items = new List<T>();

    public void Add(T item)
    {
        items.Add(item);
    }

    public List<T> GetAll()
    {
        return items;
    }
}

interface IRepository<T>
{
    void Add(T item);
    T Get(int index);
}

class MyRepository<T> : IRepository<T>
{
    private List<T> items = new List<T>();

    public void Add(T item)
    {
        items.Add(item);
    }

    public T Get(int index)
    {
        return items[index];
    }
}

class Product
{
    public string Name { get; set; }

    public Product(string name)
    {
        Name = name;
    }
}

class GenericExamples
{
    public static void Swap<T>(ref T first, ref T second)
    {
        T temp = first;
        first = second;
        second = temp;
    }

    public static T FindMax<T>(T first, T second) where T : IComparable<T>
    {
        if (first.CompareTo(second) > 0)
            return first;

        return second;
    }

    public static T StructExample<T>(T value) where T : struct
    {
        return value;
    }

    public static T ClassExample<T>(T value) where T : class
    {
        return value;
    }

    public static T CreateObject<T>() where T : new()
    {
        return new T();
    }

    public static T InterfaceExample<T>(T value) where T : IDisposable
    {
        return value;
    }

    public static T BaseClassExample<T>(T value) where T : Product
    {
        return value;
    }

    public static T MultipleConstraints<T>(T value)
        where T : Product, IDisposable, new()
    {
        return value;
    }
}

class SafeList<T>
{
    private List<T> items = new List<T>();

    public void Add(T item)
    {
        items.Add(item);
    }

    public T Get(int index)
    {
        if (index < 0 || index >= items.Count)
            return default(T);

        return items[index];
    }
}

interface IProducer<out T>
{
    T Get();
}

class Producer<T> : IProducer<T>
{
    private T value;

    public Producer(T value)
    {
        this.value = value;
    }

    public T Get()
    {
        return value;
    }
}

interface IConsumer<in T>
{
    void Set(T value);
}

class Consumer<T> : IConsumer<T>
{
    public void Set(T value)
    {
        Console.WriteLine(value);
    }
}

class GenericCounter<T>
{
    public static int Count;

    public GenericCounter()
    {
        Count++;
    }
}

class StringCache : Container<string>
{
}

class CacheItem<T>
{
    public T Value { get; set; }
    public DateTime Expiration { get; set; }

    public CacheItem(T value, TimeSpan duration)
    {
        Value = value;
        Expiration = DateTime.Now.Add(duration);
    }
}

class Cache<TKey, TValue>
{
    private Dictionary<TKey, CacheItem<TValue>> data =
        new Dictionary<TKey, CacheItem<TValue>>();

    public void Add(TKey key, TValue value, TimeSpan expiration)
    {
        data[key] = new CacheItem<TValue>(value, expiration);
    }

    public TValue Get(TKey key)
    {
        if (!data.ContainsKey(key))
            return default(TValue);

        CacheItem<TValue> item = data[key];

        if (DateTime.Now >= item.Expiration)
        {
            data.Remove(key);
            return default(TValue);
        }

        return item.Value;
    }

    public void Remove(TKey key)
    {
        data.Remove(key);
    }

    public bool Contains(TKey key)
    {
        if (!data.ContainsKey(key))
            return false;

        if (DateTime.Now >= data[key].Expiration)
        {
            data.Remove(key);
            return false;
        }

        return true;
    }
}

class Program
{
    static void Main()
    {
        Container<int> container = new Container<int>();
        container.Add(100);

        Console.WriteLine("Container: " + container.Get());

        Pair<int, string> pair =
            new Pair<int, string>(1, "Ahmed");

        Console.WriteLine(
            "Pair: " + pair.Key + " - " + pair.Value);

        int a = 10;
        int b = 20;

        GenericExamples.Swap(ref a, ref b);

        Console.WriteLine("After Swap:");
        Console.WriteLine(a);
        Console.WriteLine(b);

        int maximum =
            GenericExamples.FindMax(50, 80);

        Console.WriteLine("Maximum: " + maximum);

        Console.WriteLine(
            "Default int: " +
            default(int));

        Console.WriteLine(
            "Default string: " +
            default(string));

        SafeList<string> safeList =
            new SafeList<string>();

        safeList.Add("One");
        safeList.Add("Two");

        Console.WriteLine(
            "SafeList valid: " +
            safeList.Get(0));

        Console.WriteLine(
            "SafeList invalid: " +
            safeList.Get(10));

        Producer<string> producer =
            new Producer<string>("Hello");

        IProducer<object> producerObject =
            producer;

        Console.WriteLine(
            "Covariance: " +
            producerObject.Get());

        Consumer<object> objectConsumer =
            new Consumer<object>();

        IConsumer<string> stringConsumer =
            objectConsumer;

        stringConsumer.Set("Contravariance");

        GenericCounter<int> counter1 =
            new GenericCounter<int>();

        GenericCounter<int> counter2 =
            new GenericCounter<int>();

        GenericCounter<string> counter3 =
            new GenericCounter<string>();

        Console.WriteLine(
            "Int Counter: " +
            GenericCounter<int>.Count);

        Console.WriteLine(
            "String Counter: " +
            GenericCounter<string>.Count);

        StringCache stringCache =
            new StringCache();

        stringCache.Add("Hello");

        Console.WriteLine(
            "Inherited Generic Class: " +
            stringCache.Get());

        Cache<int, string> cache =
            new Cache<int, string>();

        cache.Add(
            1,
            "Ahmed",
            TimeSpan.FromSeconds(10));

        Console.WriteLine(
            "Cache Contains: " +
            cache.Contains(1));

        Console.WriteLine(
            "Cache Value: " +
            cache.Get(1));

        cache.Remove(1);

        Console.WriteLine(
            "After Remove: " +
            cache.Contains(1));

        cache.Add(
            2,
            "Expired Data",
            TimeSpan.FromSeconds(1));

        Thread.Sleep(1500);

        Console.WriteLine(
            "Expired Item Exists: " +
            cache.Contains(2));
    }
}
