using ArithmeticTrainer.Core;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace ArithmeticTrainer.App
{
    /// <summary>
    /// Логика взаимодействия для Create_Test.xaml
    /// </summary>
    public partial class Create_Test : Window
    {
        ArithmeticTrainerContext database = new ArithmeticTrainerContext();
        public Create_Test()
        {
            InitializeComponent();
        }
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            var Test = new Test() { Title = Title.Text, Description = Description.Text, CreatedAt = DateTime.Now };
            database.Test.Add(Test);
            database.SaveChanges();
            var Questions = new Question() { TestId = Test.Id, Text = QuestionText.Text, CorrectAnswer = QuestionTrue.Text, WrongAnswers = QuestionFalse.Text };
            database.Question.Add(Questions);
            database.SaveChanges();
            var window = new MainWindow();
            this.Close();
            window.Show();
        }
    }
}
