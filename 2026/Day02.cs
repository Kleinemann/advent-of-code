using Advent_of_Code.Elemente;

namespace Advent_of_Code._2026
{
    internal class Day02: DayBase
    {
        string pattern = "roygbv";

        public Day02()
        {
            Part1.Text = "--- Day 2: Fulminating Farmland ---\r\nYou ride the train to its first stop: a large farm surrounded by fields. The Elves explain that you're not actually here for anything the farm grows; apparently, this farm also collects thunder from passing storms. This explains the surprisingly rumbly crates being loaded onto the train.\r\n\r\nIn an attempt to distance yourself from the noise, you take a walk and explore some of the farm. After a few minutes, you come across some Elves tinkering with an interesting-looking robot.\r\n\r\nFrom a brief conversation, you learn that the robot's job is to follow a long series of colorful waypoints, automatically watering, fertilizing, and weeding as it travels. The Elves are trying to figure out how far the robot's current program will take it.\r\n\r\nThe waypoints appear in a repeating pattern of six colors: red (r), orange (o), yellow (y), green (g), blue (b), and violet (v). The robot starts at a red waypoint. So, the first few waypoints look like this:\r\n\r\nroygbvroygbvroygbvroygbvroygbvroygbvroygbvroygbv...\r\nThe robot has a program (your puzzle input) which tells it which color of waypoint to go to next. The robot always goes to the very next waypoint of the indicated color. So, if the robot were at a red waypoint, an instruction of o would cause it to travel a distance of 1 (to the waypoint directly in front of it), while an instruction of r would cause it to travel a distance of 6 before it found the next red waypoint.\r\n\r\nFor example, using ^ to mark the robot's current position, suppose the robot had a program of obbvb:\r\n\r\nroygbvroygbvroygbvroygbvroygbvroygbvroygbvroygbv\r\n^ initial robot position\r\n\r\nroygbvroygbvroygbvroygbvroygbvroygbvroygbvroygbv\r\n ^ robot travels distance 1 to next orange waypoint\r\n\r\nroygbvroygbvroygbvroygbvroygbvroygbvroygbvroygbv\r\n    ^ robot travels distance 3 to next blue waypoint\r\n\r\nroygbvroygbvroygbvroygbvroygbvroygbvroygbvroygbv\r\n          ^ robot travels distance 6 to next blue waypoint\r\n\r\nroygbvroygbvroygbvroygbvroygbvroygbvroygbvroygbv\r\n           ^ robot travels distance 1 to next violet waypoint\r\n\r\nroygbvroygbvroygbvroygbvroygbvroygbvroygbvroygbv\r\n                ^ robot travels distance 5 to next blue waypoint\r\nAfter these instructions, the robot has traveled a total distance of 16.\r\n\r\nHere are a few more examples:\r\n\r\nA robot with program roygbv would travel a total distance of 11.\r\nA robot with program vbgyor would travel a total distance of 30.\r\nA robot with program vvvvvv would travel a total distance of 35.\r\nHowever, the robot's actual program is much longer. Starting at a red waypoint, what distance would the program cause the robot to travel?";
            //Part1.Input = "roygbvroygbvroygbv";
            Part1.Input = "boborroboovbrvbyyvorbbbboyoobrvrovyrrvyryoyrbooyyyvbyyorvyboyovroyvoroyyoyrvbbyyvooybyrvbobrbobvbyrbbbyyyoovyrbryoyrrovbbvybbyobryovybovryobryoyryyyyyvyyyvrbbyyobvyoyvyyyvyybbrrryybrvvbyyrrrybvbybobyyryybyyyorvryobrbryvrorrovvbrorooyrroybyrbobbyrbrbbyybvobyrybyobbbryyorbyobbbbbbvorrbrrrvryvybrybbrrbbrrryoyryorrrbrvrrybrbyorrooborrryobryvybryyroyoybyyoboboryryobvyroybyvyyorryroyyyyyrobryoyvyoovroryoooyyrooobbvyrvyyborbyyyorrorbobbovbroyyyryvbryboyoyyyoovrbrrvbyyrorvrbyyyvoyybryoybbrovyryyvobybryovyrrryyvrrbryyybbyyrroyvroboybyryboyyoryyrbyvbrvbybryboryvybvyyvooyrryyyvvyrbyoyrbyobryvbyoybvbbyrrrybovbbrybrrvybvbvorrooborbbobyrryvyvbbyyvbrbrboyrovbyyrbbryobroyyyobrvyvvyovyryrbrovvyyoyybyooryvobborbvoybyybyoyovrbyryyrrobybbyooryvoyyooyoryryoyoryyyyyrrobyvyoyyorvrobyyrvyoyooyyyrvobyyvrbbovvoyrboybbyyyyrryyorobyyrbrrbbbrrbbvybovrooyryvyoryoybryvryyboovryorobrrvyboyrovbobyyrvrobryvbyryybooorryvybvybvobyrbryrryyrby";

            Part2.Text = "--- Part Two ---\r\nUnfortunately, you've confirmed the Elves' suspicions: this program simply won't take the robot far enough.\r\n\r\nThe Elves would just give the robot a longer program, but some of the keys on their keyboard are broken, so they can't type the letters they need. The only thing they can do is rearrange the colors in the existing program.\r\n\r\nHowever, they do know a trick for making the robot travel long distances. Whenever the robot is about to move, it should always get the instruction that would cause it to move the furthest. So, if the robot is at an orange waypoint, it would be best if the robot's next instruction were o (for distance 6); if there aren't any o instructions left, the next-best instruction would be r (for distance 5), and so on.\r\n\r\nSo, your job is to rearrange the colors in the robot's program so that each color causes the robot to move as far as possible. For example, suppose the robot had an initial program of rybryb:\r\n\r\nThe robot starts at a red waypoint.\r\nThe first instruction in the rearranged program could be r (distance 6), y (distance 2), or b (distance 4), so the first instruction should be r.\r\nThe next instruction could again be r (distance 6), y (distance 2), or b (distance 4), so the next instruction should be r.\r\nNext, there are no more r instructions left to use; the options are y (distance 2) or b (distance 4). So, the next instruction should be b.\r\nNow, the options are b (distance 6) or y (distance 4), so the next instruction should again be b.\r\nFinally, the only instructions left are all y, so the last two instructions will both be y (distance 4, then distance 6).\r\nSo, the program rybryb could be rearranged into rrbbyy, giving a total distance of 32.\r\n\r\nHere are a few more examples:\r\n\r\nThe program vrvbvg could be rearranged into rvvvbg, a total distance of 33.\r\nThe program groovyyoyo could be rearranged for a total distance of 55.\r\nThe program roygbvroygbvroygbv could be rearranged for a total distance of 103.\r\nUse the Elves' trick to rearrange the instructions in the program. Starting at a red waypoint, what distance would the rearranged program cause the robot to travel?";
            Part2.Input = Part1.Input;
        }

        public override void DoPart1()
        {
            string waypoints = string.Empty;

            for(int i = 0; i < Part1.Input.Length; i++)
                waypoints += pattern;

            int pos = waypoints.IndexOf("r");

            foreach (char c in Part1.Input)
            {
                pos = waypoints.IndexOf(c, pos +1);
            }

            Part1.Output = $"Way = {pos}";
        }

        public override void DoPart2()
        {
            string programmPattern = "rvbgyo";

            //count instructions
            Dictionary<char, int> dict = new Dictionary<char, int>();
            foreach(char c in Part2.Input)
            {
                if (!dict.ContainsKey(c))
                    dict.Add(c, 0);
                dict[c]++;
            }

            //create waypoints
            string waypoints = string.Empty;

            for (int i = 0; i < Part1.Input.Length; i++)
                waypoints += pattern;

            //run programm
            int pos = waypoints.IndexOf("r");

            foreach (char c in programmPattern)
            {
                if(dict.ContainsKey(c))
                {
                    while (dict[c] > 0)
                    {
                        pos = waypoints.IndexOf(c, pos + 1);
                        dict[c]--;
                    }
                }
            }

            Part2.Output = $"Way = {pos}";
        }
    }
}
