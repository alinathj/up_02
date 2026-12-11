using Microsoft.Win32;
using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Media.Imaging;

namespace up_02.Window
{
    /// <summary>
    /// Логика взаимодействия для окна добавления и редактирования товара.
    /// </summary>
    public partial class CrudProduct : System.Windows.Window
    {
        private string _selectedNewFilePath = null;
        private string _currentSavedFilePath = null;
        private readonly string _imagesFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Image");
        private Products _currentProduct;

        public CrudProduct(Products products)
        {
            InitializeComponent();
            _currentProduct = products ?? new Products();
            _currentSavedFilePath = _currentProduct.Image;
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
            if (!string.IsNullOrEmpty(_currentSavedFilePath))
            {
                string fileName = Path.GetFileName(_currentSavedFilePath);
                DisplayImage(Path.Combine(_imagesFolder, fileName));
            }

            if (!string.IsNullOrEmpty(_currentProduct.Artikul))
            {
                spID.Visibility = Visibility.Visible;
                txtArtikul.Text = _currentProduct.Artikul;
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
                spID.Visibility = Visibility.Visible;
                txtArtikul.Text = "NEW" + new Random().Next(100, 999);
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

            if (!decimal.TryParse(txtPrice.Text, out decimal price) || price <= 0)
            {
                MessageBox.Show("Цена должна быть числом больше 0", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (!int.TryParse(txtQuantity.Text, out int quantity) || quantity < 0)
            {
                MessageBox.Show("Количество товара не может быть отрицательным", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (!double.TryParse(txtDiscount.Text, out double discount) || discount < 0 || discount >= 100)
            {
                MessageBox.Show("Скидка должна быть числом не меньше 0 и не больше 100", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (!string.IsNullOrEmpty(_selectedNewFilePath))
            {
                try
                {
                    if (!(ImgPreview.Source is BitmapImage previewBitmap)) return;

                    if (previewBitmap.PixelWidth > 300 || previewBitmap.PixelHeight > 200)
                    {
                        MessageBox.Show("Размер изображения превышает лимит 300x200 пикселей.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                    if (!Directory.Exists(_imagesFolder)) Directory.CreateDirectory(_imagesFolder);

                    string fileName = Path.GetFileName(_selectedNewFilePath);
                    string destinationPath = Path.Combine(_imagesFolder, fileName);

                    if (!string.IsNullOrWhiteSpace(_currentSavedFilePath) && !string.Equals(Path.GetFileName(_currentSavedFilePath), "picture.png", StringComparison.OrdinalIgnoreCase))
                    {
                        string oldImagePath = Path.Combine(_imagesFolder, Path.GetFileName(_currentSavedFilePath));
                        if (File.Exists(oldImagePath) && !string.Equals(Path.GetFullPath(destinationPath), Path.GetFullPath(oldImagePath), StringComparison.OrdinalIgnoreCase))
                            File.Delete(oldImagePath);
                    }

                    var encoder = new JpegBitmapEncoder();
                    encoder.Frames.Add(BitmapFrame.Create(previewBitmap));
                    using (var stream = new FileStream(destinationPath, FileMode.Create, FileAccess.Write, FileShare.None))
                    {
                        encoder.Save(stream);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при сохранении изображения: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
            }

            _currentProduct.Artikul = txtArtikul.Text.Trim();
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

            if (Core.Context.Products.Find(_currentProduct.Artikul) == null)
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
            OpenFileDialog openFileDialog = new OpenFileDialog()
            {
                Title = "Выберите изображение",
                Filter = "Изображения (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png"
            };
            if (openFileDialog.ShowDialog() == true)
            {
                BitmapImage tempBitmap = new BitmapImage();
                tempBitmap.BeginInit();
                tempBitmap.UriSource = new Uri(openFileDialog.FileName);
                tempBitmap.CacheOption = BitmapCacheOption.OnLoad;
                tempBitmap.EndInit();

                if (tempBitmap.PixelWidth > 300 || tempBitmap.PixelHeight > 200)
                {
                    MessageBox.Show("Размер изображения превышает допустимый лимит 300x200 пикселей.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                _selectedNewFilePath = openFileDialog.FileName;
                txtImage.Text = Path.GetFileName(_selectedNewFilePath);
                DisplayImage(_selectedNewFilePath);
            }
        }

        /// <summary>
        /// Загружает изображение по указанному пути и отображает его в элементе предпросмотра.
        /// </summary>
        private void DisplayImage(string FileName)
        {
            if (string.IsNullOrWhiteSpace(FileName) || !File.Exists(FileName))
            {
                ImgPreview.Source = null;
                return;
            }
            BitmapImage bitmap = new BitmapImage();
            bitmap.BeginInit();
            bitmap.UriSource = new Uri(FileName);
            bitmap.CacheOption = BitmapCacheOption.OnLoad;
            bitmap.EndInit();
            ImgPreview.Source = bitmap;
        }
    }
}