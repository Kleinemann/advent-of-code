using Advent_of_Code.Elemente;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Advent_of_Code
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        Dictionary<int, List<DayBase>> yearDay = new Dictionary<int, List<DayBase>>();

        public MainWindow()
        {
            InitializeComponent();
            InitDays();
            DoSelectedDays();
        }

        void InitDays()
        {
            //List<DayBase> days = new List<DayBase>();

            var types = Assembly.GetExecutingAssembly().GetTypes().Where(t => t.Name.Contains("Day"));

            //CheckBox cbLast = null;

            foreach (Type type in types)
            {
                if (type.Name.Length != 5)
                    continue;

                DayBase day = Activator.CreateInstance(type) as DayBase;

                int.TryParse(type.Namespace.Substring(type.Namespace.Length - 4), out day.Year);
                int.TryParse(type.Name.Substring(3), out day.Day);

                if(!yearDay.ContainsKey(day.Year))
                    yearDay.Add(day.Year, new List<DayBase>());

                yearDay[day.Year].Add(day);

                //days.Add(day);

                //CheckBox cb = new CheckBox();
                //cb.Content = $"{day.Year}__{day.Day}";
                //cb.DataContext = day;
                //lvDays.Items.Add(cb);

                //cbLast = cb;
            }

            int highestYear = yearDay.Keys.Max();

            foreach (int year in yearDay.Keys)
            {
                ComboBoxItem cbi = new ComboBoxItem();
                cbi.Content = year.ToString();
                cbYear.Items.Add(cbi);

                if(year == highestYear)
                    cbYear.SelectedItem = cbi;  
            }

            //cbLast.IsChecked = true;
        }

        void DoSelectedDays()
        {
            List<DayBase> days = new List<DayBase>();
            foreach (CheckBox cb in lvDays.Items)
            {
                if (cb.IsChecked == true)
                {
                    DayBase day = cb.DataContext as DayBase;
                    days.Add(day);
                }
            }


            foreach (DayBase day in days)
            {
                txtLog.Text += $"Tag {day.Day}:" + Environment.NewLine;

                day.DoPart1();
                if(day.Part1.Log != string.Empty)
                txtLog.Text += day.Part1.Log + Environment.NewLine;

                txtLog.Text += day.Part1.Output;
                txtLog.Text += Environment.NewLine;

                day.DoPart2();
                if (day.Part2.Log != string.Empty)
                    txtLog.Text += day.Part2.Log + Environment.NewLine;

                txtLog.Text += day.Part2.Output;

                txtLog.Text += $"{Environment.NewLine}#################{Environment.NewLine}";
            }
        }

        private void btnRun_Click(object sender, RoutedEventArgs e)
        {
            txtLog.Text = string.Empty;
            Mouse.OverrideCursor = Cursors.Wait;
            DoSelectedDays();
            Mouse.OverrideCursor = null;
        }

        private void cbYear_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if(cbYear.SelectedItem == null)
                return;

            lvDays.Items.Clear();

            ComboBoxItem cbi = cbYear.SelectedItem as ComboBoxItem;

            int year = int.Parse(cbi.Content.ToString());

            foreach(DayBase db in yearDay[year])
            {
                CheckBox cb = new CheckBox();
                cb.Content = $"{db.Year}__{db.Day}";
                cb.DataContext = db;
                lvDays.Items.Add(cb);

                if(db == yearDay[year].Last())
                    cb.IsChecked = true;
            }
        }
    }
}