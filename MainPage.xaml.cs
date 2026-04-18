namespace survey_counter;

public partial class MainPage : ContentPage
{
    // Question 1 Counters
    int num1_Always = 0, num1_Often = 0, num1_Sometimes = 0, num1_Rarely = 0, num1_Never = 0;

    // Question 2 Counters
    int num2_VeryDiff = 0, num2_Diff = 0, num2_Neutral = 0, num2_Easy = 0, num2_VeryEasy = 0;

    // Question 3 Counters
    int num3_Always = 0, num3_Often = 0, num3_Sometimes = 0, num3_Rarely = 0, num3_Never = 0;

    // Question 4 Counters
    int num4_Yes = 0, num4_No = 0;

    // Question 5 Counters
    int num5_VeryMot = 0, num5_Mot = 0, num5_Neutral = 0, num5_UnMot = 0, num5_VeryUnMot = 0;

    // Question 6 Counters
    int num6_VeryEng = 0, num6_Eng = 0, num6_Neutral = 0, num6_NotEng = 0;

    // Question 7 Counters
    int num7_VeryDiff = 0, num7_Diff = 0, num7_Neutral = 0, num7_Easy = 0, num7_VeryEasy = 0;

    // Question 8 Counters
    int num8_HardCreate = 0, num8_LackPractice = 0, num8_TimeConsuming = 0, num8_NoFocus = 0, num8_Bored = 0;

    // Question 9 Counters
    int num9_Yes = 0, num9_Sometimes = 0, num9_No = 0;

    // Question 10 Counters
    int num10_VeryEff = 0, num10_Eff = 0, num10_Neutral = 0, num10_NotEff = 0;

    // Question 11 Counters
    int num11_Yes = 0, num11_Maybe = 0, num11_No = 0;

    // Question 12 Counters
    int num12_Yes = 0, num12_Maybe = 0, num12_No = 0;

    public MainPage()
    {
        InitializeComponent();
    }

    // --- Question 1 Handlers ---
    private void num1AlwaysClicked(object sender, EventArgs e) { num1_Always++; num1Always.Text = num1_Always.ToString(); }
    private void num1OftenClicked(object sender, EventArgs e) { num1_Often++; num1Often.Text = num1_Often.ToString(); }
    private void num1SometimesClicked(object sender, EventArgs e) { num1_Sometimes++; num1Sometimes.Text = num1_Sometimes.ToString(); }
    private void num1RarelyClicked(object sender, EventArgs e) { num1_Rarely++; num1Rarely.Text = num1_Rarely.ToString(); }
    private void num1NeverClicked(object sender, EventArgs e) { num1_Never++; num1Never.Text = num1_Never.ToString(); }

    // --- Question 2 Handlers ---
    private void num2VeryDifficultClicked(object sender, EventArgs e) { num2_VeryDiff++; num2VeryDifficult.Text = num2_VeryDiff.ToString(); }
    private void num2DifficultClicked(object sender, EventArgs e) { num2_Diff++; num2Difficult.Text = num2_Diff.ToString(); }
    private void num2NeutralClicked(object sender, EventArgs e) { num2_Neutral++; num2Neutral.Text = num2_Neutral.ToString(); }
    private void num2EasyClicked(object sender, EventArgs e) { num2_Easy++; num2Easy.Text = num2_Easy.ToString(); }
    private void num2VeryEasyClicked(object sender, EventArgs e) { num2_VeryEasy++; num2VeryEasy.Text = num2_VeryEasy.ToString(); }

    // --- Question 3 Handlers ---
    private void num3AlwaysClicked(object sender, EventArgs e) { num3_Always++; num3Always.Text = num3_Always.ToString(); }
    private void num3OftenClicked(object sender, EventArgs e) { num3_Often++; num3Often.Text = num3_Often.ToString(); }
    private void num3SometimesClicked(object sender, EventArgs e) { num3_Sometimes++; num3Sometimes.Text = num3_Sometimes.ToString(); }
    private void num3RarelyClicked(object sender, EventArgs e) { num3_Rarely++; num3Rarely.Text = num3_Rarely.ToString(); }
    private void num3NeverClicked(object sender, EventArgs e) { num3_Never++; num3Never.Text = num3_Never.ToString(); }

    // --- Question 4 Handlers ---
    private void num4YesClicked(object sender, EventArgs e) { num4_Yes++; num4Yes.Text = num4_Yes.ToString(); }
    private void num4NoClicked(object sender, EventArgs e) { num4_No++; num4No.Text = num4_No.ToString(); }

    // --- Question 5 Handlers ---
    private void num5VeryMotivatedClicked(object sender, EventArgs e) { num5_VeryMot++; num5VeryMotivated.Text = num5_VeryMot.ToString(); }
    private void num5MotivatedClicked(object sender, EventArgs e) { num5_Mot++; num5Motivated.Text = num5_Mot.ToString(); }
    private void num5NeutralClicked(object sender, EventArgs e) { num5_Neutral++; num5Neutral.Text = num5_Neutral.ToString(); }
    private void num5UnMotivatedClicked(object sender, EventArgs e) { num5_UnMot++; num5UnMotivated.Text = num5_UnMot.ToString(); }
    private void num5VeryUnMotivatedClicked(object sender, EventArgs e) { num5_VeryUnMot++; num5VeryUnMotivated.Text = num5_VeryUnMot.ToString(); }

    // --- Question 6 Handlers ---
    private void num6VeryEngagingClicked(object sender, EventArgs e) { num6_VeryEng++; num6VeryEngaging.Text = num6_VeryEng.ToString(); }
    private void num6EngagingClicked(object sender, EventArgs e) { num6_Eng++; num6Engaging.Text = num6_Eng.ToString(); }
    private void num6NeutralClicked(object sender, EventArgs e) { num6_Neutral++; num6Neutral.Text = num6_Neutral.ToString(); }
    private void num6NotEngagingClicked(object sender, EventArgs e) { num6_NotEng++; num6NotEngaging.Text = num6_NotEng.ToString(); }

    // --- Question 7 Handlers ---
    private void num7VeryDifficultClicked(object sender, EventArgs e) { num7_VeryDiff++; num7VeryDifficult.Text = num7_VeryDiff.ToString(); }
    private void num7DifficultClicked(object sender, EventArgs e) { num7_Diff++; num7Difficult.Text = num7_Diff.ToString(); }
    private void num7NeutralClicked(object sender, EventArgs e) { num7_Neutral++; num7Neutral.Text = num7_Neutral.ToString(); }
    private void num7EasyClicked(object sender, EventArgs e) { num7_Easy++; num7Easy.Text = num7_Easy.ToString(); }
    private void num7VeryEasyClicked(object sender, EventArgs e) { num7_VeryEasy++; num7VeryEasy.Text = num7_VeryEasy.ToString(); }

    // --- Question 8 Handlers ---
    private void num8HardToCreateReviewerClicked(object sender, EventArgs e) { num8_HardCreate++; num8HardToCreateReviewer.Text = num8_HardCreate.ToString(); }
    private void num8LackOfPracticeQuestionsClicked(object sender, EventArgs e) { num8_LackPractice++; num8LackOfPracticeQuestions.Text = num8_LackPractice.ToString(); }
    private void num8TimeConsumingClicked(object sender, EventArgs e) { num8_TimeConsuming++; num8TimeConsuming.Text = num8_TimeConsuming.ToString(); }
    private void num8DontKnowWhatToFocusOnClicked(object sender, EventArgs e) { num8_NoFocus++; num8DontKnowWhatToFocusOn.Text = num8_NoFocus.ToString(); }
    private void num8EasilyGetBoredClicked(object sender, EventArgs e) { num8_Bored++; num8EasilyGetBored.Text = num8_Bored.ToString(); }

    // --- Question 9 Handlers ---
    private void num9YesClicked(object sender, EventArgs e) { num9_Yes++; num9Yes.Text = num9_Yes.ToString(); }
    private void num9SometimesClicked(object sender, EventArgs e) { num9_Sometimes++; num9Sometimes.Text = num9_Sometimes.ToString(); }
    private void num9NoClicked(object sender, EventArgs e) { num9_No++; num9No.Text = num9_No.ToString(); }

    // --- Question 10 Handlers ---
    private void num10VeryEffectiveClicked(object sender, EventArgs e) { num10_VeryEff++; num10VeryEffective.Text = num10_VeryEff.ToString(); }
    private void num10EffectiveClicked(object sender, EventArgs e) { num10_Eff++; num10Effective.Text = num10_Eff.ToString(); }
    private void num10NeutralClicked(object sender, EventArgs e) { num10_Neutral++; num10Neutral.Text = num10_Neutral.ToString(); }
    private void num10NotEffectiveClicked(object sender, EventArgs e) { num10_NotEff++; num10NotEffective.Text = num10_NotEff.ToString(); }

    // --- Question 11 Handlers ---
    private void num11YesClicked(object sender, EventArgs e) { num11_Yes++; num11Yes.Text = num11_Yes.ToString(); }
    private void num11MaybeClicked(object sender, EventArgs e) { num11_Maybe++; num11Maybe.Text = num11_Maybe.ToString(); }
    private void num11NoClicked(object sender, EventArgs e) { num11_No++; num11No.Text = num11_No.ToString(); }

    // --- Question 12 Handlers ---
    private void num12YesClicked(object sender, EventArgs e) { num12_Yes++; num12Yes.Text = num12_Yes.ToString(); }
    private void num12MaybeClicked(object sender, EventArgs e) { num12_Maybe++; num12Maybe.Text = num12_Maybe.ToString(); }
    private void num12NoClicked(object sender, EventArgs e) { num12_No++; num12No.Text = num12_No.ToString(); }
}