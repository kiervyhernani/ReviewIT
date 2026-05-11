using System.Collections.Generic;

namespace ReviewIT; // Siguroha nga 'ReviewIT' ra gyud ni

public partial class QuizResultsPage : ContentPage
{
    // Kini nga class ang gamiton para sa display sa listahan
    public class ResultItem
    {
        public string QuestionText { get; set; } = string.Empty;
        public string CorrectAnswer { get; set; } = string.Empty;
        public string UserAnswer { get; set; } = string.Empty;
        public Color StatusColor { get; set; } = Colors.Gray;
    }

    public QuizResultsPage(int score, int total, List<string> userAnswers)
    {
        InitializeComponent(); // Dapat mawala na ang error ani karon

        FinalScoreLbl.Text = $"Final Result: {score} / {total}";

        HomeBtn.IsVisible = true;

        var results = new List<ResultItem>();
        var originalList = Modules.AppData.ListOfQnA;

        for (int i = 0; i < originalList.Count; i++)
        {
            if (i < userAnswers.Count)
            {
                bool isCorrect = string.Equals(userAnswers[i].Trim(), originalList[i].answer, StringComparison.OrdinalIgnoreCase);

                results.Add(new ResultItem 
                {
                    QuestionText = originalList[i].question,
                    CorrectAnswer = originalList[i].answer,
                    UserAnswer = userAnswers[i],
                    StatusColor = isCorrect ? Colors.Green : Colors.Red
                });
            }
        }

        ResultsList.ItemsSource = results;
    }

    private async void OnGoHome(object sender, EventArgs e)
    {
        // Mobalik sa pinaka-unang page sa app
        await Navigation.PopToRootAsync();
    }
}