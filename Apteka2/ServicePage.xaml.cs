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

namespace Apteka2
{
    /// <summary>
    /// Логика взаимодействия для ServicePage.xaml
    /// </summary>
    public partial class ServicePage : Page
    {
        public class LekarstvoWithReceptInfo
        {
            public Лекарства Lekarstvo { get; set; }
            public bool HasRecept { get; set; }

            public string Nazvanie => Lekarstvo.Nazvanie;
            public string Tip => Lekarstvo.Tip;
            public string Vid => Lekarstvo.Vid;
            public decimal Cena => Lekarstvo.Cena;
            public string Img => Lekarstvo.Img;

            // Свойство для отображения информации о рецепте
            public string ReceptInfo => HasRecept ? "С рецептом" : "Без рецепта";
        }

        public ServicePage()
        {
            InitializeComponent();
            LoadLekarstvaWithReceptInfo();
            ComboType.SelectedIndex = 0;
            ComboTime.SelectedIndex = 0;
        }

        private void LoadLekarstvaWithReceptInfo()
        {
            var context = PharmacyEntities.Getcontext();

            // Получаем все лекарства
            var allLekarstva = context.Лекарства.ToList();

            // Получаем все продажи лекарств (где есть информация о рецептах)
            var allProdazhi = context.Продажи_лекарств.ToList();
            var allRecepty = context.Рецепт.ToList();

            // Создаем список для отображения
            var lekarstvaWithInfo = new List<LekarstvoWithReceptInfo>();

            foreach (var lekarstvo in allLekarstva)
            {
                // Проверяем, есть ли продажи этого лекарства с рецептами
                var prodazhiForLekarstvo = allProdazhi.Where(p => p.Kod_Lecarstva == lekarstvo.Kod_Lekarstva).ToList();
                var hasRecept = false;

                foreach (var prodazha in prodazhiForLekarstvo)
                {
                    // Проверяем, есть ли рецепт для этой продажи
                    var recept = allRecepty.FirstOrDefault(r => r.Kod_Recepta == prodazha.Kod_Recepta);
                    if (recept != null)
                    {
                        hasRecept = true;
                        break;
                    }
                }

                lekarstvaWithInfo.Add(new LekarstvoWithReceptInfo
                {
                    Lekarstvo = lekarstvo,
                    HasRecept = hasRecept
                });
            }

            ServiceListView.ItemsSource = lekarstvaWithInfo;
            UpdateRecordCount(lekarstvaWithInfo);
        }

        private void UpdateServices()
        {
            var context = PharmacyEntities.Getcontext();

            // Получаем все данные
            var allLekarstva = context.Лекарства.ToList();
            var allProdazhi = context.Продажи_лекарств.ToList();
            var allRecepty = context.Рецепт.ToList();

            // Создаем список для отображения
            var currentServices = new List<LekarstvoWithReceptInfo>();

            foreach (var lekarstvo in allLekarstva)
            {
                // Проверяем, есть ли продажи этого лекарства с рецептами
                var prodazhiForLekarstvo = allProdazhi.Where(p => p.Kod_Lecarstva == lekarstvo.Kod_Lekarstva).ToList();
                var hasRecept = false;

                foreach (var prodazha in prodazhiForLekarstvo)
                {
                    var recept = allRecepty.FirstOrDefault(r => r.Kod_Recepta == prodazha.Kod_Recepta);
                    if (recept != null)
                    {
                        hasRecept = true;
                        break;
                    }
                }

                currentServices.Add(new LekarstvoWithReceptInfo
                {
                    Lekarstvo = lekarstvo,
                    HasRecept = hasRecept
                });
            }

            // прописываем фильтрацию по условию задания
            if (ComboType.SelectedIndex == 0)
            {
                currentServices = currentServices.ToList();
            }

            if (ComboType.SelectedIndex == 1)
            {
                currentServices = currentServices.Where(p => p.Tip == "Готовое").ToList();
            }

            if (ComboType.SelectedIndex == 2)
            {
                currentServices = currentServices.Where(p => p.Tip == "Изготовляемое").ToList();
            }

            if (ComboTime.SelectedIndex == 0)
            {
                // "Все" - показываем все лекарства
                currentServices = currentServices.ToList();
            }

            if (ComboTime.SelectedIndex == 1)
            {
                // "Таблетки" - фильтруем только таблетки
                currentServices = currentServices.Where(p => p.Vid == "Таблетки").ToList();
            }

            if (ComboTime.SelectedIndex == 2)
            {
                // "Капсулы" - фильтруем только капсулы
                currentServices = currentServices.Where(p => p.Vid == "Капсулы").ToList();
            }

            if (ComboTime.SelectedIndex == 3)
            {
                // "Мазь" - фильтруем только мази
                currentServices = currentServices.Where(p => p.Vid == "Мазь").ToList();
            }

            if (ComboTime.SelectedIndex == 4)
            {
                // "Раствор" - фильтруем только растворы
                currentServices = currentServices.Where(p => p.Vid == "Раствор").ToList();
            }

            if (ComboTime.SelectedIndex == 5)
            {
                // "Сироп" - фильтруем только сиропы
                currentServices = currentServices.Where(p => p.Vid == "Сироп").ToList();
            }

            if (ComboTime.SelectedIndex == 6)
            {
                // "Капли" - фильтруем только капли
                currentServices = currentServices.Where(p => p.Vid == "Капли").ToList();
            }

            if (ComboTime.SelectedIndex == 7)
            {
                // "Гель" - фильтруем только гели
                currentServices = currentServices.Where(p => p.Vid == "Гель").ToList();
            }

            if (ComboTime.SelectedIndex == 8)
            {
                // "Настойка" - фильтруем только настойки
                currentServices = currentServices.Where(p => p.Vid == "Настойка").ToList();
            }
            if (ComboRecept.SelectedIndex == 1) // С рецептом
            {
                currentServices = currentServices.Where(p => p.HasRecept == true).ToList();
            }
            else if (ComboRecept.SelectedIndex == 2) // Без рецепта
            {
                currentServices = currentServices.Where(p => p.HasRecept == false).ToList();
            }

            currentServices = currentServices.Where(p => p.Nazvanie.ToLower().Contains(TBoxSearch.Text.ToLower())).ToList();
            ServiceListView.ItemsSource = currentServices;

            // Обновляем счетчик записей
            UpdateRecordCount(currentServices);
        }

        private void UpdateRecordCount(List<LekarstvoWithReceptInfo> services)
        {
            TBallRecords.Text = $"Записей: {services.Count}";
        }

        private void TBoxSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            UpdateServices();
        }

        private void ComboType_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateServices();
        }

        private void ComboTime_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateServices();
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            Manager.MainFrame.Navigate(new AddEditPage(null));
        }

        private void Page_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if (Visibility == Visibility.Visible)
            {
                PharmacyEntities.Getcontext().ChangeTracker.Entries().ToList().ForEach(p => p.Reload());
                LoadLekarstvaWithReceptInfo(); // Используем правильный метод загрузки
            }
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            var lekarstvoWithInfo = (sender as Button).DataContext as LekarstvoWithReceptInfo;
            if (lekarstvoWithInfo != null)
            {
                Manager.MainFrame.Navigate(new AddEditPage(lekarstvoWithInfo.Lekarstvo));
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            var lekarstvoWithInfo = (sender as Button).DataContext as LekarstvoWithReceptInfo;
            if (lekarstvoWithInfo == null) return;

            var currentService = lekarstvoWithInfo.Lekarstvo;

            // Проверка на возможность удаления
            var currentSales = PharmacyEntities.Getcontext().Продажи_лекарств.ToList();
            currentSales = currentSales.Where(p => p.Kod_Lecarstva == currentService.Kod_Lekarstva).ToList();

            if (currentSales.Count != 0) // если есть продажи этого лекарства
            {
                MessageBox.Show("Невозможно выполнить удаление, так как существуют продажи этого лекарства");
            }
            else
            {
                if (MessageBox.Show("Вы точно хотите выполнить удаление?", "Внимание!",
                    MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    try
                    {
                        PharmacyEntities.Getcontext().Лекарства.Remove(currentService);
                        PharmacyEntities.Getcontext().SaveChanges();

                        MessageBox.Show("Лекарство успешно удалено!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                        LoadLekarstvaWithReceptInfo();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при удалении: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }

        private void ComboRecept_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateServices();
        }
    }
}