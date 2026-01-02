using System;
using Terranova.CrossPlatform.Core.Diagnostics;

namespace Terranova.Tamm.SharedLibraries.Test;

public class TslMetricsOptionsBuilder : TrnMetricsSettingsBuilder<TslMetricsOptions, TslMetricsOptionsBuilder>
{
    public TslMetricsOptionsBuilder(TslMetricsOptions settings)
        : base(settings)
    {
    }

    public override TslMetricsOptionsBuilder Acquire(TslMetricsOptions entity)
    {
        if (entity is not null && entity != Value)
        {
            base.Acquire(entity);

            Value.ProcessingAndExportEnabled = entity.ProcessingAndExportEnabled;
            Value.EnelMeterLoadProfileAcquiredMessagesMetricEnabled = entity.EnelMeterLoadProfileAcquiredMessagesMetricEnabled;
            Value.EnelMeterInsertedLoadProfilesMetricEnabled = entity.EnelMeterInsertedLoadProfilesMetricEnabled;
            Value.McdmProcessedLoadProfilesMetricEnabled = entity.McdmProcessedLoadProfilesMetricEnabled;
            Value.StartValidityDate = entity.StartValidityDate;
        }

        return this;
    }

    public override TslMetricsOptionsBuilder ResetToDefaults()
    {
        base.ResetToDefaults();

        Value.ProcessingAndExportEnabled = false;
        Value.EnelMeterLoadProfileAcquiredMessagesMetricEnabled = false;
        Value.EnelMeterInsertedLoadProfilesMetricEnabled = false;
        Value.McdmProcessedLoadProfilesMetricEnabled = false;
        Value.StartValidityDate = DateTime.MinValue;

        return this;
    }

    public override TslMetricsOptions Build()
    {
        return base.Build();
    }

    public virtual TslMetricsOptionsBuilder ProcessingAndExportEnabled(bool value)
    {
        Value.ProcessingAndExportEnabled = value;
        return this;
    }

    public virtual TslMetricsOptionsBuilder EnelLoadProfileAcquiredMessagesMetricEnabled(bool value)
    {
        Value.EnelMeterLoadProfileAcquiredMessagesMetricEnabled = value;
        return this;
    }

    public virtual TslMetricsOptionsBuilder EnelInsertedLoadProfilesMetricEnabled(bool value)
    {
        Value.EnelMeterInsertedLoadProfilesMetricEnabled = value;
        return this;
    }

    public virtual TslMetricsOptionsBuilder McdmProcessedLoadProfilesMetricEnabled(bool value)
    {
        Value.McdmProcessedLoadProfilesMetricEnabled = value;
        return this;
    }

    public virtual TslMetricsOptionsBuilder StartValidityDate(DateTime value)
    {
        Value.StartValidityDate = value;
        return this;
    }
}
