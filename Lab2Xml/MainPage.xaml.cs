using Lab2Xml.Models;
using Lab2Xml.Strategies;
using System.Xml.Xsl;
using System.Xml;

namespace Lab2Xml
{
    public partial class MainPage : ContentPage
    {
        private string _currentFilePath;
        private IXmlParsingStrategy _parser; 

        public MainPage()
        {
            InitializeComponent();
        } 

        private async void OnPickFileClicked(object sender, EventArgs e)
        {
            try
            {
                var result = await FilePicker.Default.PickAsync(new PickOptions
                {
                    PickerTitle = "Оберіть XML файл",
                    FileTypes = new FilePickerFileType(new Dictionary<DevicePlatform, IEnumerable<string>>
                    {
                        { DevicePlatform.WinUI, new[] { ".xml" } },
                        { DevicePlatform.Android, new[] { "application/xml", "text/xml" } }
                    })
                });

                if (result != null)
                {
                    _currentFilePath = result.FullPath;
                    FilePathLabel.Text = _currentFilePath;

                    PopulateFilters();
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Помилка", $"Не вдалося відкрити файл: {ex.Message}", "OK");
            }
        }

        private void PopulateFilters()
        {
            var strategy = new LinqXmlStrategy();
            var allData = strategy.Parse(_currentFilePath, new Scientist());

            PickerFaculty.ItemsSource = allData.Select(x => x.Faculty).Distinct().ToList();
            PickerDegree.ItemsSource = allData.Select(x => x.Degree).Distinct().ToList();
        }

        private async void OnSearchClicked(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_currentFilePath))
            {
                await DisplayAlert("Увага", "Спочатку оберіть файл!", "OK");
                return;
            }

            if (RadioSax.IsChecked) _parser = new SaxXmlStrategy();
            else if (RadioDom.IsChecked) _parser = new DomXmlStrategy();
            else _parser = new LinqXmlStrategy();

            var criteria = new Scientist
            {
                Name = EntryName.Text,
                Faculty = PickerFaculty.SelectedItem as string,
                Degree = PickerDegree.SelectedItem as string
            };

            try
            {
                var results = _parser.Parse(_currentFilePath, criteria);
                ResultsList.ItemsSource = results;

                if (results.Count == 0)
                {
                    await DisplayAlert("Результат пошуку", "Нічого не знайдено за заданими критеріями.", "OK");
                }
                else
                {
                    await DisplayAlert("Успіх!", $"Знайдено {results.Count} науковців.", "OK");
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Помилка парсингу", ex.Message, "OK");
            }
        }

        private void OnClearClicked(object sender, EventArgs e)
        {
            EntryName.Text = string.Empty;
            PickerFaculty.SelectedItem = null;
            PickerDegree.SelectedItem = null;
            ResultsList.ItemsSource = null;
        }

        private async void OnHtmlClicked(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_currentFilePath)) return;

            try
            {

                string xslPath = _currentFilePath.Replace(".xml", ".xsl");
                string htmlPath = _currentFilePath.Replace(".xml", ".html");

                if (!File.Exists(xslPath))
                {
                    await DisplayAlert("Помилка", "Не знайдено файл .xsl поруч з .xml", "OK");
                    return;
                }

                XslCompiledTransform xslt = new XslCompiledTransform();
                xslt.Load(xslPath);
                xslt.Transform(_currentFilePath, htmlPath);

                await DisplayAlert("Успіх", $"HTML збережено: {htmlPath}", "OK");

                await Launcher.OpenAsync(new OpenFileRequest { File = new ReadOnlyFile(htmlPath) });
            }
            catch (Exception ex)
            {
                await DisplayAlert("Помилка XSLT", ex.Message, "OK");
            }
        }

        private async void OnExitClicked(object sender, EventArgs e)
        {
            bool answer = await DisplayAlert("Вихід", "Чи дійсно ви хочете завершити роботу з програмою?", "Так", "Ні");
            if (answer)
            {
                Application.Current.Quit();
            }
        }
    }
}