using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using Education.Common;
using Newtonsoft.Json;

namespace Education.BLL
{
    public class ShiftSectionBLL
    {
        private readonly IRepository<ShiftSection> shiftSectionRepository;
        public ShiftSectionBLL(IRepository<ShiftSection> shiftSectionRepository)
        {
            this.shiftSectionRepository = shiftSectionRepository;
        }
        public async Task<ResponseMessage> CreateShiftSection(ShiftSectionViewModel model,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<ShiftSection>
                    (await shiftSectionRepository.GetAsync(), model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                    model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID, accessToken);
                ShiftSection shiftSection = new ShiftSection();
                shiftSection.Id = codeAndId.Id + 1;
                shiftSection.InstituteId = token.InstituteID;
                shiftSection.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                shiftSection.ShiftSectionNo = codeAndId.No;
                shiftSection.ShiftSectionKey = model.ShiftSectionKey;
                shiftSection.ShiftSectionName = model.ShiftSectionName;
                shiftSection.StartTime = model.StartTime;
                shiftSection.EndTime = model.EndTime;
                shiftSection.ValidFrom = model.ValidFrom;
                shiftSection.ValidTo = model.ValidTo;
                shiftSection.Status = (byte)Status.Active;
                (shiftSection, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<ShiftSection>("Create", shiftSection, token);
                ShiftSection result = await shiftSectionRepository.AddAsync(shiftSection);

                if (result != null)
                {
                    response.ResponseObj = result;
                    response.Message = "Shift/Section Created Successfully";
                    response.StatusCode = (byte)StatusCode.Success;
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed To Create Shift/Section! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> UpdateShiftSection(ShiftSectionViewModel model,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                ShiftSection shiftSection = await shiftSectionRepository.GetAsync((long)model.Id);
                ShiftSection oldShiftSection = HistoryDetector.CloneObject<ShiftSection>(shiftSection);
                if (shiftSection != null)
                {
                    if (model.IsRowAction)
                    {
                        shiftSection.Status = (byte)model.Status;
                    }
                    else
                    {
                        shiftSection.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                        shiftSection.ShiftSectionKey = model.ShiftSectionKey;
                        shiftSection.ShiftSectionName = model.ShiftSectionName;
                        shiftSection.StartTime = model.StartTime;
                        shiftSection.EndTime = model.EndTime;
                        shiftSection.ValidFrom = model.ValidFrom;
                        shiftSection.ValidTo = model.ValidTo;
                    }
                    shiftSection = HistoryDetector.ObjectChangeDetector<ShiftSection>
                        (oldShiftSection, shiftSection, token, out bool isChanges);
                    if (isChanges)
                    {
                        ShiftSection result = await shiftSectionRepository.UpdateAsync(shiftSection);
                        if (result != null)
                        {
                            if (result.Status == (byte)Status.Active && model.IsRowAction)
                            {
                                response.Message = "Shift/Section Activated Successfully.";
                                response.StatusCode = (byte)StatusCode.Success;
                            }
                            else if (result.Status == (byte)Status.InActive && model.IsRowAction)
                            {
                                response.Message = "Shift/Section Deactivated Successfully.";
                                response.StatusCode = (byte)StatusCode.Success;
                            }
                            else
                            {
                                response.Message = "Shift/Section Update Successfully.";
                                response.StatusCode = (byte)StatusCode.Success;
                            }
                        }
                    }
                    else
                    {
                        response.Message = "Shift/Section Update Failed.";
                        response.StatusCode = (byte)StatusCode.Failed;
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
                response.Message = "Failed To Update Shift/Section! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> DeleteShiftSection(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    ShiftSection shiftSection = await shiftSectionRepository.GetAsync(id);
                    if (shiftSection != null && DataController.IsReturnable(shiftSection, token))
                    {
                        if (await DeletePreventer.CheckDeletableWithObjectAndPropertyName<ShiftSection>(shiftSection, "ShiftId", "ShiftSectionId"))
                        {
                            await shiftSectionRepository.DeleteAsync(shiftSection);
                            response.Message = "Shift/Section Deleted Successfully";
                            response.StatusCode = (byte)StatusCode.Success;
                            response.ResponseObj = shiftSection;
                        }
                        else
                        {
                            response.Message = "You can't delete this record. This record is referenced to another table.";
                            response.StatusCode = (byte)StatusCode.Failed;
                        }
                    }
                    else
                    {
                        response.Message = "Not found any Shift/Section";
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
        public async Task<ResponseMessage> SearchShiftSection(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    ShiftSection shiftSection = await shiftSectionRepository.GetAsync(id);
                    if (shiftSection != null && DataController.IsReturnable(shiftSection, token))
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = shiftSection;
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
                else
                {
                    List<ShiftSection> shiftSections = await DataController.GetDataList<ShiftSection>(token);
                    if (shiftSections.Count > 0)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = shiftSections;
                    }
                    else
                    {
                        response.Message = "Not found any shift section";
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

        public ShiftSectionViewModel AsignDataToShftSectionViewModel(ShiftSection shiftSection)
        {
            ShiftSectionViewModel shiftSectionViewModel = new ShiftSectionViewModel
            {
                Id = shiftSection.Id,
                ShiftSectionNo = shiftSection.ShiftSectionNo,
                ShiftSectionKey = shiftSection.ShiftSectionKey,
                ShiftSectionName = shiftSection.ShiftSectionName,
                StartTime = shiftSection.StartTime,
                EndTime = shiftSection.EndTime,
                ValidFrom = shiftSection.ValidFrom,
                ValidTo = shiftSection.ValidTo,
                ActionHistory = shiftSection.ActionHistory,
                Status = shiftSection.Status
            };
            return shiftSectionViewModel;
        }
        public async Task<ResponseMessage> ShiftSectionDetails(RequestMessage request,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0 && token.UserRoles.Count > 0)
                {
                    ShiftSection shiftSection = await shiftSectionRepository.GetAsync(id);
                    if (shiftSection != null)
                    {
                        ShiftSectionDetailsViewModel shiftSectionDetailsViewModel = new ShiftSectionDetailsViewModel
                        {
                            Id = shiftSection.Id,
                            ShiftSectionNo = shiftSection.ShiftSectionNo,
                            ShiftSectionName = shiftSection.ShiftSectionName,
                            ShiftSectionKey = shiftSection.ShiftSectionKey,
                            StartTimeString = Formater.FormatTime12Hour(shiftSection.StartTime),
                            EndTimeString = Formater.FormatTime12Hour(shiftSection.EndTime),
                            Validity = Formater.FormatDateddMMyyyy(shiftSection.ValidFrom) + " - " + (shiftSection.ValidTo != null ?
                                Formater.FormatDateddMMyyyy(shiftSection.ValidTo) : "continuing"),
                            ActionHistory = await HistoryDetector.GetHistory(shiftSection.ActionHistory, accessToken),
                            StatusName = Formater.GetEnumValueDescription<Status>(shiftSection.Status)
                        };
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = shiftSectionDetailsViewModel;
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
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
        public async Task<ResponseMessage> searchShiftSectionForTable(RequestMessage request, ResponseMessage response, UserAuthorization token)
        {
            try
            {
                List<ShiftSectionDetailsViewModel> shiftSectionDetailsViewModels = new List<ShiftSectionDetailsViewModel>();
                (List<ShiftSection> shiftSections, long count) = await TableDataProvider.GetTableData2<ShiftSection>(request.Content, token);
                if (shiftSections.Count > 0)
                {
                    foreach (ShiftSection shiftSection in shiftSections)
                    {
                        ShiftSectionDetailsViewModel shiftSectionDetailsViewModel = new ShiftSectionDetailsViewModel
                        {
                            Id = shiftSection.Id,
                            ShiftSectionNo = shiftSection.ShiftSectionNo,
                            ShiftSectionName = shiftSection.ShiftSectionName,
                            ShiftSectionKey = shiftSection.ShiftSectionKey,
                            StartTimeString = Formater.FormatTime12Hour(shiftSection.StartTime),
                            EndTimeString = Formater.FormatTime12Hour(shiftSection.EndTime),
                            ValidFrom = shiftSection.ValidFrom,
                            ValidTo = shiftSection.ValidTo,
                            Validity = Formater.FormatDateddMMyyyy(shiftSection.ValidFrom) + " - " + (shiftSection.ValidTo != null ?
                                Formater.FormatDateddMMyyyy(shiftSection.ValidTo) : "continuing"),
                            InstituteId = shiftSection.InstituteId,
                            CampusId = shiftSection.CampusId,
                            Status = shiftSection.Status,
                            StatusName = Formater.GetEnumValueDescription<Status>(shiftSection.Status),
                            IsDeletable = await DeletePreventer.CheckDeletableWithObjectAndPropertyName(shiftSection, "ShiftId", "ShiftSectionId")
                        };
                        shiftSectionDetailsViewModels.Add(shiftSectionDetailsViewModel);
                    }
                }
                response.ResponseObj = new
                {
                    data = shiftSectionDetailsViewModels,
                    numberOfRow = count,
                    enumVal = TableDataProvider.GetAllStatusWithValue<Status, ShiftSection>(request.Content, "Status", token)
                };
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
    }
}
