using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using Newtonsoft.Json;
using ServiceHelper.Common;

namespace ServiceHelper.BLL
{
    public class EducationBoardBLL
    {
        private readonly IRepository<EducationBoard> educationBoardRepository;
        private readonly IRepository<User> userRepository;
        public EducationBoardBLL(IRepository<EducationBoard> educationBoardRepository, IRepository<User> userRepository)
        {
            this.educationBoardRepository = educationBoardRepository;
            this.userRepository = userRepository;
        }
        public async Task<ResponseMessage> CreateEducationBoard(EducationBoardViewModel model,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                CodeAndId codeAndId = await ServiceHelperIdGenerator.GenerateBaseClassIdAsync<EducationBoard>
                    (await educationBoardRepository.GetAsync(), model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                    model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID);
                EducationBoard educationBoard = new EducationBoard();
                educationBoard.Id = codeAndId.Id + 1;
                educationBoard.InstituteId = token.InstituteID;
                educationBoard.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                educationBoard.EducationBoardNo = codeAndId.No;
                educationBoard.BoardUniversityName = model.BoardUniversityName;
                educationBoard.BoardOrUniversityType = model.BoardOrUniversityType;
                educationBoard.Note = model.Note;
                educationBoard.Status = (byte)Status.Active;
                (educationBoard, model.ActionName) = ServiceHelperHistoryDetector.DetectChangesOnRowAction<EducationBoard>("Create", educationBoard, token);
                EducationBoard result = await educationBoardRepository.AddAsync(educationBoard);
                if (result != null)
                {
                    response.ResponseObj = result;
                    response.Message = "Education Board Created Successfully";
                    response.StatusCode = (byte)StatusCode.Success;
                }
            }
            catch (Exception e)
            {
                response = await ExceptionLogger.LogExceptionAsync(e, token, response);
                response.Message = "Failed To Create Education Board! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> UpdateEducationBoard(EducationBoardViewModel model,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                EducationBoard educationBoard = await educationBoardRepository.GetAsync((long)model.Id);
                EducationBoard oldEducationBoard = ServiceHelperHistoryDetector.CloneObject<EducationBoard>(educationBoard);
                if (educationBoard != null)
                {
                    bool isChanges = false;
                    educationBoard.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                    educationBoard.BoardUniversityName = model.BoardUniversityName;
                    educationBoard.BoardOrUniversityType = model.BoardOrUniversityType;
                    educationBoard.Note = model.Note;

                    educationBoard = ServiceHelperHistoryDetector.ObjectChangeDetector<EducationBoard>(oldEducationBoard, educationBoard, token, out isChanges);
                    if (isChanges)
                    {
                        EducationBoard result = await educationBoardRepository.UpdateAsync(educationBoard);
                        response.ResponseObj = result;
                        response.Message = "Education Board Updated Successfully";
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
                response = await ExceptionLogger.LogExceptionAsync(e, token, response);
                response.Message = "Failed To Update Education Board Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> DeleteEducationBoard(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    EducationBoard educationBoard = await educationBoardRepository.GetAsync(id);
                    if (educationBoard != null)
                    {
                        await educationBoardRepository.DeleteAsync(educationBoard);
                        response.Message = "Education Board Deleted Successfully";
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = educationBoard;
                    }
                    else
                    {
                        response.Message = "Not found any Education Board";
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
            }
            catch (Exception e)
            {
                response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchEducationBoard(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    EducationBoard educationBoard = await educationBoardRepository.GetAsync(id);
                    if (educationBoard != null)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = educationBoard;
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
                else
                {
                    List<EducationBoard> educationBoards = await DataController.GetDataList<EducationBoard>(token);
                    if (educationBoards.Count > 0)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = educationBoards;
                    }
                    else
                    {
                        response.Message = "Not found any education board";
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
            }
            catch (Exception e)
            {
                response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }

        public async Task<ResponseMessage> SearchEducationBoardsForTable(RequestMessage request, ResponseMessage response,
            UserAuthorization token)
        {
            try
            {
                (List<EducationBoard> educationBoards, long count) = await TableDataProvider.GetTableData2<EducationBoard>(request.Content, token);
                List<EducationBoardDetailsViewModel> educationBoardDetailsViewModels = new List<EducationBoardDetailsViewModel>();
                if (educationBoards.Count > 0)
                {
                    foreach (EducationBoard educationBoard in educationBoards)
                    {

                        EducationBoardDetailsViewModel educationBoardDetailsViewModel = new EducationBoardDetailsViewModel
                        {
                            Id = educationBoard.Id,
                            EducationBoardNo = educationBoard.EducationBoardNo,
                            BoardUniversityName = educationBoard.BoardUniversityName,
                            BoardOrUniversityType = educationBoard.BoardOrUniversityType,
                            BoardOrUniversityTypeName = Formater.GetEnumValueDescription<BoardOrUniversityType>(educationBoard.BoardOrUniversityType),
                            InstituteId = educationBoard.InstituteId,
                            CampusId = educationBoard.CampusId,
                            Status = educationBoard.Status,
                            StatusName = Formater.GetEnumValueDescription<Status>(educationBoard.Status)
                        };
                        educationBoardDetailsViewModels.Add(educationBoardDetailsViewModel);
                    }
                }
                response.ResponseObj = new
                {
                    data = educationBoardDetailsViewModels,
                    numberOfRow = count,
                    statusVal = TableDataProvider.GetAllStatusWithValue<Status, EducationBoard>(request.Content, "Status", token),
                    typeVal = TableDataProvider.GetAllStatusWithValue<BoardOrUniversityType, EducationBoard>(request.Content, "BoardOrUniversityType", token)
                };
            }
            catch (Exception e)
            {
                response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchDetails(RequestMessage requestObject,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(requestObject.Content);
                if (id > 0)
                {
                    EducationBoard educationBoard = await educationBoardRepository.GetAsync(id);

                    if (educationBoard != null)
                    {
                        EducationBoardDetailsViewModel educationBoardViewModel = new EducationBoardDetailsViewModel
                        {
                            Id = educationBoard.Id,
                            EducationBoardNo = educationBoard.EducationBoardNo,
                            BoardUniversityName = educationBoard.BoardUniversityName,
                            BoardOrUniversityType = educationBoard.BoardOrUniversityType,
                            Note = educationBoard.Note,
                            BoardOrUniversityTypeName = Formater.GetEnumValueDescription<BoardOrUniversityType>(educationBoard.BoardOrUniversityType),
                            ActionHistory = ServiceHelperHistoryDetector.GetHistory(educationBoard.ActionHistory, userRepository),
                            StatusName = Formater.GetEnumValueDescription<Status>(educationBoard.Status)
                        };
                        response.ResponseObj = educationBoardViewModel;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any Education Board";
                }
            }
            catch (Exception e)
            {
                response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }        
    }
}
