using Microsoft.AspNetCore.Mvc;

namespace Inventory_Stock_and_POS.Helpers;

public static class ApiResponse
{
    public static IActionResult Success(object data, string message = "Success")
    {
        return new OkObjectResult(new
        {
            Success = true,
            StatusCode = 200,
            Data = data,
            Message = message
        });
    }
}