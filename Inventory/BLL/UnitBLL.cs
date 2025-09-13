using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using Inventory.Common;
using Newtonsoft.Json;

namespace Inventory.BLL
{
    public class UnitBLL
    {
        private readonly IRepository<Unit> unitRepository;
        public UnitBLL(IRepository<Unit> unitRepository)
        {
            this.unitRepository = unitRepository;
        }
        public async Task<ResponseMessage> CreateUnit(UnitViewModel model, ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<Unit>
                       (await unitRepository.GetAsync(), model.CampusId > 0 ? (long)model.CampusId :
                       token.CampusID, model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID, accessToken);
                Unit unit = new Unit
                {
                    Id = codeAndId.Id + 1,
                    InstituteId = token.InstituteID,
                    CampusId = token.CampusID,
                    UnitNo = codeAndId.No,
                    Name = model.Name,
                    Description = model.Description,
                    UnitTypeId = model.UnitTypeId,
                    Status = (byte)Status.Active
                };
                (unit, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<Unit>("Create", unit, token);
                Unit result = await unitRepository.AddAsync(unit);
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
        public async Task<ResponseMessage> UpdateUnit(UnitViewModel model, ResponseMessage response, UserAuthorization token)
        {
            try
            {
                Unit unit = await unitRepository.GetAsync(model.Id);
                Unit oldUnit = HistoryDetector.CloneObject<Unit>(unit);
                if (unit != null)
                {
                    bool isChanges = false;

                    unit.Name = model.Name;
                    unit.UnitTypeId = model.UnitTypeId;
                    unit.Description = model.Description;

                    HistoryDetector.ObjectChangeDetector<Unit>(oldUnit, unit, token, out isChanges);
                    if (isChanges == true)
                    {
                        Unit result = await unitRepository.UpdateAsync(unit);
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
        public async Task<ResponseMessage> SearchUnit(RequestMessage request,
          ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    Unit unit = await unitRepository.GetAsync(id);
                    if (unit != null && DataController.IsReturnable(unit, token))
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = unit;
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
                else
                {
                    List<Unit> units = await DataController.GetDataList<Unit>(token);
                    if (units.Count > 0)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = units;
                    }
                    else
                    {
                        response.Message = "Not found any unit";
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
        public async Task<ResponseMessage> DeleteUnit(RequestMessage request, UserAuthorization token,
                    ResponseMessage response)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    Unit unit = await unitRepository.GetAsync(id);
                    if (unit != null && DataController.IsReturnable(unit, token))
                    {
                        Unit result = await unitRepository.DeleteAsync(unit);
                        if (result != null)
                        {
                            response.Message = "Unit deleted successfull.";
                            response.ResponseObj = assignDataToUnitViewModel(result);
                        }
                    }
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed to delete unit! Please try again...";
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
                    Unit unit = await unitRepository.GetAsync(id);
                    if (unit != null)
                    {
                        UnitDetailsViewModel unitDetailsViewModel = new UnitDetailsViewModel
                        {
                            Id = unit.Id,
                            Name = unit.Name,
                            UnitNo = unit.UnitNo,
                            UnitTypeId = unit.UnitTypeId,
                            Description = unit.Description,
                            Status = unit.Status,
                            StatusName = Formater.GetEnumValueDescription<Status>(unit.Status),
                            ActionHistory = unit.InstituteId > 0 ? await HistoryDetector.GetHistory(unit.ActionHistory, accessToken) :
                                "System generated data"
                        };
                        response.ResponseObj = unitDetailsViewModel;
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any unit";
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
                (List<Unit> units, long count) = await TableDataProvider.GetTableData2<Unit>(request.Content, token);
                List<UnitDetailsViewModel> unitDetailsViewModels = new List<UnitDetailsViewModel>();
                if (units.Count > 0)
                {
                    foreach (Unit unit in units)
                    {
                        unitDetailsViewModels.Add(assignDataToUnitViewModel(unit));
                    }
                }
                response.ResponseObj = new
                {
                    data = unitDetailsViewModels,
                    numberOfRow = units.Count,
                    statusVal = TableDataProvider.GetAllStatusWithValue<Status, Unit>(request.Content, "Status", token)
                };
                response.StatusCode = (byte)StatusCode.Success;
            }
            catch (Exception e)
            {

            }
            return response;
        }
        public UnitDetailsViewModel assignDataToUnitViewModel(Unit unit)
        {
            UnitDetailsViewModel unitDetailsViewModel = new UnitDetailsViewModel
            {
                Id = unit.Id,
                InstituteId = unit.InstituteId,
                CampusId = unit.CampusId,
                Name = unit.Name,
                UnitNo = unit.UnitNo,
                UnitTypeId = unit.UnitTypeId,
                Description = unit.Description,
                Actions = HistoryDetector.GetActionPerformer(unit.ActionHistory),
                Status = unit.Status,
                StatusName = Formater.GetEnumValueDescription<Status>(unit.Status)
            };
            return unitDetailsViewModel;
        }
        //public async Task<string> GetUnitName(Unit unit)
        //{
        //    string name = String.Empty;
        //    if (unit.ParentId > 0)
        //    {
        //        Unit subCat = await unitRepository.GetAsync(unit.ParentId);
        //        if (subCat.ParentId > 0)
        //        {
        //            Unit cat = await unitRepository.GetAsync(subCat.ParentId);
        //            if (cat.ParentId > 0)
        //            {
        //                Unit ct = await unitRepository.GetAsync(cat.ParentId);
        //                if (ct.ParentId > 0)
        //                {
        //                    Unit c = await unitRepository.GetAsync(cat.ParentId);
        //                    name += c.Name + " > ";
        //                }
        //                name += ct.Name + " > ";
        //            }
        //            name += cat.Name + " > ";
        //        }
        //        name += subCat.Name + " > ";
        //    }
        //    name += unit.Name;
        //    return name;
        //}
    }
}