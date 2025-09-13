using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using Library.Common;
using Newtonsoft.Json;

namespace Library.BLL
{
    public class BookCategoryBLL
    {
        private readonly IRepository<BookCategory> bookCategoryRepository;
        public BookCategoryBLL(IRepository<BookCategory> bookCategoryRepository)
        {
            this.bookCategoryRepository = bookCategoryRepository;
        }
        public async Task<ResponseMessage> CreateBookCategory(BookCategoryViewModel model,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<BookCategory>
                    (await bookCategoryRepository.GetAsync(), model.CampusId > 0 ? (long)model.CampusId :
                    token.CampusID, model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID, accessToken);
                BookCategory bookCategory = new BookCategory()
                {
                    Id = codeAndId.Id + 1,
                    InstituteId = token.InstituteID,
                    CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                    BookCategoryNo = codeAndId.No,
                    CategoryName = model.CategoryName,
                    Status = (byte)Status.Active,
                };
                (bookCategory, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<BookCategory>("Create", bookCategory, token);
                BookCategory result = await bookCategoryRepository.AddAsync(bookCategory);
                if (result != null)
                {
                    response.ResponseObj = result;
                    response.Message = "Book Category Created Successfully";
                    response.StatusCode = (byte)StatusCode.Success;
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed To Create Book Category! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> UpdateBookCategory(BookCategoryViewModel model,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                BookCategory bookCategory = await bookCategoryRepository.GetAsync((long)model.Id);
                BookCategory oldBookCategory = HistoryDetector.CloneObject<BookCategory>(bookCategory);
                if (bookCategory != null)
                {
                    bookCategory.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                    bookCategory.CategoryName = model.CategoryName;

                    bookCategory = HistoryDetector.ObjectChangeDetector<BookCategory>
                        (oldBookCategory, bookCategory, token, out bool isChanges);
                    if (isChanges)
                    {
                        BookCategory result = await bookCategoryRepository.UpdateAsync(bookCategory);
                        response.ResponseObj = result;
                        response.Message = "Book Category Updated Successfully";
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
                response.Message = "Failed To Update Book Category Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> DeleteBookCategory(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    BookCategory bookCategory = await bookCategoryRepository.GetAsync(id);
                    if (bookCategory != null && DataController.IsReturnable(bookCategory, token))
                    {
                        if (await DeletePreventer.CheckDeletableWithObjectAndPropertyName<BookCategory>(bookCategory, "BookCategoryId"))
                        {
                            await bookCategoryRepository.DeleteAsync(bookCategory);
                            response.Message = "Book Category Deleted Successfully";
                            response.StatusCode = (byte)StatusCode.Success;
                            response.ResponseObj = bookCategory;
                        }
                        else
                        {
                            response.Message = "You can't delete this record. This record is referenced to another table.";
                            response.StatusCode = (byte)StatusCode.Failed;
                        }
                    }
                    else
                    {
                        response.Message = "Not found any Book Category";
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
        public async Task<ResponseMessage> SearchBookCategory(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    BookCategory bookCategory = await bookCategoryRepository.GetAsync(id);
                    if (bookCategory != null && DataController.IsReturnable(bookCategory, token))
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = bookCategory;
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
                else
                {
                    List<BookCategory> bookCategorys = await DataController.GetDataList<BookCategory>(token);
                    if (bookCategorys.Count > 0)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = bookCategorys;
                    }
                    else
                    {
                        response.Message = "Not found any Book Category";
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

        public async Task<ResponseMessage> SearchBookCategoryForTable(RequestMessage request, ResponseMessage response,
            UserAuthorization token)
        {
            try
            {
                List<BookCategoryDetailsViewModel> bookCategoryViewModels = new List<BookCategoryDetailsViewModel>();
                (List<BookCategory> bookCategorys, long count) = await TableDataProvider.GetTableData2<BookCategory>(request.Content, token);
                if (bookCategorys.Count > 0)
                {
                    foreach (BookCategory bookCategory in bookCategorys)
                    {
                        BookCategoryDetailsViewModel bookCategoryViewModel = new BookCategoryDetailsViewModel
                        {
                            Id = bookCategory.Id,
                            BookCategoryNo = bookCategory.BookCategoryNo,
                            CategoryName = bookCategory.CategoryName,
                            Status = bookCategory.Status,
                            InstituteId = bookCategory.InstituteId,
                            CampusId = bookCategory.CampusId,
                            StatusName = Formater.GetEnumValueDescription<Status>(bookCategory.Status),
                            IsDeletable = await DeletePreventer.CheckDeletableWithObjectAndPropertyName(bookCategory, "BookCategoryId")
                        };
                        bookCategoryViewModels.Add(bookCategoryViewModel);
                    }
                }
                response.ResponseObj = new
                {
                    data = bookCategoryViewModels,
                    numberOfRow = count,
                    statusVal = TableDataProvider.GetAllStatusWithValue<Status, BookCategory>(request.Content, "Status", token),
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
                    BookCategory bookCategory = await bookCategoryRepository.GetAsync(id);
                    if (bookCategory != null)
                    {
                        BookCategoryDetailsViewModel bookCategoryViewModel = new BookCategoryDetailsViewModel
                        {
                            Id = bookCategory.Id,
                            BookCategoryNo = bookCategory.BookCategoryNo,
                            CategoryName = bookCategory.CategoryName,
                            ActionHistory = await HistoryDetector.GetHistory(bookCategory.ActionHistory, accessToken),
                            StatusName = Formater.GetEnumValueDescription<Status>(bookCategory.Status)
                        };
                        response.ResponseObj = bookCategoryViewModel;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any Book Category";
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
