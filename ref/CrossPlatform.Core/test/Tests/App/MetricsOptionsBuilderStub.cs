using System;
using Terranova.CrossPlatform.Core.Diagnostics;

namespace Terranova.CrossPlatform.Core.Tests;

public class MetricsOptionsBuilderStub : TrnMetricsSettingsBuilder<MetricsOptionsStub, MetricsOptionsBuilderStub>
{
    public MetricsOptionsBuilderStub(MetricsOptionsStub settings)
        : base(settings)
    {
    }

    public override MetricsOptionsBuilderStub Acquire(MetricsOptionsStub entity)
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

    public override MetricsOptionsBuilderStub ResetToDefaults()
    {
        base.ResetToDefaults();

        Value.ProcessingAndExportEnabled = false;
        Value.EnelMeterLoadProfileAcquiredMessagesMetricEnabled = false;
        Value.EnelMeterInsertedLoadProfilesMetricEnabled = false;
        Value.McdmProcessedLoadProfilesMetricEnabled = false;
        Value.StartValidityDate = DateTime.MinValue;

        return this;
    }

    public override MetricsOptionsStub Build()
    {
        return base.Build();
    }

    public virtual MetricsOptionsBuilderStub ProcessingAndExportEnabled(bool value)
    {
        Value.ProcessingAndExportEnabled = value;
        return this;
    }

    public virtual MetricsOptionsBuilderStub EnelLoadProfileAcquiredMessagesMetricEnabled(bool value)
    {
        Value.EnelMeterLoadProfileAcquiredMessagesMetricEnabled = value;
        return this;
    }

    public virtual MetricsOptionsBuilderStub EnelInsertedLoadProfilesMetricEnabled(bool value)
    {
        Value.EnelMeterInsertedLoadProfilesMetricEnabled = value;
        return this;
    }

    public virtual MetricsOptionsBuilderStub McdmProcessedLoadProfilesMetricEnabled(bool value)
    {
        Value.McdmProcessedLoadProfilesMetricEnabled = value;
        return this;
    }

    public virtual MetricsOptionsBuilderStub StartValidityDate(DateTime value)
    {
        Value.StartValidityDate = value;
        return this;
    }
}
