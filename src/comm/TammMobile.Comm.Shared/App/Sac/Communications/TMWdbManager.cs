using Newtonsoft.Json;
using System;
using System.IO;
using TammMobile.Core.App;
using TammMobile.Core.Devices;
using TammMobile.Core.IO;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.Shared.Sac;

public class TMWdbManager : ITMWdbManager
{
    private string _filePath;
    private Func<ITMDevice> _deviceFactory;

    public TMWdbManager()
    {
        _deviceFactory = () => null;
        CurrentWdb = new CounterRecord();

    }

    public void SetDevice(Func<ITMDevice> deviceFactory, ITMFileStorageOptionsService fileStorageOptions)
    {
        _deviceFactory = deviceFactory ?? throw new ArgumentNullException(nameof(deviceFactory));

        FileStorageOptions = fileStorageOptions ?? throw new ArgumentNullException(nameof(fileStorageOptions));

        CurrentWdb = new CounterRecord();
    }

    public void ResetDevice()
    {
        _deviceFactory = () => null;
        _filePath = null;
        CurrentWdb.Reset();
    }

    private CounterRecord LoadCounterFromFileIfNeeded()
    {
        try
        {
            _filePath = BuildFilePathCounter(Device, FileStorageOptions);

            var json = File.ReadAllText(_filePath);
            var content = JsonConvert.DeserializeObject<CounterRecord>(json, TrnJsonSettings.Default);
            return content;
        }
        catch (Exception)
        {
            return new CounterRecord { Counter = 255, Date = DateTime.Today };
        }
    }

    public byte IncrementAndSaveCounter()
    {
        if (Device is null)
            throw new InvalidOperationException("No device");

        if (!Device.SerialNumber.IsValid)
            throw new InvalidOperationException("No serial number");

        CurrentWdb = LoadCounterFromFileIfNeeded();

        if (!IsValidDate(CurrentWdb.Date))
            CurrentWdb.Reset();

        CurrentWdb.Counter += 1;
        var json = JsonConvert.SerializeObject(CurrentWdb, TrnJsonSettings.Default);
        try
        {
            File.WriteAllText(_filePath, json);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException("Failed to write file");
        }
        return CurrentWdb.Counter;
    }

    private static bool IsValidDate(DateTime date)
    {
        return date == DateTime.Today;
    }

    public static string BuildFilePathCounter(ITMDevice device, ITMFileStorageOptionsService fileStorageOptions)
    {
        var wdbPath = EnsureDeviceWdbPath(fileStorageOptions);

        var filePathBuilder = new TrnStringBuilder()
                                    .Separator("_")
                                    .Add(device.SerialNumber.Value)
                                    .Add(device.Model.Kind.GetDbValue());

        var pathFileName = Path.Combine(wdbPath, $"{filePathBuilder}.json");
        return pathFileName;
    }

    private static string EnsureDeviceWdbPath(ITMFileStorageOptionsService fileStorageOptions)
    {
        var wdbPath = fileStorageOptions.DevicesWdbPath;
        Directory.CreateDirectory(wdbPath);
        return wdbPath;
    }

    private CounterRecord CurrentWdb { get; set; }

    private ITMDevice Device => _deviceFactory?.Invoke();

    private ITMFileStorageOptionsService FileStorageOptions { get; set; }

    private class CounterRecord
    {
        public byte Counter { get; set; }
        public DateTime Date { get; set; }

        public CounterRecord()
        {
            Reset();
        }

        public void Reset()
        {
            Counter = 255;
            Date = DateTime.Today;
        }
    }
}