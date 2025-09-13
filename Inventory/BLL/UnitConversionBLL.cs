using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using Inventory.Common;
using Newtonsoft.Json;

namespace Inventory.BLL
{
    public class UnitConversionBLL
    {
        private readonly IRepository<UnitConversion> unitConversionRepository;
        private readonly IRepository<Unit> unitRepository;
        public UnitConversionBLL(IRepository<UnitConversion> unitConversionRepository,
            IRepository<Unit> unitRepository)
        {
            this.unitConversionRepository = unitConversionRepository;
            this.unitRepository = unitRepository;
        }
        public async Task<ResponseMessage> AddUnitConversion(UnitConversionViewModel model, ResponseMessage response,
            UserAuthorization token, string accessToken)
        {
            try
            {
                CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<Unit>
                       (await unitRepository.GetAsync(), model.CampusId > 0 ? (long)model.CampusId :
                       token.CampusID, model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID, accessToken);
                UnitConversion unitConversion = new UnitConversion
                {
                    Id = codeAndId.Id + 1,
                    InstituteId = token.InstituteID,
                    CampusId = token.CampusID,
                    UnitConversionNo = codeAndId.No,
                    LeftUnitId = model.LeftUnitId,
                    LeftAmount = model.LeftAmount,
                    RightUnitId = model.RightUnitId,
                    RightAmount = model.RightAmount,
                    Status = (byte)Status.Active
                };
                HistoryDetector.DetectChangesOnRowAction<UnitConversion>("Create", unitConversion, token);
                UnitConversion result = await unitConversionRepository.AddAsync(unitConversion);
                model.Id = result.Id;
                if (result != null)
                {
                    response.ResponseObj = assignDataToUnitViewModel(result);
                }
            }
            catch (Exception e)
            {

            }
            return response;
        }
        public async Task<ResponseMessage> UpdateUnitConversion(UnitConversionViewModel model, ResponseMessage response,
            UserAuthorization token)
        {
            try
            {
                UnitConversion unitConversion = await unitConversionRepository.GetAsync(model.Id);
                UnitConversion oldUnitConversion = HistoryDetector.CloneObject<UnitConversion>(unitConversion);
                if (unitConversion != null)
                {
                    bool isChanges = false;

                    unitConversion.LeftUnitId = model.LeftUnitId;
                    unitConversion.LeftAmount = model.LeftAmount;
                    unitConversion.RightUnitId = model.RightUnitId;
                    unitConversion.RightAmount = model.RightAmount;

                    HistoryDetector.ObjectChangeDetector<UnitConversion>(oldUnitConversion, unitConversion, token, out isChanges);
                    if (isChanges == true)
                    {
                        UnitConversion result = await unitConversionRepository.UpdateAsync(unitConversion);
                        if (result != null)
                        {
                            response.ResponseObj = assignDataToUnitViewModel(result);
                        }
                    }
                }
            }
            catch (Exception e)
            {

            }
            return response;
        }
        public async Task<ResponseMessage> SearchUnitConversion(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    UnitConversion unitConversion = await unitConversionRepository.GetAsync(id);
                    if (unitConversion != null && DataController.IsReturnable(unitConversion, token))
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = unitConversion;
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
                else
                {
                    List<UnitConversion> unitConversions = await DataController.GetDataList<UnitConversion>(token);
                    if (unitConversions.Count > 0)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = unitConversions;
                    }
                    else
                    {
                        response.Message = "Not found any unit conversion";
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
        public async Task<ResponseMessage> DeleteUnitConversion(RequestMessage request, UserAuthorization token,
                   ResponseMessage response)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                UnitConversion unitConversion = await unitConversionRepository.GetAsync(id);
                if (unitConversion != null && DataController.IsReturnable(unitConversion, token))
                {
                    UnitConversion result = await unitConversionRepository.DeleteAsync(unitConversion);
                    if (result != null)
                    {
                        response.Message = "Unit Conversion deleted successfull.";
                        response.ResponseObj = assignDataToUnitViewModel(result);
                    }
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed to delete unit conversion! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> GetTableData(RequestMessage request, ResponseMessage response, UserAuthorization token)
        {
            try
            {
                (List<UnitConversion> unitConversions, long count) = await TableDataProvider.GetTableData2<UnitConversion>(request.Content, token);
                List<UnitConversionDetailsViewModel> unitConversionDetailsViewModels = new List<UnitConversionDetailsViewModel>();
                foreach (UnitConversion unitConversion in unitConversions)
                {
                    unitConversionDetailsViewModels.Add(assignDataToUnitViewModel(unitConversion));
                }
                response.ResponseObj = new
                {
                    data = unitConversionDetailsViewModels,
                    numberOfRow = count,
                    leftUnitOptions = TableDataProvider.GetReferenceTableValueAndId<Unit, UnitConversion>(
                            request.Content, "LeftUnitId", "Name", token),
                    rightUnitOptions = TableDataProvider.GetReferenceTableValueAndId<Unit, UnitConversion>(
                            request.Content, "RightUnitId", "Name", token),
                    statusVal = TableDataProvider.GetAllStatusWithValue<Status, UnitConversion>(request.Content, "Status", token)
                };
                response.StatusCode = (byte)StatusCode.Success;
            }
            catch (Exception e)
            {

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
                    UnitConversion unitConversion = await unitConversionRepository.GetAsync(id);
                    if (unitConversion != null)
                    {
                        UnitConversionDetailsViewModel unitConversionDetailsViewModel = new UnitConversionDetailsViewModel
                        {
                            Id = unitConversion.Id,
                            UnitConversionNo = unitConversion.UnitConversionNo,
                            LeftUnitId = unitConversion.LeftUnitId,
                            LeftAmount = unitConversion.LeftAmount,
                            RightUnitId = unitConversion.RightUnitId,
                            RightAmount = unitConversion.RightAmount,
                            LeftSide = unitConversion.LeftAmount + " " + unitRepository.Get(unitConversion.LeftUnitId).Name,
                            RightSide = unitConversion.RightAmount + " " + unitRepository.Get(unitConversion.RightUnitId).Name,
                            Status = unitConversion.Status,
                            StatusName = Formater.GetEnumValueDescription<Status>(unitConversion.Status),
                            ActionHistory = await HistoryDetector.GetHistory(unitConversion.ActionHistory, accessToken)
                        };
                        response.ResponseObj = unitConversionDetailsViewModel;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any Unit Conversion";
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public UnitConversionDetailsViewModel assignDataToUnitViewModel(UnitConversion unitConversion)
        {
            UnitConversionDetailsViewModel unitConversionDetailsViewModel = new UnitConversionDetailsViewModel
            {
                Id = unitConversion.Id,
                UnitConversionNo = unitConversion.UnitConversionNo,
                LeftUnitId = unitConversion.LeftUnitId,
                LeftAmount = unitConversion.LeftAmount,
                RightUnitId = unitConversion.RightUnitId,
                RightAmount = unitConversion.RightAmount,
                LeftSide = unitConversion.LeftAmount + " " + unitRepository.Get(unitConversion.LeftUnitId).Name,
                RightSide = unitConversion.RightAmount + " " + unitRepository.Get(unitConversion.RightUnitId).Name,
                Status = unitConversion.Status,
                StatusName = Formater.GetEnumValueDescription<Status>(unitConversion.Status),
            };
            return unitConversionDetailsViewModel;
        }
    }
}
