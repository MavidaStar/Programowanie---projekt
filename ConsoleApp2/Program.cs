List<string> allowedSigns = ["rock", "paper", "scissors", "fire", "water", "air", "lightning", "tree"];

Dictionary<string, List<string>> winningMap = [];
winningMap["rock"] = ["scissors", "fire", "tree"];
winningMap["paper"] = ["rock", "lightning", "water", "air"];
winningMap["scissors"] = ["paper", "air", "tree"];
winningMap["fire"] = ["paper", "tree", "scissors"];
winningMap["water"] = ["scissors", "fire", "rock", "lighting"];
winningMap["air"] = ["fire", "rock", "lighting", "water"];

string GetCorrectSign(string playerName)
{
    Console.WriteLine($"{playerName}, choose your sign ({string.Join('/', allowedSigns)})");
    string sign = Console.ReadLine()!;

    while (!allowedSigns.Contains(sign, StringComparer.OrdinalIgnoreCase))
    {
        Console.WriteLine($"{playerName}, choose correct sign ({string.Join('/', allowedSigns)})");
        sign = Console.ReadLine()!;
    }
    return sign;
}

const StringComparison stringComparison = StringComparison.OrdinalIgnoreCase;
int firstPlayerPoints = 0;
int secondPlayerPoints = 0;

Console.WriteLine("Player 1, what's your name?");
string firstPlayerName = Console.ReadLine()!;

Console.WriteLine("Player 2, what's your name?");
string secondPlayerName = Console.ReadLine()!;

Console.WriteLine("How many wins?");
string maxWinsText = Console.ReadLine()!;

bool parsingResult = uint.TryParse(maxWinsText, out uint maxWins);

while (!parsingResult || maxWins <= 0)
{
    Console.WriteLine("How many wins?");
    maxWinsText = Console.ReadLine()!;
    parsingResult = uint.TryParse(maxWinsText, out maxWins);
}

while (firstPlayerPoints < maxWins && secondPlayerPoints < maxWins)
{
    Console.WriteLine("Let's play Rock-Paper-Scissors!");

    string firstSign = GetCorrectSign(firstPlayerName); 
    string secondSign = GetCorrectSign(secondPlayerName); 

    List<string> signsLosingWithFirstSign = winningMap[firstSign];

    if (firstSign.Equals(secondSign, stringComparison))
    {
        Console.WriteLine("It's a draw!");
    }

    else if (signsLosingWithFirstSign.Contains(secondSign, StringComparer.OrdinalIgnoreCase))
    {
        Console.WriteLine($"{firstPlayerName} won!");  
        firstPlayerPoints += 1;    
    }

    else
    {
        Console.WriteLine($"{secondPlayerName} won!");
        secondPlayerPoints += 1;
    }

    Console.WriteLine($"{firstPlayerName}: {firstPlayerPoints}");
    Console.WriteLine($"{secondPlayerName}: {secondPlayerPoints}");

    if ((firstPlayerPoints >= maxWins || secondPlayerPoints >= maxWins))
    {
        break;
    }
}
