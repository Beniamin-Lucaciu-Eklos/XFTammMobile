using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Terranova.EIP.Model.Unit;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;

namespace Terranova.EIP.Plugin.MDM.Abstractions.Services
{
    public interface IMdmMassiveStrategyProcessor<TUnitOfWork>
        where TUnitOfWork : class, IMdmUnitOfWork
    {
        Task ApplyCompletedProcessingBaseStrategyAsync<T>(int maxItemsPerIteration, 
                                                            Func<int, CancellationToken, Task<MarkedData<T>>> getDataToBeProcessed, 
                                                            Func<CancellationToken, Task> onFinishWithoutDataToBeProcessed, 
                                                            Func<List<string>, CancellationToken, Task> onFinishProcessing, 
                                                            Func<MarkedData<T>, CancellationToken, Task> onProcessData, 
                                                            Func<T, CancellationToken, Task> onProcessItem, 
                                                            CancellationToken cancellationToken);

        Task ApplyCompletedProcessingBaseStrategyAsync<T>(int maxItemsPerIteration,
                                                            Func<int, CancellationToken, Task<MarkedData<T>>> getDataToBeProcessed,
                                                            Func<CancellationToken, Task> onFinishWithoutDataToBeProcessed,
                                                            Func<List<long>, CancellationToken, Task> onFinishProcessing,
                                                            Func<MarkedData<T>, CancellationToken, Task> onProcessData,
                                                            Func<T, CancellationToken, Task> onProcessItem,
                                                            CancellationToken cancellationToken);

        Task ApplyMassiveProcessingStrategyAsync(int maxItemsPerIteration, Func<int, CancellationToken, Task<int>> getProcessFunction, CancellationToken cancellationToken);

        Task ApplyMassiveProcessingStrategyAsync(int maxItemsPerIteration, int maxIterations, Func<int, CancellationToken, Task<int>> getProcessFunction, CancellationToken cancellationToken);

        Task ApplyProcessingBaseStrategyAsync<T>(int maxItemsPerIteration, int maxIterations, Func<int, CancellationToken, Task<MarkedData<T>>> getDataToBeProcessed, Func<CancellationToken, Task> onFinishWithoutDataToBeProcessed, Func<List<string>, CancellationToken, Task> onFinishProcessing, Func<MarkedData<T>, CancellationToken, Task> onProcessData, Func<T, CancellationToken, Task> onProcessItem, CancellationToken cancellationToken);

        Task ApplyStandardProcessingStrategyAsync<T>(int maxItemsPerIteration, int maxIterations, Func<int, CancellationToken, Task<MarkedData<T>>> getDataToBeProcessed, Func<T, CancellationToken, Task> onProcessItem, Func<CancellationToken, Task> onFinishWithoutDataToBeProcessed, Func<List<string>, CancellationToken, Task> onFinishProcessing, CancellationToken cancellationToken);

        string GetNewProcessingMarker();
        string GetCleanupProcessingMarker();

        long GetNewNumericProcessingMarker();
        long GetCleanupNumericProcessingMarker();
    }

    public class MdmMassiveStrategyProcessor<TUnitOfWork> : IMdmMassiveStrategyProcessor<TUnitOfWork> 
        where TUnitOfWork : class, IMdmUnitOfWork
    {
        private readonly IMdmMassiveProcessingMarker _marker;
        private readonly Func<TUnitOfWork> _getUnitOfWork;

        public MdmMassiveStrategyProcessor(IMdmMassiveProcessingMarker marker, Func<TUnitOfWork> getUnitOfWork)
        {
            _marker = marker;
            _getUnitOfWork = getUnitOfWork ?? throw new ArgumentNullException(nameof(UnitOfWork));
        }

        private TUnitOfWork UnitOfWork => _getUnitOfWork();

        public string GetNewProcessingMarker() => _marker.GetNext();

        public string GetCleanupProcessingMarker() => _marker.GetNextCleanup();

        public long GetNewNumericProcessingMarker() => _marker.GetNextNumeric();

        public long GetCleanupNumericProcessingMarker() => _marker.GetNextNumericCleanup();

        public async Task ApplyCompletedProcessingBaseStrategyAsync<T>(int maxItemsPerIteration,
                                                                        Func<int, CancellationToken, Task<MarkedData<T>>> getDataToBeProcessed,
                                                                        Func<CancellationToken, Task> onFinishWithoutDataToBeProcessed,
                                                                        Func<List<string>, CancellationToken, Task> onFinishProcessing,
                                                                        Func<MarkedData<T>, CancellationToken, Task> onProcessData,
                                                                        Func<T, CancellationToken, Task> onProcessItem,
                                                                        CancellationToken cancellationToken)
        {
            ValidateMaxItemsPerIteration(maxItemsPerIteration);

            ValidateProcessActions(onProcessData, onProcessItem);

            cancellationToken.ThrowIfCancellationRequested();

            using (UnitOfWork.HoldConnection())
            {
                List<string> markers = new List<string>();

                while (true)
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    UnitOfWork.ThrowIfNotConnected();

                    var markedData = await getDataToBeProcessed(maxItemsPerIteration, cancellationToken).ConfigureAwait(false);
                    int itemsCount = markedData?.Items?.Count() ?? 0;

                    if (markedData != null && itemsCount > 0)
                    {
                        markers.Add(markedData.Marker);

                        if (onProcessData != null)
                            await ProcessDataAsync(markedData, onProcessData, cancellationToken).ConfigureAwait(false);

                        if (onProcessItem != null)
                            await ProcessItemsAsync(markedData.Items, onProcessItem, cancellationToken).ConfigureAwait(false);
                    }
                    else
                    {
                        if (onFinishWithoutDataToBeProcessed != null)
                            await onFinishWithoutDataToBeProcessed(cancellationToken).ConfigureAwait(false);
                        break;
                    }
                }

                await onFinishProcessing(markers, cancellationToken).ConfigureAwait(false);
            }
        }

        public async Task ApplyCompletedProcessingBaseStrategyAsync<T>(int maxItemsPerIteration,
                                                                        Func<int, CancellationToken, Task<MarkedData<T>>> getDataToBeProcessed,
                                                                        Func<CancellationToken, Task> onFinishWithoutDataToBeProcessed,
                                                                        Func<List<long>, CancellationToken, Task> onFinishProcessing,
                                                                        Func<MarkedData<T>, CancellationToken, Task> onProcessData,
                                                                        Func<T, CancellationToken, Task> onProcessItem,
                                                                        CancellationToken cancellationToken)
        {
            ValidateMaxItemsPerIteration(maxItemsPerIteration);

            ValidateProcessActions(onProcessData, onProcessItem);

            cancellationToken.ThrowIfCancellationRequested();

            using (UnitOfWork.HoldConnection())
            {
                List<long> markers = new List<long>();

                while (true)
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    UnitOfWork.ThrowIfNotConnected();

                    var markedData = await getDataToBeProcessed(maxItemsPerIteration, cancellationToken).ConfigureAwait(false);
                    int itemsCount = markedData?.Items?.Count() ?? 0;

                    if (markedData != null && itemsCount > 0)
                    {
                        markers.Add(markedData.NumericMarker);

                        if (onProcessData != null)
                            await ProcessDataAsync(markedData, onProcessData, cancellationToken).ConfigureAwait(false);

                        if (onProcessItem != null)
                            await ProcessItemsAsync(markedData.Items, onProcessItem, cancellationToken).ConfigureAwait(false);
                    }
                    else
                    {
                        if (onFinishWithoutDataToBeProcessed != null)
                            await onFinishWithoutDataToBeProcessed(cancellationToken).ConfigureAwait(false);
                        break;
                    }
                }

                await onFinishProcessing(markers, cancellationToken).ConfigureAwait(false);
            }
        }

        public async Task ApplyMassiveProcessingStrategyAsync(int maxItemsPerIteration, Func<int, CancellationToken, Task<int>> getProcessFunction, CancellationToken cancellationToken)
        {
            ValidateMaxItemsPerIteration(maxItemsPerIteration);

            ValidateProcessFunction(getProcessFunction);

            bool toContinueIteration = true;

            while (toContinueIteration)
            {
                cancellationToken.ThrowIfCancellationRequested();

                int itemsCount = await getProcessFunction(maxItemsPerIteration, cancellationToken).ConfigureAwait(false);

                toContinueIteration = itemsCount >= maxItemsPerIteration;
            }
        }

        public async Task ApplyMassiveProcessingStrategyAsync(int maxItemsPerIteration, int maxIterations, Func<int, CancellationToken, Task<int>> getProcessFunction, CancellationToken cancellationToken)
        {
            ValidateMaxItemsPerIteration(maxItemsPerIteration);

            ValidateMaxIterations(maxIterations);

            ValidateProcessFunction(getProcessFunction);

            bool toContinueIteration = true;
            int iterationsCount = 0;

            while (toContinueIteration)
            {
                cancellationToken.ThrowIfCancellationRequested();

                int itemsCount = await getProcessFunction(maxItemsPerIteration, cancellationToken).ConfigureAwait(false);

                iterationsCount += 1;

                toContinueIteration = iterationsCount < maxIterations && (itemsCount >= maxItemsPerIteration);
            }
        }

        public Task ApplyStandardProcessingStrategyAsync<T>(int maxItemsPerIteration, int maxIterations, Func<int, CancellationToken, Task<MarkedData<T>>> getDataToBeProcessed, Func<T, CancellationToken, Task> onProcessItem, Func<CancellationToken, Task> onFinishWithoutDataToBeProcessed, Func<List<string>, CancellationToken, Task> onFinishProcessing, CancellationToken cancellationToken)
        {
            return ApplyProcessingBaseStrategyAsync(maxItemsPerIteration, maxIterations, getDataToBeProcessed, onFinishWithoutDataToBeProcessed, onFinishProcessing, null, onProcessItem, cancellationToken);
        }

        public async Task ApplyProcessingBaseStrategyAsync<T>(int maxItemsPerIteration, int maxIterations,
                                                                    Func<int, CancellationToken, Task<MarkedData<T>>> getDataToBeProcessed,
                                                                    Func<CancellationToken, Task> onFinishWithoutDataToBeProcessed,
                                                                    Func<List<string>, CancellationToken, Task> onFinishProcessing,
                                                                    Func<MarkedData<T>, CancellationToken, Task> onProcessData,
                                                                    Func<T, CancellationToken, Task> onProcessItem,
                                                                    CancellationToken cancellationToken)
        {
            ValidateMaxItemsPerIteration(maxItemsPerIteration);

            ValidateMaxIterations(maxIterations);

            ValidateProcessActions(onProcessData, onProcessItem);

            using (UnitOfWork.HoldConnection())
            {
                bool toContinueIteration = true;
                int iterationsCount = 0;
                List<string> markers = new List<string>();

                while (toContinueIteration)
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    UnitOfWork.ThrowIfNotConnected();

                    var markedData = await getDataToBeProcessed(maxItemsPerIteration, cancellationToken).ConfigureAwait(false);
                    int itemsCount = markedData?.Items?.Count() ?? 0;

                    if (markedData != null && itemsCount > 0)
                    {
                        markers.Add(markedData.Marker);

                        if (onProcessData != null)
                            await ProcessDataAsync(markedData, onProcessData, cancellationToken).ConfigureAwait(false);

                        if (onProcessItem != null)
                            await ProcessItemsAsync(markedData.Items, onProcessItem, cancellationToken).ConfigureAwait(false);
                    }
                    else
                    {
                        if (onFinishWithoutDataToBeProcessed != null)
                            await onFinishWithoutDataToBeProcessed(cancellationToken).ConfigureAwait(false);
                        break;
                    }

                    iterationsCount += 1;

                    toContinueIteration = iterationsCount < maxIterations && (itemsCount >= maxItemsPerIteration);
                }

                await onFinishProcessing(markers, cancellationToken).ConfigureAwait(false);
            }
        }

        private async Task ProcessDataAsync<T>(MarkedData<T> markedData, Func<MarkedData<T>, CancellationToken, Task> onProcessData, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            try
            {
                await onProcessData(markedData, cancellationToken).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                UnitOfWork.ThrowIfNotConnected();
            }
        }

        private async Task ProcessItemsAsync<T>(IEnumerable<T> items, Func<T, CancellationToken, Task> onProcessItem, CancellationToken cancellationToken)
        {
            foreach (var item in items)
            {
                cancellationToken.ThrowIfCancellationRequested();

                try
                {
                    await onProcessItem(item, cancellationToken).ConfigureAwait(false);
                }
                catch (Exception ex)
                {
                    UnitOfWork.Logger.WriteError(ex);
                    UnitOfWork.ThrowIfNotConnected();
                }
            }
        }

        private void ValidateMaxItemsPerIteration(int maxItemsPerIteration)
        {
            if (maxItemsPerIteration <= 0)
                throw new ArgumentOutOfRangeException($"Invalid {nameof(maxItemsPerIteration)} value: {maxItemsPerIteration}");
        }

        private void ValidateMaxIterations(int maxIterations)
        {
            if (maxIterations <= 0)
                throw new ArgumentOutOfRangeException($"Invalid {nameof(maxIterations)} value: {maxIterations}");
        }

        private void ValidateProcessActions<T>(Func<MarkedData<T>, CancellationToken, Task> onProcessData, Func<T, CancellationToken, Task> onProcessItem)
        {
            if (onProcessData == null && onProcessItem == null)
                throw new ArgumentNullException($"Invalid {nameof(onProcessData)} and {nameof(onProcessItem)}");
        }

        private void ValidateProcessFunction(Func<int, CancellationToken, Task<int>> getProcessFunction)
        {
            if (getProcessFunction == null)
                throw new ArgumentNullException(nameof(getProcessFunction));
        }
    }
}
