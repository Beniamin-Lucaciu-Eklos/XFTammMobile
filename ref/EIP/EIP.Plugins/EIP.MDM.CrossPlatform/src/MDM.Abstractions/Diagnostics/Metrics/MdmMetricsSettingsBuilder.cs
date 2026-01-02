using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Diagnostics;

namespace Terranova.EIP.Plugin.MDM.Abstractions.Diagnostics
{
    [ExcludeFromCodeCoverage]
    public class MdmMetricsSettingsBuilder : TrnMetricsSettingsBuilder<MdmMetricsSettings, MdmMetricsSettingsBuilder>
    {
        public MdmMetricsSettingsBuilder(MdmMetricsSettings settings)
            : base(settings)
        {
        }

        public override MdmMetricsSettingsBuilder Acquire(MdmMetricsSettings entity)
        {
            if (entity != null && entity != Value)
            {
                base.Acquire(entity);

                Value.ProcessingAndExportEnabled = entity.ProcessingAndExportEnabled;

                Value.EnelMeterLoadProfileAcquiredMessagesMetricEnabled = entity.EnelMeterLoadProfileAcquiredMessagesMetricEnabled;
                Value.EnelMeterLoadProfileInsertedItemsMetricEnabled = entity.EnelMeterLoadProfileInsertedItemsMetricEnabled;
                Value.McdmLoadProfileProcessedItemsMetricEnabled = entity.McdmLoadProfileProcessedItemsMetricEnabled;

                Value.EnelMeterReadingAcquiredMessagesMetricEnabled = entity.EnelMeterReadingAcquiredMessagesMetricEnabled;
                Value.EnelMeterReadingInsertedItemsMetricEnabled = entity.EnelMeterReadingInsertedItemsMetricEnabled;
                Value.McdmReadingProcessedItemsMetricEnabled = entity.McdmReadingProcessedItemsMetricEnabled;

                Value.EnelMeterCmoSentRequestMessagesMetricEnabled = entity.EnelMeterCmoSentRequestMessagesMetricEnabled;
                Value.EnelMeterCmoAcquiredResponseMessagesMetricEnabled = entity.EnelMeterCmoAcquiredResponseMessagesMetricEnabled;
                Value.EnelMeterCmoAcquiredPublishMessagesMetricEnabled = entity.EnelMeterCmoAcquiredPublishMessagesMetricEnabled;
                Value.MdmwCmoSentItemsMetricEnabled = entity.MdmwCmoSentItemsMetricEnabled;

                Value.StartValidityDate = entity.StartValidityDate;
            }

            return this;
        }

        public override MdmMetricsSettingsBuilder ResetToDefaults()
        {
            base.ResetToDefaults();

            Value.ProcessingAndExportEnabled = false;

            Value.EnelMeterLoadProfileAcquiredMessagesMetricEnabled = false;
            Value.EnelMeterLoadProfileInsertedItemsMetricEnabled = false;
            Value.McdmLoadProfileProcessedItemsMetricEnabled = false;

            Value.EnelMeterReadingAcquiredMessagesMetricEnabled = false;
            Value.EnelMeterReadingInsertedItemsMetricEnabled = false;
            Value.McdmReadingProcessedItemsMetricEnabled = false;

            Value.EnelMeterCmoSentRequestMessagesMetricEnabled = false;
            Value.EnelMeterCmoAcquiredResponseMessagesMetricEnabled = false;
            Value.EnelMeterCmoAcquiredPublishMessagesMetricEnabled = false;
            Value.MdmwCmoSentItemsMetricEnabled = false;

            Value.StartValidityDate = DateTime.MinValue;

            return this;
        }

        public override MdmMetricsSettings Build()
        {
            return base.Build();
        }

        public virtual MdmMetricsSettingsBuilder ProcessingAndExportEnabled(bool value)
        {
            Value.ProcessingAndExportEnabled = value;
            return this;
        }

        public virtual MdmMetricsSettingsBuilder EnelMeterLoadProfileAcquiredMessagesMetricEnabled(bool value)
        {
            Value.EnelMeterLoadProfileAcquiredMessagesMetricEnabled = value;
            return this;
        }

        public virtual MdmMetricsSettingsBuilder EnelMeterLoadProfileInsertedItemsMetricEnabled(bool value)
        {
            Value.EnelMeterLoadProfileInsertedItemsMetricEnabled = value;
            return this;
        }

        public virtual MdmMetricsSettingsBuilder McdmLoadProfileProcessedItemsMetricEnabled(bool value)
        {
            Value.McdmLoadProfileProcessedItemsMetricEnabled = value;
            return this;
        }

        public virtual MdmMetricsSettingsBuilder GMELoadProfileAcquiredMessagesMetricEnabled(bool value)
        {
            Value.GMELoadProfileAcquiredMessagesMetricEnabled = value;
            return this;
        }

        public virtual MdmMetricsSettingsBuilder GMELoadProfileInsertedMessagesMetricEnabled(bool value)
        {
            Value.GMELoadProfileInsertedItemsMetricEnabled = value;
            return this;
        }

        public virtual MdmMetricsSettingsBuilder EnelMeterReadingAcquiredMessagesMetricEnabled(bool value)
        {
            Value.EnelMeterReadingAcquiredMessagesMetricEnabled = value;
            return this;
        }

        public virtual MdmMetricsSettingsBuilder EnelMeterReadingInsertedItemsMetricEnabled(bool value)
        {
            Value.EnelMeterReadingInsertedItemsMetricEnabled = value;
            return this;
        }

        public virtual MdmMetricsSettingsBuilder McdmReadingProcessedItemsMetricEnabled(bool value)
        {
            Value.McdmReadingProcessedItemsMetricEnabled = value;
            return this;
        }

        public virtual MdmMetricsSettingsBuilder GMEReadingAcquiredMessagesMetricEnabled(bool value)
        {
            Value.GMEReadingAcquiredMessagesMetricEnabled = value;
            return this;
        }

        public virtual MdmMetricsSettingsBuilder GMEReadingInsertedMessagesMetricEnabled(bool value)
        {
            Value.GMEReadingInsertedItemsMetricEnabled = value;
            return this;
        }

        public virtual MdmMetricsSettingsBuilder EnelMeterCmoSentRequestMessagesMetricEnabled(bool value)
        {
            Value.EnelMeterCmoSentRequestMessagesMetricEnabled = value;
            return this;
        }

        public virtual MdmMetricsSettingsBuilder EnelMeterCmoAcquiredResponseMessagesMetricEnabled(bool value)
        {
            Value.EnelMeterCmoAcquiredResponseMessagesMetricEnabled = value;
            return this;
        }

        public virtual MdmMetricsSettingsBuilder EnelMeterCmoAcquiredPublishMessagesMetricEnabled(bool value)
        {
            Value.EnelMeterCmoAcquiredPublishMessagesMetricEnabled = value;
            return this;
        }

        public virtual MdmMetricsSettingsBuilder MdmwCmoSentItemsMetricEnabled(bool value)
        {
            Value.MdmwCmoSentItemsMetricEnabled = value;
            return this;
        }

        public virtual MdmMetricsSettingsBuilder StartValidityDate(DateTime value)
        {
            Value.StartValidityDate = value;
            return this;
        }
    }
}
