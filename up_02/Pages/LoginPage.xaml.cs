using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace up_02.Pages
{
    /// <summary>
    /// Логика взаимодействия для страницы авторизации.
    /// </summary>
    public partial class LoginPage : Page
    {
        public LoginPage()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Обработчик нажатия на кнопку "Войти".
        /// Проверяет логин и пароль в базе данных.
        /// </summary>
        private void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string password = txtPassword.Password.Trim();

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Введите логин и пароль!", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var user = Core.Context.Users.FirstOrDefault(u => u.Login == login && u.Password == password);

            if (user != null)
            {
                Core.CurrentUser = user;
                MessageBox.Show($"Добро пожаловать, {user.FIO}!");

                NavigationService.Navigate(new GatalogPage());
            }
            else
            {
                MessageBox.Show("Неверный логин или пароль!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Обработчик нажатия на кнопку "Войти как гость".
        /// Очищает данные текущего пользователя и открывает каталог.
        /// </summary>
        private void btnGuest_Click(object sender, RoutedEventArgs e)
        {
            Core.CurrentUser = null;
            NavigationService.Navigate(new GatalogPage());
        }
    }
}