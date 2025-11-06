string[] allfood = { "pizza", "burger", "tenders", "fries" };

Console.WriteLine("All foods: ");

foreach (string food in allfood)
{
    Console.WriteLine($"- {food}");
}


List<string> favfoods = new List<String> { "tenders", "fries", "chicken" };

Console.WriteLine("Favorite foods: ");

foreach (string fav in favfoods)
{
    Console.WriteLine($"- {fav}");
}


Console.WriteLine("checking for fav foods...");
foreach (string fav in favfoods)
{
    foreach (string food in allfood)
    {
        if (fav != food)
        {
            Console.WriteLine($"sorry {fav} is not on menu");
        }
        else
        {
            Console.WriteLine($"{fav} is on the menu");
        }
    }
}


