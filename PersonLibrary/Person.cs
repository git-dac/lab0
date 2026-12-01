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
                _name = value;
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
                _surname = value;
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
    }
}
