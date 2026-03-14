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

namespace PR_24106_Klychnicov_Variant3
{
    public partial class MainWindow : Window
    {
        private int[] _currentArray;
        private readonly Random _random = new Random();
        private const string StudentSurname = "Клычников Денис";
        private const string VariantNumber = "3";

        public MainWindow()
        {
            InitializeComponent();
            TxtStudentInfo.Text = $"Студент: {StudentSurname} | Вариант: {VariantNumber}";
        }

        private void BtnGenerate_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!int.TryParse(TxtSize.Text, out int n))
                {
                    MessageBox.Show("Ошибка: N должен быть числом", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (n <= 0)
                {
                    MessageBox.Show("Ошибка: N должен быть > 0", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (!int.TryParse(TxtMin.Text, out int min))
                {
                    MessageBox.Show("Ошибка: Min должен быть числом", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (!int.TryParse(TxtMax.Text, out int max))
                {
                    MessageBox.Show("Ошибка: Max должен быть числом", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (min > max)
                {
                    int temp = min;
                    min = max;
                    max = temp;
                }

                _currentArray = new int[n];
                for (int i = 0; i < n; i++)
                {
                    _currentArray[i] = _random.Next(min, max + 1);
                }

                TxtOriginal.Text = string.Join(", ", _currentArray);
                TxtResult.Text = string.Empty;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnSort_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (_currentArray == null || _currentArray.Length == 0)
                {
                    MessageBox.Show("Сначала сгенерируйте массив!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var sortedArray = _currentArray
                    .Where(x => x % 2 == 0)
                    .Concat(_currentArray.Where(x => x % 2 != 0))
                    .ToArray();

                TxtResult.Text = string.Join(", ", sortedArray);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}