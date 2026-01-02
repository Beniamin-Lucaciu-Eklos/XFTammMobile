using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TammMobile.Core.Devices;
using TammMobile.Core.Devices.Models;
using TammMobile.Core.Security;
using TammMobile.Core.Services.Configuration;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using Terranova.CrossPlatform.Mobile.Core.Users;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.WorkOrders;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;

namespace TammMobile.Core.App;

public partial class AppToApp
{
    public AppToApp(ITMApplication application)
    {
        Application = application;
    }

    private ITMApplication Application { get; }

    public AppToAppIncomingData IncomingData => Application.PlatformService.IncomingData;

    public string CompanyId { get; private set; }

    public string SpecifiedSerialNumber { get; private set; }

    public bool HasSpecifiedSerialNumber { get { return !SpecifiedSerialNumber.IsNullOrWhiteSpace(); } }

    public bool IsSerialNumberExpected(string serialNumber)
    {
        bool isSerialNumberExpected = !HasSpecifiedSerialNumber
                                        || (!serialNumber.IsNullOrWhiteSpace()
                                            && serialNumber.Length >= 6
                                            && SpecifiedSerialNumber.Contains(serialNumber));
        return isSerialNumberExpected;
    }

    public DeviceModelKind SpecifiedModelKind { get; internal set; }

    public bool HasSpecifiedModel => SpecifiedModelKind != DeviceModelKind.Undefined;

    public bool CanChangeDevice => !HasSpecifiedSerialNumber && !HasSpecifiedModel;

    //TMBL TODO
    public bool AreActivitiesSupportedByModel(IDeviceModel model)
    {
        bool areSupported = true;

        //if (model is not null && WorkOrder is not null)
        //{
        //    areSupported = WorkOrder.Activities.All(x => model.Supports(x.Code));
        //}

        return areSupported;
    }

    public async Task<AppToAppExecutionResult> LoginAsync(ILoginUnitOfWork uowLogin, CancellationToken cancellationToken)
    {
        AppToAppExecutionResult result;
        try
        {
            result = await TryAndLoadExternalCompanyIdAsync(uowLogin, cancellationToken).ConfigureAwait(false);
            if (result != AppToAppExecutionResult.Executed)
            {
                var errorMessage = $"Invalid ExternalCompanyId: {IncomingData.ExternalCompanyId}";
                uowLogin.Logger.WriteError(new TrnUnauthorizedResourceException(uowLogin.Resources, errorMessage, errorMessage));
                return result;
            }

            var dbUser = await uowLogin.LoadUserAsync(IncomingData.UserName, CompanyId, cancellationToken).ConfigureAwait(false);

            if (dbUser is null)
            {
                var errorMessage = $"User never signed in: {IncomingData.UserName}, {CompanyId}";
                uowLogin.Logger.WriteError(new TrnUnauthorizeException(uowLogin.Resources, errorMessage, errorMessage));
                return AppToAppExecutionResult.WrongCredentials;
            }

            TrnTaskOutcome<ITrnMobileUser> loginResult;

            loginResult = await uowLogin.LoginAsync(IncomingData.UserName, IncomingData.Password, CompanyId, dbUser.AuthenticationKind, cancellationToken)
                                        .ConfigureAwait(false);

            if (!loginResult.IsSuccess)
            {
                TrnAuthenticationKind authenticationKind = dbUser.AuthenticationKind == TrnAuthenticationKind.Form
                                                            ? TrnAuthenticationKind.ActiveDirectory
                                                            : TrnAuthenticationKind.Form;

                loginResult = await uowLogin.LoginAsync(IncomingData.UserName, IncomingData.Password, CompanyId, authenticationKind, cancellationToken)
                                            .ConfigureAwait(false);
                if (!loginResult.IsSuccess)
                {
                    var errorMessage = $"Wrong credentials: {IncomingData.UserName}, {CompanyId}";
                    uowLogin.Logger.WriteError(new TrnUnauthorizeException(uowLogin.Resources, errorMessage, errorMessage, errorMessage));
                    return AppToAppExecutionResult.WrongCredentials;
                }
            }

            var checkResult = await uowLogin.CheckOnLineLicenseAndSynchLocalAsync(cancellationToken).ConfigureAwait(false);

            if (checkResult.Status != ConfigurationCheckStatus.ConfigurationDone)
            {
                return AppToAppExecutionResult.AbsentTAMMMobileLicense;
            }
        }
        catch (Exception ex)
        {
            uowLogin.Logger.WriteError(ex);
            result = AppToAppExecutionResult.UnexpectedErrorInTheApplication;
        }

        return result;
    }

    private async Task<AppToAppExecutionResult> TryAndLoadExternalCompanyIdAsync(IConfigurationUnitOfWork uowConfiguration, CancellationToken cancellationToken)
    {
        try
        {
            CompanyId = null;

            var dbCompany = await uowConfiguration.LoadCompanyByExternalIdAsync(IncomingData.ExternalCompanyId, cancellationToken).ConfigureAwait(false);
            if (dbCompany is null)
                return AppToAppExecutionResult.WrongCredentials;

            CompanyId = dbCompany.Id;
            return AppToAppExecutionResult.Executed;
        }
        catch (Exception ex)
        {
            uowConfiguration.Logger.WriteError(ex);
            return AppToAppExecutionResult.UnexpectedErrorInTheApplication;
        }
    }

    public void BuildOutcome(ITMContext context)
    {
        try
        {
            Application.PlatformService.SetOutcomingData(BuildOutcome(IncomingData, context));

            //HARDCODED
            //UnitOfWork.Context.Stage.Device = new EnelDevice("08T4E5A7414012829") { K2 = "fzdP2Nt3qxWhEqBFhZPce5Tcoea7mHfJIXcaXs2lTHg2AG/aZqIK/Ujy8KThozcKt5KwVLHQgg/j3dq9xHysd4q1jmoPPZBA20y9nTBvYiLe/Cua6S+LEK8Q/f8J35JKkVrsI242rh00xY1Kni5MLUPfdZ66kAE67Vp7y8xgBk0O9x1GthErQsheFm2GLKmuVfbqDsA3LyPjNd45EIFqlhGKOdoeRjs8kaYeOqO1JSY0fWtD4+Ia/CDris3e79jq5GMN2LbMCWcxjLniNARPFV2FVEzBr6LCm6u8uAd3GTL5Povz7GS1QxkbHCr+2v74fbNsEieVIYOLoXRhASX/9g==" };
            //GROSSETO:
            //UnitOfWork.Context.Stage.Device = new EnelDevice("09T4E5A7414211271") { K2 = "GL0lHj6EHN1OoN3bbXQ1CVaX4AEQJKglHz6cPbDW8KJ0OjGBIqrpeTVjcKKjc/t44gwBmC1PzdlIwp/xdcR5teJm/WAUlITVxScZayx5iugkkPsS4WQRrYNtMqVkuKXZlASRVZe5XBBK924BZ7DHOh4XdE1YmVWUQ8xH2NSq8YxTfc2+CuRJKAEVuPlH+C+Ntpl8dGAJNvsn1z5Jg5SHZaMRNTCJXSsUJFe6a6I/4K1jkkuhm9vyFbDUqBmYJv8l/bob1z7Yk0Buz/5Vg5NUMy/8ggqO4U32Jur7p3Dd5UxO24I2vi2BYeG73I28gzmqz1ieQuH0miLM7RYDjob1Eg==" };
        }
        catch (Exception ex)
        {
            context.Logger.WriteError(ex);
            throw;
        }
    }

    public static AppToAppOutcomingData BuildOutcome(AppToAppIncomingData incoming, ITMContext context)
    {
        try
        {
            var outcoming = AppToAppOutcomingData.Create(context);

            string serialNumber = null;

            var activities = new List<TammMobileActivityOutcomeV1>();

            if (incoming.WorkOrder.Code == MdmWorkOrderCode.Installation)
            {
                serialNumber = incoming.SerialNumber;
                activities.Add(new TammMobileActivityOutcomeV1() { ActivityCode = MdmCommandCode.Installation });
            }
            else if (incoming.WorkOrder.Code == MdmWorkOrderCode.Removal)
            {
                serialNumber = incoming.WorkOrder.Device?.SerialNumber;
                activities.Add(new TammMobileActivityOutcomeV1() { ActivityCode = MdmCommandCode.Removal });
            }
            else if (incoming.WorkOrder.Code == MdmWorkOrderCode.Substitution
                    || incoming.WorkOrder.Code == MdmWorkOrderCode.SubstitutionWithoutReprogramming
                    || incoming.WorkOrder.Code == MdmWorkOrderCode.Shifting)
            {
                if (incoming.ActivityCode == MdmCommandCode.Installation)
                {
                    serialNumber = incoming.SerialNumber;
                    activities.Add(new TammMobileActivityOutcomeV1() { ActivityCode = MdmCommandCode.Installation });
                }
                else if (incoming.ActivityCode == MdmCommandCode.Removal)
                {
                    serialNumber = incoming.WorkOrder.Device?.SerialNumber;
                    activities.Add(new TammMobileActivityOutcomeV1() { ActivityCode = MdmCommandCode.Removal });
                }
                else
                {
                    activities.Add(new TammMobileActivityOutcomeV1() { ActivityCode = MdmCommandCode.Removal });
                    activities.Add(new TammMobileActivityOutcomeV1() { ActivityCode = MdmCommandCode.Installation });
                }
            }
            else if (incoming.WorkOrder.Code == MdmWorkOrderCode.EmergencySubstitution || incoming.WorkOrder.Code == MdmWorkOrderCode.EmergencyInstallation)
            {
                serialNumber = incoming.SerialNumber;
                activities.Add(new TammMobileActivityOutcomeV1() { ActivityCode = MdmCommandCode.Installation });
            }
            else if (incoming.WorkOrder.Code == MdmWorkOrderCode.SupplyActivation)
            {
                serialNumber = incoming.WorkOrder.Device?.SerialNumber;
                activities.Add(new TammMobileActivityOutcomeV1() { ActivityCode = MdmCommandCode.SupplyActivation });
            }
            else if (incoming.WorkOrder.Code == MdmWorkOrderCode.DeviceReprogramming)
            {
                serialNumber = incoming.WorkOrder.Device?.SerialNumber;
                activities.Add(new TammMobileActivityOutcomeV1() { ActivityCode = incoming.WorkOrder.ActivityCodes?.FirstOrDefault() });
            }
            else if (incoming.WorkOrder.Code == MdmWorkOrderCode.SupplyActivationPostArrearage)
            {
                serialNumber = incoming.WorkOrder.Device?.SerialNumber;
                activities.Add(new TammMobileActivityOutcomeV1() { ActivityCode = MdmCommandCode.SupplyActivationPostArrearage });
            }
            else if (incoming.WorkOrder.Code == MdmWorkOrderCode.SupplyDisconnection)
            {
                serialNumber = incoming.WorkOrder.Device?.SerialNumber;
                activities.Add(new TammMobileActivityOutcomeV1() { ActivityCode = MdmCommandCode.SupplyDisconnection });
            }
            else if (incoming.WorkOrder.Code == MdmWorkOrderCode.SupplyDisconnectionForArrearage)
            {
                serialNumber = incoming.WorkOrder.Device?.SerialNumber;
                activities.Add(new TammMobileActivityOutcomeV1() { ActivityCode = MdmCommandCode.SupplyDisconnectionForArrearage });
            }
            else if (incoming.WorkOrder.Code == MdmWorkOrderCode.ContractDataVariations)
            {
                serialNumber = incoming.WorkOrder.Device?.SerialNumber;
                activities.Add(new TammMobileActivityOutcomeV1() { ActivityCode = MdmCommandCode.ContractDataVariations });
            }
            else if (incoming.WorkOrder.Code == MdmWorkOrderCode.SupplyReductionForArrearage)
            {
                serialNumber = incoming.WorkOrder.Device?.SerialNumber;
                activities.Add(new TammMobileActivityOutcomeV1() { ActivityCode = MdmCommandCode.SupplyReductionForArrearage });
            }
            else if (incoming.WorkOrder.Code == MdmWorkOrderCode.DataReading)
            {
                serialNumber = incoming.WorkOrder.Device?.SerialNumber;
                activities.Add(new TammMobileActivityOutcomeV1() { ActivityCode = MdmCommandCode.TotalizersReading });
            }
            else if (incoming.WorkOrder.Code == MdmWorkOrderCode.AccountTransfer)
            {
                serialNumber = incoming.WorkOrder.Device?.SerialNumber;
                activities.Add(new TammMobileActivityOutcomeV1() { ActivityCode = MdmCommandCode.AccountTransfer });
            }
            else
                throw new NotImplementedException($"Unknown WorkOrder Code:{incoming.WorkOrder.Code}");

            outcoming.Activities = activities;

            return outcoming;
        }
        catch (Exception ex)
        {
            context.Logger.WriteError(ex);
            throw;
        }
    }
}