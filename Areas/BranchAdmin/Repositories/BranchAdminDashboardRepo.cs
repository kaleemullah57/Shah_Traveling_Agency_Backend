using Dapper;
using Microsoft.Data.SqlClient;
using Shah_Traveling_Agency_API.Areas.Authentications.Dapper_Context;
using Shah_Traveling_Agency_API.Areas.BranchAdmin.Models;
using System.Data;

namespace Shah_Traveling_Agency_API.Areas.BranchAdmin.Repositories
{
    public class BranchAdminDashboardRepo
    {
        private readonly DapperContext _dapperContext;
        public BranchAdminDashboardRepo(DapperContext dapperContext)
        {
            _dapperContext = dapperContext;
        }





        #region Statistics



        public async Task<BranchDashboardStatisticsResult> GetBranchDashboardStatistics(BranchDashboardStatisticsRequest request, int UserID, int BranchId)
        {

            using var connection = _dapperContext.CreateConnection();


            var parameters = new DynamicParameters();

            parameters.Add("@FromDate", request.FromDate, DbType.DateTime, ParameterDirection.Input);

            parameters.Add("@EndDate", request.EndDate, DbType.DateTime, ParameterDirection.Input);

            parameters.Add("@UserID", UserID, DbType.Int32, ParameterDirection.Input);

            parameters.Add("@BranchId", BranchId, DbType.Int32, ParameterDirection.Input);

            parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: -1);

            parameters.Add("@ReturnValue", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);

            var command = new CommandDefinition(
                commandText: "Data.Sp_Get_BranchDashboard_Statistics",
                parameters: parameters,
                commandType: CommandType.StoredProcedure
            );

            var data = await connection.QueryFirstOrDefaultAsync<BranchDashboardStatisticsModel>(command);

            var result = new BranchDashboardStatisticsResult
            {
                Data = data,
                Message = parameters.Get<string>("@Message"),
                StatusCode = parameters.Get<int>("@ReturnValue")
            };

            return result;
        }
        #endregion



        #region Payment Statistics/ Total and Monthly

        public async Task<(int StatusCode, string Message, BranchPaymentStatisticsModel OverallStatistics, List<MonthlyPaymentStatisticsModel> MonthlyStatistics)> GetBranchPaymentStatistics(int branchId, int userId)
        {
            using var connection = _dapperContext.CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add("@BranchId", branchId);
            parameters.Add("@UserID", userId);

            parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: -1);

            parameters.Add("@ReturnValue", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);

            using var multi = await connection.QueryMultipleAsync(
                "[Data].[Sp_GetBranch_PaymentStatistics]",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            var overallStatistics = await multi.ReadSingleAsync<BranchPaymentStatisticsModel>();

            var monthlyStatistics = (await multi.ReadAsync<MonthlyPaymentStatisticsModel>()).ToList();

            var statusCode = parameters.Get<int>("@ReturnValue");
            var message = parameters.Get<string>("@Message");

            return (
                statusCode,
                message,
                overallStatistics,
                monthlyStatistics
            );
        }
        #endregion

    }
}
