using Microsoft.Maui.Layouts;
using CommunityToolkit.Maui.Views;

namespace TripsTrapsTrull;

public partial class StartPage : ContentPage
{
    public StartPage()
    {
        // Фоновое изображение
        var bgImage = new Image
        {
            Source = "harrypotter.jpg",
            Aspect = Aspect.AspectFill
        };

        // Затемнение фона (чтобы текст лучше читался)
        var overlay = new BoxView
        {
            BackgroundColor = Color.FromRgba(0, 0, 0, 0.3)
        };

        // Создаем три иконки с подписями
        var rulesItem = CreateIconWithLabel("rules.png", "Rules", async () =>
        {
            await Navigation.PushAsync(new Rules());
        });

        var playItem = CreateIconWithLabel("play.png", "Play", async () =>
        {
            await Navigation.PushAsync(new TripsTrapsTrullPage());
        });

        var scoreItem = CreateIconWithLabel("score.png", "Scores", async () =>
        {
            await Navigation.PushAsync(new ScorePage());
        });

        // Горизонтальное размещение
        var iconRow = new HorizontalStackLayout
        {
            Spacing = 40,
            Padding = new Thickness(0, 40),
            HorizontalOptions = LayoutOptions.Center,
            VerticalOptions = LayoutOptions.Center,
            Children = { rulesItem, playItem, scoreItem }
        };

        // Основной макет
        Content = new Grid
        {
            Children =
            {
                bgImage,    // фон
                overlay,    // затемнение
                iconRow     // иконки
            }
        };
    }

    // Метод для создания иконки с подписью
    private View CreateIconWithLabel(string imageSource, string labelText, Func<Task> onTap)
    {
        var image = new Image
        {
            Source = imageSource,
            WidthRequest = 60,
            HeightRequest = 60
        };

        var label = new Label
        {
            Text = labelText,
            FontSize = 20,
            TextColor = Colors.White,
            FontAttributes = FontAttributes.Bold,
            HorizontalTextAlignment = TextAlignment.Center
        };

        var layout = new VerticalStackLayout
        {
            Spacing = 5,
            HorizontalOptions = LayoutOptions.Center,
            Children = { image, label }
        };

        layout.GestureRecognizers.Add(new TapGestureRecognizer
        {
            Command = new Command(async () => await onTap())
        });

        return layout;
    }
}
