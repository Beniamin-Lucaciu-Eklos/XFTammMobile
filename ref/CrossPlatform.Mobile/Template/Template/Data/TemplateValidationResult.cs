using Terranova.CrossPlatform.Mobile.Core.Data;

namespace Terranova.CrossPlatform.Mobile.Template.Data
{
    public class TemplateValidationResult : TrnValidationResult
    {
        private TrnValidationStatus _status;

        public TemplateValidationResult()
            : this(TrnValidationStatus.None, null, null)
        {
        }

        public TemplateValidationResult(TrnValidationStatus status, string message)
            : this(status, message, null)
        {
        }

        public TemplateValidationResult(TrnValidationStatus status, string message, string label)
        {
            Status = status;
            Message = message;
            Label = label;
        }

        public override TrnValidationStatus Status
        {
            get => _status;
            set
            {
                if (_status != value)
                {
                    _status = value;
                    switch (_status)
                    {
                        case TrnValidationStatus.Mandatory:
                            Message = "No selection";
                            break;

                        case TrnValidationStatus.Unknown:
                            Message = "Unknown";
                            break;

                        case TrnValidationStatus.Warning:
                            Message = "Warning";
                            break;

                        case TrnValidationStatus.Different:
                            break;

                        case TrnValidationStatus.Ok:
                            break;

                        case TrnValidationStatus.Error:
                            break;

                        case TrnValidationStatus.None:
                            return;
                    }
                }
            }
        }
    }
}
