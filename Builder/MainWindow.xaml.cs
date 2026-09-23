using Builder.Test;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Builder.Services;
using Builder.Models;
using Builder.Data;


namespace Builder
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private Build? currentBuild;

        public MainWindow()
        {
            InitializeComponent();
            EntityList.ItemsSource = Sample.Entities;
            ModList.ItemsSource=Sample.Mods;
        }

        private void EntityList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (EntityList.SelectedItem is not Entity selected) return;

            currentBuild = new Build
            {
                Entity = selected,
                CalculatedStats = selected.BaseStats.Select(stat => new Stat(stat.Name, stat.Value)).ToList()
            };
            BuildTitle.Text = selected.Name;
            BuildType.Text = selected.EType.ToString();
            if (selected.EType == EntityType.Character) {
                DPSArea.Visibility = Visibility.Collapsed;
                CalculateDpsButton.Visibility = Visibility.Collapsed;
            }
            else
            {
                DPSArea.Visibility = Visibility.Visible;
                CalculateDpsButton.Visibility = Visibility.Visible;
                DPSText.Text = "—";
            }
            ModList.ItemsSource = Sample.Mods.Where(mod => mod.EquipType == selected.EType).ToList();
            EntityList.Visibility = Visibility.Collapsed;
            RenderStats(selected.BaseStats, null);

            UpdateLayout();
            
            RefreshBuild();
            
        }

        private void Add_Mod_Click(object sender, RoutedEventArgs e)
        {
            if(currentBuild==null) return;

            if (ModList.SelectedItem is not Mod selectedMod) return;
            if (currentBuild.Mods.Count >= 8)
            {
                MessageBox.Show("Too much mods!");
                return;
            }
            if (currentBuild.Mods.Contains(selectedMod))
            {
                MessageBox.Show("You can't have duplicate mods!");
                return;
            }
            if (selectedMod.EquipType != currentBuild.Entity.EType)
            {
                MessageBox.Show("The Equipment types don't match");
                return;
            }
            else
            {
                currentBuild.Mods.Add(selectedMod);
            }
                
            RefreshBuild();
            CalculateButton_Click(sender, e);
        }

        private void CalculateButton_Click(object sender, RoutedEventArgs e)
        {
            if(currentBuild==null) return;

            StatCalculator calculator = new();

            currentBuild.CalculatedStats = calculator.Calculate(currentBuild);
            RenderStats(currentBuild.Entity.BaseStats, currentBuild.CalculatedStats);
        }

        private void ModList_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            Add_Mod_Click(sender, e);
        }

        private void RefreshBuild()
        {
            if (currentBuild == null) return;

            var slots=new List<object>();

            foreach (var mod in currentBuild.Mods) {
                slots.Add(mod);
            }
            while (slots.Count < 8)
                slots.Add(new EmptySlot());
            BuildOutput.ItemsSource = slots;
        }

        private void ShowEntityList_Click(object sender, RoutedEventArgs e)
        {
            if (EntityList.Visibility == Visibility.Collapsed)
            {
                EntityList.Visibility = Visibility.Visible;
            }
        }

        private void Remove_Mod_Click(object sender, RoutedEventArgs e)
        {
            if (currentBuild == null) return;

            if (BuildOutput.SelectedItem is not Mod selectedMod) return;

            RemoveMod(selectedMod);
        }

        private void Remove_Selected_Mod_Click(Object sender, RoutedEventArgs e)
        {
            if(sender is Button button && button.Tag is Mod mod)
            {
                RemoveMod(mod);
            }
        }

        private void CalculateDpsButton_Click(object sender, RoutedEventArgs e)
        {
            if (currentBuild == null) return;
            float atk = 0f;
            float spd =  0f;
            StatCalculator calculator = new StatCalculator();
            foreach(var stat in currentBuild.CalculatedStats)
            {
                if (stat.Name == "Damage")
                {
                    atk = (float)stat.Value;
                }
                else if(stat.Name == "Fire Rate")
                {
                    spd = (float)stat.Value;
                }
                else
                {
                    continue;
                }
            }
            DPSText.Text = FormatValue(calculator.CalculateDPS(atk, spd));
            
        }

        private void RemoveMod(Mod mod)
        {
            if(currentBuild == null) return;

            currentBuild.Mods.Remove(mod);
            RefreshBuild();
            CalculateButton_Click(null!, null!);
        }

        private void RenderStats(IEnumerable<Stat> baseStats, List<Stat>? calculated)
        {
            var rows = new List<StatRow>();
            foreach (var item in baseStats)
            {
                var current = calculated?.FirstOrDefault(s => s.Name == item.Name);
                bool changed = current != null && Math.Abs(current.Value - item.Value) >= 0.001f;
                rows.Add(new StatRow(
                    item.Name,
                    FormatValue(item.Value),
                    changed ? FormatValue(current!.Value) : "",
                    changed,
                    changed && current!.Value < item.Value));
            }
            StatList.ItemsSource = rows;
        }
        private void ModList_PreviewMouseWheel(object sender, MouseWheelEventArgs e)
        {
            if (FindScrollViewer(ModList) is not ScrollViewer viewer) return;

            viewer.ScrollToHorizontalOffset(viewer.HorizontalOffset - e.Delta);
            e.Handled = true;
        }

        private static ScrollViewer? FindScrollViewer(DependencyObject parent)
        {
            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
            {
                var child = VisualTreeHelper.GetChild(parent, i);
                if (child is ScrollViewer viewer) return viewer;
                if (FindScrollViewer(child) is ScrollViewer nested) return nested;
            }
            return null;
        }

        private static string FormatValue(float value)
        {
            return Math.Abs(value % 1) < 0.001f ? value.ToString("0") : value.ToString("0.##");
        }
    }

    public record StatRow(string Name, string BaseValue, string NewValue, bool Changed, bool Decreased);
}