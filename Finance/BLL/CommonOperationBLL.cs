using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using Finance.Common;
using Finance.DAL.Models;
using Finance.Models;
using Finance.Repository;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;

namespace Finance.BLL
{
    public class CommonOperationBLL
    {
        private readonly FinanceDbContext dbContext;
        private readonly IRepository<InitialValue> initialValueRepository;
        private readonly IRepository<InitialValueDetails> initialValueDetailsRepository;
        private readonly FinanceConnectionStrings options;
        public CommonOperationBLL(FinanceDbContext dbContext, IOptions<FinanceConnectionStrings> options,
            IRepository<InitialValue> initialValueRepository, IRepository<InitialValueDetails> initialValueDetailsRepository)
        {
            this.dbContext = dbContext;
            this.initialValueRepository = initialValueRepository;
            this.initialValueDetailsRepository = initialValueDetailsRepository;
            this.options = options.Value;
        }
        public async Task<ResponseMessage> ChangeStatus(RequestMessage request, ResponseMessage response, UserAuthorization token)
        {
            try
            {
                var dataSetting = new { ClassName = "", id = 0, status = 0, operationName = "" };
                dynamic dynamic = JsonConvert.DeserializeObject(request.Content, dataSetting.GetType());
                Type type = Type.GetType($"Common.EntityModels.{dynamic.ClassName}, CommonService");
                if (type != null && dynamic.id > 0)
                {
                    dynamic classObject = Activator.CreateInstance(type);
                    var dataSetting2 = new { ClassName = "", classObject.Id, classObject.Status };
                    dynamic dynamic2 = JsonConvert.DeserializeObject(request.Content, dataSetting2.GetType());
                    Type genericClass = typeof(Repository<>);
                    Type constructedClass = genericClass.MakeGenericType(type);
                    dynamic created = Activator.CreateInstance(constructedClass, dbContext);
                    var data = await created.GetAsync(dynamic2.Id);
                    if (data != null)
                    {
                        data.Status = Convert.ToByte(dynamic2.Status);
                        await created.UpdateAsync(data);
                        response.Message = "Data " + dynamic.operationName + " successfully";
                    }
                    else
                    {
                        response.Message = "Not found any data";
                        response.StatusCode = (byte)StatusCode.Failed;
                    }
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchStudentStatementData(ResponseMessage response, UserAuthorization token)
        {
            try
            {
                ReportingDataFromInitializationViewModel model = new ReportingDataFromInitializationViewModel();
                model.InitialValueList = await initialValueRepository.FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID
                    && (x.InitialValueType == (byte)InitialValueType.Fee || x.InitialValueType == (byte)InitialValueType.DiningBill) && x.Status == (byte)Status.Active);
                model.InitialValueDetailsList = await initialValueDetailsRepository.FilterListAsync(x => model.InitialValueList.Select(y => y.Id).Contains(x.InitialValueId));

                response.ResponseObj = model;
            }
            catch (Exception e)
            {
                response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
    }
}
