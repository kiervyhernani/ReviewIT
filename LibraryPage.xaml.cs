using System.Collections.ObjectModel;
using ReviewIT.Modules;

namespace ReviewIT;

public partial class LibraryPage : ContentPage
{
    private ObservableCollection<Questions> allQuestions;
    public LibraryPage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        
        if (AppData.ListOfQnA != null)
        {
            // Store all questions
            allQuestions = AppData.ListOfQnA;

            displayLibrary.ItemsSource = AppData.ListOfQnA;
        }
    }

    private async void OnItemSelected(object sender, SelectionChangedEventArgs e)
    {
        
        if (e.CurrentSelection.FirstOrDefault() is Questions selectedQuestion)
        {
           
            await Navigation.PushAsync(new QuestionDetailPage(selectedQuestion));
        }

        
        if (sender is CollectionView collectionView)
        {
            collectionView.SelectedItem = null;
        }
    }

    private async void OnReturn(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }

    // FILTER METHOD
    private void difficultyPicker_SelectedIndexChanged(object sender, EventArgs e)
    {
        // Prevent crash if nothing selected
        if (difficultyPicker.SelectedItem == null)
            return;

        // Get selected difficulty
        string selectedDifficulty = difficultyPicker.SelectedItem.ToString();

        // Show all questions
        if (selectedDifficulty == "All")
        {
            displayLibrary.ItemsSource = allQuestions;
        }
        else
        {
            // Filter questions
            var filteredQuestions = allQuestions
                .Where(q => q.difficulty == selectedDifficulty)
                .ToList();

            // Display filtered questions
            displayLibrary.ItemsSource = filteredQuestions;
        }
    }
}