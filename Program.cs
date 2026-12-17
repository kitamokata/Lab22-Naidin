// using System.Collections.Generic;

// void PrintFrequencies(Dictionary<string, int> frequencies)
// {
//     if (frequencies.Count == 0)
//     {
//         Console.WriteLine("Нет слов для анализа");
//         return;
//     }

//     foreach (KeyValuePair<string, int> entry in frequencies)
//     {
//         Console.WriteLine($"{entry.Key}: {entry.Value}");
//     }
// }


// void AddWord(Dictionary<string, int> frequencies, string word)
// {
//     if (frequencies.TryGetValue(word, out int count))
//     {
//         frequencies[word] = count + 1;
//     }
//     else
//     {
//         frequencies.Add(word, 1);
//     }
    
// }

// int SumFrequencies(Dictionary<string, int> frequencies)
// {
//     int sum = 0;
    
//     foreach (KeyValuePair<string, int> sv in frequencies)
//     {
//         sum += sv.Value;
//     }
    
//     return sum;
// }

// HashSet<string> excludedWords = new HashSet<string> { "и", "в", "на" };

// //2
// Console.WriteLine("Введите слово для исключения: ");
// string newWord = (Console.ReadLine() ?? "").Trim().ToLowerInvariant();

// if (excludedWords.Add(newWord))
// {
//     Console.WriteLine("Исключение добавлено");
// }
// else
// {
//     Console.WriteLine("Такое исключение уже есть");
// }

// //3
// Console.WriteLine("Введите слово для удаления из исключения: ");
// string removeWord = (Console.ReadLine() ?? "").Trim().ToLowerInvariant();

// if (excludedWords.Remove(removeWord))
// {
//     Console.WriteLine("Исключение удалено");
// }
// else
// {
//     Console.WriteLine("Такого исключения нет");
// }

// Console.WriteLine($"Количество исключений: {excludedWords.Count}");


// //4
// Console.Write("Введите текст: ");
// string text = Console.ReadLine() ?? "";

// string[] words = text.ToLowerInvariant().Split(' ', StringSplitOptions.RemoveEmptyEntries);

// //5
// Dictionary<string, int> frequencies = new Dictionary<string, int>();
// int skip = 0;

// foreach (string word in words)
// {
//     if (excludedWords.Contains(word))
//     {
//         skip++;
//     }
//     else
//     {
//         AddWord(frequencies, word);
//     }
// }


// //6
// Console.WriteLine($"Исходная строка: [{text}]");
// Console.WriteLine($"Всего слов: {words.Length}");
// Console.WriteLine($"Пропущено слов: {skip}");
// Console.WriteLine($"Учтено слов: {SumFrequencies(frequencies)}");
// Console.WriteLine($"Разных слов: {frequencies.Count}");

// PrintFrequencies(frequencies);


// //7
// Console.WriteLine("Введите слово для поиска: ");
// string searchWord = (Console.ReadLine().Trim().ToLowerInvariant());

// if (frequencies.TryGetValue(searchWord, out int found))
// {
//     Console.WriteLine($"Количество вхождений: {found}");
// }
// else
// {
//     Console.WriteLine("Слово не найдено");
// }



// Самостоятельное задание № 1

int CountFrequentWords(Dictionary<string, int> frequencies, int limit)
{
    int count = 0;
    foreach (KeyValuePair<string, int> entry in frequencies)
    {
        if (entry.Value >= limit)
        {
            count++;
        }
    }
    return count;
}
Console.WriteLine();
Console.Write("Введите частоту (от 1 до 100): ");
string input = Console.ReadLine();

if (int.TryParse(input, out int limit) && limit >= 1 && limit <= 100)
{
    int count = CountFrequentWords(frequencies, limit);
    Console.WriteLine($"Количество слов с частотой >= {limit}: {count}");
}
else
{
    Console.WriteLine("Нужно ввести целое число от 1 до 100.");
}