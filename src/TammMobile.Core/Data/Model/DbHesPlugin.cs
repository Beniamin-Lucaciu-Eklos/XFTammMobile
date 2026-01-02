using System;
using System.Collections.Generic;
using System.Text;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Core.Data
{
    public class DbHesPlugin
    {
        public string Id { get; set; }

        public string CompanyId { get; set; }

        public string Value { get; set; }

        public override string ToString()
        {
            return new TrnStringBuilder(nameof(Id), Id)
                .Add(nameof(CompanyId), CompanyId)
                .Add(nameof(Value), Value);
        }
    }
}
