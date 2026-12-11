using System;
using System.Linq;
using System.Windows;

namespace up_02.Window
{
    /// <summary>
    /// Логика взаимодействия для окна добавления и редактирования заказа.
    /// </summary>
    public partial class CrudOrders : System.Windows.Window
    {
        private Orders _currentOrder;

        public CrudOrders(Orders order)
        {
            InitializeComponent();
            LoadData();

            if (order != null)
            {
                _currentOrder = Core.Context.Orders.FirstOrDefault(o => o.IDOrder == order.IDOrder) ?? order;
            }
            else
            {
                _currentOrder = new Orders
                {
                    OrderDate = DateTime.Today,
                    DeliveryDate = DateTime.Today.AddDays(3)
                };
            }
            FillFields();
        }

        private void LoadData()
        {
            cmbStatus.ItemsSource = Core.Context.Status.ToList();
            cmbPVZ.ItemsSource = Core.Context.PVZ.ToList();
        }

        private void FillFields()
        {
            if (_currentOrder != null)
            {
                txtArtikul.Text = _currentOrder.Artikul;
            }

            if (_currentOrder.IDStatus > 0)
            {
                cmbStatus.SelectedValue = _currentOrder.IDStatus;
            }

            if (_currentOrder.AddressPoint > 0)
            {
                cmbPVZ.SelectedValue = _currentOrder.AddressPoint;
            }

            dpOrderDate.SelectedDate = _currentOrder.OrderDate == default(DateTime)
                ? DateTime.Today
                : _currentOrder.OrderDate;

            dpDeliveryDate.SelectedDate = _currentOrder.DeliveryDate == default(DateTime)
                ? DateTime.Today.AddDays(3)
                : _currentOrder.DeliveryDate;
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtArtikul.Text) ||
                cmbStatus.SelectedItem == null ||
                cmbPVZ.SelectedItem == null ||
                !dpOrderDate.SelectedDate.HasValue ||
                !dpDeliveryDate.SelectedDate.HasValue)
            {
                MessageBox.Show("Заполните все поля!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (dpDeliveryDate.SelectedDate.Value.Date < dpOrderDate.SelectedDate.Value.Date)
            {
                MessageBox.Show("Дата выдачи не может быть раньше даты заказа", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            try
            {
                _currentOrder.Artikul = txtArtikul.Text;
                _currentOrder.IDStatus = (int)cmbStatus.SelectedValue;
                _currentOrder.AddressPoint = (int)cmbPVZ.SelectedValue;
                _currentOrder.OrderDate = dpOrderDate.SelectedDate.Value;
                _currentOrder.DeliveryDate = dpDeliveryDate.SelectedDate.Value;

                if (_currentOrder.IDOrder == 0)
                {
                    _currentOrder.IDUsers = Core.CurrentUser != null ? Core.CurrentUser.ID : 1;
                    _currentOrder.Kod = (Core.Context.Orders.Max(o => (int?)o.Kod) ?? 0) + 1;
                    Core.Context.Orders.Add(_currentOrder);
                }

                Core.Context.SaveChanges();
                MessageBox.Show("Данные успешно сохранены!", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}