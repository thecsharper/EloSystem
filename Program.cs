var elo = new EloSystem();
var playerA = new Player("A", 1200);
var playerB = new Player("B", 2000);

Console.WriteLine($"Initial: A={playerA.Rating}, B={playerB.Rating}");
elo.UpdateRatings(playerA, playerB); // A wins
Console.WriteLine($"After A wins: A={playerA.Rating}, B={playerB.Rating}");

var playerC = new Player("C", 1500);
var playerD = new Player("D", 1500);

Console.WriteLine($"Initial: C={playerC.Rating}, D={playerD.Rating}");
elo.UpdateRatings(playerC, playerD, true); // Draw
Console.WriteLine($"After C-D draw: C={playerC.Rating}, D={playerD.Rating}");

public class Player(string name, int initialRating = 1500)
{
    public int Rating { get; set; } = initialRating;

    public string Name { get; } = name;
}

public class EloSystem
{
    private const int KFactor = 32; // K-factor for casual play, adjustable

    public void UpdateRatings(Player winner, Player loser)
    {
        var expectedWin = 1 / (1 + Math.Pow(10, (loser.Rating - winner.Rating) / 400.0));
        var expectedLoss = 1 / (1 + Math.Pow(10, (winner.Rating - loser.Rating) / 400.0));

        var ratingChange = (int)Math.Round(KFactor * (1 - expectedWin)); // Winner gains
        winner.Rating += ratingChange;
        loser.Rating -= ratingChange; // Loser loses the same amount
    }

    public void UpdateRatings(Player player1, Player player2, bool isDraw)
    {
        double expected1 = 1 / (1 + Math.Pow(10, (player2.Rating - player1.Rating) / 400.0));
        double expected2 = 1 / (1 + Math.Pow(10, (player1.Rating - player2.Rating) / 400.0));

        var change1 = (int)Math.Round(KFactor * (isDraw ? 0.5 - expected1 : (expected1 < 0.5 ? 1 - expected1 : 0 - expected1)));
        var change2 = (int)Math.Round(KFactor * (isDraw ? 0.5 - expected2 : (expected2 < 0.5 ? 1 - expected2 : 0 - expected2)));

        player1.Rating += change1;
        player2.Rating += change2;
    }
}