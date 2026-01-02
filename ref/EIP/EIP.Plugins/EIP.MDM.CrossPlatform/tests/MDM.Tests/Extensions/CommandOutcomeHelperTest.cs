using System;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Xunit;

namespace Terranova.EIP.Plugin.MDM.Tests.Extensions
{
    public class CommandOutcomeHelperTest : MdmParallelTester
    {
        [Fact]
        public void ParseTammHesOutcomeContentForInternalCommandTest()
        {
            var ticket = Guid.NewGuid();
            var outcome = new TammHesCommandActionRequestV1()
            {
                ExecutionDate = new DateTime(2022, 05, 26, 11, 34, 05),
                ExternalId = ticket.ToString(),
                DeliveredDate = DateTime.Now,
                Status = MdmCommandRequestedStatus.Completed,
            };
            string raw = outcome.SerializeAsJson(TestContext);
            var cmd = CommandOutcomeHelper.ParseTammHesOutcomeContentForInternalCommand(raw, TestContext);

            AssertTrue(cmd.HesTicket.Value == ticket);
            Validate(cmd.ExecutionDate, outcome.ExecutionDate, true);
            AssertTrue(cmd.Status == MdmCommandStatus.Completed);
            AssertTrue(cmd.FailureInfo?.Code.IsNullOrEmpty() ?? true);
            AssertTrue(cmd.FailureInfo?.Message.IsNullOrEmpty() ?? true);

            outcome = new TammHesCommandActionRequestV1()
            {
                ExecutionDate = new DateTime(2022, 05, 26, 12, 44, 05),
                ExternalId = ticket.ToString(),
                Status = MdmCommandRequestedStatus.Failed,
            };
            raw = outcome.SerializeAsJson(TestContext);
            cmd = CommandOutcomeHelper.ParseTammHesOutcomeContentForInternalCommand(raw, TestContext);

            AssertTrue(cmd.HesTicket.Value == ticket);
            Validate(cmd.ExecutionDate, outcome.ExecutionDate, true);
            AssertTrue(cmd.Status == MdmCommandStatus.Failed);
            AssertTrue(cmd.FailureInfo?.Code.IsNullOrEmpty() ?? true);
            AssertTrue(cmd.FailureInfo?.Message.IsNullOrEmpty() ?? true);

            string errorCode = "ErrorCode";
            string errorMessage = "Generic error";
            outcome.FailureInfo = new FailureInfoV1
            {
                Code = errorCode,
                Message = errorMessage
            };

            raw = outcome.SerializeAsJson(TestContext);
            cmd = CommandOutcomeHelper.ParseTammHesOutcomeContentForInternalCommand(raw, TestContext);

            AssertTrue(cmd.HesTicket.Value == ticket);
            Validate(cmd.ExecutionDate, outcome.ExecutionDate, true);
            AssertTrue(cmd.Status == MdmCommandStatus.Failed);
            AssertTrue(cmd.FailureInfo.Code == errorCode);
            AssertTrue(cmd.FailureInfo.Message == errorMessage);

            outcome = new TammHesCommandActionRequestV1()
            {
                ExternalId = ticket.ToString(),
                Status = MdmCommandRequestedStatus.Delivered,
            };

            raw = outcome.SerializeAsJson(TestContext);
            cmd = CommandOutcomeHelper.ParseTammHesOutcomeContentForInternalCommand(raw, TestContext);

            AssertTrue(cmd.HesTicket.Value == ticket);
            Assert.False(cmd.ExecutionDate.HasValue);
            AssertTrue(cmd.Status == MdmCommandStatus.Pending);
            AssertTrue(cmd.FailureInfo?.Code.IsNullOrEmpty() ?? true);
            AssertTrue(cmd.FailureInfo?.Message.IsNullOrEmpty() ?? true);
        }


        [Fact]
        public void ParseTammHesResponseAsOutcomeForInternalCommandTest()
        {
            var ticket = Guid.NewGuid();

            var response = new TammHesCommandResponseV1()
            {
                ExecutionDate = new DateTime(2022, 05, 26, 11, 34, 05),
                Ticket = ticket,
                ErrorCode = 0,
            };

            string raw = response.SerializeAsJson(TestContext);
            var cmd = CommandOutcomeHelper.ParseTammHesResponseAsOutcomeForInternalCommand(raw, TestContext);

            AssertTrue(cmd.HesTicket.Value == ticket);
            Validate(cmd.ExecutionDate, response.ExecutionDate, true);
            AssertTrue(cmd.Status == MdmCommandStatus.Completed);
            AssertTrue(cmd.FailureInfo?.Code.IsNullOrEmpty() ?? true);
            AssertTrue(cmd.FailureInfo?.Message.IsNullOrEmpty() ?? true);

            response.ErrorDescription = "Error";

            raw = response.SerializeAsJson(TestContext);
            cmd = CommandOutcomeHelper.ParseTammHesResponseAsOutcomeForInternalCommand(raw, TestContext);

            AssertTrue(cmd.Status == MdmCommandStatus.Completed);
            AssertTrue(cmd.FailureInfo?.Code.IsNullOrEmpty() ?? true);
            AssertTrue(cmd.FailureInfo?.Message.IsNullOrEmpty() ?? true);

            response.ErrorCode = 1;

            raw = response.SerializeAsJson(TestContext);
            cmd = CommandOutcomeHelper.ParseTammHesResponseAsOutcomeForInternalCommand(raw, TestContext);

            AssertTrue(cmd.Status == MdmCommandStatus.Failed);
            AssertTrue(cmd.FailureInfo.Code == MdmCommandErrorCode.GenericError);
            AssertTrue(cmd.FailureInfo.Message == $"{response.ErrorCode}{TrnSeparators.ValuesSeparator}{response.ErrorDescription}");
        }
    }
}
