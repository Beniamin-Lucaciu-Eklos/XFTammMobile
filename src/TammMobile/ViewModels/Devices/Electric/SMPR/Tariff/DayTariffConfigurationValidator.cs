using System;
using System.Collections.Generic;
using System.Linq;
using TammMobile.Comm.Enel.SMPR;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.Tamm.Abstractions.V1.Commands.Tariff;

namespace TammMobile.ViewModels.Devices.Electric.SMPR.Tariff
{
    public class DayTariffConfigurationValidator
    {
        private static readonly List<int> DefaultValidCodes = new List<int>() { 1, 2, 3, 4, 5, 6 };
        private static readonly List<int> DefaultAllowedEndTimeMinutes = new List<int>() { 0, 15, 30, 45 };

        public const int MaxTariffConfigurationsCount = 10;

        public DayTariffConfigurationValidator(IEnumerable<SMPRTariffConfigurationViewModel> tariffConfigurations, Func<bool> isMandatory)
        {
            TariffConfigurations = tariffConfigurations;
            IsMandatory = isMandatory;
        }

        //public void RaiseCanAddConfigurationChanged(bool canAdd)
        //{
        //    CanAddConfigurationChanged?.Invoke(canAdd);
        //}

        public bool IsCodeValid(string code)
        {
            if (code.IsNullOrEmpty() && !IsMandatory())
                return true;

            var intCode = code.TryParseAsInt();
            return ValidCodes.Any(x => x == intCode);
        }

        public bool IsEndTimeValid(TimeSpan? endTime)
        {
            if (endTime is null)
            {
                return !IsMandatory();
            }
            else
            {
                return AllowedEndTimeMinutes.Any(x => x == endTime.Value.Minutes);
            }
        }

        public TimeSpan? NormalizeEndTime(TimeSpan? endTime)
        {
            bool isToBeNormalized = endTime.HHmmOnly() == TariffConfigurationV1.DefaultMdmTariffMidnight.HHmmOnly();
            return isToBeNormalized ? SMPRConstants.DefaultTariffMidnight : endTime;
        }

        //TMBL 0 Tariff CanAddTariffConfiguration
        public bool CanAddTariffConfiguration()
        {
            return CanAddTariffConfiguration(TariffConfigurations.LastOrDefault());
        }

        public bool CanAddTariffConfiguration(SMPRTariffConfigurationViewModel vmTariffConfiguration)
        {
            return TariffConfigurations.Count() < MaxTariffConfigurationsCount
                    && (!vmTariffConfiguration?.IsNull ?? true)
                    || vmTariffConfiguration?.EndTime is not null
                    && vmTariffConfiguration?.EndTime != TimeSpan.Zero;
        }

        public bool CanRemoveConfiguration(SMPRTariffConfigurationViewModel vmTariffConfiguration)
        {
            return TariffConfigurations.Count() > 1;
        }

        public IEnumerable<int> ValidCodes => DefaultValidCodes;

        public IEnumerable<int> AllowedEndTimeMinutes => DefaultAllowedEndTimeMinutes;

        private IEnumerable<SMPRTariffConfigurationViewModel> TariffConfigurations { get; set; }

        public Func<bool> IsMandatory { get; private set; }
    }
}
