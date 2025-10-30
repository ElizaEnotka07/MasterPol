using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace мастер_пол
{
    public partial class Calc : Page
    {
        public Calc()
        {
            InitializeComponent();
            LoadDataFromDatabase();
            FillTestData();
        }

        private void LoadDataFromDatabase()
        {
            try
            {
                var context = MasterPolEntities.GetContext();

                // Загружаем типы продуктов из type_of_products
                var productTypes = context.type_of_products.ToList();
                Console.WriteLine($"Загружено типов продуктов: {productTypes.Count}");

                cmbProductTypeId.ItemsSource = productTypes;
                cmbProductTypeId.DisplayMemberPath = "type_name";
                cmbProductTypeId.SelectedValuePath = "ID";

                // Загружаем типы материалов из type_of_material
                var materialTypes = context.type_of_material.ToList();
                Console.WriteLine($"Загружено типов материалов: {materialTypes.Count}");

                cmbMaterialTypeId.ItemsSource = materialTypes;
                cmbMaterialTypeId.DisplayMemberPath = "type_material";
                cmbMaterialTypeId.SelectedValuePath = "ID";

                // Автоматически выбираем первые элементы
                if (productTypes.Count > 0)
                {
                    cmbProductTypeId.SelectedIndex = 0;
                    Console.WriteLine($"Выбран тип продукта: {cmbProductTypeId.SelectedValue}");
                }
                else
                {
                    MessageBox.Show("В базе данных нет типов продуктов!", "Внимание",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                }

                if (materialTypes.Count > 0)
                {
                    cmbMaterialTypeId.SelectedIndex = 0;
                    Console.WriteLine($"Выбран тип материала: {cmbMaterialTypeId.SelectedValue}");
                }
                else
                {
                    MessageBox.Show("В базе данных нет типов материалов!", "Внимание",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке данных из БД: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void FillTestData()
        {
            txtQuantity.Text = "100";
            txtParam1.Text = "1.5";
            txtParam2.Text = "2.0";
        }

        private void btnCalculate_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Проверяем, что выпадающие списки имеют выбранные значения
                if (cmbProductTypeId.SelectedValue == null || cmbMaterialTypeId.SelectedValue == null)
                {
                    MessageBox.Show("Пожалуйста, выберите тип продукта и тип материала!", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                var selectedProductType = cmbProductTypeId.SelectedItem as type_of_products;
                var selectedMaterialType = cmbMaterialTypeId.SelectedItem as type_of_material;

                // Получаем коэффициенты из выбранных элементов с правильным преобразованием типов
                double productCoefficient = (double)selectedProductType.product_type_coefficient;
                double defectPercentage = (double)(selectedMaterialType?.material_defect_percentage ?? 0.0m);

                int productTypeId = (int)cmbProductTypeId.SelectedValue;
                int materialTypeId = (int)cmbMaterialTypeId.SelectedValue;
                int quantity = int.Parse(txtQuantity.Text);
                double param1 = double.Parse(txtParam1.Text);
                double param2 = double.Parse(txtParam2.Text);

                // Обновляем отображение коэффициентов
                txtProductCoefficient.Text = productCoefficient.ToString("F2");
                txtDefectPercentage.Text = defectPercentage.ToString("F2");

                // Показываем подробности расчета
                string calculationDetails = GetCalculationDetails(
                    param1, param2, productCoefficient, quantity, defectPercentage);

                int result = MaterialCalculator.CalculateMaterial(
                    productTypeId, materialTypeId, quantity, param1, param2,
                    productCoefficient, defectPercentage);

                if (result == -1)
                {
                    txtResult.Text = "Ошибка в расчетах! Проверьте входные данные.";
                    txtResult.Foreground = Brushes.Red;
                }
                else
                {
                    string productInfo = selectedProductType?.type_products ?? "Неизвестно";
                    string materialInfo = selectedMaterialType?.type_material ?? "Неизвестно";

                    txtResult.Text = $"Необходимо материала: {result} ед.\n" +
                                   $"Тип продукта: {productInfo} (коэф.: {productCoefficient:F2})\n" +
                                   $"Тип материала: {materialInfo} (брак: {defectPercentage:F2}%)\n\n{calculationDetails}";
                    txtResult.Foreground = Brushes.Green;
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("Пожалуйста, введите корректные числовые значения!", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Произошла ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private string GetCalculationDetails(double param1, double param2, double productCoefficient,
                                           int quantity, double defectPercentage)
        {
            double materialPerUnit = param1 * param2 * productCoefficient;
            double totalWithoutDefect = materialPerUnit * quantity;
            double totalWithDefect = totalWithoutDefect * (1 + defectPercentage / 100);

            return $"Детали расчета:\n" +
                   $"Материал на единицу: {param1} × {param2} × {productCoefficient:F2} = {materialPerUnit:F2}\n" +
                   $"Общий без брака: {materialPerUnit:F2} × {quantity} = {totalWithoutDefect:F2}\n" +
                   $"С учетом брака ({defectPercentage:F2}%): {totalWithoutDefect:F2} × {1 + defectPercentage / 100:F2} = {totalWithDefect:F2}\n" +
                   $"Округление: {Math.Ceiling(totalWithDefect)} ед.";
        }

        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            Manager.MainFrame.GoBack();
        }

        // Обработчик изменения выбора типа продукции
        private void cmbProductTypeId_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cmbProductTypeId.SelectedItem is type_of_products selectedProduct)
            {
                // Автоматически подставляем коэффициент продукта
                double coefficient = (double)selectedProduct.product_type_coefficient;
                txtProductCoefficient.Text = coefficient.ToString("F2");
            }
        }

        // Обработчик изменения выбора типа материала
        private void cmbMaterialTypeId_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cmbMaterialTypeId.SelectedItem is type_of_material selectedMaterial)
            {
                // Автоматически подставляем процент брака
                if (selectedMaterial.material_defect_percentage.HasValue)
                {
                    double defectPercent = (double)selectedMaterial.material_defect_percentage.Value;
                    txtDefectPercentage.Text = defectPercent.ToString("F2");
                }
                else
                {
                    txtDefectPercentage.Text = "0,00";
                }
            }
        }
    }
}