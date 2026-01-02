using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using TAMM.TranslationTier;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Diagnostics;
using Terranova.EIP.Model.Unit;
using Terranova.EIP.Plugin.MDM.Abstractions.Diagnostics;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Diagnostics.Metrics;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.EnelTwoBeat;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.StandardHesIntegration;
using TrnTelemData = System.Collections.Generic.KeyValuePair<string, object>;


namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.Diagnostics.Metrics
{
    public class MetricsV1Service : MdmV1Service<IMdmUnitOfWork>, IMetricsV1Service
    {
        private readonly string TagKeyAppInfoCode = "Code";
        private readonly string TagKeyAppInfoName = "Name";
        private readonly string TagKeyAppInfoDescription = "Description";
        private readonly string TagKeyAppInfoImage = "Image";

        private readonly string TagKeyMetaMetricsMetricCode = "MetricCode";
        private readonly string TagKeyMetaMetricsAppCode = "AppCode";
        private readonly string TagKeyMetaMetricsFriendlyMetricName = "FriendlyMetricName";
        private readonly string TagKeyMetaMetricsMetricDescription = "MetricDescription";
        private readonly string TagKeyMetaMetricsUnitOfMeasure = "UnitOfMeasure";
        private readonly string TagKeyMetaMetricsGroupName = "GroupName";
        private readonly string TagKeyMetaMetricsGroupDescription = "GroupDescription";

        private readonly string LangSuffixEN = ".en-US";
        private readonly string LangSuffixIT = ".it-IT";

        private readonly string AppInfoCode = "MDM";
        private readonly string AppInfoImageBase64 = "iVBORw0KGgoAAAANSUhEUgAAAIwAAACCCAYAAACUyiBOAAAACXBIWXMAADddAAA3XQEZgEZdAAAVYElEQVR4nO2dXWwbV3bH/2dMFywkm2PLQNsnTZ72JYlIx5tPxxrLsh0n3oqGu5vEjiE6aba7yO6GQYIkZZCYblACW7SwvEmQtotd0+uPfGBTU/lY19msPMrmY7ObhGSSlxZFM3roQwHRGtpSQRRJ3Ye5Iw2HM+Sd4QxJSfMDBEnDmTtXmv+ce+65595LV69eRUgIL0K3KxCyvAgFE+KKUDAhrggFE+KKSLcrsBrIFWsSgDSAOAANQAmAkklElS5WyxMU9pKCJVesJQHkAcQcTpkEUIAuILVD1fJMKJgAyRVrIgAVzmKxUgYwAaCQSUS1oOrVDqEPEyxJ8IsFAIYAnAAwlyvW8rliTQ6kVm0QCiZYpDauHQdwMVeslXLFWsqf6rRPKJhg8aNZGQJwIlesqb0gnNCHCRDWO/rS52JnAKS61cMKBRMwzCqcCKDoaejCUQMo25GwSQqYTCKaB7AP+gP2k2EAX+aKtazP5TYltDAdhvV8ZOg9qCGfii1DtzYln8pzJBRMF2E+ThJACv6I55FMIjrhQzmOhILpEUzDBym4i91YmYRubQIJ/IWCCQgW5Y2zXzXe5oJdl4IunkGPtw+siQoFEwCsZzSBektRBaAYXzwP06EcXqrQRVPwcK0joWB8hg02nuM4dQb6oONEs64xszhp9uVFOIdZT80XQsH4TK5YU+G+KSlDF06+SbkS9FHvYQ/V8k00oWB8JlestfMPrUJvgiacnFaOdAknjmcS0XQbdQMQBu56jRiAIwBUp4Ac80nicB8IfNiPIF9oYXzGY5PkxAyAtJPjygRwxGWZbTVPoYXxn7bNvolBAOdyxZrCfJg6MoloFvqwQ9VFmSfaGfUOLUwAtNkddqIK3drkbe4Xh95dd3O/hJc4TSiYgGDdYRm6vyHDW+/GjpPQhVPnFLP7KeAfYqgCiLsd7Q4F0yHYA02yr7E2iysDSFoftgfRlAHIboYRQsF0AZ/C/1XoD7uuWfEgmpOZRDTFe9NQMF2GxVXS8NZk2fo1HkSzj3cIIRRMj8Ac5Sy8WZyGrrJLR7gKQOJpmsJudY+QSUTzmURUAnDUw+UNXWXWVMmc18egR49bEgqmx2CxlQR0h9QNJ1jzZi6rBOAw5/Vj1uvtCJukHiZXrE0AeNjFJU6OcB76PCee65s2TatOMLuPVOMQkCQCQAAJxncCEUogaMYxCADp30tv/Gh9V6aueggCNjx0l07wUWblbFlVgtn9TDUOggIBMQfB1B0zCWbps8XfCRAwQwS17nP9Wo0ElBbPJwIJUEFQX/1Ov+K23h4iudOZRFS2KaPIef01TgG9VSOYXU9X40RQQIjZPGCvgmn8XLB8XxKM+fgkCSi8vK8/z1t/D6JpsBQuBisdYzOrQjC7nqrGIUAhQgyOD7ijgjG+zxAh+9IYn3A8iGa7dYaki9F0Wyuz4ntJOzNVLwNznWIQwIl7X59XDrw5L7U62dRV5h2dzjP/xUyK89qs3cFALMyWPZU8CTQOQpkImukNXGzbTcdKJJBmenu193+xwZds951PmiyLyQqwnw//6zOxPADsyVVlBwsTJ4JoY2EkIpJsLIxIAoZcWBjzPasQIJ+9s58nOVwGcJHz32DXNBXAN57VYGV8F8yWOyp5EMZJIIsJh725Z81B3bmN/8zyUu+FQAI0EEqsV6Nc/InY0IMZfUKLE9GSg2sRzIUjMfL1D2/Ct1+al0iABIJMAlIgDNr8jYCAKhHJZ/b08YgmDeAYZxXqHryLRQIa0jp9FcwNuyp5EjBuK4L2BGP6TnafT4KQnzomFgBg9HEtDoJCRDE7P6PTgrFy92vzMgmYAGHIIhgQURUC5DO7uUTDaynsek15tI7NNFzniw+zebQi3rCzwlOBoBgDcG7Ho5qy4zEthd71WQAAr+zvV17e1x+H/TBADEDh4NsLVt/DjhT0NM5WDNusZpXluK6BtlfR3DxSESHYBoVmAMR//8ZGDQBuSl6SLZ9LaFyhyXqOaFNuM4bhX6JS4Lyc7M/eOzmvonE5kEHoD7RpumcmEdVYYI/Hn8nC9P/NJKJqrlg7ieYvecMIdltNUmJ7RSQ9EDbU2HxQ9Q9vbeR5S1wx/H0tTgJEEOJEkEEYc3Yo7bu+3W6SrNz7+nyaBBwzd9dZk3vN6Z19aqvrXTRNdd1s5suUYG+NbZOrPDdJieFKq3BzIE3C9ItiSXlBVJTnxYmLz4lJANdAn4C+bHnpz/snYP83ZDmLSIOvq11nsZgjLKNxysokHDLxPAkmvq2lWDqJkTvrBjdZ9p0ihcZ6jd/3Tmtfhj14nmU+xqyzDzKJaIk5ttdAt0CUSUSTTgOQrgUT39o7Ytn+Q81rUC7whXfccnZvvwb7nJSWKQeMCfC9CJLdwUwiqvKsm+dKMEO39Y5Y5B94FksvY2cluATDLEKgiwkBLnpJQ7fOxkFUgH+z+jwjP6THWeCzWHLFmrEPgMq+lzq5WuXZO/vVg+cXyqh/IWUXReTRenCxLevKZWGuv2XWeJu7Lpbh7wdqWWLQu+Xj0KOoF3PF2tVcsVbIFWspm3EZVxyaWhAPTS20mhmpWOt0aIorJmP4MsebnHK03ZWpWgrm+ptme8b0D39vzq+6uP2njWFpSfcCTyqjAxOwiW1YsKtb3OaYLSyUfxT1/kwVLRKjeGkqmOtu7B2xbPuub2IB2jPLY9DnO7tamfvQ1EIegHZqpGVcRfFcM0YmEc1mElERwHboU2JFP8QCNPFhrtsyG2cRXK8PyG0SsyPbHpzz22dRrAdYrokbBqEnXmcBZJutiHBoaiEF3XmVXN6jLYLwv2wtzLU3+GJZlDauXeT2B+ZE6GbcL7HMXDgSU2yOe/VPDOHY9lCYWE4AyJ4a6etKXrCfNAjm2s2+iMVYSaktbr9/zujG++ls530sy8D27z30m4U4Oz5zaqQv8C5vJ7BrkvxYpiL9h7c2qu0UsPXwnD5O5W/Mp3zhaCzrY3kGaWui0cELC3EhsvjieXWSew47wSioH/E9jiXPXmbfJSy1x8a5M+za7MfnB1Qf6ibDZ7HA/RACD5NW/+XAW/MiRSgPXSzTp0b6lADu2xXsBGNtZ7XPPtyksJ8VdA679v4k9CYlDt3nELHU5ZRg33TNsGsmLvxNrJkPoUFvWtxY1yosObL3TM6LzLIYYk9hBWEnGGuXU+pAPXhRp18UFbQQ7ujjmmyc/+tcTOUpmCVYi6aFgGToTUkz/8luifYJLInlOEc3ellhJxjV8rsUfDVs8RwreefvRMXrtUwABfaVZt3tNBr3bzxuXSLj7tfm8xRZTEiqwmNWWy/T0Ev64tNNquWQ2/iEL7x3YkNPdEHZ8H8K+otjRFBnYBHDd16ZT6E+e23i1I7l34224hTpNeeJdj3Ka0Lu1o0ziajGoqUSLMlFf3HmSgr1aZYzZ3b3Zc3X54o1ka2G2ZUX0C+cBKOaf2GDj93At2ixXzDhqMbv+09eMWItZuoGGJlIStB7lIV2BzG7iZNgrP5Dt/7Anjbp+352xS7IOX32rv5F38Y0vdVwngcRTPCwIzgJxvqg5FYFsaH7lue1Sc+Y8+Q/XRFhv+b/onVhUzsUm3PG2ES0ZYfT4KOC+kScphbm0NRCEmzLl0NTC+aPZlDfvCmmn1XzZw7BLRX1QcSe8KfGXrgsUoQUNAYWT748pk915dhNNpsr1gqd3hW2XZwEY7Uwrd5sp7dlEPVxDMc5QxahlQFofzISif73xa9a3LormGMtBlWw/wPn1sMxVs6yGjawbZK++GRTt4N3QwCGI+voT60fsIy7rvGt45fzsJ/8NfHK/n6NUywGYzYzEnuaZglU5q51q9Fi3nkxrli7juzu27Uext5/uJyCvVhmwHpKbFzJOs+nGdl269VJmiWBqzAJZejW2Xj5gwbLAwA4NdJXAnuQh6YWjHEeoHE6rGz6OY4e8Ul4uPPHl1NCxNFyZF+9u9/cjCeh//94/r7hXLEmdzLZvB1aCcbsc3C92Uw8rmBJzuamRgaA/710VULjG210UzvGnr+txilCTvks0788uC5vPmCa88yz9yOgW2jFcwU7SCvBmAnsQbFMNHPZCgDcfv+cBGoQTEebpN1Hq+a8FjuydgcziWghV6xNg29xgLFcsSYthx5TMx+m68G73/58g9rpe5rZ9XTVKdZicPK18XVKkyJSLm7n5tyu0UwwroN3HaIjvaSdf1010kOdkrhajkYzi3GS85YpzvO6imOT9PnHm5Trbpw1H2oVvEtBd3AVdqjkU9KzNampU5bOLtZS9/m5B9apnOW0WmipjNbzlXqCVlNlzQ/L8Z93aGphAktLnB8xHQeWor0alpo5hX3nEZUxaNcxdjym5YW11OwhL3ajW5FJREu5Ys06/dVIZ1UAFNqdjdhJWgmm7mEN3VaRyu/b5us2aybM0V5j0RseUZUAaGtjFP3qSt2iR1KLOrfFyCNaita0tAjZwl+tc/OQs9CbHAWA4mWvxV6hlWBU1L/dEhp7T0D7o8p2ogIAiNeu+c/ZD7+ynhsI23+opcg51mJQnnxofd5NuSwzb1k0Oa1oNbdatfzuZEnS0FctchPh5OKPBmiN32XaweZt8zQzy3KU2S94LIwZW4eTJTrXDaKZIr4S+zIH59rySeSHNEl5QbTWzTPbHpyL0xquyXuTbzy8XvHrvssRt4Lh7tLyRHx5RLUmSuttLpVs6uaJrYfnRCHSNNZiZlVbF4DP6TXja5eWR1R7j13+SwA/9fO+BrfdNyfSWv59hN58dL0aRD2WE00F8/nvN2nX31QXi+n4GrjVL77+D2r0tCQ3ZWwerSSFCOIUobgQgUhrodAalIQIJcEnFl/miq8EeJYsqxsPiW+tiKX3BjoZN7C7l8Rz4dDWSlKIYIIiDT0rt8JP/+qJ7uzI1mvwCMYu+04xHzg0tSBBfwONJqvErlOgL6LjOe7w259tKG17cM71ddffPJuiCPEmMjVj5vxT+q4nIXyCKaE+NiLZnJO1nGO8wUeAhuCcH2Kyq8Mi122ZTXLEU3hJ+VTOioBHMKrld8nmHLtjVozgHK+Y1Cbzklvdzy9/Y9ph8aFVixfB2HWt82jPIW4mpvL6b6z5t8v//vU3eAq6dvOsTIJv0eCUT+WsGHiWXbU2GWNs6fhFTo305aFvzv0I9PnH0/Bv1uJQpB9Ry7Fm3XvZp/uefPtZvpUfVhMtLcxnH23Srr9ldhL1PkoallwQ5os0+CPMIZawtKaLDPfb2lhpdq3URrlBlLOi4F0JvACLYBLDlXxxuvVKU8wPUWGT3ukgJgmWAcY//jMBwNecVfUtuDi86+mqFFqZergE89mHm/JDt85msfQgY9D9Frmdm7cQ06KI/ue//i8Oi4jkH2ii8nzjXo9o7NW1QxJhwK4ON5tTWMdRhhPbK3kf61LHqZG+0qmRPuXUSF92rvi1XdfbaVxL9bEay2pWYifgFkz5g00FNOanjm8eCU40JpSAzm2F5GNZKwK3+yWl0dj7Gd88WincsLPil+/Ai+392ApafvXQur4ZR6/hSjDl9wc06H6L9YGMAVBv2FVJ+VMtLpqlWoR+R0C43pGNDTzKaBRNDMCJLXdU1C17Kulv3nVJar96Ou/+dIPi5vzPP96Uhz/Zf75nEC53PG1DXHp3QEsMV2ToPSVrj2QQ+l5Dx76591KVCCUIUIiggFD66NxGv0Z9WzWBKTjvmMrLsk3WDgrP+1YXpwc0AMnNIxUjiGf3YIwNq4bBwv03779Uhi6iEhGUD1/Z6PWhNM3+++x3m9ShrZUU+Oc325Fv49oVSdsbnX86NTCxebSSh+4Qp9H6jR5iX+MAcMs9l0ACTYN0AUFA6f1f2E6Rtc5TbpkuWn5voJCQK4fBv16Lmcm3n42FFsaC532rzXz6zoD2ya8Hsp+8PSAC2Ae9++2mpzIMfSLcOQBfbk3NqVsPzxVuv38ue/sDczI7x/rwYmxX2aYUlYE89HGumRanmikjHHi0ha5evdr6rDa48VuXZAiQiRAHIU4CBo3d6Y2d6kkgYyd4/fjSzvDmne6rJCAGIvPnJy8+J6Z46rHljopIEUoLEaRpLWK0BhAiBFoLCBGA1gDCWgJFME1rkPzN39tGkQPn4PkFGQIuWv7+7b2ywUXggrFy8/5LEghxk4iGOQXDvpP182su/oR/yslNyUsirUWS1kAWIiSZBKMKayl/8Tnvy877Qa8Lpm0fxi2/e22jCj18vzgT8NYDc3HoXfU4+3Izkp2Fi+bjo8JGDbozm3dxjxBGxwVjxwdnN9SlRmxNzRnzk2QsCcnJmR4fSWv5qYnuWobVQk8Ixsp7+Q1GmqZiHNv23TkJS1vSWGM/hZFHNGnqWHf8jtWEL72kTvDuP29Qp/9xQx5682NdsTMGQNnxqNbp8axVx7IRjMH0i6IGe59lCICy47FQNEGy7AQDAMoLYgH6XpRWhgAoo493d/HnlcyyFAwAKM+LadivH6eL5glt1U+cD4JlKxhGGvYjyjEAx3Y+WVV3ZqqpXU9Vl1MzJXW7As3oeOAuCEbSWh6E8foAH0BESxFlAdNsxFyBgNKFI013mO0aB88vZCHgiCVwl2hnurGfrAjBAMDII1qaBBxrIpjFB8B+LoOgkKCnXZzP9MbsgIPnFwoQMGYWzOnRPup2vQxWjGAAYMejWhyECRIwzCEYy7ADzRgWiASU3nxsfVfe6IPnFzQIiJkEUz492tczTvyKEozB6ONaCoQUEQ27EEzDYOdi4peA0hs/Cn6psgO/mk8R0QnUj5UdPz3a1zMO/IoUjMHOJ6txCEgSQYaAYZeCsbNO00xAChGVCt9ztfRqUw68OS/qSWU0aBFM4vRob/gvwAoXjJXdz1Rl6OKJE0EGIeZSMKbfCRBQXhIQSv9yP9fK4LYceHM+DwHjRjPK7jVzemef1P5f7h+rSjBW7ni2GicBsp6nQzKRnqvjQjDWz2eYE62QAOWX9/EJ6N7X5/MkYNxcLrvXvtM7+3pqfd9VLRgrd/34sgSCTALizBINuRSMJXcHVd2RJoUEKK/e3b/YtNxzbl4EIUmELAiDJNSXC8LkmV19PTfzMhRME/YeuyxSfRM27FIw7DiZj5dBEI3Mw7rrlsqdASF+Zpcvm3v4SigYl4y9cJmlnJKRNRhzKRibz+sEU4UA+czu3nF0zYSCaZN9P71iTjeVFy2HN8FME1HyzJ7esywGoWB8Zv/JK3V+EBGGOAQzQwKyZ/f257taeQ5CwQTMt89eEUFkCChOAkQmGBUElQiFl8b6e7L5sSMUTIgrlnt6Q0iHCQUT4opQMCGuCAUT4or/BwIGDngJJRV7AAAAAElFTkSuQmCC";

        public void RecreateExporters()
        {
            try
            {
                UnitOfWork.Context.MetricsFactory.ForceReload();
                UnitOfWork.Logger.WriteInfo("Metrics exporter recreated");
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError($"Could not recreate metrics exporter: {ex.Message}");
            }

            try
            {
                UnitOfWork.Context.MetaMetricsFactory.ForceReload();
                UnitOfWork.Logger.WriteInfo("Meta-metrics exporter recreated");
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError($"Could not recreate meta-metrics exporter: {ex.Message}");
            }
        }

        public void UpdateMetaMetricsCounters()
        {
            try
            {
                UnitOfWork.Logger.WriteInfo("Updating application meta-metrics");

                TryUpdateAppMetaMetricsCounters();

                // Metrics metainfo
                UnitOfWork.Logger.WriteInfo("Updating meta-metrics");

                TryUpdateLoadProfileMetaMetrics();

                TryUpdateReadingMetaMetrics();

                TryUpdateWorkOrderMetaMetrics();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, "Could not update meta-metrics");
            }
        }

        public void AddZeroToMetricsCounters()
        {
            try
            {
                var now = DateTimeOffset.Now;
                var hostId = UnitOfWork.Context.Settings?.HostId;
                var companyModes = new ConcurrentDictionary<string, string>();

                UnitOfWork.Framework.LoadCompanyModes(companyModes);

                foreach (var companyMode in companyModes)
                {
                    AddZeroToMetricsCountersForCompany(
                        companyMode.Key, 
                        companyMode.Value, 
                        now, 
                        hostId);
                }
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, "Could not add zero to metrics");
            }
        }

        private void AddZeroToMetricsCountersForCompany(
            string companyInternalId, 
            string companyMode, 
            DateTimeOffset timestamp, 
            string hostId)
        {
            // Load profiles
            UnitOfWork.Metrics.LoadProfiles.EnelMeterAcquiredMessages.Add(StandardHesIntegrationConstants.PublishLoadProfileQueueName, 0, timestamp, hostId, companyInternalId, companyMode);
            UnitOfWork.Metrics.LoadProfiles.EnelMeterAcquiredMessages.Add(JMSEnelTwoBeatContants.PublishLpEventQueueName, 0, timestamp, hostId, companyInternalId, companyMode);
            UnitOfWork.Metrics.LoadProfiles.EnelMeterInsertedItems.Add(StandardHesIntegrationConstants.PublishLoadProfileQueueName, 0, timestamp, hostId, companyInternalId, companyMode);
            UnitOfWork.Metrics.LoadProfiles.EnelMeterInsertedItems.Add(JMSEnelTwoBeatContants.PublishLpEventQueueName, 0, timestamp, hostId, companyInternalId, companyMode);
            UnitOfWork.Metrics.LoadProfiles.McdmProcessedItems.Add(0, timestamp, hostId, companyInternalId, companyMode);
            UnitOfWork.Metrics.LoadProfiles.GMEAcquiredMessages.Add(0, timestamp, hostId, companyInternalId, companyMode);
            UnitOfWork.Metrics.LoadProfiles.GMEInsertedItems.Add(0, timestamp, hostId, companyInternalId, companyMode);

            // Readings
            UnitOfWork.Metrics.Readings.EnelMeterAcquiredMessages.Add(StandardHesIntegrationConstants.PublishReadingsQueueName, 0, timestamp, hostId, companyInternalId, companyMode);
            UnitOfWork.Metrics.Readings.EnelMeterInsertedItems.Add(StandardHesIntegrationConstants.PublishReadingsQueueName, 0, timestamp, hostId, companyInternalId, companyMode);
            UnitOfWork.Metrics.Readings.McdmProcessedItems.Add(0, timestamp, hostId, companyInternalId, companyMode);
            UnitOfWork.Metrics.Readings.EnelMeterAcquiredMessages.Add(JMSEnelTwoBeatContants.PublishDCEventQueueName, 0, timestamp, hostId, companyInternalId, companyMode);
            UnitOfWork.Metrics.Readings.EnelMeterInsertedItems.Add(JMSEnelTwoBeatContants.PublishDCEventQueueName, 0, timestamp, hostId, companyInternalId, companyMode);
            UnitOfWork.Metrics.Readings.GMEAcquiredMessages.Add(0, timestamp, hostId, companyInternalId, companyMode);
            UnitOfWork.Metrics.Readings.GMEInsertedItems.Add(0, timestamp, hostId, companyInternalId, companyMode);

            // Work orders
            UnitOfWork.Metrics.WorkOrders.EnelMeterCmoSentRequestMessages.Add(StandardHesIntegrationConstants.CustomerManagementOrderRequestQueueName, 0, timestamp, hostId, companyInternalId, companyMode);
            UnitOfWork.Metrics.WorkOrders.EnelMeterCmoAcquiredResponseMessages.Add(StandardHesIntegrationConstants.CustomerManagementOrderResponseQueueName, 0, timestamp, hostId, companyInternalId, companyMode);
            UnitOfWork.Metrics.WorkOrders.EnelMeterCmoAcquiredPublishMessages.Add(StandardHesIntegrationConstants.CustomerManagementOrderPublishQueueName, 0, timestamp, hostId, companyInternalId, companyMode);
            UnitOfWork.Metrics.WorkOrders.MdmwCmoSentItems.Add(0, timestamp, hostId, companyInternalId, companyMode);
            UnitOfWork.Metrics.WorkOrders.EnelMeterCmoSentRequestMessages.Add(JMSEnelTwoBeatContants.EnterCmoRequestQueueName, 0, timestamp, hostId, companyInternalId, companyMode);
            UnitOfWork.Metrics.WorkOrders.EnelMeterCmoAcquiredResponseMessages.Add(JMSEnelTwoBeatContants.EnterCmoResponseQueueName, 0, timestamp, hostId, companyInternalId, companyMode);
            UnitOfWork.Metrics.WorkOrders.EnelMeterCmoAcquiredPublishMessages.Add(JMSEnelTwoBeatContants.PublishCmoQueueName, 0, timestamp, hostId, companyInternalId, companyMode);
            UnitOfWork.Metrics.WorkOrders.EnelMeterCmoSentRequestMessages.Add(JMSEnelTwoBeatContants.EnterCmoRequestQueueName, 0, timestamp, hostId, companyInternalId, companyMode);

            UnitOfWork.Logger.WriteDebug("Updated metrics to send zero values");
        }

        private void TryUpdateAppMetaMetricsCounters()
        {
            try 
            {
                var now = DateTimeOffset.Now;
                var hostId = UnitOfWork.Context.Settings?.HostId;

                UnitOfWork.MetaMetrics.AppMetaMetrics.AppInfo.Add(
                    1,
                    now,
                    hostId,
                    null,
                    null,
                    new TrnTelemData(TagKeyAppInfoCode, AppInfoCode),

                    BuildTelemData(TagKeyAppInfoName, nameof(Messages.MetaMetricsAppInfoName)),
                    BuildTelemData(TagKeyAppInfoName, nameof(Messages.MetaMetricsAppInfoName), TrnLanguage.EN),
                    BuildTelemData(TagKeyAppInfoName, nameof(Messages.MetaMetricsAppInfoName), TrnLanguage.IT),

                    BuildTelemData(TagKeyAppInfoDescription, nameof(Messages.MetaMetricsAppInfoDescription)),
                    BuildTelemData(TagKeyAppInfoDescription, nameof(Messages.MetaMetricsAppInfoDescription), TrnLanguage.EN),
                    BuildTelemData(TagKeyAppInfoDescription, nameof(Messages.MetaMetricsAppInfoDescription), TrnLanguage.IT),

                    new TrnTelemData(TagKeyAppInfoImage, AppInfoImageBase64));
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, "Could not update app meta-metrics");
            }
        }

        private void TryUpdateLoadProfileMetaMetrics()
        {
            try 
            {
                string completeMetricName;
                var now = DateTimeOffset.Now;
                var hostId = UnitOfWork.Context.Settings?.HostId;

                completeMetricName = string.Join(TrnMetricsExtensions.KeySeparatorSubstitutor,
                    MdmLoadProfilesMetrics.LoadProfileScopeName.SubstituteMetricKeySeparators(),
                    MdmLoadProfilesMetrics.LoadProfileScopeVersion.SubstituteMetricKeySeparators(),
                    MdmLoadProfilesMetrics.EnelMeterLoadProfileAcquiredMessagesMetricName.SubstituteMetricKeySeparators(),
                    MdmLoadProfilesMetrics.LoadProfileScopeVersion.SubstituteMetricKeySeparators(),
                    TrnMetricsExtensions.MetricCodeSuffix);
                UnitOfWork.MetaMetrics.DetailMetaMetrics.MetaEnelMeterLoadProfileAcquiredMessages.Add(
                    1,
                    now,
                    hostId,
                    null,
                    null,
                    BuildMetaMetricAttributes(
                        completeMetricName, 
                        nameof(Messages.MetaMetricsFriendlyMetricNameEnelMeterLoadProfileAcquiredMessages),
                        nameof(Messages.MetaMetricsMetricDescriptionEnelMeterLoadProfileAcquiredMessages),
                        nameof(Messages.MetaMetricsUnitOfMeasureMessagesPerMinute),
                        nameof(Messages.MetaMetricsGroupNameMeasurements),
                        nameof(Messages.MetaMetricsGroupDescriptionMeasurements)));

                completeMetricName = string.Join(TrnMetricsExtensions.KeySeparatorSubstitutor,
                    MdmLoadProfilesMetrics.LoadProfileScopeName.SubstituteMetricKeySeparators(),
                    MdmLoadProfilesMetrics.LoadProfileScopeVersion.SubstituteMetricKeySeparators(),
                    MdmLoadProfilesMetrics.EnelMeterLoadProfileInsertedItemsMetricName.SubstituteMetricKeySeparators(),
                    MdmLoadProfilesMetrics.LoadProfileScopeVersion.SubstituteMetricKeySeparators(),
                    TrnMetricsExtensions.MetricCodeSuffix);
                UnitOfWork.MetaMetrics.DetailMetaMetrics.MetaEnelMeterLoadProfileInsertedItems.Add(
                    1,
                    now,
                    hostId,
                    null,
                    null,
                    BuildMetaMetricAttributes(
                        completeMetricName,
                        nameof(Messages.MetaMetricsFriendlyMetricNameEnelMeterLoadProfileInsertedItems),
                        nameof(Messages.MetaMetricsMetricDescriptionEnelMeterLoadProfileInsertedItems),
                        nameof(Messages.MetaMetricsUnitOfMeasureLoadProfilesPerMinute),
                        nameof(Messages.MetaMetricsGroupNameMeasurements),
                        nameof(Messages.MetaMetricsGroupDescriptionMeasurements)));

                completeMetricName = string.Join(TrnMetricsExtensions.KeySeparatorSubstitutor,
                    MdmLoadProfilesMetrics.LoadProfileScopeName.SubstituteMetricKeySeparators(),
                    MdmLoadProfilesMetrics.LoadProfileScopeVersion.SubstituteMetricKeySeparators(),
                    MdmLoadProfilesMetrics.McdmLoadProfileProcessedItemsMetricName.SubstituteMetricKeySeparators(),
                    MdmLoadProfilesMetrics.LoadProfileScopeVersion.SubstituteMetricKeySeparators(),
                    TrnMetricsExtensions.MetricCodeSuffix);
                UnitOfWork.MetaMetrics.DetailMetaMetrics.MetaMcdmLoadProfileProcessedItems.Add(
                    1,
                    now,
                    hostId,
                    null,
                    null,
                    BuildMetaMetricAttributes(
                        completeMetricName,
                        nameof(Messages.MetaMetricsFriendlyMetricNameMcdmLoadProfileProcessedItems),
                        nameof(Messages.MetaMetricsMetricDescriptionMcdmLoadProfileProcessedItems),
                        nameof(Messages.MetaMetricsUnitOfMeasureLoadProfilesPerMinute),
                        nameof(Messages.MetaMetricsGroupNameMeasurements),
                        nameof(Messages.MetaMetricsGroupDescriptionMeasurements)));

                completeMetricName = string.Join(TrnMetricsExtensions.KeySeparatorSubstitutor,
                    MdmLoadProfilesMetrics.LoadProfileScopeName.SubstituteMetricKeySeparators(),
                    MdmLoadProfilesMetrics.LoadProfileScopeVersion.SubstituteMetricKeySeparators(),
                    MdmLoadProfilesMetrics.GMELoadProfileAcquiredMessagesMetricName.SubstituteMetricKeySeparators(),
                    MdmLoadProfilesMetrics.LoadProfileScopeVersion.SubstituteMetricKeySeparators(),
                    TrnMetricsExtensions.MetricCodeSuffix);
                UnitOfWork.MetaMetrics.DetailMetaMetrics.MetaGMELoadProfileAcquiredMessages.Add(
                    1,
                    now,
                    hostId,
                    null,
                    null,
                    BuildMetaMetricAttributes(
                        completeMetricName,
                        nameof(Messages.MetaMetricsFriendlyMetricNameGMELoadProfileAcquiredMessages),
                        nameof(Messages.MetaMetricsMetricDescriptionGMELoadProfileAcquiredMessages),
                        nameof(Messages.MetaMetricsUnitOfMeasureLoadProfilesPerMinute),
                        nameof(Messages.MetaMetricsGroupNameMeasurements),
                        nameof(Messages.MetaMetricsGroupDescriptionMeasurements)));

                completeMetricName = string.Join(TrnMetricsExtensions.KeySeparatorSubstitutor,
                    MdmLoadProfilesMetrics.LoadProfileScopeName.SubstituteMetricKeySeparators(),
                    MdmLoadProfilesMetrics.LoadProfileScopeVersion.SubstituteMetricKeySeparators(),
                    MdmLoadProfilesMetrics.GMELoadProfileInsertedItemsMetricName.SubstituteMetricKeySeparators(),
                    MdmLoadProfilesMetrics.LoadProfileScopeVersion.SubstituteMetricKeySeparators(),
                    TrnMetricsExtensions.MetricCodeSuffix);
                UnitOfWork.MetaMetrics.DetailMetaMetrics.MetaGMELoadProfileInsertedItems.Add(
                    1,
                    now,
                    hostId,
                    null,
                    null,
                    BuildMetaMetricAttributes(
                        completeMetricName,
                        nameof(Messages.MetaMetricsFriendlyMetricNameGMELoadProfileInsertedItems),
                        nameof(Messages.MetaMetricsMetricDescriptionGMELoadProfileInsertedItems),
                        nameof(Messages.MetaMetricsUnitOfMeasureLoadProfilesPerMinute),
                        nameof(Messages.MetaMetricsGroupNameMeasurements),
                        nameof(Messages.MetaMetricsGroupDescriptionMeasurements)));
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, "Could not update load profile meta-metrics");
            }
        }

        private void TryUpdateReadingMetaMetrics()
        {
            try
            {
                string completeMetricName;
                var now = DateTimeOffset.Now;
                var hostId = UnitOfWork.Context.Settings?.HostId;

                completeMetricName = string.Join(TrnMetricsExtensions.KeySeparatorSubstitutor,
                    MdmReadingsMetrics.ReadingsScopeName.SubstituteMetricKeySeparators(),
                    MdmReadingsMetrics.ReadingsScopeVersion.SubstituteMetricKeySeparators(),
                    MdmReadingsMetrics.EnelMeterReadingAcquiredMessagesMetricName.SubstituteMetricKeySeparators(),
                    MdmReadingsMetrics.ReadingsScopeVersion.SubstituteMetricKeySeparators(),
                    TrnMetricsExtensions.MetricCodeSuffix);
                UnitOfWork.MetaMetrics.DetailMetaMetrics.MetaEnelMeterReadingAcquiredMessages.Add(
                    1,
                    now,
                    hostId,
                    null,
                    null,
                    BuildMetaMetricAttributes(
                        completeMetricName,
                        nameof(Messages.MetaMetricsFriendlyMetricNameEnelMeterReadingAcquiredMessages),
                        nameof(Messages.MetaMetricsMetricDescriptionEnelMeterReadingAcquiredMessages),
                        nameof(Messages.MetaMetricsUnitOfMeasureMessagesPerMinute),
                        nameof(Messages.MetaMetricsGroupNameMeasurements),
                        nameof(Messages.MetaMetricsGroupDescriptionMeasurements)));

                completeMetricName = string.Join(TrnMetricsExtensions.KeySeparatorSubstitutor,
                    MdmReadingsMetrics.ReadingsScopeName.SubstituteMetricKeySeparators(),
                    MdmReadingsMetrics.ReadingsScopeVersion.SubstituteMetricKeySeparators(),
                    MdmReadingsMetrics.EnelMeterReadingInsertedItemsMetricName.SubstituteMetricKeySeparators(),
                    MdmReadingsMetrics.ReadingsScopeVersion.SubstituteMetricKeySeparators(),
                    TrnMetricsExtensions.MetricCodeSuffix);
                UnitOfWork.MetaMetrics.DetailMetaMetrics.MetaEnelMeterReadingInsertedItems.Add(
                    1,
                    now,
                    hostId,
                    null,
                    null,
                    BuildMetaMetricAttributes(
                        completeMetricName,
                        nameof(Messages.MetaMetricsFriendlyMetricNameEnelMeterReadingInsertedItems),
                        nameof(Messages.MetaMetricsMetricDescriptionEnelMeterReadingInsertedItems),
                        nameof(Messages.MetaMetricsUnitOfMeasureDailyClosuresPerMinute),
                        nameof(Messages.MetaMetricsGroupNameMeasurements),
                        nameof(Messages.MetaMetricsGroupDescriptionMeasurements)));

                completeMetricName = string.Join(TrnMetricsExtensions.KeySeparatorSubstitutor,
                    MdmReadingsMetrics.ReadingsScopeName.SubstituteMetricKeySeparators(),
                    MdmReadingsMetrics.ReadingsScopeVersion.SubstituteMetricKeySeparators(),
                    MdmReadingsMetrics.McdmReadingProcessedItemsMetricName.SubstituteMetricKeySeparators(),
                    MdmReadingsMetrics.ReadingsScopeVersion.SubstituteMetricKeySeparators(),
                    TrnMetricsExtensions.MetricCodeSuffix);
                UnitOfWork.MetaMetrics.DetailMetaMetrics.MetaMcdmReadingProcessedItems.Add(
                    1,
                    now,
                    hostId,
                    null,
                    null,
                    BuildMetaMetricAttributes(
                        completeMetricName,
                        nameof(Messages.MetaMetricsFriendlyMetricNameMcdmReadingProcessedItems),
                        nameof(Messages.MetaMetricsMetricDescriptionMcdmReadingProcessedItems),
                        nameof(Messages.MetaMetricsUnitOfMeasureDailyClosuresPerMinute),
                        nameof(Messages.MetaMetricsGroupNameMeasurements),
                        nameof(Messages.MetaMetricsGroupDescriptionMeasurements)));

                completeMetricName = string.Join(TrnMetricsExtensions.KeySeparatorSubstitutor,
                    MdmReadingsMetrics.ReadingsScopeName.SubstituteMetricKeySeparators(),
                    MdmReadingsMetrics.ReadingsScopeVersion.SubstituteMetricKeySeparators(),
                    MdmReadingsMetrics.GMEReadingAcquiredMessagesMetricName.SubstituteMetricKeySeparators(),
                    MdmReadingsMetrics.ReadingsScopeVersion.SubstituteMetricKeySeparators(),
                    TrnMetricsExtensions.MetricCodeSuffix);
                UnitOfWork.MetaMetrics.DetailMetaMetrics.MetaGMEReadingAcquiredMessages.Add(
                    1,
                    now,
                    hostId,
                    null,
                    null,
                    BuildMetaMetricAttributes(
                        completeMetricName,
                        nameof(Messages.MetaMetricsFriendlyMetricNameGMEReadingAcquiredMessages),
                        nameof(Messages.MetaMetricsMetricDescriptionGMEReadingAcquiredMessages),
                        nameof(Messages.MetaMetricsUnitOfMeasureMessagesPerMinute),
                        nameof(Messages.MetaMetricsGroupNameMeasurements),
                        nameof(Messages.MetaMetricsGroupDescriptionMeasurements)));

                completeMetricName = string.Join(TrnMetricsExtensions.KeySeparatorSubstitutor,
                    MdmReadingsMetrics.ReadingsScopeName.SubstituteMetricKeySeparators(),
                    MdmReadingsMetrics.ReadingsScopeVersion.SubstituteMetricKeySeparators(),
                    MdmReadingsMetrics.GMEReadingInsertedItemsMetricName.SubstituteMetricKeySeparators(),
                    MdmReadingsMetrics.ReadingsScopeVersion.SubstituteMetricKeySeparators(),
                    TrnMetricsExtensions.MetricCodeSuffix);
                UnitOfWork.MetaMetrics.DetailMetaMetrics.MetaGMEReadingInsertedItems.Add(
                    1,
                    now,
                    hostId,
                    null,
                    null,
                    BuildMetaMetricAttributes(
                        completeMetricName,
                        nameof(Messages.MetaMetricsFriendlyMetricNameGMEReadingInsertedItems),
                        nameof(Messages.MetaMetricsMetricDescriptionGMEReadingInsertedItems),
                        nameof(Messages.MetaMetricsUnitOfMeasureDailyClosuresPerMinute),
                        nameof(Messages.MetaMetricsGroupNameMeasurements),
                        nameof(Messages.MetaMetricsGroupDescriptionMeasurements)));
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, "Could not update reading meta-metrics");
            }
        }

        private void TryUpdateWorkOrderMetaMetrics()
        {
            try
            {
                string completeMetricName;
                var now = DateTimeOffset.Now;
                var hostId = UnitOfWork.Context.Settings?.HostId;

                completeMetricName = string.Join(TrnMetricsExtensions.KeySeparatorSubstitutor,
                    MdmWorkOrdersMetrics.WorkOrdersScopeName.SubstituteMetricKeySeparators(),
                    MdmWorkOrdersMetrics.WorkOrdersScopeVersion.SubstituteMetricKeySeparators(),
                    MdmWorkOrdersMetrics.EnelMeterCmoSentRequestMessagesMetricName.SubstituteMetricKeySeparators(),
                    MdmWorkOrdersMetrics.WorkOrdersScopeVersion.SubstituteMetricKeySeparators(),
                    TrnMetricsExtensions.MetricCodeSuffix);
                UnitOfWork.MetaMetrics.DetailMetaMetrics.MetaEnelMeterCmoSentRequestMessages.Add(
                    1,
                    now,
                    hostId,
                    null,
                    null,
                    BuildMetaMetricAttributes(
                        completeMetricName,
                        nameof(Messages.MetaMetricsFriendlyMetricNameEnelMeterCmoSentRequestMessages),
                        nameof(Messages.MetaMetricsMetricDescriptionEnelMeterCmoSentRequestMessages),
                        nameof(Messages.MetaMetricsUnitOfMeasureMessagesPerMinute),
                        nameof(Messages.MetaMetricsGroupNameTelemanagement),
                        nameof(Messages.MetaMetricsGroupDescriptionTelemanagement)));

                completeMetricName = string.Join(TrnMetricsExtensions.KeySeparatorSubstitutor,
                    MdmWorkOrdersMetrics.WorkOrdersScopeName.SubstituteMetricKeySeparators(),
                    MdmWorkOrdersMetrics.WorkOrdersScopeVersion.SubstituteMetricKeySeparators(),
                    MdmWorkOrdersMetrics.EnelMeterCmoAcquiredResponseMessagesMetricName.SubstituteMetricKeySeparators(),
                    MdmWorkOrdersMetrics.WorkOrdersScopeVersion.SubstituteMetricKeySeparators(),
                    TrnMetricsExtensions.MetricCodeSuffix);
                UnitOfWork.MetaMetrics.DetailMetaMetrics.MetaEnelMeterCmoAcquiredResponseMessages.Add(
                    1,
                    now,
                    hostId,
                    null,
                    null,
                    BuildMetaMetricAttributes(
                        completeMetricName,
                        nameof(Messages.MetaMetricsFriendlyMetricNameEnelMeterCmoAcquiredResponseMessages),
                        nameof(Messages.MetaMetricsMetricDescriptionEnelMeterCmoAcquiredResponseMessages),
                        nameof(Messages.MetaMetricsUnitOfMeasureMessagesPerMinute),
                        nameof(Messages.MetaMetricsGroupNameTelemanagement),
                        nameof(Messages.MetaMetricsGroupDescriptionTelemanagement)));

                completeMetricName = string.Join(TrnMetricsExtensions.KeySeparatorSubstitutor,
                    MdmWorkOrdersMetrics.WorkOrdersScopeName.SubstituteMetricKeySeparators(),
                    MdmWorkOrdersMetrics.WorkOrdersScopeVersion.SubstituteMetricKeySeparators(),
                    MdmWorkOrdersMetrics.EnelMeterCmoAcquiredPublishMessagesMetricName.SubstituteMetricKeySeparators(),
                    MdmWorkOrdersMetrics.WorkOrdersScopeVersion.SubstituteMetricKeySeparators(),
                    TrnMetricsExtensions.MetricCodeSuffix);
                UnitOfWork.MetaMetrics.DetailMetaMetrics.MetaEnelMeterCmoAcquiredPublishMessages.Add(
                    1,
                    now,
                    hostId,
                    null,
                    null,
                    BuildMetaMetricAttributes(
                        completeMetricName,
                        nameof(Messages.MetaMetricsFriendlyMetricNameEnelMeterCmoAcquiredPublishMessages),
                        nameof(Messages.MetaMetricsMetricDescriptionEnelMeterCmoAcquiredPublishMessages),
                        nameof(Messages.MetaMetricsUnitOfMeasureMessagesPerMinute),
                        nameof(Messages.MetaMetricsGroupNameTelemanagement),
                        nameof(Messages.MetaMetricsGroupDescriptionTelemanagement)));

                completeMetricName = string.Join(TrnMetricsExtensions.KeySeparatorSubstitutor,
                    MdmWorkOrdersMetrics.WorkOrdersScopeName.SubstituteMetricKeySeparators(),
                    MdmWorkOrdersMetrics.WorkOrdersScopeVersion.SubstituteMetricKeySeparators(),
                    MdmWorkOrdersMetrics.MdmwCmoSentItemsMetricName.SubstituteMetricKeySeparators(),
                    MdmWorkOrdersMetrics.WorkOrdersScopeVersion.SubstituteMetricKeySeparators(),
                    TrnMetricsExtensions.MetricCodeSuffix);
                UnitOfWork.MetaMetrics.DetailMetaMetrics.MetaMdmwCmoSentItems.Add(
                    1,
                    now,
                    hostId,
                    null,
                    null,
                    BuildMetaMetricAttributes(
                        completeMetricName,
                        nameof(Messages.MetaMetricsFriendlyMetricNameMdmwCmoSentItems),
                        nameof(Messages.MetaMetricsMetricDescriptionMdmwCmoSentItems),
                        nameof(Messages.MetaMetricsUnitOfMeasureMessagesPerMinute),
                        nameof(Messages.MetaMetricsGroupNameTelemanagement),
                        nameof(Messages.MetaMetricsGroupDescriptionTelemanagement)));
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, "Could not update work order meta-metrics");
            }
        }

        private TrnTelemData[] BuildMetaMetricAttributes(string completeMetricName, string friendlyMetricNameResourceName, string metricDescriptionResourceName, string unitOfMeasureResourceName, string groupNameResourceName, string groupDescriptionResourceName)
        {
            var attributes = new List<TrnTelemData>()
            {
                new TrnTelemData(TagKeyMetaMetricsMetricCode, completeMetricName),
                new TrnTelemData(TagKeyMetaMetricsAppCode, AppInfoCode),

                BuildTelemData(TagKeyMetaMetricsFriendlyMetricName, friendlyMetricNameResourceName),
                BuildTelemData(TagKeyMetaMetricsFriendlyMetricName, friendlyMetricNameResourceName, TrnLanguage.EN),
                BuildTelemData(TagKeyMetaMetricsFriendlyMetricName, friendlyMetricNameResourceName, TrnLanguage.IT),

                BuildTelemData(TagKeyMetaMetricsMetricDescription, metricDescriptionResourceName),
                BuildTelemData(TagKeyMetaMetricsMetricDescription, metricDescriptionResourceName, TrnLanguage.EN),
                BuildTelemData(TagKeyMetaMetricsMetricDescription, metricDescriptionResourceName, TrnLanguage.IT),

                BuildTelemData(TagKeyMetaMetricsUnitOfMeasure, unitOfMeasureResourceName),
                BuildTelemData(TagKeyMetaMetricsUnitOfMeasure, unitOfMeasureResourceName, TrnLanguage.EN),
                BuildTelemData(TagKeyMetaMetricsUnitOfMeasure, unitOfMeasureResourceName, TrnLanguage.IT),

                BuildTelemData(TagKeyMetaMetricsGroupName, groupNameResourceName),
                BuildTelemData(TagKeyMetaMetricsGroupName, groupNameResourceName, TrnLanguage.EN),
                BuildTelemData(TagKeyMetaMetricsGroupName, groupNameResourceName, TrnLanguage.IT),

                BuildTelemData(TagKeyMetaMetricsGroupDescription, groupDescriptionResourceName),
                BuildTelemData(TagKeyMetaMetricsGroupDescription, groupDescriptionResourceName, TrnLanguage.EN),
                BuildTelemData(TagKeyMetaMetricsGroupDescription, groupDescriptionResourceName, TrnLanguage.IT),
            };

            return attributes.ToArray();
        }

        private TrnTelemData BuildTelemData(string key, string resourceName, TrnLanguage? language = null) => language switch
        {
            null => new TrnTelemData(key, TryGetLocalizedMessage(resourceName)),
            TrnLanguage.EN => new TrnTelemData($"{key}{LangSuffixEN}", TryGetLocalizedMessage(resourceName, TrnLanguage.EN)),
            TrnLanguage.IT => new TrnTelemData($"{key}{LangSuffixIT}", TryGetLocalizedMessage(resourceName, TrnLanguage.IT)),
            _ => new TrnTelemData(key, TryGetLocalizedMessage(resourceName)),
        };

        private string TryGetLocalizedMessage(string resourceName, TrnLanguage language = TrnLanguage.EN)
        {
            string res = string.Empty;

            try
            {
                var cultureInfo = language.ToCultureInfo();
                res = Messages.ResourceManager.GetString(resourceName, cultureInfo);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteWarning(ex, $"Cannot get metrics localized message for resource: {resourceName}");
                res = resourceName;
            }

            return res;
        }
    }
}
