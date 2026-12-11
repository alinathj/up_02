using System;
using System.Linq;
using System.Windows;

namespace up_02.Window
{

    public partial class CrudOrders : System.Windows.Window
    {
        private Orders _currentOrder;

        public CrudOrders(Orders order = null)
        {
            InitializeComponent();
            LoadComboBoxes();

            if (order != null)
            {
                _currentOrder = order;
                Title = "Редактирование заказа";
                dpOrderDate.SelectedDate = _currentOrder.DataZakaza;
                dpDeliveryDate.SelectedDate = _currentOrder.DataDostavki;
                cmbAddress.SelectedValue = _currentOrder.Adress;
                cmbUser.SelectedValue = _currentOrder.IDUser;
                cmbStatus.SelectedValue = _currentOrder.StatusID;
            }
            else
            {
                _currentOrder = new Orders();
                Title = "Добавление заказа";
                dpOrderDate.SelectedDate = DateTime.Now;
            }
        }

        /// <summary>
        /// Загружает данные для выпадающих списков (Адреса, Пользователи, Статусы).
        /// </summary>
        private void LoadComboBoxes()
        {
            cmbAddress.ItemsSource = Core.Context.Address.ToList();
            cmbUser.ItemsSource = Core.Context.Users.ToList();
            cmbStatus.ItemsSource = Core.Context.Status.ToList();
        }

        /// <summary>
        /// Сохраняет данные заказа в базу данных.
        /// </summary>
        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (dpOrderDate.SelectedDate == null || dpDeliveryDate.SelectedDate == null ||
                cmbAddress.SelectedItem == null || cmbUser.SelectedItem == null || cmbStatus.SelectedItem == null)
            {
                MessageBox.Show("Заполните все поля!");
                return;
            }

            _currentOrder.DataZakaza = dpOrderDate.SelectedDate.Value;
            _currentOrder.DataDostavki = dpDeliveryDate.SelectedDate.Value;
            _currentOrder.Adress = (int)cmbAddress.SelectedValue;
            _currentOrder.IDUser = (int)cmbUser.SelectedValue;
            _currentOrder.StatusID = (int)cmbStatus.SelectedValue;
            _currentOrder.Cod = new Random().Next(100, 999);

            if (Title == "Добавление заказа")
            {
                _currentOrder.NumberZakaza = Core.Context.Orders.Any() ? Core.Context.Orders.Max(o => o.NumberZakaza) + 1 : 1;
                Core.Context.Orders.Add(_currentOrder);
            }

            Core.Context.SaveChanges();
            DialogResult = true;
            Close();
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e) => Close();
    }
}