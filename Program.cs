using System;
using System.IO;

string filePath = "GameLibrary.txt";

Console.Write("Количество добавляемых игр: ");
int num_game = Convert.ToInt32(Console.ReadLine());

Console.WriteLine();

for (int i = num_game; i > 0; i--){
    Console.Write("Жанр игры: ");
    string type_game = Console.ReadLine();

    Console.Write("Название игры: ");
    string name_game = Console.ReadLine();

    Console.Write("Создатель игры: ");
    string author = Console.ReadLine();

    string textToAdd = $"Игра {type_game}: {{Название: {name_game}, Разработчик: {author}}}";
    File.AppendAllText(filePath, textToAdd + "\n");

    Console.WriteLine();
}

Console.WriteLine("Игры успешно добавлены в библиотеку!");

Console.WriteLine();

if (File.Exists(filePath)){
    string[] lines = File.ReadAllLines(filePath);
    foreach (string line in lines){
        Console.WriteLine(line);
    }
}
else{
    Console.WriteLine("Файл не найден.");
}