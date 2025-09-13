using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using HumanResource.Common;
using Newtonsoft.Json;
using System.Transactions;

namespace HumanResource.BLL
{
    public class EmployeeDocumentsBLL
    {
        private readonly IRepository<EmployeeDocument> employeeDocumentsRepository;
        private readonly IRepository<Employee> employeeRepository;
        private readonly EmployeeBLL employeeBLL;
        public EmployeeDocumentsBLL(IRepository<EmployeeDocument> employeeDocumentsRepository,
            IRepository<Employee> employeeRepository, EmployeeBLL employeeBLL)
        {
            this.employeeDocumentsRepository = employeeDocumentsRepository;
            this.employeeRepository = employeeRepository;
            this.employeeBLL = employeeBLL;
        }
        public async Task<ResponseMessage> CreateEmployeeDocument(List<EmployeeDocumentsViewModel> models,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                if (models != null)
                {
                    long id = await IdGenerator.GenerateChildClassIdAsync<EmployeeDocument>
                        (await employeeDocumentsRepository.GetAsync());
                    List<EmployeeDocument> employeeDocuments = new List<EmployeeDocument>();
                    foreach (EmployeeDocumentsViewModel model in models)
                    {
                        EmployeeDocument employeeDocument = new EmployeeDocument()
                        {
                            Id = id + 1,
                            EmployeeId = model.EmployeeId,
                            DocumentName = model.DocumentName,
                            FileName = FileUploader.UploadFileToCDrive(model.File, "EmployeesImages", model.FileName)
                        };
                        id++;
                        employeeDocuments.Add(employeeDocument);
                    }
                    if (employeeDocuments != null)
                    {
                        using (TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
                        {
                            List<EmployeeDocument> result = await employeeDocumentsRepository.AddRangeAsync(employeeDocuments);
                            if (result != null)
                            {
                                Employee employee = await employeeRepository.GetAsync(result.First().EmployeeId);
                                await employeeBLL.UpdateEmployeeeRelatedTableAsync(employee, (byte)EmployeeStatus.Saved, token);
                                transaction.Complete();
                                response.Message = "Employee Document uploaded Successfully";
                                response.ResponseObj = result;
                                response.StatusCode = (byte)StatusCode.Success;
                            }
                        }
                    }
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed To uploaded Employee Document! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> UpdateEmployeeDocumentByEmployeeId(List<EmployeeDocumentsViewModel> models,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                if (models != null)
                {
                    List<EmployeeDocument> employeeDocuments = new List<EmployeeDocument>();
                    List<EmployeeDocumentsViewModel> createableDocument = new List<EmployeeDocumentsViewModel>();
                    foreach (EmployeeDocumentsViewModel model in models)
                    {
                        if (model.EmployeeDocumentId > 0)
                        {
                            EmployeeDocument employeeDocument = await employeeDocumentsRepository
                                .GetAsync((long)model.EmployeeDocumentId);
                            if (model.File == null)
                            {
                                employeeDocument.UpdatedBy = token.UserID;
                                employeeDocument.UpdatedDate = DateTime.Now;
                                employeeDocuments.Add(employeeDocument);
                            }
                            else
                            {
                                bool isDelete = FileDeleter.DeleteFormCDrive(employeeDocument.FileName, "EmployeesImages");

                                employeeDocument.FileName = FileUploader.UploadFileToCDrive(model.File, "EmployeesImages", model.FileName);
                                employeeDocument.UpdatedBy = token.UserID;
                                employeeDocument.UpdatedDate = DateTime.Now;
                                employeeDocuments.Add(employeeDocument);
                            }
                        }
                        else
                        {
                            createableDocument.Add(model);
                        }
                    }
                    List<EmployeeDocument> result = new List<EmployeeDocument>();
                    using (TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
                    {
                        if (employeeDocuments.Count > 0)
                        {
                            result = await employeeDocumentsRepository.UpdateRangeAsync(employeeDocuments);
                        }
                        if (createableDocument.Count > 0)
                        {
                            await CreateEmployeeDocument(createableDocument, response, token);
                        }
                        Employee employee = await employeeRepository.GetAsync(result.First().EmployeeId);
                        if (employee.Status <= (byte)EmployeeStatus.Saved)
                            await employeeBLL.UpdateEmployeeeRelatedTableAsync(employee, (byte)EmployeeStatus.Saved, token);
                        transaction.Complete();
                        if (result.Count > 0)
                        {
                            response.Message = "Employee Document uploaded succesfully.";
                            response.StatusCode = (byte)StatusCode.Success;
                        }
                        else
                        {
                            response.Message = "Failed To uploaded Employee Document! Please try again...";
                            response.StatusCode = (byte)StatusCode.Failed;
                        }
                    }
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed To Uploaded Employee Document! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> SearchEmployeeDocument(RequestMessage request, ResponseMessage response,
            UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (token.UserRoles.Count > 0 && id > 0)
                {
                    EmployeeDocument employeeDocument = await employeeDocumentsRepository.GetAsync(id);
                    if (employeeDocument != null)
                    {
                        Employee employee = await employeeRepository.GetAsync(employeeDocument.EmployeeId);
                        if (DataController.IsReturnable(employee, token))
                        {
                            response.StatusCode = (byte)StatusCode.Success;
                            response.ResponseObj = employeeDocument;
                        }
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
        public async Task<ResponseMessage> SearchEmployeeDocumentByEmployeeId(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    Employee employee = await employeeRepository.GetAsync(id);
                    if (DataController.IsReturnable(employee, token))
                    {
                        var employeeDocuments = await employeeDocumentsRepository.FilterListAsync(x => x.EmployeeId == id);
                        List<EmployeeDocumentsViewModel> employeeDocumentsViewModels = new List<EmployeeDocumentsViewModel>();
                        foreach (EmployeeDocument employeeDocument in employeeDocuments)
                        {
                            employeeDocumentsViewModels.Add(AsignDataToEmployeeDocumentsViewModel(employeeDocument));
                        }
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = employeeDocumentsViewModels;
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
        public EmployeeDocumentsViewModel AsignDataToEmployeeDocumentsViewModel(EmployeeDocument employeeDocuments)
        {
            EmployeeDocumentsViewModel employeeDocumentsViewModel = new EmployeeDocumentsViewModel
            {
                DocumentName = employeeDocuments.DocumentName,
                EmployeeDocumentId = employeeDocuments.Id,
                EmployeeId = employeeDocuments.EmployeeId,
                FileName = employeeDocuments.FileName,
                Status = employeeDocuments.Status,
                FileForView = ImageConverter.ConvertToBase64FormCDrive("EmployeesImages", employeeDocuments.FileName)
            };
            return employeeDocumentsViewModel;
        }
    }
}
