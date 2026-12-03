
using System.Text;

namespace AdventOfCode2026
{
    internal class Day2
    {
        private static readonly string[] DataProd =
        [
            "ogogbrrrbgovgrorgbvvgrrgvbbgggrrgvorrvorvvgoggrbbovgrgvobgboooovbvrgoogvbbvgrrrr",
            "bovoorgbovrbvvrbvrorbboovbgrggogrbovbgvrrrrobvovvrvgrvvgbgbggggvbgvbrggoorbvrbvr",
            "vgrvoggvbggorbbgroborvrovrvvorvrgogvorgobgggoogggvggrorvbgrvrorgggbvvgbrvbbgoorb",
            "vrovvorrorboboooggooovvorborggbboobrroobvbbvvorgggrogrorgovbvbvvroborbrboororbvr",
            "goborvgovorrgvvvgororrbrovbbrvvrbrgoggvvrvvbrbrggrrgvvobggrggvgrororoggbvrbororv",
            "gvvovvvvvrrrgvovbvrgbgrggvovogbvgvgrbrorbgogrorrgvbggbgrvgbrgggobggrggrrrgvbobvv",
            "rgobgvgobbgrgrrbvbovrorbbvbobvvoboogovvgrobbborovogbggobvrvvgrvogooorrbvrgrorrbv",
            "gbgvvbrbrrrrvgvbbovvrbborrrbgrgovrggrvovrvrggvoovboovbvvrbvgrgggovvogrborrvogogb",
            "ooggvrbbrrovgvgrgogrgbbrvrrrovgvobbvrorrgrvrrovvrvvogbgbgvbroovogobgvrgoggggrbrg",
            "rbovobvvgvgborvovbvbbbvoroboobgogorrrbvrvgrvgrvvgvogvogvrgvvgrrorvogvgvgrggrrggv",
            "rvvvrvggrrborgrogoroorgrborbooggbrvoorobbvboogrvrvbvobogobbvvgorrvgvvogboroovrbo",
            "grvovroggbrbbooroovggvvgroorvgrgboogogorobrggvbgvbvoorbbrvrbvrvgvgrbgvbbovbgvggb",
            "rogvgbgbrbovorgvggggrgvvvvrrvroovgvvoogorrgoovoroorrrboogvrobvggorvogrggogoovorv",
            "vbbvgrvgrbbrovoororrvvbobvgbvgoogogorbbobgvbbb"
        ];


        private static void Execute(string[] data)
        {
            int Distance(int currIdx, char colour)
            {
                int inc = ("roygbv".IndexOf(colour) - currIdx % 6 + 6) % 6;
                return inc == 0 ? 6 : inc;
            }

            string s = data.Aggregate(new StringBuilder(), (curr, next) => { curr.Append(next); return curr; }).ToString();

            Console.WriteLine($"Day 2 Part 1 Answer is total distance of {s.Aggregate(0, (curr, next) => curr + Distance(curr, next))}.");

            Dictionary<char, int> aryCode = s.GroupBy(c => c).ToDictionary(g => g.Key, g => g.Count());

            int idx = 0;

            while (aryCode.Values.Any(v => v > 0))
            {
                char maxDistClr = aryCode.Where(kvp => kvp.Value > 0).MaxBy(kvp => Distance(idx, kvp.Key)).Key;
                idx += Distance(idx, maxDistClr);
                aryCode[maxDistClr]--;
            }

            Console.WriteLine($"Day 2 Part 1 Answer is total distance of {idx}.");

        }

        public static void Run() => Execute(DataProd);
    }
}
