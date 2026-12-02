
using System.Diagnostics;
using System.Text.RegularExpressions;

namespace AdventOfCode2025
{
    internal class Day2
    {
        private static readonly string[] DataProd =
        [
            "18623-26004",
            "226779-293422",
            "65855-88510",
            "868-1423",
            "248115026-248337139",
            "903911-926580",
            "97-121",
            "67636417-67796062",
            "24-47",
            "6968-10197",
            "193-242",
            "3769-5052",
            "5140337-5233474",
            "2894097247-2894150301",
            "979582-1016336",
            "502-646",
            "9132195-9191022",
            "266-378",
            "58-91",
            "736828-868857",
            "622792-694076",
            "6767592127-6767717303",
            "2920-3656",
            "8811329-8931031",
            "107384-147042",
            "941220-969217",
            "3-17",
            "360063-562672",
            "7979763615-7979843972",
            "1890-2660",
            "23170346-23308802"
        ];

        private static readonly string[] DataTest =
        [
            "11-22",
            "95-115",
            "998-1012",
            "1188511880-1188511890",
            "222220-222224",
            "1698522-1698528",
            "446443-446449",
            "38593856-38593862",
            "565653-565659",
            "824824821-824824827",
            "2121212118-2121212124"
        ];

        private static void Execute(string[] data)
        {
            Regex rx = new(@"(?<from>\d+)-(?<to>\d+)");

            List<(long fromId, long toId)> ranges = data.Select(line => rx.Match(line)).Select(mx => (fromId: long.Parse(mx.Groups["from"].Value), toId: long.Parse(mx.Groups["to"].Value))).ToList();

            foreach (var rng in ranges)
            {
                // for the current range get a list of decades that it covers (decade 0 = 1 - 9, decade 1 = 10-99 for example) only list the even ones.
                var decades = Enumerable.Range((int)Math.Log10(rng.fromId), (int)Math.Log10(rng.toId) - (int)Math.Log10(rng.fromId) + 1).Where(n => n % 2 == 1);

                foreach (var decade in decades)
                {
                    var st = Math.Max(Math.Pow(10, decade), rng.fromId);
                    var ed = Math.Min(Math.Pow(10, decade + 1) - 1, rng.toId);

                    Console.WriteLine($"{ed - st + 1}");
                }
            }


            Console.WriteLine($"Day 2 Part 1 Answer is calibration value {1}.");
        }

        public static void Run() => Execute(DataTest);
    }
}
