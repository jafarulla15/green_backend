using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using Education.Common;
using Newtonsoft.Json;

namespace Education.BLL
{
    public class StudentDocumentBLL
    {
        private readonly IRepository<StudentDocument> studentDocumentRepository;
        private readonly IRepository<Student> studentRepository;
        public StudentDocumentBLL(IRepository<StudentDocument> studentDocumentRepository, IRepository<Student> studentRepository)
        {
            this.studentDocumentRepository = studentDocumentRepository;
            this.studentRepository = studentRepository;
        }
        public async Task<ResponseMessage> CreateStudentDocument(List<StudentDocumentViewModel> models, ResponseMessage response,
            UserAuthorization token)
        {
            try
            {
                if (models != null)
                {
                    long id = await IdGenerator.GenerateChildClassIdAsync<StudentDocument>(await studentDocumentRepository.GetAsync());
                    List<StudentDocument> studentDocuments = new List<StudentDocument>();
                    foreach (StudentDocumentViewModel model in models)
                    {
                        StudentDocument studentDocument = new StudentDocument()
                        {
                            Id = id + 1,
                            StudentId = model.StudentId,
                            DocumentName = model.DocumentName,
                            Status = (byte)Status.Active,
                            FileName = FileUploader.UploadFileToCDrive(model.File,
                                         "StudentDocuments", model.FileName)
                        };
                        id++;
                        studentDocuments.Add(studentDocument);
                    }
                    if (studentDocuments != null)
                    {
                        List<StudentDocument> result = await studentDocumentRepository.AddRangeAsync(studentDocuments);
                        if (result != null)
                        {
                            response.Message = "Student document upload Successfully";
                            response.ResponseObj = result;
                            response.StatusCode = (byte)StatusCode.Success;
                        }
                    }
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed To Upload Student document! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> UpdateStudentDocumentByStudentId(List<StudentDocumentViewModel> models,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                if (models != null)
                {
                    List<StudentDocument> updatedStudentDocuments = new List<StudentDocument>();
                    List<StudentDocumentViewModel> createdStudentDocuments = new List<StudentDocumentViewModel>();
                    foreach (StudentDocumentViewModel model in models)
                    {
                        if (model.DocumentId > 0)
                        {
                            StudentDocument studentDocument = await studentDocumentRepository.GetAsync((long)model.DocumentId);
                            if (model.File == null)
                            {
                                studentDocument.UpdatedBy = token.UserID;
                                studentDocument.UpdatedDate = DateTime.Now;
                                updatedStudentDocuments.Add(studentDocument);
                            }
                            else
                            {
                                bool isDelete = FileDeleter.DeleteFormCDrive(studentDocument.FileName, "StudentDocuments");

                                studentDocument.FileName = FileUploader.UploadFileToCDrive(model.File,
                                        "StudentDocuments", model.FileName);
                                studentDocument.UpdatedBy = token.UserID;
                                studentDocument.UpdatedDate = DateTime.Now;
                                updatedStudentDocuments.Add(studentDocument);
                            }
                        }
                        else
                        {
                            createdStudentDocuments.Add(model);
                        }
                    }
                    List<StudentDocument> result = await studentDocumentRepository.UpdateRangeAsync(updatedStudentDocuments);
                    var createResult = await CreateStudentDocument(createdStudentDocuments, response, token);
                    if (result.Count > 0)
                    {
                        response.Message = "Student document updated succesfully.";
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                    else
                    {
                        response.Message = "Failed To Update Student document! Please try again...";
                        response.StatusCode = (byte)StatusCode.Failed;
                    }
                }

            }
            catch (Exception e)
            {
                response.Message = "Failed To Update Student document! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> SearchDocumentbyStudentId(ResponseMessage response, RequestMessage request,
            UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    List<StudentDocument> studentDocuments = await studentDocumentRepository.FilterListAsync(x => x.StudentId == id);
                    if (studentDocuments.Count > 0)
                    {
                        Student student = await studentRepository.GetAsync(studentDocuments.FirstOrDefault().StudentId);
                        if (DataController.IsReturnable(student, token))
                        {
                            List<StudentDocumentViewModel> studentDocumentViewModels = new List<StudentDocumentViewModel>();
                            foreach (StudentDocument studentDocument in studentDocuments)
                            {
                                StudentDocumentViewModel studentDocumentViewModel = new StudentDocumentViewModel
                                {
                                    StudentId = studentDocument.StudentId,
                                    DocumentId = studentDocument.Id,
                                    DocumentName = studentDocument.DocumentName,
                                    FileName = studentDocument.FileName,
                                    Status = studentDocument.Status,
                                    FileForView = ImageConverter.ConvertToBase64FormCDrive("StudentDocuments", studentDocument.FileName)
                                };
                                studentDocumentViewModels.Add(studentDocumentViewModel);
                            };
                            response.StatusCode = (byte)StatusCode.Success;
                            response.ResponseObj = studentDocumentViewModels;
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
    }
}
