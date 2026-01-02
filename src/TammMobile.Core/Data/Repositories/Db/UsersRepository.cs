using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TammMobile.Core.UnitsOfWork;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Operators;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Users.Auth;

namespace TammMobile.Core.Data
{
    public interface IUsersRepository : ITMRepository<ITMUnitOfWork>
    {
        Task<DbUser> LoadUserAsync(string userName, string companyId, CancellationToken cancellationToken);
        Task SaveUserAsync(DbUser user, CancellationToken cancellationToken);
        Task DeleteUserAsync(string id, CancellationToken cancellationToken);

        Task<DbOperator> LoadOperatorByCompanyAsync(TrnStringFilter companyId, TrnStringArrayFilter operatorIdItems, CancellationToken cancellationToken);
        Task SyncOperatorsAsync(IEnumerable<OperatorV1> operatorItems, string languageTag, CancellationToken cancellationToken);

        Task<IEnumerable<DbUserOperator>> LoadUserOperatorsAsync(string userId, CancellationToken cancellationToken);
        Task<IEnumerable<DbUserOperator>> SearchUserOperatorsAsync(TrnStringFilter userId, CancellationToken cancellationToken);
        Task InsertUserOperatorsAsync(LoggedUserV1 loggedUser, CancellationToken cancellationToken);
    }

    [TrnDIRegisterService(typeof(IUsersRepository), Lifetime = ServiceLifetime.Transient)]
    public class UsersRepository : TMRepository<ITMUnitOfWork>, IUsersRepository
    {
        public Task<DbUser> LoadUserAsync(string userName, string companyId, CancellationToken cancellationToken)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                TrnValidation.Against.InvalidKey(userName, () => UnitOfWork.Resources, p => p.Add(nameof(userName)));
                TrnValidation.Against.InvalidKey(companyId, () => UnitOfWork.Resources, p => p.Add(nameof(companyId)));

                qb = UnitOfWork.CreateQueryBuilder();

                qb.Append(@"select * from Users where");
                qb.Append(" UserName=@userName").AddParam("userName", userName);
                qb.Append(" and CompanyId=@companyId").AddParam("companyId", companyId);

                return qb.QuerySingleOrDefaultAsync<DbUser>(cancellationToken);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteDbError(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        private async Task<DbUser> CreateUserAsync(DbUser user, CancellationToken cancellationToken)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = UnitOfWork.CreateQueryBuilder();

                qb.Append(@"insert into USERS (Id, Username, CompanyId, Password, AuthenticationKind) values (@Id, @Username, @CompanyId, @Password, @AuthenticationKind)");

                qb.AddParam("Id", user.Id);
                qb.AddParam("Username", user.Username);
                qb.AddParam("CompanyId", user.CompanyId);
                qb.AddParam("Password", user.Password.EncryptPasswordForDatabase());
                qb.AddParam("AuthenticationKind", user.AuthenticationKind);

                int affectedRowsCount = await qb.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                return affectedRowsCount == 1 ? user : null;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteDbError<DbUser>(ex, TrnDataOperation.Insert, qb);
                throw;
            }
        }

        public Task SaveUserAsync(DbUser user, CancellationToken cancellationToken)
        {
            return UnitOfWork.TransactionalAsync(async inTransaction =>
            {
                var savedUser = await UpdateUserAsync(user, cancellationToken).ConfigureAwait(false);

                if (savedUser is null)
                    await CreateUserAsync(user, cancellationToken).ConfigureAwait(false);
            });
        }

        private async Task<DbUser> UpdateUserAsync(DbUser user, CancellationToken cancellationToken)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = UnitOfWork.CreateQueryBuilder();

                qb.Append(@"update USERS 
                            set Username = @Username, CompanyId = @CompanyId, Password = @Password, AuthenticationKind = @AuthenticationKind
                            where Id = @Id");

                qb.AddParam("Username", user.Username);
                qb.AddParam("CompanyId", user.CompanyId);
                qb.AddParam("Password", user.Password.EncryptPasswordForDatabase());
                qb.AddParam("AuthenticationKind", user.AuthenticationKind);
                qb.AddParam("Id", user.Id);

                int affectedRowsCount = await qb.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                return affectedRowsCount == 1 ? user : null;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteDbError<DbUser>(ex, TrnDataOperation.Update, qb);
                throw;
            }
        }

        public async Task DeleteUserAsync(string id, CancellationToken cancellationToken)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = UnitOfWork.CreateQueryBuilder();

                qb.Append(@"delete from USERS where Id = @Id");

                qb.AddParam("Id", id);

                int affectedRowsCount = await qb.ExecuteAsync(cancellationToken).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteDbError<DbOperator>(ex, TrnDataOperation.Delete, qb);
                throw;
            }
        }

        public Task<DbOperator> LoadOperatorByCompanyAsync(TrnStringFilter companyId, TrnStringArrayFilter operatorIdItems, CancellationToken cancellationToken)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                TrnValidation.Against.InvalidKey(companyId?.Value, () => UnitOfWork.Resources, p => p.Add(nameof(companyId)));
                TrnValidation.Against.MissingParameter(!operatorIdItems?.IsValid ?? false, () => UnitOfWork.Resources,
                                                            p => p.Add(nameof(operatorIdItems)).Add(operatorIdItems?.Value));

                qb = UnitOfWork.CreateQueryBuilder();

                qb.Append(@"select * from Operators where 1=1");
                qb.AddFilterClause(companyId, "Operators.CompanyId");
                qb.AddFilterClause(operatorIdItems, "Operators.Id");

                return qb.QueryFirstOrDefaultAsync<DbOperator>(cancellationToken);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteDbError(ex, TrnDataOperation.Select, qb, companyId);
                throw;
            }
        }

        private async Task<DbOperator> CreateOperatorAsync(DbOperator dbOperator, CancellationToken cancellationToken)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = UnitOfWork.CreateQueryBuilder();

                qb.Append(@"insert into Operators (Id, Description, UserName, EMail, Language, CompanyName, CompanyId, ProfileId) 
                                            values (@Id, @Description, @UserName, @EMail, @Language, @CompanyName, @CompanyId, @ProfileId)");

                qb.AddParams(dbOperator);

                var affected = await qb.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                return dbOperator;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteDbError<DbOperator>(ex, TrnDataOperation.Insert, qb);
                throw;
            }
        }

        public async Task SyncOperatorsAsync(IEnumerable<OperatorV1> operatorItems, string languageTag, CancellationToken cancellationToken)
        {
            try
            {
                await UnitOfWork.TransactionalAsync(async inTransaction =>
                {
                    await TruncateOperatorsAsync(cancellationToken).ConfigureAwait(false);

                    foreach (var ope in operatorItems)
                    {
                        var dbOperator = DbMappingHelper.MapDbOperator(ope, languageTag);
                        await CreateOperatorAsync(dbOperator, cancellationToken).ConfigureAwait(false);
                    }
                }).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private async Task TruncateOperatorsAsync(CancellationToken cancellationToken)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = UnitOfWork.CreateQueryBuilder();

                qb.Append(@"delete from Operators");

                await qb.ExecuteAsync(cancellationToken).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteDbError<DbOperator>(ex, TrnDataOperation.Delete, qb);
                throw;
            }
        }

        public Task<IEnumerable<DbUserOperator>> LoadUserOperatorsAsync(string userId, CancellationToken cancellationToken)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = UnitOfWork.CreateQueryBuilder();

                qb.Append(@"select * from UserOperators where UserId=@UserId");
                qb.AddParam("UserId", userId);

                return qb.QueryAsync<DbUserOperator>(cancellationToken);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteDbError<DbUserOperator>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public Task<IEnumerable<DbUserOperator>> SearchUserOperatorsAsync(TrnStringFilter userId, CancellationToken cancellationToken)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = UnitOfWork.CreateQueryBuilder();

                qb.Append(@"select * from UserOperators where 1=1");
                qb.AddFilterClause(userId, "UserOperators.UserId");

                return qb.QueryAsync<DbUserOperator>(cancellationToken);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteDbError(ex, TrnDataOperation.Select, qb, userId);
                throw;
            }
        }

        private async Task CreateUserOperatorsAsync(List<DbUserOperator> userOperatorItems, CancellationToken cancellationToken)
        {
            try
            {
                await UnitOfWork.TransactionalAsync(async inTransaction =>
                {
                    foreach (var userOperator in userOperatorItems)
                    {
                        await CreateUserOperatorAsync(userOperator, cancellationToken).ConfigureAwait(false);
                    }
                }).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private Task CreateUserOperatorAsync(DbUserOperator userOperator, CancellationToken cancellationToken)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = UnitOfWork.CreateQueryBuilder();

                qb.Append(@"insert into UserOperators (UserId, OperatorId) values (@UserId, @OperatorId)");
                qb.AddParam("UserId", userOperator.UserId);
                qb.AddParam("OperatorId", userOperator.OperatorId);

                return qb.ExecuteAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteDbError<DbUserOperator>(ex, TrnDataOperation.Insert, qb);
                throw;
            }
        }

        public Task InsertUserOperatorsAsync(LoggedUserV1 loggedUser, CancellationToken cancellationToken)
        {
            var userOperators = new List<DbUserOperator>();

            return UnitOfWork.TransactionalAsync(inTransaction =>
            {
                foreach (OperatorV1 mdmOperator in loggedUser.Operators)
                {
                    userOperators.Add(new DbUserOperator(loggedUser.Id, mdmOperator.Id));
                }

                return UpdateUserOperatorsAsync(loggedUser.Id, userOperators, cancellationToken);
            });
        }

        private async Task UpdateUserOperatorsAsync(string userId, List<DbUserOperator> userOperatorItems, CancellationToken cancellationToken)
        {
            await UnitOfWork.TransactionalAsync(async inTransaction =>
            {
                await DeleteUserOperatorsAsync(userId, cancellationToken).ConfigureAwait(false);
                await CreateUserOperatorsAsync(userOperatorItems, cancellationToken).ConfigureAwait(false);

            }).ConfigureAwait(false);
        }

        private Task<int> DeleteUserOperatorsAsync(string userId, CancellationToken cancellationToken)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                TrnValidation.Against.InvalidKey(userId, () => UnitOfWork.Resources, p => p.Add(nameof(userId)));

                qb = UnitOfWork.CreateQueryBuilder();

                qb.Append(@"delete from UserOperators where UserId = @UserId");
                qb.AddParam("UserId", userId);

                return qb.ExecuteAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteDbError<DbUserOperator>(ex, TrnDataOperation.Delete, qb);
                throw;
            }
        }
    }
}