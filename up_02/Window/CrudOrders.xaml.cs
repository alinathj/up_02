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

        /// <summary>
        /// Конструктор окна.
        /// </summary>
        /// <param name="order">Объект заказа для редактирования. Если null, создается новый заказ.</param>
        public CrudOrders(Orders order = null)
        {
            InitializeComponent();
            LoadComboBoxes();

            if (order != null)
            {
                _currentOrder = order;
                Title = "Редактирование заказа";
                dpOrderDate.SelectedDate = _currentOrder.OrderDate;
                dpDeliveryDate.SelectedDate = _currentOrder.DeliveryDate;
                cmbPVZ.SelectedValue = _currentOrder.AddressPoint;
                cmbUser.SelectedValue = _currentOrder.IDUsers;
                cmbStatus.SelectedValue = _currentOrder.IDStatus;
            }
            else
            {
                _currentOrder = new Orders();
                Title = "Добавление заказа";
                dpOrderDate.SelectedDate = DateTime.Now;
            }
        }

        /// <summary>
        /// Заполняет выпадающие списки данными из БД (ПВЗ, Пользователи, Статусы).
        /// </summary>
        private void LoadComboBoxes()
        {
            cmbPVZ.ItemsSource = Core.Context.PVZ.ToList();
            cmbUser.ItemsSource = Core.Context.Users.ToList();
            cmbStatus.ItemsSource = Core.Context.Status.ToList();
        }

        /// <summary>
        /// Сохраняет данные заказа в базу данных.
        /// </summary>
        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (dpOrderDate.SelectedDate == null || dpDeliveryDate.SelectedDate == null ||
                cmbPVZ.SelectedItem == null || cmbUser.SelectedItem == null || cmbStatus.SelectedItem == null)
            {
                MessageBox.Show("Заполните все поля!");
                return;
            }

            _currentOrder.OrderDate = dpOrderDate.SelectedDate.Value;
            _currentOrder.DeliveryDate = dpDeliveryDate.SelectedDate.Value;
            _currentOrder.AddressPoint = (int)cmbPVZ.SelectedValue;
            _currentOrder.IDUsers = (int)cmbUser.SelectedValue;
            _currentOrder.IDStatus = (int)cmbStatus.SelectedValue;
            _currentOrder.Kod = new Random().Next(100, 999);

            if (Title == "Добавление заказа")
            {
                _currentOrder.IDOrder = Core.Context.Orders.Any() ? Core.Context.Orders.Max(o => o.IDOrder) + 1 : 1;
                Core.Context.Orders.Add(_currentOrder);
            }

            Core.Context.SaveChanges();
            DialogResult = true;
            Close();
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e) => Close();
    }
}