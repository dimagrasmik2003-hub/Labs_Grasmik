
using System;
using System.Collections.Generic;
using Model;

// Создание двух списков персон.
PersonList firstList = new PersonList();
PersonList secondList = new PersonList();

// Создание персон для первого списка.
Person firstPerson1 = new Person("Иван", "Иванов", 25, Gender.Male);
Person firstPerson2 = new Person("Анна", "Петрова", 22, Gender.Female);
Person firstPerson3 = new Person("Сергей", "Сидоров", 30, Gender.Male);

// Добавление персон в первый список.
firstList.AddPerson(firstPerson1);
firstList.AddPerson(firstPerson2);
firstList.AddPerson(firstPerson3);

// Создание персон для второго списка.
Person secondPerson1 = new Person("Мария", "Герасимова", 28, Gender.Female);
Person secondPerson2 = new Person("Дмитрий", "Кондратьев", 35, Gender.Male);
Person secondPerson3 = new Person("Елена", "Соловьёва", 26, Gender.Female);

// Добавление персон во второй список.
secondList.AddPerson(secondPerson1);
secondList.AddPerson(secondPerson2);
secondList.AddPerson(secondPerson3);

// Вывод исходного содержимого обоих списков.
PrintPersonList(firstList, "Первый список персон:");
PrintPersonList(secondList, "Второй список персон:");

WaitForKeyPress();

// Создание и добавление новой персоны в первый список.
Person newPerson = new Person(
	"Елена", "Морозова", 27, Gender.Female);

firstList.AddPerson(newPerson);
//TODO: duplication +
PrintPersonList(firstList, "\nПервый список персон:");

WaitForKeyPress();

// Получение персоны из первого списка и добавление той же персоны во второй список.
Person copiedPerson = firstList.GetPersonAt(1);
secondList.AddPerson(copiedPerson);

//TODO: duplication +
Console.WriteLine(
	$"\nОбщий объект: {copiedPerson.FirstName} {copiedPerson.Surname}");
Console.WriteLine(
	"Один и тот же объект находится в обоих списках: " +
	object.ReferenceEquals(
		firstList.GetPersonAt(1),
		secondList.GetPersonAt(3)));

WaitForKeyPress();

// Удаление персоны из первого списка и проверка её наличия во втором списке.
Person delPerson = firstList.GetPersonAt(1);
firstList.RemovePerson(delPerson);

//TODO: duplication +
Console.WriteLine(
	$"\nПерсона, удаленная из первого списка: " +
	$"{copiedPerson.FirstName} {copiedPerson.Surname}");
Console.WriteLine(
	"Количество персон в первом списке: " +
	firstList.Count);
Console.WriteLine(
	"Количество персон во втором списке: " +
	secondList.Count);
Console.WriteLine(
	$"Объект в конце второго списка: " +
	$"{secondList.GetPersonAt(3).FirstName} " +
	$"{secondList.GetPersonAt(3).Surname}");
Console.WriteLine(
	"Объект из первого списка не был удален из второго списка: " +
	object.ReferenceEquals(copiedPerson, secondList.GetPersonAt(3)));

WaitForKeyPress();

// Очистка второго списка персон.
secondList.Clear();
//TODO: duplication +
Console.WriteLine("\nВторой список персон:");

if (secondList.Count == 0)
{
	Console.WriteLine("Персоны не добавлены. Второй список пуст");
}

WaitForKeyPress();

// Демонстрация методов чтения и вывода данных персоны.
//TODO: duplication +
Console.WriteLine("\nДемонстрация работы методов класса Person:");

// Создание пустой персоны для последующего ввода данных.
Person inputPerson = new Person();

// Чтение данных персоны с клавиатуры.
ReadPersonFromConsole(inputPerson);

//TODO: duplication +
Console.WriteLine("\nВведённые данные персоны:");

// Вывод введённых данных персоны.
PrintPerson(inputPerson);

WaitForKeyPress();

// Создание и вывод случайной персоны.
//TODO: duplication +
Console.WriteLine("\nСоздание случайной персоны:");

Person randomPerson = Person.GetRandomPerson();

PrintPerson(randomPerson);

// Завершение программы.
//TODO: duplication +
Console.WriteLine("\nНажмите Enter для завершения программы.");
Console.ReadLine();

/// <summary>
/// Выводит в консоль содержимое списка персон с указанным заголовком
/// </summary>
/// <param name="list">Список персон для вывода</param>
/// <param name="header">Заголовок, отображаемый перед списком</param>
static void PrintPersonList(PersonList list, string header)
{
	Console.WriteLine(header);

	for (int i = 0; i < list.Count; i++)
	{
		Person person = list.GetPersonAt(i);
		PrintPerson(person);
	}
}

/// <summary>
/// Выводит сообщение и ждёт нажатия любой клавиши для продолжения
/// </summary>
static void WaitForKeyPress()
{
	//TODO: duplication +
	Console.WriteLine();
	Console.WriteLine("Нажмите любую клавишу для продолжения");
	Console.ReadKey();
	Console.WriteLine();
}

/// <summary>
/// Выводит информацию об одной персоне на экран
/// </summary>
/// <param name="person">Выводимая персона</param>
static void PrintPerson(Person person)
{
	Console.WriteLine(
		$"Имя: {person.FirstName}, " +
		$"Фамилия: {person.Surname}, " +
		$"Возраст: {person.Age}, " +
		$"Пол: {person.Gender}");
}

/// <summary>
/// Считывает данные персоны с клавиатуры
/// </summary>
/// <param name="person">Персона, в которую записываются данные</param>
static void ReadPersonFromConsole(Person person)
{
	List<Tuple<string, Action<string>>> actionList =
		new List<Tuple<string, Action<string>>>()
		{
			new Tuple<string, Action<string>>(
				"Введите имя: ",
				input =>
				{
					person.FirstName = input;
				}),

			new Tuple<string, Action<string>>(
				"Введите фамилию: ",
				input =>
				{
					person.Surname = input;
				}),

			new Tuple<string, Action<string>>(
				"Введите возраст: ",
				input =>
				{
					if (!int.TryParse(input, out int age))
					{
						throw new FormatException(
							"Возраст должен быть целым числом.");
					}

					person.Age = age;
				}),

			new Tuple<string, Action<string>>(
				"Введите пол (Male/Female): ",
				input =>
				{
					Gender gender;

					if (string.Equals(
						input,
						nameof(Gender.Male),
						StringComparison.OrdinalIgnoreCase))
					{
						gender = Gender.Male;
					}
					else if (string.Equals(
						input,
						nameof(Gender.Female),
						StringComparison.OrdinalIgnoreCase))
					{
						gender = Gender.Female;
					}
					else
					{
						throw new ArgumentException(
							"Введите Male или Female.");
					}

					person.Gender = gender;
				})
		};

	foreach (Tuple<string, Action<string>> action in actionList)
	{
		ActionHandler(action.Item1, action.Item2);
	}
}

/// <summary>
/// Повторяет запрос ввода до получения корректных данных
/// </summary>
/// <param name="message">Текст приглашения для ввода</param>
/// <param name="action">Действие для обработки введённых данных</param>
static void ActionHandler(string message, Action<string> action)
{
	while (true)
	{
		Console.Write(message);

		string input = Console.ReadLine() ?? string.Empty;

		try
		{
			action(input);
			return;
		}
		catch (ArgumentException exception)
		{
			Console.WriteLine($"Ошибка: {exception.Message}");
		}
		catch (FormatException exception)
		{
			Console.WriteLine($"Ошибка: {exception.Message}");
		}
	}
}
