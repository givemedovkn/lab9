using System.Windows;
using System.Windows.Controls;

namespace lab6_23
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void AddSegment_Click(object sender, RoutedEventArgs e)
        {
            if (double.TryParse(InputX.Text, out double x) && double.TryParse(InputY.Text, out double y))
            {
                SegmentsList.Items.Add(new LineSegment(x, y));
            }
        }

        private void SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (SegmentsList.SelectedItem is LineSegment selected)
            {
                int x = selected;
                double y = (double)selected;
                IntOutput.Text = x.ToString();
                DoubleOutput.Text = y.ToString();
            }
        }

        private void Increment_Click(object sender, RoutedEventArgs e)
        {
            if (SegmentsList.SelectedItem is LineSegment selected)
            {
                int index = SegmentsList.SelectedIndex;
                LineSegment updated = ++selected;
                SegmentsList.Items[index] = updated;
                SegmentsList.SelectedIndex = index;
            }
        }

        private void GetLength_Click(object sender, RoutedEventArgs e)
        {
            if (SegmentsList.SelectedItem is LineSegment selected)
            {
                ResultOutput.Text = $"Длина: {!selected}";
            }
        }

        private void MinusX_Click(object sender, RoutedEventArgs e)
        {
            if (SegmentsList.SelectedItem is LineSegment selected)
            {
                int index = SegmentsList.SelectedIndex;

                LineSegment updated = selected - 1;

                SegmentsList.Items[index] = updated;
                SegmentsList.SelectedIndex = index;
                ResultOutput.Text = $"X уменьшен: {updated}";
            }
        }
        private void MinusY_Click(object sender, RoutedEventArgs e)
        {
            if (SegmentsList.SelectedItem is LineSegment selected)
            {
                int index = SegmentsList.SelectedIndex;

                LineSegment updated = 1 - selected;

                SegmentsList.Items[index] = updated;
                SegmentsList.SelectedIndex = index;
                ResultOutput.Text = $"Y уменьшен: {updated}";
            }
        }
    }
}