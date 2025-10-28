using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace FactorialApp
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            InputTextBox.Text = "";
            InputTextBox.GotFocus += (s, e) =>
            {
                if (InputTextBox.Text == "Введите число")
                    InputTextBox.Text = "";
            };
        }
        
        private void CalculateButton_Click(object sender, RoutedEventArgs e)
        {
            string input = InputTextBox.Text;

            //Точка останова

            if (string.IsNullOrEmpty(input) || input == "Введите число")
            {
                ResultTextBlock.Text = "Ошибка: Введите число!";
                return;
            }
            
            if (!int.TryParse(input, out int number))  //Точка останова
            {
                ResultTextBlock.Text = "Ошибка: Некорректный ввод!";
                return;
            }

            if (number < 0)
            {
                ResultTextBlock.Text = "Ошибка: Число должно быть положительным!";
                return;
            }


            if (number > 20)
            {
                ResultTextBlock.Text = "Ошибка: Число слишком велико! Максимум 20.";
                return;
            }

            try
            {
                long factorial = CalculateFactorial(number);
                ResultTextBlock.Text = $"Факториал {number}! = {factorial}";
            }
            catch (OverflowException)
            {
                ResultTextBlock.Text = "Ошибка: Переполнение!";
            }
        }

        private long CalculateFactorial(int n)
        {
            if (n == 0 || n == 1)
                return 1;


            long result = 1; //Точка останова
            for (int i = 1; i <= n; i++)
            {
                if (result > long.MaxValue / i)
                    throw new OverflowException();

                result *= i; //Точка останова
            }
            return result;
        }
    }
}
