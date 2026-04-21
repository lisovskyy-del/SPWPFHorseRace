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

namespace SPWPFHorseRace
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private bool _winnerDeclared = false;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void ExecuteButton_OnClick(object sender, RoutedEventArgs e)
        {
            ExecuteCode();
        }

        private async void ExecuteCode()
        {
            MainStackPanel.Children.Clear();
            _winnerDeclared = false;

            List<Task> tasks = new();

            for (int i = 0; i < 5; i++)
            {
                ProgressBar pb = new ProgressBar
                {
                    Width = 200,
                    Height = 20,
                    Margin = new Thickness(5),
                    Minimum = 0,
                    Maximum = 100,
                    Value = 0
                };

                MainStackPanel.Children.Add(pb);

                tasks.Add(RunRace(pb, i + 1));
            }

            try
            {
                await Task.WhenAll(tasks);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error");
            }
        }

        private async Task RunRace(ProgressBar pb, int id)
        {
            for (int i = 0; i <= 100; i++)
            {
                await Task.Delay(Random.Shared.Next(20, 120));

                pb.Value = i;

                if (i == 100)
                {
                    DeclareWinner(id);
                }
            }
        }

        private void DeclareWinner(int id)
        {
            if (_winnerDeclared) return;

            _winnerDeclared = true;

            Dispatcher.Invoke(() =>
            {
                MessageBox.Show($"Horse #{id} won!");
            });
        }
    }
}