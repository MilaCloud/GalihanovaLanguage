using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace ГалихановаЛангуаге
{
    /// <summary>
    /// Логика взаимодействия для EditPage.xaml
    /// </summary>
    public partial class EditPage : Page
    {
        private Client currentClient;
        public EditPage(Client client)
        {
            InitializeComponent();
            if (client == null)
            {
                currentClient = new Client();
                DataContext = currentClient;
                IDPanel.Visibility = Visibility.Hidden;
            }
            else
            {
                currentClient = client;
                DataContext = currentClient;

                if (currentClient.GenderCode == "ж")
                {
                    FemRB.IsChecked = true;
                }
                else if (currentClient.GenderCode == "м")
                {
                    MaleRB.IsChecked = true;
                }
            }
        }


        private void ChacgePictureBtn_Click(object sender, RoutedEventArgs e)
        {
            if (currentClient.ID == 0)
            {
                MessageBox.Show("Сохраните клиента перед добавлением фотографии");
                return;
            }

            OpenFileDialog myOpenFileDialog = new OpenFileDialog();
            myOpenFileDialog.Filter = "Изображения|*.jpg;*.jpeg;*.png;*.bmp;*.gif";

            if (myOpenFileDialog.ShowDialog() == true)
            {
                string fullPath = myOpenFileDialog.FileName;
                string extension = System.IO.Path.GetExtension(fullPath); // Сохраняем расширение
                string fileName = System.IO.Path.GetFileNameWithoutExtension(fullPath) + "_" + currentClient.ID + extension;

                // Путь к папке Клиенты в корне проекта
                string projectPath = System.IO.Path.GetFullPath(System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\.."));
                string clientFolder = System.IO.Path.Combine(projectPath, "imgs", "Клиенты");

                // Путь куда сохранить фото
                string destPath = System.IO.Path.Combine(clientFolder, fileName);

                // Копируем файл
                System.IO.File.Copy(fullPath, destPath, true);

                // Сохраняем в базу путь с папкой
                currentClient.PhotoPath = $"Клиенты\\{fileName}";

                // Отображаем фото
                ClientPhoto.Source = new BitmapImage(new Uri(destPath));
            }
        }

        private void SaveBtn_Click(object sender, RoutedEventArgs e)
        {
            if (currentClient == null) return;
            
            StringBuilder errors = new StringBuilder();

            if (!BirthdayDP.SelectedDate.HasValue) errors.AppendLine("Укажите дату рождения");

            if (string.IsNullOrWhiteSpace(currentClient.LastName)) errors.AppendLine("Укажите фамилию клиента");
            else
            {
                if(currentClient.LastName.Length > 50)
                    errors.AppendLine("Фамилия не может быть длиннее 50 символов");
                if (!IsValidName(currentClient.LastName))
                    errors.AppendLine("Фамилия может содержать только буквы, пробел и дефис");
            }
            if (string.IsNullOrWhiteSpace(currentClient.FirstName)) errors.AppendLine("Укажите имя клиента");
            else
            {
                if (currentClient.FirstName.Length > 50)
                    errors.AppendLine("Имя не может быть длиннее 50 символов");
                if (!IsValidName(currentClient.FirstName))
                    errors.AppendLine("Имя может содержать только буквы, пробел и дефис");
            }
            if (string.IsNullOrWhiteSpace(currentClient.Patronymic)) errors.AppendLine("Укажите отчество клиента");
            else
            {
                if (currentClient.Patronymic.Length > 50)
                    errors.AppendLine("Отчество не может быть длиннее 50 символов");
                if (!IsValidName(currentClient.Patronymic))
                    errors.AppendLine("Отчество может содержать только буквы, пробел и дефис");
            }

            if (FemRB.IsChecked != true &&  MaleRB.IsChecked != true) errors.AppendLine("Укажите пол агента");

            // Проверка телефона
            if (string.IsNullOrWhiteSpace(currentClient.Phone)) errors.AppendLine("Укажите телефон клиента");
            else
            {
                if (!(currentClient.Phone.Length == 11 || currentClient.Phone.Length == 10)) errors.AppendLine("Телефон клиента не достаточной длины");

                String s = currentClient.Phone;
                for (int i = 0;  i < s.Length; i++)
                {
                    if (!char.IsDigit(s[i]) && s[i] != '+' && s[i] != '-' && s[i] != '(' && s[i] != ')' && s[i] != ' ')
                    {
                        errors.AppendLine("Укажите корректный телефон");
                        break;
                    }
                }
            }

            if (string.IsNullOrWhiteSpace(currentClient.Email)) errors.AppendLine("Укажите почту агента");
            else
            {
                //regex pat (R"([a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}");
                string pattern = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}";
                //string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
                if (!Regex.IsMatch(currentClient.Email,pattern)) errors.AppendLine("Укажите корректную почту агента");
            }

            // Если есть ошибки, показываем их
            if (errors.Length > 0)
            {
                MessageBox.Show(errors.ToString());
                return;
            }
            try
            {
                if (currentClient.ID == 0)
                    GalihanovaSchoolEntities.GetContext().Client.Add(currentClient);

                GalihanovaSchoolEntities.GetContext().SaveChanges();
                MessageBox.Show("Информация сохранена", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                if (Manager.MainFrame.Content is ClientPage clientPage)
                {
                    clientPage.UpdateClient();
                }
                Manager.MainFrame.GoBack();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString());
            }
        }

        private bool IsValidName(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return false;

            foreach (char c in name)
            {
                if (!char.IsLetter(c) && c != ' ' && c != '-')
                    return false;
            }
            return true;
        }

        private void FemRB_Checked(object sender, RoutedEventArgs e)
        {
            if (currentClient != null)
                currentClient.GenderCode = "ж";
        }

        private void MaleRB_Checked(object sender, RoutedEventArgs e)
        {
            if (currentClient != null)
                currentClient.GenderCode = "м";
        }
    }
}
