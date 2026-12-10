using System;
using System.Linq;
using System.Windows;
using System.Windows.Media.Imaging;
using Microsoft.Win32;
using System.IO;

namespace up_02.Window
{
    /// <summary>
    /// Логика взаимодействия для окна добавления и редактирования товара.
    /// </summary>
    public partial class CrudProduct : System.Windows.Window
    {
        private Products _currentProduct;
        private string _newImageName = null;

        /// <summary>
        /// Конструктор окна.
        /// </summary>
        /// <param name="product">Объект товара для редактирования. Если null, создается новый товар.</param>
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
        /// Заполняет выпадающие списки данными из справочников БД (Категории, Производители, Поставщики).
        /// </summary>
        private void LoadComboBoxes()
        {
            cmbCategory.ItemsSource = Core.Context.Category.ToList();
            cmbManufacturer.ItemsSource = Core.Context.Manufacturers.ToList();
            cmbSupplier.ItemsSource = Core.Context.Suppliers.ToList();
        }

        /// <summary>
        /// Загружает данные редактируемого товара в поля формы.
        /// </summary>
        private void LoadProductData()
        {
            txtArtikul.Text = _currentProduct.Artikul;
            txtName.Text = _currentProduct.Name;
            txtPrice.Text = _currentProduct.Price.ToString();
            txtDiscount.Text = _currentProduct.Discount.ToString();
            txtQuantity.Text = _currentProduct.Quantity.ToString();
            txtUnit.Text = _currentProduct.Unit;
            txtDescription.Text = _currentProduct.Description;

            cmbCategory.SelectedValue = _currentProduct.IDGategori;
            cmbManufacturer.SelectedValue = _currentProduct.IDManufacturers;
            cmbSupplier.SelectedValue = _currentProduct.IDSuppliers;

            if (!string.IsNullOrEmpty(_currentProduct.Image))
            {
                imgProduct.Source = new BitmapImage(new Uri(_currentProduct.ImagePath, UriKind.RelativeOrAbsolute));
            }
        }

        /// <summary>
        /// Открывает диалоговое окно выбора файла для загрузки нового изображения товара.
        /// Копирует выбранный файл в локальную папку Images проекта.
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
        /// Сохраняет данные товара (нового или измененного) в базу данных.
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
                _currentProduct.Artikul = txtArtikul.Text;
                _currentProduct.Name = txtName.Text;
                _currentProduct.Price = float.Parse(txtPrice.Text);
                _currentProduct.Discount = string.IsNullOrEmpty(txtDiscount.Text) ? 0 : float.Parse(txtDiscount.Text);
                _currentProduct.Quantity = string.IsNullOrEmpty(txtQuantity.Text) ? 0 : int.Parse(txtQuantity.Text);
                _currentProduct.Unit = txtUnit.Text;
                _currentProduct.Description = txtDescription.Text;

                _currentProduct.IDGategori = (int)cmbCategory.SelectedValue;
                _currentProduct.IDManufacturers = (int)cmbManufacturer.SelectedValue;
                _currentProduct.IDSuppliers = (int)cmbSupplier.SelectedValue;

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