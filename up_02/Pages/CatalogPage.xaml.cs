using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using up_02.Window;

namespace up_02.Pages
{
    /// <summary>
    /// Логика взаимодействия для страницы каталога товаров.
    /// </summary>
    public partial class GatalogPage : Page
    {
        public GatalogPage()
        {
            InitializeComponent();
            LoadUserInfoAndRights();
            LoadCategories();
            LoadProducts();
        }

        /// <summary>
        /// Загружает ФИО и РОЛЬ пользователя, настраивает видимость элементов.
        /// </summary>
        private void LoadUserInfoAndRights()
        {
            if (Core.CurrentUser != null)
            {
                int roleId = Core.CurrentUser.IDRoles ?? 3;
                string roleName = "";

                if (roleId == 1)
                {
                    roleName = "Администратор";
                    FilterPanel.Visibility = Visibility.Visible;
                    AdminButtonsPanel.Visibility = Visibility.Visible;
                    btnGoToOrders.Visibility = Visibility.Visible;
                }
                else if (roleId == 2)
                {
                    roleName = "Менеджер";
                    FilterPanel.Visibility = Visibility.Visible;
                    AdminButtonsPanel.Visibility = Visibility.Collapsed;
                    btnGoToOrders.Visibility = Visibility.Visible;
                }
                else
                {
                    roleName = "Клиент";
                    FilterPanel.Visibility = Visibility.Collapsed;
                    AdminButtonsPanel.Visibility = Visibility.Collapsed;
                    btnGoToOrders.Visibility = Visibility.Collapsed;
                }

                txtUserInfo.Text = $"{roleName}: {Core.CurrentUser.FIO}";
            }
            else
            {
                txtUserInfo.Text = "Гость";
                FilterPanel.Visibility = Visibility.Collapsed;
                AdminButtonsPanel.Visibility = Visibility.Collapsed;
                btnGoToOrders.Visibility = Visibility.Collapsed;
            }
        }

        private void LoadCategories()
        {
            var categories = Core.Context.Category.ToList();
            categories.Insert(0, new Category { ID = 0, CategoryTovara = "Все" });
            cmbCategoryFilter.ItemsSource = categories;
            cmbCategoryFilter.SelectedIndex = 0;
        }

        private void LoadProducts()
        {
            if (dgProducts == null) return;

            var query = Core.Context.Products.AsQueryable();

            if (txtSearch != null && !string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                string searchText = txtSearch.Text.ToLower();
                query = query.Where(p => p.Name.ToLower().Contains(searchText));
            }

            if (cmbCategoryFilter != null && cmbCategoryFilter.SelectedItem is Category selectedCat && selectedCat.ID != 0)
            {
                query = query.Where(p => p.IDGategori == selectedCat.ID);
            }

            if (cmbSort != null)
            {
                if (cmbSort.SelectedIndex == 1)
                    query = query.OrderBy(p => p.Price);
                else if (cmbSort.SelectedIndex == 2)
                    query = query.OrderByDescending(p => p.Price);
            }

            dgProducts.ItemsSource = query.ToList();
        }

        private void txtSearch_TextChanged(object sender, TextChangedEventArgs e) => LoadProducts();
        private void cmbCategoryFilter_SelectionChanged(object sender, SelectionChangedEventArgs e) => LoadProducts();
        private void cmbSort_SelectionChanged(object sender, SelectionChangedEventArgs e) => LoadProducts();

        /// <summary>
        /// Подсветка строк (Скидка > 17%).
        /// </summary>
        private void dgProducts_LoadingRow(object sender, DataGridRowEventArgs e)
        {
            var product = e.Row.Item as Products;
            if (product != null && product.Discount > 17)
            {
                e.Row.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFDEAD"));
            }
        }

        /// <summary>
        /// Переход на страницу заказов.
        /// </summary>
        private void btnGoToOrders_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new OrdersPage());
        }

        private void btnAddProduct_Click(object sender, RoutedEventArgs e)
        {
            CrudProduct window = new CrudProduct();
            if (window.ShowDialog() == true) LoadProducts();
        }

        private void btnEditProduct_Click(object sender, RoutedEventArgs e)
        {
            if (dgProducts.SelectedItem is Products selectedProduct)
            {
                CrudProduct window = new CrudProduct(selectedProduct);
                if (window.ShowDialog() == true) LoadProducts();
            }
            else MessageBox.Show("Выберите товар для редактирования!");
        }

        private void dgProducts_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (Core.CurrentUser != null && Core.CurrentUser.IDRoles == 1)
                btnEditProduct_Click(sender, e);
        }

        private void btnDeleteProduct_Click(object sender, RoutedEventArgs e)
        {
            if (dgProducts.SelectedItem is Products selectedProduct)
            {
                var result = MessageBox.Show($"Удалить товар {selectedProduct.Name}?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        Core.Context.Products.Remove(selectedProduct);
                        Core.Context.SaveChanges();
                        LoadProducts();
                    }
                    catch
                    {
                        MessageBox.Show("Нельзя удалить товар, так как он присутствует в заказах!");
                    }
                }
            }
            else MessageBox.Show("Выберите товар для удаления!");
        }

        private void btnLogout_Click(object sender, RoutedEventArgs e)
        {
            Core.CurrentUser = null;
            NavigationService.Navigate(new LoginPage());
        }
    }
}