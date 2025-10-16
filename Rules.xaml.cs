namespace TripsTrapsTrull;

public partial class Rules : ContentPage
{
	Label lbl;

	public Rules()
	{
        //фоновое изображение
        var bgImage = new Image()
		{
			Aspect = Aspect.AspectFill,
			Source = "hogwarts.jpg"
		};

		lbl = new Label
		{
			Text =
            "❾¾ Rules\n\n" +
            "❾¾ Choose a Hogwarts house (Gryffindor, Slytherin, Hufflepuff, or Ravenclaw). The computer randomly picks a different house.\n\n" +
            "❾¾ Players take turns placing their symbol in an empty cell.\n\n" +
            "❾¾ The player taps a cell to place their symbol; the computer responds with its move.\n\n" +
            "❾¾ The computer plays in \"smart\" mode (tries to win or block, 70% chance) or \"weak\" mode (random moves, 30% chance).\n\n" +
            "❾¾ The game ends when a player gets three symbols in a row, column, or diagonal, or when all cells are filled (draw).\n\n" +
            "❾¾ After the game ends, reset to start a new game and choose a house again or go back to the main page.",
			FontSize = 20,
            Margin = new Thickness(40, 0, 10, 0), //слева, сверху, справа, снизу
            TextColor = Colors.White,
            FontAttributes = FontAttributes.Bold,
            VerticalTextAlignment = TextAlignment.Center
        };

		Content = new Grid
		{
			Children =
			{
				bgImage,
				lbl
			}
		};
	}
}