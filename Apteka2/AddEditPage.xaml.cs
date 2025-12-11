using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using Microsoft.Win32;

namespace Apteka2
{
    public partial class AddEditPage : Page
    {
        private Лекарства _currentMedicine = new Лекарства();
        private bool _requiresPrescription = false; // По умолчанию без рецепта

        public AddEditPage(Лекарства selectedMedicine = null)
        {
            InitializeComponent();

            if (selectedMedicine != null)
                _currentMedicine = selectedMedicine;

            DataContext = _currentMedicine;
            LoadMedicineData();
        }

        private void LoadMedicineData()
        {
            // Устанавливаем соответствующий RadioButton по типу лекарства
            if (_currentMedicine.Tip == "Готовое")
                MaleRB.IsChecked = true;
            else if (_currentMedicine.Tip == "Изготовляемое")
                FemaleRB.IsChecked = true;

            // Устанавливаем выбранный вид в ComboBox
            if (!string.IsNullOrWhiteSpace(_currentMedicine.Vid))
            {
                foreach (ComboBoxItem item in CmbVid.Items)
                {
                    if (item.Content.ToString() == _currentMedicine.Vid)
                    {
                        CmbVid.SelectedItem = item;
                        break;
                    }
                }
            }

            // Устанавливаем флажок рецепта (если нужно получить из данных)
            // В базе данных у Лекарства нет поля для рецепта, но мы можем 
            // проверять по связанным данным в будущем
            // Пока оставляем false
            ChkRecept.IsChecked = _requiresPrescription;
        }

        private bool IsValidName(string name)
        {
            string pattern = @"^[А-Яа-яЁёA-Za-z0-9\s\-\.\,]+$";
            return Regex.IsMatch(name, pattern);
        }

        private bool IsValidCategory(string category)
        {
            string pattern = @"^[А-Яа-яЁёA-Za-z\s\-]+$";
            return Regex.IsMatch(category, pattern);
        }

        private void tbPrice_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            // Разрешаем только цифры и одну запятую/точку
            bool isValid = Regex.IsMatch(e.Text, @"^[0-9.,]$");

            TextBox textBox = (TextBox)sender;
            string currentText = textBox.Text;

            // Проверяем, чтобы была только одна запятая или точка
            if ((e.Text == "," || e.Text == ".") && (currentText.Contains(",") || currentText.Contains(".")))
            {
                e.Handled = true;
                return;
            }

            e.Handled = !isValid;
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            StringBuilder errors = new StringBuilder();

            // Проверка названия лекарства
            if (string.IsNullOrWhiteSpace(_currentMedicine.Nazvanie))
                errors.AppendLine("Укажите название лекарства!");
            else
            {
                if (_currentMedicine.Nazvanie.Length > 100)
                    errors.AppendLine("В поле «Название» должно быть не более 100 символов!");
                if (!IsValidName(_currentMedicine.Nazvanie))
                    errors.AppendLine("В поле «Название» указаны некорректные данные!");
            }

            // Проверка типа лекарства
            if (MaleRB.IsChecked != true && FemaleRB.IsChecked != true)
            {
                errors.AppendLine("Укажите тип лекарства!");
            }
            else
            {
                _currentMedicine.Tip = MaleRB.IsChecked == true ? "Готовое" : "Изготовляемое";
            }

            // Проверка вида лекарства
            var selectedVidItem = CmbVid.SelectedItem as ComboBoxItem;
            if (selectedVidItem == null)
            {
                errors.AppendLine("Выберите вид лекарства!");
            }
            else
            {
                _currentMedicine.Vid = selectedVidItem.Content.ToString();
            }

            // Проверка рецепта
            _requiresPrescription = ChkRecept.IsChecked ?? false;

            // Проверка цены
            string priceText = tbPrice.Text?.Replace(".", ",") ?? "";
            if (string.IsNullOrWhiteSpace(priceText))
            {
                errors.AppendLine("Укажите цену лекарства!");
            }
            else
            {
                if (!decimal.TryParse(priceText, out decimal price))
                {
                    errors.AppendLine("Цена должна быть числом!");
                }
                else
                {
                    if (price <= 0)
                        errors.AppendLine("Цена должна быть больше 0!");
                    else if (price > 100000)
                        errors.AppendLine("Цена не может превышать 100 000!");
                    else
                        _currentMedicine.Cena = price;
                }
            }

            // Проверка уникальности названия (только для новых записей)
            if (_currentMedicine.Kod_Lekarstva == 0)
            {
                bool medicineExists = PharmacyEntities.Getcontext().Лекарства
                    .Any(m => m.Nazvanie.ToLower() == _currentMedicine.Nazvanie.ToLower());

                if (medicineExists)
                    errors.AppendLine("Лекарство с таким названием уже существует в базе!");
            }

            if (errors.Length > 0)
            {
                MessageBox.Show(errors.ToString(), "Ошибка валидации", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            // Сохранение данных
            if (_currentMedicine.Kod_Lekarstva == 0)
            {
                PharmacyEntities.Getcontext().Лекарства.Add(_currentMedicine);
            }

            try
            {
                PharmacyEntities.Getcontext().SaveChanges();

                // Если лекарство требует рецепта, создаем запись в таблице Рецепт
                if (_requiresPrescription)
                {
                    CreateOrUpdatePrescriptionRecord();
                }

                MessageBox.Show("Информация о лекарстве сохранена!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                Manager.MainFrame.GoBack();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CreateOrUpdatePrescriptionRecord()
        {
            try
            {
                var context = PharmacyEntities.Getcontext();

                // Ищем существующую запись рецепта для этого лекарства
                var existingRecord = context.Продажи_лекарств
                    .FirstOrDefault(p => p.Kod_Lekarstva == _currentMedicine.Kod_Lekarstva);

                if (existingRecord != null)
                {
                    // Если есть продажа, проверяем есть ли рецепт
                    var existingRecept = context.Рецепт
                        .FirstOrDefault(r => r.Kod_Recepta == existingRecord.Kod_Recepta);

                    if (existingRecept == null)
                    {
                        // Создаем новый рецепт
                        var newRecept = new Рецепт
                        {
                            Kod_Pokupatela = 1, // ID покупателя по умолчанию
                            Data_vydachi = DateTime.Now,
                            VIO_bolinogo = "Не указано",
                            VIO_Vracha = "Не указано",
                            Diagnoz_pacienta = "Не указан"
                        };

                        context.Рецепт.Add(newRecept);
                        context.SaveChanges();

                        // Обновляем ссылку на рецепт в продаже
                        existingRecord.Kod_Recepta = newRecept.Kod_Recepta;
                        context.SaveChanges();
                    }
                }
                else
                {
                    // Создаем новую продажу с рецептом
                    var newRecept = new Рецепт
                    {
                        Kod_Pokupatela = 1, // ID покупателя по умолчанию
                        Data_vydachi = DateTime.Now,
                        VIO_bolinogo = "Не указано",
                        VIO_Vracha = "Не указано",
                        Diagnoz_pacienta = "Не указан"
                    };

                    context.Рецепт.Add(newRecept);
                    context.SaveChanges();

                    var newProdazha = new Продажи_лекарств
                    {
                        Kod_Lekarstva = _currentMedicine.Kod_Lekarstva,
                        Kod_Recepta = newRecept.Kod_Recepta,
                        Kod_Prodavca = 1, // ID продавца по умолчанию
                        Kod_Pokupatelya = 1, // ID покупателя по умолчанию
                        Data = DateTime.Now,
                        Kolichestvo = 1 // Количество по умолчанию
                    };

                    context.Продажи_лекарств.Add(newProdazha);
                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                // Логируем ошибку, но не прерываем сохранение лекарства
                Console.WriteLine($"Ошибка при создании рецепта: {ex.Message}");
            }
        }

        private void PhotoChange_Click(object sender, RoutedEventArgs e)
        {
            string projectRootPath = Directory.GetParent(Directory.GetCurrentDirectory()).Parent.FullName;
            string medicinesFolderPath = Path.Combine(projectRootPath, "Img");

            // Создаем папку если не существует
            if (!Directory.Exists(medicinesFolderPath))
            {
                Directory.CreateDirectory(medicinesFolderPath);
            }

            OpenFileDialog myOpenFileDialog = new OpenFileDialog
            {
                Filter = "Image files (*.jpg; *.jpeg; *.png)|*.jpg;*.jpeg;*.png",
                Title = "Выберите изображение лекарства",
                InitialDirectory = medicinesFolderPath
            };

            if (myOpenFileDialog.ShowDialog() == true)
            {
                try
                {
                    string fileName = Path.GetFileName(myOpenFileDialog.FileName);
                    string destinationPath = Path.Combine(medicinesFolderPath, fileName);

                    // Копируем файл в папку проекта если он еще не там
                    if (!File.Exists(destinationPath))
                    {
                        File.Copy(myOpenFileDialog.FileName, destinationPath, true);
                    }

                    _currentMedicine.Img = $"img/{fileName}";

                    // Обновляем изображение в интерфейсе
                    var bitmap = new BitmapImage();
                    bitmap.BeginInit();
                    bitmap.UriSource = new Uri(destinationPath);
                    bitmap.EndInit();
                    PhotoClient.Source = bitmap;

                    MessageBox.Show("Изображение успешно загружено!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при загрузке изображения: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        // Обработчики для RadioButton
        private void MaleRB_Checked(object sender, RoutedEventArgs e)
        {
            if (_currentMedicine != null)
                _currentMedicine.Tip = "Готовое";
        }

        private void FemaleRB_Checked(object sender, RoutedEventArgs e)
        {
            if (_currentMedicine != null)
                _currentMedicine.Tip = "Изготовляемое";
        }

        // Обработчик изменения текста в цене для форматирования
        private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            var textBox = sender as TextBox;
            if (textBox != null && textBox.Name == "tbPrice")
            {
                if (decimal.TryParse(textBox.Text.Replace(".", ","), out decimal price))
                {
                    if (price > 100000)
                    {
                        textBox.Text = "100000";
                        _currentMedicine.Cena = 100000;
                    }
                }
            }
        }

        private void tbPrice_TextChanged(object sender, TextChangedEventArgs e)
        {
            // Пустой обработчик
        }

        private void tbPrice_PreviewTextInput_1(object sender, TextCompositionEventArgs e)
        {
            // Пустой обработчик
        }

        // Обработчик для CheckBox рецепта
        private void ChkRecept_Checked(object sender, RoutedEventArgs e)
        {
            _requiresPrescription = true;
        }

        private void ChkRecept_Unchecked(object sender, RoutedEventArgs e)
        {
            _requiresPrescription = false;
        }
    }
}