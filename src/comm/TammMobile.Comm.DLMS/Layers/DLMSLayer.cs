using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using TammMobile.Comm.Dlms.Helpers;
using TammMobile.Core;
using TammMobile.Core.Comm;
using TammMobile.Core.Devices;
using TammMobile.Core.Devices.Comm;
using TammMobile.Core.Devices.Models;
using TammMobile.Core.Devices.Models.Helpers;
using TammMobile.Core.Diagnostics;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Diagnostics;
using Tsm;
using Tsm.Dlms;
using Tsm.Dlms.Security;
using Tsm.Dlms.Type;
using Tsm.Llc;

namespace TammMobile.Comm.Dlms.Layers
{
    public class DLMSLayer : ConnectableLayer<IDLMSIdentityData, DLMSSettings>, IDLMSLayer
    {
        private DlmsChannel _dlmsChannel;

        private static readonly byte[] LocalSystemTitleForPublicMeterItaliaEFEG4 = new byte[8] { 0x0, 0x0, 0x0, 0x0, 0x0, 0x0, 0x0, 0x0 };


        public DLMSLayer(IDLMSIdentityData identityData, DLMSSettings settings, IPhysicalLayer physicalLayer, ITrnLogger logger)
            : base(identityData, settings, physicalLayer, logger)
        {
        }

        public async Task ConnectAsync(LlcChannel llcChannel, CancellationToken cancellationToken)
        {
            using var trace = Logger.WriteTraceMethodExecution(b => b.AddTag(TMLogTag.DeviceCommFlow));

            try
            {
                await CommHelper.ConnectRetryAsync(async ct =>
                {
                    await DisconnectAsync(true, ct).ConfigureAwait(false);

                    switch (Settings.Hdlc.AssociationKind)
                    {
                        case DeviceAssociationKind.Public:
                            _dlmsChannel = await ConnectForPublicAsync(llcChannel, ct)
                                                    .ConfigureAwait(false);
                            break;

                        case DeviceAssociationKind.InstallerMaintainer:
                        case DeviceAssociationKind.InstallerMaintainerForFirmwareUpdate:
                            _dlmsChannel = await ConnectForInstallerMaintainerAsync(llcChannel, ct)
                                                    .ConfigureAwait(false);
                            break;

                        case DeviceAssociationKind.Management:
                        case DeviceAssociationKind.ManagementLls:
                        case DeviceAssociationKind.ManagementForFirmwareUpdate:
                            _dlmsChannel = await ConnectForManagementAsync(llcChannel, ct)
                                                    .ConfigureAwait(false);
                            break;

                        case DeviceAssociationKind.Broadcasting:
                            _dlmsChannel = await ConnectForBroadcastingAsync(llcChannel, ct)
                                                    .ConfigureAwait(false);
                            break;

                        default:
                            throw new NotImplementedException($"{nameof(DeviceAssociationKind)}: {Settings.Hdlc.AssociationKind}");
                    }
                },
                Settings.Retries, IdentityData.Model.CommParameters.FirstHdlcConnectionTimeout, cancellationToken).ConfigureAwait(false);
            }
            catch (Exception ex) when (ex.IsDeviceTimeoutException())
            {
                Logger.WriteError(ex);

                await DisconnectAsync(true, cancellationToken).ConfigureAwait(false);

                throw new DeviceAuthenticationFailException(ex);
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex);

                await DisconnectAsync(true, cancellationToken).ConfigureAwait(false);

                throw;
            }
        }

        private async Task<DlmsChannel> ConnectForPublicAsync(ILowerLayer lowerLayer, CancellationToken cancellationToken)
        {
            DlmsChannel channel;
            IDlmsSecurityMaterial securityMaterial;
            DlmsNuance modelNuance = IdentityData.Model.CommParameters.SkipReleaseAssociation ? DlmsNuance.DoNotSendRelease : DlmsNuance.None;
            ushort maxPDU = ComputeMaxPDU(IdentityData.Model.ProtocolVersion, Settings);

            switch (IdentityData.Model.ProtocolVersion)
            {
                case ProtocolVersion.DLMS_LLSCP_ACTARIS:
                    {
                        channel = await new DlmsBuilder.NoSecurity()
                        {
                            Conformance = DlmsConformance.Get | DlmsConformance.Set | DlmsConformance.Select
                                            | DlmsConformance.Exec | DlmsConformance.MultipleReferences
                                            | DlmsConformance.BlockTransferOnGet,
                            TxMaxPDUSize = maxPDU,
                            TimeoutMS = Settings.ResponseTimeout.ToUIntMilliseconds(),
                        }
                        .ConnectAsync(lowerLayer, null, cancellationToken)
                        .ConfigureAwait(false);
                    }
                    break;

                case ProtocolVersion.DLMS_UNITS_IM_TIESSE:
                    {
                        channel = await new DlmsBuilder.NoSecurity()
                        {
                            Conformance = DlmsConformance.Get | DlmsConformance.BlockTransferOnGet
                                        | DlmsConformance.MultipleReferences | DlmsConformance.Select,
                            Nuance = modelNuance,
                            TxMaxPDUSize = maxPDU,
                            UseShortName = IdentityData.Model.SupportsShortName,
                            TimeoutMS = Settings.ResponseTimeout.ToUIntMilliseconds(),
                        }
                        .ConnectAsync(lowerLayer, null, cancellationToken)
                        .ConfigureAwait(false);
                    }
                    break;

                case ProtocolVersion.DLMS_LLSCP_ITRON_GALLUS:
                    {
                        securityMaterial = new DlmsNoneSecurityMaterial(Units11291.SystemTitle.InstallerMaintainer);

                        channel = await new DlmsBuilder.NoSecurity()
                        {
                            Conformance = DlmsConformance.Get,
                            TxMaxPDUSize = maxPDU,
                            TimeoutMS = Settings.ResponseTimeout.ToUIntMilliseconds(),
                            WaitForCloseDuringDispose = true
                        }
                        .ConnectAsync(lowerLayer, securityMaterial, cancellationToken)
                        .ConfigureAwait(false);
                    }
                    break;

                case ProtocolVersion.DLMS_UNITS_IM_METERITALIA:
                case ProtocolVersion.DLMS_UNITS_MG_SICONIA:
                    {
                        securityMaterial = new DlmsNoneSecurityMaterial(Units11291.SystemTitle.InstallerMaintainer);

                        channel = await new DlmsBuilder.NoSecurity()
                        {
                            Conformance = DlmsConformance.Get,
                            Nuance = DlmsNuance.OmitHlsServerAuth,
                            TxMaxPDUSize = maxPDU,
                            TimeoutMS = Settings.ResponseTimeout.ToUIntMilliseconds()
                        }
                        .ConnectAsync(lowerLayer, securityMaterial, cancellationToken)
                        .ConfigureAwait(false);
                    }
                    break;

                case ProtocolVersion.DLMS_UNITS_MG_METERSIT:
                    {
                        securityMaterial = new DlmsNoneSecurityMaterial(Units11291.SystemTitle.InstallerMaintainer);

                        channel = await new DlmsBuilder.NoSecurity()
                        {
                            Conformance = DlmsConformance.Get | DlmsConformance.Select | DlmsConformance.MultipleReferences,
                            Nuance = modelNuance,
                            TxMaxPDUSize = maxPDU,
                            TimeoutMS = Settings.ResponseTimeout.ToUIntMilliseconds()
                        }
                        .ConnectAsync(lowerLayer, securityMaterial, cancellationToken)
                        .ConfigureAwait(false);
                    }
                    break;

                case ProtocolVersion.DLMS_UNITS_MG_WATERTECH:
                    {
                        securityMaterial = new DlmsNoneSecurityMaterial(Units11291.SystemTitle.InstallerMaintainer);

                        channel = await new DlmsBuilder.NoSecurity()
                        {
                            Conformance = DlmsConformance.Get | DlmsConformance.Select | DlmsConformance.MultipleReferences,
                            TxMaxPDUSize = maxPDU,
                            TimeoutMS = Settings.ResponseTimeout.ToUIntMilliseconds(),
                            Nuance = DlmsNuance.DoNotSendRelease
                        }
                        .ConnectAsync(lowerLayer, securityMaterial, cancellationToken)
                        .ConfigureAwait(false);
                    }
                    break;

                case ProtocolVersion.DLMS_UNITS_MG_AEM:
                    {
                        securityMaterial = new DlmsNoneSecurityMaterial(Units11291.SystemTitle.InstallerMaintainer);

                        channel = await new DlmsBuilder.Lls(Encoding.ASCII.GetBytes("00000000"))
                        {
                            Conformance = DlmsConformance.Get,
                            TxMaxPDUSize = ushort.MaxValue,
                            TimeoutMS = Settings.ResponseTimeout.ToUIntMilliseconds(),
                            WaitForCloseDuringDispose = true
                        }
                        .ConnectAsync(lowerLayer, securityMaterial, cancellationToken)
                        .ConfigureAwait(false);
                    }
                    break;

                case ProtocolVersion.DLMS_UNITS_MG_ZENNER:
                    {
                        securityMaterial = new DlmsNoneSecurityMaterial(null);

                        channel = await new DlmsBuilder.NoSecurity()
                        {
                            Conformance = DlmsConformance.Get | DlmsConformance.Select | DlmsConformance.MultipleReferences,
                            Nuance = modelNuance,
                            TxMaxPDUSize = maxPDU,
                            UseShortName = IdentityData.Model.SupportsShortName,
                            TimeoutMS = Settings.ResponseTimeout.ToUIntMilliseconds()
                        }
                        .ConnectAsync(lowerLayer, securityMaterial, cancellationToken)
                        .ConfigureAwait(false);
                    }
                    break;

                case ProtocolVersion.DLMS_LLSCP_LANDISGYR:
                    {
                        channel = await new DlmsBuilder.NoSecurity()
                        {
                            Conformance = DlmsConformance.Read | DlmsConformance.Write | DlmsConformance.ParameterizedAccess | DlmsConformance.BlockTransferOnGet,
                            Nuance = modelNuance | DlmsNuance.PreserveAllUserInformation,
                            TxMaxPDUSize = maxPDU,
                            UseShortName = IdentityData.Model.SupportsShortName,
                            TimeoutMS = Settings.ResponseTimeout.ToUIntMilliseconds()
                        }
                    .ConnectAsync(lowerLayer, null, cancellationToken)
                    .ConfigureAwait(false);
                    }
                    break;

                case ProtocolVersion.DLMS_UNITS_IM_SSM_ICON_250_LTE:
                    {
                        channel = await new DlmsBuilder.NoSecurity()
                        {
                            Conformance = DlmsConformance.Get | DlmsConformance.Select | DlmsConformance.MultipleReferences,
                            Nuance = modelNuance,
                            TxMaxPDUSize = maxPDU,
                            UseShortName = IdentityData.Model.SupportsShortName,
                            TimeoutMS = Settings.ResponseTimeout.ToUIntMilliseconds()
                        }
                        .ConnectAsync(lowerLayer, null, cancellationToken)
                        .ConfigureAwait(false);
                    }
                    break;

                case ProtocolVersion.DLMS_LLSCP_ITRON_CORUS:
                    {
                        securityMaterial = new DlmsNoneSecurityMaterial(Units11291.SystemTitle.InstallerMaintainer);
                        channel = await new DlmsBuilder.Lls(Encoding.ASCII.GetBytes(KnownDeviceModels.ItronCorusDefaultPWD))
                        {
                            Conformance = DlmsConformance.Get | DlmsConformance.Set | DlmsConformance.Exec | DlmsConformance.BlockTransferOnGet,
                            TxMaxPDUSize = ushort.MaxValue,
                            Nuance = DlmsNuance.OmitServerMessageIdCheck | DlmsNuance.OmitLastBlockBitCheck | DlmsNuance.IgnoreReleaseResponse,
                            TimeoutMS = Settings.ResponseTimeout.ToUIntMilliseconds()
                        }
                        .ConnectAsync(lowerLayer, securityMaterial, cancellationToken)
                        .ConfigureAwait(false);
                    }
                    break;

                case ProtocolVersion.DLMS_LLSCP_ITRON_GALLUS_NET:
                    {
                        securityMaterial = new DlmsNoneSecurityMaterial(Units11291.SystemTitle.InstallerMaintainer);
                        channel = await new DlmsBuilder.NoSecurity()
                        {
                            Conformance = DlmsConformance.Get | DlmsConformance.Select | DlmsConformance.MultipleReferences,
                            TxMaxPDUSize = ushort.MaxValue,
                            TimeoutMS = Settings.ResponseTimeout.ToUIntMilliseconds()
                        }
                        .ConnectAsync(lowerLayer, securityMaterial, cancellationToken)
                        .ConfigureAwait(false);
                    }
                    break;

                default:
                    {
                        securityMaterial = new DlmsNoneSecurityMaterial(Units11291.SystemTitle.InstallerMaintainer);

                        channel = await new DlmsBuilder.NoSecurity()
                        {
                            Conformance = DlmsConformance.Get | DlmsConformance.Select | DlmsConformance.MultipleReferences,
                            Nuance = modelNuance,
                            TxMaxPDUSize = maxPDU,
                            TimeoutMS = Settings.ResponseTimeout.ToUIntMilliseconds()
                        }
                        .ConnectAsync(lowerLayer, securityMaterial, cancellationToken)
                        .ConfigureAwait(false);
                    }
                    break;
            }

            return channel;
        }

        private async Task<DlmsChannel> ConnectForInstallerMaintainerAsync(ILowerLayer lowerLayer, CancellationToken cancellationToken)
        {
            DlmsChannel channel;
            DlmsConformance conformance;
            DlmsNuance modelNuance = IdentityData.Model.CommParameters.SkipReleaseAssociation ? DlmsNuance.DoNotSendRelease : DlmsNuance.None;
            ushort maxPDU = ComputeMaxPDU(IdentityData.Model.ProtocolVersion, Settings);
            uint imFrameCounter;

            if (IdentityData.IsIMFrameCounterSupported)
            {
                IdentityData.IMFrameCounter.SetValue(IdentityData.IMFrameCounter.Value + 1 + IdentityData.FrameCounterShift);
                imFrameCounter = IdentityData.IMFrameCounter.Value;
            }
            else
                imFrameCounter = 1;

            var securityMaterialFlags = DlmsSecurityMaterialFlags.ShowKeyType | DlmsSecurityMaterialFlags.ShowServiceType;

            Func<IEnumerable<byte>, DlmsSecurityMaterialFlags, DlmsAesGcm128SecurityMaterial> buildUniTSSecurityMaterial = (key, flags) =>
            {
                byte[] byKey = key.ToArray();
                return new DlmsAesGcm128SecurityMaterial(byKey,
                                                         byKey,
                                                         flags,
                                                         Units11291.SystemTitle.InstallerMaintainer,
                                                         IdentityData.Ldn.SystemTitle.ToArray(),
                                                         imFrameCounter, imFrameCounter, 0,
                                                         DlmsSecuritySuiteFeatures.Authentication | DlmsSecuritySuiteFeatures.Encryption);
            };

            switch (IdentityData.Model.ProtocolVersion)
            {
                case ProtocolVersion.DLMS_UNITS_IM_METERITALIA:
                    conformance = DlmsConformance.Get
                                    | DlmsConformance.Set
                                    | DlmsConformance.Exec
                                    | DlmsConformance.Select
                                    | DlmsConformance.MultipleReferences
                                    | DlmsConformance.GenericProtection;

                    channel = await new DlmsBuilder.Hls
                    {
                        Conformance = conformance,
                        Nuance = DlmsNuance.OmitHlsServerAuth | DlmsNuance.PadInitiateRequestTo31Bytes,
                        TxMaxPDUSize = maxPDU,
                        ClientId = (ClientId)Units11291.ClientId.InstallerMaintainer,
                        UserId = ComputeUserId(IdentityData),
                        UseShortName = IdentityData.Model.SupportsShortName,
                        TimeoutMS = Settings.ResponseTimeout.ToUIntMilliseconds()
                    }
                    .ConnectAsync
                    (lowerLayer, buildUniTSSecurityMaterial(Settings.Key, securityMaterialFlags), cancellationToken)
                    .ConfigureAwait(false);
                    break;

                case ProtocolVersion.DLMS_LLSCP_ACTARIS:
                    channel = await new DlmsBuilder.Lls(Settings.Key.ToArray())
                    {
                        Conformance = DlmsConformance.Get | DlmsConformance.Set | DlmsConformance.Exec,
                        Nuance = IdentityData.Model.CommParameters.SkipReleaseAssociation ? DlmsNuance.DoNotSendRelease : DlmsNuance.None,
                        TxMaxPDUSize = maxPDU,
                        UseShortName = IdentityData.Model.SupportsShortName,
                        TimeoutMS = Settings.ResponseTimeout.ToUIntMilliseconds()
                    }
                    .ConnectAsync(lowerLayer, null, cancellationToken)
                    .ConfigureAwait(false);
                    break;

                case ProtocolVersion.DLMS_LLSCP_ITRON_CORUS:
                    {
                        DlmsNoneSecurityMaterial securityMaterial = new DlmsNoneSecurityMaterial(Units11291.SystemTitle.InstallerMaintainer);
                        channel = await new DlmsBuilder.Lls(Encoding.ASCII.GetBytes(KnownDeviceModels.ItronCorusDefaultPWD))
                        {
                            Conformance = DlmsConformance.Get | DlmsConformance.Set | DlmsConformance.Exec | DlmsConformance.BlockTransferOnGet,
                            TxMaxPDUSize = ushort.MaxValue,
                            Nuance = DlmsNuance.OmitServerMessageIdCheck | DlmsNuance.OmitLastBlockBitCheck | DlmsNuance.IgnoreReleaseResponse,
                            TimeoutMS = Settings.ResponseTimeout.ToUIntMilliseconds()
                        }
                        .ConnectAsync(lowerLayer, securityMaterial, cancellationToken)
                        .ConfigureAwait(false);
                    }
                    break;

                case ProtocolVersion.DLMS_LLSCP_ITRON_GALLUS_NET:
                    {
                        DlmsNoneSecurityMaterial securityMaterial = new DlmsNoneSecurityMaterial(Units11291.SystemTitle.InstallerMaintainer);
                        channel = await new DlmsBuilder.NoSecurity()
                        {
                            Conformance = DlmsConformance.Get | DlmsConformance.Select | DlmsConformance.MultipleReferences,
                            TxMaxPDUSize = ushort.MaxValue,
                            TimeoutMS = Settings.ResponseTimeout.ToUIntMilliseconds(),
                            WaitForCloseDuringDispose = true,
                            Nuance = DlmsNuance.AcceptBadAuthentication | DlmsNuance.AcceptBadSecuritySuite | DlmsNuance.PreserveAllUserInformation | DlmsNuance.OmitHlsServerAuth
                        }
                        .ConnectAsync(lowerLayer, securityMaterial, cancellationToken)
                        .ConfigureAwait(false);
                    }
                    break;

                case ProtocolVersion.DLMS_UNITS_IM_DIGICOM:
                    {
                        channel = await new DlmsBuilder.Hls()
                        {
                            Conformance = DlmsConformance.Get | DlmsConformance.Set | DlmsConformance.Exec | DlmsConformance.BlockTransferOnGet | DlmsConformance.GenericProtection,
                            TxMaxPDUSize = ushort.MaxValue,
                            TimeoutMS = Settings.ResponseTimeout.ToUIntMilliseconds(),
                            Nuance = DlmsNuance.FrameLocalCounterIncrementation,
                            ClientId = (ClientId)Units11291.ClientId.InstallerMaintainer,
                            UserId = 228,
                        }
                        .ConnectAsync(lowerLayer, buildUniTSSecurityMaterial(Settings.Key, securityMaterialFlags), cancellationToken)
                        .ConfigureAwait(false);
                    }
                    break;

                default:
                    conformance = DlmsConformance.Get | DlmsConformance.Set | DlmsConformance.Exec |
                    DlmsConformance.Select | DlmsConformance.MultipleReferences |
                    DlmsConformance.GenericProtection;

                    if (Settings.Key.Count() > 0)
                    {
                        channel = await new DlmsBuilder.Hls
                        {
                            Conformance = conformance,
                            Nuance = modelNuance,
                            TxMaxPDUSize = maxPDU,
                            ClientId = (ClientId)Units11291.ClientId.InstallerMaintainer,
                            UserId = ComputeUserId(IdentityData),
                            UseShortName = IdentityData.Model.SupportsShortName,
                            TimeoutMS = Settings.ResponseTimeout.ToUIntMilliseconds()
                        }
                        .ConnectAsync(lowerLayer, buildUniTSSecurityMaterial(Settings.Key, securityMaterialFlags), cancellationToken)
                        .ConfigureAwait(false);
                    }
                    else
                    {
                        channel = await new DlmsBuilder.NoSecurity()
                        {
                            Conformance = conformance,
                            Nuance = modelNuance,
                            TxMaxPDUSize = maxPDU,
                            UseShortName = IdentityData.Model.SupportsShortName,
                            TimeoutMS = Settings.ResponseTimeout.ToUIntMilliseconds()
                        }
                        .ConnectAsync(lowerLayer, null, cancellationToken)
                        .ConfigureAwait(false);
                    }

                    break;
            }

            return channel;
        }

        private async Task<DlmsChannel> ConnectForManagementAsync(ILowerLayer lowerLayer, CancellationToken cancellationToken)
        {
            DlmsChannel channel;
            DlmsNuance nuance = IdentityData.Model.CommParameters.SkipReleaseAssociation ? DlmsNuance.DoNotSendRelease : DlmsNuance.None;
            ushort maxPDU = ComputeMaxPDU(IdentityData.Model.ProtocolVersion, Settings);
            uint mgFrameCounter;

            if (IdentityData.IsMgFrameCounterSupported)
            {
                IdentityData.MgFrameCounter.SetValue(IdentityData.MgFrameCounter.Value + 1 + IdentityData.FrameCounterShift);
                mgFrameCounter = IdentityData.MgFrameCounter.Value;
            }
            else
                mgFrameCounter = 1;

            switch (IdentityData.Model.ProtocolVersion)
            {
                case ProtocolVersion.DLMS_UNITS_IM_METERITALIA:
                case ProtocolVersion.DLMS_UNITS_MG_SICONIA:
                    {
                        byte[] byKey = Settings.Key.ToArray();

                        IDlmsSecurityMaterial securityMaterial = new DlmsAesGcm128SecurityMaterial
                        (
                            byKey, byKey,
                            DlmsSecurityMaterialFlags.ShowServiceType | DlmsSecurityMaterialFlags.ShowKeyType,
                            Units11291.SystemTitle.Management,
                            IdentityData.Ldn.SystemTitle.ToArray(),
                            mgFrameCounter, mgFrameCounter, 0,
                            DlmsSecuritySuiteFeatures.Authentication | DlmsSecuritySuiteFeatures.Encryption
                        );

                        channel = new DlmsBuilder.Hls
                        {
                            Conformance = DlmsConformance.UNITsminimumRequirements,
                            TxMaxPDUSize = maxPDU,
                            TimeoutMS = Settings.ResponseTimeout.ToUIntMilliseconds()
                        }.CreateChannel(lowerLayer, securityMaterial, true);
                    }

                    break;

                case ProtocolVersion.DLMS_UNITS_MG_METERSIT:
                    {
                        byte[] byKey = Settings.Key.ToArray();

                        IDlmsSecurityMaterial securityMaterial = new DlmsAesGcm128SecurityMaterial
                        (
                            byKey, byKey,
                            DlmsSecurityMaterialFlags.ShowKeyType,
                            Units11291.SystemTitle.Management,
                            IdentityData.Ldn.SystemTitle.ToArray(),
                            mgFrameCounter, mgFrameCounter, 0,
                            DlmsSecuritySuiteFeatures.Authentication | DlmsSecuritySuiteFeatures.Encryption
                        );

                        channel = new DlmsBuilder.Hls
                        {
                            Conformance = DlmsConformance.UNITsminimumRequirements,
                            TxMaxPDUSize = maxPDU,
                            TimeoutMS = Settings.ResponseTimeout.ToUIntMilliseconds()
                        }.CreateChannel(lowerLayer, securityMaterial, true);
                    }

                    break;

                case ProtocolVersion.DLMS_UNITS_MG_WATERTECH:
                    {
                        byte[] byKey = Settings.Key.ToArray();

                        IDlmsSecurityMaterial securityMaterial = new DlmsAesGcm128SecurityMaterial
                        (
                            byKey, byKey,
                            DlmsSecurityMaterialFlags.ShowKeyType,
                            Units11291.SystemTitle.Management,
                            IdentityData.Ldn.SystemTitle.ToArray(),
                            mgFrameCounter, mgFrameCounter, 0,
                            DlmsSecuritySuiteFeatures.Authentication | DlmsSecuritySuiteFeatures.Encryption
                        );

                        channel = new DlmsBuilder.Hls
                        {
                            Conformance = DlmsConformance.Get | DlmsConformance.Set | DlmsConformance.Exec
                                            | DlmsConformance.Select | DlmsConformance.MultipleReferences | DlmsConformance.GenericProtection,
                            TxMaxPDUSize = maxPDU,
                            TimeoutMS = Settings.ResponseTimeout.ToUIntMilliseconds()
                        }.CreateChannel(lowerLayer, securityMaterial, true);
                    }

                    break;

                case ProtocolVersion.DLMS_UNITS_MG_AEM:
                    {
                        byte[] byKey = Settings.Key.ToArray();

                        IDlmsSecurityMaterial securityMaterial = new DlmsAesGcm128SecurityMaterial
                        (
                            byKey, byKey,
                            DlmsSecurityMaterialFlags.ShowKeyType,
                            Units11291.SystemTitle.Management,
                            IdentityData.Ldn.SystemTitle.ToArray(),
                            mgFrameCounter, mgFrameCounter, 0,
                            DlmsSecuritySuiteFeatures.Authentication | DlmsSecuritySuiteFeatures.Encryption
                        );

                        channel = new DlmsBuilder.Hls
                        {
                            Conformance = DlmsConformance.GenericProtection | DlmsConformance.BlockTransferOnGet | DlmsConformance.Get
                                          | DlmsConformance.Set | DlmsConformance.Exec,
                            TxMaxPDUSize = ushort.MaxValue,
                            TimeoutMS = Settings.ResponseTimeout.ToUIntMilliseconds(),
                            WaitForCloseDuringDispose = true
                        }.CreateChannel(lowerLayer, securityMaterial, true);
                    }

                    break;

                case ProtocolVersion.DLMS_UNITS_MG_ZENNER:
                    {
                        byte[] byKey = Settings.Key.ToArray();

                        IDlmsSecurityMaterial securityMaterial = new DlmsAesGcm128SecurityMaterial
                        (
                            byKey, byKey,
                            DlmsSecurityMaterialFlags.ShowKeyType,
                            Units11291.SystemTitle.Management,
                            IdentityData.Ldn.SystemTitle.ToArray(),
                            mgFrameCounter, mgFrameCounter, 0,
                            DlmsSecuritySuiteFeatures.Authentication | DlmsSecuritySuiteFeatures.Encryption
                        );

                        channel = new DlmsBuilder.Hls
                        {
                            Conformance = DlmsConformance.Get | DlmsConformance.Set | DlmsConformance.Exec,
                            TxMaxPDUSize = maxPDU,
                            UseShortName = IdentityData.Model.SupportsShortName,
                            TimeoutMS = Settings.ResponseTimeout.ToUIntMilliseconds()
                        }.CreateChannel(lowerLayer, securityMaterial, true);
                    }

                    break;

                case ProtocolVersion.DLMS_LLSCP_ISKRA:
                    channel = await new DlmsBuilder.Lls(Settings.Key.ToArray())
                    {
                        Conformance = DlmsConformance.UNITsminimumRequirements,
                        Nuance = nuance,
                        TxMaxPDUSize = maxPDU,
                        UseShortName = IdentityData.Model.SupportsShortName,
                        TimeoutMS = Settings.ResponseTimeout.ToUIntMilliseconds()
                    }
                    .ConnectAsync(lowerLayer, null, cancellationToken)
                    .ConfigureAwait(false);

                    break;

                case ProtocolVersion.DLMS_LLSCP_ACTARIS:
                    channel = await new DlmsBuilder.Lls(Settings.Key.ToArray())
                    {
                        Conformance = DlmsConformance.Get | DlmsConformance.Set | DlmsConformance.Exec,
                        Nuance = nuance,
                        TxMaxPDUSize = maxPDU,
                        UseShortName = IdentityData.Model.SupportsShortName,
                        TimeoutMS = Settings.ResponseTimeout.ToUIntMilliseconds()
                    }
                    .ConnectAsync(lowerLayer, null, cancellationToken)
                    .ConfigureAwait(false);

                    break;

                case ProtocolVersion.DLMS_LLSCP_ITRON_GALLUS:
                    {
                        DlmsNoneSecurityMaterial securityMaterial = new DlmsNoneSecurityMaterial(Units11291.SystemTitle.InstallerMaintainer);
                        channel = await new DlmsBuilder.Lls(Settings.Key.ToArray())
                        {
                            Conformance = DlmsConformance.Get | DlmsConformance.Set | DlmsConformance.Exec,
                            TxMaxPDUSize = ushort.MaxValue,
                            WaitForCloseDuringDispose = true,
                            TimeoutMS = Settings.ResponseTimeout.ToUIntMilliseconds()
                        }
                        .ConnectAsync(lowerLayer, securityMaterial, cancellationToken)
                        .ConfigureAwait(false);
                    }
                    break;

                case ProtocolVersion.DLMS_LLSCP_ITRON_GALLUS_NET:
                    {
                        byte[] byKey = Settings.Key.ToArray();
                        byte[] systemTitle = ItronHelper.IsItronGallusNetH(IdentityData.Ldn.Value)
                                                ? DLMSHelper.SwapItronGallusNetHSystemTitle(IdentityData.Ldn.SystemTitle.ToArray())
                                                : IdentityData.Ldn.SystemTitle.ToArray();

                        DlmsAesGcm128SecurityMaterial securityMaterial = new DlmsAesGcm128SecurityMaterial
                        (
                            byKey,
                            byKey,
                            DlmsSecurityMaterialFlags.ShowKeyType,
                            Units11291.SystemTitle.Management,
                            systemTitle,
                            mgFrameCounter,
                            mgFrameCounter,
                            0,
                            DlmsSecuritySuiteFeatures.Authentication | DlmsSecuritySuiteFeatures.Encryption
                        );

                        channel = new DlmsBuilder.Hls
                        {
                            Conformance = DlmsConformance.Get | DlmsConformance.Set | DlmsConformance.Exec |
                                          DlmsConformance.Select | DlmsConformance.MultipleReferences |
                                          DlmsConformance.GenericProtection,
                            TxMaxPDUSize = ushort.MaxValue,
                            TimeoutMS = Settings.ResponseTimeout.ToUIntMilliseconds(),
                            ClientId = (ClientId)Units11291.ClientId.InstallerMaintainer,
                            UserId = 0,
                            WaitForCloseDuringDispose = true,
                            Nuance = DlmsNuance.AcceptBadAuthentication | DlmsNuance.AcceptBadSecuritySuite | DlmsNuance.PreserveAllUserInformation | DlmsNuance.OmitHlsServerAuth
                        }
                        .CreateChannel(lowerLayer, securityMaterial, true);

                    }
                    break;

                case ProtocolVersion.DLMS_UNITS_IM_SSM_ICON_250_LTE:
                    {
                        byte[] byKey = Settings.Key.ToArray();

                        IDlmsSecurityMaterial securityMaterial = new DlmsAesGcm128SecurityMaterial
                        (
                            byKey, byKey,
                            DlmsSecurityMaterialFlags.ShowServiceType | DlmsSecurityMaterialFlags.ShowKeyType,
                            Units11291.SystemTitle.Management,
                            IdentityData.Ldn.SystemTitle.ToArray(),
                            mgFrameCounter, mgFrameCounter, 0,
                            DlmsSecuritySuiteFeatures.Authentication | DlmsSecuritySuiteFeatures.Encryption
                        );

                        channel = new DlmsBuilder.Hls
                        {
                            Conformance = DlmsConformance.Get | DlmsConformance.Set | DlmsConformance.Exec
                                            | DlmsConformance.Select | DlmsConformance.MultipleReferences | DlmsConformance.GenericProtection,
                            Nuance = nuance,
                            TxMaxPDUSize = maxPDU,
                            TimeoutMS = Settings.ResponseTimeout.ToUIntMilliseconds()
                        }
                        .CreateChannel(lowerLayer, securityMaterial, true);
                    }
                    break;
                case ProtocolVersion.DLMS_LLSCP_ITRON_CORUS:
                    {
                        DlmsNoneSecurityMaterial securityMaterial = new DlmsNoneSecurityMaterial(Units11291.SystemTitle.InstallerMaintainer);
                        channel = await new DlmsBuilder.Lls(Encoding.ASCII.GetBytes(KnownDeviceModels.ItronCorusDefaultPWD))
                        {
                            Conformance = DlmsConformance.Get | DlmsConformance.Set | DlmsConformance.Exec | DlmsConformance.BlockTransferOnGet,
                            TxMaxPDUSize = ushort.MaxValue,
                            Nuance = DlmsNuance.OmitServerMessageIdCheck | DlmsNuance.OmitLastBlockBitCheck | DlmsNuance.IgnoreReleaseResponse,
                            TimeoutMS = Settings.ResponseTimeout.ToUIntMilliseconds()
                        }
                        .ConnectAsync(lowerLayer, securityMaterial, cancellationToken)
                        .ConfigureAwait(false);
                    }
                    break;

                default:
                    {
                        IDlmsSecurityMaterial securityMaterial;

                        if (Settings.Key.Count() > 0)
                        {
                            byte[] byKey = Settings.Key.ToArray();

                            securityMaterial = new DlmsAesGcm128SecurityMaterial
                            (
                                byKey, byKey,
                                DlmsSecurityMaterialFlags.ShowServiceType | DlmsSecurityMaterialFlags.ShowKeyType,
                                Units11291.SystemTitle.Management,
                                IdentityData.Ldn.SystemTitle.ToArray(),
                                mgFrameCounter, mgFrameCounter, 0,
                                DlmsSecuritySuiteFeatures.Authentication | DlmsSecuritySuiteFeatures.Encryption
                            );
                        }
                        else
                        {
                            securityMaterial = new DlmsNoneSecurityMaterial(Units11291.SystemTitle.Management);
                        }

                        channel = new DlmsBuilder.Hls
                        {
                            Conformance = DlmsConformance.UNITsminimumRequirements,
                            Nuance = nuance,
                            TxMaxPDUSize = maxPDU,
                            UseShortName = IdentityData.Model.SupportsShortName,
                            TimeoutMS = Settings.ResponseTimeout.ToUIntMilliseconds()
                        }
                        .CreateChannel(lowerLayer, securityMaterial, true);
                    }
                    break;
            }

            return channel;
        }

        private async Task<DlmsChannel> ConnectForBroadcastingAsync(ILowerLayer lowerLayer, CancellationToken cancellationToken)
        {
            DlmsChannel channel;
            ushort maxPDU = ComputeMaxPDU(IdentityData.Model.ProtocolVersion, Settings);

            switch (IdentityData.Model.ProtocolVersion)
            {
                case ProtocolVersion.DLMS_LLSCP_LANDISGYR:
                    channel = await new DlmsBuilder.Lls(Settings.Key.ToArray())
                    {
                        Conformance = DlmsConformance.Read | DlmsConformance.Write | DlmsConformance.ParameterizedAccess,
                        Nuance = DlmsNuance.PreserveAllUserInformation | DlmsNuance.DoNotSendRelease,
                        TxMaxPDUSize = maxPDU,
                        UseShortName = IdentityData.Model.SupportsShortName,
                        TimeoutMS = Settings.ResponseTimeout.ToUIntMilliseconds()
                    }
                    .ConnectAsync(lowerLayer, null, cancellationToken)
                    .ConfigureAwait(false);

                    break;

                default:
                    throw new NotImplementedException("Not implemented ProtocolVersions on DLMS Connection for Broadcasting association");
            }

            return channel;
        }

        public Task<DlmsData> GetAsync(DlmsAttributeDescriptor attribute, CancellationToken cancellationToken)
        {
            return _dlmsChannel.GetAsync(attribute, cancellationToken);
        }

        public Task<DlmsData> GetAsync(DlmsAttributeDescriptor attribute, DlmsSelectiveAccessDescriptor descriptor, CancellationToken cancellationToken)
        {
            return _dlmsChannel.GetAsync(attribute, descriptor, cancellationToken);
        }

        public Task SetAsync(DlmsAttributeDescriptor attribute, DlmsData value, CancellationToken cancellationToken)
        {
            return _dlmsChannel.SetAsync(attribute, value, cancellationToken);
        }

        public Task SetAsync(DlmsAttributeDescriptor attribute, DlmsData value, DlmsSelectiveAccessDescriptor descriptor, CancellationToken cancellationToken)
        {
            return _dlmsChannel.SetAsync(attribute, value, descriptor, cancellationToken);
        }

        public Task<DlmsData> ReadAsync(ushort varName, CancellationToken cancellationToken)
        {
            return _dlmsChannel.ReadAsync(varName, cancellationToken);
        }

        public Task<DlmsData> ReadAsync(ushort varName, DlmsSelectiveAccessDescriptor descriptor, CancellationToken cancellationToken)
        {
            return _dlmsChannel.ReadAsync(varName, descriptor, cancellationToken);
        }

        public Task WriteAsync(ushort varName, DlmsData value, DlmsSelectiveAccessDescriptor descriptor, CancellationToken cancellationToken)
        {
            return _dlmsChannel.WriteAsync(varName, value, descriptor, cancellationToken);
        }

        public Task WriteAsync(ushort varName, DlmsData value, CancellationToken cancellationToken)
        {
            return _dlmsChannel.WriteAsync(varName, value, cancellationToken);
        }

        public Task<DlmsData> ExecAsync(DlmsAttributeDescriptor attribute, DlmsData value, CancellationToken cancellationToken)
        {
            return _dlmsChannel.ExecAsync(attribute, value, cancellationToken);
        }

        private static byte ComputeUserId(IDLMSIdentityData identityData)
        {
            switch (identityData.Model.ProtocolVersion)
            {
                case ProtocolVersion.DLMS_LLSCP_ITRON_GALLUS:
                case ProtocolVersion.DLMS_LLSCP_ACTARIS:
                case ProtocolVersion.DLMS_LLSCP_ISKRA:
                case ProtocolVersion.DLMS_LLSCP_LANDISGYR:
                    return 0;

                default:
                    switch (identityData.Model.Kind)
                    {
                        case DeviceModelKind.SamgasRse169:
                        case DeviceModelKind.SamgasRseGsm:
                        case DeviceModelKind.SamgasRseNBIoT:
                        case DeviceModelKind.TexnoparkRseGsm:
                        case DeviceModelKind.FiorentiniHmeGsm:
                        case DeviceModelKind.FiorentiniSsmIcon250Lte:
                        case DeviceModelKind.FiorentiniSsmIcon169:
                        case DeviceModelKind.DigicomGateway:
                            return (byte)(Units11291.DefaultUserId | 0x80);

                        default:
                            return Units11291.DefaultUserId;
                    }
            }
        }

        private static ushort ComputeMaxPDU(ProtocolVersion protocolVersion, DLMSSettings settings)
        {
            switch (protocolVersion)
            {
                case ProtocolVersion.DLMS_LLSCP_ISKRA:
                    return 2047;

                default:
                    return DLMSSettings.DefaultMaxPDU;
            }
        }

        public override async Task DisconnectAsync(bool forced, CancellationToken cancellationToken)
        {
            if (forced || !Settings.KeepConnectionOpened)
            {
                using var trace = Logger.WriteTraceMethodExecution(b => b.AddTag(TMLogTag.DeviceCommFlow));

                if (_dlmsChannel is not null)
                {
                    try
                    {
                        if (_dlmsChannel.SecurityMaterial is DlmsAesGcm128SecurityMaterial aesSecurityMaterial)
                        {
                            uint nextFrameCounter = aesSecurityMaterial.LocalFrameCounter + 1;

                            if ((Settings.Hdlc.AssociationKind == DeviceAssociationKind.InstallerMaintainer
                                || Settings.Hdlc.AssociationKind == DeviceAssociationKind.InstallerMaintainerForFirmwareUpdate)
                                && IdentityData.IsIMFrameCounterSupported)
                            {
                                IdentityData.IMFrameCounter.SetValue(nextFrameCounter);
                                Logger.WriteTrace(b => b.Add($"{nameof(IdentityData.IMFrameCounter)}:{nextFrameCounter}").AddTag(TMLogTag.DeviceCommFlow));
                            }
                            else if ((Settings.Hdlc.AssociationKind == DeviceAssociationKind.Management
                                || Settings.Hdlc.AssociationKind == DeviceAssociationKind.ManagementForFirmwareUpdate)
                                && IdentityData.IsMgFrameCounterSupported)
                            {
                                IdentityData.MgFrameCounter.SetValue(nextFrameCounter);
                                Logger.WriteTrace(b => b.Add($"{nameof(IdentityData.MgFrameCounter)}:{nextFrameCounter}").AddTag(TMLogTag.DeviceCommFlow));
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Logger.WriteError(ex);
                    }

                    try
                    {
                        await _dlmsChannel.CloseAsync(Settings.CloseTimeout, cancellationToken).ConfigureAwait(false);
                    }
                    catch (Exception ex)
                    {
                        Logger.WriteError(ex);
                    }
                    finally
                    {
                        _dlmsChannel = null;
                    }
                }
            }
        }
    }
}