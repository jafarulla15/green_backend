using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using Newtonsoft.Json;
using ServiceHelper.Common;

namespace ServiceHelper.BLL
{
    public class HolidayNameBLL
    {
        private readonly IRepository<HolidayName> holidayNameRepository;
        private readonly IRepository<User> userRepository;

        public HolidayNameBLL(IRepository<HolidayName> holidayNameRepository, IRepository<User> userRepository)
        {
            this.holidayNameRepository = holidayNameRepository;
            this.userRepository = userRepository;
        }
        public async Task<ResponseMessage> CreateHolidayName(HolidayNameViewModel model,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<HolidayName>
                    (await holidayNameRepository.GetAsync(), model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                    model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID, accessToken);
                HolidayName holidayName = new HolidayName();
                holidayName.Id = codeAndId.Id + 1;
                holidayName.InstituteId = token.InstituteID;
                holidayName.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                holidayName.HolidayNameNo = codeAndId.No;
                holidayName.Name = model.Name;
                holidayName.Status = (byte)Status.Active;
                (holidayName, model.ActionName) = ServiceHelperHistoryDetector.DetectChangesOnRowAction<HolidayName>("Create", holidayName, token);
                HolidayName result = await holidayNameRepository.AddAsync(holidayName);
                if (result != null)
                {
                    response.ResponseObj = result;
                    response.Message = "Holiday Created Successfully";
                    response.StatusCode = (byte)StatusCode.Success;
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed To Create Holiday! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> UpdateHolidayName(HolidayNameViewModel model,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                HolidayName holidayName = await holidayNameRepository.GetAsync((long)model.Id);
                HolidayName oldHolidayName = ServiceHelperHistoryDetector.CloneObject<HolidayName>(holidayName);
                if (holidayName != null)
                {
                    bool isChanges = false;
                    holidayName.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                    holidayName.Name = model.Name;

                    holidayName = ServiceHelperHistoryDetector.ObjectChangeDetector<HolidayName>(oldHolidayName, holidayName, token, out isChanges);
                    if (isChanges)
                    {
                        HolidayName result = await holidayNameRepository.UpdateAsync(holidayName);
                        response.ResponseObj = result;
                        response.Message = "Holiday Updated Successfully";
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
                response.Message = "Failed To Update Holiday Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> DeleteHolidayName(RequestMessage request, ResponseMessage response,
            UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    HolidayName holidayName = await holidayNameRepository.GetAsync(id);
                    if (holidayName != null)
                    {
                        await holidayNameRepository.DeleteAsync(holidayName);
                        response.Message = "Holiday Deleted Successfully";
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = holidayName;
                    }
                    else
                    {
                        response.Message = "Not found any Holiday";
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
        public async Task<ResponseMessage> SearchHolidayName(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    HolidayName holidayName = await holidayNameRepository.GetAsync(id);
                    if (holidayName != null && DataController.IsReturnable(holidayName, token))
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = holidayName;
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
                else
                {
                    List<HolidayName> holidayNames = await DataController.GetDataList<HolidayName>(token);
                    if (holidayNames.Count > 0)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = holidayNames;
                    }
                    else
                    {
                        response.Message = "Not found any Holiday";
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

        public async Task<ResponseMessage> searchHolidayNameForTable(RequestMessage request, ResponseMessage response,
            UserAuthorization token)
        {
            try
            {
                (List<HolidayName> holidayNames, long count) = await TableDataProvider.GetTableData2<HolidayName>(request.Content, token);
                List<HolidayNameDetailsViewModel> holidayNameDetailsViewModels = new List<HolidayNameDetailsViewModel>();
                if (holidayNames.Count > 0)
                {
                    foreach (HolidayName holidayName in holidayNames)
                    {
                        HolidayNameDetailsViewModel holidayNameDetailsViewModel = new HolidayNameDetailsViewModel
                        {
                            Id = holidayName.Id,
                            HolidayNo = holidayName.HolidayNameNo,
                            Name = holidayName.Name,
                            InstituteId = holidayName.InstituteId,
                            CampusId = holidayName.CampusId,
                            Status = holidayName.Status,
                            StatusName = Formater.GetEnumValueDescription<Status>(holidayName.Status),
                            //IsDeletable = await DeletePreventer.CheckDeletableWithObjectAndPropertyName(holidayName)
                        };
                        holidayNameDetailsViewModels.Add(holidayNameDetailsViewModel);
                    }
                }
                response.ResponseObj = new
                {
                    data = holidayNameDetailsViewModels,
                    numberOfRow = count,
                    statusVal = TableDataProvider.GetAllStatusWithValue<Status, HolidayName>(request.Content, "Status", token)
                };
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
                    HolidayName holidayName = await holidayNameRepository.GetAsync(id);

                    if (holidayName != null && DataController.IsReturnable(holidayName, token))
                    {
                        HolidayNameDetailsViewModel holidayNameViewModel = new HolidayNameDetailsViewModel
                        {
                            HolidayNo = holidayName.HolidayNameNo,
                            Name = holidayName.Name,
                            ActionHistory = ServiceHelperHistoryDetector.GetHistory(holidayName.ActionHistory, userRepository),
                            StatusName = Formater.GetEnumValueDescription<Status>(holidayName.Status)
                        };
                        response.ResponseObj = holidayNameViewModel;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any Holiday";
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
    }
}
