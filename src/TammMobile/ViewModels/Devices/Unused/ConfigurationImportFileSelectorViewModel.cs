using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TammMobile.Core.BL.Import;
using TammMobile.Core.Services.Devices;
using TammMobile.Core.UnitsOfWork;
using TammMobile.Resources;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Mobile.Core.Commands;
using Terranova.CrossPlatform.Mobile.Core.Navigation;
using Xamarin.Essentials;

namespace TammMobile.ViewModels.Devices
{
    public class ConfigurationImportFileSelectorViewModel : TMViewModel<IDeviceUnitOfWork>
    {
        private PickOptions _filePickerOptions;
        public event EventHandler<ConfigurationFileEventArgs> OnImportConfiguration;

        public ConfigurationImportFileSelectorViewModel(ITrnNavigationService navigationService, ITMUnitOfWorkFactory<IDeviceUnitOfWork> uowFactory)
            : base(navigationService, uowFactory)
        {
            Initialize();
            CreateCommands();
        }

        private void Initialize()
        {
            FilePickerFileType xmlTypeFilePicker = new FilePickerFileType(new Dictionary<DevicePlatform, IEnumerable<string>>
            {
                { DevicePlatform.Android, new[] { "application/xml", "text/xml", "application/atom+xml" } },
                { DevicePlatform.UWP, new[] { ".xml" } },
            });

            _filePickerOptions = new PickOptions
            {
                PickerTitle = "General_FileSelection".GetClientResource(),
                FileTypes = xmlTypeFilePicker
            };
        }

        protected void CreateCommands()
        {
            LoadConfigurationFromFileCommand = new TrnTaskDelegateCommand(LoadConfigurationFromFileAsync).ObservesCanExecute(() => CanExecuteLoadConfigurationFromFileCommand);
            AcquireFileCommand = new TrnTaskDelegateCommand(AcquireFileAsync);
        }

        public async Task BindAsync()
        {
            try
            {
                if (UnitOfWork.Context.Stage is not null)
                {
                    string pathFileName = new ConfigurationImportFolderManager(UnitOfWork.Context.Application.FileStorageOptions.ImportPath, UnitOfWork.Logger)
                        .GetPredefinedFileName(UnitOfWork.Context.User.CompanyId, UnitOfWork.Context.Stage.Device.Model.Kind);
                    XmlFileName = System.IO.Path.GetFileNameWithoutExtension(pathFileName);
                }
                else
                {
                    XmlFileName = null;
                }
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                //intentionally not rethrown
                await Navigation.ShowErrorAsync(ex);
            }
        }

        private async Task LoadConfigurationFromFileAsync()
        {
            try
            {
                string pathFileName = new ConfigurationImportFolderManager(UnitOfWork.Context.Application.FileStorageOptions.ImportPath, UnitOfWork.Logger)
                    .GetPredefinedFileName(UnitOfWork.Context.User.CompanyId, UnitOfWork.Context.Stage.Device.Model.Kind);

                OnImportConfiguration?.Invoke(this, new ConfigurationFileEventArgs(pathFileName));
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                //intentionally not rethrown
                await Navigation.ShowErrorAsync(ex);
            }
        }

        private async Task AcquireFileAsync()
        {
            try
            {
                var file = await FilePicker.PickAsync(_filePickerOptions);
                if (file is not null)
                {
                    XmlFileName = file.FileName;

                    new ConfigurationImportFolderManager(UnitOfWork.Context.Application.FileStorageOptions.ImportPath, UnitOfWork.Logger)
                        .AcquireFile(UnitOfWork.Context.User.CompanyId, UnitOfWork.Context.Stage.Device.Model.Kind, file.FullPath);
                    await BindAsync();
                }
            }
            catch (Exception ex) when (ex is not TaskCanceledException)
            {
                UnitOfWork.Logger.WriteError(ex);
                //intentionally not rethrown
                await Navigation.ShowErrorAsync(ex);
            }
        }

        private string _xmlFileName;
        public string XmlFileName
        {
            get => _xmlFileName;
            set
            {
                SetProperty(ref _xmlFileName, value);
                CanExecuteLoadConfigurationFromFileCommand = !_xmlFileName.IsNullOrWhiteSpace();
            }
        }

        private bool _canExecuteLoadConfigurationFromFile;
        public bool CanExecuteLoadConfigurationFromFileCommand
        {
            get => _canExecuteLoadConfigurationFromFile;
            set => SetProperty(ref _canExecuteLoadConfigurationFromFile, value);
        }

        public TrnTaskDelegateCommand LoadConfigurationFromFileCommand { get; protected set; }

        public TrnTaskDelegateCommand AcquireFileCommand { get; protected set; }
    }

    public class ConfigurationFileEventArgs : EventArgs
    {
        public ConfigurationFileEventArgs(string path)
        {
            Path = path;
        }

        public string Path { get; protected set; }
    }
}
