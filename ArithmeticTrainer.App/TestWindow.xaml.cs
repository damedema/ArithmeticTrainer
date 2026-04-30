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
    public partial class TestWindow : Window
    {
        ArithmeticTrainerContext database = new ArithmeticTrainerContext();

        public TestWindow()
        {
            InitializeComponent();

            List<Question> all_questions = database.Question.ToList();
            List<Question> my_questions = new List<Question>();

            foreach (Question question in all_questions)
            {
                if (question.TestId == MainWindow.SelectedTestId)
                {
                    my_questions.Add(question);
                }
            }

            QuestionsList.ItemsSource = my_questions;
            QuestionsList.SelectedIndex = 0;
        }
        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            if (QuestionsList.SelectedItem is Question selected)
            {
                if (proverka.Text == selected.CorrectAnswer)
                {
                    vivod.Text = "Верно!";
                }
                else
                {
                    vivod.Text = "Не верно!";
                }
            }
        }
    }
}
