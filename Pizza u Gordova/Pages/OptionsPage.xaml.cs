using Pizza_u_Gordova.PizzeriaUGordova;
using System;
using System.Collections.Generic;
using System.Globalization;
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

namespace Pizza_u_Gordova.Pages
{
    /// <summary>
    /// Логика взаимодействия для OptionsPage.xaml
    /// </summary>
    public partial class OptionsPage : Page
    {
        private Order _currentOrder;
        public OptionsPage(Order order)
        {
            InitializeComponent();

            _currentOrder = order;
            PizzaNameText.Text = $"Пицца: {_currentOrder.SelectedPizza.Name}";
            UpdatePriceDisplay();
        }

        private void Size_Checked(object sender, RoutedEventArgs e)
        {
            if (_currentOrder == null) return;

            if (sender is RadioButton rb && rb.Tag != null)
            {
                if (double.TryParse(rb.Tag.ToString(), System.Globalization.NumberStyles.Any,
                    System.Globalization.CultureInfo.InvariantCulture, out double multiplier))
                {
                    _currentOrder.SizeMultiplier = multiplier;
                    UpdatePriceDisplay();
                }
            }
        }

        private void AddTopping_Click(object sender, RoutedEventArgs e)
        {
            if (ToppingsCombo.SelectedItem is ComboBoxItem selectedItem)
            {
                string name = selectedItem.Content.ToString();
                decimal price = decimal.Parse(selectedItem.Tag.ToString());

                _currentOrder.Toppings.Add(name);
                _currentOrder.ToppingsPrice += price;

                // Обновляем UI
                AddedToppingsList.Items.Add(name);
                UpdatePriceDisplay();
            }
        }

        private void UpdatePriceDisplay()
        {
            if (TotalPriceText != null)
                TotalPriceText.Text = $"Итого: {_currentOrder.TotalPrice:F2}₽";
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        private void Order_Click(object sender, RoutedEventArgs e)
        {
            // Переходим на страницу подтверждения
            NavigationService.Navigate(new ConfirmPage(_currentOrder));
        }
    }
}
