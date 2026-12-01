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
                Console.WriteLine("3 - разобрать имя и фамилию из строки");
                Console.WriteLine("4 - проверить работу валидации");
                Console.WriteLine("5 - вывести всех людей");
                Console.WriteLine("0 - выход");
                Console.Write("Выберите пункт: ");

                string choice = Console.ReadLine().Trim();

                Console.WriteLine();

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
                    ParseFullName();
                }
                else if (choice == "4")
                {
                    DemoValidation();
                }
                else if (choice == "5")
                {
                    PrintAll();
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
        /// Демо пункта 3: разбор полного имени и фамилии из строки
        /// </summary>
        private static void ParseFullName()
        {
            Console.Write(
                "Введите имя и фамилию через пробел: ");
            string fullName = Console.ReadLine();

            int separatorIndex = fullName.IndexOf(' ');

            if (separatorIndex < 0)
            {
                Console.WriteLine(
                    "Нужно ввести имя и фамилию через пробел.");
                return;
            }

            string name =
                fullName.Substring(0, separatorIndex);
            string surname =
                fullName.Substring(separatorIndex + 1);

            try
            {
                PersonLibrary.Person person =
                    new PersonLibrary.Person(name, surname,
                        PersonLibrary.PersonValidator.MinAge,
                        PersonLibrary.Gender.Male);

                _people.Add(person);
                person.PrintInfo();
            }
            catch (ArgumentException exception)
            {
                Console.WriteLine(exception.Message);
            }
        }

        /// <summary>
        /// Демо работы валидации: корректные и некорректные данные
        /// </summary>
        private static void DemoValidation()
        {
            Console.WriteLine("1) Корректные данные:");
            TryCreatePerson("иван-огнеслав", "петров-водкин", 25,
                PersonLibrary.Gender.Male);

            Console.WriteLine();
            Console.WriteLine("2) Цифры в имени:");
            TryCreatePerson("Иван123", "Петров", 25,
                PersonLibrary.Gender.Male);

            Console.WriteLine();
            Console.WriteLine("3) Смешение алфавитов:");
            TryCreatePerson("Иван", "Smith", 25,
                PersonLibrary.Gender.Male);

            Console.WriteLine();
            Console.WriteLine("4) Пустая строка:");
            TryCreatePerson("   ", "Петров", 25,
                PersonLibrary.Gender.Male);

            Console.WriteLine();
            Console.WriteLine("5) Отрицательный возраст:");
            TryCreatePerson("Иван", "Петров", -5,
                PersonLibrary.Gender.Male);

            Console.WriteLine();
            Console.WriteLine("6) Возраст больше максимального:");
            TryCreatePerson("Иван", "Петров", 150,
                PersonLibrary.Gender.Male);
        }

        /// <summary>
        /// Попытка создать человека с выводом результата или ошибки
        /// </summary>
        /// <param name="name">Имя</param>
        /// <param name="surname">Фамилия</param>
        /// <param name="age">Возраст</param>
        /// <param name="gender">Пол</param>
        private static void TryCreatePerson(
            string name,
            string surname,
            int age,
            PersonLibrary.Gender gender)
        {
            try
            {
                PersonLibrary.Person person =
                    new PersonLibrary.Person(
                        name, surname, age, gender);

                person.PrintInfo();
            }
            catch (ArgumentOutOfRangeException exception)
            {
                Console.WriteLine(exception.Message
                    .Split('\n')[0]);
            }
            catch (ArgumentException exception)
            {
                Console.WriteLine(exception.Message);
            }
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
    }
}
