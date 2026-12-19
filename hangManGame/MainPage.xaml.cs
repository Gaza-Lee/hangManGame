using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;
using hangManGame.Data;
using hangManGame.Game;
using hangManGame.Models;
using Microsoft.Maui.Devices;
using Microsoft.Maui.Graphics;

namespace hangManGame
{
    public partial class MainPage : ContentPage
    {
        private const int LevelPageSize = 30;
        private const int InitialLevelBuffer = 30;

        private readonly GameEngine _engine;
        private bool _transitioning;
        private int _gameVersion;
        private string _levelsCategory = string.Empty;

        private string _levelTitle = string.Empty;
        private string _roundLabel = string.Empty;
        private string _mistakesLabel = string.Empty;
        private string _hintsLabel = string.Empty;
        private string _scoreLabel = string.Empty;
        private string _bestLabel = string.Empty;
        private string _message = string.Empty;
        private string _clue = string.Empty;
        private string _currentImage = "img0.png";
        private string _hintButtonText = "Hint";
        private bool _canUseHint;

        public MainPage()
        {
            InitializeComponent();

            ProgressStore.Initialize();
            _engine = new GameEngine();
            Letters = new ObservableCollection<LetterButton>();
            WordTiles = new ObservableCollection<WordTile>();
            LevelItems = new ObservableCollection<LevelItem>();
            CategoryItems = new ObservableCollection<CategoryItem>();

            for (char letter = 'A'; letter <= 'Z'; letter++)
            {
                Letters.Add(new LetterButton(letter));
            }

            BindingContext = this;
            StartLevel("Animals", 1);
            ShowCategoryScreen();
        }

        public ObservableCollection<LetterButton> Letters { get; }
        public ObservableCollection<WordTile> WordTiles { get; }
        public ObservableCollection<LevelItem> LevelItems { get; }
        public ObservableCollection<CategoryItem> CategoryItems { get; }

        public string LevelTitle
        {
            get => _levelTitle;
            private set => SetProperty(ref _levelTitle, value);
        }

        public string RoundLabel
        {
            get => _roundLabel;
            private set => SetProperty(ref _roundLabel, value);
        }

        public string MistakesLabel
        {
            get => _mistakesLabel;
            private set => SetProperty(ref _mistakesLabel, value);
        }

        public string HintsLabel
        {
            get => _hintsLabel;
            private set => SetProperty(ref _hintsLabel, value);
        }

        public string ScoreLabel
        {
            get => _scoreLabel;
            private set => SetProperty(ref _scoreLabel, value);
        }

        public string BestLabel
        {
            get => _bestLabel;
            private set => SetProperty(ref _bestLabel, value);
        }

        public string Message
        {
            get => _message;
            private set => SetProperty(ref _message, value);
        }

        public string Clue
        {
            get => _clue;
            private set => SetProperty(ref _clue, value);
        }

        public string CurrentImage
        {
            get => _currentImage;
            private set => SetProperty(ref _currentImage, value);
        }

        public string HintButtonText
        {
            get => _hintButtonText;
            private set => SetProperty(ref _hintButtonText, value);
        }

        public bool CanUseHint
        {
            get => _canUseHint;
            private set => SetProperty(ref _canUseHint, value);
        }

        private void StartLevel(string category, int localNumber)
        {
            if (localNumber < 1)
            {
                return;
            }

            _gameVersion++;
            _transitioning = false;

            _engine.StartLevel(WordBank.GetLevel(category, localNumber));
            ResultOverlay.IsVisible = false;
            CategoryScreen.IsVisible = false;
            LevelsScreen.IsVisible = false;
            GameScreen.IsVisible = true;

            RebuildWordTiles();
            SyncLetterStates();
            Message = "Guess the word!";
            UpdateUi();
        }

        private void RebuildWordTiles()
        {
            string word = _engine.CurrentWord.Word;
            double tileWidth;
            double tileFontSize;

            if (word.Length <= 6)
            {
                tileWidth = 38;
                tileFontSize = 20;
            }
            else if (word.Length <= 8)
            {
                tileWidth = 32;
                tileFontSize = 20;
            }
            else if (word.Length <= 10)
            {
                tileWidth = 25;
                tileFontSize = 20;
            }
            else
            {
                tileWidth = 20;
                tileFontSize = 16;
            }

            WordTiles.Clear();
            foreach (char character in word)
            {
                WordTiles.Add(new WordTile(character, tileWidth, tileFontSize));
            }
        }

        private void SyncWordTiles()
        {
            string word = _engine.CurrentWord.Word;
            int count = Math.Min(WordTiles.Count, word.Length);

            for (int i = 0; i < count; i++)
            {
                WordTiles[i].IsRevealed = _engine.HasGuessed(word[i]);
            }
        }

        private void RevealCurrentWord()
        {
            foreach (WordTile tile in WordTiles)
            {
                tile.IsRevealed = true;
            }
        }

        private void SyncLetterStates()
        {
            bool locked = _transitioning || _engine.IsLevelOver || _engine.IsRoundComplete;

            foreach (LetterButton model in Letters)
            {
                if (_engine.HasGuessed(model.LetterChar))
                {
                    model.State = _engine.IsCorrectLetter(model.LetterChar)
                        ? LetterState.Correct
                        : LetterState.Wrong;
                }
                else
                {
                    model.State = locked ? LetterState.Locked : LetterState.Available;
                }
            }
        }

        private void UpdateUi()
        {
            LevelDefinition? level = _engine.CurrentLevel;
            if (level is null)
            {
                return;
            }

            int localNumber = level.LocalNumber;
            int livesLeft = _engine.MaxMistakes - _engine.Mistakes;

            LevelTitle = $"{level.Category} · Level {localNumber}";
            RoundLabel = $"Word {_engine.RoundIndex + 1} / {_engine.RoundCount}";
            MistakesLabel = $"Lives {livesLeft} / {_engine.MaxMistakes}";
            HintsLabel = $"Hints {_engine.HintsRemaining}";
            Clue = $"Clue: {_engine.CurrentWord.Hint}";
            ScoreLabel = $"Score {_engine.Score}";
            BestLabel = $"Best {ProgressStore.HighScore}";
            HintButtonText = _engine.HintsRemaining > 0 ? $"Hint ({_engine.HintsRemaining})" : "No Hints";
            CanUseHint = _engine.HintsRemaining > 0
                && !_engine.IsLevelOver
                && !_engine.IsRoundComplete
                && !_transitioning;
            CurrentImage = $"img{GetImageIndex()}.png";
        }

        private int GetImageIndex()
        {
            if (_engine.MaxMistakes <= 0)
            {
                return 0;
            }

            int index = (int)Math.Round(
                6.0 * _engine.Mistakes / _engine.MaxMistakes,
                MidpointRounding.AwayFromZero);

            return Math.Clamp(index, 0, 6);
        }

        private async void Letter_Clicked(object? sender, EventArgs e)
        {
            if (_transitioning || _engine.IsLevelOver || _engine.IsRoundComplete)
            {
                return;
            }

            if (sender is not Button button || button.BindingContext is not LetterButton model || !model.IsEnabled)
            {
                return;
            }

            GuessOutcome outcome = _engine.Guess(model.LetterChar);
            await HandleOutcomeAsync(outcome, model.LetterChar);
        }

        private async void Hint_Clicked(object? sender, EventArgs e)
        {
            if (_transitioning || _engine.IsLevelOver || _engine.IsRoundComplete)
            {
                return;
            }

            HintResult hint = _engine.UseHint();
            if (hint.Letter is null)
            {
                return;
            }

            Message = $"Hint: {hint.Letter.Value} is in the word.";
            await HandleOutcomeAsync(hint.Outcome, hint.Letter.Value);
        }

        private async Task HandleOutcomeAsync(GuessOutcome outcome, char letter)
        {
            int version = _gameVersion;

            switch (outcome)
            {
                case GuessOutcome.Ignored:
                    return;

                case GuessOutcome.Correct:
                    SyncLetterStates();
                    SyncWordTiles();
                    UpdateUi();
                    PerformHaptic(HapticFeedbackType.Click);
                    _ = PulseWordsAsync();
                    Message = _engine.Streak >= 3
                        ? $"Nice! {letter} is in the word. Streak x{_engine.Streak}!"
                        : $"{letter} is in the word.";
                    break;

                case GuessOutcome.Wrong:
                    SyncLetterStates();
                    SyncWordTiles();
                    UpdateUi();
                    PerformWrongVibration();
                    _ = ShakeCardAsync();
                    Message = $"Not quite — {letter} is not in this word.";
                    break;

                case GuessOutcome.RoundWon:
                    _transitioning = true;
                    SyncLetterStates();
                    SyncWordTiles();
                    UpdateUi();
                    PerformHaptic(HapticFeedbackType.Click);
                    _ = PulseWordsAsync();
                    Message = "Word solved! Next word coming up...";
                    await Task.Delay(750);
                    if (version != _gameVersion)
                    {
                        return;
                    }

                    if (!_engine.AdvanceRound())
                    {
                        _transitioning = false;
                        return;
                    }

                    _transitioning = false;
                    RebuildWordTiles();
                    SyncLetterStates();
                    UpdateUi();
                    Message = "Guess the next word!";
                    break;

                case GuessOutcome.LevelWon:
                    _transitioning = true;
                    SyncLetterStates();
                    SyncWordTiles();
                    UpdateUi();
                    PerformHaptic(HapticFeedbackType.LongPress);
                    _ = PulseWordsAsync();
                    Message = "Level complete!";
                    await Task.Delay(350);
                    if (version != _gameVersion)
                    {
                        return;
                    }

                    ShowResult(true);
                    break;

                case GuessOutcome.Lost:
                    _transitioning = true;
                    SyncLetterStates();
                    RevealCurrentWord();
                    UpdateUi();
                    PerformWrongVibration();
                    _ = ShakeCardAsync();
                    Message = $"Out of lives! The word was {_engine.CurrentWord.Word}.";
                    await Task.Delay(500);
                    if (version != _gameVersion)
                    {
                        return;
                    }

                    ShowResult(false);
                    break;
            }
        }

        private void ShowResult(bool won)
        {
            LevelDefinition? level = _engine.CurrentLevel;
            if (level is null)
            {
                return;
            }

            int localNumber = level.LocalNumber;

            if (won)
            {
                int stars = _engine.CalculateStars();
                ProgressStore.SaveLevelResult(level.Category, localNumber, stars, _engine.Score);

                ResultTitle.Text = "Level Complete!";
                ResultStars.IsVisible = true;
                ResultStars.Text = new string('★', stars) + new string('☆', 3 - stars);
                ResultDetails.Text = $"{level.Category} · Level {localNumber}\nScore {_engine.Score} · Mistakes {_engine.TotalMistakes}";
                NextButton.IsVisible = true;
                NextButton.Text = "Next Level";

                UpdateUi();
            }
            else
            {
                ResultTitle.Text = "Out of Lives";
                ResultStars.IsVisible = false;
                ResultDetails.Text = $"{level.Category} · Level {localNumber}\nThe word was: {_engine.CurrentWord.Word}\nRetry when you're ready — you've got this!";
                NextButton.IsVisible = false;
            }

            ResultOverlay.Opacity = 0;
            ResultOverlay.IsVisible = true;
            _ = FadeInResultAsync();
        }

        private void RefreshCategoryItems()
        {
            CategoryItems.Clear();

            foreach (string category in WordBank.Categories)
            {
                CategoryProgress progress = ProgressStore.GetCategoryProgress(category);
                string progressText = progress.CompletedLevels > 0
                    ? $"★ {progress.TotalStars} · {progress.CompletedLevels} cleared"
                    : "★ 0 · Start Level 1";
                CategoryItems.Add(new CategoryItem(
                    category,
                    $"{category}\n{progressText}",
                    GetCategoryColor(category)));
            }
        }

        private void RefreshLevelItems(string category, bool scrollToProgress)
        {
            _levelsCategory = category;
            LevelItems.Clear();

            CategoryProgress progress = ProgressStore.GetCategoryProgress(category);
            int nextLevel = progress.NextLevel;

            LevelSelectTitle.Text = category;
            LevelSelectSubtitle.Text = $"Endless levels · ★ {progress.TotalStars} · Next: Level {nextLevel}";

            int initialCount = Math.Max(LevelPageSize * 2, nextLevel + InitialLevelBuffer);
            LoadLevelsUntil(initialCount);

            if (scrollToProgress && nextLevel > 1 && nextLevel <= LevelItems.Count)
            {
                _ = ScrollToLevelAsync(nextLevel - 1);
            }
        }

        private void LoadLevelsUntil(int targetCount)
        {
            if (string.IsNullOrEmpty(_levelsCategory))
            {
                return;
            }

            while (LevelItems.Count < targetCount)
            {
                int localNumber = LevelItems.Count + 1;
                int stars = ProgressStore.GetStars(_levelsCategory, localNumber);
                bool unlocked = localNumber == 1
                    || ProgressStore.GetStars(_levelsCategory, localNumber - 1) > 0;

                LevelItems.Add(new LevelItem(localNumber, _levelsCategory)
                {
                    Stars = stars,
                    IsUnlocked = unlocked
                });
            }
        }

        private void Levels_RemainingItemsThresholdReached(object? sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(_levelsCategory))
            {
                LoadLevelsUntil(LevelItems.Count + LevelPageSize);
            }
        }

        private async Task ScrollToLevelAsync(int index)
        {
            try
            {
                await Task.Delay(150);
                if (index >= 0 && index < LevelItems.Count)
                {
                    LevelsCollection.ScrollTo(index, position: ScrollToPosition.Center, animate: false);
                }
            }
            catch
            {
                // Scrolling is a convenience; ignore if the list is not laid out yet.
            }
        }

        private static Color GetCategoryColor(string category) => category switch
        {
            "Animals" => Color.FromArgb("#166534"),
            "Programming" => Color.FromArgb("#3730A3"),
            "Science" => Color.FromArgb("#0E7490"),
            "World" => Color.FromArgb("#9A3412"),
            _ => Color.FromArgb("#6B21A8")
        };

        private void ShowCategoryScreen()
        {
            RefreshCategoryItems();
            ResultOverlay.IsVisible = false;
            LevelsScreen.IsVisible = false;
            GameScreen.IsVisible = false;
            CategoryScreen.IsVisible = true;
        }

        private void ShowLevelsScreen(string category)
        {
            ResultOverlay.IsVisible = false;
            CategoryScreen.IsVisible = false;
            GameScreen.IsVisible = false;
            LevelsScreen.IsVisible = true;
            RefreshLevelItems(category, scrollToProgress: true);
        }

        private void Retry_Clicked(object? sender, EventArgs e)
        {
            if (_engine.CurrentLevel is not null)
            {
                StartLevel(_engine.CurrentLevel.Category, _engine.CurrentLevel.LocalNumber);
            }
        }

        private void Levels_Clicked(object? sender, EventArgs e)
        {
            if (_engine.CurrentLevel is not null)
            {
                ShowLevelsScreen(_engine.CurrentLevel.Category);
            }
            else
            {
                ShowCategoryScreen();
            }
        }

        private void BackToCategories_Clicked(object? sender, EventArgs e)
        {
            ShowCategoryScreen();
        }

        private void Category_Clicked(object? sender, EventArgs e)
        {
            if (sender is Button { BindingContext: CategoryItem item })
            {
                ShowLevelsScreen(item.Name);
            }
        }

        private void Level_Clicked(object? sender, EventArgs e)
        {
            if (sender is Button { BindingContext: LevelItem item } && item.IsUnlocked)
            {
                StartLevel(item.Category, item.Number);
            }
        }

        private void NextLevel_Clicked(object? sender, EventArgs e)
        {
            LevelDefinition? current = _engine.CurrentLevel;
            if (current is null)
            {
                return;
            }

            StartLevel(current.Category, current.LocalNumber + 1);
        }

        private static void PerformHaptic(HapticFeedbackType type)
        {
            try
            {
                if (HapticFeedback.Default.IsSupported)
                {
                    HapticFeedback.Default.Perform(type);
                }
            }
            catch
            {
                // Haptics are optional and may not be available on every device.
            }
        }

        private static void PerformWrongVibration()
        {
            PerformHaptic(HapticFeedbackType.LongPress);

#if ANDROID
            try
            {
#pragma warning disable CA1422
                object? service = Android.App.Application.Context.GetSystemService(Android.Content.Context.VibratorService);
#pragma warning restore CA1422
                if (service is Android.OS.Vibrator vibrator && vibrator.HasVibrator)
                {
                    if (OperatingSystem.IsAndroidVersionAtLeast(26))
                    {
                        Android.OS.VibrationEffect? effect = Android.OS.VibrationEffect.CreateWaveform(
                            new long[] { 0, 80, 70, 140 },
                            new int[] { 0, 170, 0, 255 },
                            -1);
                        if (effect is not null)
                        {
                            vibrator.Vibrate(effect);
                        }
                    }
                    else
                    {
#pragma warning disable CA1422
                        vibrator.Vibrate(180);
#pragma warning restore CA1422
                    }
                }
            }
            catch
            {
                // Vibration may be disabled or unsupported on some devices.
            }
#endif
        }

        private async Task PulseWordsAsync()
        {
            try
            {
                await WordTilesContainer.ScaleToAsync(1.04, 70, Easing.CubicOut);
                await WordTilesContainer.ScaleToAsync(1.0, 80, Easing.CubicIn);
            }
            catch
            {
                WordTilesContainer.Scale = 1;
            }
        }

        private async Task ShakeCardAsync()
        {
            try
            {
                for (int i = 0; i < 2; i++)
                {
                    await GameCard.TranslateToAsync(-6, 0, 45, Easing.Linear);
                    await GameCard.TranslateToAsync(6, 0, 70, Easing.Linear);
                }

                await GameCard.TranslateToAsync(0, 0, 45, Easing.Linear);
            }
            catch
            {
                GameCard.TranslationX = 0;
            }
        }

        private async Task FadeInResultAsync()
        {
            try
            {
                await ResultOverlay.FadeToAsync(1, 180, Easing.CubicOut);
            }
            catch
            {
                ResultOverlay.Opacity = 1;
            }
        }

        private bool SetProperty<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
        {
            if (EqualityComparer<T>.Default.Equals(field, value))
            {
                return false;
            }

            field = value;
            OnPropertyChanged(propertyName);
            return true;
        }
    }
}
