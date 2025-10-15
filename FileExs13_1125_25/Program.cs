// See https://aka.ms/new-console-template for more information
// 13.1.1
/*
int.TryParse(Console.ReadLine(), out int f);
Random random = new Random();
using (var fs = File.Create("file1"))
using (var bw = new BinaryWriter(fs))
    for(int i = 0; i < f; i++)
        bw.Write(random.Next(-100, 100));

using (var fs2 = File.Create("file2"))
using (var fs1 = File.OpenRead("file1"))
using (var br = new BinaryReader(fs1))
using (var bw = new BinaryWriter(fs2))
{
    for (int i = 0; i < f; i++)
    { 
        int num = br.ReadInt32();
        if (num % 2 == 0)
            bw.Write(num);
    }
}

using (var fs1 = File.OpenRead("file2"))
using (var br = new BinaryReader(fs1))
    while (fs1.Position < fs1.Length)
        Console.WriteLine(br.ReadInt32());
*/
// 13.1.5
/*
int.TryParse(Console.ReadLine(), out int f);
Random random = new Random();
using (var fs = File.Create("file1"))
using (var bw = new BinaryWriter(fs))
    for (int i = 0; i < f; i++)
        bw.Write(random.Next(0, 10));

// пример по ходу дела (получение числа из массива байт)
int sample = BitConverter.ToInt32(
    new byte[] { 1, 2, 3, 4 });

using (var fs1 = File.OpenRead("file1"))
using (var br = new BinaryReader(fs1))
using (var fs5 = File.Create("file5"))
using (var br5 = new BinaryReader(fs5))
using (var bw5 = new BinaryWriter(fs5))
{
    while (fs1.Position < fs1.Length)
    {
        int num = br.ReadInt32();
        // сдвиг к началу потока у второго файла
        fs5.Seek(0, SeekOrigin.Begin);
        // флажок - есть число в файле или нет
        bool exist = false;
        while (fs5.Position < fs5.Length)
        {
            if (br5.ReadInt32() == num)
            {   // если число в файле есть
                // ставим флажок и перестаем читать второй файл
                exist = true;
                break;
            }
        }
        // если флажок не поменялся
        // то пишем число, позиция будет в конце файла
        if (!exist)
            bw5.Write(num);
    }
}
// вывод чисел из второго файла
using (var fs1 = File.OpenRead("file5"))
using (var br = new BinaryReader(fs1))
    while (fs1.Position < fs1.Length)
        Console.WriteLine(br.ReadInt32());
*/
// 13.1.14
/*
int.TryParse(Console.ReadLine(), out int n);
Random random = new Random();
using (var fs = File.Create("file1"))
using (var bw = new BinaryWriter(fs))
    for (int i = 0; i < n; i++)
    {
        double write = random.Next(0, 10) * random.NextDouble();
        bw.Write(write);
        Console.WriteLine($"{i} = {write}");
    }

using (var fs1 = File.OpenRead("file1"))
using (var br = new BinaryReader(fs1))
{ 
    double first = br.ReadDouble();
    // сдвиг к концу файла
    fs1.Position = fs1.Length - 8;
    double second = br.ReadDouble();
    Console.WriteLine(first - second);
}*/

// 13.2.1
// создание файла bagazh:
int.TryParse(Console.ReadLine(), out int n);
Random random = new Random();
using (var fs = File.Create("bagazh"))
using (var bw = new BinaryWriter(fs))
    for (int i = 0; i < n; i++)
    {
        int num = random.Next(1, 10);    
        bw.Write(num);
        double write = random.Next(1, 5) * random.NextDouble();
        bw.Write(write);
        Console.WriteLine($"{num} = {write}");
    }
//a 
double.TryParse(Console.ReadLine(), out double m);
double totalAverageWeight = 0;
int totalCount = 0;

using (var fs1 = File.OpenRead("bagazh"))
using (var br = new BinaryReader(fs1))
{
    while (fs1.Position < fs1.Length)
    {
        totalCount += br.ReadInt32();
        totalAverageWeight += br.ReadDouble();
    }
}
// общая средняя масса одной вещи
totalAverageWeight = totalAverageWeight / totalCount;

using (var fs1 = File.OpenRead("bagazh"))
using (var br = new BinaryReader(fs1))
{
    while (fs1.Position < fs1.Length)
    {
        int count = br.ReadInt32();
        double weight = br.ReadDouble();
        double average = weight / count;
        if (Math.Abs(totalAverageWeight - average) <= m)
        {
            Console.WriteLine($"{count} = {weight}");
        }
    }
}

//б
// среднее кол-во вещей
int countHuman1 = 0;
int countHuman2 = 0;
double averageCount = totalCount / (double)n;
using (var fs1 = File.OpenRead("bagazh"))
using (var br = new BinaryReader(fs1))
{
    while (fs1.Position < fs1.Length)
    {
        int count = br.ReadInt32();
        //double weight = br.ReadDouble();
        // или
        fs1.Seek(8, SeekOrigin.Current);
        if (count > 2)
            countHuman1++;
        if (count > averageCount)
            countHuman2++;
    }
}
Console.WriteLine("Число пассажиров с 2 и более вещами: " + countHuman1);
Console.WriteLine("Число пассажиров с кол-вом вещей выше среднего: " + countHuman2);

// в
double.TryParse(Console.ReadLine(), out m);
using (var fs1 = File.OpenRead("bagazh"))
using (var br = new BinaryReader(fs1))
{
    while (fs1.Position < fs1.Length)
    {
        int count = br.ReadInt32();
        double weight = br.ReadDouble();
        if (count == 1 && weight < m)
        {
            Console.WriteLine("Есть пассажир с 1 вещью массой менее " + m);
            break;
        }
    }
}