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
    /// Логика взаимодействия для MainPage.xaml
    /// </summary>
    public partial class MainPage : Page
    {
        public MainPage()
        {
            InitializeComponent();

            List<Pizza> pizzas = new List<Pizza>()
            {
                new Pizza() {Name = "Пепперони", Description = "Колбаса, сыр", BasePrice = 450 },
                new Pizza() {Name = "4 Сыра", Description = "Моцарелла, Чеддер, Пармезан, Дорблю", BasePrice = 350 },
                new Pizza() {Name = "Дьяволо", Description = "Острая колбаса, Страчателла", BasePrice = 400 },
                new Pizza() {Name = "Мясная", Description = "Бекон, Говядина, Курица", BasePrice = 550 },
                new Pizza() {Name = "Гавайская", Description = "Курица, Ананасы, Ветчина", BasePrice = 400}
            };
            PizzasListBox.ItemsSource = pizzas;


        }

        private void PizzasListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            NextButton.IsEnabled = PizzasListBox.SelectedItem != null;
        }

        private void NextButton_Click(object sender, RoutedEventArgs e)
        {
            var selectedPizza = (Pizza)PizzasListBox.SelectedItem;

            Order newOrder = new Order { SelectedPizza = selectedPizza };

            NavigationService.Navigate(new OptionsPage(newOrder));
        }
    }
}
