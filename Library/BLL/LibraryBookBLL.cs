using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using Library.Common;
using Newtonsoft.Json;

namespace Library.BLL
{
    public class LibraryBookBLL
    {
        private readonly IRepository<LibraryBook> libraryBookRepository;
        private readonly IRepository<BookCategory> bookCategoryRepository;
        public LibraryBookBLL(IRepository<LibraryBook> libraryBookRepository,
            IRepository<BookCategory> bookCategoryRepository)
        {
            this.libraryBookRepository = libraryBookRepository;
            this.bookCategoryRepository = bookCategoryRepository;
        }
        public async Task<ResponseMessage> CreateLibraryBook(LibraryBookViewModel model,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<LibraryBook>
                    (await libraryBookRepository.GetAsync(), model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                    model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID, accessToken);
                List<long> allBookCopies = new List<long>();
                for (int i = 0; i < model.BookInformation.BookCopy; i++)
                {
                    long lasId = await GenerateBookId(codeAndId.Id);
                    long newId = lasId + i;
                    allBookCopies.Add(newId);
                }
                model.BookInformation.BookCopyId = string.Join(",", allBookCopies);
                LibraryBook libraryBook = new LibraryBook()
                {
                    Id = codeAndId.Id + 1,
                    InstituteId = token.InstituteID,
                    CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                    LibraryBookNo = codeAndId.No,
                    BookCategoryId = model.BookCategoryId,
                    BookISBN = model.BookISBN,
                    BookTitle = model.BookTitle,
                    BookInformation = model.BookInformation,
                    PurchaseDate = model.PurchaseDate,
                    BookSubject = model.BookSubject,
                    PurchaseSource = model.PurchaseSource,
                    Status = (byte)Status.Active,
                };
                (libraryBook, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<LibraryBook>("Create", libraryBook, token);
                LibraryBook result = await libraryBookRepository.AddAsync(libraryBook);
                if (result != null)
                {
                    response.ResponseObj = result;
                    response.Message = "Library Book Created Successfully";
                    response.StatusCode = (byte)StatusCode.Success;
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed To Create Library Book! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> UpdateLibraryBook(LibraryBookViewModel model,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                LibraryBook libraryBook = await libraryBookRepository.GetAsync((long)model.Id);
                LibraryBook oldLibraryBook = HistoryDetector.CloneObject<LibraryBook>(libraryBook);
                if (libraryBook != null)
                {
                    //LibraryBookInfoModel bookInfo = await EditGenerateBookId((long)model.Id, model.BookInformation, token);
                    bool isChanges = false;
                    libraryBook.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                    libraryBook.BookCategoryId = model.BookCategoryId;
                    libraryBook.BookISBN = model.BookISBN;
                    libraryBook.BookTitle = model.BookTitle;
                    libraryBook.BookInformation = model.BookInformation;
                    libraryBook.PurchaseDate = model.PurchaseDate;
                    libraryBook.BookSubject = model.BookSubject;
                    libraryBook.PurchaseSource = model.PurchaseSource;

                    libraryBook = HistoryDetector.ObjectChangeDetector<LibraryBook>
                        (oldLibraryBook, libraryBook, token, out isChanges);
                    if (isChanges)
                    {
                        LibraryBook result = await libraryBookRepository.UpdateAsync(libraryBook);
                        response.ResponseObj = result;
                        response.Message = "Library Book Updated Successfully";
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
                response.Message = "Failed To Update Library Book Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> DeleteLibraryBook(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    LibraryBook libraryBook = await libraryBookRepository.GetAsync(id);
                    if (libraryBook != null && DataController.IsReturnable(libraryBook, token))
                    {
                        if (await DeletePreventer.CheckDeletableWithObjectAndPropertyName<LibraryBook>(libraryBook))
                        {
                            await libraryBookRepository.DeleteAsync(libraryBook);
                            response.Message = "Library Book Deleted Successfully";
                            response.StatusCode = (byte)StatusCode.Success;
                            response.ResponseObj = libraryBook;
                        }
                        else
                        {
                            response.Message = "You can't delete this record. This record is referenced to another table.";
                            response.StatusCode = (byte)StatusCode.Failed;
                        }
                    }
                    else
                    {
                        response.Message = "Not found any Library Book";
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
        public async Task<ResponseMessage> SearchLibraryBook(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    LibraryBook libraryBook = await libraryBookRepository.GetAsync(id);
                    if (libraryBook != null && DataController.IsReturnable(libraryBook, token))
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = libraryBook;
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
                else
                {
                    List<LibraryBook> libraryBooks = await DataController.GetDataList<LibraryBook>(token);
                    if (libraryBooks.Count > 0)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = libraryBooks;
                    }
                    else
                    {
                        response.Message = "Not found any Library Book";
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
        public async Task<ResponseMessage> searchLibraryBookForTable(RequestMessage request, ResponseMessage response,
            UserAuthorization token)
        {
            try
            {
                List<LibraryBookDetailsViewModel> libraryBookViewModels = new List<LibraryBookDetailsViewModel>();
                (List<LibraryBook> libraryBooks, long count) = await TableDataProvider.GetTableData2<LibraryBook>(request.Content, token);
                if (libraryBooks.Count > 0)
                {
                    foreach (LibraryBook libraryBook in libraryBooks)
                    {
                        LibraryBookDetailsViewModel libraryBookViewModel = new LibraryBookDetailsViewModel
                        {
                            Id = libraryBook.Id,
                            LibraryBookNo = libraryBook.LibraryBookNo,
                            BookCategoryName = bookCategoryRepository.Get(libraryBook.BookCategoryId).CategoryName,
                            BookISBN = libraryBook.BookISBN,
                            BookTitle = libraryBook.BookTitle,
                            PurchaseDate = libraryBook.PurchaseDate,
                            PurchasedDateString = Formater.FormatDateddMMyyyy(libraryBook.PurchaseDate),
                            BookSubject = libraryBook.BookSubject,
                            Status = libraryBook.Status,
                            InstituteId = libraryBook.InstituteId,
                            CampusId = libraryBook.CampusId,
                            StatusName = Formater.GetEnumValueDescription<Status>(libraryBook.Status),
                        };
                        libraryBookViewModels.Add(libraryBookViewModel);
                    }
                }
                response.ResponseObj = new
                {
                    data = libraryBookViewModels,
                    numberOfRow = count,
                    statusVal = TableDataProvider.GetAllStatusWithValue<Status, LibraryBook>(request.Content, "Status", token),
                    categoryOptions = TableDataProvider.GetReferenceTableValueAndId<BookCategory, LibraryBook>(
                            request.Content, "BookCategoryId", "CategoryName", token),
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
                    LibraryBook libraryBook = await libraryBookRepository.GetAsync(id);
                    if (libraryBook != null)
                    {
                        LibraryBookDetailsViewModel libraryBookViewModel = new LibraryBookDetailsViewModel
                        {
                            Id = libraryBook.Id,
                            LibraryBookNo = libraryBook.LibraryBookNo,
                            BookCategoryName = bookCategoryRepository.Get(libraryBook.BookCategoryId).CategoryName,
                            BookISBN = libraryBook.BookISBN,
                            BookTitle = libraryBook.BookTitle,
                            PurchaseDate = libraryBook.PurchaseDate,
                            PurchasedDateString = Formater.FormatDateddMMyyyy(libraryBook.PurchaseDate),
                            BookSubject = libraryBook.BookSubject,
                            BookInformation = libraryBook.BookInformation,
                            PurchaseSource = libraryBook.PurchaseSource,
                            ActionHistory = await HistoryDetector.GetHistory(libraryBook.ActionHistory, accessToken),
                            StatusName = Formater.GetEnumValueDescription<Status>(libraryBook.Status)
                        };
                        List<BookCopyDetailsModel> bookCopyDetailsModels = new List<BookCopyDetailsModel>();
                        string[] bookCoppies = libraryBook.BookInformation.BookCopyId.Split(',');
                        for (int i = 0; i < bookCoppies.Length; i++)
                        {
                            BookCopyDetailsModel bookCopyDetailsModel = new BookCopyDetailsModel
                            {
                                Id = bookCoppies[i],
                                BookNo = "bookCoppies " + i
                            };
                            bookCopyDetailsModels.Add(bookCopyDetailsModel);
                        }
                        libraryBookViewModel.BookCopyDetials = bookCopyDetailsModels;
                        response.ResponseObj = libraryBookViewModel;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any Library Book";
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchLibraryBookAddData(RequestMessage requestMessage,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                List<LibraryBook> libraryBooks = await DataController.GetActiveDataListAsync<LibraryBook>(token);
                List<BookCategory> bookCategories = await DataController.GetActiveDataListAsync<BookCategory>(token);
                response.ResponseObj = new { libraryBooks, bookCategories };
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<long> GenerateBookId(long Id)
        {
            long lastId = 0;
            LibraryBook libraryBook = await libraryBookRepository.GetAsync(Id);
            if (libraryBook != null)
            {
                string allId = libraryBook.BookInformation.BookCopyId;
                if (!String.IsNullOrEmpty(allId))
                {
                    List<string> result = allId.Split(',').ToList();
                    lastId = Convert.ToInt64(result.LastOrDefault());
                    return lastId + 1;
                }
            }
            else
                return 1;
            return lastId + 1;
        }
    }
}
