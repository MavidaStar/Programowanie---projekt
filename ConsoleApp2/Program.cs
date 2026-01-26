List<string> allowedSigns = ["rock", "paper", "scissors", "gun", "lightning", "devil", "dragon", "water", "air", "sponge", "wolf", "tree", "human", "snake", "fire"];

Dictionary<string, List<string>> winningMap = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);
winningMap["rock"] = ["fire", "scissors", "snake", "human", "tree", "wolf", "sponge"];
winningMap["paper"] = ["rock", "gun", "lightning", "devil", "dragon", "water", "air"];
winningMap["scissors"] = ["air", "paper", "sponge", "wolf", "tree", "human", "snake"];
winningMap["gun"] = ["wolf", "tree", "human", "snake", "scissors", "fire", "rock"];
winningMap["lightning"] = ["tree", "human", "snake", "scissors", "fire", "rock", "gun"];
winningMap["devil"] = ["human", "snake", "scissors", "fire", "rock", "gun", "lightning"];
winningMap["dragon"] = ["human", "snake", "scissors", "fire", "rock", "gun", "lightning", "devil"];
winningMap["water"] = ["scissors", "fire", "rock", "gun", "lightning", "devil", "dragon"];
winningMap["air"] = ["fire", "rock", "gun", "lightning", "devil", "dragon", "water"];
winningMap["sponge"] = ["gun", "lightning", "devil", "dragon", "water", "air", "paper"];
winningMap["wolf"] = ["lightning", "devil", "dragon", "water", "air", "paper", "sponge"];
winningMap["tree"] = ["devil", "dragon", "water", "air", "paper", "sponge", "wolf"];
winningMap["human"] = ["dragon", "water", "air", "paper", "sponge", "wolf", "tree"];
winningMap["snake"] = ["water", "air", "paper", "sponge", "wolf", "tree", "human"];
winningMap["fire"] = ["paper", "sponge", "wolf", "tree", "human", "snake", "scissors"];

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
    Console.WriteLine("Let's play Rock-Paper-Scissors EXTRA 15!");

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
