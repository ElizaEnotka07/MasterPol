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
    public class PartnerWithDiscount
    {
        public string type_partner { get; set; }
        public string partner_name { get; set; }
        public string director { get; set; }
        public string phone { get; set; }
        public string rating { get; set; }
        public string discount { get; set; }
        public Brush FonStyle { get; set; } = Brushes.Transparent;
        // Для связи с оригинальным партнером при редактировании/удалении
        public int partner_id { get; set; }
    }

    public static class MaterialCalculator
    {
        public static int CalculateMaterial(int productTypeId, int materialTypeId, int quantity,
                                            double param1, double param2, double productCoefficient,
                                            double defectPercentage)
        {
            // Проверка на корректность входных данных
            if (productTypeId <= 0 || materialTypeId <= 0 || quantity <= 0 || param1 <= 0 || param2 <= 0)
            {
                return -1;
            }

            try
            {
                // Расчет необходимого количества материала без учета брака
                double materialNeededPerUnit = param1 * param2 * productCoefficient;
                double totalMaterialNeeded = materialNeededPerUnit * quantity;

                // Увеличение с учетом процента брака
                totalMaterialNeeded *= (1 + defectPercentage / 100);

                // Округление до целого количества
                return (int)Math.Ceiling(totalMaterialNeeded);
            }
            catch
            {
                return -1; // Ошибка при расчете, возвращаем -1
            }
        }
    }

    /// <summary>
    /// Логика взаимодействия для productPage.xaml
    /// </summary>
    public partial class productPage : Page
    {
        public productPage()
        {
            InitializeComponent();
            LoadPartners();
        }

        private void LoadPartners()
        {
            try
            {
                var context = MasterPolEntities.GetContext();

                // Сначала получаем базовые данные партнеров
                var partnersData = context.partners
                    .Select(partner => new
                    {
                        partner.ID,
                        partner.type_partner,
                        partner.partner_name,
                        partner.director,
                        partner.phone,
                        partner.rating
                    }).ToList();

                // Затем для каждого партнера вычисляем общее количество продукции и скидку
                var partnersWithDiscount = new List<PartnerWithDiscount>();

                foreach (var partner in partnersData)
                {
                    // Получаем общее количество продукции для партнера
                    var totalQuantity = context.production
                        .Where(p => p.ID == partner.ID)
                        .Sum(p => (int?)p.product_quantity) ?? 0;

                    partnersWithDiscount.Add(new PartnerWithDiscount
                    {
                        partner_id = partner.ID,
                        type_partner = partner.type_partner,
                        partner_name = partner.partner_name,
                        director = partner.director,
                        phone = partner.phone,
                        rating = $"Рейтинг: {partner.rating}",
                        discount = CalculateDiscount(totalQuantity)
                    });
                }

                ServiceListView.ItemsSource = partnersWithDiscount;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке партнеров: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private string CalculateDiscount(int totalQuantity)
        {
            if (totalQuantity >= 300000)
                return "15";
            else if (totalQuantity >= 50000)
                return "10";
            else if (totalQuantity >= 10000)
                return "5";
            else
                return "0";
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var selectedPartnerData = button?.DataContext as PartnerWithDiscount;

            if (selectedPartnerData != null)
            {
                var context = MasterPolEntities.GetContext();
                var originalPartner = context.partners.Find(selectedPartnerData.partner_id);

                if (originalPartner != null)
                {
                    Manager.MainFrame.Navigate(new AddEditPage(originalPartner));
                }
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var selectedPartnerData = button?.DataContext as PartnerWithDiscount;

            if (selectedPartnerData != null)
            {
                var context = MasterPolEntities.GetContext();
                var originalPartner = context.partners.Find(selectedPartnerData.partner_id);

                if (originalPartner != null)
                {
                    var result = MessageBox.Show($"Вы уверены, что хотите удалить партнера '{originalPartner.partner_name}'?",
                                               "Подтверждение удаления",
                                               MessageBoxButton.YesNo,
                                               MessageBoxImage.Question);

                    if (result == MessageBoxResult.Yes)
                    {
                        try
                        {
                            context.partners.Remove(originalPartner);
                            context.SaveChanges();
                            MessageBox.Show("Партнер успешно удален", "Успех",
                                          MessageBoxButton.OK, MessageBoxImage.Information);
                            LoadPartners(); // Обновляем список после удаления
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"Ошибка при удалении партнера: {ex.Message}", "Ошибка",
                                          MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                    }
                }
            }
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            Manager.MainFrame.Navigate(new AddEditPage(null));
        }

        private void CalcButton_Click(object sender, RoutedEventArgs e)
        {
            Manager.MainFrame.Navigate(new Calc());
        }
    }
}