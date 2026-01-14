using Pizza_u_Gordova.PizzeriaUGordova;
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

namespace Pizza_u_Gordova.Pages
{
    /// <summary>
    /// Логика взаимодействия для ConfirmPage.xaml
    /// </summary>
    public partial class ConfirmPage : Page
    {
        public ConfirmPage(Order order)
        {
            InitializeComponent();
            GenerateSummary(order);
        }

        private void GenerateSummary(Order order)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine($"Пицца: {order.SelectedPizza.Name}");
            sb.AppendLine($"Коэффициент размера: {order.SizeMultiplier}");

            if (order.Toppings.Count > 0)
            {
                sb.AppendLine("Добавки: " + string.Join(", ", order.Toppings));
            }
            else
            {
                sb.AppendLine("Без добавок");
            }

            sb.AppendLine("------------------");
            sb.AppendLine($"К оплате: {order.TotalPrice:F2}₽");

            OrderSummaryText.Text = sb.ToString();
        }

        private void Confirm_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NameBox.Text))
            {
                MessageBox.Show("Пожалуйста, введите имя!", "Ошибка");
                return;
            }

            string payment = ((ComboBoxItem)PaymentCombo.SelectedItem).Content.ToString();

            MessageBox.Show($"Спасибо, {NameBox.Text}!\nВаш заказ оформлен.\nОплата: {payment}",
                            "Пиццерия 'У Гордова'");
        }
    }
}
