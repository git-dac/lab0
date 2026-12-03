using System;
using System.Collections.Generic;
using System.Text;

namespace PersonLibrary
{
    /// <summary>
    /// Класс списка людей
    /// </summary>
    public class PersonList
    {
        //TODO: refactor
        /// <summary>
        /// Хранилище списка людей
        /// </summary>
        private readonly List<Person> _persons;

        /// <summary>
        /// Создает пустой список людей
        /// </summary>
        public PersonList()
        {
            _persons = new List<Person>();
        }

        /// <summary>
        /// Количество людей в списке
        /// </summary>
        public int Count
        {
            get
            {
                return _persons.Count;
            }
        }

        /// <summary>
        /// Дополнение списка новым человеком
        /// </summary>
        /// <param name="person">Добавляемый человек</param>
        public void Add(Person person)
        {
            if (person == null)
            {
                throw new ArgumentNullException(
                    nameof(person),
                    "Нельзя добавить пустой объект в список");
            }

            _persons.Add(person);
        }

        /// <summary>
        /// Удаление указанного человека из списка
        /// </summary>
        /// <param name="person">Удаляемый человек</param>
        public void Remove(Person person)
        {
            _persons.Remove(person);
        }

        /// <summary>
        /// Удаление человека из списка по его индексу
        /// </summary>
        /// <param name="index">Индекс человека</param>
        public void RemoveAt(int index)
        {
            ValidateIndex(index);
            _persons.RemoveAt(index);
        }

        /// <summary>
        /// Возврат человека из списка по его индексу
        /// </summary>
        /// <param name="index">Индекс человека</param>
        /// <returns>Человек по указанному индексу</returns>
        public Person Get(int index)
        {
            ValidateIndex(index);
            return _persons[index];
        }

        /// <summary>
        /// Возврат индекса указанного человека в списке.
        /// Если человек не найден, возвращается -1
        /// </summary>
        /// <param name="person">Искомый человек</param>
        /// <returns>Индекс человека в списке или -1</returns>
        public int IndexOf(Person person)
        {
            return _persons.IndexOf(person);
        }

        /// <summary>
        /// Очистка списка от всех людей
        /// </summary>
        public void Clear()
        {
            _persons.Clear();
        }

        /// <summary>
        /// Формирование текстового представления всех людей списка
        /// </summary>
        /// <returns>Строка с информацией обо всех людях списка</returns>
        public string GetInfo()
        {
            StringBuilder builder = new StringBuilder();

            for (int i = 0; i < _persons.Count; i++)
            {
                builder.Append($"Человек №{i + 1}\n");
                builder.Append(_persons[i].GetInfo());
                builder.Append("\n");
            }

            return builder.ToString();
        }

        /// <summary>
        /// Проверка корректности индекса
        /// </summary>
        /// <param name="index">Индекс</param>
        private void ValidateIndex(int index)
        {
            if (index < 0 || index >= _persons.Count)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(index),
                    "Индекс вне диапазона");
            }
        }
    }
}
