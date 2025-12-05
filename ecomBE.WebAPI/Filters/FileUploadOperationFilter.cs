using Microsoft.AspNetCore.Mvc;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;
using System.Reflection;

namespace ecomBE.WebAPI.Filters
{
    public class FileUploadOperationFilter : IOperationFilter
    {
        public void Apply(OpenApiOperation operation, OperationFilterContext context)
        {
            // Check if this action has file upload parameters
            var hasFileUpload = context.MethodInfo.GetParameters()
                .Any(p => p.ParameterType == typeof(IFormFile) && 
                         p.GetCustomAttribute<FromFormAttribute>() != null);

            if (!hasFileUpload)
                return;

            // Clear existing parameters
            operation.Parameters?.Clear();

            // Create multipart form data request body
            operation.RequestBody = new OpenApiRequestBody
            {
                Required = true,
                Content = new Dictionary<string, OpenApiMediaType>
                {
                    ["multipart/form-data"] = new OpenApiMediaType
                    {
                        Schema = new OpenApiSchema
                        {
                            Type = "object",
                            Properties = new Dictionary<string, OpenApiSchema>
                            {
                                ["productId"] = new OpenApiSchema
                                {
                                    Type = "string",
                                    Format = "uuid",
                                    Description = "Product ID"
                                },
                                ["image"] = new OpenApiSchema
                                {
                                    Type = "string",
                                    Format = "binary",
                                    Description = "Image file to upload"
                                },
                                ["sortOrder"] = new OpenApiSchema
                                {
                                    Type = "integer",
                                    Format = "int32",
                                    Default = new Microsoft.OpenApi.Any.OpenApiInteger(0),
                                    Description = "Sort order (optional)"
                                },
                                ["description"] = new OpenApiSchema
                                {
                                    Type = "string",
                                    Nullable = true,
                                    Description = "Image description (optional)"
                                }
                            },
                            Required = new HashSet<string> { "productId", "image" }
                        }
                    }
                }
            };
        }
    }
}