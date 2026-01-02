using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TammMobile.Core;
using TammMobile.Core.App;
using TammMobile.Core.UnitsOfWork;
using TammMobile.Views.Devices.Electric.SMPR;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Mobile.Core.Navigation;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.WorkOrders;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;

namespace TammMobile
{
    public static class AppToAppIncomingSample
    {
        private static readonly string InstallationJsonWorkOrder = "{ \"device\":{ \"securityKeys\":{ \"token\":\"eyJhbGciOiJSUzI1NiIsInR5cCI6IkpXVCJ9.eyJzdWIiOjEsIm5hbWUiOiJUZXN0IiwiZXhwIjoxNTk2NjQwMTE5LCJpYXQiOjE1OTMxODQxMTl9.AIb4kCsAQP2ZT7ScDIsJsBM4kWIYyPM3RqLDGAWQNpfy__CCt86k_Q5eJzQj9PWRfQe2pk9gcdJmreW9B7Fi0bDwOjxJDqObdw00d8uMYG5czPPuff-L9uyHkgYi8W6XA_15SamL2cJ3gGQnr1tnnMh9t8Rp0rC69tHq-omR8g2hEoK4RuSoLalkesXjypMgEm8wk-kpkyoJ-LCGDZwO_00_n_HWBPQ8ZRgolyfXxJo4tbDh4CfFmE8uGkEfY5oMotA47wh4OYqVmWMA4ag4Lsmxk1ZboQvnzaoFlG6aAIwZGuWy7bT-HUAK4N1d10PSNGlZXYUS_Ak0jMR6kYt8MAuAfN78PT6RXr3lM2H8gO3sVbhn4KRcxvIQ67YJ-rPcXLF1RhMq76q85wNqWebcoVORD6PxPvQZcziEl-ZuN4GgYLl-DAVCAaPxr9lLCnFciwIpe-OQXwmYeJP0thWuCTMbyZBNdxgGPaAgY84Sm15CLH1Vyn_Nr5DfkXl_Q97g7wgB6hWGVTf6x37Ti8KW7kk4ZU-rDVIY_rBEZFrlCLNq_gRx9ggmfoXOvchKJJx6QYli-WhjKCmZyVohHftz2Od1C_eNXLZZUqYWDmJctsBZyk1SijBuNpli6TQOgIwdE3Y4NNiqz5yg1jFJwkco7GOsuRqxmXqU1J3GNlAIcGg\", \"installerKey\":\"OtQ5usNT44SsXNUfGfSqo5SfHdvcI4rQeK8HxmMZpB7r+RdfwVmIPkCm6Eeka+ubHWa3rXCSJHmbWie3qCVoCE9loI4H1oBVraae3Q7E4Fq7AOsDpIBAQRBLzcTAcQxbGP1mvWp90AmVfEeLLDOfbpTmjXnmce8MngPGqwNMLtlheR4YeZ31AzF3uLkLmIV/bI6QJD2RsewGbL87WPy1yrCxHSNwEwUPzMbiulif+yqogxXMDAKixqgh1OU56b71rkTDNx3O29Hu1zJl7NX+OvGMMTXlzw7Q/CpJ3cEc9rX7ruLXbgUjbFW0wUBniy88Ja1UmZj3NCGKu1dU045kbA==\" }, \"service\":\"Electric\", \"serialNumber\":\"08T4E5A2414065450\", \"hesProtocolCode\":\"ENEL_2G_GETIS\", \"remoteReadingId\":\"\" }, \"additionalDevice\":{ \"securityKeys\":{ \"token\":\"eyJhbGciOiJSUzI1NiIsInR5cCI6IkpXVCJ9.eyJzdWIiOjEsIm5hbWUiOiJUZXN0IiwiZXhwIjoxNTk2NjQwMTIwLCJpYXQiOjE1OTMxODQxMjB9.Mdndrv1iEqFl18VDon520WCh90Vh8JqNQoiJJfEip7z-CcjrnkAiUZc_ScHunlVIJGXnboXrmh-tdMvY-Ob7MEsD1YprvhOZqR_kRJzbRm38Y-Yrs1pzk9SyDpMV0AjHQ_hSMwzBwFH59ot-z-mmhx22kRbd6xEr98jpYgIJL8jTtzp_dSUboUk1jnVYGWrxta_KoBxJpR6KmIqB0n3wCzjx9cvjuCjdjrFAZ1cD2jVEHtc893rIjaXk4YhewUBeo25kO6AEzTS9C_Cu6FXBjti1kmYQJTFi8qkNhjTaHuPpna1LsKO70utJiSoDw9Gp9w9HAF2JOfHGS5H4IGLKcidfuddyF5ertQ0XaY7gCjQGdN9j83sGHiVan9i91AIoz9v0_hppjtZtFp8OJ1NUhkpIbxop8SJJFZZr5seOXAHO3suy-kX6za9nYBmckbiWPsqASiUAKoVA8i7YsNWo86bPIViErLeeXegLXv3ZIOA-NJ-fdjsNbFS_7nSdEwYo3k5FGpFjSE3pwsV0YWf_M7HxFVRZepgRQHKprZ-1dF2V-6sWkfbsOa8XceA7yucHRDrqlAKNMD4ycvDiDubESXlENtko1X-uaKKA99vTIaGnoyHVKcwYUOA8sxcyYg-4u984n5zLp9rh9C4fkBRfCKWaHa9mneOt3lOr21m5Ih4\" }, \"service\":\"Electric\" }, \"additionalExecutionData\":{ \"programmingParameters\":{ \"supplyPointCode\":\"IT250E60020866\", \"engagedPowerT1\":3000, \"engagedPowerT2\":3000, \"engagedPowerT3\":3000, \"engagedPowerT4\":3000, \"engagedPowerT5\":3000, \"engagedPowerT6\":3000, \"availablePowerT1\":3300, \"availablePowerT2\":3300, \"availablePowerT3\":3300, \"availablePowerT4\":3300, \"availablePowerT5\":3300, \"availablePowerT6\":3300, \"disconnectableSupply\":false, \"bidirectionalSupply\":false, \"reductionFactor\":100, \"supplyStatus\":\"Activated\", \"tariffCode\":\"EDYM3FM\", \"billingStartDate\":\"2020-06-01T00:00:00+02:00\", \"billingPeriodicity\":1, \"pegiCode\":\"001\", \"deviceDisplayCode\":\"EDY2GM_2\", \"deviceDisplayCustomMessages\":[null,null,null,null,null],\"deviceDisplayTraderDescription\":\"\",\"deviceDisplayTraderPhoneNumber\":\"\",\"deviceDisplayCustomerCode\":\"\",\"loadProfileSamplingFrequency\":15,\"calendarCode\":\"it_cal\",\"tsen\":1},\"executionStrategyCode\":\"SecondGenerationElectricDevice\"},\"companyId\":\"fUl2QBE-MAkqICkkNQ\",\"externalCompanyCode\":\"00D4\",\"externalId\":\"00D400A77F\",\"supplyPointCode\":\"IT250E60020866\",\"service\":\"Electric\"}";


        private static readonly string ReprogrammingJsonWorkOrder = "{ \"activityCodes\":[\"DeviceReprogramming\"],\"device\":{\"securityKeys\":{\"token\":\"eyJhbGciOiJSUzI1NiIsInR5cCI6IkpXVCJ9.eyJzdWIiOjEsIm5hbWUiOiJUZXN0IiwiZXhwIjoxNjA1OTUzNTkwLCJpYXQiOjE2MDI0OTc1OTB9.zlc4nA-kC6_j69Af1pa-asd9fOvBMfSeDKsNJRj327YH8Zfvs2gZG2SpnW2Mf-7xmr4sMO9yG5hKGV-6zdY14MCrk-Z5JnOt5_Q5SBf8qsdw0XAXGl8Seotenr7fXFHlTRthpukMnE0cgGBxMj6QKvSfUsBWuc4zX8dBVJOa-bYMFN0UHc8AY2okaurgjbTUsVJmNJwSi_SuOinlSOq35qmwrf32B8_DsdBlk1_O-etVHJCxhBDabn8Y9KIeHUEu4604Men2A09A9CmG57C2QUDfPWRaLexltYZgf9Uh9hMVdBUHBqiMn6biSpDK-ABveZYmIKUNnt-K-Wy0y9gPDApUlNYGycOmHzoOOF47QOonb7LQxlhXS0g73cUL829hEkuz655eyAr4yJ4ff5CbkKGD50PK2A9wVFLfRwcbSgemRxcpVWfUu6FMlOeXxvuMKrzt_QRt23i4OUDcXriNDpyUGI-C1SlIpJfPLYEarTFxwscg-KkSN_jqGbcbM3eZ849ITdf1vu04IVvV9hQvFg8XnRDIBH40ewBISkWFkm6jdL9NywmNzDryuXVbw7fHvGXat2c17eOEzMAkmnn4DejYzDt1Q57vlbn4Tj-xmUordP9aI7vvks2o7FKDf-BsuFy77winFjXA-iap9jge_dErk8L06pL1sKIc3L1lbNQ\",\"installerKey\":\"U4VSmuR8C+NEOT+h+j+8ciGKTPQXszIrmJEUjx9PSJTE96Ik6zLtiDiVwFiQJ0GVsqv7IsX1tO+sgZaCeKJXtC8hct5R8KmIanMONFB/fYkMhPiHR5xpM7ahO0FQaZQAe+9pPUGYL2bwv21c+xoJKivR51+y9SOaqWwWqZ3HZlLAWm+SAhcOzLNjjz9r6k0rRJyc3Zz0gwZjybhEETOAuxjwExi4MBlCJ8/5C0bSNUaBt3eZFnoF/zUTtQUBt8kvAFldT+xYMBkm7jQvRxLcaZEXxXRLUN/PSgGNuj3GmaCJ3F9xfKcO8E3vzo+fWDUGrdZOJPUykRfE4yh47QqPqA==\"},\"service\":\"Electric\",\"serialNumber\":\"13T4E5A24142087572\",\"hesProtocolCode\":\"ENEL_2G_GETIS\",\"remoteReadingId\":\"\"},\"executionData\":{\"programmingParameters\":{\"supplyPointCode\":\"IT250E30186300\",\"engagedPowerT1\":3000,\"engagedPowerT2\":3000,\"engagedPowerT3\":3000,\"engagedPowerT4\":3000,\"engagedPowerT5\":3000,\"engagedPowerT6\":3000,\"availablePowerT1\":3300,\"availablePowerT2\":3300,\"availablePowerT3\":3300,\"availablePowerT4\":3300,\"availablePowerT5\":3300,\"availablePowerT6\":3300,\"disconnectableSupply\":true,\"bidirectionalSupply\":false,\"reductionFactor\":100,\"supplyStatus\":\"Activated\",\"tariffCode\":\"EDYM3FM\",\"billingStartDate\":\"2020-10-01T00:00:00+02:00\",\"billingPeriodicity\":1,\"pegiCode\":\"001\",\"deviceDisplayCode\":\"EDY2GM_2\",\"deviceDisplayCustomMessages\":[null,null,null,null,null],\"loadProfileSamplingFrequency\":15,\"calendarCode\":\"it_cal\",\"tsen\":1},\"executionStrategyCode\":\"SecondGenerationElectricDevice\"},\"additionalDevice\":{ \"securityKeys\":{ },\"service\":\"Electric\"},\"companyId\":\"fUkAQRE-MAkqICkkNQ\",\"externalCompanyCode\":\"00D4\",\"externalId\":\"00D400AA1C\",\"externalActivityCode\":\"RVAR-PR - Riprogrammazione tecnica contatore\",\"code\":\"DeviceReprogramming\",\"supplyPointCode\":\"IT250E30186300\",\"service\":\"Electric\"}";

        private static readonly string RimJsonWorkOrder = "{ \"device\":{ \"securityKeys\":{ \"token\":\"eyJhbGciOiJSUzI1NiIsInR5cCI6IkpXVCJ9.eyJzdWIiOjEsIm5hbWUiOiJUZXN0IiwiZXhwIjoxNTk2NjQwMTE5LCJpYXQiOjE1OTMxODQxMTl9.AIb4kCsAQP2ZT7ScDIsJsBM4kWIYyPM3RqLDGAWQNpfy__CCt86k_Q5eJzQj9PWRfQe2pk9gcdJmreW9B7Fi0bDwOjxJDqObdw00d8uMYG5czPPuff-L9uyHkgYi8W6XA_15SamL2cJ3gGQnr1tnnMh9t8Rp0rC69tHq-omR8g2hEoK4RuSoLalkesXjypMgEm8wk-kpkyoJ-LCGDZwO_00_n_HWBPQ8ZRgolyfXxJo4tbDh4CfFmE8uGkEfY5oMotA47wh4OYqVmWMA4ag4Lsmxk1ZboQvnzaoFlG6aAIwZGuWy7bT-HUAK4N1d10PSNGlZXYUS_Ak0jMR6kYt8MAuAfN78PT6RXr3lM2H8gO3sVbhn4KRcxvIQ67YJ-rPcXLF1RhMq76q85wNqWebcoVORD6PxPvQZcziEl-ZuN4GgYLl-DAVCAaPxr9lLCnFciwIpe-OQXwmYeJP0thWuCTMbyZBNdxgGPaAgY84Sm15CLH1Vyn_Nr5DfkXl_Q97g7wgB6hWGVTf6x37Ti8KW7kk4ZU-rDVIY_rBEZFrlCLNq_gRx9ggmfoXOvchKJJx6QYli-WhjKCmZyVohHftz2Od1C_eNXLZZUqYWDmJctsBZyk1SijBuNpli6TQOgIwdE3Y4NNiqz5yg1jFJwkco7GOsuRqxmXqU1J3GNlAIcGg\", \"installerKey\":\"OtQ5usNT44SsXNUfGfSqo5SfHdvcI4rQeK8HxmMZpB7r+RdfwVmIPkCm6Eeka+ubHWa3rXCSJHmbWie3qCVoCE9loI4H1oBVraae3Q7E4Fq7AOsDpIBAQRBLzcTAcQxbGP1mvWp90AmVfEeLLDOfbpTmjXnmce8MngPGqwNMLtlheR4YeZ31AzF3uLkLmIV/bI6QJD2RsewGbL87WPy1yrCxHSNwEwUPzMbiulif+yqogxXMDAKixqgh1OU56b71rkTDNx3O29Hu1zJl7NX+OvGMMTXlzw7Q/CpJ3cEc9rX7ruLXbgUjbFW0wUBniy88Ja1UmZj3NCGKu1dU045kbA==\" }, \"service\":\"Electric\", \"serialNumber\":\"04E1E5A2100113168\", \"hesProtocolCode\":\"ENEL_2G_GETIS\", \"remoteReadingId\":\"\" }, \"additionalDevice\":{ \"securityKeys\":{ \"token\":\"eyJhbGciOiJSUzI1NiIsInR5cCI6IkpXVCJ9.eyJzdWIiOjEsIm5hbWUiOiJUZXN0IiwiZXhwIjoxNTk2NjQwMTIwLCJpYXQiOjE1OTMxODQxMjB9.Mdndrv1iEqFl18VDon520WCh90Vh8JqNQoiJJfEip7z-CcjrnkAiUZc_ScHunlVIJGXnboXrmh-tdMvY-Ob7MEsD1YprvhOZqR_kRJzbRm38Y-Yrs1pzk9SyDpMV0AjHQ_hSMwzBwFH59ot-z-mmhx22kRbd6xEr98jpYgIJL8jTtzp_dSUboUk1jnVYGWrxta_KoBxJpR6KmIqB0n3wCzjx9cvjuCjdjrFAZ1cD2jVEHtc893rIjaXk4YhewUBeo25kO6AEzTS9C_Cu6FXBjti1kmYQJTFi8qkNhjTaHuPpna1LsKO70utJiSoDw9Gp9w9HAF2JOfHGS5H4IGLKcidfuddyF5ertQ0XaY7gCjQGdN9j83sGHiVan9i91AIoz9v0_hppjtZtFp8OJ1NUhkpIbxop8SJJFZZr5seOXAHO3suy-kX6za9nYBmckbiWPsqASiUAKoVA8i7YsNWo86bPIViErLeeXegLXv3ZIOA-NJ-fdjsNbFS_7nSdEwYo3k5FGpFjSE3pwsV0YWf_M7HxFVRZepgRQHKprZ-1dF2V-6sWkfbsOa8XceA7yucHRDrqlAKNMD4ycvDiDubESXlENtko1X-uaKKA99vTIaGnoyHVKcwYUOA8sxcyYg-4u984n5zLp9rh9C4fkBRfCKWaHa9mneOt3lOr21m5Ih4\" }, \"service\":\"Electric\" }, \"additionalExecutionData\":{ \"programmingParameters\":{ \"supplyPointCode\":\"IT250E34095537\", \"engagedPowerT1\":3000, \"engagedPowerT2\":3000, \"engagedPowerT3\":3000, \"engagedPowerT4\":3000, \"engagedPowerT5\":3000, \"engagedPowerT6\":3000, \"availablePowerT1\":3300, \"availablePowerT2\":3300, \"availablePowerT3\":3300, \"availablePowerT4\":3300, \"availablePowerT5\":3300, \"availablePowerT6\":3300, \"disconnectableSupply\":false, \"bidirectionalSupply\":false, \"reductionFactor\":100, \"supplyStatus\":\"Activated\", \"tariffCode\":\"EDYM3FM\", \"billingStartDate\":\"2020-06-01T00:00:00+02:00\", \"billingPeriodicity\":1, \"pegiCode\":\"001\", \"deviceDisplayCode\":\"EDY2GM_2\", \"deviceDisplayCustomMessages\":[null,null,null,null,null],\"deviceDisplayTraderDescription\":\"\",\"deviceDisplayTraderPhoneNumber\":\"\",\"deviceDisplayCustomerCode\":\"\",\"loadProfileSamplingFrequency\":15,\"calendarCode\":\"it_edyna\",\"tsen\":1},\"executionStrategyCode\":\"SecondGenerationElectricDevice\"},\"companyId\":\"fUl2QBE-MAkqICkkNQ\",\"externalCompanyCode\":\"00D4\",\"externalId\":\"00D400AA8F-1\",\"externalActivityCode\":\"RCMI - RCMI - Sostituzione Misuratore - CMO\",\"code\":\"Substitution\",\"supplyPointCode\":\"IT250E34095537\",\"service\":\"Electric\"}";

        private static readonly string InsJsonWorkOrder = "{ \"device\":{ \"securityKeys\":{ \"token\":\"eyJhbGciOiJSUzI1NiIsInR5cCI6IkpXVCJ9.eyJzdWIiOjEsIm5hbWUiOiJUZXN0IiwiZXhwIjoxNTk2NjQwMTE5LCJpYXQiOjE1OTMxODQxMTl9.AIb4kCsAQP2ZT7ScDIsJsBM4kWIYyPM3RqLDGAWQNpfy__CCt86k_Q5eJzQj9PWRfQe2pk9gcdJmreW9B7Fi0bDwOjxJDqObdw00d8uMYG5czPPuff-L9uyHkgYi8W6XA_15SamL2cJ3gGQnr1tnnMh9t8Rp0rC69tHq-omR8g2hEoK4RuSoLalkesXjypMgEm8wk-kpkyoJ-LCGDZwO_00_n_HWBPQ8ZRgolyfXxJo4tbDh4CfFmE8uGkEfY5oMotA47wh4OYqVmWMA4ag4Lsmxk1ZboQvnzaoFlG6aAIwZGuWy7bT-HUAK4N1d10PSNGlZXYUS_Ak0jMR6kYt8MAuAfN78PT6RXr3lM2H8gO3sVbhn4KRcxvIQ67YJ-rPcXLF1RhMq76q85wNqWebcoVORD6PxPvQZcziEl-ZuN4GgYLl-DAVCAaPxr9lLCnFciwIpe-OQXwmYeJP0thWuCTMbyZBNdxgGPaAgY84Sm15CLH1Vyn_Nr5DfkXl_Q97g7wgB6hWGVTf6x37Ti8KW7kk4ZU-rDVIY_rBEZFrlCLNq_gRx9ggmfoXOvchKJJx6QYli-WhjKCmZyVohHftz2Od1C_eNXLZZUqYWDmJctsBZyk1SijBuNpli6TQOgIwdE3Y4NNiqz5yg1jFJwkco7GOsuRqxmXqU1J3GNlAIcGg\", \"installerKey\":\"OtQ5usNT44SsXNUfGfSqo5SfHdvcI4rQeK8HxmMZpB7r+RdfwVmIPkCm6Eeka+ubHWa3rXCSJHmbWie3qCVoCE9loI4H1oBVraae3Q7E4Fq7AOsDpIBAQRBLzcTAcQxbGP1mvWp90AmVfEeLLDOfbpTmjXnmce8MngPGqwNMLtlheR4YeZ31AzF3uLkLmIV/bI6QJD2RsewGbL87WPy1yrCxHSNwEwUPzMbiulif+yqogxXMDAKixqgh1OU56b71rkTDNx3O29Hu1zJl7NX+OvGMMTXlzw7Q/CpJ3cEc9rX7ruLXbgUjbFW0wUBniy88Ja1UmZj3NCGKu1dU045kbA==\" }, \"service\":\"Electric\", \"serialNumber\":\"05E1E5B2100196946\", \"hesProtocolCode\":\"ENEL_2G_GETIS\", \"remoteReadingId\":\"\" }, \"additionalDevice\":{ \"securityKeys\":{ \"token\":\"eyJhbGciOiJSUzI1NiIsInR5cCI6IkpXVCJ9.eyJzdWIiOjEsIm5hbWUiOiJUZXN0IiwiZXhwIjoxNTk2NjQwMTIwLCJpYXQiOjE1OTMxODQxMjB9.Mdndrv1iEqFl18VDon520WCh90Vh8JqNQoiJJfEip7z-CcjrnkAiUZc_ScHunlVIJGXnboXrmh-tdMvY-Ob7MEsD1YprvhOZqR_kRJzbRm38Y-Yrs1pzk9SyDpMV0AjHQ_hSMwzBwFH59ot-z-mmhx22kRbd6xEr98jpYgIJL8jTtzp_dSUboUk1jnVYGWrxta_KoBxJpR6KmIqB0n3wCzjx9cvjuCjdjrFAZ1cD2jVEHtc893rIjaXk4YhewUBeo25kO6AEzTS9C_Cu6FXBjti1kmYQJTFi8qkNhjTaHuPpna1LsKO70utJiSoDw9Gp9w9HAF2JOfHGS5H4IGLKcidfuddyF5ertQ0XaY7gCjQGdN9j83sGHiVan9i91AIoz9v0_hppjtZtFp8OJ1NUhkpIbxop8SJJFZZr5seOXAHO3suy-kX6za9nYBmckbiWPsqASiUAKoVA8i7YsNWo86bPIViErLeeXegLXv3ZIOA-NJ-fdjsNbFS_7nSdEwYo3k5FGpFjSE3pwsV0YWf_M7HxFVRZepgRQHKprZ-1dF2V-6sWkfbsOa8XceA7yucHRDrqlAKNMD4ycvDiDubESXlENtko1X-uaKKA99vTIaGnoyHVKcwYUOA8sxcyYg-4u984n5zLp9rh9C4fkBRfCKWaHa9mneOt3lOr21m5Ih4\" }, \"service\":\"Electric\" }, \"additionalExecutionData\":{ \"programmingParameters\":{ \"supplyPointCode\":\"IT250E34095537\", \"engagedPowerT1\":3000, \"engagedPowerT2\":3000, \"engagedPowerT3\":3000, \"engagedPowerT4\":3000, \"engagedPowerT5\":3000, \"engagedPowerT6\":3000, \"availablePowerT1\":3300, \"availablePowerT2\":3300, \"availablePowerT3\":3300, \"availablePowerT4\":3300, \"availablePowerT5\":3300, \"availablePowerT6\":3300, \"disconnectableSupply\":false, \"bidirectionalSupply\":false, \"reductionFactor\":100, \"supplyStatus\":\"Activated\", \"tariffCode\":\"EDYM3FM\", \"billingStartDate\":\"2020-06-01T00:00:00+02:00\", \"billingPeriodicity\":1, \"pegiCode\":\"001\", \"deviceDisplayCode\":\"EDY2GM_2\", \"deviceDisplayCustomMessages\":[null,null,null,null,null],\"deviceDisplayTraderDescription\":\"\",\"deviceDisplayTraderPhoneNumber\":\"\",\"deviceDisplayCustomerCode\":\"\",\"loadProfileSamplingFrequency\":15,\"calendarCode\":\"it_cal\",\"tsen\":1},\"executionStrategyCode\":\"SecondGenerationElectricDevice\"},\"companyId\":\"fUl2QBE-MAkqICkkNQ\",\"externalCompanyCode\":\"00D4\",\"externalId\":\"00D400AA8F-2\",\"externalActivityCode\":\"RCMI - RCMI - Sostituzione Misuratore - CMO\",\"code\":\"Substitution\",\"supplyPointCode\":\"IT250E34095537\",\"service\":\"Electric\"}";


        public static Task DoProcessInstallationJson(ITrnNavigationService navigationService, ITMUnitOfWork unitOfWork)
        {
            byte[] rawContent = Encoding.UTF8.GetBytes(InstallationJsonWorkOrder);
            return ProcessWorkOrderJson(navigationService, rawContent);
        }

        public static Task DoProcessReprogrammingJson(ITrnNavigationService navigationService, ITMUnitOfWork unitOfWork)
        {
            byte[] rawContent = Encoding.UTF8.GetBytes(ReprogrammingJsonWorkOrder);
            return ProcessWorkOrderJson(navigationService, rawContent);
        }

        public static Task DoProcessInsJson(ITrnNavigationService navigationService, ITMUnitOfWork unitOfWork)
        {
            byte[] rawContent = Encoding.UTF8.GetBytes(InsJsonWorkOrder);
            return ProcessWorkOrderJson(navigationService, rawContent);
        }

        public static Task DoProcessRimJson(ITrnNavigationService navigationService, ITMUnitOfWork unitOfWork)
        {
            byte[] rawContent = Encoding.UTF8.GetBytes(RimJsonWorkOrder);
            return ProcessWorkOrderJson(navigationService, rawContent);
        }

        public static Task ProcessWorkOrderJson(ITrnNavigationService navigationService, byte[] rawContent)
        {
            string json = Encoding.UTF8.GetString(rawContent, 0, rawContent.Length);
            var workOrder = json.DeserializeJson<TammMobileWorkOrderV1>(TrnJsonSettings.Default);

            return PerformNavigationToSmprPage(navigationService, null, workOrder);
        }

        private static Task PerformNavigationToSmprPage(ITrnNavigationService navigationService, string activityCode, TammMobileWorkOrderV1 workOrder)
        {
            var opeParameters = new TrnViewParameters();

            if (workOrder.Code == MdmWorkOrderCode.Substitution
                || workOrder.Code == MdmWorkOrderCode.SubstitutionWithoutReprogramming
                || workOrder.Code == MdmWorkOrderCode.Shifting)
            {
                if (activityCode == MdmCommandCode.Installation)
                {
                    return navigationService.NavigateAsRootToAsync(nameof(SMPRInstallationPage), opeParameters);
                }
                else
                {
                    return navigationService.NavigateAsRootToAsync(nameof(SMPRRemovalPage), opeParameters);
                }
            }
            else if (workOrder.Code == MdmWorkOrderCode.Installation)
            {
                return navigationService.NavigateAsRootToAsync(nameof(SMPRInstallationPage), opeParameters);
            }
            else if (workOrder.Code == MdmWorkOrderCode.EmergencySubstitution || workOrder.Code == MdmWorkOrderCode.EmergencyInstallation)
            {
                return navigationService.NavigateAsRootToAsync(nameof(SMPREmergencySubstitutionPage), opeParameters);
            }
            else if (workOrder.Code == MdmWorkOrderCode.Removal)
            {
                return navigationService.NavigateAsRootToAsync(nameof(SMPRRemovalPage), opeParameters);
            }
            else if (workOrder.Code == MdmWorkOrderCode.SupplyActivation)
            {
                return navigationService.NavigateAsRootToAsync(nameof(SMPRSupplyActivationPage), opeParameters);
            }
            else if (workOrder.Code == MdmWorkOrderCode.DeviceReprogramming)
            {
                if (activityCode == MdmCommandCode.DiagnosticsReset
                    || workOrder.ActivityCodes?.FirstOrDefault() == MdmCommandCode.DiagnosticsReset)
                    return navigationService.NavigateAsRootToAsync(nameof(SMPRDiagnosticsResetPage), opeParameters);
                else
                    return navigationService.NavigateAsRootToAsync(nameof(SMPRReprogrammingPage), opeParameters);
            }
            else if (workOrder.Code == MdmWorkOrderCode.SupplyActivationPostArrearage)
            {
                return navigationService.NavigateAsRootToAsync(nameof(SMPRSupplyActivationPostArrearagePage), opeParameters);
            }
            else if (workOrder.Code == MdmWorkOrderCode.SupplyDisconnection)
            {
                return navigationService.NavigateAsRootToAsync(nameof(SMPRSupplyDisconnectionPage), opeParameters);
            }
            else if (workOrder.Code == MdmWorkOrderCode.SupplyDisconnectionForArrearage)
            {
                return navigationService.NavigateAsRootToAsync(nameof(SMPRSupplyDisconnectionForArrearagePage), opeParameters);
            }
            else if (workOrder.Code == MdmWorkOrderCode.ContractDataVariations)
            {
                return navigationService.NavigateAsRootToAsync(nameof(SMPRContractDataVariationsPage), opeParameters);
            }
            else if (workOrder.Code == MdmWorkOrderCode.SupplyReductionForArrearage)
            {
                return navigationService.NavigateAsRootToAsync(nameof(SMPRSupplyReductionForArrearagePage), opeParameters);
            }
            else if (workOrder.Code == MdmWorkOrderCode.DataReading)
            {
                if (workOrder.IsCurrentReadings())
                {
                    return navigationService.NavigateAsRootToAsync(nameof(SMPRCurrentPeriodReadingsPage), opeParameters);
                }
                else
                {
                    return navigationService.NavigateAsRootToAsync(nameof(SMPRPreviousPeriodReadingsPage), opeParameters);
                }

            }
            else if (workOrder.Code == MdmWorkOrderCode.AccountTransfer)
            {
                return navigationService.NavigateAsRootToAsync(nameof(SMPRAccountTransferPage), opeParameters);
            }
            else
                throw new Exception(AppToAppExecutionResult.AbsentOrMalformedWorkOrder.ToString());
        }
    }
}
