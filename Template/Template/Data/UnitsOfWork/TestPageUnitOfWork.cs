using System;
using System.Collections.Generic;
using System.Text;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Mobile.Template.Data;

namespace Terranova.CrossPlatform.Mobile.Template.UnitsOfWork
{
    public class TestPageUnitOfWork: TemplateUnitOfWork
    {
        public TestPageUnitOfWork(ITemplateContext context, 
            ITrnDIFactory<IDbService, ITemplateUnitOfWork> svcDb,
            ITrnDIFactory<ISecureStorageRepository, ITemplateUnitOfWork> repoSecureStorage)
            : base(context,svcDb, repoSecureStorage)
        {
        }

    }
}
