namespace LabWork37
{
    public partial class MainPage : ContentPage
    {
        DateTime? selectedDate;
        private static readonly string path = @"path";
        private static readonly DirectoryInfo directory = new(path);
        private static readonly IEnumerable<FileInfo> Files = directory.GetFiles().AsEnumerable();
        private IEnumerable<FileInfo> filteredFiles;
        private readonly int fileCount;

        public MainPage()
        {
            InitializeComponent();
            fileCount = Files.Count();
            filteredFiles = Files;
            FilesListView.ItemsSource = Files;
            ShowStatus(Files);
        }

        private void ShowStatus(IEnumerable<FileInfo> Files)
        {
            StatusLabel.Text = $"{Files.Count()} файлов из {fileCount}";
        }

        private void FileDatePicker_DateSelected(object sender, DateChangedEventArgs e)
        {
            selectedDate = e.NewDate;

            if (ConfirmCheckBox.IsChecked && selectedDate.HasValue)
            {
                ApplyFilter();
            }
        }

        private void ConfirmCheckBox_CheckedChanged(object sender, CheckedChangedEventArgs e)
        {
            if (ConfirmCheckBox.IsChecked && selectedDate.HasValue)
            {
                ApplyFilter();
            }
            else
            {
                filteredFiles = Files;
                FilesListView.ItemsSource = filteredFiles;
            }

            ShowStatus(filteredFiles);
        }

        private void ApplyFilter()
        {
            if (selectedDate.HasValue)
            {
                filteredFiles = Files.Where(f => f.LastWriteTime > selectedDate.Value);
                FilesListView.ItemsSource = filteredFiles;
                ShowStatus(filteredFiles);
            }
        }

        private void DatePickerFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedFilter = DatePickerFilter.SelectedItem?.ToString()!;

            if (string.IsNullOrEmpty(selectedFilter))
                return;

            ConfirmCheckBox.IsChecked = true;

            DateTime filterDate = DateTime.Now;

            switch (selectedFilter)
            {
                case "сегодня":
                    filterDate = DateTime.Today;
                    break;

                case "за последнюю неделю":
                    filterDate = DateTime.Today.AddDays(-7);
                    break;

                case "в этом месяце":
                    filterDate = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
                    break;
            }

            FileDatePicker.Date = filterDate;
            selectedDate = filterDate;

            ApplyFilter();
        }

        private void SearchFileEntry_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

        private void ResetButton_Clicked(object sender, EventArgs e)
        {

        }
    }
}
