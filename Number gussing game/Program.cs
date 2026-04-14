Random rand = new Random();
int num = 0;
num = rand.Next(1, 50);
Console.WriteLine("Enter a number between 1 and 50, this is your guess (you only have 10 attempts): ");
int guess = 0;
int attempts = 0;

while (attempts <= 10 && guess != num)
{
    string? input = Console.ReadLine();
    if (!int.TryParse(input, out guess))
    {
        Console.WriteLine("Invalid input. Please enter a valid integer.");
        continue;
    }

    attempts++;

    if (guess < num)
    {
        Console.WriteLine("Your guess is too low.");
    }
    else if (guess > num)
    {
        Console.WriteLine("Your guess is too high.");
    }
    else
    {
        Console.WriteLine($"Correct! You guessed the number in {attempts} attempts.");
        break;
    }

    if (attempts == 10)
    {
        Console.WriteLine($"Out of attempts. The correct number was {num}.");
    }
    else
    {
        Console.WriteLine($"Attempts left: {10 - attempts}. Try again:");
    }
}