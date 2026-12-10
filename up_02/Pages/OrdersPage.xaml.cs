using System.Linq;
using System.Windows;
using System.Windows.Controls;
using up_02.Window;

namespace up_02.Pages
{
    /// <summary>
    /// Логика взаимодействия для страницы просмотра и управления заказами.
    /// </summary>
    public partial class OrdersPage : Page
    {
        public OrdersPage()
        {
            InitializeComponent();
            LoadRights();
            LoadOrders();
        }

        /// <summary>
        /// Настраивает интерфейс в зависимости от роли пользователя.
        /// Кнопки управления заказами доступны только администратору.
        /// </summary>
        private void LoadRights()
        {
            if (Core.CurrentUser != null)
            {
                txtUserInfoOrders.Text = $"Заказы ({Core.CurrentUser.FIO})";
                if (Core.CurrentUser.IDRoles == 1)
                    AdminOrderButtons.Visibility = Visibility.Visible;
                else
                    AdminOrderButtons.Visibility = Visibility.Collapsed;
            }
        }

        /// <summary>
        /// Загружает список всех заказов из базы данных.
        /// </summary>
        private void LoadOrders()
        {
            dgOrders.ItemsSource = Core.Context.Orders.ToList();
        }

        private void btnAddOrder_Click(object sender, RoutedEventArgs e)
        {
            CrudOrders window = new CrudOrders();
            if (window.ShowDialog() == true) LoadOrders();
        }

        private void btnEditOrder_Click(object sender, RoutedEventArgs e)
        {
            if (dgOrders.SelectedItem is Orders selectedOrder)
            {
                CrudOrders window = new CrudOrders(selectedOrder);
                if (window.ShowDialog() == true) LoadOrders();
            }
            else MessageBox.Show("Выберите заказ!");
        }

        private void dgOrders_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (Core.CurrentUser != null && Core.CurrentUser.IDRoles == 1)
                btnEditOrder_Click(sender, e);
        }

        /// <summary>
        /// Удаляет выбранный заказ из базы данных.
        /// </summary>
        private void btnDeleteOrder_Click(object sender, RoutedEventArgs e)
        {
            if (dgOrders.SelectedItem is Orders selectedOrder)
            {
                if (MessageBox.Show("Удалить заказ?", "Подтверждение", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                {
                    try
                    {
                        Core.Context.Orders.Remove(selectedOrder);
                        Core.Context.SaveChanges();
                        LoadOrders();
                    }
                    catch { MessageBox.Show("Ошибка удаления! Возможно, в заказе есть товары."); }
                }
            }
        }

        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new GatalogPage());
        }
    }
}