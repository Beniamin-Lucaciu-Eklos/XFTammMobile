//using TammMobile.Contracts.IValue;
//using System.Drawing;
//using TammMobile.Core;

//namespace TammMobile.Common.IValue
//{
//    public abstract class ValueInfoBehaviorBase : ValueInfoNotifierBase, IValueInfoBehavior
//    {
//        private static readonly Color NullColor = Color.Transparent;

//        public ValueInfoBehaviorBase(IValueInfo property)
//            : base(property.PropertyName)
//        {
//            using (MaskChanges())
//            {
//                Property = property;
//                Clear();
//            }
//        }

//        public virtual void Update()
//        {
//        }

//        public void SetValuesFrom(IValueInfoBehavior other)
//        {
//            if (other != null)
//            {
//                Description = other.Description;
//                Background = other.Background;
//                Foreground = other.Foreground;
//                ErrorMessage = other.ErrorMessage;
//                ErrorSymbol = other.ErrorSymbol;
//                ToolTip = other.ToolTip;
//                ErrorForeground = other.ErrorForeground;
//                ErrorBackground = other.ErrorBackground;
//                ErrorBackgroundImage = other.ErrorBackgroundImage;
//                Visibility = other.Visibility;
//            }
//        }

//        public void Clear()
//        {
//            using (MaskChanges())
//            {
//                Description = null;
//                Background = Color.White;
//                Foreground = Color.Black;
//                ErrorMessage = null;
//                ErrorSymbol = null;
//                ToolTip = null;
//                ErrorForeground = NullColor;
//                ErrorBackground = NullColor;
//                ErrorBackgroundImage = null;
//                Visibility = true;
//            }

//            OnPropertyChanged();
//        }

//        public IValueInfo Property { get; private set; }

//        public bool ApplyAlways { get; set; }

//        public bool IsEarlyBehavior { get; set; }

//        private string _text;
//        public string Description
//        {
//            get { return _text; }
//            set
//            {
//                if (_text != value)
//                {
//                    _text = value;
//                    OnPropertyChanged(() => Description);
//                }
//            }
//        }

//        private int _maxLength;
//        public int MaxLength
//        {
//            get { return _maxLength; }
//            set
//            {
//                if (_maxLength != value)
//                {
//                    _maxLength = value;
//                    OnPropertyChanged(() => MaxLength);
//                }
//            }
//        }

//        private Color _background;
//        public Color Background
//        {
//            get { return _background; }
//            set
//            {
//                if (_background != value)
//                {
//                    _background = value;
//                    OnPropertyChanged(() => Background);
//                }
//            }
//        }

//        private Color _foreground;
//        public Color Foreground
//        {
//            get { return _foreground; }
//            set
//            {
//                if (_foreground != value)
//                {
//                    _foreground = value;
//                    OnPropertyChanged(() => Foreground);
//                }
//            }
//        }

//        private string _errorMessage;
//        public string ErrorMessage
//        {
//            get { return _errorMessage; }
//            set
//            {
//                if (_errorMessage != value)
//                {
//                    _errorMessage = value;
//                    OnPropertyChanged(() => ErrorMessage);
//                }
//            }
//        }

//        private string _errorSymbol;
//        public string ErrorSymbol
//        {
//            get { return _errorSymbol; }
//            set
//            {
//                if (_errorSymbol != value)
//                {
//                    _errorSymbol = value;
//                    OnPropertyChanged(() => ErrorSymbol);
//                }
//            }
//        }

//        private Color _errorBackground;
//        public Color ErrorBackground
//        {
//            get { return _errorBackground; }
//            set
//            {
//                if (_errorBackground != value)
//                {
//                    _errorBackground = value;
//                    OnPropertyChanged(() => ErrorBackground);
//                }
//            }
//        }

//        private Color _errorForeground;
//        public Color ErrorForeground
//        {
//            get { return _errorForeground; }
//            set
//            {
//                if (_errorForeground != value)
//                {
//                    _errorForeground = value;
//                    OnPropertyChanged(() => ErrorForeground);
//                }
//            }
//        }

//        private string _errorBackgroundImage;
//        public string ErrorBackgroundImage
//        {
//            get { return _errorBackgroundImage; }
//            set
//            {
//                if (_errorBackgroundImage != value)
//                {
//                    _errorBackgroundImage = value;
//                    OnPropertyChanged(() => ErrorBackgroundImage);
//                }
//            }
//        }

//        private bool _visibility;
//        public bool Visibility
//        {
//            get { return _visibility; }
//            set
//            {
//                if (_visibility != value)
//                {
//                    _visibility = value;
//                    OnPropertyChanged(() => Visibility);
//                }
//            }
//        }

//        private string _toolTip;
//        public string ToolTip
//        {
//            get
//            {
//                return _toolTip;
//            }
//            set
//            {
//                if (_toolTip != value)
//                {
//                    _toolTip = value;
//                    OnPropertyChanged(() => ToolTip);
//                }
//            }
//        }
//    }
//}
