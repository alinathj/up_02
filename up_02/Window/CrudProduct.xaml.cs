using System;
using System.Linq;
using System.Windows;
using System.Windows.Media.Imaging;
using Microsoft.Win32;
using System.IO;

namespace up_02.Window
{

    public partial class CrudProduct : System.Windows.Window
    {
        private Products _currentProduct;
        private string _newImageName = null;

        public CrudProduct(Products product = null)
        {
            InitializeComponent();
            LoadComboBoxes();

            if (product != null)
            {
                _currentProduct = product;
                Title = "Редактирование товара";
                LoadProductData();
            }
            else
            {
                _currentProduct = new Products();
                Title = "Добавление товара";
                txtArtikul.Text = "NEW" + new Random().Next(100, 999);
            }
        }

        /// <summary>
        /// Загружает данные для выпадающих списков из базы данных.
        /// </summary>
        private void LoadComboBoxes()
        {
            cmbCategory.ItemsSource = Core.Context.Gategori.ToList();
            cmbManufacturer.ItemsSource = Core.Context.Manufacturers.ToList();
            cmbSupplier.ItemsSource = Core.Context.Suppliers.ToList();
        }

        /// <summary>
        /// Загружает данные выбранного товара в поля формы.
        /// </summary>
        private void LoadProductData()
        {
            txtArtikul.Text = _currentProduct.Artickle;
            txtName.Text = _currentProduct.Name;
            txtPrice.Text = _currentProduct.Price.ToString();
            txtDiscount.Text = _currentProduct.Discount.ToString();
            txtQuantity.Text = _currentProduct.QuantityStock.ToString();
            txtUnit.Text = _currentProduct.Unit;
            txtDescription.Text = _currentProduct.Description;

            cmbCategory.SelectedValue = _currentProduct.IDCategory;
            cmbManufacturer.SelectedValue = _currentProduct.IDManufacturer;
            cmbSupplier.SelectedValue = _currentProduct.IDSupplier;

            if (!string.IsNullOrEmpty(_currentProduct.Image))
            {
                imgProduct.Source = new BitmapImage(new Uri(_currentProduct.ImagePath, UriKind.RelativeOrAbsolute));
            }
        }

        /// <summary>
        /// Открывает диалоговое окно для выбора картинки и копирует её в папку Images.
        /// </summary>
        private void btnSelectImage_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Image files (*.png;*.jpeg;*.jpg)|*.png;*.jpeg;*.jpg";

            if (openFileDialog.ShowDialog() == true)
            {
                _newImageName = Guid.NewGuid().ToString() + Path.GetExtension(openFileDialog.FileName);
                string destPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images", _newImageName);

                Directory.CreateDirectory(Path.GetDirectoryName(destPath));
                File.Copy(openFileDialog.FileName, destPath, true);

                imgProduct.Source = new BitmapImage(new Uri(destPath));
            }
        }

        /// <summary>
        /// Сохраняет новый товар или изменения существующего в базу данных.
        /// </summary>
        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtArtikul.Text) || string.IsNullOrWhiteSpace(txtName.Text) ||
                string.IsNullOrWhiteSpace(txtPrice.Text) || cmbCategory.SelectedItem == null)
            {
                MessageBox.Show("Заполните обязательные поля (Артикул, Название, Цена, Категория)!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            try
            {
                _currentProduct.Artickle = txtArtikul.Text;
                _currentProduct.Name = txtName.Text;
                _currentProduct.Price = int.Parse(txtPrice.Text);
                _currentProduct.Discount = string.IsNullOrEmpty(txtDiscount.Text) ? 0 : int.Parse(txtDiscount.Text);
                _currentProduct.QuantityStock = string.IsNullOrEmpty(txtQuantity.Text) ? 0 : int.Parse(txtQuantity.Text);
                _currentProduct.Unit = txtUnit.Text;
                _currentProduct.Description = txtDescription.Text;

                _currentProduct.IDCategory = (int)cmbCategory.SelectedValue;
                _currentProduct.IDManufacturer = (int)cmbManufacturer.SelectedValue;
                _currentProduct.IDSupplier = (int)cmbSupplier.SelectedValue;

                if (_newImageName != null)
                {
                    _currentProduct.Image = _newImageName;
                }

                if (Title == "Добавление товара")
                {
                    Core.Context.Products.Add(_currentProduct);
                }

                Core.Context.SaveChanges();
                MessageBox.Show("Товар успешно сохранен!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при сохранении: " + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}