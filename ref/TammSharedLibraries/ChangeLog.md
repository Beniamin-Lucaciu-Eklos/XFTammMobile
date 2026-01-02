# Tamm Shared Libraries
### Shared libraries used by HES/MDM/Mobile

# Release Notes

<!------------------TEMPLATE-----------------
### X.X.X.0 (YYYY-MM-DD)
###### Dependencies: CrossPlatform X.X.X.0, TSMW X.X.X.0 
___

- [Added|Changed|Removed|Fixed] Description
-------------------------------------------->

### X.X.X.0 (YYYY-MM-DD)
##### Dependencies: CrossPlatform 4.1.1.0, TSM 2.4.4-b9, MDM 3.5.9.2
Added new DeviceEvent items

### 4.2.3.0 (2025-04-07)
##### Dependencies: CrossPlatform 4.1.1.0, TSM 2.4.4-b9, MDM 3.5.9.2
[Changed] Fiorentini CTR V2: Mapped Events
[Changed] Metersit Dlms and Iec: Mapped Events

### 4.2.2.0 (2025-01-28)
##### Dependencies: CrossPlatform 4.1.0.0, TSM 2.4.4-b9, MDM 3.5.7.2
[Added] All device models: localized descriptions for all events
[Changed] Align to TSM 2.4.4-b9

### 4.2.1.0 (2025-01-28)
##### Dependencies: CrossPlatform 4.1.0.0, TSM 2.4.4-b7, MDM 3.5.7.2
[Changed] Sharing SAC stuff

### 2.2.13.0 (2025-04-09)
###### Dependencies: TerranovaORM 1.61.11 , EIP 6.2.0.0 
[Added] Added TammMobileLoadProfilesRawContentFormat

### 2.2.12.0 (2025-03-25)
###### Dependencies: TerranovaORM 1.61.11 , EIP 6.2.0.0 
[Added] Added firmware reset device event

### 2.2.11.0 (2025-03-07)
###### Dependencies: TerranovaORM 1.61.11 , EIP 6.2.0.0 
[Changed] Align with CrossPlatform 2.2.10.0

### 2.2.10.0 (2025-02-10)
###### Dependencies: TerranovaORM 1.61.11 , EIP 6.2.0.0 
[Changed] Align with CrossPlatform 2.2.9.0

### 2.2.9.0 (2024-12-06)
###### Dependencies: TerranovaORM 1.61.11 , EIP 6.2.0.0 
[Changed] Align with CrossPlatform 2.2.8.0

### 2.2.8.0 (2024-10-29)
###### Dependencies: TerranovaORM 1.61.11 , EIP 6.2.0.0 
[Changed] Align with CrossPlatform 2.2.7.0

### 2.2.7.0 (2024-09-25)
###### Dependencies: TerranovaORM 1.61.11 , EIP 6.2.0.0 
[Changed] Align with CrossPlatform 2.2.6.0

### 2.2.6.0 (2024-09-16)
###### Dependencies: CrossPlatform 2.2.5.0, TerranovaORM 1.61.11, EIP 6.2.0.0, TSMW 2.4.4-b4  
[Added] Mdm enums for device data (moved from Mdm)

### 2.2.5.0 (2024-09-04)
###### Dependencies: CrossPlatform 2.2.4.0, TerranovaORM 1.61.11, EIP 6.2.0.0, TSMW 2.4.4-b4  
- [Changed] Remove Tamm Mobile specific entities

### 2.2.4.1 (2024-09-02)
###### Dependencies: CrossPlatform 2.2.3.2, TerranovaORM 1.61.11, EIP 6.2.0.0, TSMW 2.4.4-b4  
- [Added] Health structures for diagnostics
- [Added] Update TSM to 2.4.4-b4
- [Added] Ssm Icon Sac datamanager
- [Added] Event mappers

### 2.2.4.0 (2024-06-11)
###### Dependencies: CrossPlatform 2.2.3.0, TerranovaORM 1.61.11, EIP 6.2.0.0, TSMW 2.4.3-b11
- [Changed] Align with CrossPlatform 2.2.3.0
- [Changed] C# 10

### 2.2.3.0 (2024-04-02)
###### Dependencies: CrossPlatform 2.2.0.0, TSMW 2.4.3-b11
- [Added] Ssm Icon 250 Lte events

### 2.2.2.0 (2024-03-27)
###### Dependencies: CrossPlatform 2.2.0.0, TSMW 2.4.3-b11
- [Added] Abstractions from Tamm Mobile
- [Added] Totalizers in OMS Parser
- [Added] SAC Shared assemblies
- [Added] SAC Xml Writers for Dlms and Iec
- [Changed] Align to TSMW 2.4.3-b11

### 2.2.1.0 (2024-03-25)
###### Dependencies: CrossPlatform 2.2.0.0, TSMW 2.4.1-b3
- [Added] New EGID: Earthquake = 571, MetrologicError = 572, AirDetectedIntoThePipe = 573, SensorError = 576, ValveOpeningError = 600, ValveClosingError = 601, ValveReopenedAfterClosingError = 602, ManufacturerEvent = 603, GasPressureAboveMidHighThreshold = 700, GasPressureBelowMidLowThreshold = 701, CommunicationModuleReplacement = 702, AmbientalTemperatureOutOfRange = 703
- [Added] Terranova Hes Protocol code CHINT
- [Added] Terranova Hes Protocol code LEVERTECH
- [Added] Terranova Hes Protocol code ISKRA_DLMS_HDLC

### 2.2.0.0 (2023-12-20)
###### Dependencies: CrossPlatform 2.2.0.0, TSMW 2.4.1-b3
- [Changed] Align with TUFramework libraries

### 2.1.2.0 (2023-12-20)
###### Dependencies: CrossPlatform 2.1.2.0, TSMW 2.4.1-b3
- [Changed] Align to CrossPlatform 2.1.2.0

### 2.1.1.0 (2023-12-06)
###### Dependencies: CrossPlatform 2.1.1.0, TSMW 2.4.1-b3
- [Added] Trace

### 2.1.0.0 (2023-11-14)
###### Dependencies: TerranovaORM 1.61.11
- [Added] OpenTelemetry

### 2.0.13.0 (2023-06-13)
###### Dependencies: CrossPlatform 2.0.13.0, TSMW 2.4.1-b3
- [Changed] Align to CrossPlatform 2.0.13.0

### 2.0.12.0 (2023-06-13)
###### Dependencies: CrossPlatform 2.0.12.0, TSMW 2.4.1-b3
- [Changed] Align to CrossPlatform 2.0.12.0

### 2.0.11.0 (2023-06-01)
###### Dependencies: CrossPlatform 2.0.11.0, TSMW 2.4.1-b3
- [Changed] Align to CrossPlatform 2.0.11.0

### 2.0.6.0 (2023-05-31)
###### Dependencies: CrossPlatform 2.0.9.0, TSMW 2.4.1-b3
- [Changed] Align to CrossPlatform 2.0.9.0

### 2.0.6.0 (2023-10-11)
###### Dependencies: CrossPlatform 2.0.6.0, TSMW 2.4.1-b3
- [Changed] Align to CrossPlatform 2.0.6.0

### 2.0.5.0 (2023-02-21)
###### Dependencies: CrossPlatform 2.0.1.0, TSMW 2.4.1-b3
- [Removed] Useless method

### 2.0.4.0 (2023-02-16)
###### Dependencies: CrossPlatform 2.0.1.0, TSMW 2.4.1-b3
- [Added] DeviceModelKind definition
- [Changed] Align to TSMW 2.4.1-b3
- [Changed] Align to CrossPlatform 2.0.4.0

### 2.0.1.0 (2022-12-21)
###### Dependencies: CrossPlatform 2.0.1.0, TSMW 2.4.0-b11
- [Changed] Align to CrossPlatform 2.0.1.0

### 2.0.0.0 (2022-12-15)
###### Dependencies: CrossPlatform 2.0.0.0, TSMW 2.4.0-b11
- [Changed] Target Framework from .NET 4.6 to .NET 4.7.2

### 1.0.42.0 (2022-11-28)
###### Dependencies: CrossPlatform 1.0.37.0, TSMW 2.4.0-b5
- [Added] Terranova Hes Protocol code LANDISGYR_IEC62056

### 1.0.41.0 (2022-11-23)
###### Dependencies: CrossPlatform 1.0.36.0, TSMW 2.4.0-b5
- [Changed] DeviceEventInfoV1.ProgressiveValue as long

### 1.0.40.0 (2022-10-11)
###### Dependencies: CrossPlatform 1.0.36.0, TSMW 2.4.0-b5
- [Changed] Enum as int not uint

### 1.0.39.0 (2022-08-22)
###### Dependencies: CrossPlatform 1.0.31.0, TSMW 2.4.0-b5
- [Changed] Cleanup code

### 1.0.38.0 (2022-06-07)
###### Dependencies: CrossPlatform 1.0.31.0, TSMW 2.4.0-b5
- [Fixed] Added device events clone

### 1.0.37.0 (2022-06-01)
###### Dependencies: CrossPlatform 1.0.31.0, TSMW 2.4.0-b5
- [Changed] Device events remapping

### 1.0.36.0 (2022-05-11)
###### Dependencies: CrossPlatform 1.0.31.0, TSMW 2.4.0-b5
- [Changed] Device events remapping

### 1.0.35.0 (2022-05-06)
###### Dependencies: CrossPlatform 1.0.31.0, TSMW 2.4.0-b5
- [Changed] Align to CrossPlatform 1.0.31.0

### 1.0.34.0 (2022-05-03)
###### Dependencies: CrossPlatform 1.0.30.0, TSMW 2.4.0-b5
- [Added] Continuous Integration 

### 1.0.33.0 (2022-04-14)
###### Dependencies: CrossPlatform 1.0.29.0, TSMW 2.4.0-b5
- [Changed] Align to CrossPlatform 1.0.29.0

### 1.0.32.0 (2022-04-13)
###### Dependencies: CrossPlatform 1.0.28.0, TSMW 2.4.0-b5
- [Changed] Align to CrossPlatform 1.0.28.0

### 1.0.31.1 (2022-04-11)
###### Dependencies: CrossPlatform 1.0.27.1, TSMW 2.4.0-b5
- [Changed] Align to CrossPlatform 1.0.27.1

### 1.0.31.0 (2022-04-08)
###### Dependencies: CrossPlatform 1.0.27.0, TSMW 2.4.0-b5
- [Changed] Align to CrossPlatform 1.0.27.0
- [Changed] Align to TSMW 2.4.0-b5

### 1.0.30.0 (2022-04-04)
###### Dependencies: CrossPlatform 1.0.26, TSMW 2.4.0-b4
- [Changed] Align to CrossPlatform 1.0.26
- [Changed] Align to TSMW 2.4.0-b4

### 1.0.29.0 (2022-03-28)
###### Dependencies: CrossPlatform 1.0.25, TSMW 2.3.11-b9.1
- [Changed] DPEE device events description

### 1.0.28.0 (2022-03-25)
###### Dependencies: CrossPlatform 1.0.25, TSMW 2.3.11-b9.1
- [Changed] Device event keys
- [Added] DPEE device event

### 1.0.27.0 (2022-03-22)
###### Dependencies: CrossPlatform 1.0.24, TSMW 2.3.11-b9.1
- [Added] Added device event progressive value

### 1.0.25.0 (2022-03-03)
###### Dependencies: CrossPlatform 1.0.24, TSMW 2.3.11-b9.1
- [Changed] Align to CrossPlatform 1.0.24
- [Changed] Align to TSMW 2.3.11-b9.1
- [Changed] Align to DevOps 3.6.3

### 1.0.24.0 (2022-02-18)
###### Dependencies: CrossPlatform 1.0.22, TSMW 2.3.10
- [Changed] Align to CrossPlatform 1.0.22.0
- [Changed] Align to TSMW 2.3.10
- [Changed] Align to DevOps 3.6.1

### 1.0.23.0 (2022-02-07)
- [Changed] EIP.MCDM send tariff configurations procedure

### 1.0.22.0 (2022-01-26)
- [Added] DeviceEventRaw changed mandatory properties timing and value
- [Added] Added DeviceRawInfo normalization extension

### 1.0.21.0 (2022-01-18)
- [Changed] Using Tsl Unit Of Work  

### 1.0.20.0 (2022-01-17)
- [Added] Added MDM device events
- [Added] Mappers Hes for ISKRA_DLMS, ACTARIS, LANDISGYR events

### 1.0.19.0 (2022-01-14)
- [Changed] Align to CrossPlatform 1.0.20.0

### 1.0.18.0 (2021-12-24)
###### Dipendenze: 
___
- [Changed] Align to CrossPlatform 1.0.19.0
- [Added] Device event dto
- [Added] Manufacturer info ("costruttore")

### 1.0.17.0 (2021-12-08)
###### Dipendenze: 
___
- [Changed] Align to CrossPlatform 1.0.17.0
- [Changed] DevOps configuration

### 1.0.16.0 (2021-11-30)
###### Dipendenze: 
___
- [Changed] Align to CrossPlatform 1.0.16.0
- [Added] DevOps configuration

### 1.0.0.0 (2021-04-19)


### 1.0.0.0 (2021-04-19)
###### Dipendenze: 
___

- [Added] Mdm to Mcdm supply point tariff data
- [Added] Oms parsing for Water

### 0.0.0.1 (2021-04-19)
###### Dipendenze: 
___

- [Added] Skeleton
