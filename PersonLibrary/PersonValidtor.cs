using System;
using System.Text.RegularExpressions;

namespace PersonLibrary
{
    /// <summary>
    /// Проверка корректности данных человека
    /// </summary>
    public static class PersonValidator
    {
        /// <summary>
        /// Минимальный возраст человека
        /// </summary>
        public const int MinAge = 1;

        /// <summary>
        /// Максимальный возраст человека
        /// </summary>
        public const int MaxAge = 110;

        /// <summary>
        /// Проверка соответствия алфавиту - кириллица
        /// </summary>
        private const string Russian = @"^[а-яА-ЯёЁ]+(?:-[а-яА-ЯёЁ]+)?$";

        /// <summary>
        /// Проверка и приведение к правильному регистру имени
        /// или фамилии
        /// </summary>
        /// <param name="value">Проверяемая строка</param>
        /// <param name="fieldName">Название поля</param>
        /// <returns>Строка в правильном регистре</returns>
        /// <exception cref="ArgumentException">при неверном вводе</exception>
        public static string Verificate(string value, string fieldName)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException(
                    $"{fieldName} не может быть пустым " +
                    $"или состоять только из пробелов.");
            }

            if (!Regex.IsMatch(value, Russian))
            {
                throw new ArgumentException(
                    $"{fieldName} может содержать только русские буквы. " +
                    $"Двойное имя/фамилия допускается через дефис.");
            }

            var textInfo =
                System.Globalization.CultureInfo.CurrentCulture.TextInfo;
            return textInfo.ToTitleCase(value.ToLowerInvariant());
        }

        /// <summary>
        /// Проверка корректности возраста
        /// </summary>
        /// <param name="age">Возраст</param>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Если возраст вне допустимого диапазона</exception>
        public static void EnsureAge(int age)
        {
            if (age < MinAge || age > MaxAge)
            {
                //TODO: bug
                throw new ArgumentOutOfRangeException(nameof(age),
                    $"Возраст должен быть в диапазоне " +
                    $"от {MinAge} до {MaxAge}");
            }
        }
    }
}
