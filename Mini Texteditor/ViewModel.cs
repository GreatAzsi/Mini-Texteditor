using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace Mini_Texteditor
{
    internal class ViewModel : ViewModelBase
    {
        private string _text;
        public string Text
        {
            get { return _text; }
            set
            {
                _text = value;
                OnPropertyChanged(nameof(Text));
                OnPropertyChanged(nameof(DisplayText));
                OnPropertyChanged(nameof(TextLength));
            }
        }
        private bool _isBold;
        public bool IsBold
        {
            get { return _isBold; }
            set
            {
                _isBold = value;
                OnPropertyChanged(nameof(IsBold));
                OnPropertyChanged(nameof(TextWeight));
            }
        }
        public FontWeight TextWeight
        {
            get { return IsBold ? FontWeights.Bold : FontWeights.Normal; }
        }
        private bool _isUpperCase;
        public bool IsUpperCase
        {
            get {
                return _isUpperCase; 
            }
            set
            {
                _isUpperCase = value;
                OnPropertyChanged(nameof(IsUpperCase));
                OnPropertyChanged(nameof(DisplayText));
            }
        }
        public string DisplayText
        {
            get { return IsUpperCase ? _text.ToUpper() : _text; }
            

        }
        private bool _isItalic;
        public bool IsItalic
        {
            get { return _isItalic; }
            set
            {
                _isItalic = value;
                OnPropertyChanged(nameof(IsItalic));
                OnPropertyChanged(nameof(TextStyle));
            }
        }
        public FontStyle TextStyle
        {
            get { return IsItalic ? FontStyles.Italic : FontStyles.Normal; }
        }
        private bool _isUnderLined;
        public bool IsUnderLined
        {
            get { return _isUnderLined; }
            set
            {
                _isUnderLined = value;
                OnPropertyChanged(nameof(IsUnderLined));
                OnPropertyChanged(nameof(TextDecoration));
            }
        }
        public TextDecorationCollection TextDecoration
        {
            get { return _isUnderLined ? TextDecorations.Underline : null; }
        }
        private string _backgroundColor = "White";
        public string BackgroundColor
        {
            get { return _backgroundColor; }
            set
            {
                _backgroundColor = value;
                OnPropertyChanged(nameof(BackgroundColor));
            }
        }
        private string _textColor = "Black";
        public string TextColor
        {
            get { return _textColor; }
            set
            {
                _textColor = value;
                OnPropertyChanged(nameof(TextColor));
            }
        }
        private int _fontSize = 12;
        public int FontSize
        {
            get { return _fontSize; }
            set
            {
                _fontSize = value;
                OnPropertyChanged(nameof(FontSize));
            }
        }
        public int TextLength
        {
            get { return _text == null ? 0 : _text.Length; }
        }
    }
}
