using System.Collections.Generic;
using System.Text;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WorkOrders;
using Xunit;

namespace Terranova.EIP.Plugin.MDM.Tests.DAL.Repositories
{
    [Collection(NonParallelCollection)]
    public class WorkOrderV1RepositoryTest : MdmNonParallelTester
    {
        public static IEnumerable<object[]> BuildStartDateTestData_ValidErrorCode()
        {
            yield return new object[] { MdmWorkOrderErrorCode.Expired, false, null };
            yield return new object[] { MdmWorkOrderErrorCode.Expired, true, null };
            yield return new object[] { MdmWorkOrderErrorCode.Expired, true, "errorMessage" };
            yield return new object[] { MdmWorkOrderErrorCode.Expired, true, $"errorMessage{TrnSeparators.ValuesSeparator}...{TrnSeparators.ValuesSeparator}....{TrnSeparators.ValuesSeparator}...{TrnSeparators.ValuesSeparator}errorMessageN" };
            yield return new object[] { MdmWorkOrderErrorCode.Canceled, false, null };
            yield return new object[] { MdmWorkOrderErrorCode.Canceled, true, null };
            yield return new object[] { MdmWorkOrderErrorCode.Canceled, true, "errorMessage" };
            yield return new object[] { MdmWorkOrderErrorCode.Canceled, true, $"errorMessage{TrnSeparators.ValuesSeparator}...{TrnSeparators.ValuesSeparator}....{TrnSeparators.ValuesSeparator}...{TrnSeparators.ValuesSeparator}errorMessageN" };
            yield return new object[] { MdmWorkOrderErrorCode.NoDataRetrieved, false, null };
            yield return new object[] { MdmWorkOrderErrorCode.NoDataRetrieved, true, null };
            yield return new object[] { MdmWorkOrderErrorCode.NoDataRetrieved, true, "errorMessage" };
            yield return new object[] { MdmWorkOrderErrorCode.NoDataRetrieved, true, $"errorMessage{TrnSeparators.ValuesSeparator}...{TrnSeparators.ValuesSeparator}....{TrnSeparators.ValuesSeparator}...{TrnSeparators.ValuesSeparator}errorMessageN" };
            yield return new object[] { MdmWorkOrderErrorCode.NotificationFailed, false, null };
            yield return new object[] { MdmWorkOrderErrorCode.NotificationFailed, true, null };
            yield return new object[] { MdmWorkOrderErrorCode.NotificationFailed, true, "errorMessage" };
            yield return new object[] { MdmWorkOrderErrorCode.NotificationFailed, true, $"errorMessage{TrnSeparators.ValuesSeparator}...{TrnSeparators.ValuesSeparator}....{TrnSeparators.ValuesSeparator}...{TrnSeparators.ValuesSeparator}errorMessageN" };
            yield return new object[] { MdmWorkOrderErrorCode.MasterfilesValidationFailed, false, null };
            yield return new object[] { MdmWorkOrderErrorCode.MasterfilesValidationFailed, true, null };
            yield return new object[] { MdmWorkOrderErrorCode.MasterfilesValidationFailed, true, "errorMessage" };
            yield return new object[] { MdmWorkOrderErrorCode.MasterfilesValidationFailed, true, $"errorMessage{TrnSeparators.ValuesSeparator}...{TrnSeparators.ValuesSeparator}....{TrnSeparators.ValuesSeparator}...{TrnSeparators.ValuesSeparator}errorMessageN" };
            yield return new object[] { MdmWorkOrderErrorCode.CommandCreationFailed, false, null };
            yield return new object[] { MdmWorkOrderErrorCode.CommandCreationFailed, true, null };
            yield return new object[] { MdmWorkOrderErrorCode.CommandCreationFailed, true, "errorMessage" };
            yield return new object[] { MdmWorkOrderErrorCode.CommandCreationFailed, true, $"errorMessage{TrnSeparators.ValuesSeparator}...{TrnSeparators.ValuesSeparator}....{TrnSeparators.ValuesSeparator}...{TrnSeparators.ValuesSeparator}errorMessageN" };            
            yield return new object[] { MdmWorkOrderErrorCode.ExecutionMacroPhaseFailed, false, null };
            yield return new object[] { MdmWorkOrderErrorCode.ExecutionMacroPhaseFailed, true, null };
            yield return new object[] { MdmWorkOrderErrorCode.ExecutionMacroPhaseFailed, true, "errorMessage" };
            yield return new object[] { MdmWorkOrderErrorCode.ExecutionMacroPhaseFailed, true, $"errorMessage{TrnSeparators.ValuesSeparator}...{TrnSeparators.ValuesSeparator}....{TrnSeparators.ValuesSeparator}...{TrnSeparators.ValuesSeparator}errorMessageN" };
        }

        [Theory, MemberData(nameof(BuildStartDateTestData_ValidErrorCode))]
        public void WorkOrderV1RepositoryTest_MapFailureInfo_ValidErrorCode(string mdmErrorCode, bool appendValuesSeparatorAfterinternalCode, string errorMsg)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                var internalErrorCode = WorkOrderV1MappingHelper.MapMdmErrorCodeToInternalErrorCode(mdmErrorCode);

                var strBuilder = new StringBuilder();
                strBuilder.Append(internalErrorCode);

                if (appendValuesSeparatorAfterinternalCode)
                    strBuilder.Append(TrnSeparators.ValuesSeparator);

                if (!errorMsg.IsNullOrEmpty())
                    strBuilder.Append(errorMsg);

                var fstd = strBuilder.ToString();

                var mappedFailureInfo1 = WorkOrderV1MappingHelper.MapFailureInfo(fstd, uow.Context);

                Assert.Equal(mappedFailureInfo1.Code, mdmErrorCode);

                var checkErrorMsg = !errorMsg.IsNullOrEmpty();

                if (checkErrorMsg)
                    Assert.Equal(mappedFailureInfo1.Message, errorMsg);
                else
                    Assert.Equal(mappedFailureInfo1.Message, MdmWorkOrderErrorCodeExtensions.GetWorkOrderErrorCodeResource(mappedFailureInfo1.Code, TestContext.Resources, TestContext.User.GetCultureInfo()));
            }
        }

        public static IEnumerable<object[]> BuildStartDateTestData_InvalidErrorCode()
        {
            yield return new object[] { null, null };
            yield return new object[] { "XXXX|YYYYY", "XXXX|YYYYY" };
        }

        [Theory, MemberData(nameof(BuildStartDateTestData_InvalidErrorCode))]
        public void WorkOrderV1RepositoryTest_MapFailureInfo_InvalidErrorCode(string fstd, string expectedMappedErrorMsg)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                var mappedFailureInfo1 = WorkOrderV1MappingHelper.MapFailureInfo(fstd, uow.Context);

                Assert.True(mappedFailureInfo1.Code == null);

                if (expectedMappedErrorMsg.IsNullOrEmpty())
                    Assert.True(mappedFailureInfo1.Message == null);
                else
                    Assert.Equal(mappedFailureInfo1.Message, expectedMappedErrorMsg);
            }
        }
    }
}
