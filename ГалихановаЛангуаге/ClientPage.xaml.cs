using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace ГалихановаЛангуаге
{
    /// <summary>
    /// Логика взаимодействия для ClientPage.xaml
    /// </summary>
    public partial class ClientPage : Page
    {
        int currentPage = 0;
        int pageSize = 10;

        

        List<Client> clients = new List<Client>();
        public ClientPage()
        {
            InitializeComponent();

            ListSizeCB.SelectedIndex = 0;
            SortCB.SelectedIndex = 0;
            GenderCB.SelectedIndex = 0;

            var currentClient = GalihanovaSchoolEntities.GetContext().Client.ToList();
            ClientListView.ItemsSource = currentClient;
            UpdateClient();

            this.Loaded += ClientPage_Loaded;
        }

        private void ClientPage_Loaded(object sender, RoutedEventArgs e)
        {
            UpdateClient();
        }

        public void UpdateClient()
        {
            var currentClient = GalihanovaSchoolEntities.GetContext().Client.ToList();

            //Фильтрация
            switch(SortCB.SelectedIndex)
            {
                case 1: currentClient = currentClient.OrderBy(c => c.LastName).ToList(); break; //фамилии(в алфавитном порядке), 
                case 2: currentClient = currentClient.OrderByDescending(c => c.LastVisitDate).ToList(); break; //дате последнего посещения(от новых к старым),  
                case 3: currentClient = currentClient.OrderByDescending(c => c.VisitCount).ToList(); break; //количеству посещений(от большего к меньшему).  
            }
             
            switch(GenderCB.SelectedIndex)
            {
                case 1: currentClient = currentClient.Where(c => c.GenderCode == "ж").ToList();break;
                case 2: currentClient = currentClient.Where(c => c.GenderCode == "м").ToList(); break;
            }


            // Поиск
            string searchText = SearchTB.Text.ToLower();
            string cleanSearchText = new string(searchText.Where(c => char.IsDigit(c)).ToArray()); //Удаляем все кроме цифр

            if (cleanSearchText.StartsWith("8")) cleanSearchText = "7" + cleanSearchText.Substring(1);

            currentClient = currentClient.Where(c =>
                    (c.FirstName.ToLower().Contains(searchText)) ||
                    (c.LastName.ToLower().Contains(searchText)) ||
                    (c.Patronymic.ToLower().Contains(searchText)) ||
                    (c.Email.ToLower().Contains(searchText)) ||
                    (!string.IsNullOrEmpty(cleanSearchText) && new string(c.Phone.Where(p => char.IsDigit(p)).ToArray()).Contains(cleanSearchText)))
            .ToList();


            ClientListView.ItemsSource = currentClient;
            clients = currentClient;

            PageListBox.SelectedIndex = 0;
            currentPage = 0;
            ShowPage();
        }

        private void ShowPage()
        {
            var page = clients.Skip(currentPage * pageSize).Take(pageSize).ToList();

            ClientListView.ItemsSource = null;
            ClientListView.ItemsSource = page;


            PageListBox.Items.Clear();
            int totalPages = (clients.Count + pageSize - 1) / pageSize;

            if (totalPages == 0) totalPages = 1;

            for (int i = 1; i <= totalPages; i++)
            {
                PageListBox.Items.Add(i);
            }
            PageListBox.SelectedIndex = currentPage;

            int totalInPage = currentPage * pageSize + pageSize;
            if (totalInPage > clients.Count) totalInPage = clients.Count;

            ResultPageTB.Text = totalInPage.ToString() + " из " + clients.Count.ToString();
        }

        private void LeftButton_Click(object sender, RoutedEventArgs e)
        {
            if (currentPage > 0)
            {
                currentPage--;
                ShowPage();
            }
        }

        private void RightButton_Click(object sender, RoutedEventArgs e)
        {
            int totalPages = (clients.Count + pageSize - 1) / pageSize;
            if (currentPage < totalPages - 1)
            {
                currentPage++;
                ShowPage();
            }
        }

        private void PageListBox_MouseUp(object sender, MouseButtonEventArgs e)
        {
            if (PageListBox.SelectedItem != null)
            {
                currentPage = (int)PageListBox.SelectedIndex;
                ShowPage();
            }
        }

        private void ListSizeCB_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ListSizeCB.SelectedIndex == 0) pageSize = 10;
            if (ListSizeCB.SelectedIndex == 1) pageSize = 50;
            if (ListSizeCB.SelectedIndex == 2) pageSize = 200;
            if (ListSizeCB.SelectedIndex == 3)
            {
                if (clients.Count == 0) pageSize = 10;
                else
                {
                    pageSize = clients.Count;
                }
            }
            currentPage = 0;
            ShowPage();
        }

        private void DeleteBtn_Click(object sender, RoutedEventArgs e)
        {

            var currentClient = (sender as Button).DataContext as Client;
            var currentClientServices = GalihanovaSchoolEntities.GetContext().ClientService.ToList();
            currentClientServices = currentClientServices.Where(p => p.ClientID == currentClient.ID).ToList();
            if (currentClientServices.Count != 0)
            {
                // Если есть записи - показываем сообщение об ошибке
                MessageBox.Show("Невозможно удалить, так как есть информация о посещениях");
            }
            else
            {
                // Подтверждение удаления
                MessageBoxResult result = MessageBox.Show($"Вы действительно хотите удалить клиента ?", "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        
                        GalihanovaSchoolEntities.GetContext().Client.Remove(currentClient);
                        GalihanovaSchoolEntities.GetContext().SaveChanges();

                        ClientListView.ItemsSource = GalihanovaSchoolEntities.GetContext().Service.ToList();
                        UpdateClient();

                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message.ToString());
                    }
                }
            }
            
        }

        private void GenderCB_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateClient();
        }

        private void SortCB_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateClient();
        }

        private void SearchTB_TextChanged(object sender, TextChangedEventArgs e)
        {
            UpdateClient();
        }

        private void AddClientBtn_Click(object sender, RoutedEventArgs e)
        {
            EditPage editClient = new EditPage(null);
            Manager.MainFrame.Navigate(editClient);
        }

        private void EditBtn_Click(object sender, RoutedEventArgs e)
        {
            Client selectedClient = (sender as Button).DataContext as Client;

            if (selectedClient != null)
            {
                Manager.MainFrame.Navigate(new EditPage(selectedClient));
            }
        }

    }
}
