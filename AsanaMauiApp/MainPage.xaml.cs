using AsanaMauiApp.ViewModels;

namespace AsanaMauiApp;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private void OnAddClicked(object sender, EventArgs e)
    {
        if (BindingContext is MainViewModel vm)
        {
            vm.AddToDo();
        }
    }

    private void OnSearchTextChanged(object sender, TextChangedEventArgs e)
    {
        if (BindingContext is MainViewModel vm)
        {
            vm.SearchQuery = e.NewTextValue;
            vm.FilterToDos();
        }
    }

    private void OnSortOptionChanged(object sender, EventArgs e)
    {
        if (BindingContext is MainViewModel vm)
        {
            vm.SelectedSortIndex = SortPicker.SelectedIndex;
            vm.FilterToDos();
        }
    }

    private async void OnExportClicked(object sender, EventArgs e)
    {
        if (BindingContext is MainViewModel vm)
        {
            // Choose a file path or use a fixed path for now
            string filePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "export.json");
            await vm.ExportDataAsync(filePath);
            await DisplayAlert("Export", "Data exported successfully.", "OK");
        }
    }

    private async void OnImportClicked(object sender, EventArgs e)
    {
        if (BindingContext is MainViewModel vm)
        {
            string filePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "export.json");
            await vm.ImportDataAsync(filePath);
            await DisplayAlert("Import", "Data imported successfully.", "OK");
        }
    }

}
