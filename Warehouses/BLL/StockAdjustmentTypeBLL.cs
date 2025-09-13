using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using Warehouses.Common;
using Newtonsoft.Json;

namespace Warehouses.BLL
{
    public class StockAdjustmentTypeBLL
    {
        private readonly IRepository<StockAdjustmentType> stockAdjustmentTypeRepository;
        AuditLog auditLog = new AuditLog();
        public StockAdjustmentTypeBLL(IRepository<StockAdjustmentType> stockAdjustmentTypeRepository)
        {
            this.stockAdjustmentTypeRepository = stockAdjustmentTypeRepository;
        }
        public async Task<ResponseMessage> CreateAdjustmentType(StockAdjustmentTypeViewModel model, ResponseMessage response,
            UserAuthorization token, string accessToken)
        {
            try
            {
                CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<StockAdjustmentType>
                          (await stockAdjustmentTypeRepository.GetAsync(), model.CampusId > 0 ? (long)model.CampusId :
                          token.CampusID, model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID, accessToken);
                StockAdjustmentType stockAdjustmentType = new StockAdjustmentType
                {
                    Id = codeAndId.Id + 1,
                    InstituteId = token.InstituteID,
                    CampusId = token.CampusID,
                    StockAdjustmentTypeNo = codeAndId.No,
                    Name = model.Name,
                    Description = model.Description,
                    Status = (byte)Status.Active
                };
                (stockAdjustmentType, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<StockAdjustmentType>("Create", stockAdjustmentType, token);
                StockAdjustmentType result = await stockAdjustmentTypeRepository.AddAsync(stockAdjustmentType);
                model.Id = result.Id;
                if (result != null)
                {
                    response.ResponseObj = assignDataToDeductionTypeViewModel(result);
                    response.Message = "Stock Adjustment Type Created Successfully";
                    response.StatusCode = (byte)StatusCode.Success;
                }
            }
            catch (Exception e)
            {

            }
            return response;
        }
        public async Task<ResponseMessage> UpdateAdjustmentType(StockAdjustmentTypeViewModel model, ResponseMessage response, UserAuthorization token)
        {
            try
            {
                StockAdjustmentType stockAdjustmentType = await stockAdjustmentTypeRepository.GetAsync(model.Id);
                StockAdjustmentType oldStockAdjustmentType = HistoryDetector.CloneObject<StockAdjustmentType>(stockAdjustmentType);
                if (stockAdjustmentType != null)
                {
                    bool isChages = false;

                    stockAdjustmentType.Name = model.Name;
                    stockAdjustmentType.Description = model.Description;

                    HistoryDetector.ObjectChangeDetector<StockAdjustmentType>(oldStockAdjustmentType, stockAdjustmentType, token, out isChages);
                    if (isChages == true)
                    {
                        StockAdjustmentType result = await stockAdjustmentTypeRepository.UpdateAsync(stockAdjustmentType);
                        if (result != null)
                        {
                            response.ResponseObj = assignDataToDeductionTypeViewModel(result);
                            response.Message = "Stock Adjustment Type Created Successfully";
                            response.StatusCode = (byte)StatusCode.Success;
                        }
                    }
                }
                else
                {
                    response.Message = "Not found any data";
                    response.StatusCode = (byte)StatusCode.NotFound;
                }
            }
            catch (Exception e)
            {

            }
            return response;
        }
        public async Task<ResponseMessage> DeleteStockAdjustmentType(RequestMessage request, ResponseMessage response,
           UserAuthorization token)
        {
            try
            {
                long id = Convert.ToInt64(JsonConvert.DeserializeObject<string>(request.Content));
                if (id > 0)
                {
                    StockAdjustmentType stockAdjustmentType = await stockAdjustmentTypeRepository.GetAsync(id);
                    if (stockAdjustmentType != null && DataController.IsReturnable(stockAdjustmentType, token))
                    {
                        if (await DeletePreventer.CheckDeletableWithObjectAndPropertyName<StockAdjustmentType>
                            (stockAdjustmentType, "CategoryId"))
                        {
                            await stockAdjustmentTypeRepository.DeleteAsync(stockAdjustmentType);
                            auditLog.Action = "Stock Adjustment Type:Delete record with id " + stockAdjustmentType.Id;
                            auditLog.Result = "Success";
                            response.Message = "Stock Adjustment Type Deleted Successfully";
                            response.StatusCode = (byte)StatusCode.Success;
                            response.ResponseObj = stockAdjustmentType;
                        }
                        else
                        {
                            response.Message = "You can't delete this record. This record is referenced to another table.";
                            auditLog.Result = "Failed";
                            response.StatusCode = (byte)StatusCode.Failed;
                        }
                    }
                    else
                    {
                        response.Message = "Not found any  Stock Adjustment Type";
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response, auditLog);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchAdjustmentType(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = Convert.ToInt64(JsonConvert.DeserializeObject<string>(request.Content));
                if (id > 0)
                {
                    StockAdjustmentType stockAdjustmentType = await stockAdjustmentTypeRepository.GetAsync(id);
                    if (stockAdjustmentType != null && DataController.IsReturnable(stockAdjustmentType, token))
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = stockAdjustmentType;
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
                else
                {
                    List<StockAdjustmentType> stockAdjustmentTypes = await DataController.GetDataList<StockAdjustmentType>(token);
                    if (stockAdjustmentTypes.Count > 0)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = stockAdjustmentTypes;
                    }
                    else
                    {
                        response.Message = "Not found any Stock Adjustment Type";
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> GetTableData(RequestMessage request, ResponseMessage response, UserAuthorization token)
        {
            try
            {
                (List<StockAdjustmentType> stockAdjustmentTypes, long count) = await TableDataProvider.GetTableData2<StockAdjustmentType>(request.Content, token);
                List<StockAdjustmentTypeDetailsViewModel> deductionTypeDetailsViewModels = new List<StockAdjustmentTypeDetailsViewModel>();
                foreach (StockAdjustmentType stockAdjustmentType in stockAdjustmentTypes)
                {
                    deductionTypeDetailsViewModels.Add(assignDataToDeductionTypeViewModel(stockAdjustmentType));
                }
                response.ResponseObj = new
                {
                    data = deductionTypeDetailsViewModels,
                    numberOfRow = count,
                    statusVal = TableDataProvider.GetAllStatusWithValue<Status, StockAdjustmentType>(request.Content, "Status", token)
                };
                response.StatusCode = (byte)StatusCode.Success;
            }
            catch (Exception e)
            {

            }
            return response;
        }
        public async Task<ResponseMessage> SearchDetails(RequestMessage request, ResponseMessage response, string accessToken)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    StockAdjustmentType stockAdjustmentType = await stockAdjustmentTypeRepository.GetAsync(id);
                    if (stockAdjustmentType != null)
                    {
                        StockAdjustmentTypeDetailsViewModel deductionTypeDetailsViewModel = new StockAdjustmentTypeDetailsViewModel
                        {
                            Id = stockAdjustmentType.Id,
                            InstituteId = stockAdjustmentType.InstituteId,
                            CampusId = stockAdjustmentType.CampusId,
                            StockAdjustmentTypeNo = stockAdjustmentType.StockAdjustmentTypeNo,
                            Name = stockAdjustmentType.Name,
                            Description = stockAdjustmentType.Description,
                            Status = stockAdjustmentType.Status,
                            StatusName = Formater.GetEnumValueDescription<Status>(stockAdjustmentType.Status),
                            ActionHistory = await HistoryDetector.GetHistory(stockAdjustmentType.ActionHistory, accessToken),
                        };
                        response.ResponseObj = deductionTypeDetailsViewModel;
                    }
                }
            }
            catch (Exception e)
            {

            }
            return response;
        }
        public StockAdjustmentTypeDetailsViewModel assignDataToDeductionTypeViewModel(StockAdjustmentType stockAdjustmentType)
        {
            StockAdjustmentTypeDetailsViewModel deductionTypeDetailsViewModel = new StockAdjustmentTypeDetailsViewModel
            {
                Id = stockAdjustmentType.Id,
                InstituteId = stockAdjustmentType.InstituteId,
                CampusId = stockAdjustmentType.CampusId,
                StockAdjustmentTypeNo = stockAdjustmentType.StockAdjustmentTypeNo,
                Name = stockAdjustmentType.Name,
                Description = stockAdjustmentType.Description,
                Status = stockAdjustmentType.Status,
                StatusName = Formater.GetEnumValueDescription<Status>(stockAdjustmentType.Status)
            };
            return deductionTypeDetailsViewModel;
        }
    }
}
