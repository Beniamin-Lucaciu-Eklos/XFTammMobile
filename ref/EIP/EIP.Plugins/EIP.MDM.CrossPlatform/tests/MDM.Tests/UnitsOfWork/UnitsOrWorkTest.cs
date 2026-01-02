using System;
using Terranova.EIP.Plugin.MDM.BL.UnitsOfWork.V1;
using Xunit;

namespace Terranova.EIP.Plugin.MDM.Tests.UnitsOfWork
{
    public class UnitsOrWorkTest : MdmParallelTester
    {
        [Fact]
        public void TestConcurrentTransaction()
        {
            try
            {
                //List<Task> tasks = new List<Task>();
                //CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();

                //tasks.Add(Task.Run(() =>
                //{
                //    var ctxSwModuleActivation = GetNewTestDBContext(GetNewTestDataContext(), DependencyResolverV1.GetEncryptor());

                //    using (var uow = DependencyResolverV1.GetSwModuleActivationInfoV1UnitOfWork(ctxSwModuleActivation))
                //    {
                //        uow.AttachCancellationToken(cancellationTokenSource);

                //        uow.Transactional(inTransaction =>
                //        {
                //            var item = SampleDto.BuildSwModuleActivationInfoV1(ctxSwModuleActivation);

                //            var outcome = uow.SwModuleActivationInfoV1Service.UpdateForDataSetApi(new List<SwModuleActivationInfoV1>() { item });

                //            inTransaction.Cancel = true;
                //        });
                //    }
                //}));

                //tasks.Add(Task.Run(() =>
                //{
                //    var ctxTammMobileSetting = GetNewTestDBContext(GetNewTestDataContext(), DependencyResolverV1.GetEncryptor());

                //    using (var uow = DependencyResolverV1.GetTammMobileV1UnitOfWork(ctxTammMobileSetting))
                //    {
                //        uow.AttachCancellationToken(cancellationTokenSource);

                //        //var outcome = uow.TammMobileSettingV1Service.UpdateForApi(CompanyV1, TammMobileSettingsEditV1);

                //inTransaction.Cancel = true;
                //    }
                //}));

                //Task.WaitAll(tasks.ToArray());
            }
            catch (Exception ex)
            {
                Assert.True(false, Terranova.CrossPlatform.Core.Abstractions.TrnLogger.GetBaseAndExceptionMessage(ex));
            }
        }

        [Fact]
        public void TestInTransactionError()
        {
            try
            {
                using (var uow = new MdmV1UnitOfWork(TestContext))
                {
                    uow.Transactional(inTransaction =>
                    {
                        throw new InvalidCastException();
                    },
                    afterCommit =>
                    {
                        Assert.True(false, "Exception was ignored");
                    });
                }
            }
            catch (Exception ex)
            {
                Assert.IsAssignableFrom<InvalidCastException>(ex.GetBaseException());
            }
        }

        [Fact]
        public void TestInTransactionErrorWithoutRethrowing()
        {
            try
            {
                using (var uow = new MdmV1UnitOfWork(TestContext))
                {
                    uow.Transactional(inTransaction =>
                    {
                        inTransaction.IsRethrowDisabled = true;

                        throw new InvalidCastException();
                    },
                    afterCommit =>
                    {
                        Assert.True(false, "Exception was ignored");
                    },
                    afterRollbackByError =>
                    {
                    });
                }
            }
            catch (Exception)
            {
                Assert.True(false, "IsRethrowDisabled was ignored");
            }
        }

        [Fact]
        public void TestInTransactionCancel()
        {
            using (var uow = new MdmV1UnitOfWork(TestContext))
            {
                bool rollbacked = false;

                uow.Transactional(inTransaction =>
                {
                    inTransaction.Cancel = true;
                },
                afterCommit => { },
                afterRollbackByError => { },
                afterRollback =>
                {
                    rollbacked = true;
                });

                Assert.True(rollbacked);
            }
        }
    }
}