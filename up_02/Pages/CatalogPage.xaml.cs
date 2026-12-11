using up_02.Window;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.TextFormatting;

namespace up_02.Pages
{
    public partial class CatalogPage : Page
    {
        private List<Products> _allProducts = new List<Products>();
        public string Source = "";
        public string Sort = "";
        public string Fulter = "";

        public CatalogPage()
        {
            InitializeComponent();
            // Меняем заголовок окна
            if (Application.Current.MainWindow != null) Application.Current.MainWindow.Title = "Каталог товаров";
            LoadData();
            UserRole();
        }

        private void UserRole()
        {
            if (Core.CurrentUser == null)
            {
                txtUserInfo.Text = "Гость";
                FilterPanel.Visibility = Visibility.Collapsed;
                return;
            }

            string roleName = "";
            switch (Core.CurrentUser.IDRoles)
            {
                case 1:
                    roleName = "Администратор";
                    FilterPanel.Visibility = Visibility.Visible;
                    TovarPanel.Visibility = Visibility.Visible;
                    btnOrder.Visibility = Visibility.Visible;
                    break;
                case 2:
                    roleName = "Менеджер";
                    FilterPanel.Visibility = Visibility.Visible;
                    TovarPanel.Visibility = Visibility.Collapsed;
                    btnOrder.Visibility = Visibility.Visible;
                    break;
                default:
                    roleName = "Клиент";
                    FilterPanel.Visibility = Visibility.Collapsed;
                    TovarPanel.Visibility = Visibility.Collapsed;
                    btnOrder.Visibility = Visibility.Collapsed;
                    break;
            }
            txtUserInfo.Text = $"{roleName}: {Core.CurrentUser.FIO}";
        }

        public void LoadData()
        {
            _allProducts = Core.Context.Products.Include(p => p.Category).Include(p => p.Suppliers).Include(p => p.Manufacturers).ToList();

            var SupplerName = Core.Context.Suppliers.Select(s => s.Supplier).Distinct().OrderBy(s => s).ToList();
            SupplerName.Insert(0, "Все поставщики");
            cmbSupplier.ItemsSource = SupplerName;
            cmbSupplier.SelectedIndex = 0;

            ApplyFilter();
        }

        public void ApplyFilter()
        {
            IEnumerable<Products> filteredList = _allProducts;

            if (!string.IsNullOrWhiteSpace(Source))
            {
                string[] SearceWords = Source.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                filteredList = filteredList.Where(p =>
                {
                    string combinedText = $"{p.Name} {p.Unit} {p.Suppliers.Supplier} {p.Manufacturers.Manufacturer} ".ToLower() +
                    $"{p.Category.CategoryTovara} {p.Description} ".ToLower();
                    return SearceWords.All(word => combinedText.Contains(word));
                });
            }
            if (!string.IsNullOrWhiteSpace(Sort))
            {
                switch (Sort)
                {
                    case "Цене (Возрастание)": filteredList = filteredList.OrderBy(p => p.Price); break;
                    case "Цене (Убывание)": filteredList = filteredList.OrderByDescending(p => p.Price); break;
                    case "Количеству на складе (Возрастание)": filteredList = filteredList.OrderBy(p => p.Quantity); break;
                    case "Количеству на складе (Убывание)": filteredList = filteredList.OrderByDescending(p => p.Quantity); break;
                }
            }
            if (!string.IsNullOrWhiteSpace(Fulter))
            {
                filteredList = filteredList.Where(p => p.Suppliers.Supplier == Fulter);
            }
            lstTovar.ItemsSource = filteredList.ToList();
        }

        private void ItemBorder_Loaded(object sender, RoutedEventArgs e)
        {
            var border = sender as Border;
            var p = border.DataContext as Products;

            if (p.Quantity == 0)
            {
                border.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#87CEEB"));
            }
            else if (p.Discount > 17)
            {
                border.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFDEAD"));
            }
            else
            {
                border.Background = Brushes.White;
            }
        }

        private void OldPrice_Loaded(object sender, RoutedEventArgs e)
        {
            var tb = sender as TextBlock;
            var p = tb.DataContext as Products;
            tb.Visibility = p.Discount > 0 ? Visibility.Visible : Visibility.Collapsed;
        }

        private void FinalPrice_Loaded(object sender, RoutedEventArgs e)
        {
            var tb = sender as TextBlock;
            var p = tb.DataContext as Products;
            decimal final = Math.Round((decimal)p.Price * (1 - (decimal)p.Discount / 100), 2);
            tb.Text = final.ToString();
        }

        private void txtSource_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (txtSource == null) return;
            Source = txtSource.Text?.Trim().ToLower();
            ApplyFilter();
        }

        private void cmbPrice_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cmbPrice.SelectedItem is ComboBoxItem comboBoxItem)
            {
                Sort = comboBoxItem.Content.ToString();
                ApplyFilter();
            }
        }

        private void cmbSupplier_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            string selected = cmbSupplier.SelectedItem as string;
            Fulter = (selected == "Все поставщики") ? "" : (selected ?? "");
            ApplyFilter();
        }

        private void ButtonAddProduct_Click(object sender, RoutedEventArgs e)
        {
            var crudProduct = new CrudProduct(null);
            crudProduct.ShowDialog();
            LoadData();
        }

        private void ButtonDeleteProduct_Click(object sender, RoutedEventArgs e)
        {
            var product = lstTovar.SelectedItem as Products;
            if (product == null)
            {
                MessageBox.Show("Сначала выберите товар!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (MessageBox.Show($"Вы уверены в удалении товара \"{product.Name}\"?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                try
                {
                    Core.Context.Products.Remove(product);
                    Core.Context.SaveChanges();
                    MessageBox.Show($"Товар {product.Name} успешно удален", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                    LoadData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void lstTovar_SelectionChanged(object sender, MouseButtonEventArgs e)
        {
            if (Core.CurrentUser == null || Core.CurrentUser.IDRoles != 1) return;
            var selectedTovar = lstTovar.SelectedItem as Products;
            if (selectedTovar != null)
            {
                var crudProduct = new CrudProduct(selectedTovar);
                crudProduct.ShowDialog();
                LoadData();
            }
        }

        private void BtnOrders_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new OrdersPage());
        }

        private void btnLogout_Click(object sender, RoutedEventArgs e)
        {
            Core.CurrentUser = null;
            NavigationService.Navigate(new LoginPage());
        }
    }
}