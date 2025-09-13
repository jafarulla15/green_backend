using BalanceTransfer.Common;
using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using CommonService.Functions;
using Newtonsoft.Json;

namespace BalanceTransfer.BLL
{
    public class ExternalPersonBLL
    {
        private readonly IRepository<ExternalPerson> externalPersonRepository;
        private readonly IRepository<ExternalTransfer> externalTransferRepository;
        AuditLog auditLog = new AuditLog();

        public ExternalPersonBLL(IRepository<ExternalPerson> externalPersonRepository,
            IRepository<ExternalTransfer> externalTransferRepository)
        {
            this.externalPersonRepository = externalPersonRepository;
            this.externalTransferRepository = externalTransferRepository;
        }
        public async Task<ResponseMessage> CreateExternalPerson(ExternalPersonViewModel model, ResponseMessage response,
            UserAuthorization token, HttpRequest httpRequest, string accessToken)
        {
            try
            {
                CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<ExternalPerson>
                    (await externalPersonRepository.GetAsync(), model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                    model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID, accessToken);
                ExternalPerson externalPerson = new ExternalPerson();
                externalPerson.Id = codeAndId.Id + 1;
                externalPerson.InstituteId = token.InstituteID;
                externalPerson.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                externalPerson.ExternalPersonNo = codeAndId.No;
                externalPerson.ExternalPersonName = model.ExternalPersonName;
                externalPerson.FathersName = model.FathersName;
                externalPerson.MobileNo = model.MobileNo;
                externalPerson.EmailNo = model.EmailNo;
                externalPerson.RelationshipId = model.RelationshipId;
                externalPerson.Address = model.Address;

                externalPerson.Status = (byte)Status.Active;
                (externalPerson, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<ExternalPerson>("Create", externalPerson, token);
                ExternalPerson result = await externalPersonRepository.AddAsync(externalPerson);

                if (result != null)
                {
                    response.ResponseObj = result;
                    auditLog.Action = "External Person:Create record with id " + result.Id;
                    auditLog.Result = "Success";
                    response.Message = "External Person Created Successfully With ID: " + result.ExternalPersonNo;
                    response.StatusCode = (byte)StatusCode.Success;
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response, auditLog);
                response.Message = "Failed To Create External Person! Please try again...";
            }
            //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            return response;
        }
        public async Task<ResponseMessage> UpdateExternalPerson(ExternalPersonViewModel model, ResponseMessage response,
            UserAuthorization token, HttpRequest httpRequest)
        {
            try
            {
                ExternalPerson externalPerson = await externalPersonRepository.GetAsync((long)model.ExternalPersonId);
                ExternalPerson oldExternalPerson = HistoryDetector.CloneObject<ExternalPerson>(externalPerson);
                if (externalPerson != null)
                {
                    bool isChanges = false;
                    externalPerson.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                    externalPerson.ExternalPersonName = model.ExternalPersonName;
                    externalPerson.FathersName = model.FathersName;
                    externalPerson.EmailNo = model.EmailNo;
                    externalPerson.RelationshipId = model.RelationshipId;
                    externalPerson.MobileNo = model.MobileNo;
                    externalPerson.Address = model.Address;
                    externalPerson.Status = (byte)model.Status;

                    HistoryDetector.ObjectChangeDetector<ExternalPerson>(oldExternalPerson, externalPerson, token, out isChanges, auditLog);
                    if (isChanges)
                    {
                        ExternalPerson result = await externalPersonRepository.UpdateAsync(externalPerson);
                        if (result != null)
                        {
                            if (result.Status == (byte)Status.Active && model.OnAction)
                            {
                                response.ResponseObj = result;
                                response.Message = "External Person Activated Successfully With ID: " + result.ExternalPersonNo;
                                response.StatusCode = (byte)StatusCode.Success;
                            }
                            else if (result.Status == (byte)Status.InActive && model.OnAction)
                            {
                                response.ResponseObj = result;
                                response.Message = "External Person Diactivated Successfully With ID: " + result.ExternalPersonNo;
                                response.StatusCode = (byte)StatusCode.Success;
                            }
                            else
                            {
                                response.ResponseObj = result;
                                response.Message = "External Person Updated Successfully With ID: " + result.ExternalPersonNo;
                                response.StatusCode = (byte)StatusCode.Success;
                            }
                        }
                        auditLog.Result = "Success";
                    }
                    else
                    {
                        response.Message = "External Person Update failed";
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any External Person With ID: " + model.ExternalPersonNo;
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response, auditLog);
                response.Message = "Failed To Update External Person! Please try again...";
            }
            //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            return response;
        }
        public async Task<ResponseMessage> SearchExternalPerson(RequestMessage request, ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = Convert.ToInt64(JsonConvert.DeserializeObject<string>(request.Content));
                if (id > 0)
                {
                    ExternalPerson externalPerson = await externalPersonRepository.GetAsync(id);
                    if (externalPerson != null)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = externalPerson;
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
                else
                {
                    IEnumerable<ExternalPerson> externalPersons = await externalPersonRepository.GetAsync();
                    if (externalPersons != null)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = externalPersons;
                    }
                    else
                    {
                        response.Message = "Not found any External Person";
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
        public async Task<ResponseMessage> DeleteExternalPerson(RequestMessage request, ResponseMessage response,
            UserAuthorization token, HttpRequest httpRequest)
        {
            try
            {
                long id = Convert.ToInt64(JsonConvert.DeserializeObject<string>(request.Content));
                if (id > 0)
                {
                    ExternalPerson externalPerson = await externalPersonRepository.GetAsync(id);
                    if (externalPerson != null)
                    {
                        if (await DeletePreventer.CheckDeletableWithObjectAndPropertyName<ExternalPerson>(externalPerson))
                        {
                            await externalPersonRepository.DeleteAsync(externalPerson);
                            response.Message = "External Person Deleted Succesfully with id: " + externalPerson.ExternalPersonNo;
                            auditLog.Action = "External Person:Delete record with id " + externalPerson.Id;
                            auditLog.Result = "Success";
                            response.StatusCode = (byte)StatusCode.Success;
                            response.ResponseObj = externalPerson;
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
                        response.Message = "Not found any External Person";
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response, auditLog);
            }
            //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            return response;
        }
        public async Task<ResponseMessage> searchExternalPersonForTable(RequestMessage request,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                (List<ExternalPerson> externalPersons, long count) = await TableDataProvider.GetTableData2<ExternalPerson>(request.Content, token);
                List<ExternalPersonDetailsViewModel> externalPersonDetailsViewModels = new List<ExternalPersonDetailsViewModel>();

                if (externalPersons.Count > 0)
                {
                    List<InitialValue> initialValues = await ApiHelper.ApiPostAsync<List<InitialValue>>("0", "InitialValue/search", accessToken);
                    string content = ((byte)CommonData.lstRelationShips).ToString();
                    CommonDataListViewModel commonDataLists = await ApiHelper.ApiPostAsync<CommonDataListViewModel>(content, "CommonDataList/getCommonDataList", accessToken);
                    List<InitialValueDetails> iniDetails = await ApiHelper.ApiPostAsync<List<InitialValueDetails>>("0", "InitialValue/initialDetails", accessToken);
                    foreach (ExternalPerson externalPerson in externalPersons)
                    {
                        List<ExternalTransfer> externalTransfers = await externalTransferRepository.FilterListAsync(x =>
                            x.ExternalPersonId == externalPerson.Id && x.ExternalTypeId == (byte)ExternalType.ExternalPerson
                            && x.Status == (byte)TransferStatus.Approved);

                        initialValues = initialValues.FindAll(x => x.InitialValueType == (byte)InitialValueType.ExternalTransfer
                            && x.Status == (byte)Status.Active);
                        //List<InitialValue> initialValues = await initialValueRepository.FilterListAsync(x =>
                        //    x.InitialValueType == (byte)InitialValueType.ExternalTransfer && x.Status == (byte)Status.Active);
                        List<InitialValueDetails> initialValueDetails = new List<InitialValueDetails>();

                        foreach (var data in initialValues)
                        {
                            initialValueDetails.AddRange(iniDetails.FindAll(x =>
                                x.PersonId == externalPerson.Id && x.InitialValueId == data.Id && x.PersonType == "A"));
                            //initialValueDetails.AddRange(await initialValueDetailsRepository.FilterListAsync(x =>
                            //    x.PersonId == externalPerson.Id && x.InitialValueId == data.Id && x.PersonType == "A"));
                        }
                        ExternalPersonDetailsViewModel externalPersonDetailsViewModel = new ExternalPersonDetailsViewModel
                        {
                            Id = externalPerson.Id,
                            ExternalPersonId = externalPerson.Id,
                            ExternalPersonNo = externalPerson.ExternalPersonNo,
                            Address = externalPerson.Address,
                            CampusId = externalPerson.CampusId,
                            EmailNo = externalPerson.EmailNo,
                            ExternalPersonName = externalPerson.ExternalPersonName,
                            FathersName = externalPerson.FathersName,
                            InstituteId = externalPerson.InstituteId,
                            MobileNo = externalPerson.MobileNo,
                            RelationshipName = commonDataLists.lstRelationShips.Find(x => x.Id == externalPerson.RelationshipId).RelationShipName,
                            Status = externalPerson.Status,
                            StatusName = Formater.GetEnumValueDescription<Status>(externalPerson.Status),
                            //IsDeletable = await DeletePreventer.CheckDeletableWithObjectAndPropertyName(externalPerson),
                            Balance = externalTransfers.Sum(x => x.Received) + initialValueDetails.Sum(x => x.PaidAmount)
                                - (externalTransfers.Sum(x => x.Paid) + initialValueDetails.Sum(x => x.RecieveAmount))
                        };
                        externalPersonDetailsViewModels.Add(externalPersonDetailsViewModel);
                    }
                }
                response.ResponseObj = new
                {
                    data = externalPersonDetailsViewModels,
                    numberOfRow = count,
                    statusVal = TableDataProvider.GetAllStatusWithValue<Status, ExternalPerson>(request.Content, "Status", token),
                    //relationshipVal = TableDataProvider.GetReferenceTableValueAndId<RelationShip, ExternalPerson>
                    //(request.Content, "RelationshipId", "RelationShipName", token),
                };
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchDetails(RequestMessage requestObject, ResponseMessage response,
            UserAuthorization token, HttpRequest httpRequest, string accessToken)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(requestObject.Content);
                if (id > 0)
                {
                    ExternalPerson externalPerson = await externalPersonRepository.GetAsync(id);

                    if (externalPerson != null)
                    {
                        List<InitialValueDetails> iniDetails = await ApiHelper.ApiPostAsync<List<InitialValueDetails>>("0", "InitialValue/initialDetails", accessToken);
                        string content = ((byte)CommonData.lstRelationShips).ToString();
                        CommonDataListViewModel commonDataLists = await ApiHelper.ApiPostAsync<CommonDataListViewModel>(content, "CommonDataList/getCommonDataList", accessToken);

                        ExternalPersonDetailsViewModel externalPersonDetailsViewModel = new ExternalPersonDetailsViewModel
                        {
                            ExternalPersonNo = externalPerson.ExternalPersonNo,
                            ExternalPersonName = externalPerson.ExternalPersonName,
                            FathersName = externalPerson.FathersName,
                            MobileNo = externalPerson.MobileNo,
                            EmailNo = externalPerson.EmailNo,
                            RelationshipName = commonDataLists.lstRelationShips.Find(x => x.Id == externalPerson.RelationshipId).RelationShipName,
                            //RelationshipName = relationshipRepository.Get(externalPerson.RelationshipId).RelationShipName,
                            Address = externalPerson.Address,
                            ActionHistory = await HistoryDetector.GetHistory(externalPerson.ActionHistory, accessToken),
                            Status = externalPerson.Status,
                            StatusName = Formater.GetEnumValueDescription<Status>(externalPerson.Status)
                        };
                        response.ResponseObj = externalPersonDetailsViewModel;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any External Person";
                }
                auditLog.Result = "Success";
                auditLog.Action = "External Person:Search Details for id " + id;
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response, auditLog);
            }
            //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            return response;
        }
    }
}
