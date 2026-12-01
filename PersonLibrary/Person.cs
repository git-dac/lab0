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
        /// Чтение человека с клавиатуры
        /// </summary>
        /// <returns>Созданный человек</returns>
        public static Person ReadFromConsole()
        {
            Console.Write("Введите имя: ");
            string name = Console.ReadLine();

            Console.Write("Введите фамилию: ");
            string surname = Console.ReadLine();

            int age = ReadAge();

            Console.Write("Введите пол (м/ж): ");
            Gender gender = Console.ReadLine().ToLower() == "м"
                ? Gender.Male
                : Gender.Female;

            return new Person(name, surname, age, gender);
        }

        /// <summary>
        /// Вывод информации о человеке на экран
        /// </summary>
        public void PrintInfo()
        {
            Console.WriteLine(GetInfo());
        }

        /// <summary>
        /// Чтение возраста с клавиатуры с проверкой ввода числа
        /// </summary>
        /// <returns>Введенный возраст</returns>
        private static int ReadAge()
        {
            while (true)
            {
                Console.Write("Введите возраст: ");
                string input = Console.ReadLine();

                if (int.TryParse(input, out int age))
                {
                    return age;
                }

                Console.WriteLine("Возраст должен быть целым числом!");
            }
        }

        /// <summary>
        /// Генератор случайных чисел
        /// </summary>
        private static readonly Random _random = new Random();

        /// <summary>
        /// Список мужских имен
        /// </summary>
        private static readonly string[] _maleNames =
        {
            "Иван", "Сергей", "Дмитрий", "Алексей", "Пётр",
            "Николай", "Андрей", "Михаил", "Олег", "Борис"
        };

        /// <summary>
        /// Список женских имен
        /// </summary>
        private static readonly string[] _femaleNames =
        {
            "Анна", "Мария", "Елена", "Ольга", "Ирина",
            "Наталья", "Татьяна", "Светлана", "Юлия", "Ксения"
        };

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

            int age = _random.Next(1, 124);

            return new Person(name, surname, age, gender);
        }
    }
}
