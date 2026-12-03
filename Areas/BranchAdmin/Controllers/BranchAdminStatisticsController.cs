using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Shah_Traveling_Agency_API.Areas.Authentications.Controllers;
using Shah_Traveling_Agency_API.Areas.Authentications.Dapper_Context;
using Shah_Traveling_Agency_API.Areas.BranchAdmin.Models;
using Shah_Traveling_Agency_API.Areas.BranchAdmin.Repositories;
using Shah_Traveling_Agency_API.Areas.TicketHubArea.Models;
using System.Security.Claims;

namespace Shah_Traveling_Agency_API.Areas.BranchAdmin.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class BranchAdminStatisticsController : BaseController
    {
        private readonly JwtService _jwtService;
        private readonly BranchAdminDashboardRepo _branchAdminDashboardRepo;
        private readonly IHubContext<TicketHub> _hubcontext;
        private readonly ILogger<BranchAdminStatisticsController> _logger;
        public BranchAdminStatisticsController(
            JwtService jwtService,
            IHubContext<TicketHub> hubContext,
            BranchAdminDashboardRepo branchAdminDashboardRepo,
            ILogger<BranchAdminStatisticsController> logger)
        {
            _jwtService = jwtService;
            _hubcontext = hubContext;
            _branchAdminDashboardRepo = branchAdminDashboardRepo;
            _logger = logger;
        }



        #region Statistics

        [HttpPost("GetBranchDashboardStatistics")]
        public async Task<IActionResult> GetBranchDashboardStatistics([FromBody] BranchDashboardStatisticsRequest request)
        {
            try
            {
                var result = await _branchAdminDashboardRepo.GetBranchDashboardStatistics(request, UserId, BranchId);

                return Ok(new
                {
                    status = true,
                    message = result.Message,
                    data = result
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    status = false,
                    message = "Unable to fetch branch dashboard statistics.",
                    error = ex.Message
                });
            }
        }
        #endregion

        #region Payment Statistics/ Total and Monthly


        [HttpGet("GetBranchPaymentStatistics")]
        public async Task<IActionResult> GetBranchPaymentStatistics()
        {
            try
            {
                var result = await _branchAdminDashboardRepo.GetBranchPaymentStatistics(BranchId, UserId);

                return Ok(new
                {
                    status = result.StatusCode == 1,
                    statusCode = result.StatusCode,
                    message = result.Message,
                    data = new
                    {
                        overallStatistics = result.OverallStatistics,
                        monthlyStatistics = result.MonthlyStatistics
                    },
                    success = result.StatusCode == 1
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    status = false,
                    statusCode = 500,
                    message = ex.Message,
                    data = (object)null,
                    success = false
                });
            }
        }
        #endregion
    }
}
