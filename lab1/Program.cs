using System;
using PersonLibrary;

namespace lab1
{
    /// <summary>
    /// Демонстрация работы классов Person и PersonList
    /// </summary>
    public static class Program
    {
        /// <summary>
        /// Точка входа программы
        /// </summary>
        public static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            // 3a. Создание двух списков, в каждом по три человека
            PersonList firstList = new PersonList();
            PersonList secondList = new PersonList();

            firstList.Add(new Person("Иван", "Иванов", 25, Gender.Male));
            firstList.Add(new Person("Мария", "Петрова", 30, Gender.Female));
            firstList.Add(new Person("Сергей", "Сидоров", 41, Gender.Male));

            secondList.Add(new Person("Анна", "Смирнова", 18, Gender.Female));
            secondList.Add(new Person("Дмитрий", "Кузнецов", 35, Gender.Male));
            secondList.Add(new Person("Елена", "Волкова", 52, Gender.Female));

            // 3b. Вывод содержимого каждого списка с подписями
            Console.WriteLine("Первый список:");
            Console.WriteLine(firstList.GetInfo());
            WaitAnyKey();

            Console.WriteLine("Второй список:");
            Console.WriteLine(secondList.GetInfo());
            WaitAnyKey();

            // 3c. Добавление нового человека в первый список
            firstList.Add(new Person("Пётр", "Орлов", 22, Gender.Male));
            Console.WriteLine("Первый список после добавления нового человека:");
            Console.WriteLine(firstList.GetInfo());
            WaitAnyKey();

            // 3d. Копирование второго человека из первого списка в конец второго
            Person copiedPerson = firstList.Get(1);
            secondList.Add(copiedPerson);
            Console.WriteLine("Второй человек первого списка добавлен в конец второго списка.");
            Console.WriteLine("Индексы одного и того же человека:");
            Console.WriteLine($"- в первом списке: {firstList.IndexOf(copiedPerson)}");
            Console.WriteLine($"- во втором списке: {secondList.IndexOf(copiedPerson)}");
            Console.WriteLine();
            Console.WriteLine("Второй список после добавления:");
            Console.WriteLine(secondList.GetInfo());
            WaitAnyKey();

            // 3e. Удаление второго человека из первого списка
            firstList.RemoveAt(1);
            Console.WriteLine("Второй человек удален из первого списка.");
            Console.WriteLine("Но он остался во втором списке (это один и тот же объект):");
            Console.WriteLine($"- индекс во втором списке: {secondList.IndexOf(copiedPerson)}");
            Console.WriteLine();
            Console.WriteLine("Первый список после удаления:");
            Console.WriteLine(firstList.GetInfo());
            WaitAnyKey();

            // 3f. Очистка второго списка
            secondList.Clear();
            Console.WriteLine("Второй список очищен.");
            Console.WriteLine($"Количество людей во втором списке: {secondList.Count}");
            WaitAnyKey();
        }

        /// <summary>
        /// Ожидание нажатия любой клавиши перед следующим шагом
        /// </summary>
        private static void WaitAnyKey()
        {
            Console.WriteLine("Нажмите любую клавишу, чтобы продолжить...");
            Console.ReadKey(true);
            Console.Clear();
        }
    }
}
