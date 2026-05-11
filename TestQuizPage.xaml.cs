namespace ReviewIT;

public partial class TestQuizPage : ContentPage
{
    private int totalQuiz => Modules.AppData.ListOfQnA.Count;
    private int quizIndex = 0;
    private int score = 0;

    // List para ma-track ang mga tubag sa user
    private List<string> userAnswers = new List<string>();

    public TestQuizPage()
    {
        InitializeComponent();
        if (totalQuiz == 0)
        {
            InfoLbl.Text = "No questions available. Please add some questions to your library first.";
            TestQuizFrame.IsVisible = false;
        }
        else
        {
            InfoLbl.Text = "Test your knowledge!";
            TestQuizFrame.IsVisible = true;
        }

        UpdateUI();
    }

    private void UpdateUI()
    {
        if (totalQuiz > 0 && quizIndex < totalQuiz && quizIndex >= 0)
        {
            InfoLbl.Text = "Test your knowledge!";
            TestQuizFrame.IsVisible = true;
            ScoreLbl.Text = "Score: " + score;
            QuizCountLbl.Text = "Question (" + (quizIndex + 1) + " of " + totalQuiz + ")";
            QuizLbl.Text = Modules.AppData.ListOfQnA[quizIndex].question;
            AnswerEntry.Text = string.Empty;
        }
        else if (quizIndex >= totalQuiz && totalQuiz != 0)
        {
            // IMITADONG REDIRECT: Inig human, adto sa Overview Page
            Navigation.PushAsync(new QuizResultsPage(score, totalQuiz, userAnswers));
        }
    }

    private async void OnSubmitQuiz(object sender, EventArgs e)
    {
        string currentInput = AnswerEntry.Text ?? "";
        userAnswers.Add(currentInput); // I-save ang tubag

        var answer = Modules.AppData.ListOfQnA[quizIndex].answer;

        if (string.Equals(currentInput.Trim(), answer, StringComparison.OrdinalIgnoreCase))
        {
            score++;
            await DisplayAlert("Correct!", "Nice one!", "OK");
        }
        else
        {
            await DisplayAlert("Wrong", "The correct answer is: " + answer, "OK");
        }

        quizIndex++;
        UpdateUI();
    }

    private void OnSkipQuiz(object sender, EventArgs e)
    {
        userAnswers.Add("[Skipped]"); // I-mark as skipped
        quizIndex++;
        UpdateUI();
    }

    private void OnPreviousQuiz(object sender, EventArgs e)
    {
        if (quizIndex > 0)
        {
            quizIndex--;
            if (userAnswers.Count > 0) userAnswers.RemoveAt(userAnswers.Count - 1); // Remove last saved answer para dili mag-doble
            UpdateUI();
        }
    }

    private async void OnReturn(object sender, EventArgs e) => await Navigation.PopAsync();
}