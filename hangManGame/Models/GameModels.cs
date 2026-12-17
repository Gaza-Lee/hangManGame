using System.ComponentModel;
using System.Runtime.CompilerServices;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;

namespace hangManGame.Models
{
    public sealed record WordEntry(string Word, string Hint);

    public sealed record LevelDefinition(
        string Category,
        int LocalNumber,
        int MaxMistakes,
        int Hints,
        IReadOnlyList<WordEntry> Words);

    public enum GuessOutcome
    {
        Ignored,
        Correct,
        Wrong,
        RoundWon,
        LevelWon,
        Lost
    }

    public enum LetterState
    {
        Available,
        Correct,
        Wrong,
        Locked
    }

    public sealed class LetterButton : INotifyPropertyChanged
    {
        private static readonly Color AvailableBackground = Color.FromArgb("#334155");
        private static readonly Color AvailableText = Color.FromArgb("#F8FAFC");
        private static readonly Color CorrectBackground = Color.FromArgb("#16A34A");
        private static readonly Color WrongBackground = Color.FromArgb("#DC2626");
        private static readonly Color LockedBackground = Color.FromArgb("#1E293B");
        private static readonly Color LockedText = Color.FromArgb("#64748B");

        private LetterState _state = LetterState.Available;

        public LetterButton(char letter)
        {
            Letter = letter.ToString();
            LetterChar = letter;
        }

        public string Letter { get; }
        public char LetterChar { get; }

        public LetterState State
        {
            get => _state;
            set
            {
                if (_state == value)
                {
                    return;
                }

                _state = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(IsEnabled));
                OnPropertyChanged(nameof(BackgroundColor));
                OnPropertyChanged(nameof(TextColor));
            }
        }

        public bool IsEnabled => State == LetterState.Available;

        public Color BackgroundColor => State switch
        {
            LetterState.Correct => CorrectBackground,
            LetterState.Wrong => WrongBackground,
            LetterState.Locked => LockedBackground,
            _ => AvailableBackground
        };

        public Color TextColor => State switch
        {
            LetterState.Locked => LockedText,
            _ => AvailableText
        };

        public event PropertyChangedEventHandler? PropertyChanged;

        private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    public sealed class WordTile : INotifyPropertyChanged
    {
        private static readonly Color HiddenBackground = Color.FromArgb("#0F172A");
        private static readonly Color RevealedBackground = Color.FromArgb("#4338CA");
        private static readonly SolidColorBrush HiddenBorder = new(Color.FromArgb("#334155"));
        private static readonly SolidColorBrush RevealedBorder = new(Color.FromArgb("#818CF8"));
        private static readonly Color HiddenText = Color.FromArgb("#64748B");
        private static readonly Color RevealedText = Color.FromArgb("#FFFFFF");

        private bool _isRevealed;

        public WordTile(char character, double tileWidth, double tileFontSize = 20)
        {
            Character = character.ToString();
            TileWidth = tileWidth;
            TileFontSize = tileFontSize;
        }

        public string Character { get; }
        public double TileWidth { get; }
        public double TileFontSize { get; }

        public bool IsRevealed
        {
            get => _isRevealed;
            set
            {
                if (_isRevealed == value)
                {
                    return;
                }

                _isRevealed = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(DisplayText));
                OnPropertyChanged(nameof(BackgroundColor));
                OnPropertyChanged(nameof(BorderBrush));
                OnPropertyChanged(nameof(TextColor));
            }
        }

        public string DisplayText => _isRevealed ? Character : string.Empty;

        public Color BackgroundColor => _isRevealed ? RevealedBackground : HiddenBackground;

        public Brush BorderBrush => _isRevealed ? RevealedBorder : HiddenBorder;

        public Color TextColor => _isRevealed ? RevealedText : HiddenText;

        public event PropertyChangedEventHandler? PropertyChanged;

        private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    public sealed class LevelItem : INotifyPropertyChanged
    {
        private static readonly Color UnlockedBackground = Color.FromArgb("#1E293B");
        private static readonly Color UnlockedText = Color.FromArgb("#F8FAFC");
        private static readonly Color LockedBackground = Color.FromArgb("#0F172A");
        private static readonly Color LockedText = Color.FromArgb("#64748B");

        private int _stars;
        private bool _isUnlocked;

        public LevelItem(int number, string category)
        {
            Number = number;
            Category = category;
        }

        public int Number { get; }
        public string Category { get; }

        public int Stars
        {
            get => _stars;
            set
            {
                if (_stars == value)
                {
                    return;
                }

                _stars = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(Label));
            }
        }

        public bool IsUnlocked
        {
            get => _isUnlocked;
            set
            {
                if (_isUnlocked == value)
                {
                    return;
                }

                _isUnlocked = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(Label));
                OnPropertyChanged(nameof(BackgroundColor));
                OnPropertyChanged(nameof(TextColor));
            }
        }

        public string Label
        {
            get
            {
                if (!IsUnlocked)
                {
                    return $"Level {Number}\nLocked";
                }

                string stars = _stars > 0
                    ? new string('★', _stars) + new string('☆', 3 - _stars)
                    : "☆☆☆";

                return $"Level {Number}\n{stars}";
            }
        }

        public Color BackgroundColor => IsUnlocked ? UnlockedBackground : LockedBackground;

        public Color TextColor => IsUnlocked ? UnlockedText : LockedText;

        public event PropertyChangedEventHandler? PropertyChanged;

        private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    public sealed class CategoryItem
    {
        public CategoryItem(string name, string label, Color backgroundColor)
        {
            Name = name;
            Label = label;
            BackgroundColor = backgroundColor;
        }

        public string Name { get; }
        public string Label { get; }
        public Color BackgroundColor { get; }
    }
}
