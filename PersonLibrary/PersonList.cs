using System;
using System.Text;

namespace PersonLibrary
{
    /// <summary>
    /// Класс списка людей
    /// </summary>
    public class PersonList
    {
        /// <summary>
        /// Начальная ёмкость хранилища
        /// </summary>
        private const int DefaultCapacity = 4;
        /// <summary>
        /// Фактор роста хранилища
        /// </summary>
        private const int GrowthFactor = 2;
        /// <summary>
        /// Хранилище списка людей
        /// </summary>
        private Person[] _persons;

        /// <summary>
        /// Количество занятых элементов массива
        /// </summary>
        private int _count;

        /// <summary>
        /// Создает пустой массив людей
        /// </summary>
        public PersonList()
        {
            _persons = new Person[DefaultCapacity];
            _count = 0;
        }

        /// <summary>
        /// Количество людей в списке
        /// </summary>
        public int Count
        {
            get
            {
                return _count;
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
            if (_count == _persons.Length)
            {
                //TODO: to const
                Person[] enlarged = new Person[_persons.Length * GrowthFactor];
                Array.Copy(_persons, enlarged, _persons.Length);
                _persons = enlarged;
            }

            _persons[_count] = person;
            _count++;
        }

        /// <summary>
        /// Удаление указанного человека из списка
        /// </summary>
        /// <param name="person">Удаляемый человек</param>
        public void Remove(Person person)
        {
            int index = IndexOf(person);

            if (index != -1)
            {
                RemoveAt(index);
            }
        }

        /// <summary>
        /// Удаление человека из списка по его индексу
        /// </summary>
        /// <param name="index">Индекс человека</param>
        public void RemoveAt(int index)
        {
            ValidateIndex(index);
            for (int i = index; i < _count - 1; i++)
            {
                _persons[i] = _persons[i + 1];
            }

            _count--;
            _persons[_count] = null;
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
            for (int i = 0; i < _count; i++)
            {
                if (_persons[i] == person)
                {
                    return i;
                }
            }

            return -1;
        }

        /// <summary>
        /// Очистка списка от всех людей
        /// </summary>
        public void Clear()
        {
            _persons = new Person[DefaultCapacity];
            _count = 0;
        }

        /// <summary>
        /// Формирование текстового представления всех людей списка
        /// </summary>
        /// <returns>Строка с информацией обо всех людях списка</returns>
        public string GetInfo()
        {
            StringBuilder builder = new StringBuilder();

            for (int i = 0; i < _count; i++)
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
            if (index < 0 || index >= _count)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(index),
                    "Индекс вне диапазона");
            }
        }
    }
}
