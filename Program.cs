using System;
using System.Collections.Generic;
using System.Threading;

namespace ProducerConsumer
{
    class Program
    {
        private static Semaphore onlyOneAtATime;
        private static Semaphore hasFreePlaces;
        private static Semaphore hasSomething;

        private static List<string> storage = new List<string>();
        private static int storageSize;

        static void Main(string[] args)
        {
            Starter(
                storageSizeParam: 5,
                producersCount: 3,
                consumersCount: 4,
                totalItems: 21
            );
            Console.ReadKey();
        }

        private static void Starter(int storageSizeParam, int producersCount, int consumersCount, int totalItems)
        {
            storageSize = storageSizeParam;

            int basePerProducer = totalItems / producersCount;
            int remainderPerProducer = totalItems % producersCount;

            int basePerConsumer = totalItems / consumersCount;
            int remainderPerConsumer = totalItems % consumersCount;

            onlyOneAtATime = new Semaphore(1, 1);
            hasFreePlaces = new Semaphore(storageSize, storageSize);
            hasSomething = new Semaphore(0, storageSize);

            Console.WriteLine($"Виробникiв: {producersCount}  |  Споживачiв: {consumersCount}");
            Console.WriteLine($"Склад: {storageSize} мiсця  |  Всього товарiв: {totalItems}");
            Console.WriteLine(" ");

            for (int i = 1; i <= producersCount; i++)
            {
                int producerPlan = CalculatePlan(i, producersCount, basePerProducer, remainderPerProducer);
                Console.WriteLine($"Виробник {i}: зробить {producerPlan} товарiв");
            }
            Console.WriteLine($"Разом виробники: {totalItems} товарiв");
            Console.WriteLine(" ");

            for (int i = 1; i <= consumersCount; i++)
            {
                int ConsumerPlan = CalculatePlan(i, consumersCount, basePerConsumer, remainderPerConsumer);

                Console.WriteLine($"Споживач {i}: вiзьме {ConsumerPlan} товарiв");
            }

            Console.WriteLine($"Разом споживачi: {totalItems} товарiв");
            Console.WriteLine(" ");

            for (int i = 1; i <= producersCount; i++)
            {
                int ProducerPlan = CalculatePlan(i, producersCount, basePerProducer, remainderPerProducer);
                Thread t = new Thread(Producer);
                t.Name = $"Виробник {i}";
                t.Start(ProducerPlan);
            }

            for (int i = 1; i <= consumersCount; i++)
            {
                int ConsumerPlan = CalculatePlan(i, consumersCount, basePerConsumer, remainderPerConsumer);
                Thread t = new Thread(Consumer);
                t.Name = $"Споживач {i}";
                t.Start(ConsumerPlan);
            }
        }

        private static int CalculatePlan(int index, int totalThreads, int baseAmount, int remainder)
        {
            if (index == totalThreads)
            {
                return baseAmount + remainder;
            }
            return baseAmount;
        }

        private static void Producer(object n)
        {
            int maxItems = (int)n;
            string name = Thread.CurrentThread.Name;

            for (int i = 0; i < maxItems; i++)
            {
                hasFreePlaces.WaitOne();
                onlyOneAtATime.WaitOne();

                storage.Add("item");
                Console.WriteLine($"[+] ПОКЛАВ  {name} склад: {storage.Count}/{storageSize}");

                onlyOneAtATime.Release();
                hasSomething.Release();

                Thread.Sleep(500);
            }
            Console.WriteLine($"{name} завершив — поклав усi {maxItems} товари");
        }

        private static void Consumer(object n)
        {
            int maxItems = (int)n;
            string name = Thread.CurrentThread.Name;

            for (int i = 0; i < maxItems; i++)
            {
                hasSomething.WaitOne();
                onlyOneAtATime.WaitOne();

                storage.RemoveAt(0);
                Console.WriteLine($"[-] ВЗЯВ    {name} склад: {storage.Count}/{storageSize}");

                onlyOneAtATime.Release();
                hasFreePlaces.Release();

                Thread.Sleep(1000);
            }
            Console.WriteLine($"{name} завершив — взяв усi {maxItems} товари");
        }
    }
}