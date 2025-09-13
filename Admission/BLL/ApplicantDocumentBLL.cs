using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using System.Transactions;

namespace Admission.BLL
{
    public class ApplicantDocumentBLL
    {
        private readonly IRepository<StudentDocument> applicantDocumentRepository;

        public ApplicantDocumentBLL(IRepository<StudentDocument> applicantDocumentRepository)
        {
            this.applicantDocumentRepository = applicantDocumentRepository;
        }
        public async Task<List<ApplicantDocumentViewModel>> SaveDocument(List<ApplicantDocumentViewModel> doc,
            UserAuthorization token)
        {
            try
            {
                if (doc.Count > 0)
                {
                    long id = Convert.ToInt64(await IdGenerator.GenerateChildClassIdAsync<StudentDocument>(await applicantDocumentRepository.GetAsync()));
                    List<StudentDocument> addAbleDocument = new List<StudentDocument>();
                    List<StudentDocument> updateAbleDocument = new List<StudentDocument>();
                    using (var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
                    {
                        foreach (var model in doc)
                        {
                            StudentDocument applicantDocument = new StudentDocument();
                            applicantDocument = await applicantDocumentRepository.FilterOneAsync(x =>
                            x.StudentId == model.StudentId && x.DocumentName == model.DocumentName);
                            if (applicantDocument != null)
                            {
                                if (model.DocumentImage != null)
                                {
                                    if (FileDeleter.DeleteFormCDrive(applicantDocument.FileName, "StudentDocuments"))
                                    {

                                    }
                                    applicantDocument.FileName = FileUploader.UploadFileToCDrive(model.DocumentImage,
                                        "StudentDocuments", model.FileName);
                                }
                                else
                                {
                                    applicantDocument.FileName = model.FileName;
                                }
                                updateAbleDocument.Add(applicantDocument);
                            }
                            else
                            {
                                applicantDocument = new StudentDocument();
                                applicantDocument.Id = id + 1;
                                applicantDocument.StudentId = model.StudentId;
                                applicantDocument.DocumentName = model.DocumentName;
                                applicantDocument.FileName = model.FileName;
                                applicantDocument.Status = (byte)Status.Active;
                                applicantDocument.FileName = FileUploader.UploadFileToCDrive(model.DocumentImage,
                                        "StudentDocuments", model.FileName);

                                addAbleDocument.Add(applicantDocument);
                                id++;
                            }
                        }
                        if (addAbleDocument.Count > 0)
                        {
                            await applicantDocumentRepository.AddRangeAsync(addAbleDocument);
                        }
                        if (updateAbleDocument.Count > 0)
                        {
                            await applicantDocumentRepository.UpdateRangeAsync(updateAbleDocument);
                        }
                        transaction.Complete();
                    }
                }
            }
            catch (Exception e)
            {

            }
            return doc;
        }

        public async Task<List<StudentDocumentViewModel>> FilterDocumentByApplicantID(long applicantID)
        {
            List<StudentDocument> applicantDocuments = await applicantDocumentRepository.FilterListAsync(x =>
            x.StudentId == applicantID);
            List<StudentDocumentViewModel> studentDocumentViewModels = new List<StudentDocumentViewModel>();
            foreach (var item in applicantDocuments)
            {
                StudentDocumentViewModel studentDocumentViewModel = new StudentDocumentViewModel
                {
                    Id = item.Id,
                    StudentId = item.StudentId,
                    DocumentName = item.DocumentName,
                    FileName = item.FileName,
                    FileForView = ImageConverter.ConvertToBase64FormCDrive("StudentDocuments", item.FileName)
                };
                studentDocumentViewModels.Add(studentDocumentViewModel);
            }
            return studentDocumentViewModels;
        }
    }
}
