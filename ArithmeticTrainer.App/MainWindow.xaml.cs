using ArithmeticTrainer.Core;
using Microsoft.EntityFrameworkCore;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace ArithmeticTrainer.App
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        ArithmeticTrainerContext database = new ArithmeticTrainerContext();
        public static int SelectedTestId;
        public MainWindow()
        {
            InitializeComponent();
            ListQuestionsAndTests.ItemsSource = database.Test.ToList();
        }
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (ListQuestionsAndTests.SelectedItem is Test selected)
            {
                SelectedTestId = selected.Id;
                var window = new TestWindow();
                Application.Current.MainWindow.Close();
                window.Show();
            }
        }
        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            var window = new Create_Test();
            Application.Current.MainWindow.Close();
            window.Show();
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            Test select = (Test)ListQuestionsAndTests.SelectedItem;
            database.Remove(select);
            database.SaveChanges();
            ListQuestionsAndTests.ItemsSource = database.Test.ToList();
        }
    }
}