using Microsoft.Win32;
using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Media.Imaging;

namespace up_02.Windows
{
    /// <summary>
    /// Логика взаимодействия для окна добавления и редактирования товара.
    /// </summary>
    public partial class CrudProduct : System.Windows.Window
    {
        private string _selectedNewFilePath = null;
        private readonly string _imagesFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images");
        private Products _currentProduct;

        public CrudProduct(Products products)
        {
            InitializeComponent();
            _currentProduct = products ?? new Products();

            LoadData();
            FillFields();
        }

        private void LoadData()
        {
            cmbCategory.ItemsSource = Core.Context.Category.ToList();
            cmbManufacturer.ItemsSource = Core.Context.Manufacturers.ToList();
            cmbSupplier.ItemsSource = Core.Context.Suppliers.ToList();
        }

        private void FillFields()
        {
            // Пытаемся загрузить картинку товара
            if (!string.IsNullOrEmpty(_currentProduct.Image))
            {
                string fileName = Path.GetFileName(_currentProduct.Image);
                DisplayImage(Path.Combine(_imagesFolder, fileName));
            }
            else
            {
                LoadDefaultImage();
            }

            if (_currentProduct.IDProduct > 0)
            {
                spID.Visibility = Visibility.Visible;
                txtID.Text = _currentProduct.IDProduct.ToString();
                txtImage.Text = _currentProduct.Image ?? string.Empty;
                txtName.Text = _currentProduct.Name;
                cmbCategory.SelectedValue = _currentProduct.IDGategori;
                txtDescription.Text = _currentProduct.Description;
                cmbManufacturer.SelectedValue = _currentProduct.IDManufacturers;
                cmbSupplier.SelectedValue = _currentProduct.IDSuppliers;
                txtPrice.Text = _currentProduct.Price.ToString();
                txtUnit.Text = _currentProduct.Unit;
                txtQuantity.Text = _currentProduct.Quantity.ToString();
                txtDiscount.Text = _currentProduct.Discount.ToString();
            }
            else
            {
                spID.Visibility = Visibility.Collapsed;
                txtUnit.Text = "шт.";
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) || cmbCategory.SelectedValue == null ||
                cmbManufacturer.SelectedValue == null || cmbSupplier.SelectedValue == null ||
                string.IsNullOrWhiteSpace(txtPrice.Text) || string.IsNullOrWhiteSpace(txtUnit.Text) ||
                string.IsNullOrWhiteSpace(txtQuantity.Text) || string.IsNullOrWhiteSpace(txtDiscount.Text))
            {
                MessageBox.Show("Заполните обязательные поля!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (!decimal.TryParse(txtPrice.Text, out decimal price) || price <= 0) return;
            if (!int.TryParse(txtQuantity.Text, out int quantity) || quantity < 0) return;
            if (!double.TryParse(txtDiscount.Text, out double discount) || discount < 0 || discount >= 100) return;

            // Если пользователь выбрал новую картинку
            if (!string.IsNullOrEmpty(_selectedNewFilePath))
            {
                try
                {
                    if (ImgPreview.Source is BitmapImage previewBitmap)
                    {
                        if (!Directory.Exists(_imagesFolder)) Directory.CreateDirectory(_imagesFolder);
                        string fileName = Path.GetFileName(_selectedNewFilePath);
                        string destinationPath = Path.Combine(_imagesFolder, fileName);

                        var encoder = new JpegBitmapEncoder();
                        encoder.Frames.Add(BitmapFrame.Create(previewBitmap));
                        using (var stream = new FileStream(destinationPath, FileMode.Create, FileAccess.Write, FileShare.None))
                        {
                            encoder.Save(stream);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при сохранении изображения: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
            }

            _currentProduct.Name = txtName.Text.Trim();
            _currentProduct.Description = txtDescription.Text.Trim();
            _currentProduct.Image = string.IsNullOrWhiteSpace(txtImage.Text) ? null : txtImage.Text.Trim();
            _currentProduct.IDGategori = (int)cmbCategory.SelectedValue;
            _currentProduct.IDManufacturers = (int)cmbManufacturer.SelectedValue;
            _currentProduct.IDSuppliers = (int)cmbSupplier.SelectedValue;
            _currentProduct.Price = (float)price;
            _currentProduct.Unit = txtUnit.Text.Trim();
            _currentProduct.Quantity = quantity;
            _currentProduct.Discount = (float)discount;

            if (_currentProduct.IDProduct == 0)
            {
                Core.Context.Products.Add(_currentProduct);
            }

            try
            {
                Core.Context.SaveChanges();
                MessageBox.Show("Данные успешно сохранены!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e) => Close();

        private void BtnDowlound_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog() { Filter = "Изображения (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png" };
            if (openFileDialog.ShowDialog() == true)
            {
                _selectedNewFilePath = openFileDialog.FileName;
                txtImage.Text = Path.GetFileName(_selectedNewFilePath);
                DisplayImage(_selectedNewFilePath); // Показываем новую картинку
            }
        }

        /// <summary>
        /// Умная загрузка картинки: ищет физически на диске, потом в ресурсах.
        /// </summary>
        private void DisplayImage(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
            {
                LoadDefaultImage();
                return;
            }

            try
            {
                BitmapImage bitmap = new BitmapImage();
                bitmap.BeginInit();
                bitmap.CacheOption = BitmapCacheOption.OnLoad;

                // 1. Проверяем, есть ли файл физически по указанному пути
                if (File.Exists(filePath))
                {
                    bitmap.UriSource = new Uri(filePath, UriKind.Absolute);
                }
                else
                {
                    // 2. Если это ресурс (вшит в программу), грузим через pack URI
                    string justName = Path.GetFileName(filePath);
                    bitmap.UriSource = new Uri($"pack://application:,,,/Images/{justName}", UriKind.Absolute);
                }

                bitmap.EndInit();
                ImgPreview.Source = bitmap;
            }
            catch
            {
                LoadDefaultImage(); // Если ничего не нашли, грузим заглушку
            }
        }

        /// <summary>
        /// Принудительно загружает картинку-заглушку.
        /// </summary>
        private void LoadDefaultImage()
        {
            try
            {
                BitmapImage bitmap = new BitmapImage();
                bitmap.BeginInit();

                string defaultPath = Path.Combine(_imagesFolder, "picture.png");
                if (File.Exists(defaultPath))
                    bitmap.UriSource = new Uri(defaultPath);
                else
                    bitmap.UriSource = new Uri("pack://application:,,,/Images/picture.png", UriKind.Absolute);

                bitmap.CacheOption = BitmapCacheOption.OnLoad;
                bitmap.EndInit();
                ImgPreview.Source = bitmap;
            }
            catch
            {
                ImgPreview.Source = null;
            }
        }
    }
}