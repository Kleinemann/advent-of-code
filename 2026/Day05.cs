using Advent_of_Code.Elemente;
using System.Numerics;

namespace Advent_of_Code._2026
{
    internal class Day05: DayBase
    {
        public Day05()
        {
            Part1.Text = "--- Day 5: Rhythmic Factory ---\r\nYou exit the mountain pass and turn the corner to arrive at some kind of large manufacturing facility. Although the facility produces a vast assortment of useful components, what you're here for today is multiple large tanks of magic smoke.\r\n\r\nThe Elves don't need any help loading the magic smoke onto the train, so you spend a few minutes exploring the interesting machines in the facility. In one room, a group of Elves is struggling to operate what appears to be a normal microwave.\r\n\r\nAs you approach, you discover that the Elves are just trying to figure out how to input the appropriate cook time for their lunch. Once you're close enough to read the button labels, you immediately realize the problem: this isn't actually a normal microwave at all. It's a fancy microwave.\r\n\r\nFancy microwaves are similar to normal microwaves. They have a screen which can display digits, and they have buttons that let you input the cook time. However, one important difference is that fancy microwaves have unusual buttons (for optimized product experience ergonomics, apparently).\r\n\r\nThe screen initially displays the value 0. The available buttons (your puzzle input) might be any of the following, where A and B are placeholders for numbers:\r\n\r\n[A]: When pressed, appends A to the displayed value. (If the displayed value was 0, it is replaced with A instead.) So, if the screen currently shows 0, pushing [3] once would change the value to 3, and pushing it a second time would change the value to 33.\r\n[*A]: When pressed, multiplies the displayed value by A. If the screen currently shows 0, pushing [*11] once would leave the value as 0; if the screen currently shows 123, pushing [*11] would change the value to 1353.\r\n[/A]: When pressed, divides the displayed value by A, rounded down. If the screen currently shows 118, pushing [/7] would change the value to 16; pushing [/7] again would change the value to 2.\r\n[A->B]: When pressed, replaces all instances of A in the displayed value with B. If the screen currently shows 101, pushing [1->8] would change the value to 808. If the screen currently shows 0, pushing [0->8] would change the value to 8.\r\n[oct]: When pressed, replaces the displayed value with the digits of its octal representation. If the screen currently shows 123, pushing [oct] would change the value to 173; pushing [oct] a second time would change the value to 255.\r\n[bksp]: When pressed, removes the rightmost digit of the displayed value. (If the displayed value only had one digit, the value becomes 0 instead.) If the screen currently shows 26, pushing [bksp] would change the value to 2; pushing [bksp] a second time would change the value to 0, and pushing [bksp] again would leave the value as 0.\r\nRather than call you every time they want to cook something in the microwave, the Elves would like to know every number that they can reach with at most three button presses (starting from the screen displaying 0).\r\n\r\nFor example, suppose the fancy microwave had these buttons:\r\n\r\n[9] [*9] [/2] [1->9] [oct] [bksp]\r\nStarting from 0, you could obtain the following numbers with at most three button presses (where each number is followed by an example method to obtain it):\r\n\r\n0: (no buttons pushed)\r\n1: [9][oct][bksp]\r\n2: [9][/2][/2]\r\n4: [9][/2]\r\n5: [9][oct][/2]\r\n8: [9][*9][bksp]\r\n9: [9]\r\n11: [9][oct]\r\n13: [9][oct][oct]\r\n36: [9][/2][*9]\r\n40: [9][*9][/2]\r\n49: [9][9][/2]\r\n81: [9][*9]\r\n89: [9][*9][1->9]\r\n99: [9][9]\r\n119: [9][oct][9]\r\n121: [9][*9][oct]\r\n143: [9][9][oct]\r\n729: [9][*9][*9]\r\n819: [9][*9][9]\r\n891: [9][9][*9]\r\n999: [9][9][9]\r\nThe sum of all of these numbers (counting each distinct number only once) is 4268.\r\n\r\nConsidering just the buttons on the Elves' fancy microwave, what is the sum of every number reachable in at most three button presses?";
            //Part1.Input = "[9] [*9] [/2] [1->9] [oct] [bksp]";
            Part1.Input = "[0->9] [oct] [1->9] [*6] [7] [bksp] [5] [*9] [/2]";

            Part2.Text = "--- Part Two ---\r\nSometimes, when their code is compiling, the Elves have time for more than three button presses. They'd like to know every number they can make using the buttons on the fancy microwave.\r\n\r\nOf course, even fancy microwaves have limits, regardless of what the fancy salespeople want you to believe. In this case, the fancy microwave's screen can only display at most four digits. As a safety feature, if a button would cause the value displayed by the screen to exceed four digits, that button instead does nothing.\r\n\r\nSo, if the displayed value were 4096, pushing [*2] would change the value to 8192. However, pushing [*2] while the screen shows 8192 would have no effect, leaving the displayed value as 8192.\r\n\r\nConsider the above example again. Starting from 0, you could obtain many different numbers with any number of button presses. The sum of every distinct number you could obtain is 35332647.\r\n\r\nWhat is the sum of every number reachable in any number of button presses?";
            Part2.Input = Part1.Input;
        }

        public override void DoPart1()
        {

            Dictionary<int, List<string>> valueButtons = new Dictionary<int, List<string>>();

            List<Button> buttons = new List<Button>();
            string[] labels = Part1.Input.Split(" ", StringSplitOptions.RemoveEmptyEntries);
            foreach (string label in labels)
            {
                buttons.Add(new Button(label));
            }

            int sum = 0;


            for (int i = 0; i < buttons.Count; i++)
            {
                for(int j = 0; j < buttons.Count; j++)
                {
                    for(int k = 0; k < buttons.Count; k++)
                    {
                        int value = 0;

                        value = buttons[i].DoAction(value);
                        value = buttons[j].DoAction(value);
                        value = buttons[k].DoAction(value);
                        if (!valueButtons.ContainsKey(value))
                        {
                            valueButtons.Add(value, new List<string>() { 
                                buttons[i].ToString(),
                                buttons[j].ToString(),
                                buttons[k].ToString()
                            });
                            sum += value;
                        }
                    }
                }
            }

            var output = string.Empty;

            Part1.Output = $"Summe = {sum}";
        }

        public override void DoPart2()
        {
            List<Button> buttons = new List<Button>();
            string[] labels = Part1.Input.Split(" ", StringSplitOptions.RemoveEmptyEntries);
            foreach (string label in labels)
            {
                buttons.Add(new Button(label));
            }

            bool[] reachable = new bool[10000];
            Queue<int> queue = new Queue<int>();

            reachable[0] = true;
            queue.Enqueue(0);

            while (queue.Count > 0)
            {
                int current = queue.Dequeue();

                foreach (Button button in buttons)
                {
                    int next = button.DoAction(current);

                    // Werte mit mehr als vier Ziffern sind nicht erlaubt.
                    if (next < 0 || next > 9999)
                    {
                        continue;
                    }

                    if (!reachable[next])
                    {
                        reachable[next] = true;
                        queue.Enqueue(next);
                    }
                }
            }

            long sum = 0;

            for (int value = 0; value <= 9999; value++)
            {
                if (reachable[value])
                {
                    sum += value;
                }
            }

            var output = sum;

            Part2.Output = $"Anzahl = {output}";
        }

        class Button
        {
            int v1 = -1;
            int v2 = -1;
            string action;

            public Button(string label)
            {
                if(label.StartsWith("[*"))
                {
                    action = "*";
                    v2 = int.Parse(label.Substring(2, label.Length - 3));
                }
                else if (label.StartsWith("[/"))
                {
                    action = "/";
                    v2 = int.Parse(label.Substring(2, label.Length - 3));
                }
                else if (label.StartsWith("[oct]"))
                {
                    action = "oct";
                }
                else if (label.StartsWith("[bksp]"))
                {
                    action = "bksp";
                }
                else if (label.Contains("->"))
                {
                    action = "->";
                    string[] parts = label.Substring(1, label.Length - 2).Split("->");
                    v1 = int.Parse(parts[0]);
                    v2 = int.Parse(parts[1]);
                }
                else
                {
                    action = "";
                    v1 = int.Parse(label.Substring(1, label.Length - 2));
                }
            }

            public int DoAction(int value)
            {
                try
                {
                    switch (action)
                    {
                        case "":
                            if (value == 0)
                                return v1;
                            else
                                return int.Parse(value.ToString() + v1.ToString());
                        case "*":
                            return (value * v2);
                        case "/":
                            return (value / v2);
                        case "->":
                            return int.Parse(value.ToString().Replace(v1.ToString(), v2.ToString()));
                        case "oct":
                            return int.Parse(Convert.ToString(value, 8));
                        case "bksp":
                            if (value > 9)
                                return int.Parse(value.ToString().Substring(0, value.ToString().Length - 1));
                            else
                                return 0;
                        default:
                            throw new Exception($"Unknown action {action}");
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception($"Error in DoAction for {action} with value {value}", ex);
                }
            }

            public override string ToString()
            {
                string v1String = v1 > -1 ? v1.ToString() : string.Empty;
                string v2String = v2 > -1 ? v2.ToString() : string.Empty;

                return $"[{v1String}{action}{v2String}]";
            }
        }
    }
}
