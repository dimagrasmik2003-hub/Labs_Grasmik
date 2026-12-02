using System;
using System.Text.RegularExpressions;

namespace Model
{
	/// <summary>
	/// Представляет персону с основными сведениями о ней
	/// </summary>
	public class Person
	{
		/// <summary>
		/// Имя персоны
		/// </summary>
		private string _firstName = string.Empty;

		/// <summary>
		/// Фамилия персоны
		/// </summary>
		private string _surname = string.Empty;

		/// <summary>
		/// Шаблон для проверки имени и фамилии на русские буквы
		/// </summary>
		private const string RussianNamePattern =
			@"^[а-яА-ЯёЁ]+(?:-[а-яА-ЯёЁ]+)?$";

		/// <summary>
		/// Шаблон для проверки имени и фамилии на английские буквы
		/// </summary>
		private const string EnglishNamePattern =
			@"^[a-zA-Z]+(?:-[a-zA-Z]+)?$";

		/// <summary>
		/// Возраст персоны
		/// </summary>
		private int _age;

		/// <summary>
		/// Возвращает или задает имя персоны
		/// </summary>
		public string FirstName
		{
			get { return _firstName; }
			//TODO: validation +
			set
			{
				string validatedName = ValidateName(value, "Имя");
				EnsureLanguage(validatedName, _surname);
				_firstName = validatedName;
			}
		}

		/// <summary>
		/// Возвращает или задает фамилию персоны
		/// </summary>
		public string Surname
		{
			get { return _surname; }
			//TODO: validation +
			set
			{
				string validatedSurname = ValidateName(value, "Фамилия");
				EnsureLanguage(_firstName, validatedSurname);
				_surname = validatedSurname;
			}
		}

		/// <summary>
		/// Возвращает или задает возраст персоны
		/// </summary>
		public int Age
		{
			get { return _age; }
			set
			{
				//TODO: validation +
				if (value < 0)
				{
					throw new ArgumentOutOfRangeException(
						nameof(value),
						"Возраст не может быть отрицательным.");
				}

				_age = value;
			}
		}

		/// <summary>
		/// Возвращает или задает пол персоны
		/// </summary>
		public Gender Gender { get; set; }

		/// <summary>
		/// Создаёт пустую персону для последующего ввода данных
		/// </summary>
		public Person()
		{
		}

		/// <summary>
		/// Создаёт персону с заданными данными
		/// </summary>
		/// <param name="firstName">Имя персоны</param>
		/// <param name="surname">Фамилия персоны</param>
		/// <param name="age">Возраст персоны</param>
		/// <param name="gender">Пол персоны</param>
		public Person(string firstName, string surname, int age, Gender gender)
		{
			FirstName = firstName;
			Surname = surname;
			Age = age;
			Gender = gender;
		}

		/// <summary>
		/// Проверяет корректность имени или фамилии и преобразует регистр
		/// </summary>
		/// <param name="value">Введённое имя или фамилия</param>
		/// <param name="fieldName">Название проверяемого поля</param>
		/// <returns>Проверенное значение с правильным регистром</returns>
		/// <exception cref="ArgumentException">
		/// Выбрасывается при пустом или некорректном значении
		/// </exception>
		private static string ValidateName(string value, string fieldName)
		{
			if (string.IsNullOrWhiteSpace(value))
			{
				throw new ArgumentException(
					$"{fieldName} не может быть пустым или состоять только из пробелов.",
					nameof(value));
			}

			bool isRussian = Regex.IsMatch(value, RussianNamePattern);
			bool isEnglish = Regex.IsMatch(value, EnglishNamePattern);

			if (!isRussian && !isEnglish)
			{
				throw new ArgumentException(
					$"{fieldName} может содержать только русские или английские буквы. " +
					"Двойное имя или фамилия указывается через дефис.",
					nameof(value));
			}

			string[] nameParts = value.ToLowerInvariant().Split('-');

			for (int i = 0; i < nameParts.Length; i++)
			{
				nameParts[i] =
					char.ToUpperInvariant(nameParts[i][0]) +
					nameParts[i].Substring(1);
			}

			return string.Join("-", nameParts);
		}

		/// <summary>
		/// Проверяет, что имя и фамилия написаны на одном языке
		/// </summary>
		/// <param name="firstName">Проверенное имя персоны</param>
		/// <param name="surname">Проверенная фамилия персоны</param>
		/// <exception cref="ArgumentException">
		/// Выбрасывается, если имя и фамилия используют разные алфавиты
		/// </exception>
		private static void EnsureLanguage(string firstName, string surname)
		{
			if (!string.IsNullOrEmpty(firstName) &&
				!string.IsNullOrEmpty(surname))
			{
				bool firstNameIsRussian =
					Regex.IsMatch(firstName, RussianNamePattern);

				bool surnameIsRussian =
					Regex.IsMatch(surname, RussianNamePattern);

				if (firstNameIsRussian != surnameIsRussian)
				{
					throw new ArgumentException(
						"Имя и фамилия должны быть написаны на одном языке.");
				}
			}
		}

		/// <summary>
		/// Минимальный возраст для случайной генерации
		/// </summary>
		private const int MinRandomAge = 0;

		/// <summary>
		/// Максимальный возраст для случайной генерации
		/// </summary>
		private const int MaxRandomAge = 123;

		/// <summary>
		/// Создаёт случайную персону
		/// </summary>
		/// <returns>Случайно созданная персона</returns>
		public static Person GetRandomPerson()
		{
			string[] maleNames = { "Иван", "Сергей", "Дмитрий" };
			string[] femaleNames = { "Анна", "Мария", "Елена" };

			string[] maleSurnames = { "Иванов", "Петров", "Сидоров" };
			string[] femaleSurnames = { "Иванова", "Петрова", "Сидорова" };

			Random random = Random.Shared;

			Gender gender = random.Next(2) == 0
				? Gender.Male
				: Gender.Female;

			string[] names = gender == Gender.Male ? maleNames : femaleNames;
			string[] surnames = gender == Gender.Male
				? maleSurnames
				: femaleSurnames;

			string firstName = names[random.Next(names.Length)];
			string surname = surnames[random.Next(surnames.Length)];

			int age = random.Next(MinRandomAge, MaxRandomAge);

			return new Person(firstName, surname, age, gender);
		}
	}
}
