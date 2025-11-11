using System;
using System.Collections.Generic;

public class Program
{
    private const int TABLE_SIZE = 100;
    private const int NUM_KEYS = 100;

    public static void Main(string[] args)
    {
        // 1. 100 adet rastgele ve benzersiz anahtar üretelim
        Random random = new Random();
        List<int> keys = new List<int>();
        // Not: 100'lük tabloya 100 eleman eklemek probing yöntemlerini zorlayabilir.
        // Bu, çakışmaların nasıl çalıştığını göstermek için iyi bir test durumudur.
        // Daha geniş bir aralıktan sayı üretmek çakışma sayısını artırır.
        for (int i = 0; i < NUM_KEYS; i++)
        {
            // Benzersiz olmasını garantilemek için basit bir kontrol
            int newKey;
            do
            {
                newKey = random.Next(1, 1000); // 1-999 arası rastgele sayılar
            } while (keys.Contains(newKey));
            keys.Add(newKey);
        }

        Console.WriteLine($"Eklenecek {NUM_KEYS} adet rastgele anahtar üretildi.");
        Console.WriteLine("-------------------------------------------------");

        // 2. Üç farklı Hash Tablosu oluşturalım
        var chainingTable = new ChainingHashTable(TABLE_SIZE);
        var linearProbingTable = new LinearProbingHashTable(TABLE_SIZE);
        var quadraticProbingTable = new QuadraticProbingHashTable(TABLE_SIZE);

        // 3. Anahtarları her bir tabloya ekleyelim
        foreach (int key in keys)
        {
            chainingTable.Insert(key);
            linearProbingTable.Insert(key);
            quadraticProbingTable.Insert(key);
        }

        // 4. Sonuçları yazdıralım
        Console.WriteLine("\n--- Yöntem 1: Chaining (Zincirleme) ---");
        chainingTable.Display();

        Console.WriteLine("\n--- Yöntem 2: Linear Probing (Doğrusal Sondalama) ---");
        linearProbingTable.Display();

        Console.WriteLine("\n--- Yöntem 3: Quadratic Probing (Karesel Sondalama) ---");
        quadraticProbingTable.Display();
    }
}

// Hash Fonksiyonu: Division (Bölme) Metodu
// Çakışma Çözümü: Chaining (Zincirleme)
public class ChainingHashTable
{
    private readonly int _size;
    private readonly List<int>[] _table;

    public ChainingHashTable(int size)
    {
        _size = size;
        _table = new List<int>[_size];
        for (int i = 0; i < _size; i++)
        {
            _table[i] = new List<int>();
        }
    }

    private int Hash(int key)
    {
        return key % _size;
    }

    public void Insert(int key)
    {
        int index = Hash(key);
        _table[index].Add(key);
    }

    public void Display()
    {
        for (int i = 0; i < _size; i++)
        {
            if (_table[i].Count > 0)
            {
                Console.Write($"Index {i}: ");
                foreach (var key in _table[i])
                {
                    Console.Write(key + " -> ");
                }
                Console.WriteLine("NULL");
            }
        }
    }
}

// Çakışma Çözümü: Linear Probing (Doğrusal Sondalama)
public class LinearProbingHashTable
{
    private readonly int _size;
    private readonly int?[] _table;

    public LinearProbingHashTable(int size)
    {
        _size = size;
        _table = new int?[_size]; // Nullable int dizisi, boş gözleri null ile temsil eder
    }

    private int Hash(int key)
    {
        return key % _size;
    }

    public void Insert(int key)
    {
        int index = Hash(key);
        int originalIndex = index;

        while (_table[index] != null)
        {
            index = (index + 1) % _size;
            // Tüm tablo dolduysa ve başa döndüysek döngüden çık
            if (index == originalIndex)
            {
                Console.WriteLine("HATA: Tablo dolu! " + key + " eklenemedi.");
                return;
            }
        }
        _table[index] = key;
    }

    public void Display()
    {
        for (int i = 0; i < _size; i++)
        {
            if (_table[i] != null)
            {
                Console.WriteLine($"Index {i}: {_table[i]}");
            }
            else
            {
                Console.WriteLine($"Index {i}: ---");
            }
        }
    }
}

// Çakışma Çözümü: Quadratic Probing (Karesel Sondalama)
public class QuadraticProbingHashTable
{
    private readonly int _size;
    private readonly int?[] _table;

    public QuadraticProbingHashTable(int size)
    {
        _size = size;
        _table = new int?[_size];
    }

    private int Hash(int key)
    {
        return key % _size;
    }

    public void Insert(int key)
    {
        int index = Hash(key);

        if (_table[index] == null)
        {
            _table[index] = key;
            return;
        }

        int i = 1;
        int newIndex = (index + i * i) % _size;

        // Boş yer ararken sonsuz döngüye girmemek için deneme sayısını sınırlayalım
        int attemptCount = 0;
        while (_table[newIndex] != null)
        {
            i++;
            newIndex = (index + i * i) % _size;

            attemptCount++;
            if (attemptCount > _size)
            {
                Console.WriteLine("HATA: Tablo dolu veya döngü oluştu! " + key + " eklenemedi.");
                return;
            }
        }
        _table[newIndex] = key;
    }

    public void Display()
    {
        for (int i = 0; i < _size; i++)
        {
            if (_table[i] != null)
            {
                Console.WriteLine($"Index {i}: {_table[i]}");
            }
            else
            {
                Console.WriteLine($"Index {i}: ---");
            }
        }
    }
}