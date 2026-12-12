using System;

namespace App
{
    /// <summary>
    /// Small demo entry point so the project can be launched with
    /// `dotnet run --project App`. Grading is done via `dotnet test`.
    /// </summary>
    class Program
    {
        static void Main(string[] args)
        {
            var sample = new[]
            {
                "5 3",
                "1 1 E",
                "RFRFRFRF",
                "3 2 N",
                "FRRFLLFFRRFLL",
                "0 3 W",
                "LLFFFLFLFL",
            };

            var results = MarsMission.Run(sample);
            foreach (var line in results)
            {
                Console.WriteLine(line);
            }
        }
    }
}
