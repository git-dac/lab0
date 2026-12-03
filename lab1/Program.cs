using System;
using System.Collections.Generic;

namespace Lab1
{
    /// <summary>
    /// Точка входа в программу
    /// </summary>
    public static class Program
    {
        /// <summary>
        /// Список созданных людей
        /// </summary>
        private static readonly List<PersonLibrary.Person> _people =
            new List<PersonLibrary.Person>();

        /// <summary>
        /// Главная точка входа
        /// </summary>
        /// <param name="args">Аргументы командной строки</param>
        public static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("1 - ввести человека с клавиатуры");
                Console.WriteLine("2 - создать случайного человека");
                Console.WriteLine("3 - вывести всех людей");
                Console.WriteLine("4 - демонстрация работы со списками");
                Console.WriteLine("0 - выход");
                Console.Write("Выберите пункт: ");

                string choice = Console.ReadLine().Trim();

                Console.WriteLine();

                //TODO: switch-case
                if (choice == "1")
                {
                    AddFromConsole();
                }
                else if (choice == "2")
                {
                    AddRandom();
                }
                else if (choice == "3")
                {
                    PrintAll();
                }
                else if (choice == "4")
                {
                    DemoLists();
                }
                else if (choice == "0")
                {
                    break;
                }
                else
                {
                    Console.WriteLine("Нет такого пункта.");
                }
            }
        }

        /// <summary>
        /// Ввод человека с клавиатуры и добавление в список
        /// </summary>
        private static void AddFromConsole()
        {
            PersonLibrary.Person person =
                PersonLibrary.Person.ReadFromConsole();

            _people.Add(person);
            person.PrintInfo();
        }

        /// <summary>
        /// Создание случайного человека и добавление в список
        /// </summary>
        private static void AddRandom()
        {
            PersonLibrary.Person person =
                PersonLibrary.Person.GetRandomPerson();

            _people.Add(person);
            person.PrintInfo();
        }

        /// <summary>
        /// Вывод всех созданных людей
        /// </summary>
        private static void PrintAll()
        {
            if (_people.Count == 0)
            {
                Console.WriteLine("Список пуст.");
                return;
            }

            for (int i = 0; i < _people.Count; i++)
            {
                Console.WriteLine($"Человек №{i + 1}:");
                _people[i].PrintInfo();
            }
        }

        /// <summary>
        /// Демонстрация работы со списками персон
        /// </summary>
        private static void DemoLists()
        {
            List<PersonLibrary.Person> firstList =
                new List<PersonLibrary.Person>();
            List<PersonLibrary.Person> secondList =
                new List<PersonLibrary.Person>();

            Console.WriteLine("а) Создание двух списков по три человека");
            Console.WriteLine("(программно, случайными данными)");

            firstList.Add(PersonLibrary.Person.GetRandomPerson());
            firstList.Add(PersonLibrary.Person.GetRandomPerson());
            firstList.Add(PersonLibrary.Person.GetRandomPerson());

            secondList.Add(PersonLibrary.Person.GetRandomPerson());
            secondList.Add(PersonLibrary.Person.GetRandomPerson());
            secondList.Add(PersonLibrary.Person.GetRandomPerson());

            Console.ReadKey();

            Console.WriteLine();
            Console.WriteLine("б) Содержимое первого списка:");
            PrintList(firstList, "Список 1");

            Console.WriteLine();
            Console.WriteLine("Содержимое второго списка:");
            PrintList(secondList, "Список 2");

            Console.ReadKey();

            Console.WriteLine();
            Console.WriteLine("в) Добавление нового человека в первый список");

            firstList.Add(PersonLibrary.Person.GetRandomPerson());
            PrintList(firstList, "Список 1");

            Console.ReadKey();

            Console.WriteLine();
            Console.WriteLine("г) Копирование второго человека " +
                "из первого списка в конец второго");

            secondList.Add(firstList[1]);

            Console.WriteLine("Первый список:");
            PrintList(firstList, "Список 1");

            Console.WriteLine();
            Console.WriteLine("Второй список:");
            PrintList(secondList, "Список 2");

            Console.WriteLine();
            Console.WriteLine("Один и тот же человек в обоих списках:");
            Console.WriteLine($"Список 1, элемент 2: {firstList[1].GetInfo()}");
            Console.WriteLine($"Список 2, элемент 4: {secondList[3].GetInfo()}");

            Console.ReadKey();

            Console.WriteLine();
            Console.WriteLine("д) Удаление второго человека из первого списка");

            firstList.RemoveAt(1);

            Console.WriteLine("Первый список:");
            PrintList(firstList, "Список 1");

            Console.WriteLine();
            Console.WriteLine("Второй список:");
            PrintList(secondList, "Список 2");

            Console.WriteLine();
            Console.WriteLine("Человек из первого списка удалён," +
                " но во втором списке остался.");

            Console.ReadKey();

            Console.WriteLine();
            Console.WriteLine("е) Очистка второго списка");

            secondList.Clear();
            PrintList(secondList, "Список 2");
        }

        /// <summary>
        /// Вывод списка людей с подписью
        /// </summary>
        /// <param name="people">Список людей</param>
        /// <param name="title">Подпись списка</param>
        private static void PrintList(
            List<PersonLibrary.Person> people, string title)
        {
            Console.WriteLine(title);
            Console.WriteLine();

            for (int i = 0; i < people.Count; i++)
            {
                Console.WriteLine($"Человек №{i + 1}:");
                people[i].PrintInfo();
            }

            if (people.Count == 0)
            {
                Console.WriteLine("Список пуст.");
            }
        }
    }
}
