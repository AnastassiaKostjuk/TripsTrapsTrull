using Microsoft.Maui.Controls.Shapes; //классы для создания UI-элементов, таких как Border с закруглёнными углами
using Microsoft.Maui.Layouts; //классы для работы с макетами, например, AbsoluteLayout

namespace TripsTrapsTrull;
public partial class TripsTrapsTrullPage : ContentPage
{
    Border[,] boardCells = new Border[3, 3]; //массив 3x3 для хранения ячеек игрового поля (UI-элементы Border)
    Border[] borderLines; //массив для хранения линий, формирующих рамку игрового поля
    string[,] boardState = new string[3, 3]; //массив 3x3 для отслеживания состояния поля (G/S/H/R для факультетов или null для пустых ячеек)
    CollectionView pickerView; //CollectionView для выбора факультета игрока
    ColoredItem selectedItem; //выбранный игроком факультет (объект ColoredItem)
    ColoredItem computerItem; //факультет компьютера (объект ColoredItem)
    Button playerButton; //кнопка для начала игры
    bool GameOver = false; //закончена ли игра (true — игра окончена, false — продолжается)
    bool isSmartMode; //играет ли компьютер в "умном" режиме (пытается выиграть/блокировать) или в "слабом" (случайные ходы)
    int gryffindorScore = 0; // Счёт для Гриффиндора
    int slytherinScore = 0; // Счёт для Слизерина
    int hufflepuffScore = 0; // Счёт для Пуффендуя
    int ravenclawScore = 0; // Счёт для Когтеврана
    int computerScore = 0;
    Label scorelbl; // Метка для отображения счёта


    //список факультетов с их буквами и цветами
    List<ColoredItem> items = new()
    {
        new ColoredItem { Text = "G", Color = Colors.Red }, //гриффиндор (G, красный цвет)
        new ColoredItem { Text = "S", Color = Colors.Green }, //слизерин (S, зелёный цвет)
        new ColoredItem { Text = "H", Color = Colors.Yellow }, //пуффендуй (H, жёлтый цвет)
        new ColoredItem { Text = "R", Color = Colors.Blue } //когтевран (R, синий цвет)
    };

    //координаты линий рамки игрового поля (x, y, ширина, высота)
    Rect[] lineRects = new[]
    {
        new Rect(0.45, 0.5, 388, 30), //верхняялиния
        new Rect(0.4, 0.7, 388, 30), //нижняя линия
        new Rect(0.313, 0.7, 30, 350), //левая линия
        new Rect(0.690, 0.7, 30, 350) //правая линия
    };

    //класс для представления факультета с текстом и цветом
    public class ColoredItem
    {
        public string Text { get; set; } //свойство для хранения буквы факультета (G, S, H, R)
        public Color Color { get; set; } //свойство для хранения цвета факультета
    }

    public TripsTrapsTrullPage() 
    {
        gryffindorScore = Preferences.Get("Gryffindor", 0);
        slytherinScore = Preferences.Get("Slytherin", 0);
        hufflepuffScore = Preferences.Get("Hufflepuff", 0);
        ravenclawScore = Preferences.Get("Ravenclaw", 0);


        //фоновое изображение
        var bgImage = new Image
        {
            Aspect = Aspect.AspectFill, //режим заполнения изображения (растягивается, сохраняя пропорции)
            Source = "hogwarts.jpg" //путь к изображению фона (hogwarts.jpg)
        };

        //коллекция для выбора факультета
        pickerView = new CollectionView
        {
            Margin = new Thickness(20, 0), // отступы по горизонтали (20 пикселей слева и справа)
            ItemsSource = items, //список факультетов как источник данных
            SelectionMode = SelectionMode.Single, //разрешается выбрать только один элемент
            ItemsLayout = new LinearItemsLayout(ItemsLayoutOrientation.Horizontal) { ItemSpacing = 33 }, //горизонтальное расположение элементов с отступом 33 пикселя
            ItemTemplate = new DataTemplate(() => //шаблон для отображения каждого факультета
            {
                var label = new Label //создаётся текстовая метка для отображения буквы факультета
                {
                    FontSize = 24, //размер шрифта метки (24)
                    HorizontalOptions = LayoutOptions.Center, //центрирует метку по горизонтали
                    VerticalOptions = LayoutOptions.Center //центрирует метку по вертикали
                };
                label.SetBinding(Label.TextProperty, "Text"); //привязывает текст метки к свойству Text объекта ColoredItem
                label.SetBinding(Label.TextColorProperty, "Color"); //привязывает цвет текста метки к свойству Color объекта ColoredItem
                return new ContentView { Padding = new Thickness(10), Content = label }; //оборачивает метку в контейнер с отступами (10 пикселей)
            })
        };

        //обработчик события выбора факультета
        pickerView.SelectionChanged += (s, e) =>
        {
            selectedItem = e.CurrentSelection.FirstOrDefault() as ColoredItem; //сохраняет выбранный факультет в selectedItem
            if (selectedItem != null) //проверка, выбран ли факультет
            {
                Console.WriteLine($"Your player: {selectedItem.Text}"); //вывод в консоль(выбранный факультет)
            }
        };

        //рамка для стилизации коллекции выбора факультета
        var pickerFrame = new Frame
        {
            Content = pickerView, //устанавливает коллекцию pickerView как содержимое рамки
            CornerRadius = 35, // радиус скругления углов рамки (35)
            Padding = new Thickness(10), // внутренние отступы рамки (10 пикселей)
            BackgroundColor = Colors.Black, //чёрный фон рамки
            HasShadow = false //отключена тень для рамки
        };

        //кнопка "Начать игру"
        playerButton = new Button
        {
            Text = "Start Game", //текст кнопки
            CornerRadius = 25, //радиус скругления углов кнопки (25)
            BackgroundColor = Colors.Black, //чёрный фон кнопки
            TextColor = Colors.White //белый цвет текста кнопки
        };
        playerButton.Clicked += PlayerButton_Clicked; //обработчик события нажатия на кнопку

        scorelbl = new Label
        {
            Text = $"Gryffindor: {gryffindorScore} Slytherin: {slytherinScore}\nHufflepuff: {hufflepuffScore} Ravenclaw: {ravenclawScore}", //начальный текст счёта
            FontSize = 20,
            TextColor = Colors.GhostWhite,
            FontAttributes = FontAttributes.Bold,
            VerticalTextAlignment = TextAlignment.Center,
            HorizontalTextAlignment = TextAlignment.Center,
            LineBreakMode = LineBreakMode.WordWrap,
            IsVisible = false
        };

        //макет AbsoluteLayout для точного позиционирования элементов
        var layout = new AbsoluteLayout();

        //размеры и положение фонового изображения (растягивается на всю страницу)
        AbsoluteLayout.SetLayoutBounds(bgImage, new Rect(0, 0, 1, 1));
        AbsoluteLayout.SetLayoutFlags(bgImage, AbsoluteLayoutFlags.All); //изображение занимает всю область
        layout.Children.Add(bgImage); //добавляет фоновое изображение в макет

        //размеры и положение рамки выбора факультета
        AbsoluteLayout.SetLayoutBounds(pickerFrame, new Rect(0.5, 0.05, 300, 80));
        AbsoluteLayout.SetLayoutFlags(pickerFrame, AbsoluteLayoutFlags.PositionProportional); //позиционирует рамку пропорционально (центр по горизонтали, 5% от верха)
        layout.Children.Add(pickerFrame); //добавляет рамку в макет

        //размеры и положение кнопки "Начать игру"
        AbsoluteLayout.SetLayoutBounds(playerButton, new Rect(0.5, 0.2, 200, 50));
        AbsoluteLayout.SetLayoutFlags(playerButton, AbsoluteLayoutFlags.PositionProportional); //позиционирует кнопку пропорционально (центр по горизонтали, 20% от верха)
        layout.Children.Add(playerButton); //добавляет кнопку в макет

        //размеры и положение label счёт
        AbsoluteLayout.SetLayoutBounds(scorelbl, new Rect(0.5, 0.23, 300, 50));
        AbsoluteLayout.SetLayoutFlags(scorelbl, AbsoluteLayoutFlags.PositionProportional);
        layout.Children.Add(scorelbl);

        //линии рамки игрового поля
        borderLines = new Border[lineRects.Length]; //нициализирует массив линий размером, равным количеству координат
        for (int i = 0; i < lineRects.Length; i++) //перебирает координаты линий
        {
            var line = new Border //линия (Border) для рамки
            {
                BackgroundColor = Colors.White, //белый цвет фона линии
                StrokeShape = new RoundRectangle { CornerRadius = new CornerRadius(20) }, //скруглённые углы линии
                IsVisible = false //линия скрыта по умолчанию
            };
            AbsoluteLayout.SetLayoutBounds(line, lineRects[i]); //устанавливается положение линии из массива lineRects
            AbsoluteLayout.SetLayoutFlags(line, AbsoluteLayoutFlags.PositionProportional); //позиционирует линию пропорционально
            borderLines[i] = line; //сохраняет линию в массив
            layout.Children.Add(line); //добавляет линию в макет
        }

        //ячейки игрового поля
        double cellSize = 90; //размер ячейки (90x90 пикселей)
        double spacing = 55; //расстояние между ячейками (55 пикселей)
        for (int row = 0; row < 3; row++) //перебирает строки игрового поля
        {
            for (int col = 0; col < 3; col++) //перебирает столбцы игрового поля
            {
                var cell = new Border //создаёт ячейку (Border) для игрового поля
                {
                    Stroke = Colors.White, //белую обводка ячейки
                    StrokeThickness = 2, //толщина обводки (2 пикселя)
                    BackgroundColor = Colors.Transparent, //прозрачный фон ячейки
                    WidthRequest = cellSize, //ширина ячейки
                    HeightRequest = cellSize, //высота ячейки
                    StrokeShape = new RoundRectangle { CornerRadius = new CornerRadius(10) }, //скруглённые углы ячейки
                    IsVisible = false //ячейка скрыта по умолчанию
                };
                double x = (col * (cellSize + spacing)) + 16; //вычисляет координату X для ячейки (с учётом столбца и смещения)
                double y = (row * (cellSize + spacing)) + 280; //вычисляет координату Y для ячейки (с учётом строки и смещения)
                AbsoluteLayout.SetLayoutBounds(cell, new Rect(x, y, cellSize, cellSize)); //положение и размер ячейки
                AbsoluteLayout.SetLayoutFlags(cell, AbsoluteLayoutFlags.None); //позиция ячейки задана в пикселях
                boardCells[row, col] = cell; //сохраняет ячейку в массив
                layout.Children.Add(cell); //добавляет ячейку в макет
            }
        }
        Content = layout; //макет как содержимое страницы
    }

    //обработчик нажатия на кнопку "Начать игру"
    private async void PlayerButton_Clicked(object sender, EventArgs e)
    {
        if (selectedItem == null) //проверка, выбран ли факультет игроком
        {
            await DisplayAlert("Error", "Please, choose your player!", "OK"); //ошибка, если факультет не выбран
            return; //прерывает выполнение метода
        }
        await DisplayAlert("Player", $"You chose: {selectedItem.Text}", "Start!"); //показывает уведомление с выбранным факультетом
        playerButton.IsVisible = false; //скрывает кнопку "Начать игру"
        pickerView.IsVisible = false; //скрывает коллекцию выбора факультета
        scorelbl.IsVisible = true;
        //выбор факультета для компьютера
        var computerChoices = items.Where(i => i.Text != selectedItem.Text).ToList(); //список факультетов, исключая выбранный игроком
        var rnd = new Random(); //объект для генерации случайных чисел
        computerItem = computerChoices[rnd.Next(computerChoices.Count)]; //случайно выбираем факультет для компьютера
        //выбор режима ИИ (один раз за игру)
        isSmartMode = rnd.Next(10) < 7; // умный режим с вероятностью 70% (true — умный, false — слабый)
        //показываем рамку и ячейки
        foreach (var line in borderLines) //перебираем линии рамки
        {
            line.IsVisible = true; //делает линию видимой
        }
        //очищаем ячейки и состояние
        for (int r = 0; r < 3; r++) //перебирает строки игрового поля
        {
            for (int c = 0; c < 3; c++) //перебирает столбцы игрового поля
            {
                var cell = boardCells[r, c]; //получает ячейку по индексам
                cell.GestureRecognizers.Clear(); //удаляет все старые обработчики жестов
                var tap = new TapGestureRecognizer(); //создаёт новый обработчик нажатия
                tap.Tapped += OnCellTapped; //назначает обработчик для события нажатия
                cell.GestureRecognizers.Add(tap); //добавляет обработчик к ячейке
                cell.IsVisible = true; //делает ячейку видимой
                cell.Content = null; //очищает содержимое ячейки
                boardState[r, c] = null; //сбрасывает состояние ячейки в массиве
            }
        }
    }

    //возвращает имя файла изображения для указанного факультета
    private string GetImageForPlayer(string playerText)
    {
        return playerText switch //switch для выбора изображения по тексту факультета
        {
            "G" => "gryffindor.png", //изображение для Гриффиндора
            "S" => "slytherin.png", //изображение для Слизерина
            "H" => "hufflepuff.png", //изображение для Пуффендуя
            "R" => "ravenclaw.png", //изображение для Когтеврана
            _ => "" //возвращает пустую строку для неизвестного значения
        };
    }

    //обработчик нажатия на ячейку игрового поля
    private async void OnCellTapped(object sender, EventArgs e)
    {
        if (GameOver) return; //прерывает выполнение, если игра окончена
        var tappedCell = sender as Border; //приводит отправителя события к типу Border
        if (tappedCell?.Content != null) return; //прерывает выполнение, если ячейка уже занята
        //находим координаты ячейки
        int row = -1, col = -1; //инициализирует переменные для хранения индексов ячейки
        for (int r = 0; r < 3; r++) //перебирает строки
        {
            for (int c = 0; c < 3; c++) //перебирает столбцы
            {
                if (boardCells[r, c] == tappedCell) //проверяет, совпадает ли ячейка с нажатой
                {
                    row = r; //сохраняет индекс строки
                    col = c; //сохраняет индекс столбца
                    break; //прерывает внутренний цикл
                }
            }
        }
        if (row == -1 || col == -1) return; //прерывает выполнение, если ячейка не найдена
        //устанавливаем ход игрока
        boardState[row, col] = selectedItem.Text; //записывает символ игрока в массив состояния
        tappedCell.Content = new Image //устанавливает изображение в ячейку
        {
            Source = GetImageForPlayer(selectedItem.Text), //получает изображение для факультета игрока
            Aspect = Aspect.AspectFit //устанавливает режим отображения изображения (сохраняет пропорции)
        };
        // Проверяем победу игрока
        if (CheckWin(selectedItem.Text)) //проверяет, выиграл ли игрок
        {
            GameOver = true; //устанавливает флаг окончания игры
            //добавляем 10 очков к счёту выбранного факультета
            switch (selectedItem.Text)
            {
                case "G":
                    gryffindorScore += 10;
                    Preferences.Set("Gryffindor", gryffindorScore);
                    break;
                case "S":
                    slytherinScore += 10;
                    Preferences.Set("Slytherin", slytherinScore);
                    break;
                case "H":
                    hufflepuffScore += 10;
                    Preferences.Set("Hufflepuff", hufflepuffScore);
                    break;
                case "R":
                    ravenclawScore += 10;
                    Preferences.Set("Ravenclaw", ravenclawScore);
                    break;
            }
            scorelbl.Text = $"Gryffindor: {gryffindorScore} Slytherin: {slytherinScore} Hufflepuff: {hufflepuffScore} Ravenclaw: {ravenclawScore}";
            await DisplayAlert("Victory!", $"{selectedItem.Text} wins!", "OK"); //показывает уведомление о победе
            ResetGame(); //сбрасывает игру
            return; //прерывает выполнение
        }
        //проверяем ничью
        if (!boardState.Cast<string>().Any(cell => string.IsNullOrEmpty(cell))) //проверяет, остались ли пустые ячейки
        {
            GameOver = true; //устанавливает флаг окончания игры
            await DisplayAlert("Draw", "It's a tie!", "OK"); //показывает уведомление о ничьей
            ResetGame(); //сбрасывает игру
            return; //прерывает выполнение
        }
        //ход компьютера
        await MakeComputerMove(); //вызывает ход компьютера
    }

    //проверяет, есть ли победа для указанного игрока
    private bool CheckWin(string player)
    {
        for (int i = 0; i < 3; i++) //перебирает индексы для строк и столбцов
        {
            if (boardState[i, 0] == player && boardState[i, 1] == player && boardState[i, 2] == player) return true; //проверяет победу по строке
            if (boardState[0, i] == player && boardState[1, i] == player && boardState[2, i] == player) return true; //проверяет победу по столбцу
        }
        if (boardState[0, 0] == player && boardState[1, 1] == player && boardState[2, 2] == player) return true; //проверяет победу по главной диагонали
        if (boardState[0, 2] == player && boardState[1, 1] == player && boardState[2, 0] == player) return true; //проверяет победу по побочной диагонали
        return false; //возвращает false, если победы нет
    }

    //выполняет ход компьютера
    private async Task MakeComputerMove()
    {
        if (GameOver) return; //прерывает выполнение, если игра окончена
        var rnd = new Random(); //создаёт объект для генерации случайных чисел
        (int row, int col)? move = null; //инициализирует переменную для хранения координат хода
        if (isSmartMode) //проверяет, включён ли умный режим
        {
            move = TryWinOrBlock(computerItem.Text) ?? TryWinOrBlock(selectedItem.Text); //пытается найти ход для победы или блокировки
        }
        if (move == null) //если ход не найден (или слабый режим)
        {
            var emptyCells = new List<(int row, int col)>(); //создаёт список пустых ячеек
            for (int r = 0; r < 3; r++) //перебирает строки
            {
                for (int c = 0; c < 3; c++) //перебирает столбцы
                {
                    if (string.IsNullOrEmpty(boardState[r, c])) //проверяет, пуста ли ячейка
                    {
                        emptyCells.Add((r, c)); //добавляет координаты пустой ячейки в список
                    }
                }
            }
            if (emptyCells.Count == 0) //проверяет, остались ли пустые ячейки
            {
                GameOver = true; //устанавливает флаг окончания игры
                await DisplayAlert("Draw", "It's a tie!", "OK"); //показывает уведомление о ничьей
                ResetGame(); //сбрасывает игру
                return; //прерывает выполнение
            }
            move = emptyCells[rnd.Next(emptyCells.Count)]; //выбирает случайную пустую ячейку
        }
        await Task.Delay(1000); //задерживает выполнение на 1 секунду для имитации "размышления" компьютера
        boardState[move.Value.row, move.Value.col] = computerItem.Text; //записывает символ компьютера в массив состояния
        var cell = boardCells[move.Value.row, move.Value.col]; //получает ячейку по координатам хода
        cell.Content = new Image { Source = GetImageForPlayer(computerItem.Text), Aspect = Aspect.AspectFit }; //устанавливает изображение для факультета компьютера
        if (CheckWin(computerItem.Text)) //проверяет, выиграл ли компьютер
        {
            GameOver = true; //устанавливает окончание игры
            computerScore += 10;
            await DisplayAlert("Defeat!", $"{computerItem.Text} (Computer) wins!", "OK"); //показывает уведомление о победе компьютера
            ResetGame(); //сбрасывает игру
        }
        else if (!boardState.Cast<string>().Any(cell => string.IsNullOrEmpty(cell))) //проверяет, остались ли пустые ячейки
        {
            GameOver = true; //устанавливает окончание игры
            await DisplayAlert("Draw", "It's a tie!", "OK"); //показывает уведомление о ничьей
            ResetGame(); //сбрасывает игру
        }
    }

    //проверяет, есть ли возможность выиграть или заблокировать ход
    private (int row, int col)? TryWinOrBlock(string symbol)
    {
        //проверка строк
        for (int r = 0; r < 3; r++) //перебирает строки
        {
            if (boardState[r, 0] == symbol && boardState[r, 1] == symbol && string.IsNullOrEmpty(boardState[r, 2])) //проверяет, можно ли выиграть/блокировать в строке (правая ячейка пуста)
                return (r, 2); //возвращает координаты правой ячейки
            if (boardState[r, 0] == symbol && string.IsNullOrEmpty(boardState[r, 1]) && boardState[r, 2] == symbol) //проверяет, можно ли выиграть/блокировать в строке (средняя ячейка пуста)
                return (r, 1); //возвращает координаты средней ячейки
            if (string.IsNullOrEmpty(boardState[r, 0]) && boardState[r, 1] == symbol && boardState[r, 2] == symbol) //проверяет, можно ли выиграть/блокировать в строке (левая ячейка пуста)
                return (r, 0); //возвращает координаты левой ячейки
        }
        //проверка столбцов
        for (int c = 0; c < 3; c++) //перебирает столбцы
        {
            if (boardState[0, c] == symbol && boardState[1, c] == symbol && string.IsNullOrEmpty(boardState[2, c])) //проверяет, можно ли выиграть/блокировать в столбце (нижняя ячейка пуста)
                return (2, c); //возвращает координаты нижней ячейки
            if (boardState[0, c] == symbol && string.IsNullOrEmpty(boardState[1, c]) && boardState[2, c] == symbol) //проверяет, можно ли выиграть/блокировать в столбце (средняя ячейка пуста)
                return (1, c); //возвращает координаты средней ячейки
            if (string.IsNullOrEmpty(boardState[0, c]) && boardState[1, c] == symbol && boardState[2, c] == symbol) //проверяет, можно ли выиграть/блокировать в столбце (верхняя ячейка пуста)
                return (0, c); //возвращает координаты верхней ячейки
        }
        //проверка главной диагонали
        if (boardState[0, 0] == symbol && boardState[1, 1] == symbol && string.IsNullOrEmpty(boardState[2, 2])) //проверяет, можно ли выиграть/блокировать на главной диагонали (нижний правый угол пуст)
            return (2, 2); //возвращает координаты нижнего правого угла
        if (boardState[0, 0] == symbol && string.IsNullOrEmpty(boardState[1, 1]) && boardState[2, 2] == symbol) //проверяет, можно ли выиграть/блокировать на главной диагонали (центр пуст)
            return (1, 1); //возвращает координаты центра
        if (string.IsNullOrEmpty(boardState[0, 0]) && boardState[1, 1] == symbol && boardState[2, 2] == symbol) //проверяет, можно ли выиграть/блокировать на главной диагонали (верхний левый угол пуст)
            return (0, 0); //возвращает координаты верхнего левого угла
        // Проверка побочной диагонали
        if (boardState[0, 2] == symbol && boardState[1, 1] == symbol && string.IsNullOrEmpty(boardState[2, 0])) //проверяет, можно ли выиграть/блокировать на побочной диагонали (нижний левый угол пуст)
            return (2, 0); //возвращает координаты нижнего левого угла
        if (boardState[0, 2] == symbol && string.IsNullOrEmpty(boardState[1, 1]) && boardState[2, 0] == symbol) //проверяет, можно ли выиграть/блокировать на побочной диагонали (центр пуст)
            return (1, 1); //возвращает координаты центра
        if (string.IsNullOrEmpty(boardState[0, 2]) && boardState[1, 1] == symbol && boardState[2, 0] == symbol) //проверяет, можно ли выиграть/блокировать на побочной диагонали (верхний правый угол пуст)
            return (0, 2); //возвращает координаты верхнего правого угла
        return null; //возвращает null, если нет хода для победы или блокировки
    }

    //сбрасывает игру в начальное состояние
    private async void ResetGame()
    {
        GameOver = false; //сбрасывает флаг окончания игры
        selectedItem = null; //сбрасывает выбранный факультет игрока
        computerItem = null; //сбрасывает факультет компьютера
        isSmartMode = false; //сбрасывает режим ИИ
        // Очищаем поле
        for (int r = 0; r < 3; r++) //перебирает строки
        {
            for (int c = 0; c < 3; c++) //перебирает столбцы
            {
                var cell = boardCells[r, c]; //получает ячейку по индексам
                cell.GestureRecognizers.Clear(); //удаляет все обработчики жестов
                cell.Content = null; //очищает содержимое ячейки
                boardState[r, c] = null; //сбрасывает состояние ячейки в массиве
                cell.IsVisible = false; //скрывает ячейку
            }
        }
        //скрываем рамку
        foreach (var line in borderLines) //перебирает линии рамки
        {
            line.IsVisible = false; //скрывает линию
        }
        //показываем интерфейс
        pickerView.SelectedItem = null; //сбрасывает выбор в коллекции факультетов
        playerButton.IsVisible = true; //делает кнопку "Начать игру" видимой
        pickerView.IsVisible = true; //делает коллекцию выбора факультета видимой
        scorelbl.IsVisible = false; //
        await DisplayAlert("Game Reset", "Choose your player to start a new game or go back to the main page.", "OK"); //показывает уведомление о сбросе игры
    }
}