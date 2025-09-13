using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using CommonService.Functions;
using Library.Common;
using Newtonsoft.Json;

namespace Library.BLL
{
    public class LibraryBookIssueBLL
    {
        private readonly IRepository<LibraryBookIssue> libraryBookIssueRepository;
        private readonly IRepository<LibraryMember> libraryMemberRepository;
        public LibraryBookIssueBLL(IRepository<LibraryBookIssue> libraryBookIssueRepository,
            IRepository<LibraryMember> libraryMemberRepository)
        {
            this.libraryBookIssueRepository = libraryBookIssueRepository;
            this.libraryMemberRepository = libraryMemberRepository;
        }
        public async Task<ResponseMessage> CreateLibraryBookIssue(LibraryBookIssueViewModel model,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<LibraryBookIssue>
                    (await libraryBookIssueRepository.GetAsync(), model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                    model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID, accessToken);
                LibraryBookIssue libraryBookIssue = new LibraryBookIssue()
                {
                    Id = codeAndId.Id + 1,
                    InstituteId = token.InstituteID,
                    CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                    LibraryBookIssueNo = codeAndId.No,
                    IssuedBookInformation = model.IssuedBookInformation,
                    IssuedTo = model.IssuedTo,
                    IssuedDate = model.IssuedDate,
                    Status = (byte)Status.Active,
                };
                (libraryBookIssue, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<LibraryBookIssue>("Create", libraryBookIssue, token);
                LibraryBookIssue result = await libraryBookIssueRepository.AddAsync(libraryBookIssue);
                if (result != null)
                {
                    response.ResponseObj = result;
                    response.Message = "Library Book Issued Successfully";
                    response.StatusCode = (byte)StatusCode.Success;
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed To Issue Book! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> UpdateLibraryBookIssue(LibraryBookIssueViewModel model,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                LibraryBookIssue libraryBookIssue = await libraryBookIssueRepository.GetAsync((long)model.Id);
                LibraryBookIssue oldLibraryBookIssue = HistoryDetector.CloneObject<LibraryBookIssue>(libraryBookIssue);
                if (libraryBookIssue != null)
                {
                    bool isChanges = false;
                    libraryBookIssue.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                    libraryBookIssue.IssuedBookInformation = model.IssuedBookInformation;
                    libraryBookIssue.IssuedTo = model.IssuedTo;
                    libraryBookIssue.IssuedDate = model.IssuedDate;

                    libraryBookIssue = HistoryDetector.ObjectChangeDetector<LibraryBookIssue>
                        (oldLibraryBookIssue, libraryBookIssue, token, out isChanges);
                    if (isChanges)
                    {
                        LibraryBookIssue result = await libraryBookIssueRepository.UpdateAsync(libraryBookIssue);
                        response.ResponseObj = result;
                        response.Message = "Issued Book Updated Successfully";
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
                response.Message = "Failed To Update Issued Book Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> DeleteLibraryBookIssue(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    LibraryBookIssue libraryBookIssue = await libraryBookIssueRepository.GetAsync(id);
                    if (libraryBookIssue != null && DataController.IsReturnable(libraryBookIssue, token))
                    {
                        if (await DeletePreventer.CheckDeletableWithObjectAndPropertyName<LibraryBookIssue>(libraryBookIssue))
                        {
                            await libraryBookIssueRepository.DeleteAsync(libraryBookIssue);
                            response.Message = "Issued Book Deleted Successfully";
                            response.StatusCode = (byte)StatusCode.Success;
                            response.ResponseObj = libraryBookIssue;
                        }
                        else
                        {
                            response.Message = "You can't delete this record. This record is referenced to another table.";
                            response.StatusCode = (byte)StatusCode.Failed;
                        }
                    }
                    else
                    {
                        response.Message = "Not found any Issued Book ";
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
        public async Task<ResponseMessage> SearchLibraryBookIssue(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    LibraryBookIssue libraryBookIssue = await libraryBookIssueRepository.GetAsync(id);
                    if (libraryBookIssue != null && DataController.IsReturnable(libraryBookIssue, token))
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = libraryBookIssue;
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
                else
                {
                    List<LibraryBookIssue> libraryBookIssues = await DataController.GetDataList<LibraryBookIssue>(token);
                    if (libraryBookIssues.Count > 0)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = libraryBookIssues;
                    }
                    else
                    {
                        response.Message = "Not found any Issued Book";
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

        public async Task<ResponseMessage> searchLibraryBookIssueForTable(RequestMessage request, ResponseMessage response,
            UserAuthorization token, string accessToken)
        {
            try
            {
                List<LibraryBookIssueDetailsViewModel> libraryBookIssueViewModels = new List<LibraryBookIssueDetailsViewModel>();
                (List<LibraryBookIssue> libraryBookIssues, long count) = await TableDataProvider.GetTableData2<LibraryBookIssue>(request.Content, token);
                if (libraryBookIssues.Count > 0)
                {
                    foreach (LibraryBookIssue libraryBookIssue in libraryBookIssues)
                    {
                        LibraryMember libraryMember = await libraryMemberRepository.GetAsync(libraryBookIssue.IssuedTo);
                        LibraryBookIssueDetailsViewModel libraryBookIssueViewModel = new LibraryBookIssueDetailsViewModel
                        {
                            Id = libraryBookIssue.Id,
                            LibraryBookIssueNo = libraryBookIssue.LibraryBookIssueNo,
                            IssuedDateString = Formater.FormatDateddMMyyyy(libraryBookIssue.IssuedDate),
                            IssuedDate = libraryBookIssue.IssuedDate,
                            IssuedToName = libraryMember.MemberName,
                            Status = libraryBookIssue.Status,
                            InstituteId = libraryBookIssue.InstituteId,
                            CampusId = libraryBookIssue.CampusId,
                            StatusName = Formater.GetEnumValueDescription<Status>(libraryBookIssue.Status)
                        };
                        libraryBookIssueViewModels.Add(libraryBookIssueViewModel);
                    }
                }
                response.ResponseObj = new
                {
                    data = libraryBookIssueViewModels,
                    numberOfRow = count,
                    statusVal = TableDataProvider.GetAllStatusWithValue<Status, LibraryBookIssue>(request.Content, "Status", token)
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
                    LibraryBookIssue libraryBookIssue = await libraryBookIssueRepository.GetAsync(id);
                    if (libraryBookIssue != null)
                    {
                        LibraryMember libraryMember = await libraryMemberRepository.GetAsync(libraryBookIssue.IssuedTo);

                        LibraryBookIssueDetailsViewModel libraryBookIssueDetailsViewModel = new LibraryBookIssueDetailsViewModel
                        {
                            Id = libraryBookIssue.Id,
                            LibraryBookIssueNo = libraryBookIssue.LibraryBookIssueNo,
                            IssuedDateString = Formater.FormatDateddMMyyyy(libraryBookIssue.IssuedDate),
                            IssuedDate = libraryBookIssue.IssuedDate,
                            IssuedToName = libraryMember.MemberName,
                            Status = libraryBookIssue.Status,
                            InstituteId = libraryBookIssue.InstituteId,
                            CampusId = libraryBookIssue.CampusId,
                            ActionHistory = await HistoryDetector.GetHistory(libraryBookIssue.ActionHistory, accessToken),
                            StatusName = Formater.GetEnumValueDescription<Status>(libraryBookIssue.Status)
                        };
                        List<IssueBookInfoDetailsModel> issueBookInfoDetailsModels = new List<IssueBookInfoDetailsModel>();
                        foreach (var item in libraryBookIssue.IssuedBookInformation)
                        {
                            List<LibraryBook> libraryBooks = await DataController.GetDataList<LibraryBook>(token);
                            LibraryBook libraryBook = libraryBooks.Where(e => e.BookInformation.BookCopyId.Contains(item.IssueBookId)).FirstOrDefault();
                            IssueBookInfoDetailsModel issueBookInfoDetailsModel = new IssueBookInfoDetailsModel
                            {
                                IssueBookId = item.IssueBookId,
                                BookName = libraryBook.BookTitle + "(" + item.IssueBookId + ")",
                                BookISBN = libraryBook.BookISBN,
                                DueDateTimeString = Formater.FormatDateddMMyyyy(item.DueDateTime)
                            };
                            issueBookInfoDetailsModels.Add(issueBookInfoDetailsModel);
                        }
                        libraryBookIssueDetailsViewModel.IssueBookInfoDetails = issueBookInfoDetailsModels;
                        response.ResponseObj = libraryBookIssueDetailsViewModel;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any Issued Book";
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchLibraryBookIssueAddData(RequestMessage requestMessage,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                List<LibraryBookIssue> libraryBookIssues = await DataController.GetActiveDataListAsync<LibraryBookIssue>(token);
                List<LibraryMember> libraryMembers = await DataController.GetActiveDataListAsync<LibraryMember>(token);
                List<LibraryMemberDetialsModel> libraryMemberDetialsModels = new List<LibraryMemberDetialsModel>();
                foreach (LibraryMember libraryMember in libraryMembers)
                {
                    LibraryMemberDetialsModel libraryMemberDetialsModel = new LibraryMemberDetialsModel()
                    {
                        Id = libraryMember.Id,
                        MemberName = libraryMember.MemberName,
                        MemberTypeId = libraryMember.BoarderTypeId,
                    };
                    libraryMemberDetialsModels.Add(libraryMemberDetialsModel);
                }
                List<LibraryBook> libraryBooks = await DataController.GetActiveDataListAsync<LibraryBook>(token);
                response.ResponseObj = new { libraryBookIssues, libraryMembers = libraryMemberDetialsModels, libraryBooks };
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchBookBySearchKey(RequestMessage request, ResponseMessage response,
             UserAuthorization token)
        {
            try
            {
                string key = JsonConvert.DeserializeObject<string>(request.Content).ToLower();
                List<LibraryBook> libraryBooks = new List<LibraryBook>();
                List<IssueBookAddDataModel> issueBookAddDataModels = new List<IssueBookAddDataModel>();
                List<LibraryBook> allLibraryBooks = await DataController.GetDataList<LibraryBook>(token);
                libraryBooks = allLibraryBooks.FindAll(e => e.BookTitle.ToLower().Contains(key)
                && e.Status == (byte)Status.Active).ToList();
                var isbn = allLibraryBooks.FindAll(e => e.BookISBN.ToString().ToLower().Contains(key)
                && e.Status == (byte)Status.Active).ToList();
                libraryBooks.AddRange(isbn);
                var subjects = allLibraryBooks.FindAll(e => e.BookSubject.ToString().ToLower().Contains(key)
                && e.Status == (byte)Status.Active).ToList();
                libraryBooks.AddRange(subjects);
                var allBooks = libraryBooks.GroupBy(x => x.Id).Select(y => y.FirstOrDefault());
                foreach (var libraryBook in allBooks)
                {
                    string[] bookIdArray = libraryBook.BookInformation.BookCopyId.Split(',');
                    if (bookIdArray.Length > 0)
                    {
                        for (int i = 0; i < bookIdArray.Length; i++)
                        {
                            IssueBookAddDataModel issueBookAddDataModel = new IssueBookAddDataModel
                            {
                                Id = libraryBook.Id,
                                BookNo = libraryBook.LibraryBookNo,
                                BookISBN = libraryBook.BookISBN,
                                BookTitle = libraryBook.BookTitle,
                                IssueBookId = bookIdArray[i]
                            };
                            issueBookAddDataModels.Add(issueBookAddDataModel);
                        }
                    }
                }
                response.ResponseObj = new { libraryBooks = issueBookAddDataModels };
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
    }
}
