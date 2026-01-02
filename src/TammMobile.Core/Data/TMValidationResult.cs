using TammMobile.Resources;
using Terranova.CrossPlatform.Mobile.Core.Data;

namespace TammMobile.Core.Data;

public class TMValidationResult : TrnValidationResult
{
    private TrnValidationStatus _status;

    public TMValidationResult()
        : this(TrnValidationStatus.None, null, null, false)
    {
    }

    public TMValidationResult(TrnValidationStatus status, string message)
        : this(status, message, null, false)
    {
    }

    public TMValidationResult(TrnValidationStatus status, string message, string label)
        : this(status, message, label, false)
    {
    }

    public TMValidationResult(TrnValidationStatus status, string message, string label, bool useAsWarning)
    {
        Status = status;
        Message = message;
        Label = label;
        UseAsWarning = useAsWarning;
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
                        Message = "General_MessageSelectionMandatory".GetClientResource();
                        break;

                    case TrnValidationStatus.Unknown:
                        Message = "Unknown".GetClientResource();
                        break;

                    case TrnValidationStatus.Warning:
                        Message = "WARNINGTheValueEnteredIsDifferentFromThatSeenInTheDevice".GetClientResource();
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
