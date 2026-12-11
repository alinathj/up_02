using up_02.Window;
using System;
using System.Data.Entity;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace up_02.Pages
{
    public partial class OrdersPage : Page
    {
        public OrdersPage()
        {
            InitializeComponent();
            // Меняем заголовок окна
            if (Application.Current.MainWindow != null) Application.Current.MainWindow.Title = "Заказы";
            LoadData();
            UserRole();
        }

        private void UserRole()
        {
            if (Core.CurrentUser != null && Core.CurrentUser.IDRoles == 1)
            {
                TovarPanel.Visibility = Visibility.Visible;
                txtUserInfoOrders.Text = $"Администратор: {Core.CurrentUser.FIO}";
            }
            else
            {
                TovarPanel.Visibility = Visibility.Collapsed;
                if (Core.CurrentUser != null) txtUserInfoOrders.Text = $"Менеджер: {Core.CurrentUser.FIO}";
            }
        }

        private void LoadData()
        {
            lstOrders.ItemsSource = Core.Context.Orders.Include(o => o.Status).Include(o => o.PVZ).ToList();
        }

        private void ButtonAddOrder_Click(object sender, RoutedEventArgs e)
        {
            var crudOrder = new CrudOrders(null);
            crudOrder.ShowDialog();
            LoadData();
        }

        private void ButtonDeleteOrder_Click(object sender, RoutedEventArgs e)
        {
            var order = lstOrders.SelectedItem as Orders;
            if (order == null)
            {
                MessageBox.Show("Сначала выберите заказ!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            if (MessageBox.Show($"Вы уверены в удалении заказа №{order.IDOrder}?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                try
                {
                    var orderProducts = Core.Context.OrderProduct.Where(op => op.IDOrder == order.IDOrder).ToList();
                    Core.Context.OrderProduct.RemoveRange(orderProducts);
                    Core.Context.Orders.Remove(order);
                    Core.Context.SaveChanges();
                    MessageBox.Show($"Заказ {order.IDOrder} успешно удалён", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                    LoadData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при удалении: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void lstOrders_SelectionChanged(object sender, MouseButtonEventArgs e)
        {
            if (Core.CurrentUser == null || Core.CurrentUser.IDRoles != 1) return;
            var selectedTovar = lstOrders.SelectedItem as Orders;
            if (selectedTovar == null) return;

            var crudOrder = new CrudOrders(selectedTovar);
            crudOrder.ShowDialog();
            LoadData();
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new CatalogPage());
        }

        private void btnLogout_Click(object sender, RoutedEventArgs e)
        {
            Core.CurrentUser = null;
            NavigationService.Navigate(new LoginPage());
        }
    }
}