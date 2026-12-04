using System;
using System.Diagnostics;
using System.IO;

namespace Project
{
    class Program
    {

        static void ShowError(string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(message);
            Console.ResetColor();
        }
        static void GreenMessage(string succsesfullMessage)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(succsesfullMessage);
            Console.ResetColor();
        }

        static void MessageResult(string timeMessage, long timeValue)
        {
            Console.Write(timeMessage);
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(timeValue);
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine("\nВажно! Время исчисляется в тиках!\n");
            Console.ResetColor();
        }

        static int[] Bubble(int[] array)
        {
            int temp;
            for (int i = 0; i < array.Length - 1; i++)
            {
                for (int j = 0; j < array.Length - 1 - i; j++)
                {
                    if (array[j] > array[j + 1])
                    {
                        temp = array[j];
                        array[j] = array[j + 1];
                        array[j + 1] = temp;
                    }
                }
            }
            return array;
        }

        static bool ConfirmExit()
        {
            string[] answers =
            {
                "Да, выйти",
                "Нет, вернуться в меню"
            };
            int selectedAnswer = 1;

            Console.CursorVisible = false;

            while (true)
            {
                Console.Clear();
                Console.WriteLine("Вы действительно хотите выйти?\n");

                for (int i = 0; i < answers.Length; i++)
                {
                    if (i == selectedAnswer)
                    {
                        Console.BackgroundColor = ConsoleColor.White;
                        Console.ForegroundColor = ConsoleColor.Black;

                        Console.WriteLine($"> {answers[i]}");

                        Console.ResetColor();
                    }
                    else
                    {
                        Console.WriteLine($"  {answers[i]}");
                    }
                }

                ConsoleKey key = Console.ReadKey(true).Key;

                if (key == ConsoleKey.UpArrow || key == ConsoleKey.LeftArrow)
                {
                    selectedAnswer = 0;
                }
                else if (key == ConsoleKey.DownArrow || key == ConsoleKey.RightArrow)
                {
                    selectedAnswer = 1;
                }
                else if (key == ConsoleKey.Enter)
                {
                    Console.CursorVisible = true;

                    return selectedAnswer == 0;
                }
                else if (key == ConsoleKey.Escape)
                {
                    Console.CursorVisible = true;
                    return false;
                }
            }
        }


        static int ShowMenu()
        {
            string[] menuItems =
            {
                "1. Игра \"Отгадай ответ\"",
                "2. Об авторе — ФИО и группа",
                "3. Сортировка массива",
                "4. Морской бой",
                "5. Выход"
            };

            int selectedItem = 0;
            Console.CursorVisible = false;

            while (true)
            {
                Console.Clear();
                Console.WriteLine("Меню:\n");

                for (int i = 0; i < menuItems.Length; i++)
                {
                    if (i == selectedItem)
                    {
                        Console.BackgroundColor = ConsoleColor.White;
                        Console.ForegroundColor = ConsoleColor.Black;

                        Console.WriteLine($"> {menuItems[i]}");

                        Console.ResetColor();
                    }
                    else
                    {
                        Console.WriteLine($"  {menuItems[i]}");
                    }
                }

                ConsoleKey key = Console.ReadKey(true).Key;

                if (key == ConsoleKey.UpArrow)
                {
                    selectedItem--;

                    if (selectedItem < 0)
                    {
                        selectedItem = menuItems.Length - 1;
                    }
                }
                else if (key == ConsoleKey.DownArrow)
                {
                    selectedItem++;

                    if (selectedItem >= menuItems.Length)
                    {
                        selectedItem = 0;
                    }
                }
                else if (key == ConsoleKey.Enter)
                {
                    Console.CursorVisible = true;

                    return selectedItem + 1;
                }
            }
        }

        static int[] ShakerSort(int[] array)
        {
            int left = 0;
            int right = array.Length - 1;

            while (left < right)
            {
                bool swapped = false;

                for (int i = left; i < right; i++)
                {
                    if (array[i] > array[i + 1])
                    {
                        (array[i], array[i + 1]) = (array[i + 1], array[i]);
                        swapped = true;
                    }
                }

                if (!swapped)
                    break;

                right--;
                swapped = false;

                for (int i = right; i > left; i--)
                {
                    if (array[i - 1] > array[i])
                    {
                        (array[i - 1], array[i]) = (array[i], array[i - 1]);
                        swapped = true;
                    }
                }

                if (!swapped)
                    break;

                left++;
            }

            return array;
        }

        static void FunctionArray(string sort, int[] array)
        {
            if (array.Length > 10)
            {
                ShowError("Массивы не могут быть выведены на экран, так как длина массива больше 10");
                return;
            }

            Console.ForegroundColor = ConsoleColor.DarkCyan;
            Console.WriteLine($"{sort}\n");
            Console.ResetColor();

            for (int i = 0; i < array.Length; i++)
            {
                Console.WriteLine(array[i]);
            }
        }
        static int[] RandomArray(int n)
        {
            Random random = new Random();
            int[] array = new int[n];

            for (int i = 0; i < array.Length; i++)
            {
                array[i] = random.Next(40);
            }

            return array;
        }
        static int[] ArrayClone(int[] array)
        {
            return (int[])array.Clone();
        }

        static double ReadNumber(string message)
        {
            while (true)
            {
                Console.WriteLine(message);

                if (double.TryParse(Console.ReadLine(), out double value) && double.IsFinite(value))
                {
                    return value;
                }

                ShowError("Ошибка! Должно быть число!");
            }
        }
        static int ReadArrayLength()
        {
            int n;

            while (true)
            {

                Console.WriteLine("Введите число n, отвечающее за размер массива");

                if (!int.TryParse(Console.ReadLine(), out n))
                {
                    ShowError("Ошибка! Должно быть число!");
                }
                else if (n <= 0)
                {
                    ShowError("n должно быть больше 0");
                }
                else
                {
                    return n;
                }
            }
        }
        static void SortArray()
        {
            int n = ReadArrayLength();
            int[] masiv = RandomArray(n);

            const int runs = 100;

            Bubble(ArrayClone(masiv));
            ShakerSort(ArrayClone(masiv));

            long totalTime1 = 0;
            long totalTime2 = 0;

            int[] FirstArray = ArrayClone(masiv);
            int[] SecondArray = ArrayClone(masiv);

            Stopwatch timer = new Stopwatch();

            for (int i = 0; i < runs; i++)
            {
                FirstArray = ArrayClone(masiv);
                SecondArray = ArrayClone(masiv);

                timer.Restart();
                FirstArray = Bubble(FirstArray);
                timer.Stop();
                totalTime1 += timer.ElapsedTicks;

                timer.Restart();
                SecondArray = ShakerSort(SecondArray);
                timer.Stop();
                totalTime2 += timer.ElapsedTicks;
            }

            double averageTime1 = (double)totalTime1 / runs;
            double averageTime2 = (double)totalTime2 / runs;

            Console.Write($"Количество запусков каждой сортировки: ");
            GreenMessage($"{runs} раз");
            Console.Write($"Среднее время пузырьковой: ");
            GreenMessage($"{averageTime1:F2} тиков");
            Console.Write($"Среднее время перемешиванием: ");
            GreenMessage($"{averageTime2:F2} тиков");

            if (averageTime1 > averageTime2)
            {
                Console.Write("Сортировка перемешиванием быстрее в среднем на: ");
                GreenMessage($" {averageTime1 - averageTime2:F2} тиков");
            }
            else if (averageTime2 > averageTime1)
            {
                Console.Write("Пузырьковая сортировка быстрее в среднем на");
                GreenMessage($" {averageTime2 - averageTime1:F2} тиков");
            }
            else
            {
                Console.WriteLine("Среднее время сортировок одинаковое.");
            }
            Console.WriteLine("Нажмите любую клавишу, чтобы продолжить");
            Console.ReadKey();

            if (masiv.Length > 10)
            {
                ShowError("Массивы не могут быть выведены на экран, так как длина массива больше 10");
            }
            else
            {
                FunctionArray("Массив до сортировки", masiv);
                FunctionArray("После пузырьковой сортировки", FirstArray);
                FunctionArray("После сортировки перемешиванием", SecondArray);
            }
        }

        static double Calculate(double a, double b)
        {
            double result = Math.Pow(Math.Log(b), 2) / (Math.Cos(a) - 1);
            return result;
        }
        static void Game()
        {
            Console.ForegroundColor = ConsoleColor.DarkMagenta;
            Console.WriteLine(@"Вычислите значение функции:
                ln²(b)
        y = ─────────────
            cos(a) - 1         ");
            Console.ResetColor();

            double a;
            double b;

            while (true)
            {
                a = ReadNumber("Введите число a");

                if (Math.Cos(a) - 1 != 0)
                {
                    break;
                }

                ShowError("Знаменатель равен 0! Введите другое a.");
            }

            while (true)
            {
                b = ReadNumber("Введите число b");

                if (b > 0)
                {
                    break;
                }

                ShowError("b должно быть больше 0!");
            }

            double result = Calculate(a, b);
            GuessAnswer(result);
        }

        static void GuessAnswer(double result)
        {
            int attempts = 3;

            while (attempts > 0)
            {
                double answer = ReadNumber("Введите предполагаемый ответ");
                attempts--;

                if (Math.Round(result, 2) == Math.Round(answer, 2))
                {
                    GreenMessage("Твой ответ сошелся! Молодец!");
                    return;
                }

                ShowError("Твой ответ не сошелся!");

                if (attempts > 0)
                {
                    Console.WriteLine($"Осталось попыток: {attempts}");
                    Console.WriteLine("Попробуй еще раз!");
                }
            }

            ShowError("К сожалению Вы проиграли!");
            Console.Write("Правильный ответ был: ");
            GreenMessage($"{result:F2}");
        }


        static void DrawMap(int[,] map, int selectedRow, int selectedColumn, int shipLength, int rowStep, int columnStep)
        {
            for (int i = 0; i < map.GetLength(0); i++)
            {
                for (int j = 0; j < map.GetLength(1); j++)
                {
                    bool isPreview = false;
                    for (int offset = 0; offset < shipLength; offset++)
                    {
                        int row = selectedRow + offset * rowStep;
                        int column = selectedColumn + offset * columnStep;
                        if (row == i && column == j)
                        {
                            isPreview = true;
                            break;
                        }
                    }
                    if (isPreview)
                    {
                        Console.BackgroundColor = ConsoleColor.DarkRed;
                    }
                    if (map[i, j] == 0)
                    {
                        Console.Write(" . ");
                    }
                    else
                    {
                        Console.Write(" К ");
                    }
                    Console.ResetColor();
                }
                Console.WriteLine();
            }
        }

        // 0 — пусто, 1 — корабль, 2 — попадание, 3 — промах.
        // hideShips = true прячет корабли
        static void DrawBattleMap(int[,] map, bool hideShips, int selectedRow, int selectedColumn)
        {
            for (int i = 0; i < map.GetLength(0); i++)
            {
                for (int j = 0; j < map.GetLength(1); j++)
                {
                    if (i == selectedRow && j == selectedColumn)
                    {
                        Console.BackgroundColor = ConsoleColor.DarkRed;
                    }
                    if (map[i, j] == 1 && !hideShips)
                    {
                        Console.Write(" К ");
                    }
                    else if (map[i, j] == 2)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.Write(" X ");
                    }
                    else if (map[i, j] == 3)
                    {
                        Console.ForegroundColor = ConsoleColor.DarkGray;
                        Console.Write(" * ");
                    }
                    else
                    {
                        Console.Write(" . ");
                    }
                    Console.ResetColor();
                }
                Console.WriteLine();
            }
        }

        static void Main()
        {
            bool exit = false;

            while (!exit)
            {
                int choice = ShowMenu();

                Console.Clear();


                switch (choice)
                {
                    case 1:
                        Game();
                        break;
                    case 2:
                        AuthorPresentation.Show("11871-rick-rol.mp3");
                        continue;
                    case 3:
                        SortArray();
                        break;

                    case 4:
                        int mapSize = 5;
                        int[,] playerMap = new int[mapSize, mapSize];
                        int[,] enemyMap = new int[mapSize, mapSize];

                        int selectedRow = 0, selectedColumn = 0;
                        bool isHorizontal = true;

                        int[] lengthShip = new int[] { 3, 2, 1 };
                        int shipIndex = 0;
                        int direction = 0;
                        string placeMessage = "";

                        // расстановка игрока
                        while (true)
                        {
                            if (shipIndex == lengthShip.Length)
                            {
                                break;
                            }
                            int shipLengthBig = lengthShip[shipIndex];
                            int rowStep = 0, columnStep = 0;
                            switch (direction)
                            {
                                case 0:
                                    columnStep = 1;
                                    break;
                                case 1:
                                    rowStep = 1;
                                    break;
                                case 2:
                                    columnStep = -1;
                                    break;
                                case 3:
                                    rowStep = -1;
                                    break;
                            }
                            Console.Clear();
                            DrawMap(playerMap, selectedRow, selectedColumn, shipLengthBig, rowStep, columnStep);

                            Console.WriteLine();
                            Console.WriteLine($"Ставим корабль длиной {shipLengthBig}. Осталось кораблей: {lengthShip.Length - shipIndex}");
                            Console.WriteLine("Стрелки — двигать, R — повернуть, Enter — поставить, Escape — выйти");
                            if (placeMessage != "")
                            {
                                ShowError(placeMessage);
                                placeMessage = "";
                            }

                            ConsoleKey key = Console.ReadKey(true).Key;

                            if (key == ConsoleKey.UpArrow && selectedRow > 0)
                            {
                                selectedRow--;
                            }
                            else if (key == ConsoleKey.DownArrow && selectedRow < mapSize - 1)
                            {
                                selectedRow++;
                            }
                            else if (key == ConsoleKey.LeftArrow && selectedColumn > 0)
                            {
                                selectedColumn--;
                            }
                            else if (key == ConsoleKey.RightArrow && selectedColumn < mapSize - 1)
                            {
                                selectedColumn++;
                            }
                            else if (key == ConsoleKey.R)
                            {
                                direction++;
                                if (direction == 4)
                                {
                                    direction = 0;
                                }
                            }
                            else if (key == ConsoleKey.Enter)
                            {
                                int lastRow = selectedRow + (shipLengthBig - 1) * rowStep;
                                int lastColumn = selectedColumn + (shipLengthBig - 1) * columnStep;
                                bool fits = lastRow >= 0 && lastRow < mapSize && lastColumn >= 0 && lastColumn < mapSize;

                                if (!fits)
                                {
                                    placeMessage = "Корабль не помещается! Поверни его (R) или сдвинь.";
                                }
                                else
                                {
                                    bool canPlace = true;
                                    for (int offset = 0; offset < shipLengthBig; offset++)
                                    {
                                        int row = selectedRow + offset * rowStep;
                                        int column = selectedColumn + offset * columnStep;
                                        if (playerMap[row, column] != 0)
                                        {
                                            canPlace = false;
                                            break;
                                        }
                                    }

                                    if (canPlace)
                                    {
                                        for (int offset = 0; offset < shipLengthBig; offset++)
                                        {
                                            int row = selectedRow + offset * rowStep;
                                            int column = selectedColumn + offset * columnStep;
                                            playerMap[row, column] = 1;
                                        }
                                        shipIndex++;
                                    }
                                    else
                                    {
                                        placeMessage = "Здесь уже стоит корабль!";
                                    }
                                }
                            }
                            else if (key == ConsoleKey.Escape)
                            {
                                break;
                            }
                        }

                        Console.Clear();
                        DrawMap(playerMap, -1, -1, 0, 0, 0);
                        Console.WriteLine();

                        if (shipIndex < lengthShip.Length)
                        {
                            ShowError("Расстановка отменена.");
                            break;
                        }

                        GreenMessage("Расстановка завершена! Нажми любую клавишу, чтобы начать бой.");
                        Console.ReadKey(true);

                        // пасхалко

                        int[,] secretMap = new int[,]
                        {
                            { 0, 0, 0, 0, 0 },
                            { 0, 0, 1, 0, 0 },
                            { 0, 0, 1, 0, 0 },
                            { 0, 0, 1, 0, 0 },
                            { 0, 1, 1, 1, 0 }
                        };

                        bool isSecret = true;
                        for (int secretRow = 0; secretRow < mapSize; secretRow++)
                        {
                            for (int secretColumn = 0; secretColumn < mapSize; secretColumn++)
                            {
                                if (playerMap[secretRow, secretColumn] != secretMap[secretRow, secretColumn])
                                {
                                    isSecret = false;
                                }
                            }
                        }

                        if (isSecret)
                        {
                            Console.Clear();
                            DrawMap(playerMap, -1, -1, 0, 0, 0);
                            Console.WriteLine();
                            GreenMessage("Пасхалка! Вы моментально победили!");
                            break;
                        }

                        // расстановка у компа
                        Random random = new Random();
                        int enemyShipIndex = 0;

                        while (enemyShipIndex < lengthShip.Length)
                        {
                            int enemyShipLength = lengthShip[enemyShipIndex];
                            isHorizontal = random.Next(2) == 0;

                            int enemyRowStep = 0, enemyColumnStep = 0;
                            if (isHorizontal)
                            {
                                enemyColumnStep = 1;
                            }
                            else
                            {
                                enemyRowStep = 1;
                            }

                            int enemyRow = random.Next(mapSize);
                            int enemyColumn = random.Next(mapSize);

                            int enemyLastRow = enemyRow + (enemyShipLength - 1) * enemyRowStep;
                            int enemyLastColumn = enemyColumn + (enemyShipLength - 1) * enemyColumnStep;
                            bool enemyFits = enemyLastRow < mapSize && enemyLastColumn < mapSize;

                            if (enemyFits)
                            {
                                bool enemyCanPlace = true;
                                for (int enemyOffset = 0; enemyOffset < enemyShipLength; enemyOffset++)
                                {
                                    if (enemyMap[enemyRow + enemyOffset * enemyRowStep, enemyColumn + enemyOffset * enemyColumnStep] != 0)
                                    {
                                        enemyCanPlace = false;
                                        break;
                                    }
                                }

                                if (enemyCanPlace)
                                {
                                    for (int enemyOffset = 0; enemyOffset < enemyShipLength; enemyOffset++)
                                    {
                                        enemyMap[enemyRow + enemyOffset * enemyRowStep, enemyColumn + enemyOffset * enemyColumnStep] = 1;
                                    }
                                    enemyShipIndex++;
                                }
                            }
                        }

                        // сам бой
                        int shipCells = 0;
                        for (int i = 0; i < lengthShip.Length; i++)
                        {
                            shipCells += lengthShip[i];
                        }

                        int playerHits = 0;
                        int enemyHits = 0;
                        bool battleExit = false;
                        string lastMessage = "";

                        selectedRow = 0;
                        selectedColumn = 0;

                        while (playerHits < shipCells && enemyHits < shipCells)
                        {
                            Console.Clear();
                            Console.WriteLine("Ваше поле:");
                            DrawBattleMap(playerMap, false, -1, -1);
                            Console.WriteLine("\nПоле противника:");
                            DrawBattleMap(enemyMap, true, selectedRow, selectedColumn);
                            Console.WriteLine("\nСтрелки — прицел, Enter — выстрел, Escape — выйти из боя.");
                            Console.WriteLine($"Ваши попадания: {playerHits}/{shipCells} Попадания противника: {enemyHits}/{shipCells}");
                            Console.WriteLine(lastMessage);

                            ConsoleKey battleKey = Console.ReadKey(true).Key;

                            if (battleKey == ConsoleKey.UpArrow && selectedRow > 0)
                            {
                                selectedRow--;
                            }
                            else if (battleKey == ConsoleKey.DownArrow && selectedRow < mapSize - 1)
                            {
                                selectedRow++;
                            }
                            else if (battleKey == ConsoleKey.LeftArrow && selectedColumn > 0)
                            {
                                selectedColumn--;
                            }
                            else if (battleKey == ConsoleKey.RightArrow && selectedColumn < mapSize - 1)
                            {
                                selectedColumn++;
                            }
                            else if (battleKey == ConsoleKey.Escape)
                            {
                                battleExit = true;
                                break;
                            }
                            else if (battleKey == ConsoleKey.Enter)
                            {
                                if (enemyMap[selectedRow, selectedColumn] >= 2)
                                {
                                    lastMessage = "Вы уже стреляли в эту клетку!";
                                }
                                else if (enemyMap[selectedRow, selectedColumn] == 1)
                                {
                                    enemyMap[selectedRow, selectedColumn] = 2;
                                    playerHits++;
                                    lastMessage = "Попадание! Стреляйте ещё раз.";
                                }
                                else
                                {
                                    enemyMap[selectedRow, selectedColumn] = 3;
                                    lastMessage = "Мимо! Стреляет противник...";

                                    // ход энеми
                                    bool enemyTurn = true;
                                    while (enemyTurn && enemyHits < shipCells)
                                    {
                                        int shotRow;
                                        int shotColumn;
                                        do
                                        {
                                            shotRow = random.Next(mapSize);
                                            shotColumn = random.Next(mapSize);
                                        }
                                        while (playerMap[shotRow, shotColumn] >= 2);

                                        if (playerMap[shotRow, shotColumn] == 1)
                                        {
                                            playerMap[shotRow, shotColumn] = 2;
                                            enemyHits++;
                                            lastMessage += $"\nПротивник попал в клетку ({shotRow + 1}, {shotColumn + 1})!";
                                        }
                                        else
                                        {
                                            playerMap[shotRow, shotColumn] = 3;
                                            lastMessage += $"\nПротивник промахнулся ({shotRow + 1}, {shotColumn + 1}).";
                                            enemyTurn = false;
                                        }
                                    }
                                }
                            }
                        }

                        // итог боя
                        Console.Clear();
                        Console.WriteLine("Ваше поле:");
                        DrawBattleMap(playerMap, false, -1, -1);
                        Console.WriteLine("\nПоле противника:");
                        DrawBattleMap(enemyMap, false, -1, -1);
                        Console.WriteLine();

                        if (battleExit)
                        {
                            ShowError("Вы покинули бой.");
                        }
                        else if (playerHits == shipCells)
                        {
                            GreenMessage("Победа! Вы потопили все корабли противника!");
                        }
                        else
                        {
                            ShowError("Поражение! Противник потопил все ваши корабли.");
                        }

                        break;
                    case 5:
                        exit = ConfirmExit();
                        continue;
                }

                if (!exit)
                {
                    Console.WriteLine("\nНажмите любую клавишу, чтобы вернуться в меню...");

                    Console.ReadKey(true);
                }
            }
        }
    }
}