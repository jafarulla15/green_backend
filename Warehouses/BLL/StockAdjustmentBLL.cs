using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using Warehouses.Common;
using Newtonsoft.Json;

namespace Warehouses.BLL
{
    public class StockAdjustmentBLL
    {
        private readonly IRepository<StockAdjustment> stockAdjustmentRepository;
        private readonly IRepository<StockAdjustmentType> adjustmentRepository;

        public StockAdjustmentBLL(IRepository<StockAdjustment> stockAdjustmentRepository,
            IRepository<StockAdjustmentType> adjustmentRepository)
        {
            this.stockAdjustmentRepository = stockAdjustmentRepository;
            this.adjustmentRepository = adjustmentRepository;
        }
        public async Task<ResponseMessage> CreateStockAdjustment(StockAdjustmentViewModel model, ResponseMessage response,
            UserAuthorization token, string accessToken)
        {
            try
            {
                CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<StockAdjustment>
                       (await stockAdjustmentRepository.GetAsync(), model.CampusId > 0 ? (long)model.CampusId :
                       token.CampusID, model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID, accessToken);
                StockAdjustment stockAdjustment = new StockAdjustment
                {
                    Id = codeAndId.Id + 1,
                    InstituteId = token.InstituteID,
                    CampusId = token.CampusID,
                    StockAdjustmentNo = codeAndId.No,
                    AdjustmentType = model.AdjustmentType,
                    AdjustmentDate = model.AdjustmentDate,
                    Note = model.Note,
                    Status = (byte)Status.InActive
                };
                (stockAdjustment, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<StockAdjustment>("Create", stockAdjustment, token);
                StockAdjustment result = await stockAdjustmentRepository.AddAsync(stockAdjustment);
                if (result != null)
                {
                    response.ResponseObj = assignDataToStockAdjustmentViewModel(result);
                }
            }
            catch (Exception e)
            {
            }
            return response;
        }
        public async Task<ResponseMessage> UpdateStockAdjustment(StockAdjustmentViewModel model,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                StockAdjustment stockAdjustment = await stockAdjustmentRepository.GetAsync((long)model.Id);
                StockAdjustment oldStockAdjustment = HistoryDetector.CloneObject<StockAdjustment>(stockAdjustment);
                if (stockAdjustment != null)
                {
                    bool isChanges = false;

                    stockAdjustment.AdjustmentType = model.AdjustmentType;
                    stockAdjustment.AdjustmentDate = model.AdjustmentDate;
                    stockAdjustment.Note = model.Note;
                    stockAdjustment.Status = (byte)Status.Active;

                    HistoryDetector.ObjectChangeDetector<StockAdjustment>(oldStockAdjustment, stockAdjustment, token, out isChanges);
                    if (isChanges)
                    {
                        StockAdjustment result = await stockAdjustmentRepository.UpdateAsync(stockAdjustment);
                        response.ResponseObj = result;
                        response.Message = "Stock Adjustment Updated Successfully";
                        response.StatusCode = (byte)StatusCode.Success;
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
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
                response.Message = "Failed To Update Stock Adjustment. Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> SearchStockAdjustment(RequestMessage request,
          ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = Convert.ToInt64(JsonConvert.DeserializeObject<string>(request.Content));
                if (id > 0)
                {
                    StockAdjustment stockAdjustment = await stockAdjustmentRepository.GetAsync(id);
                    if (stockAdjustment != null && DataController.IsReturnable(stockAdjustment, token))
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = stockAdjustment;
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
                else
                {
                    List<StockAdjustment> stockAdjustments = await DataController.GetDataList<StockAdjustment>(token);
                    if (stockAdjustments.Count > 0)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = stockAdjustments;
                    }
                    else
                    {
                        response.Message = "Not found any Stock Adjustment";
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
        public async Task<ResponseMessage> DeleteStockAdjustment(RequestMessage request, ResponseMessage response,
        UserAuthorization token)
        {
            try
            {
                long id = Convert.ToInt64(JsonConvert.DeserializeObject<string>(request.Content));
                if (id > 0)
                {
                    StockAdjustment stockAdjustment = await stockAdjustmentRepository.GetAsync(id);
                    if (stockAdjustment != null && DataController.IsReturnable(stockAdjustment, token))
                    {
                        StockAdjustment result = await stockAdjustmentRepository.DeleteAsync(stockAdjustment);
                        response.Message = "Stock Adjustment Deleted Successfully";
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = assignDataToStockAdjustmentViewModel(result);
                    }
                    else
                    {
                        response.Message = "Not found any Stock Adjustment";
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
        public async Task<ResponseMessage> SearchDetails(RequestMessage requestObject,
        ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(requestObject.Content);
                if (id > 0)
                {
                    StockAdjustment stockAdjustment = await stockAdjustmentRepository.GetAsync(id);
                    if (stockAdjustment != null)
                    {
                        StockAdjustmentDetailsViewModel stockAdjustmentDetailsViewModel = new StockAdjustmentDetailsViewModel()
                        {
                            Id = stockAdjustment.Id,
                            StockAdjustmentNo = stockAdjustment.StockAdjustmentNo,
                            AdjustmentTypeName = adjustmentRepository.Get(stockAdjustment.AdjustmentType).Name,
                            AdjustmentDateString = Formater.FormatDateddMMyyyy(stockAdjustment.AdjustmentDate),
                            Note = stockAdjustment.Note,
                            Status = stockAdjustment.Status,
                            ActionHistory = stockAdjustment.InstituteId > 0 ? await HistoryDetector.GetHistory(stockAdjustment.ActionHistory, accessToken) :
                                "System generated data",
                            StatusName = Formater.GetEnumValueDescription<Status>(stockAdjustment.Status)
                        };
                        response.ResponseObj = stockAdjustmentDetailsViewModel;
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any Stock Adjustment";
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
                (List<StockAdjustment> stockAdjustments, long count) = await TableDataProvider.GetTableData2<StockAdjustment>(request.Content, token);
                List<StockAdjustmentDetailsViewModel> stockAdjustmentDetailsViewModels = new List<StockAdjustmentDetailsViewModel>();
                foreach (StockAdjustment stockAdjustment in stockAdjustments)
                {
                    stockAdjustmentDetailsViewModels.Add(assignDataToStockAdjustmentViewModel(stockAdjustment));
                }
                response.ResponseObj = new
                {
                    data = stockAdjustmentDetailsViewModels,
                    numberOfRow = count,
                    statusVal = TableDataProvider.GetAllStatusWithValue<Status, StockAdjustment>(request.Content, "Status", token)
                };
                response.StatusCode = (byte)StatusCode.Success;
            }
            catch (Exception e)
            {

            }
            return response;
        }
        public StockAdjustmentDetailsViewModel assignDataToStockAdjustmentViewModel(StockAdjustment stockAdjustment)
        {
            StockAdjustmentDetailsViewModel stockAdjustmentDetailsViewModel = new StockAdjustmentDetailsViewModel
            {
                Id = stockAdjustment.Id,
                InstituteId = stockAdjustment.InstituteId,
                CampusId = stockAdjustment.CampusId,
                StockAdjustmentNo = stockAdjustment.StockAdjustmentNo,
                AdjustmentType = stockAdjustment.AdjustmentType,
                AdjustmentTypeName = adjustmentRepository.Get(stockAdjustment.AdjustmentType).Name,
                AdjustmentDateString = Formater.FormatDateddMMyyyy(stockAdjustment.AdjustmentDate),
                AdjustmentDate = stockAdjustment.AdjustmentDate,
                Note = stockAdjustment.Note,
                Status = stockAdjustment.Status,
                StatusName = Formater.GetEnumValueDescription<Status>(stockAdjustment.Status)
            };
            return stockAdjustmentDetailsViewModel;
        }
    }
}
