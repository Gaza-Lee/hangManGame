using hangManGame.Models;

namespace hangManGame.Game
{
    public readonly record struct HintResult(char? Letter, GuessOutcome Outcome);

    public sealed class GameEngine
    {
        private readonly HashSet<char> _guessedLetters = new();

        public LevelDefinition? CurrentLevel { get; private set; }
        public int RoundIndex { get; private set; }
        public int Mistakes { get; private set; }
        public int TotalMistakes { get; private set; }
        public int HintsRemaining { get; private set; }
        public int Score { get; private set; }
        public int Streak { get; private set; }
        public bool IsLevelOver { get; private set; }
        public bool IsLevelWon { get; private set; }
        public bool IsRoundComplete { get; private set; }

        public WordEntry CurrentWord => CurrentLevel!.Words[RoundIndex];
        public int MaxMistakes => CurrentLevel?.MaxMistakes ?? 6;
        public int RoundCount => CurrentLevel?.Words.Count ?? 0;
        public IReadOnlySet<char> GuessedLetters => _guessedLetters;

        public void StartLevel(LevelDefinition level)
        {
            CurrentLevel = level;
            RoundIndex = 0;
            Mistakes = 0;
            TotalMistakes = 0;
            HintsRemaining = level.Hints;
            Score = 0;
            Streak = 0;
            IsLevelOver = false;
            IsLevelWon = false;
            IsRoundComplete = false;
            _guessedLetters.Clear();
        }

        public bool HasGuessed(char letter) => _guessedLetters.Contains(char.ToUpperInvariant(letter));

        public bool IsCorrectLetter(char letter)
        {
            if (CurrentLevel is null)
            {
                return false;
            }

            return CurrentWord.Word.Contains(char.ToUpperInvariant(letter));
        }

        public GuessOutcome Guess(char rawLetter)
        {
            if (CurrentLevel is null || IsLevelOver || IsRoundComplete)
            {
                return GuessOutcome.Ignored;
            }

            char letter = char.ToUpperInvariant(rawLetter);
            if (letter < 'A' || letter > 'Z' || !_guessedLetters.Add(letter))
            {
                return GuessOutcome.Ignored;
            }

            if (CurrentWord.Word.Contains(letter))
            {
                Streak++;
                Score += 10 * Math.Min(Streak, 5);
                return EvaluateAfterReveal();
            }

            Streak = 0;
            Mistakes++;
            TotalMistakes++;

            if (Mistakes >= CurrentLevel.MaxMistakes)
            {
                IsLevelOver = true;
                IsLevelWon = false;
                return GuessOutcome.Lost;
            }

            return GuessOutcome.Wrong;
        }

        public HintResult UseHint()
        {
            if (CurrentLevel is null || IsLevelOver || IsRoundComplete || HintsRemaining <= 0)
            {
                return new HintResult(null, GuessOutcome.Ignored);
            }

            string word = CurrentWord.Word;
            var candidates = new List<char>();

            foreach (char letter in word)
            {
                if (!_guessedLetters.Contains(letter) && !candidates.Contains(letter))
                {
                    candidates.Add(letter);
                }
            }

            if (candidates.Count == 0)
            {
                return new HintResult(null, GuessOutcome.Ignored);
            }

            char revealed = candidates[Random.Shared.Next(candidates.Count)];
            _guessedLetters.Add(revealed);
            HintsRemaining--;
            Score = Math.Max(0, Score - 15);
            Streak = 0;

            return new HintResult(revealed, EvaluateAfterReveal());
        }

        public bool AdvanceRound()
        {
            if (CurrentLevel is null || !IsRoundComplete || IsLevelOver)
            {
                return false;
            }

            RoundIndex++;
            Mistakes = 0;
            IsRoundComplete = false;
            _guessedLetters.Clear();
            return true;
        }

        public int CalculateStars()
        {
            if (TotalMistakes <= 1)
            {
                return 3;
            }

            if (TotalMistakes <= 3)
            {
                return 2;
            }

            return 1;
        }

        private GuessOutcome EvaluateAfterReveal()
        {
            string word = CurrentWord.Word;
            foreach (char letter in word)
            {
                if (!_guessedLetters.Contains(letter))
                {
                    return GuessOutcome.Correct;
                }
            }

            IsRoundComplete = true;

            if (RoundIndex >= CurrentLevel!.Words.Count - 1)
            {
                IsLevelOver = true;
                IsLevelWon = true;
                Score += 100;
                return GuessOutcome.LevelWon;
            }

            Score += 50;
            return GuessOutcome.RoundWon;
        }
    }
}
