using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

class Program
{
    static List<Edge> edges = new List<Edge>();
    static int verticesCount = 0;
    static bool isDirected = false;
    static string currentFileName = "";

    class Edge
    {
        public int From;
        public int To;
        public int Weight;
    }

    static void Main()
    {
        while (true)
        {
            ShowMenu();
        }
    }

    static void ShowMenu()
    {

        Console.WriteLine("=== АЛГОРИТМ ФОРДА-БЕЛЛМАНА ===");
        Console.WriteLine($"Текущий граф: {edges.Count} рёбер, {verticesCount} вершин");
        Console.WriteLine($"Тип: {(isDirected ? "Ориентированный" : "Неориентированный")}");
        if (!string.IsNullOrEmpty(currentFileName))
            Console.WriteLine($"Файл: {currentFileName}");
        Console.WriteLine("================================");
        Console.WriteLine("1. Случайная генерация графа ");
        Console.WriteLine("2. Ввести граф вручную (с параметрами)");
        Console.WriteLine("3. Загрузить из файла");
        Console.WriteLine("4. Найти кратчайшие пути");
        Console.WriteLine("5. Сохранить в файл (матрица)");
        Console.WriteLine("6. Показать граф (матрица смежности)");
        Console.WriteLine("7. Очистить граф");
        Console.WriteLine("8. Выход");
        Console.Write("\nВыберите: ");

        string choice = Console.ReadLine();

        switch (choice)
        {
            case "1": GenerateRandomSimple(); Wait(); break;
            case "2": InputManualWithParams(); Wait(); break;
            case "3": LoadFromFile(); Wait(); break;
            case "4": FindPaths(); Wait(); break;
            case "5": SaveToFileMatrix(); Wait(); break;
            case "6": ShowGraphMatrix(); Wait(); break;
            case "7": ClearGraph(); Wait(); break;
            case "8": Environment.Exit(0); break;
        }
    }

    static void Wait()
    {
        Console.Write("\nНажмите любую клавишу для возврата в меню...");
        Console.ReadKey();
    }

    static void GenerateRandomSimple()
    {
        Console.Write("\nКоличество вершин: ");
        verticesCount = int.Parse(Console.ReadLine());

        Console.Write("Ориентированный (y/n): ");
        isDirected = Console.ReadLine().ToLower() == "y";

        Random rnd = new Random();
        edges.Clear();

        int probability = 30;
        int maxWeight = 10;

        int generatedEdges = 0;

        for (int i = 0; i < verticesCount; i++)
        {
            for (int j = 0; j < verticesCount; j++)
            {
                if (i == j) continue;

                if (rnd.Next(100) >= probability) continue;

                int weight = rnd.Next(-maxWeight, maxWeight + 1);
                if (weight == 0) weight = 1;

                edges.Add(new Edge { From = i, To = j, Weight = weight });
                generatedEdges++;

                if (!isDirected)
                {
                    edges.Add(new Edge { From = j, To = i, Weight = weight });
                    generatedEdges++;
                }
            }


            if (rnd.Next(100) < probability)
            {
                int weight = rnd.Next(-maxWeight, maxWeight + 1);
                if (weight == 0) weight = 1;
                edges.Add(new Edge { From = i, To = i, Weight = weight });
                generatedEdges++;
            }
        }

        Console.WriteLine($"\n Сгенерирован граф с {verticesCount} вершинами");
        Console.WriteLine($" Добавлено {generatedEdges} рёбер (включая петли)");
        Console.WriteLine($" Автоматические параметры: вероятность ребра {probability}%, вес от {-maxWeight} до {maxWeight}");
        currentFileName = "";
    }


    static void InputManualWithParams()
    {
        Console.Write("\nКоличество вершин: ");
        verticesCount = int.Parse(Console.ReadLine());

        Console.Write("Ориентированный (y/n): ");
        isDirected = Console.ReadLine().ToLower() == "y";

        Console.Write("Вероятность ребра (0-100%): ");
        int probability = int.Parse(Console.ReadLine());

        Console.Write("Максимальный вес (включая отрицательные): ");
        int maxWeight = int.Parse(Console.ReadLine());

        Console.Write("Минимальное количество рёбер (0 - без ограничений): ");
        int minEdges = int.Parse(Console.ReadLine());

        Random rnd = new Random();
        edges.Clear();

        int generatedEdges = 0;

        for (int i = 0; i < verticesCount; i++)
        {
            for (int j = 0; j < verticesCount; j++)
            {
                if (i == j) continue;

                if (rnd.Next(100) >= probability) continue;

                int weight = rnd.Next(-maxWeight, maxWeight + 1);
                if (weight == 0) weight = 1;

                edges.Add(new Edge { From = i, To = j, Weight = weight });
                generatedEdges++;

                if (!isDirected)
                {
                    edges.Add(new Edge { From = j, To = i, Weight = weight });
                    generatedEdges++;
                }
            }


            if (rnd.Next(100) < probability)
            {
                int weight = rnd.Next(-maxWeight, maxWeight + 1);
                if (weight == 0) weight = 1;
                edges.Add(new Edge { From = i, To = i, Weight = weight });
                generatedEdges++;
            }
        }

        Console.WriteLine($"\n✓ Граф сгенерирован с параметрами:");
        Console.WriteLine($"   Вершин: {verticesCount}");
        Console.WriteLine($"   Рёбер: {generatedEdges}");
        Console.WriteLine($"   Тип: {(isDirected ? "Ориентированный" : "Неориентированный")}");
        Console.WriteLine($"   Вероятность ребра: {probability}%");
        Console.WriteLine($"   Диапазон весов: [{-maxWeight}, {maxWeight}]");

        currentFileName = "";
    }

    static void LoadFromFile()
    {
        Console.Write("\nИмя файла: ");
        string filename = Console.ReadLine();

        if (!File.Exists(filename))
        {
            Console.WriteLine("Файл не найден!");
            return;
        }

        try
        {
            edges.Clear();
            string[] lines = File.ReadAllLines(filename);

            if (lines.Length == 0)
            {
                Console.WriteLine("Файл пуст!");
                return;
            }


            bool isMatrixFormat = lines[0].StartsWith("Matrix");

            if (isMatrixFormat)
            {
                LoadMatrixFormat(lines);
            }
            else
            {
                Console.WriteLine("Ошибка: неподдерживаемый формат файла. Ожидался формат 'Matrix'.");
                return;
            }

            currentFileName = filename;
            Console.WriteLine($"Загружено {edges.Count} рёбер из файла {filename}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
        }
    }

    static void LoadMatrixFormat(string[] lines)
    {

        string[] firstLine = lines[0].Split(' ');
        verticesCount = int.Parse(firstLine[1]);
        isDirected = firstLine[2] == "directed";


        for (int i = 1; i <= verticesCount; i++)
        {
            string[] row = lines[i].Split(' ', StringSplitOptions.RemoveEmptyEntries);

            for (int j = 0; j < verticesCount; j++)
            {
                if (row[j] != "INF" && row[j] != "0")
                {
                    int weight = int.Parse(row[j]);
                    if (weight != 0)
                    {
                        edges.Add(new Edge { From = i - 1, To = j, Weight = weight });
                    }
                }
            }
        }
    }



    static void SaveToFileMatrix()
    {
        if (edges.Count == 0)
        {
            Console.WriteLine("\nГраф пуст! Сначала создайте граф.");
            return;
        }

        Console.Write("\nИмя файла: ");
        string filename = Console.ReadLine();

        try
        {
            string[,] matrix = new string[verticesCount, verticesCount];

            
            for (int i = 0; i < verticesCount; i++)
            {
                for (int j = 0; j < verticesCount; j++)
                {
                    matrix[i, j] = "INF";
                }
            }

            
            foreach (var edge in edges)
            {
                matrix[edge.From, edge.To] = edge.Weight.ToString();
            }

            using (StreamWriter writer = new StreamWriter(filename))
            {
                writer.WriteLine($"Matrix {verticesCount} {(isDirected ? "directed" : "undirected")}");

                
                for (int i = 0; i < verticesCount; i++)
                {
                    StringBuilder row = new StringBuilder();
                    for (int j = 0; j < verticesCount; j++)
                    {
                        row.Append(matrix[i, j]);
                        if (j < verticesCount - 1) row.Append(" ");
                    }
                    writer.WriteLine(row.ToString());
                }

                
                writer.WriteLine("\n=== РЕЗУЛЬТАТЫ ПОИСКА КРАТЧАЙШИХ ПУТЕЙ ===");

                
                Console.Write("\nДля какой вершины сохранить результаты поиска? (0-" + (verticesCount - 1) + "): ");
                int startVertex = int.Parse(Console.ReadLine());

                if (startVertex >= 0 && startVertex < verticesCount)
                {
                    
                    int[] dist = new int[verticesCount];
                    for (int i = 0; i < verticesCount; i++)
                        dist[i] = int.MaxValue;
                    dist[startVertex] = 0;

                    
                    for (int i = 0; i < verticesCount - 1; i++)
                    {
                        foreach (var edge in edges)
                        {
                            if (dist[edge.From] != int.MaxValue &&
                                dist[edge.From] + edge.Weight < dist[edge.To])
                            {
                                dist[edge.To] = dist[edge.From] + edge.Weight;
                            }
                        }
                    }

                    
                    bool hasNegativeCycle = false;
                    foreach (var edge in edges)
                    {
                        if (dist[edge.From] != int.MaxValue &&
                            dist[edge.From] + edge.Weight < dist[edge.To])
                        {
                            hasNegativeCycle = true;
                            break;
                        }
                    }

                    
                    writer.WriteLine($"Стартовая вершина: {startVertex}");

                    if (hasNegativeCycle)
                    {
                        writer.WriteLine("Обнаружен отрицательный цикл!");
                    }
                    else
                    {
                        writer.WriteLine("Кратчайшие расстояния:");
                        for (int i = 0; i < verticesCount; i++)
                        {
                            if (dist[i] == int.MaxValue)
                                writer.WriteLine($"  до вершины {i}: недостижима");
                            else
                                writer.WriteLine($"  до вершины {i}: {dist[i]}");
                        }
                    }
                }
                else
                {
                    writer.WriteLine("Неверный номер вершины.");
                }
            }

            currentFileName = filename;
            Console.WriteLine($"Граф и результаты сохранены в файл {filename} (формат матрицы)");
            Console.WriteLine($"Файл можно открыть в любом текстовом редакторе");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
        }
    }


    static void FindPaths()
    {
        if (edges.Count == 0)
        {
            Console.WriteLine("\nГраф пуст! Сначала создайте граф.");
            return;
        }

        Console.Write("\nСтартовая вершина (0-" + (verticesCount - 1) + "): ");
        int start = int.Parse(Console.ReadLine());

        if (start < 0 || start >= verticesCount)
        {
            Console.WriteLine("Неверный номер вершины!");
            return;
        }

        int[] dist = new int[verticesCount];
        for (int i = 0; i < verticesCount; i++)
            dist[i] = int.MaxValue;
        dist[start] = 0;


        for (int i = 0; i < verticesCount - 1; i++)
        {
            foreach (var edge in edges)
            {
                if (dist[edge.From] != int.MaxValue &&
                    dist[edge.From] + edge.Weight < dist[edge.To])
                {
                    dist[edge.To] = dist[edge.From] + edge.Weight;
                }
            }
        }


        bool hasNegativeCycle = false;
        foreach (var edge in edges)
        {
            if (dist[edge.From] != int.MaxValue &&
                dist[edge.From] + edge.Weight < dist[edge.To])
            {
                hasNegativeCycle = true;
                break;
            }
        }

        Console.WriteLine("\n=== РЕЗУЛЬТАТЫ ===");

        if (hasNegativeCycle)
        {
            Console.WriteLine("ВНИМАНИЕ: Обнаружен отрицательный цикл!");
            Console.WriteLine("Кратчайшие пути не существуют (расстояния не определены).");
            return;
        }

        Console.WriteLine($"Из вершины {start}:");
        for (int i = 0; i < verticesCount; i++)
        {
            if (dist[i] == int.MaxValue)
                Console.WriteLine($"  до {i}: недостижима");
            else
                Console.WriteLine($"  до {i}: {dist[i]}");
        }
    }


    static void ShowGraphMatrix()
    {
        if (edges.Count == 0)
        {
            Console.WriteLine("\nГраф пуст!");
            return;
        }

        Console.WriteLine($"\n=== МАТРИЦА СМЕЖНОСТИ ===");
        Console.WriteLine($"Вершин: {verticesCount}");
        Console.WriteLine($"Рёбер: {edges.Count}");
        Console.WriteLine($"Тип: {(isDirected ? "Ориентированный" : "Неориентированный")}");
        Console.WriteLine();

        string[,] matrix = new string[verticesCount, verticesCount];


        for (int i = 0; i < verticesCount; i++)
        {
            for (int j = 0; j < verticesCount; j++)
            {
                matrix[i, j] = "INF";
            }
        }


        foreach (var edge in edges)
        {
            matrix[edge.From, edge.To] = edge.Weight.ToString();
        }


        Console.Write("     ");
        for (int j = 0; j < verticesCount; j++)
        {
            Console.Write($"{j,5}");
        }
        Console.WriteLine();

        Console.Write("     ");
        for (int j = 0; j < verticesCount; j++)
        {
            Console.Write("-----");
        }
        Console.WriteLine();

        for (int i = 0; i < verticesCount; i++)
        {
            Console.Write($"{i,2} | ");
            for (int j = 0; j < verticesCount; j++)
            {
                Console.Write($"{matrix[i, j],5}");
            }
            Console.WriteLine();
        }

        Console.WriteLine("\nINF - отсутствие ребра (в т.ч. отсутствие петли)");
        Console.WriteLine("Число - вес ребра (в т.ч. вес петли)");
    }


    static void ClearGraph()
    {
        edges.Clear();
        verticesCount = 0;
        currentFileName = "";
        Console.WriteLine("\nГраф очищен!");
    }
}