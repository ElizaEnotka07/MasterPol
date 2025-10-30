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

namespace мастер_пол
{
    /// <summary>
    /// Логика взаимодействия для AddEditPage.xaml
    /// </summary>
    public partial class AddEditPage : Page
    {
        private partners _currentPartner = new partners();

        public AddEditPage(partners selectedPartner)
        {
            InitializeComponent();

            if (selectedPartner != null)
            {
                _currentPartner = selectedPartner;
                Title = "Редактирование партнера";
            }
            else
            {
                Title = "Добавление партнера";
            }

            DataContext = _currentPartner;
            LoadComboBoxData();
        }

        private void LoadComboBoxData()
        {
            // Загрузка данных для выпадающих списков, если они есть
            ComboTypePartner.ItemsSource = MasterPolEntities.GetContext().partners
                .Select(p => p.type_partner)
                .Distinct()
                .ToList();
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            StringBuilder errors = new StringBuilder();

            if (string.IsNullOrWhiteSpace(_currentPartner.partner_name))
                errors.AppendLine("Укажите название партнера");
            if (string.IsNullOrWhiteSpace(_currentPartner.type_partner))
                errors.AppendLine("Укажите тип партнера");
            if (string.IsNullOrWhiteSpace(_currentPartner.director))
                errors.AppendLine("Укажите директора");
            if (string.IsNullOrWhiteSpace(_currentPartner.phone))
                errors.AppendLine("Укажите телефон");

            if (errors.Length > 0)
            {
                MessageBox.Show(errors.ToString(), "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            try
            {
                var context = MasterPolEntities.GetContext();

                if (_currentPartner.ID == 0) // Новый партнер
                {
                    context.partners.Add(_currentPartner);
                }
                else // Редактирование существующего
                {
                    var existingPartner = context.partners.Find(_currentPartner.ID);
                    if (existingPartner != null)
                    {
                        context.Entry(existingPartner).CurrentValues.SetValues(_currentPartner);
                    }
                }

                context.SaveChanges();
                MessageBox.Show("Данные успешно сохранены", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);

                Manager.MainFrame.GoBack();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            Manager.MainFrame.GoBack();
        }
    }
}
