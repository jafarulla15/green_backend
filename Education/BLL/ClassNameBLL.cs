using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using Education.Common;
using Newtonsoft.Json;

namespace Education.BLL
{
    public class ClassNameBLL
    {
        private readonly IRepository<ClassName> classNameRepository;
        public ClassNameBLL(IRepository<ClassName> classNameRepository)
        {
            this.classNameRepository = classNameRepository;
        }
        public async Task<ResponseMessage> CreateClassName(ClassNameViewModel model,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<ClassName>
                    (await classNameRepository.GetAsync(), model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                    model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID, accessToken);
                ClassName className = new ClassName()
                {
                    Id = codeAndId.Id + 1,
                    InstituteId = token.InstituteID,
                    CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                    ClassNameNo = codeAndId.No,
                    Status = (byte)Status.Active,
                    Name = model.Name
                };
                (className, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<ClassName>("Create", className, token);
                ClassName result = await classNameRepository.AddAsync(className);

                if (result != null)
                {
                    response.ResponseObj = result;
                    response.Message = "Class Created Successfully";
                    response.StatusCode = (byte)StatusCode.Success;
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed To Create Class! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> UpdateClassName(ClassNameViewModel model,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                ClassName className = await classNameRepository.GetAsync((long)model.Id);
                ClassName oldClassName = HistoryDetector.CloneObject<ClassName>(className);
                if (className != null)
                {
                    bool isChanges = false;
                    className.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                    className.InstituteId = token.InstituteID;
                    className.Name = model.Name;

                    className = HistoryDetector.ObjectChangeDetector<ClassName>
                        (oldClassName, className, token, out isChanges);
                    if (isChanges)
                    {
                        ClassName result = await classNameRepository.UpdateAsync(className);
                        response.ResponseObj = result;
                        response.Message = "Class Updated Successfully";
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
                response.Message = "Failed To Update Class Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> DeleteClassName(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    ClassName className = await classNameRepository.GetAsync(id);
                    if (className != null && DataController.IsReturnable(className, token))
                    {
                        if (await DeletePreventer.CheckDeletableWithObjectAndPropertyName<ClassName>(className, "ClassId", "ClassNameId", "ClassNameIdFor"))
                        {

                            await classNameRepository.DeleteAsync(className);
                            response.Message = "Class Deleted Successfully";
                            response.StatusCode = (byte)StatusCode.Success;
                            response.ResponseObj = className;
                        }
                        else
                        {
                            response.Message = "You can't delete this record. This record is referenced to another table.";
                            response.StatusCode = (byte)StatusCode.Failed;
                        }
                    }
                    else
                    {
                        response.Message = "Not found any Class";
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
        public async Task<ResponseMessage> SearchClassName(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    ClassName className = await classNameRepository.GetAsync(id);
                    if (className != null)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = className;
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
                else
                {
                    List<ClassName> classNames = await DataController.GetDataList<ClassName>(token);
                    if (classNames.Count > 0)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = classNames;
                    }
                    else
                    {
                        response.Message = "Not found any Exam Name";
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

        public async Task<ResponseMessage> searchClassNameForTable(RequestMessage request, ResponseMessage response,
            UserAuthorization token)
        {
            try
            {
                List<ClassNameDetailsViewModel> classNameViewModels = new List<ClassNameDetailsViewModel>();
                (List<ClassName> classNames, long count) = await TableDataProvider.GetTableData2<ClassName>(request.Content, token);
                if (classNames.Count > 0)
                {
                    foreach (ClassName className in classNames)
                    {
                        ClassNameDetailsViewModel classNameViewModel = new ClassNameDetailsViewModel
                        {
                            Id = className.Id,
                            Name = className.Name,
                            ClassNameNo = className.ClassNameNo,
                            Status = className.Status,
                            InstituteId = className.InstituteId,
                            CampusId = className.CampusId,
                            StatusName = Formater.GetEnumValueDescription<Status>(className.Status),
                            IsDeletable = await DeletePreventer.CheckDeletableWithObjectAndPropertyName(className, "ClassNameId")
                        };
                        classNameViewModels.Add(classNameViewModel);
                    }
                }
                response.ResponseObj = new
                {
                    data = classNameViewModels,
                    numberOfRow = count,
                    statusVal = TableDataProvider.GetAllStatusWithValue<Status, ClassName>(request.Content, "Status", token)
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
                if (id > 0 && token.UserRoles.Count > 0)
                {
                    ClassName className = await classNameRepository.GetAsync(id);

                    if (className != null)
                    {
                        ClassNameDetailsViewModel classNameViewModel = new ClassNameDetailsViewModel
                        {
                            ClassNameNo = className.ClassNameNo,
                            Name = className.Name,
                            ActionHistory = await HistoryDetector.GetHistory(className.ActionHistory, accessToken),
                            StatusName = Formater.GetEnumValueDescription<Status>(className.Status)
                        };
                        response.ResponseObj = classNameViewModel;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any Class";
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchAddData(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                List<ClassName> classNames = await DataController.GetDataList<ClassName>(token);
                response.ResponseObj = classNames;
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
    }
}
