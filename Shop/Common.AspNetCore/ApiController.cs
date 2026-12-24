using AngleSharp.Dom;
using Common.Application;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Common.AspNetCore
{
    [Route("api/[controller]")]
    [ApiController]
    public class ApiController: ControllerBase
    {
        protected ApiResult CommandResult(OperationResult result)
        {
            return new ApiResult()
            {

                IsSuccess = result.Status == OperationResultStatus.Success,
                MetaData = new MetaData()
                {
                    Message = result.Message,
                    AppStatusCode = result.Status.MapStatusCode()
                }
            }; ;
        }


        protected ActionResult<ApiResult> CommandResultAction(OperationResult result)
        {
            var res = new ApiResult()
            {

                IsSuccess = result.Status == OperationResultStatus.Success,
                MetaData = new MetaData()
                {
                    Message = result.Message,
                    AppStatusCode = result.Status.MapStatusCode()
                }
            }; ;

            return new ObjectResult(res) 
            {
                StatusCode = (int)res.MetaData.AppStatusCode
            };
        }

        protected ActionResult<ApiResult> CommandFalairResult(OperationResult result)
        {
            var res = new ApiResult()
            {

                IsSuccess = result.Status == OperationResultStatus.Success,
                MetaData = new MetaData()
                {
                    Message = result.Message,
                    AppStatusCode = result.Status.MapStatusCode()
                }
            };

            return new ObjectResult(res);
        }

        protected ApiResult<TData> CommandResult<TData>(
                                            OperationResult<TData> result, 
                                            string locationUrl = null,
                        HttpStatusCode httpStatus = HttpStatusCode.OK)
        {
        
            var isSuccess = result.Status == OperationResultStatus.Success;
            if (isSuccess)
            {
                HttpContext.Response.StatusCode = (int)httpStatus;
                if (!string.IsNullOrWhiteSpace(locationUrl))
                {
                    HttpContext.Response.Headers.Add("location", locationUrl);
                }
            }
            return new ApiResult<TData>()
            {
                IsSuccess = isSuccess,
                Data = (isSuccess) ? result.Data : default,
                MetaData = new MetaData()
                {
                    Message = result.Message,
                    AppStatusCode = result.Status.MapStatusCode()
                }
            };
        }

        protected ApiResult<TData> QueryResult<TData>(TData result)
        {

            return new ApiResult<TData>()
            {
                IsSuccess = true,
                Data = result,
                MetaData = new MetaData()
                {
                    Message = "عملیات با موفقیت انجام شد",
                    AppStatusCode = AppStatusCode.Success
                }
            };
        }

        protected ActionResult<ApiResult<TData>> QueryResultAction<TData>(TData result)
        {

            var res  = new ApiResult<TData>()
            {
                IsSuccess = true,
                Data = result,
                MetaData = new MetaData()
                {
                    Message = "عملیات با موفقیت انجام شد",
                    AppStatusCode = AppStatusCode.Success
                }
            };

            return new ObjectResult(res)
            {
                StatusCode = (int)res.MetaData.AppStatusCode
            };
        }
    }

    public static class EnumHelper
    {
        public static AppStatusCode MapStatusCode(this OperationResultStatus result)
        {
            switch (result)
            {
                case OperationResultStatus.Success:
                    return AppStatusCode.Success;

                case OperationResultStatus.NotFound:
                    return AppStatusCode.NotFound;

                case OperationResultStatus.Error:
                    return AppStatusCode.LogicErrore;
            }
            return AppStatusCode.LogicErrore;
        }
    }
}
