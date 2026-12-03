using System;

namespace PersonLibrary
{
    /// <summary>
    /// Класс хранения и обработки данных о человеке
    /// </summary>
    public class Person
    {
        /// <summary>
        /// Имя
        /// </summary>
        private string _name;

        /// <summary>
        /// Фамилия
        /// </summary>
        private string _surname;

        /// <summary>
        /// Возраст
        /// </summary>
        private int _age;

        /// <summary>
        /// Пол
        /// </summary>
        private Gender _gender;

        //TODO: remove
        /// <summary>
        /// Создает человека с данными по умолчанию
        /// </summary>
        public Person()
        {
        }

        /// <summary>
        /// Создает человека с заданными характеристиками
        /// </summary>
        /// <param name="name">Имя</param>
        /// <param name="surname">Фамилия</param>
        /// <param name="age">Возраст</param>
        /// <param name="gender">Пол</param>
        public Person(string name, string surname, int age, Gender gender)
        {
            Name = name;
            Surname = surname;
            Age = age;
            Gender = gender;
        }

        /// <summary>
        /// Имя человека
        /// </summary>
        public string Name
        {
            get
            {
                return _name;
            }
            set
            {
                _name = PersonValidator.Verificate(value, "Имя");
            }
        }

        /// <summary>
        /// Фамилия человека
        /// </summary>
        public string Surname
        {
            get
            {
                return _surname;
            }
            set
            {
                _surname = PersonValidator.Verificate(value, "Фамилия");
            }
        }

        /// <summary>
        /// Возраст человека
        /// </summary>
        public int Age
        {
            get
            {
                return _age;
            }
            set
            {
                PersonValidator.EnsureAge(value);
                _age = value;
            }
        }

        /// <summary>
        /// Пол человека
        /// </summary>
        public Gender Gender { get; set; }
        
        /// <summary>
        /// Формирование текстовой информации о человеке
        /// </summary>
        /// <returns>Строка с информацией о человеке</returns>
        public string GetInfo()
        {
            return $"- имя: {Name}\n" +
                   $"- фамилия: {Surname}\n" +
                   $"- возраст: {Age}\n" +
                   $"- пол: {Gender}\n";
        }

        /// <summary>
        /// Вывод информации о человеке на экран
        /// </summary>
        public void PrintInfo()
        {
            //TODO: remove
            Console.WriteLine(GetInfo());
        }

        //TODO: refactor
        /// <summary>
        /// Чтение человека с клавиатуры с повторным вводом при ошибке
        /// </summary>
        /// <returns>Созданный человек</returns>
        public static Person ReadFromConsole()
        {
            string name = ReadNameOrSurname("имя");
            string surname = ReadNameOrSurname("фамилию");
            int age = ReadAge();

            Gender gender;
            while (true)
            {
                Console.Write("Введите пол (м/ж): ");
                string input = Console.ReadLine().Trim().ToLower();

                if (input == "м")
                {
                    gender = Gender.Male;
                    break;
                }

                if (input == "ж")
                {
                    gender = Gender.Female;
                    break;
                }

                Console.WriteLine("Введите «м» или «ж».");
            }

            return new Person(name, surname, age, gender);
        }

        //TODO: refactor
        /// <summary>
        /// Чтение имени или фамилии с клавиатуры с повторным
        /// вводом при некорректных данных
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

                    return fieldName == "имя"
                        ? PersonValidator.Verificate(
                            Console.ReadLine(), "Имя")
                        : PersonValidator.Verificate(
                            Console.ReadLine(), "Фамилия");
                }
                catch (ArgumentException exception)
                {
                    Console.WriteLine(exception.Message);
                }
            }
        }

        /// <summary>
        /// Чтение возраста с клавиатуры без возможности ввода символов
        /// </summary>
        /// <returns>Введенный возраст</returns>
        private static int ReadAge()
        {
            string input = string.Empty;

            Console.Write($"Введите возраст " +
                $"({PersonValidator.MinAge}-{PersonValidator.MaxAge}): ");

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

            PersonValidator.EnsureAge(age);

            return age;
        }


        /// <summary>
        /// Генератор случайных чисел
        /// </summary>
        private static readonly Random _random = new Random();

        //TODO: refactor
        /// <summary>
        /// Список мужских имен
        /// </summary>
        private static readonly string[] _maleNames =
        {
            "Иван", "Сергей", "Дмитрий", "Алексей", "Пётр",
            "Николай", "Андрей", "Михаил", "Олег", "Борис"
        };

        //TODO: refactor
        /// <summary>
        /// Список женских имен
        /// </summary>
        private static readonly string[] _femaleNames =
        {
            "Анна", "Мария", "Елена", "Ольга", "Ирина",
            "Наталья", "Татьяна", "Светлана", "Юлия", "Ксения"
        };


        //TODO: refactor
        /// <summary>
        /// Список фамилий
        /// </summary>
        private static readonly string[] _surnames =
        {
            "Иванов", "Петров", "Сидоров", "Смирнов", "Кузнецов",
            "Волков", "Орлов", "Соколов", "Морозов", "Фёдоров"
        };

        /// <summary>
        /// Создание человека со случайными данными
        /// </summary>
        /// <returns>Случайный человек</returns>
        public static Person GetRandomPerson()
        {
            Gender gender = (Gender)_random.Next(2);

            string[] names = gender == Gender.Male
                ? _maleNames
                : _femaleNames;

            string name = names[_random.Next(names.Length)];

            string surname = gender == Gender.Male
                ? _surnames[_random.Next(_surnames.Length)]
                : _surnames[_random.Next(_surnames.Length)] + "а";

            int age = _random.Next(1, 110);

            return new Person(name, surname, age, gender);
        }
    }
}
