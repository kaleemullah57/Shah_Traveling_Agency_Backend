using Dapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Shah_Traveling_Agency_API.Areas.Authentications.Controllers;
using Shah_Traveling_Agency_API.Areas.Authentications.Dapper_Context;
using Shah_Traveling_Agency_API.Areas.SuperAdmin.Models;
using Shah_Traveling_Agency_API.Areas.SuperAdmin.Repositories;
using System.Data;

namespace Shah_Traveling_Agency_API.Areas.SuperAdmin.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class SuperAdminSetupController : BaseController
    {
        private readonly JwtService _jwtService;
        private readonly PasswordService _passwordService;
        private readonly SuperAdminSetupRepo _superAdminSetupRepo;

        public SuperAdminSetupController(JwtService jwtService, PasswordService passwordService, SuperAdminSetupRepo superAdminSetupRepo)
        {
            _jwtService = jwtService;
            _passwordService = passwordService;
            _superAdminSetupRepo = superAdminSetupRepo;
        }




        #region Branches


        // Get Branches
        [HttpPost("GetAllBranches")]
        public async Task<IActionResult> GetAllBranches(BranchVM vm)
        {
            try
            {


                var result =
                    await _superAdminSetupRepo.GetAllBranchesAsync(vm, UserId);

                switch (result.StatusCode)
                {

                    case 0:

                        return StatusCode(
                            StatusCodes.Status500InternalServerError,
                            new
                            {
                                success = false,
                                statusCode =
                                    StatusCodes.Status500InternalServerError,
                                message = result.Message
                            }
                        );


                    case 1:

                        return StatusCode(
                            StatusCodes.Status403Forbidden,
                            new
                            {
                                success = false,
                                statusCode =
                                    StatusCodes.Status403Forbidden,
                                message = result.Message
                            }
                        );

                    case 2:

                        return Ok(new
                        {
                            success = true,
                            statusCode = StatusCodes.Status200OK,
                            message = result.Message,
                            data = result.Data
                        });

                    case 3:

                        return NotFound(new
                        {
                            success = false,
                            statusCode = StatusCodes.Status404NotFound,
                            message = result.Message,
                            data = new List<GetBranchModel>()
                        });

                    default:

                        return StatusCode(
                            StatusCodes.Status500InternalServerError,
                            new
                            {
                                success = false,
                                statusCode =
                                    StatusCodes.Status500InternalServerError,
                                message =
                                    "Unexpected response from the server.",
                                data = new List<GetBranchModel>()
                            }
                        );
                }
            }
            catch (Exception ex)
            {
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    new
                    {
                        success = false,
                        statusCode =
                            StatusCodes.Status500InternalServerError,
                        message =
                            $"An unexpected API error occurred: {ex.Message}"
                    }
                );
            }
        }




        // Save Branches
        [HttpPost("AddBranch")]
        public async Task<IActionResult> AddBranch(AddBranchModel model)
        {
            Console.WriteLine($"BranchName: {model.BranchName}");
            Console.WriteLine($"Location: {model.Location}");
            Console.WriteLine($"IsActive: {model.IsActive}");
            Console.WriteLine($"UserId: {UserId}");
            try
            {
                if (model == null)
                {
                    return BadRequest(new
                    {
                        success = false,
                        statusCode = StatusCodes.Status400BadRequest,
                        message = "Invalid request."
                    });
                }

                if (string.IsNullOrWhiteSpace(model.BranchName))
                {
                    return BadRequest(new
                    {
                        success = false,
                        statusCode = StatusCodes.Status400BadRequest,
                        message = "Branch name is required."
                    });
                }

                if (string.IsNullOrWhiteSpace(model.Location))
                {
                    return BadRequest(new
                    {
                        success = false,
                        statusCode = StatusCodes.Status400BadRequest,
                        message = "Branch location is required."
                    });
                }

                var result = await _superAdminSetupRepo.AddBranchAsync(model, UserId);

                switch (result.StatusCode)
                {
                    case 3:

                        return StatusCode(
                            StatusCodes.Status201Created,
                            new
                            {
                                success = true,
                                statusCode = StatusCodes.Status201Created,
                                message = result.Message
                            }
                        );
                    case 1:

                        return StatusCode(
                            StatusCodes.Status403Forbidden,
                            new
                            {
                                success = false,
                                statusCode = StatusCodes.Status403Forbidden,
                                message = result.Message
                            }
                        );
                    case 2:

                        return Conflict(
                            new
                            {
                                success = false,
                                statusCode = StatusCodes.Status409Conflict,
                                message = result.Message
                            }
                        );
                    case 4:

                        return BadRequest(
                            new
                            {
                                success = false,
                                statusCode = StatusCodes.Status400BadRequest,
                                message = result.Message
                            }
                        );

                    case 0:

                        return StatusCode(
                            StatusCodes.Status500InternalServerError,
                            new
                            {
                                success = false,
                                statusCode =
                                    StatusCodes.Status500InternalServerError,
                                message = result.Message
                            }
                        );
                    default:

                        return StatusCode(
                            StatusCodes.Status500InternalServerError,
                            new
                            {
                                success = false,
                                statusCode =
                                    StatusCodes.Status500InternalServerError,
                                message = "Unexpected response from the server."
                            }
                        );
                }
            }
            catch (Exception ex)
            {
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    new
                    {
                        success = false,
                        statusCode =
                            StatusCodes.Status500InternalServerError,
                        message =
                            $"An unexpected API error occurred: {ex.Message}"
                    }
                );
            }
        }




        // Get Banch By Id
        [HttpGet("GetBranchByBranchId/{branchId}")]
        public async Task<IActionResult> GetBranchByBranchId(int branchId)
        {
            try
            {
                var result = await _superAdminSetupRepo.GetBranchByBranchId(branchId);

                if (result.ReturnValue == 2)
                {
                    return Ok(new
                    {
                        statusCode = 200,
                        status = true,
                        message = result.Message,
                        data = result.Data
                    });
                }

                if (result.ReturnValue == 1)
                {
                    return NotFound(new
                    {
                        statusCode = 404,
                        status = false,
                        message = result.Message,
                        data = (object?)null
                    });
                }

                if (result.ReturnValue == 3)
                {
                    return Ok(new
                    {
                        statusCode = 200,
                        status = false,
                        message = result.Message,
                        data = (object?)null
                    });
                }

                return StatusCode(500, new
                {
                    statusCode = 500,
                    status = false,
                    message = result.Message,
                    data = (object?)null
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    statusCode = 500,
                    status = false,
                    message = ex.Message,
                    data = (object?)null
                });
            }
        }






        // Update Branches
        [HttpPut("UpdateBranch")]
        public async Task<IActionResult> UpdateBranch([FromBody] UpdateBranchModel model)
        {
            try
            {

                var result = await _superAdminSetupRepo.UpdateBranch(model, UserId);

                if (result.StatusCode == 1)
                {
                    return Ok(new
                    {
                        status = true,
                        statusCode = 200,
                        message = result.Message,
                        data = (object?)null,
                        success = true
                    });
                }

                if (result.StatusCode == -1)
                {
                    return StatusCode(403, new
                    {
                        status = false,
                        statusCode = 403,
                        message = result.Message,
                        data = (object?)null,
                        success = false
                    });
                }

                return BadRequest(new
                {
                    status = false,
                    statusCode = 400,
                    message = result.Message,
                    data = (object?)null,
                    success = false
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    status = false,
                    statusCode = 500,
                    message = ex.Message,
                    data = (object?)null,
                    success = false
                });
            }
        }









        #endregion

        #region Countries

        // Get Countries
        [HttpPost("GetCountries")]
        public async Task<IActionResult> GetCountries(CountryVM vm)
        {
            try
            {
                var result = await _superAdminSetupRepo.GetCountriesAsync(vm, UserId);

                return result.ReturnValue switch
                {
                    0 => StatusCode(500, new
                    {
                        success = false,
                        statusCode = 500,
                        message = result.Message,
                        data = result.Data
                    }),

                    1 => StatusCode(403, new
                    {
                        success = false,
                        statusCode = 403,
                        message = result.Message,
                        data = result.Data
                    }),

                    2 => Ok(new
                    {
                        success = true,
                        statusCode = 200,
                        message = result.Message,
                        data = result.Data
                    }),

                    3 => Ok(new
                    {
                        success = true,
                        statusCode = 200,
                        message = result.Message,
                        data = result.Data
                    }),

                    _ => StatusCode(500, new
                    {
                        success = false,
                        statusCode = 500,
                        message = "Unknown response from stored procedure.",
                        data = result.Data
                    })
                };
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    statusCode = 500,
                    message = ex.Message,
                    data = Array.Empty<object>()
                });
            }
        }



        // Add Countries
        [HttpPost("AddCountry")]
        public async Task<IActionResult> AddCountry(AddCountryRequest model)
        {
            try
            {

                var result = await _superAdminSetupRepo.AddCountryAsync(model, UserId);

                return result.ReturnValue switch
                {
                    0 => StatusCode(500, new
                    {
                        success = false,
                        statusCode = 500,
                        message = result.Message
                    }),

                    1 => StatusCode(403, new
                    {
                        success = false,
                        statusCode = 403,
                        message = result.Message
                    }),

                    2 => Conflict(new
                    {
                        success = false,
                        statusCode = 409,
                        message = result.Message
                    }),

                    3 => Ok(new
                    {
                        success = true,
                        statusCode = 200,
                        message = result.Message
                    }),

                    4 => BadRequest(new
                    {
                        success = false,
                        statusCode = 400,
                        message = result.Message
                    }),

                    _ => StatusCode(500, new
                    {
                        success = false,
                        statusCode = 500,
                        message = "Unknown response from stored procedure."
                    })
                };
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    statusCode = 500,
                    message = ex.Message
                });
            }
        }





        // Update Contries
        [HttpPut("UpdateCountry")]
        public async Task<IActionResult> UpdateCountry([FromBody] CountryUpdateModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new
                {
                    success = false,
                    statusCode = 400,
                    message = "Invalid request data.",
                    data = (object)null
                });
            }

            var result = await _superAdminSetupRepo.UpdateCountry(model, UserId);

            switch (result.ReturnValue)
            {
                case 1:
                    return StatusCode(403, new
                    {
                        success = false,
                        statusCode = 403,
                        message = result.Message,
                        data = (object)null
                    });

                case 2:
                    return Conflict(new
                    {
                        success = false,
                        statusCode = 409,
                        message = result.Message,
                        data = (object)null
                    });

                case 3:
                    return Ok(new
                    {
                        success = true,
                        statusCode = 200,
                        message = result.Message,
                        data = (object)null
                    });

                case 4:
                    return NotFound(new
                    {
                        success = false,
                        statusCode = 404,
                        message = result.Message,
                        data = (object)null
                    });

                default:
                    return StatusCode(500, new
                    {
                        success = false,
                        statusCode = 500,
                        message = result.Message ?? "Something went wrong.",
                        data = (object)null
                    });
            }
        }
        #endregion

        #region Provinces

        // Add Provinces
        [HttpPost("AddProvince")]
        public async Task<IActionResult> AddProvince(AddProvinceModel model)
        {
            try
            {
                if (model == null)
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "Province data is required"
                    });
                }

                if (string.IsNullOrWhiteSpace(model.ProvinceName))
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "Province name is required"
                    });
                }

                var (success, statusCode, message) = await _superAdminSetupRepo.AddProvince(model, UserId);

                return StatusCode(statusCode, new
                {
                    success,
                    statusCode,
                    message
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    statusCode = 500,
                    message = ex.Message
                });
            }
        }



        // Get Provinces
        [HttpPost("GetProvincesList")]
        public async Task<IActionResult> GetProvinces(GetProvincesRequest vm)
        {
            try
            {
                var result = await _superAdminSetupRepo.GetProvincesAsync(vm, UserId);

                return result.ReturnValue switch
                {
                    2 => Ok(new
                    {
                        success = true,
                        message = result.Message,
                        totalCount = result.TotalCount,
                        data = result.Data
                    }),

                    3 => NotFound(new
                    {
                        success = false,
                        message = result.Message,
                        totalCount = 0,
                        data = result.Data
                    }),

                    1 => StatusCode(StatusCodes.Status403Forbidden, new
                    {
                        success = false,
                        message = result.Message
                    }),

                    _ => StatusCode(StatusCodes.Status500InternalServerError, new
                    {
                        success = false,
                        message = result.Message
                    })
                };
            }
            catch (Exception ex)
            {
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    new
                    {
                        success = false,
                        message = ex.Message
                    });
            }
        }




        // Update Provinces
        [HttpPut("UpdateProvince")]
        public async Task<IActionResult> UpdateProvince([FromBody] UpdateProvinceModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new
                {
                    status = "Failed",
                    statusCode = 400,
                    message = "Invalid request data",
                    data = (object)null,
                    success = false
                });
            }

            var result = await _superAdminSetupRepo.UpdateProvince(model, UserId);

            switch (result.ReturnCode)
            {
                case 3:
                    return Ok(new
                    {
                        status = "Success",
                        statusCode = 200,
                        message = result.Message,
                        data = (object)null,
                        success = true
                    });

                case 1:
                    return StatusCode(403, new
                    {
                        status = "Failed",
                        statusCode = 403,
                        message = result.Message,
                        data = (object)null,
                        success = false
                    });

                case 2:
                    return Conflict(new
                    {
                        status = "Failed",
                        statusCode = 409,
                        message = result.Message,
                        data = (object)null,
                        success = false
                    });

                case 4:
                    return BadRequest(new
                    {
                        status = "Failed",
                        statusCode = 400,
                        message = result.Message,
                        data = (object)null,
                        success = false
                    });

                default:
                    return StatusCode(500, new
                    {
                        status = "Failed",
                        statusCode = 500,
                        message = result.Message,
                        data = (object)null,
                        success = false
                    });
            }
        }
        #endregion

        #region Cities

        // Add Cities

        [HttpPost("AddCity")]
        public async Task<IActionResult> AddCity(AddCityModel model)
        {
            try
            {
                if (model == null)
                {
                    return BadRequest(new
                    {
                        success = false,
                        statusCode = 400,
                        message = "City data is required"
                    });
                }

                if (string.IsNullOrWhiteSpace(model.CityName))
                {
                    return BadRequest(new
                    {
                        success = false,
                        statusCode = 400,
                        message = "City name is required"
                    });
                }

                if (model.CountryId <= 0)
                {
                    return BadRequest(new
                    {
                        success = false,
                        statusCode = 400,
                        message = "Country is required"
                    });
                }

                if (model.ProvinceId <= 0)
                {
                    return BadRequest(new
                    {
                        success = false,
                        statusCode = 400,
                        message = "Province is required"
                    });
                }

                var (success, statusCode, message) = await _superAdminSetupRepo.AddCity(model, UserId);

                return StatusCode(statusCode, new
                {
                    success,
                    statusCode,
                    message
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    statusCode = 500,
                    message = ex.Message
                });
            }
        }



        // Get Cities List
        [HttpPost("GetCitiesList")]
        public async Task<IActionResult> GetCities(GetCitiesRequestModel model)
        {
            try
            {
                var (success, statusCode, message, data, totalCount) = await _superAdminSetupRepo.GetCities(model, UserId);

                return StatusCode(statusCode, new
                {
                    success,
                    statusCode,
                    message,
                    totalCount,
                    data
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    statusCode = 500,
                    message = ex.Message
                });
            }
        }

        #endregion

        #region Post Types


        // Add Post Types
        [HttpPost("AddPostType")]
        public async Task<IActionResult> AddPostType(AddPostTypeModel model)
        {
            try
            {
                var result = await _superAdminSetupRepo.AddPostTypeAsync(model, UserId);

                return result.ReturnValue switch
                {
                    3 => Ok(new
                    {
                        statusCode = StatusCodes.Status200OK,
                        status = true,
                        message = result.Message
                    }),

                    2 => Conflict(new
                    {
                        statusCode = StatusCodes.Status409Conflict,
                        status = false,
                        message = result.Message
                    }),

                    1 => StatusCode(StatusCodes.Status403Forbidden, new
                    {
                        statusCode = StatusCodes.Status403Forbidden,
                        status = false,
                        message = result.Message
                    }),

                    4 => BadRequest(new
                    {
                        statusCode = StatusCodes.Status400BadRequest,
                        status = false,
                        message = result.Message
                    }),

                    _ => StatusCode(
                        StatusCodes.Status500InternalServerError,
                        new
                        {
                            statusCode = StatusCodes.Status500InternalServerError,
                            status = false,
                            message = result.Message
                        })
                };
            }
            catch (Exception ex)
            {
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    new
                    {
                        statusCode = StatusCodes.Status500InternalServerError,
                        status = false,
                        message = ex.Message
                    });
            }
        }




        // Get Post Types
        [HttpPost("GetTravelTypes")]
        public async Task<IActionResult> GetTravelTypes(GetTravelTypeRequest vm)
        {
            try
            {
                var result = await _superAdminSetupRepo.GetTravelTypesAsync(vm, UserId);

                return result.ReturnValue switch
                {
                    2 => Ok(new
                    {
                        statusCode = StatusCodes.Status200OK,
                        status = true,
                        message = result.Message,
                        data = result.Data
                    }),

                    3 => NotFound(new
                    {
                        statusCode = StatusCodes.Status404NotFound,
                        status = false,
                        message = result.Message,
                        data = result.Data
                    }),

                    1 => StatusCode(StatusCodes.Status403Forbidden, new
                    {
                        statusCode = StatusCodes.Status403Forbidden,
                        status = false,
                        message = result.Message
                    }),

                    _ => StatusCode(
                        StatusCodes.Status500InternalServerError,
                        new
                        {
                            statusCode = StatusCodes.Status500InternalServerError,
                            status = false,
                            message = result.Message
                        })
                };
            }
            catch (Exception ex)
            {
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    new
                    {
                        statusCode = StatusCodes.Status500InternalServerError,
                        status = false,
                        message = ex.Message
                    });
            }
        }
        #endregion

        #region Branch Logos
        [HttpPost("AddBranchLogo")]
        public async Task<IActionResult> AddBranchLogo([FromForm] AddBranchLogoModel model)
        {
            string? physicalFilePath = null;

            try
            {
                // ----------------------------------------
                // Validate BranchId
                // ----------------------------------------

                if (model.BranchId <= 0)
                {
                    return BadRequest(new
                    {
                        statusCode = StatusCodes.Status400BadRequest,
                        status = false,
                        message = "BranchId is required."
                    });
                }

                // ----------------------------------------
                // Validate File
                // ----------------------------------------

                if (model.Logo == null || model.Logo.Length == 0)
                {
                    return BadRequest(new
                    {
                        statusCode = StatusCodes.Status400BadRequest,
                        status = false,
                        message = "Please upload a logo."
                    });
                }

                // ----------------------------------------
                // Allowed Extensions
                // ----------------------------------------

                var allowedExtensions = new[]
                {
            ".jpg",
            ".jpeg",
            ".png",
            ".webp"
        };

                var extension = Path
                    .GetExtension(model.Logo.FileName)
                    .ToLowerInvariant();

                if (!allowedExtensions.Contains(extension))
                {
                    return BadRequest(new
                    {
                        statusCode = StatusCodes.Status400BadRequest,
                        status = false,
                        message = "Only JPG, JPEG, PNG and WEBP files are allowed."
                    });
                }

                // ----------------------------------------
                // Allowed Content Types
                // ----------------------------------------

                var allowedContentTypes = new[]
                {
            "image/jpeg",
            "image/png",
            "image/webp"
        };

                var contentType =
                    model.Logo.ContentType.ToLowerInvariant();

                if (!allowedContentTypes.Contains(contentType))
                {
                    return BadRequest(new
                    {
                        statusCode = StatusCodes.Status400BadRequest,
                        status = false,
                        message = "Invalid image file."
                    });
                }

                // ----------------------------------------
                // Maximum File Size = 5 MB
                // ----------------------------------------

                const long maxFileSize = 5 * 1024 * 1024;

                if (model.Logo.Length > maxFileSize)
                {
                    return BadRequest(new
                    {
                        statusCode = StatusCodes.Status400BadRequest,
                        status = false,
                        message = "Logo size cannot exceed 5 MB."
                    });
                }

                // ----------------------------------------
                // Create Folder
                // ----------------------------------------

                var folderPath = Path.Combine(
                    Directory.GetCurrentDirectory(),
                    "wwwroot",
                    "uploads",
                    "branch-logos");

                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }

                // ----------------------------------------
                // Generate Unique File Name
                // ----------------------------------------

                var uniqueFileName =
                    $"{Guid.NewGuid():N}{extension}";

                physicalFilePath =
                    Path.Combine(folderPath, uniqueFileName);

                // ----------------------------------------
                // Save Physical File
                // ----------------------------------------

                await using (var stream = new FileStream(
                    physicalFilePath,
                    FileMode.Create))
                {
                    await model.Logo.CopyToAsync(stream);
                }

                // ----------------------------------------
                // Path to Save in Database
                // ----------------------------------------

                var logoPath =
                    $"/uploads/branch-logos/{uniqueFileName}";

                // ----------------------------------------
                // Save Logo Information in Database
                // ----------------------------------------

                var result =
                    await _superAdminSetupRepo.AddBranchLogoAsync(
                        model,
                        logoPath,
                        model.Logo.FileName,
                        extension,
                        UserId);

                // ----------------------------------------
                // Success
                // ----------------------------------------

                if (result.ReturnValue == 2)
                {
                    return Ok(new
                    {
                        statusCode = StatusCodes.Status200OK,
                        status = true,
                        message = result.Message
                    });
                }

                // ----------------------------------------
                // Branch Not Found
                // ----------------------------------------

                if (result.ReturnValue == 1)
                {
                    if (System.IO.File.Exists(physicalFilePath))
                    {
                        System.IO.File.Delete(physicalFilePath);
                    }

                    return NotFound(new
                    {
                        statusCode = StatusCodes.Status404NotFound,
                        status = false,
                        message = result.Message
                    });
                }

                // ----------------------------------------
                // Database Error
                // ----------------------------------------

                if (System.IO.File.Exists(physicalFilePath))
                {
                    System.IO.File.Delete(physicalFilePath);
                }

                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    new
                    {
                        statusCode = StatusCodes.Status500InternalServerError,
                        status = false,
                        message = result.Message
                    });
            }
            catch (Exception ex)
            {
                // ----------------------------------------
                // Delete File if DB/API Failed
                // ----------------------------------------

                if (!string.IsNullOrEmpty(physicalFilePath) &&
                    System.IO.File.Exists(physicalFilePath))
                {
                    System.IO.File.Delete(physicalFilePath);
                }

                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    new
                    {
                        statusCode = StatusCodes.Status500InternalServerError,
                        status = false,
                        message = ex.Message
                    });
            }
        }




        // Get Branch Logo
        [HttpGet("GetBranchLogoList")]
        public async Task<IActionResult> GetBranchLogo()
        {
            try
            {

                var result = await _superAdminSetupRepo.GetBranchLogoAsync(UserId);

                return result.ReturnValue switch
                {
                    2 => Ok(new
                    {
                        statusCode = StatusCodes.Status200OK,
                        status = true,
                        message = result.Message,
                        data = result.Data
                    }),

                    1 => NotFound(new
                    {
                        statusCode = StatusCodes.Status404NotFound,
                        status = false,
                        message = result.Message,
                        data = (object?)null
                    }),

                    3 => NotFound(new
                    {
                        statusCode = StatusCodes.Status404NotFound,
                        status = false,
                        message = result.Message,
                        data = (object?)null
                    }),

                    _ => StatusCode(
                        StatusCodes.Status500InternalServerError,
                        new
                        {
                            statusCode = StatusCodes.Status500InternalServerError,
                            status = false,
                            message = result.Message,
                            data = (object?)null
                        })
                };
            }
            catch (Exception ex)
            {
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    new
                    {
                        statusCode = StatusCodes.Status500InternalServerError,
                        status = false,
                        message = ex.Message,
                        data = (object?)null
                    });
            }
        }
        #endregion

        #region Post Categories


        // Add Post Categories
        [HttpPost("AddPostCategory")]
        public async Task<IActionResult> AddPostCategory(AddPostCategoryModel model)
        {
            try
            {
                var result = await _superAdminSetupRepo.AddPostCategoryAsync(model, UserId);

                return result.ReturnValue switch
                {
                    3 => Ok(new
                    {
                        statusCode = StatusCodes.Status200OK,
                        status = true,
                        message = result.Message
                    }),

                    2 => Conflict(new
                    {
                        statusCode = StatusCodes.Status409Conflict,
                        status = false,
                        message = result.Message
                    }),

                    1 => StatusCode(
                        StatusCodes.Status403Forbidden,
                        new
                        {
                            statusCode = StatusCodes.Status403Forbidden,
                            status = false,
                            message = result.Message
                        }),

                    4 => BadRequest(new
                    {
                        statusCode = StatusCodes.Status400BadRequest,
                        status = false,
                        message = result.Message
                    }),

                    _ => StatusCode(
                        StatusCodes.Status500InternalServerError,
                        new
                        {
                            statusCode = StatusCodes.Status500InternalServerError,
                            status = false,
                            message = result.Message
                        })
                };
            }
            catch (Exception ex)
            {
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    new
                    {
                        statusCode = StatusCodes.Status500InternalServerError,
                        status = false,
                        message = ex.Message
                    });
            }
        }





        // Get Post Categories
        [HttpPost("GetPostCategories")]
        public async Task<IActionResult> GetPostCategories(GetPostCategoryRequest vm)
        {
            try
            {
                var result = await _superAdminSetupRepo.GetPostCategoriesAsync(vm, UserId);

                return result.ReturnValue switch
                {
                    2 => Ok(new
                    {
                        statusCode = StatusCodes.Status200OK,
                        status = true,
                        message = result.Message,
                        totalCount = result.TotalCount,
                        data = result.Data
                    }),

                    3 => NotFound(new
                    {
                        statusCode = StatusCodes.Status404NotFound,
                        status = false,
                        message = result.Message,
                        totalCount = 0,
                        data = result.Data
                    }),

                    1 => StatusCode(
                        StatusCodes.Status403Forbidden,
                        new
                        {
                            statusCode = StatusCodes.Status403Forbidden,
                            status = false,
                            message = result.Message,
                            totalCount = 0,
                            data = result.Data
                        }),

                    _ => StatusCode(
                        StatusCodes.Status500InternalServerError,
                        new
                        {
                            statusCode = StatusCodes.Status500InternalServerError,
                            status = false,
                            message = result.Message,
                            totalCount = 0,
                            data = result.Data
                        })
                };
            }
            catch (Exception ex)
            {
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    new
                    {
                        statusCode = StatusCodes.Status500InternalServerError,
                        status = false,
                        message = ex.Message,
                        totalCount = 0,
                        data = Enumerable.Empty<GetPostCategoryModel>()
                    });
            }
        }
        #endregion

        #region Airlines

        // Add Airlines
        [HttpPost("AddAirline")]
        public async Task<IActionResult> AddAirline([FromBody] AddAirlineRequest model)
        {
            try
            {
                if (model == null)
                {
                    return BadRequest(new
                    {
                        statusCode = 400,
                        status = "Failed",
                        message = "Invalid request."
                    });
                }


                var result = await _superAdminSetupRepo.AddAirlineAsync(model, UserId);

                switch (result.ReturnValue)
                {
                    case 1:
                        return Ok(new
                        {
                            statusCode = 200,
                            status = "Success",
                            message = result.Message
                        });

                    case 2:
                        return BadRequest(new
                        {
                            statusCode = 400,
                            status = "Failed",
                            message = result.Message
                        });

                    default:
                        return StatusCode(500, new
                        {
                            statusCode = 500,
                            status = "Exception Error",
                            message = result.Message
                        });
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    statusCode = 500,
                    status = "Exception Error",
                    message = ex.Message
                });
            }
        }





        // Get Airlines
        [HttpPost("GetAirlines")]
        public async Task<IActionResult> GetAirlines(AirlineVM vm)
        {
            try
            {


                var result = await _superAdminSetupRepo.GetAirlinesAsync(vm, UserId);


                switch (result.ReturnValue)
                {
                    case 1:

                        return Ok(new
                        {
                            statusCode = 200,
                            status = "Success",
                            message = result.Message,
                            data = result.Data,
                            totalCount = result.TotalCount
                        });


                    case 2:

                        return StatusCode(403, new
                        {
                            statusCode = 403,
                            status = "Failed",
                            message = result.Message,
                            data = Array.Empty<object>(),
                            totalCount = 0
                        });


                    case 3:

                        return NotFound(new
                        {
                            statusCode = 404,
                            status = "Failed",
                            message = result.Message,
                            data = Array.Empty<object>(),
                            totalCount = 0
                        });


                    default:

                        return StatusCode(500, new
                        {
                            statusCode = 500,
                            status = "Exception Error",
                            message = result.Message,
                            data = Array.Empty<object>(),
                            totalCount = 0
                        });
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    statusCode = 500,
                    status = "Exception Error",
                    message = ex.Message,
                    data = Array.Empty<object>(),
                    totalCount = 0
                });
            }
        }






        // Edit Airlines
        [HttpPut("EditAirline")]
        public async Task<IActionResult> EditAirline([FromBody] EditAirlineRequest model)
        {
            try
            {

                if (model == null)
                {
                    return BadRequest(new
                    {
                        status = false,
                        statusCode = 400,
                        message = "Invalid request",
                        data = (object?)null,
                        success = false
                    });
                }


                if (model.AirlineId <= 0)
                {
                    return BadRequest(new
                    {
                        status = false,
                        statusCode = 400,
                        message = "Invalid Airline ID",
                        data = (object?)null,
                        success = false
                    });
                }



                if (model.CountryId <= 0)
                {
                    return BadRequest(new
                    {
                        status = false,
                        statusCode = 400,
                        message = "Country is required",
                        data = (object?)null,
                        success = false
                    });
                }


                var result = await _superAdminSetupRepo.EditAirline(model, UserId);

                return result.StatusCode switch
                {
                    3 => Ok(new
                    {
                        status = true,
                        statusCode = 200,
                        message = result.Message,
                        data = new
                        {
                            airlineId = model.AirlineId
                        },
                        success = true
                    }),

                    2 => Conflict(new
                    {
                        status = false,
                        statusCode = 409,
                        message = result.Message,
                        data = (object?)null,
                        success = false
                    }),

                    1 => StatusCode(403, new
                    {
                        status = false,
                        statusCode = 403,
                        message = result.Message,
                        data = (object?)null,
                        success = false
                    }),

                    4 => NotFound(new
                    {
                        status = false,
                        statusCode = 404,
                        message = result.Message,
                        data = (object?)null,
                        success = false
                    }),

                    _ => StatusCode(500, new
                    {
                        status = false,
                        statusCode = 500,
                        message = result.Message,
                        data = (object?)null,
                        success = false
                    })
                };
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    status = false,
                    statusCode = 500,
                    message = ex.Message,
                    data = (object?)null,
                    success = false
                });
            }
        }





        // Delete Airliens
        [HttpDelete("DeleteAirline/{airlineId}")]
        public async Task<IActionResult> DeleteAirline(int airlineId)
        {
            try
            {
                var result = await _superAdminSetupRepo.DeleteAirline(airlineId, UserId);

                return result.StatusCode switch
                {

                    2 => Ok(new
                    {
                        status = true,
                        statusCode = 200,
                        message = result.Message,
                        data = new
                        {
                            airlineId = airlineId
                        },
                        success = true
                    }),

                    1 => StatusCode(403, new
                    {
                        status = false,
                        statusCode = 403,
                        message = result.Message,
                        data = (object?)null,
                        success = false
                    }),

                    3 => BadRequest(new
                    {
                        status = false,
                        statusCode = 400,
                        message = result.Message,
                        data = (object?)null,
                        success = false
                    }),

                    _ => StatusCode(500, new
                    {
                        status = false,
                        statusCode = 500,
                        message = result.Message,
                        data = (object?)null,
                        success = false
                    })
                };
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    status = false,
                    statusCode = 500,
                    message = ex.Message,
                    data = (object?)null,
                    success = false
                });
            }
        }

        #endregion

        #region Airports

        // Add Airports
        [HttpPost("AddAirport")]
        public async Task<IActionResult> AddAirport([FromBody] AddAirportRequest request)
        {
            try
            {
                var result = await _superAdminSetupRepo.AddAirportAsync(request, UserId);

                return result.StatusCode switch
                {
                    3 => Ok(new
                    {
                        status = true,
                        statusCode = 200,
                        message = result.Message,
                        data = (object?)null,
                        success = true
                    }),

                    1 => StatusCode(403, new
                    {
                        status = false,
                        statusCode = 403,
                        message = result.Message,
                        data = (object?)null,
                        success = false
                    }),

                    2 => Conflict(new
                    {
                        status = false,
                        statusCode = 409,
                        message = result.Message,
                        data = (object?)null,
                        success = false
                    }),

                    4 => BadRequest(new
                    {
                        status = false,
                        statusCode = 400,
                        message = result.Message,
                        data = (object?)null,
                        success = false
                    }),

                    _ => StatusCode(500, new
                    {
                        status = false,
                        statusCode = 500,
                        message = result.Message,
                        data = (object?)null,
                        success = false
                    })
                };
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    status = false,
                    statusCode = 500,
                    message = ex.Message,
                    data = (object?)null,
                    success = false
                });
            }
        }





        // Get Airports
        [HttpPost("GetAirports")]
        public async Task<IActionResult> GetAirports([FromBody] AirportListRequest request)
        {
            try
            {

                var result = await _superAdminSetupRepo.GetAirportsAsync(request, UserId);


                if (result.StatusCode == 3)
                {
                    return Ok(new
                    {
                        status = true,
                        statusCode = 200,
                        message = result.Message,

                        data = new
                        {
                            data = result.Data,
                            totalCount = result.TotalCount,
                            filterCount = result.TotalCount
                        },

                        success = true
                    });
                }


                if (result.StatusCode == 1)
                {
                    return StatusCode(
                        StatusCodes.Status403Forbidden,
                        new
                        {
                            status = false,
                            statusCode = 403,
                            message = result.Message,
                            data = (object?)null,
                            success = false
                        });
                }


                if (result.StatusCode == 4)
                {
                    return Ok(new
                    {
                        status = true,
                        statusCode = 200,
                        message = result.Message,

                        data = new
                        {
                            data = new List<AirportModel>(),
                            totalCount = 0,
                            filterCount = 0
                        },

                        success = true
                    });
                }


                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    new
                    {
                        status = false,
                        statusCode = 500,
                        message = result.Message,
                        data = (object?)null,
                        success = false
                    });
            }
            catch (Exception ex)
            {
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    new
                    {
                        status = false,
                        statusCode = 500,
                        message = ex.Message,
                        data = (object?)null,
                        success = false
                    });
            }
        }




        // Update Airports
        [HttpPut("UpdateAirport")]
        public async Task<IActionResult> UpdateAirport([FromBody] UpdateAirportRequest request)
        {
            try
            {
                var result = await _superAdminSetupRepo.UpdateAirportAsync(request, UserId);

                switch (result.StatusCode)
                {
                    case 3:

                        return Ok(new
                        {
                            status = true,
                            statusCode = 200,
                            message = result.Message,
                            data = (object?)null,
                            success = true
                        });

                    case 1:

                        return StatusCode(403, new
                        {
                            status = false,
                            statusCode = 403,
                            message = result.Message,
                            data = (object?)null,
                            success = false
                        });

                    case 2:

                        return Conflict(new
                        {
                            status = false,
                            statusCode = 409,
                            message = result.Message,
                            data = (object?)null,
                            success = false
                        });

                    case 4:

                        return BadRequest(new
                        {
                            status = false,
                            statusCode = 400,
                            message = result.Message,
                            data = (object?)null,
                            success = false
                        });


                    default:

                        return StatusCode(500, new
                        {
                            status = false,
                            statusCode = 500,
                            message = result.Message,
                            data = (object?)null,
                            success = false
                        });
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    status = false,
                    statusCode = 500,
                    message = ex.Message,
                    data = (object?)null,
                    success = false
                });
            }
        }





        // Delete Airports
        [HttpDelete("DeleteAirport/{airportId:int}")]
        public async Task<IActionResult> DeleteAirport(int airportId)
        {
            try
            {


                if (airportId <= 0)
                {
                    return BadRequest(new
                    {
                        status = false,
                        statusCode = 400,
                        message = "Invalid AirportId.",
                        data = (object?)null,
                        success = false
                    });
                }

                var result = await _superAdminSetupRepo.DeleteAirportAsync(airportId, UserId);

                switch (result.StatusCode)
                {
                    case 3:

                        return Ok(new
                        {
                            status = true,
                            statusCode = 200,
                            message = result.Message,
                            data = (object?)null,
                            success = true
                        });

                    case 1:

                        return StatusCode(403, new
                        {
                            status = false,
                            statusCode = 403,
                            message = result.Message,
                            data = (object?)null,
                            success = false
                        });

                    case 4:

                        return NotFound(new
                        {
                            status = false,
                            statusCode = 404,
                            message = result.Message,
                            data = (object?)null,
                            success = false
                        });

                    default:

                        return StatusCode(500, new
                        {
                            status = false,
                            statusCode = 500,
                            message = result.Message,
                            data = (object?)null,
                            success = false
                        });
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    status = false,
                    statusCode = 500,
                    message = ex.Message,
                    data = (object?)null,
                    success = false
                });
            }
        }
        #endregion

        #region Services

        // Add Services
        [HttpPost("AddService")]
        public async Task<IActionResult> AddService([FromBody] AddServiceRequest model)
        {
            if (model == null)
            {
                return BadRequest(new
                {
                    status = false,
                    statusCode = 400,
                    message = "Invalid request",
                    data = (object?)null,
                    success = false
                });
            }

            if (string.IsNullOrWhiteSpace(model.ServiceName))
            {
                return BadRequest(new
                {
                    status = false,
                    statusCode = 400,
                    message = "Service name is required",
                    data = (object?)null,
                    success = false
                });
            }


            var result = await _superAdminSetupRepo.AddService(model, UserId);

            return result.StatusCode switch
            {
                3 => Ok(new
                {
                    status = true,
                    statusCode = 200,
                    message = result.Message,
                    data = (object?)null,
                    success = true
                }),

                1 => StatusCode(403, new
                {
                    status = false,
                    statusCode = 403,
                    message = result.Message,
                    data = (object?)null,
                    success = false
                }),

                2 => Conflict(new
                {
                    status = false,
                    statusCode = 409,
                    message = result.Message,
                    data = (object?)null,
                    success = false
                }),

                4 => BadRequest(new
                {
                    status = false,
                    statusCode = 400,
                    message = result.Message,
                    data = (object?)null,
                    success = false
                }),

                _ => StatusCode(500, new
                {
                    status = false,
                    statusCode = 500,
                    message = result.Message,
                    data = (object?)null,
                    success = false
                })
            };
        }





        // Get Services

        [HttpPost("GetServices")]
        public async Task<IActionResult> GetServices(GetServicesRequest vm)
        {
            try
            {

                var result = await _superAdminSetupRepo.GetServices(vm, UserId);


                return result.StatusCode switch
                {

                    2 => Ok(new
                    {
                        status = true,
                        statusCode = 200,
                        message = result.Message,
                        data = new
                        {
                            items = result.Data,
                            totalCount = result.TotalCount
                        },
                        success = true
                    }),


                    1 => StatusCode(403, new
                    {
                        status = false,
                        statusCode = 403,
                        message = result.Message,
                        data = (object?)null,
                        success = false
                    }),

                    3 => NotFound(new
                    {
                        status = false,
                        statusCode = 404,
                        message = result.Message,
                        data = new
                        {
                            items = result.Data,
                            totalCount = result.TotalCount
                        },
                        success = false
                    }),
                    _ => StatusCode(500, new
                    {
                        status = false,
                        statusCode = 500,
                        message = result.Message,
                        data = (object?)null,
                        success = false
                    })
                };
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    status = false,
                    statusCode = 500,
                    message = ex.Message,
                    data = (object?)null,
                    success = false
                });
            }
        }





        // Delete Services
        [HttpDelete("DeleteService/{serviceId}")]
        public async Task<IActionResult> DeleteService(int serviceId)
        {
            try
            {
                if (serviceId <= 0)
                {
                    return BadRequest(new
                    {
                        status = false,
                        statusCode = 400,
                        message = "Invalid Service ID",
                        data = (object?)null,
                        success = false
                    });
                }

                var result = await _superAdminSetupRepo.DeleteService(serviceId, UserId);


                return result.StatusCode switch
                {

                    2 => Ok(new
                    {
                        status = true,
                        statusCode = 200,
                        message = result.Message,
                        data = new
                        {
                            serviceId
                        },
                        success = true
                    }),

                    1 => StatusCode(403, new
                    {
                        status = false,
                        statusCode = 403,
                        message = result.Message,
                        data = (object?)null,
                        success = false
                    }),


                    3 => NotFound(new
                    {
                        status = false,
                        statusCode = 404,
                        message = result.Message,
                        data = (object?)null,
                        success = false
                    }),

                    _ => StatusCode(500, new
                    {
                        status = false,
                        statusCode = 500,
                        message = result.Message,
                        data = (object?)null,
                        success = false
                    })
                };
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    status = false,
                    statusCode = 500,
                    message = ex.Message,
                    data = (object?)null,
                    success = false
                });
            }
        }





        // Edit Services
        [HttpPut("EditService")]
        public async Task<IActionResult> EditService(EditServiceRequest model)
        {
            try
            {

                if (model == null)
                {
                    return BadRequest(new
                    {
                        status = false,
                        statusCode = 400,
                        message = "Invalid request",
                        data = (object?)null,
                        success = false
                    });
                }


                if (model.ServiceId <= 0)
                {
                    return BadRequest(new
                    {
                        status = false,
                        statusCode = 400,
                        message = "Invalid Service ID",
                        data = (object?)null,
                        success = false
                    });
                }


                if (string.IsNullOrWhiteSpace(model.ServiceName))
                {
                    return BadRequest(new
                    {
                        status = false,
                        statusCode = 400,
                        message = "Service name is required",
                        data = (object?)null,
                        success = false
                    });
                }

                var result = await _superAdminSetupRepo.EditService(model, UserId);

                return result.StatusCode switch
                {

                    2 => Ok(new
                    {
                        status = true,
                        statusCode = 200,
                        message = result.Message,
                        data = new
                        {
                            serviceId = model.ServiceId
                        },
                        success = true
                    }),

                    1 => StatusCode(403, new
                    {
                        status = false,
                        statusCode = 403,
                        message = result.Message,
                        data = (object?)null,
                        success = false
                    }),



                    3 => NotFound(new
                    {
                        status = false,
                        statusCode = 404,
                        message = result.Message,
                        data = (object?)null,
                        success = false
                    }),

                    _ => StatusCode(500, new
                    {
                        status = false,
                        statusCode = 500,
                        message = result.Message,
                        data = (object?)null,
                        success = false
                    })
                };
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    status = false,
                    statusCode = 500,
                    message = ex.Message,
                    data = (object?)null,
                    success = false
                });
            }
        }
        #endregion

        #region Get All Users

        [HttpPost("GetUsersList")]
        public async Task<IActionResult> GetUsers(GetAllUsersVM vm)
        {
            try
            {

                var result = await _superAdminSetupRepo.GetUsersAsync(vm, UserId);
                if (result.StatusCode == 1)
                {
                    return StatusCode(StatusCodes.Status403Forbidden, new
                    {
                        status = false,
                        statusCode = 403,
                        message = result.Message,
                        data = new List<object>(),
                        totalCount = 0,
                        success = false
                    });
                }

                if (result.StatusCode == 0)
                {
                    return StatusCode(
                        StatusCodes.Status500InternalServerError,
                        new
                        {
                            status = false,
                            statusCode = 500,
                            message = result.Message,
                            data = new List<object>(),
                            totalCount = 0,
                            success = false
                        });
                }

                if (result.StatusCode == 3)
                {
                    return NotFound(new
                    {
                        status = false,
                        statusCode = 404,
                        message = result.Message,
                        data = new List<object>(),
                        totalCount = result.TotalCount,
                        success = false
                    });
                }

                return Ok(new
                {
                    status = true,
                    statusCode = 200,
                    message = result.Message,
                    data = result.Data,
                    totalCount = result.TotalCount,
                    success = true
                });
            }
            catch (Exception ex)
            {
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    new
                    {
                        status = false,
                        statusCode = 500,
                        message = ex.Message,
                        data = new List<object>(),
                        totalCount = 0,
                        success = false
                    });
            }
        }
        #endregion

        #region Passenger Types


        // Get Passenger Types
        [HttpGet("GetPassengerTypes")]
        public async Task<IActionResult> GetPassengerTypes()
        {
            try
            {

                var result = await _superAdminSetupRepo.GetPassengerTypesAsync(UserId);

                if (result.ReturnCode == 2)
                {
                    return Ok(new
                    {
                        status = true,
                        statusCode = 200,
                        message = result.Message,
                        data = result.Data,
                        success = true
                    });
                }

                if (result.ReturnCode == 3)
                {
                    return Ok(new
                    {
                        status = true,
                        statusCode = 200,
                        message = result.Message,
                        data = new List<PassengerTypeModel>(),
                        success = true
                    });
                }

                if (result.ReturnCode == 1)
                {
                    return StatusCode(403, new
                    {
                        status = false,
                        statusCode = 403,
                        message = result.Message,
                        data = (object?)null,
                        success = false
                    });
                }

                return BadRequest(new
                {
                    status = false,
                    statusCode = 400,
                    message = result.Message,
                    data = (object?)null,
                    success = false
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    status = false,
                    statusCode = 500,
                    message = ex.Message,
                    data = (object?)null,
                    success = false
                });
            }
        }







        // Add Passenger Types
        [HttpPost("AddPassengerType")]
        public async Task<IActionResult> AddPassengerType([FromBody] AddPassengerTypeRequest request)
        {
            try
            {

                var result = await _superAdminSetupRepo.AddPassengerTypeAsync(request, UserId);

                if (result.ReturnCode == 4)
                {
                    return Ok(new
                    {
                        status = true,
                        statusCode = 200,
                        message = result.Message,
                        data = (object?)null,
                        success = true
                    });
                }

                if (result.ReturnCode == 1)
                {
                    return BadRequest(new
                    {
                        status = false,
                        statusCode = 400,
                        message = result.Message,
                        data = (object?)null,
                        success = false
                    });
                }

                if (result.ReturnCode == 2)
                {
                    return Conflict(new
                    {
                        status = false,
                        statusCode = 409,
                        message = result.Message,
                        data = (object?)null,
                        success = false
                    });
                }

                if (result.ReturnCode == 3)
                {
                    return StatusCode(403, new
                    {
                        status = false,
                        statusCode = 403,
                        message = result.Message,
                        data = (object?)null,
                        success = false
                    });
                }

                return BadRequest(new
                {
                    status = false,
                    statusCode = 400,
                    message = result.Message,
                    data = (object?)null,
                    success = false
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    status = false,
                    statusCode = 500,
                    message = ex.Message,
                    data = (object?)null,
                    success = false
                });
            }
        }







        // Update Passenger Types
        [HttpPut("UpdatePassengerType")]
        public async Task<IActionResult> UpdatePassengerType([FromBody] UpdatePassengerTypeRequest request)
        {
            try
            {

                var result = await _superAdminSetupRepo.UpdatePassengerTypeAsync(request, UserId);

                if (result.ReturnCode == 5)
                {
                    return Ok(new
                    {
                        status = true,
                        statusCode = 200,
                        message = result.Message,
                        data = (object?)null,
                        success = true
                    });
                }

                if (result.ReturnCode == 1)
                {
                    return NotFound(new
                    {
                        status = false,
                        statusCode = 404,
                        message = result.Message,
                        data = (object?)null,
                        success = false
                    });
                }

                if (result.ReturnCode == 2)
                {
                    return BadRequest(new
                    {
                        status = false,
                        statusCode = 400,
                        message = result.Message,
                        data = (object?)null,
                        success = false
                    });
                }

                if (result.ReturnCode == 3)
                {
                    return Conflict(new
                    {
                        status = false,
                        statusCode = 409,
                        message = result.Message,
                        data = (object?)null,
                        success = false
                    });
                }

                if (result.ReturnCode == 4)
                {
                    return StatusCode(403, new
                    {
                        status = false,
                        statusCode = 403,
                        message = result.Message,
                        data = (object?)null,
                        success = false
                    });
                }

                return BadRequest(new
                {
                    status = false,
                    statusCode = 400,
                    message = result.Message,
                    data = (object?)null,
                    success = false
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    status = false,
                    statusCode = 500,
                    message = ex.Message,
                    data = (object?)null,
                    success = false
                });
            }
        }
        #endregion

        #region Flight Types


        [HttpPost("AddFlightJourneyType")]
        public async Task<IActionResult> AddFlightJourneyType([FromBody] FlightJourneyTypeAddRequest request)
        {
            try
            {
                var result = await _superAdminSetupRepo
                    .AddFlightJourneyType(request, UserId);

                return StatusCode(
                    result.StatusCode,
                    new
                    {
                        status = result.StatusCode == 200,
                        statusCode = result.StatusCode,
                        message = result.Message,
                        success = result.StatusCode == 200
                    });
            }
            catch (Exception ex)
            {
                return StatusCode(
                    500,
                    new
                    {
                        status = false,
                        statusCode = 500,
                        message = ex.Message,
                        success = false
                    });
            }
        }
        [HttpPut("UpdateFlightJourneyType")]
        public async Task<IActionResult> UpdateFlightJourneyType([FromBody] FlightJourneyTypeUpdateRequest request)
        {
            try
            {
                var result = await _superAdminSetupRepo.UpdateFlightJourneyType(request, UserId);

                return StatusCode(
                    result.StatusCode,
                    new
                    {
                        status = result.StatusCode == 200,
                        statusCode = result.StatusCode,
                        message = result.Message,
                        success = result.StatusCode == 200
                    });
            }
            catch (Exception ex)
            {
                return StatusCode(
                    500,
                    new
                    {
                        status = false,
                        statusCode = 500,
                        message = ex.Message,
                        success = false
                    });
            }
        }

        [HttpPost("GetFlightJourneyTypes")]
        public async Task<IActionResult> GetFlightJourneyTypes([FromBody] FlightJourneyTypeGetRequest request)
        {
            try
            {

                var result = await _superAdminSetupRepo.GetFlightJourneyTypes(request, UserId);

                return StatusCode(
                    result.StatusCode,
                    new
                    {
                        status = result.StatusCode == 200,
                        statusCode = result.StatusCode,
                        message = result.Message,
                        data = result.Data,
                        success = result.StatusCode == 200
                    });
            }
            catch (Exception ex)
            {
                return StatusCode(
                    500,
                    new
                    {
                        status = false,
                        statusCode = 500,
                        message = ex.Message,
                        success = false
                    });
            }
        }
        #endregion

        #region Flight Routes

        [HttpPost("AddFlightRouteType")]
        public async Task<IActionResult> AddFlightRouteType([FromBody] FlightRouteTypeAddRequest request)
        {
            try
            {
                var result = await _superAdminSetupRepo.AddFlightRouteType(request, UserId);

                return StatusCode(
                    result.StatusCode,
                    new
                    {
                        status = result.StatusCode == 200,
                        statusCode = result.StatusCode,
                        message = result.Message,
                        success = result.StatusCode == 200
                    });
            }
            catch (Exception ex)
            {
                return StatusCode(
                    500,
                    new
                    {
                        status = false,
                        statusCode = 500,
                        message = ex.Message,
                        success = false
                    });
            }
        }






        [HttpPost("GetFlightRouteTypes")]
        public async Task<IActionResult> GetFlightRouteTypes([FromBody] FlightRouteTypeGetRequest request)
        {
            try
            {
                var result = await _superAdminSetupRepo.GetFlightRouteTypes(request, UserId);

                return StatusCode(
                    result.StatusCode,
                    new
                    {
                        status = result.StatusCode == 200,
                        statusCode = result.StatusCode,
                        message = result.Message,
                        data = result.Data,
                        success = result.StatusCode == 200
                    });
            }
            catch (Exception ex)
            {
                return StatusCode(
                    500,
                    new
                    {
                        status = false,
                        statusCode = 500,
                        message = ex.Message,
                        success = false
                    });
            }
        }






        [HttpPut("UpdateFlightRouteType")]
        public async Task<IActionResult> UpdateFlightRouteType([FromBody] FlightRouteTypeUpdateRequest request)
        {
            try
            {
                var result = await _superAdminSetupRepo.UpdateFlightRouteType(request, UserId);

                return StatusCode(
                    result.StatusCode,
                    new
                    {
                        status = result.StatusCode == 200,
                        statusCode = result.StatusCode,
                        message = result.Message,
                        success = result.StatusCode == 200
                    });
            }
            catch (Exception ex)
            {
                return StatusCode(
                    500,
                    new
                    {
                        status = false,
                        statusCode = 500,
                        message = ex.Message,
                        success = false
                    });
            }
        }
        #endregion
    }
}
