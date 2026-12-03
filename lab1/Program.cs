using PersonLibrary;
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

                switch (choice)
                {
                    //TODO: RSDN
                    case "1":
                        {
                            AddFromConsole();
                            break;
                        }

                    case "2":
                        {
                            AddRandom();
                            break;
                        }

                    case "3":
                        {
                            PrintAll();
                            break;
                        }
                    case "4":
                    {
                        DemoLists();
                        break;
                    }
                    case "0":
                    {
                        return;
                    }
                    default:
                    {
                        Console.WriteLine("Нет такого пункта.");
                        break;
                    }
                }
            }
        }

        /// <summary>
        /// Ввод человека с клавиатуры и добавление в список
        /// </summary>
        private static void AddFromConsole()
        {

            PersonLibrary.Person person = ReadPerson();

            _people.Add(person);
            Console.WriteLine(person.GetInfo());
        }

        /// <summary>
        /// Создание случайного человека и добавление в список
        /// </summary>
        private static void AddRandom()
        {
            PersonLibrary.Person person =
                PersonLibrary.Person.GetRandomPerson();

            _people.Add(person);
            Console.WriteLine(person.GetInfo());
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
                Console.WriteLine(_people[i].GetInfo());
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
                Console.WriteLine(people[i].GetInfo());
            }

            if (people.Count == 0)
            {
                Console.WriteLine("Список пуст.");
            }
        }
        /// <summary>
        /// Чтение имени или фамилии с повторным вводом при ошибке
        /// </summary>
        /// <param name="fieldName">Что читаем (имя/фамилия)</param>
        /// <returns>Корректное имя или фамилия</returns>
        private static string ReadNameOrSurname(string fieldName)
        {
            while (true)
            {
                try
                {
                    Console.Write($"Введите {fieldName}: ");

                    return PersonLibrary.PersonValidator.Verificate(
                        Console.ReadLine(), fieldName);
                }
                catch (ArgumentException exception)
                {
                    Console.WriteLine(exception.Message);
                }
            }
        }

        /// <summary>
        /// Чтение возраста с посимвольным вводом цифр
        /// </summary>
        /// <returns>Корректный возраст</returns>
        private static int ReadAge()
        {
            while (true)
            {
                string input = string.Empty;

                Console.Write($"Введите возраст " +
                    $"({PersonLibrary.PersonValidator.MinAge}-" +
                    $"{PersonLibrary.PersonValidator.MaxAge}): ");

                while (true)
                {
                    ConsoleKeyInfo key = Console.ReadKey(true);

                    if (key.Key == ConsoleKey.Enter && input.Length > 0)
                    {
                        break;
                    }

                    if (key.Key == ConsoleKey.Backspace && input.Length > 0)
                    {
                        input = input.Substring(0, input.Length - 1);
                        Console.Write("\b \b");
                    }
                    else if (char.IsDigit(key.KeyChar) && input.Length < 3)
                    {
                        input += key.KeyChar;
                        Console.Write(key.KeyChar);
                    }
                }

                Console.WriteLine();

                int age = int.Parse(input);

                try
                {
                    PersonLibrary.PersonValidator.EnsureAge(age);

                    return age;
                }
                catch (ArgumentOutOfRangeException exception)
                {
                    Console.WriteLine(exception.Message.Split('\n')[0]);
                }
            }
        }
        /// <summary>
        /// Чтение человека с клавиатуры с повторным вводом при ошибке
        /// </summary>
        /// <returns>Созданный человек</returns>
        private static PersonLibrary.Person ReadPerson()
        {
            string name = ReadNameOrSurname("имя");

            string surname;
            while (true)
            {
                surname = ReadNameOrSurname("фамилию");

                if (PersonLibrary.PersonValidator.IsSameLanguage(name, surname))
                {
                    break;
                }

                Console.WriteLine(
                    "Имя и фамилия должны быть на одном языке. " +
                    "Введите фамилию заново.");
            }

            int age = ReadAge();
            PersonLibrary.Gender gender = ReadGender();

            return new PersonLibrary.Person(name, surname, age, gender);
        }


        /// <summary>
        /// Чтение пола с повторным вводом при ошибке
        /// </summary>
        /// <returns>Пол</returns>
        private static PersonLibrary.Gender ReadGender()
        {
            while (true)
            {
                Console.Write("Введите пол (м/ж): ");
                string input = Console.ReadLine().Trim().ToLower();

                if (input == "м")
                {
                    return PersonLibrary.Gender.Male;
                }

                if (input == "ж")
                {
                    return PersonLibrary.Gender.Female;
                }

                Console.WriteLine("Введите «м» или «ж».");
            }
        }
    }
}
