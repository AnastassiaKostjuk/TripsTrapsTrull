namespace TripsTrapsTrull;

public partial class ScorePage : ContentPage
{
	Label Scoreslbl;
	public ScorePage()
	{
        int gryffindorScore = Preferences.Get("Gryffindor", 0);
        int slytherinScore = Preferences.Get("Slytherin", 0);
        int hufflepuffScore = Preferences.Get("Hufflepuff", 0);
        int ravenclawScore = Preferences.Get("Ravenclaw", 0);
          
        //фоновое изображение
        var bgImage = new Image()
        {
            Aspect = Aspect.AspectFill,
            Source = "hogwarts.jpg"
        };

        Scoreslbl = new Label
        {
            Text = $"Gryffindor: {gryffindorScore}\nSlytherin: {slytherinScore}\nHufflepuff: {hufflepuffScore}\nRavenclaw: {ravenclawScore}",
            FontSize = 30,
            Margin = new Thickness(40, 4, 10, 0), //слева, сверху, справа, снизу
            TextColor = Colors.White,
            FontAttributes = FontAttributes.Bold,
            VerticalTextAlignment = TextAlignment.Center
        };
            

        Content = new Grid
        {
            Children =
            {
                bgImage,
                Scoreslbl
            }
        };
    }
}