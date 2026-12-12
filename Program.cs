using System.Globalization;

Console.WriteLine("Material calculator: flooring and paint");
Console.WriteLine("(comma or dot accepted)\n");

decimal length = Ask("Room length (m)", 0.1m, 1000);
decimal width = Ask("Room width (m)", 0.1m, 1000);
decimal height = Ask("Wall height (m)", 0.1m, 20);
decimal openings = Ask("Area of doors and windows (m²)", 0, 10000);

decimal floor = length * width;
decimal walls = Math.Max(0, 2 * (length + width) * height - openings);

decimal packArea = Ask("Area covered by one pack of flooring (m²)", 0.1m, 100);
decimal waste = Ask("Waste allowance (%)", 0, 50);
decimal packs = Math.Ceiling(floor * (1 + waste / 100) / packArea);

decimal coverage = Ask("Paint coverage (m² per litre)", 1, 50);
decimal coats = Ask("Number of coats", 1, 5);
decimal litres = walls * Math.Ceiling(coats) / coverage;

Console.WriteLine($"\nFloor: {floor:0.00} m², {packs:0} pack(s) of flooring");
Console.WriteLine($"Walls: {walls:0.00} m², {litres:0.0} litre(s) of paint");

static decimal Ask(string label, decimal min, decimal max)
{
    while (true)
    {
        Console.Write($"{label}: ");
        string? line = Console.ReadLine();
        if (line is null) Environment.Exit(1);
        if (decimal.TryParse(line.Trim().Replace(',', '.'), NumberStyles.AllowDecimalPoint,
                CultureInfo.InvariantCulture, out decimal value) && value >= min && value <= max)
            return value;
        Console.WriteLine($"Enter a number between {min} and {max}.");
    }
}
