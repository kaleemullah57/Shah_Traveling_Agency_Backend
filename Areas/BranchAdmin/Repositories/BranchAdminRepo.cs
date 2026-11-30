using System.Text.Json;
using Dapper;
using Microsoft.Data.SqlClient;
using Shah_Traveling_Agency_API.Areas.Authentications.Dapper_Context;
using Shah_Traveling_Agency_API.Areas.BranchAdmin.Models;
using System.Data;
using System.Text.Json;

namespace Shah_Traveling_Agency_API.Areas.BranchAdmin.Repositories
{
    public class BranchAdminRepo
    {
        private readonly DapperContext _dapperContext;
        public BranchAdminRepo(DapperContext dapperContext)
        {
            _dapperContext = dapperContext;
        }


        #region Destinations

        public async Task<(int ReturnValue, string Message)> AddDestination(AddDestinationModel model, List<string>? picturePaths, int createdById, int branchId)
        {
            using var connection = _dapperContext.CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add("@DestinationName", model.DestinationName);
            parameters.Add("@Description", model.Description);
            parameters.Add("@CountryId", model.CountryId);
            parameters.Add("@ProvinceId", model.ProvinceId);
            parameters.Add("@CityId", model.CityId);
            parameters.Add("@IsActive", model.IsActive);
            parameters.Add("@CreatedById", createdById);
            parameters.Add("@Branchid", branchId);

            // Multiple paths as JSON
            string? picturePathJson = picturePaths != null &&
                                      picturePaths.Any()
                ? System.Text.Json.JsonSerializer.Serialize(picturePaths)
                : null;

            parameters.Add("@PicturePath", picturePathJson);

            parameters.Add("@Message", dbType: DbType.String, size: 500, direction: ParameterDirection.Output);

            parameters.Add("@ReturnValue", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);

            await connection.ExecuteAsync(
                "Travel.Sp_Add_Destinations",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            int returnValue = parameters.Get<int>("@ReturnValue");

            string message = parameters.Get<string>("@Message") ?? string.Empty;

            return (returnValue, message);
        }



        // Get Branch Destinations
        public async Task<(int ReturnValue, string Message, List<DestinationModel> Data)> GetDestinationsByBranchId(int branchId, int userId)
        {
            using var connection = _dapperContext.CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add("@BranchId", branchId, DbType.Int32);

            parameters.Add("@UserID", userId, DbType.Int32);

            parameters.Add("@Message", dbType: DbType.String, size: 500, direction: ParameterDirection.Output);

            parameters.Add("@ReturnValue", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);

            var result = await connection.QueryAsync<DestinationDbModel>(
                "Travel.Sp_Get_Destinations_By_BranchId",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            int returnValue = parameters.Get<int>("@ReturnValue");

            string message = parameters.Get<string>("@Message") ?? string.Empty;

            var destinations = result.Select(x => new DestinationModel
            {
                DestinationId = x.DestinationId,
                DestinationName = x.DestinationName,
                Description = x.Description,

                CountryId = x.CountryId,
                CountryName = x.CountryName,

                ProvinceId = x.ProvinceId,
                ProvinceName = x.ProvinceName,

                CityId = x.CityId,
                CityName = x.CityName,

                PicturePath = string.IsNullOrWhiteSpace(x.PicturePath)
                    ? new List<string>()
                    : JsonSerializer.Deserialize<List<string>>(x.PicturePath)
                      ?? new List<string>(),

                CreatedById = x.CreatedById,
                CreatedBy = x.CreatedBy,

                CreatedOn = x.CreatedOn,
                IsActive = x.IsActive
            }).ToList();

            return (returnValue, message, destinations);
        }

        private class DestinationDbModel
        {
            public int DestinationId { get; set; }

            public string DestinationName { get; set; } = string.Empty;
            public string? Description { get; set; } = string.Empty;

            public int CountryId { get; set; }

            public string CountryName { get; set; } = string.Empty;

            public int? ProvinceId { get; set; }

            public string? ProvinceName { get; set; }

            public int? CityId { get; set; }

            public string? CityName { get; set; }

            public string? PicturePath { get; set; }

            public int CreatedById { get; set; }

            public string CreatedBy { get; set; } = string.Empty;

            public DateTime CreatedOn { get; set; }

            public bool IsActive { get; set; }
        }







        // Delete Destinations
        public async Task<(int StatusCode, string Message)> DeleteDestination(int destinationId, int branchId, int userId)
        {


            var parameters = new DynamicParameters();

            parameters.Add("@DestinationId", destinationId);
            parameters.Add("@BranchId", branchId);
            parameters.Add("@UserID", userId);

            parameters.Add("@Message", dbType: DbType.String, size: -1, direction: ParameterDirection.Output);

            using var connection = _dapperContext.CreateConnection();
            var result = await connection.ExecuteAsync(
                "Travel.Sp_Delete_Destinations_By_BranchAdmin",
                parameters,
                commandType: CommandType.StoredProcedure);

            var message = parameters.Get<string>("@Message") ?? "Unknown error";

            return (result, message);
        }

        #endregion

        #region Branch Services


        // Add Branch Services
        public async Task<(int StatusCode, string Message)> AddBranchService(AddBranchServiceModel model, int userId, int BranchId)
        {
            using var connection = _dapperContext.CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add("@BranchId", BranchId, DbType.Int32);

            parameters.Add("@ServiceId", model.ServiceId, DbType.Int32);

            parameters.Add("@BranchServiceName", model.BranchServiceName, DbType.String, size: 200);

            parameters.Add("@IsActive", model.IsActive, DbType.Boolean);

            parameters.Add("@UserID", userId, DbType.Int32);

            parameters.Add("@Message", dbType: DbType.String, size: -1, direction: ParameterDirection.Output);

            parameters.Add("@ReturnValue", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);

            await connection.ExecuteAsync(
                "Travel.Sp_Add_BranchServices",
                parameters,
                commandType: CommandType.StoredProcedure);

            int statusCode = parameters.Get<int>("@ReturnValue");

            string message = parameters.Get<string>("@Message") ?? "Unknown response";

            return (statusCode, message);
        }





        // Get Branch Services
        public async Task<(int StatusCode, string Message, IEnumerable<BranchServiceModel> Data, int TotalCount)> GetBranchServicesByBranchAdmin(BranchServicesRequest request, int branchId, int userId)
        {
            using var connection = _dapperContext.CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add("@Search", request.Search, DbType.String, size: 200);

            parameters.Add("@PageNumber", request.PageNumber, DbType.Int32);

            parameters.Add("@PageSize", request.PageSize, DbType.Int32);

            parameters.Add("@BranchId", branchId, DbType.Int32);

            parameters.Add("@UserID", userId, DbType.Int32);

            parameters.Add("@TotalCount", dbType: DbType.Int32, direction: ParameterDirection.Output);

            parameters.Add("@Message", dbType: DbType.String, size: -1, direction: ParameterDirection.Output);

            parameters.Add("@ReturnValue", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);

            var data = await connection.QueryAsync<BranchServiceModel>(
                "Travel.Sp_Get_BranchServices_By_BranchAdmin",
                parameters,
                commandType: CommandType.StoredProcedure);

            var statusCode = parameters.Get<int>("@ReturnValue");

            var message = parameters.Get<string>("@Message") ?? "Unknown response";

            var totalCount = parameters.Get<int?>("@TotalCount") ?? 0;

            return (
                statusCode,
                message,
                data,
                totalCount
            );
        }






        // Delete Branch Services
        public async Task<(int StatusCode, string Message)> DeleteBranchService(int branchServiceId, int branchId, int userId)
        {
            using var connection = _dapperContext.CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add("@BranchServiceId", branchServiceId, DbType.Int32);

            parameters.Add("@UserID", userId, DbType.Int32);

            parameters.Add("@BranchId", branchId, DbType.Int32);

            parameters.Add("@Message", dbType: DbType.String, size: -1, direction: ParameterDirection.Output);

            parameters.Add("@ReturnValue", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);

            await connection.ExecuteAsync(
                "Travel.Sp_Delete_BranchServices",
                parameters,
                commandType: CommandType.StoredProcedure);

            int statusCode = parameters.Get<int>("@ReturnValue");

            string message = parameters.Get<string>("@Message") ?? "Unknown response";

            return (statusCode, message);
        }






        // Update Branch Services
        public async Task<(int StatusCode, string Message)> UpdateBranchService(UpdateBranchServiceRequest request, int userId, int branchId)
        {
            using var connection = _dapperContext.CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add("@BranchServiceId", request.BranchServiceId, DbType.Int32);

            parameters.Add("@ServiceId", request.ServiceId, DbType.Int32);

            parameters.Add("@IsActive", request.IsActive, DbType.Boolean);

            parameters.Add("@UserID", userId, DbType.Int32);

            parameters.Add("@BranchId", branchId, DbType.Int32);

            parameters.Add("@BranchServiceName", request.BranchServiceName, DbType.String);

            parameters.Add("@Message", dbType: DbType.String, size: -1, direction: ParameterDirection.Output);

            parameters.Add("ReturnValue", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);

            await connection.ExecuteAsync(
                "Travel.Sp_Update_BranchServices",
                parameters,
                commandType: CommandType.StoredProcedure);

            var returnCode = parameters.Get<int>("ReturnValue");

            var message = parameters.Get<string>("@Message");

            return (
                returnCode,
                message ?? string.Empty
            );
        }
        #endregion

        #region Purchase Invoice

        public async Task<(int StatusCode, string Message, int TotalCount, IEnumerable<PurchasedInvoiceModel> Data)> GetPurchasedInvoicesAsync(PurchasedInvoiceSearchRequest request, int userId, int branchId)
        {
            using var connection = _dapperContext.CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add("@Search", string.IsNullOrWhiteSpace(request.Search) ? null : request.Search);

            parameters.Add("@PageNumber", request.PageNumber <= 0 ? 1 : request.PageNumber);

            parameters.Add("@PageSize", request.PageSize <= 0 ? 20 : request.PageSize);

            parameters.Add("@FromDate", request.FromDate);
            parameters.Add("@ToDate", request.ToDate);

            parameters.Add("@UserID", userId);
            parameters.Add("@BranchId", branchId);

            parameters.Add("@TotalCount", dbType: DbType.Int32, direction: ParameterDirection.Output);

            parameters.Add("@Message", dbType: DbType.String, size: -1, direction: ParameterDirection.Output);

            parameters.Add("@ReturnValue", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);


            var data = (
                await connection.QueryAsync<PurchasedInvoiceModel>(
                    "Inventory.Sp_Get_Purchased_Invoice",
                    parameters,
                    commandType: CommandType.StoredProcedure
                )
            ).ToList();


            // Convert PaymentHistory JSON string into List<>
            foreach (var invoice in data)
            {
                if (!string.IsNullOrWhiteSpace(invoice.PaymentHistoryJson))
                {
                    try
                    {
                        invoice.PaymentHistory =
                            JsonSerializer.Deserialize<
                                List<PurchaseInvoicePaymentHistoryModel>
                            >(invoice.PaymentHistoryJson)
                            ?? new List<PurchaseInvoicePaymentHistoryModel>();
                    }
                    catch
                    {
                        invoice.PaymentHistory =
                            new List<PurchaseInvoicePaymentHistoryModel>();
                    }
                }
                else
                {
                    invoice.PaymentHistory =
                        new List<PurchaseInvoicePaymentHistoryModel>();
                }

                if (!string.IsNullOrWhiteSpace(invoice.StopsJson))
                {
                    try
                    {
                        invoice.Stops =
                            JsonSerializer.Deserialize<List<PurchaseInvoiceStopModel>>(
                                invoice.StopsJson
                            ) ?? new List<PurchaseInvoiceStopModel>();
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Stops JSON Error: " + ex.Message);

                        invoice.Stops = new List<PurchaseInvoiceStopModel>();
                    }
                }
                else
                {
                    invoice.Stops = new List<PurchaseInvoiceStopModel>();
                }




                // Deserialize return flight details
                if (!string.IsNullOrWhiteSpace(invoice.ReturnAiroplanDetailJson))
                {
                    try
                    {
                        invoice.ReturnFlightDetails =
                            JsonSerializer.Deserialize<PurchaseInvoiceReturnFlightModel>(
                                invoice.ReturnAiroplanDetailJson,
                                new JsonSerializerOptions
                                {
                                    PropertyNameCaseInsensitive = true
                                });
                    }
                    catch (JsonException ex)
                    {
                        Console.WriteLine("Return Flight JSON Error: " + ex.Message);
                        invoice.ReturnFlightDetails = null;
                    }
                }
                else
                {
                    invoice.ReturnFlightDetails = null;
                }

                // Deserialize return stops
                if (!string.IsNullOrWhiteSpace(invoice.ReturnStopsJSON))
                {
                    try
                    {
                        invoice.ReturnStops =
                            JsonSerializer.Deserialize<List<PurchaseInvoiceReturnStopModel>>(
                                invoice.ReturnStopsJSON,
                                new JsonSerializerOptions
                                {
                                    PropertyNameCaseInsensitive = true
                                })
                            ?? new List<PurchaseInvoiceReturnStopModel>();
                    }
                    catch (JsonException ex)
                    {
                        Console.WriteLine("Return Stops JSON Error: " + ex.Message);
                        invoice.ReturnStops = new List<PurchaseInvoiceReturnStopModel>();
                    }
                }
                else
                {
                    invoice.ReturnStops = new List<PurchaseInvoiceReturnStopModel>();
                }
            }





            var totalCount = parameters.Get<int?>("@TotalCount") ?? 0;

            var message = parameters.Get<string>("@Message") ?? "";

            var statusCode = parameters.Get<int>("@ReturnValue");


            return (
                statusCode,
                message,
                totalCount,
                data
            );
        }














        // Update Payment Invoice
        public async Task<(bool Status, int StatusCode, string Message, PurchasedInvoicePaymentResponse? Data)> UpdatePaymentInvoice(UpdatePurchasedInvoicePaymentRequest request, int userId, int BranchId)
        {
            try
            {
                using var connection = _dapperContext.CreateConnection();

                var parameters = new DynamicParameters();

                parameters.Add("@PurchaseInvoiceId", request.PurchaseInvoiceId);

                parameters.Add("@BranchId", BranchId);

                parameters.Add("@PaymentAmount", request.PaymentAmount);

                parameters.Add("@PaymentDate", request.PaymentDate);

                parameters.Add("@PaymentMethodId", request.PaymentMethodId);

                parameters.Add("@PaymentReference", request.PaymentReference);

                parameters.Add("@Remarks", request.Remarks);

                parameters.Add("@UserID", userId);

                parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: -1);

                var result = await connection.QueryFirstOrDefaultAsync<PurchasedInvoicePaymentResponse>(
                    "Payment.Sp_Update_PurchasedInvoicePayment",
                    parameters,
                    commandType: CommandType.StoredProcedure);

                var message = parameters.Get<string>("@Message");

                if (result == null)
                {
                    return (
                        false,
                        400,
                        message ?? "Unable to add payment.",
                        null
                    );
                }

                return (
                    true,
                    200,
                    message ?? "Payment added successfully.",
                    result
                );
            }
            catch (SqlException ex)
            {
                return (
                    false,
                    500,
                    ex.Message,
                    null
                );
            }
            catch (Exception ex)
            {
                return (
                    false,
                    500,
                    ex.Message,
                    null
                );
            }
        }

        #endregion

        #region Ticket Inventory 


        // Add Ticket To Inventory

        public async Task<(bool IsSuccess, string Message, AddTicketPurchaseResponse? Data)> AddTicketPurchaseAsync(AddTicketPurchaseRequest request, int branchId, int userId)
        {
            using var connection = _dapperContext.CreateConnection();

            // =========================================================
            // 1. OUTBOUND STOPS TVP
            // =========================================================

            var stopsTable = new DataTable();

            stopsTable.Columns.Add("StopNumber", typeof(int));
            stopsTable.Columns.Add("AirportId", typeof(int));
            stopsTable.Columns.Add("ArrivalDateTime", typeof(DateTime));
            stopsTable.Columns.Add("DepartureDateTime", typeof(DateTime));

            foreach (var stop in request.Stops ?? new())
            {
                stopsTable.Rows.Add(
                    stop.StopNumber,
                    stop.AirportId,
                    stop.ArrivalDateTime,
                    stop.DepartureDateTime
                );
            }

            // =========================================================
            // 2. RETURN STOPS TVP
            // =========================================================

            var returnStopsTable = new DataTable();

            returnStopsTable.Columns.Add("StopNumber", typeof(int));
            returnStopsTable.Columns.Add("AirportId", typeof(int));
            returnStopsTable.Columns.Add("ArrivalDateTime", typeof(DateTime));
            returnStopsTable.Columns.Add("DepartureDateTime", typeof(DateTime));

            foreach (var stop in request.ReturnStops ?? new())
            {
                returnStopsTable.Rows.Add(
                    stop.StopNumber,
                    stop.AirportId,
                    stop.ArrivalDateTime,
                    stop.DepartureDateTime
                );
            }

            // =========================================================
            // 3. DAPPER PARAMETERS
            // =========================================================

            var parameters = new DynamicParameters();

            parameters.Add("@BranchId", branchId, DbType.Int32);
            parameters.Add("@CreatedById", userId, DbType.Int32);

            // Purchase / Invoice
            parameters.Add("@PNRNo", request.PNRNo, DbType.String);
            parameters.Add("@PurchasedFrom", request.PurchasedFrom, DbType.String);
            parameters.Add("@PurchaseReference", request.PurchaseReference, DbType.String);
            parameters.Add("@InvoiceDate", request.InvoiceDate, DbType.DateTime2);

            // Outbound Flight
            parameters.Add("@AirlineId", request.AirlineId, DbType.Int32);
            parameters.Add("@FromAirportId", request.FromAirportId, DbType.Int32);
            parameters.Add("@ToAirportId", request.ToAirportId, DbType.Int32);

            parameters.Add("@FlightJourneyTypeId", request.FlightJourneyTypeId, DbType.Int32);

            parameters.Add("@FlightRouteTypeId", request.FlightRouteTypeId, DbType.Int32);

            parameters.Add("@Stops", stopsTable.AsTableValuedParameter("Inventory.TableType_TicketPurchaseStops"));

            parameters.Add("@DepartureDateTime", request.DepartureDateTime, DbType.DateTime2);

            parameters.Add("@ArrivalDateTime", request.ArrivalDateTime, DbType.DateTime2);

            // Quantity / Pricing
            parameters.Add("@Quantity", request.Quantity, DbType.Int32);
            parameters.Add("@PurchasePrice", request.PurchasePrice, DbType.Decimal);
            parameters.Add("@SellingPrice", request.SellingPrice, DbType.Decimal);

            // Baggage
            parameters.Add("@CheckedBaggageKg", request.CheckedBaggageKg, DbType.Decimal);

            parameters.Add("@HandBaggageKg", request.HandBaggageKg, DbType.Decimal);

            parameters.Add("@PersonalItemKg", request.PersonalItemKg, DbType.Decimal);

            parameters.Add("@TicketTypeId", request.TicketTypeId, DbType.Int32);

            // Validity
            parameters.Add("@ValidFrom", request.ValidFrom, DbType.DateTime2);
            parameters.Add("@ValidUntil", request.ValidUntil, DbType.DateTime2);

            // Payment
            parameters.Add("@PaidAmount", request.PaidAmount, DbType.Decimal);

            parameters.Add("@PaymentMethodId", request.PaymentMethodId, DbType.Int32);

            parameters.Add("@PaymentReference", request.PaymentReference, DbType.String);

            parameters.Add("@Remarks", request.Remarks, DbType.String);

            // =========================================================
            // 4. RETURN FLIGHT PARAMETERS
            // =========================================================

            parameters.Add("@ReturnAirlineId", request.ReturnAirlineId, DbType.Int32);

            parameters.Add("@ReturnFromAirportId", request.ReturnFromAirportId, DbType.Int32);

            parameters.Add("@ReturnToAirportId", request.ReturnToAirportId, DbType.Int32);

            parameters.Add("@ReturnFlightRouteTypeId", request.ReturnFlightRouteTypeId, DbType.Int32);

            parameters.Add("@ReturnDepartureDateTime", request.ReturnDepartureDateTime, DbType.DateTime2);

            parameters.Add("@ReturnArrivalDateTime", request.ReturnArrivalDateTime, DbType.DateTime2);

            parameters.Add("@ReturnStops", returnStopsTable.AsTableValuedParameter("Inventory.TableType_TicketPurchaseReturnStops"));

            // =========================================================
            // 5. OUTPUT / RETURN PARAMETERS
            // =========================================================

            parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: -1);

            parameters.Add("@ReturnCode", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);

            // =========================================================
            // 6. EXECUTE STORED PROCEDURE
            // =========================================================

            var data = await connection.QueryFirstOrDefaultAsync<AddTicketPurchaseResponse>(
                "[Inventory].[SP_Add_TicketPurchase]",
                parameters,
                commandType: CommandType.StoredProcedure);

            var returnCode = parameters.Get<int>("@ReturnCode");
            var message = parameters.Get<string>("@Message") ?? "Unable to process ticket purchase.";

            if (returnCode != 0 || data == null)
            {
                return (false, message, null);
            }

            return (true, message, data);
        }

        #endregion

        #region Update Ticket Selling Price

        public async Task<(int ReturnValue, string Message)> UpdateTicketSellingPriceAsync(UpdateTicketSellingPriceRequest vm, int UserId, int BranchId)
        {
            using var connection = _dapperContext.CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add("@PurchaseInvoiceItemId", vm.PurchaseInvoiceItemId, DbType.Int32);

            parameters.Add("@SellingPrice", vm.SellingPrice, DbType.Decimal);

            parameters.Add("@UserId", UserId, DbType.Int32);

            parameters.Add("@BranchId", BranchId, DbType.Int32);

            parameters.Add("@Message", dbType: DbType.String, size: -1, direction: ParameterDirection.Output);

            parameters.Add("@ReturnValue", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);

            await connection.ExecuteAsync(
                "[Inventory].[SP_Update_TicketSellingPrice]",
                parameters,
                commandType: CommandType.StoredProcedure);

            var returnValue = parameters.Get<int>("@ReturnValue");
            var message = parameters.Get<string>("@Message") ?? string.Empty;

            return (returnValue, message);
        }
        #endregion

        #region Available Tickets
        public async Task<(int ReturnValue, string Message, IEnumerable<AvailableTicketModel> Data)> GetAvailableTicketsAsync(AvailableTicketsRequest vm, int userId, int branchId)
        {
            using var connection = _dapperContext.CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add("@Search", vm.Search, DbType.String);
            parameters.Add("@PageNumber", vm.PageNumber, DbType.Int32);
            parameters.Add("@PageSize", vm.PageSize, DbType.Int32);
            parameters.Add("@FromDate", vm.FromDate, DbType.DateTime2);
            parameters.Add("@ToDate", vm.ToDate, DbType.DateTime2);
            parameters.Add("@FromSellingPrice", vm.FromSellingPrice, DbType.Decimal);
            parameters.Add("@ToSellingPrice", vm.ToSellingPrice, DbType.Decimal);
            parameters.Add("@UserID", userId, DbType.Int32);
            parameters.Add("@BranchId", branchId, DbType.Int32);

            parameters.Add("@Message", dbType: DbType.String, size: -1, direction: ParameterDirection.Output);

            parameters.Add("@ReturnValue", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);

            var dbData = (
                await connection.QueryAsync<AvailableTicketModel>(
                    "[Inventory].[Sp_Get_AvailableTickets]",
                    parameters,
                    commandType: CommandType.StoredProcedure
                )
            ).ToList();

            var jsonOptions = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            foreach (var ticket in dbData)
            {
                // ---------------- OUTBOUND STOPS ----------------

                ticket.Stops = DeserializeJson<List<GetAvailablePurchaseInvoiceStopModel>>(
                    ticket.StopsJson,
                    jsonOptions
                ) ?? new List<GetAvailablePurchaseInvoiceStopModel>();

                // ---------------- RETURN FLIGHT DETAILS ----------------

                ticket.ReturnFlightDetails =
                    DeserializeJson<AvailableTicketReturnFlightModel>(
                        ticket.ReturnAiroplanDetailJson,
                        jsonOptions
                    );

                // Treat "{}" as no return flight details.
                if (ticket.ReturnFlightDetails is not null)
                {
                    var ret = ticket.ReturnFlightDetails;

                    if (ret.ReturnAirlineId is null
                        && ret.ReturnFromAirportId is null
                        && ret.ReturnToAirportId is null
                        && ret.ReturnDepartureDateTime is null
                        && ret.ReturnArrivalDateTime is null
                        && ret.ReturnFlightRouteTypeId is null)
                    {
                        ticket.ReturnFlightDetails = null;
                    }
                }

                // ---------------- RETURN STOPS ----------------

                ticket.ReturnStops =
                    DeserializeJson<List<AvailableTicketReturnStopModel>>(
                        ticket.ReturnStopsJSON,
                        jsonOptions
                    ) ?? new List<AvailableTicketReturnStopModel>();
            }

            var returnValue = parameters.Get<int>("@ReturnValue");

            var message = parameters.Get<string>("@Message")
                          ?? string.Empty;

            return (
                returnValue,
                message,
                dbData
            );
        }

        private static T? DeserializeJson<T>(
            string? json,
            JsonSerializerOptions options)
        {
            if (string.IsNullOrWhiteSpace(json))
                return default;

            try
            {
                return JsonSerializer.Deserialize<T>(json, options);
            }
            catch (JsonException)
            {
                return default;
            }
        }
        #endregion

        #region Share Tickets To Customers
        public async Task<(bool Success, int StatusCode, string Message)> ShareTicketAsync(ShareTicketRequest request, int userId, int branchId)
        {
            using var connection = _dapperContext.CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add("@PurchaseInvoiceItemId", request.PurchaseInvoiceItemId);

            parameters.Add("@Quantity", request.Quantity);

            parameters.Add("@UserId", userId);

            parameters.Add("@BranchId", branchId);

            parameters.Add("@Message", dbType: DbType.String, size: -1, direction: ParameterDirection.Output);

            parameters.Add("@ReturnValue", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);

            await connection.ExecuteAsync(
                "Inventory.SP_ShareTicket",
                parameters,
                commandType: CommandType.StoredProcedure);

            var returnCode = parameters.Get<int>("@ReturnValue");

            var message = parameters.Get<string>("@Message") ?? "Unable to share tickets.";

            return (
                returnCode == 6,
                returnCode,
                message
            );
        }
        #endregion

        #region Reduce Shared Tickets Quantity

        public async Task<(int StatusCode, string Message)> ReduceSharedTicketQuantityAsync(ReduceSharedTicketQuantityRequest request, int userId, int branchId)
        {
            using var connection = _dapperContext.CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add("@PurchaseInvoiceItemId", request.PurchaseInvoiceItemId, DbType.Int32);

            parameters.Add("@Quantity", request.Quantity, DbType.Int32);

            parameters.Add("@UserId", userId, DbType.Int32);

            parameters.Add("@BranchId", branchId, DbType.Int32);

            parameters.Add("@Message", dbType: DbType.String, size: -1, direction: ParameterDirection.Output);

            // SQL RETURN value
            parameters.Add("@ReturnValue", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);

            await connection.ExecuteAsync(
                "[Inventory].[SP_ReduceSharedTicketQuantity]",
                parameters,
                commandType: CommandType.StoredProcedure);

            var statusCode = parameters.Get<int>("@ReturnValue");

            var message = parameters.Get<string>("@Message") ?? string.Empty;

            return (statusCode, message);
        }
        #endregion

        #region Share Ticket Passenger Type Price


        public async Task<(int StatusCode, string Message, int? Id)> AddSharedTicketPassengerPrice(AddSharedTicketPassengerPriceRequest request, int branchId, int createdById)
        {
            using var connection = _dapperContext.CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add("@PurchaseInvoiceItemId", request.PurchaseInvoiceItemId);

            parameters.Add("@PassengerTypeId", request.PassengerTypeId);

            parameters.Add("@Price", request.Price);

            parameters.Add("@BranchId", branchId);

            parameters.Add("@CreatedById", createdById);

            var result = await connection.QueryFirstOrDefaultAsync<dynamic>(
                "[Data].[SP_Add_SharedTicketPassengerPrice]",
                parameters,
                commandType: CommandType.StoredProcedure);

            return (
                result?.StatusCode ?? 0,
                result?.Message ?? "Unable to add passenger price.",
                result?.SharedTicketPassengerPriceId != null
                    ? (int?)Convert.ToInt32(result.SharedTicketPassengerPriceId)
                    : null
            );
        }

        public async Task<(int StatusCode, string Message, IEnumerable<SharedTicketPassengerPrice> Data)> GetSharedTicketPassengerPrices(int purchaseInvoiceItemId, int branchId, int createdById)
        {
            using var connection = _dapperContext.CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add("@PurchaseInvoiceItemId", purchaseInvoiceItemId);

            parameters.Add("@BranchId", branchId);

            parameters.Add("@CreatedById", createdById);

            using var multi = await connection.QueryMultipleAsync(
                "[Data].[SP_Get_SharedTicketPassengerPrices]",
                parameters,
                commandType: CommandType.StoredProcedure);

            var data = (await multi.ReadAsync<SharedTicketPassengerPrice>())
                .ToList();

            // The SP returns the status/message after the SELECT.
            var result = await multi.ReadFirstOrDefaultAsync<dynamic>();

            return (
                result?.StatusCode ?? (data.Any() ? 1 : 0),
                result?.Message ??
                    (data.Any()
                        ? "Branch Passenger Type Price Get Successfully"
                        : "Branch Passenger Type Price Not Found"),
                data
            );
        }

        public async Task<(int StatusCode, string Message)> UpdateSharedTicketPassengerPrice(UpdateSharedTicketPassengerPriceRequest request, int branchId, int updatedById)
        {
            using var connection = _dapperContext.CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add("@SharedTicketPassengerPriceId", request.SharedTicketPassengerPriceId);

            parameters.Add("@Price", request.Price);

            parameters.Add("@BranchId", branchId);

            parameters.Add("@UpdatedById", updatedById);

            var result = await connection.QueryFirstOrDefaultAsync<dynamic>(
                "[Data].[SP_Update_SharedTicketPassengerPrice]",
                parameters,
                commandType: CommandType.StoredProcedure);

            return (
                result?.StatusCode ?? 0,
                result?.Message ?? "Unable to update passenger price."
            );
        }

        #endregion

        #region Auto Expirty Of Ticket 


        public async Task<List<ExpiredBookingModel>> ExpireHeldBookingsAsync()
        {
            using var connection = _dapperContext.CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: -1);

            var result = await connection.QueryAsync<ExpiredBookingModel>(
                "[Booking].[SP_ExpireHeldBookings]",
                parameters,
                commandType: CommandType.StoredProcedure);

            return result.ToList();
        }
        #endregion

        #region Get Hold / Cancelled / Confirm  Bookings

        public async Task<(List<PendingHoldBookingVM> Data, int TotalCount, string Message, int ReturnValue)> GetPendingHoldBookingsAsync(PendingHoldBookingRequestVM model, int userId, int branchId)
        {
            var data = new List<PendingHoldBookingVM>();

            var connectionString = _dapperContext.CreateConnection();



            var parameters = new DynamicParameters();

            parameters.Add("@Search", string.IsNullOrWhiteSpace(model.Search) ? null : model.Search);

            parameters.Add("@PageNumber", model.PageNumber);
            parameters.Add("@PageSize", model.PageSize);
            parameters.Add("@BookingStatus", model.BookingStatus);
            parameters.Add("@UserID", userId);
            parameters.Add("@BranchId", branchId);

            parameters.Add("@TotalCount", dbType: DbType.Int32, direction: ParameterDirection.Output);

            parameters.Add("@Message", dbType: DbType.String, size: 500, direction: ParameterDirection.Output);

            parameters.Add("@ReturnValue", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);

            var result = await connectionString.QueryAsync<PendingHoldBookingVM>(
                "Booking.Sp_Get_Pending_HoldBookings",
                parameters,
                commandType: CommandType.StoredProcedure);

            data = result.ToList();

            var totalCount = parameters.Get<int?>("@TotalCount") ?? 0;

            var message = parameters.Get<string>("@Message") ?? "";

            var returnValue = parameters.Get<int>("@ReturnValue");

            // Deserialize JSON columns
            foreach (var item in data)
            {
                if (!string.IsNullOrWhiteSpace(item.Passengers))
                {
                    try
                    {
                        item.PassengerList =
                            JsonSerializer.Deserialize<
                                List<PendingHoldBookingPassengerVM>
                            >(
                                item.Passengers,
                                new JsonSerializerOptions
                                {
                                    PropertyNameCaseInsensitive = true
                                }
                            ) ?? new List<PendingHoldBookingPassengerVM>();
                    }
                    catch
                    {
                        item.PassengerList =
                            new List<PendingHoldBookingPassengerVM>();
                    }
                }

                if (!string.IsNullOrWhiteSpace(item.Stops))
                {
                    try
                    {
                        item.StopList =
                            JsonSerializer.Deserialize<
                                List<PendingHoldBookingStopVM>
                            >(
                                item.Stops,
                                new JsonSerializerOptions
                                {
                                    PropertyNameCaseInsensitive = true
                                }
                            ) ?? new List<PendingHoldBookingStopVM>();
                    }
                    catch
                    {
                        item.StopList =
                            new List<PendingHoldBookingStopVM>();
                    }
                }

                // Deserialize Return Flight Details
                if (!string.IsNullOrWhiteSpace(item.ReturnAiroplanDetailJson))
                {
                    try
                    {
                        item.ReturnFlight =
                            JsonSerializer.Deserialize<PendingHoldBookingReturnFlightVM>(
                                item.ReturnAiroplanDetailJson,
                                new JsonSerializerOptions
                                {
                                    PropertyNameCaseInsensitive = true
                                }
                            );
                    }
                    catch
                    {
                        item.ReturnFlight = null;
                    }
                }


                // Deserialize Return Stops
                if (!string.IsNullOrWhiteSpace(item.ReturnStopsJSON))
                {
                    try
                    {
                        item.ReturnStopList =
                            JsonSerializer.Deserialize<List<PendingHoldBookingReturnStopVM>>(
                                item.ReturnStopsJSON,
                                new JsonSerializerOptions
                                {
                                    PropertyNameCaseInsensitive = true
                                }
                            ) ?? new List<PendingHoldBookingReturnStopVM>();
                    }
                    catch
                    {
                        item.ReturnStopList =
                            new List<PendingHoldBookingReturnStopVM>();
                    }
                }
            }

            return (
                data,
                totalCount,
                message,
                returnValue
            );
        }

        #endregion

        #region Confirm Held Tickets

        public async Task<(int ReturnValue, string Message, ConfirmHeldTicketResponse? Data)> ConfirmHeldTicket(int bookingPassengerId, int userId, int branchId)
        {
            using var connection = _dapperContext.CreateConnection();
            var parameters = new DynamicParameters();

            parameters.Add("@BookingPassengerId", bookingPassengerId, DbType.Int32);

            parameters.Add("@UserId", userId, DbType.Int32);

            parameters.Add("@BranchId", branchId, DbType.Int32);

            parameters.Add("@Message", dbType: DbType.String, size: -1, direction: ParameterDirection.Output);

            parameters.Add("@ReturnValue", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);

            var data = await connection.QueryFirstOrDefaultAsync<ConfirmHeldTicketResponse>(
                "Booking.SP_ConfirmHeldTicket",
                parameters,
                commandType: CommandType.StoredProcedure);

            var returnValue = parameters.Get<int>("@ReturnValue");

            var message = parameters.Get<string>("@Message") ?? string.Empty;

            return (
                returnValue,
                message,
                data
            );
        }

        #endregion

        #region Create Confirm Ticket Notification 


        public async Task<(int ReturnValue, string Message, CustomerNotification? Data)> CreateCustomerNotification(int customerId, string notificationType, string title, string message, long? bookingId, long? bookingPassengerId)
        {
            using var connection = _dapperContext.CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add("@CustomerId", customerId, DbType.Int32);
            parameters.Add("@NotificationType", notificationType, DbType.String);
            parameters.Add("@Title", title, DbType.String);
            parameters.Add("@Message", message, DbType.String);
            parameters.Add("@BookingId", bookingId, DbType.Int32);
            parameters.Add("@BookingPassengerId", bookingPassengerId, DbType.Int32);

            parameters.Add("@MessageOut", dbType: DbType.String, size: -1, direction: ParameterDirection.Output);

            parameters.Add("@ReturnValue", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);

            var data =
                await connection.QueryFirstOrDefaultAsync<CustomerNotification>(
                    "Data.SP_CreateCustomerNotification",
                    parameters,
                    commandType: CommandType.StoredProcedure);

            var returnValue = parameters.Get<int>("@ReturnValue");

            var messageOut = parameters.Get<string>("@MessageOut") ?? string.Empty;

            return (
                returnValue,
                messageOut,
                data
            );
        }

        #endregion
    }
}
