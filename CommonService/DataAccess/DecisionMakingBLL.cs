//using GreenLeafServiceHelper.EntityModels;
//using GreenLeafServiceHelper.Models;
//using GreenLeafServiceHelper.Repository;
//using GreenLeafServiceHelper.ViewModels;
//using Newtonsoft.Json;

//namespace CommonBLL
//{
//    public class DecisionMakingBLL
//    {
//        private readonly IRepository<DecisionMaking> decissionMakingRepository;
//        private readonly IRepository<User> userRepository;

//        public DecisionMakingBLL(IRepository<DecisionMaking> decissionMakingRepository,
//            IRepository<User> userRepository)
//        {
//            this.decissionMakingRepository = decissionMakingRepository;
//            this.userRepository = userRepository;
//        }
//        public async Task<ResponseMessage> CreateDecisionMaking(DecisionMakingViewModel model, ResponseMessage response,
//            UserAuthorization token)
//        {
//            try
//            {
//                if (model.Id > 0)
//                {
//                    DecisionMaking decisionMaking = await decissionMakingRepository.GetAsync(model.Id);
//                    if (decisionMaking != null)
//                    {
//                        decisionMaking.Decision = JsonConvert.SerializeObject(model.DecisionDetails);
//                        decisionMaking.CampusId = model.CampusId > 0 ? model.CampusId : token.CampusID;
//                        decisionMaking.InstituteId = model.InstituteId > 0 ? model.InstituteId : token.InstituteID;

//                        var result = await decissionMakingRepository.UpdateAsync(decisionMaking);
//                        response.ResponseObj = result;
//                        response.Message = "Decision Making Updated Successfully";
//                    }
//                }
//                else
//                {
//                    CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<DecisionMaking>
//                        (await decissionMakingRepository.GetAsync(), model.CampusId > 0 ? (long)model.CampusId : token.CampusID, model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID);

//                    if (model.DecisionDetails.Count() > 0)
//                    {
//                        DecisionMaking decisionMaking = new DecisionMaking()
//                        {
//                            Id = codeAndId.Id + 1,
//                            DecisionMakingNo = codeAndId.No,
//                            CampusId = model.CampusId > 0 ? model.CampusId : token.CampusID,
//                            InstituteId = model.InstituteId > 0 ? model.InstituteId : token.InstituteID,
//                            CapturedBy = token.UserID,
//                            CapturedDate = DateTime.UtcNow,
//                            Decision = JsonConvert.SerializeObject(model.DecisionDetails),
//                            Status = (byte)Status.Active
//                        };
//                        var result = await decissionMakingRepository.AddAsync(decisionMaking);
//                        response.ResponseObj = result;
//                        response.Message = "Decision Making Created Successfully";
//                    }
//                }
//            }
//            catch (Exception e)
//            {
//                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
//                response.Message = "Failed To Create Holiday Setting! Please try again...";
//            }
//            return response;
//        }
//        public async Task<ResponseMessage> searchDecisionMakingForTable(ResponseMessage response, UserAuthorization token, RequestMessage request)
//        {
//            try
//            {
//                (List<MessagePurchase> messagePurchases, long count) = TableDataProvider.GetTableData<MessagePurchase>(request.Content, token);
//                InstituteInfoViewModel model = JsonConvert.DeserializeObject<InstituteInfoViewModel>(request.Content);
//                List<DecisionMaking> decisionMakings = await DataController.GetDataList<DecisionMaking>(token, model);
//                List<DecisionMakingTableViewModel> decisionMakingTableViewModels = new List<DecisionMakingTableViewModel>();
//                foreach (var item in decisionMakings)
//                {
//                    DecisionMakingTableViewModel decisionMakingTableViewModel = new DecisionMakingTableViewModel()
//                    {
//                        Id = item.Id,
//                        DecisionMakingNo = item.DecisionMakingNo,
//                        NumberOfDecision = JsonConvert.DeserializeObject<List<DecisionDetails>>(item.Decision).Count,
//                        Status = item.Status,
//                        StatusName = Formater.GetEnumValueDescription<Status>(item.Status)
//                    };
//                    decisionMakingTableViewModels.Add(decisionMakingTableViewModel);
//                }
//                response.ResponseObj = new { data = decisionMakingTableViewModels, numberOfRow = count };
//            }
//            catch (Exception e)
//            {
//                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
//            }
//            return response;
//        }
//        public async Task<bool> IsLoggedinUserResponsilbleDecision(UserAuthorization token)
//        {
//            //DecisionMaking decisionMaking = null;
//            //decisionMaking = await decissionMakingRepository.FilterOneAsync(x =>
//            //        x.DecisionId == (byte)DecisionMakings.IsLoggedinUserResponsible && x.InstituteId == token.InstituteID
//            //        && x.CampusId == token.CampusID && x.Status == (byte)Status.Active);
//            //if(decisionMaking == null)
//            //{
//            //    decisionMaking = await decissionMakingRepository.FilterOneAsync(x =>
//            //        x.DecisionId == (byte)DecisionMakings.IsLoggedinUserResponsible && x.InstituteId == 0
//            //        && x.CampusId == 0 && x.Status == (byte)Status.Active);
//            //}
//            return /*decisionMaking != null ? decisionMaking.IsTrueOrFalse :*/ true;
//        }
//        public async Task<bool> IsShowDinningBillInStudentStatement(UserAuthorization token)
//        {
//            //DecisionMaking decisionMaking = await DataController.GetCampusDataIfHasElseInstituteData<DecisionMaking>(x =>
//            //x.Status == (byte)Status.Active && x.DecisionId == (byte)DecisionMakings.IsHideDinningBillFromStudentStatement, token);
//            return /*decisionMaking != null ? decisionMaking.IsTrueOrFalse :*/ true;
//        }
//        public async Task<ResponseMessage> SearchUserWithDecision(ResponseMessage response, UserAuthorization token)
//        {
//            try
//            {
//                //DecisionMaking decisionMaking = null;
//                //decisionMaking = await decissionMakingRepository.FilterOneAsync(x =>
//                //        x.DecisionId == (byte)DecisionMakings.IsLoggedinUserResponsible && x.InstituteId == token.InstituteID
//                //        && x.CampusId == token.CampusID && x.Status == (byte)Status.Active);
//                //if (decisionMaking == null)
//                //{
//                //    decisionMaking = await decissionMakingRepository.FilterOneAsync(x =>
//                //        x.DecisionId == (byte)DecisionMakings.IsLoggedinUserResponsible && x.InstituteId == 0
//                //        && x.CampusId == 0 && x.Status == (byte)Status.Active);
//                //}

//                //if (decisionMaking != null)
//                //{
//                //    if (decisionMaking.IsTrueOrFalse)
//                //    {
//                //        var user = await userRepository.GetAsync(token.UserID);

//                //        UserViewModel userViewModel = new UserViewModel
//                //        {
//                //            UserId = user.Id,
//                //            FullName = user.FullName
//                //        };
//                //        response.ResponseObj = userViewModel;
//                //        response.StatusCode = (byte)StatusCode.Success;
//                //    }
//                //    else
//                //    {
//                //        var users = await userRepository.GetAsync();
//                //        List<UserViewModel> userViewModels = new List<UserViewModel>();
//                //        foreach (var user in users)
//                //        {
//                //            UserViewModel userViewModel = new UserViewModel
//                //            {
//                //                UserId = user.Id,
//                //                FullName = user.FullName
//                //            };
//                //            userViewModels.Add(userViewModel);
//                //        }
//                //        response.ResponseObj = userViewModels;
//                //        response.StatusCode = (byte)StatusCode.Success;
//                //    }
//                //}
//                //else
//                //{
//                //    response.StatusCode = (byte)StatusCode.NotFound;
//                //    response.Message = "Not found any Decision Making";
//                //}
//            }
//            catch (Exception e)
//            {
//                response.StatusCode = (byte)StatusCode.Exception;
//            }
//            return response;
//        }
//        public async Task<ResponseMessage> SearchAllUserWithDecision(ResponseMessage response,
//            UserAuthorization token)
//        {
//            try
//            {
//                //DecisionMaking decisionMaking = null;
//                //decisionMaking = await decissionMakingRepository.FilterOneAsync(x =>
//                //        x.DecisionId == (byte)DecisionMakings.IsLoggedinUserResponsible && x.InstituteId == token.InstituteID
//                //        && x.CampusId == token.CampusID && x.Status == (byte)Status.Active);
//                //if (decisionMaking == null)
//                //{
//                //    decisionMaking = await decissionMakingRepository.FilterOneAsync(x =>
//                //        x.DecisionId == (byte)DecisionMakings.IsLoggedinUserResponsible && x.InstituteId == 0
//                //        && x.CampusId == 0 && x.Status == (byte)Status.Active);
//                //}

//                //CreateInternalTransferViewModel createInternalTransferViewModel = new CreateInternalTransferViewModel
//                //{
//                //    Decision = decisionMaking != null ? decisionMaking.IsTrueOrFalse : false,
//                //};
//                //if (createInternalTransferViewModel.Decision)
//                //{
//                //    var user = await userRepository.GetAsync(token.UserID);
//                //    createInternalTransferViewModel.UserId = user.Id;
//                //    createInternalTransferViewModel.UserName = user.FullName;
//                //}
//                //var userList = await DataController.GetDataList<User>(token);
//                //List<User> users = userList.FindAll(x => x.Status == (byte)Status.Active);
//                //List<UserViewModel> userViewModels = new List<UserViewModel>();
//                //foreach (var user in users)
//                //{
//                //    UserViewModel userViewModel = new UserViewModel
//                //    {
//                //        UserId = user.Id,
//                //        FullName = user.FullName
//                //    };
//                //    createInternalTransferViewModel.Users.Add(userViewModel);
//                //}
//                //response.ResponseObj = createInternalTransferViewModel;
//                //response.StatusCode = (byte)StatusCode.Success;
//            }
//            catch (Exception e)
//            {
//                response.StatusCode = (byte)StatusCode.Exception;
//            }
//            return response;
//        }
//        public async Task<ResponseMessage> searchDecisionMakingAddData(ResponseMessage response, UserAuthorization token,
//            RequestMessage requestMessage)
//        {
//            try
//            {
//                long id = JsonConvert.DeserializeObject<long>(requestMessage.Content);
//                List<Object> list = new List<object>();
//                if (id > 0)
//                {
//                    DecisionMaking decisionMaking = await decissionMakingRepository.GetAsync(id);
//                    if (decisionMaking != null && DataController.IsReturnable(decisionMaking, token))
//                    {
//                        foreach (var key in JsonConvert.DeserializeObject<List<DecisionDetails>>(decisionMaking.Decision))
//                        {
//                            list.Add(new
//                            {
//                                DecisionId = key.DecisionId,
//                                name = Formater.GetEnumValueDescription<DecisionMakings>(key.DecisionId),
//                                Decision = key.Decision
//                            });
//                        }
//                        response.ResponseObj = list;
//                    }
//                    else
//                    {
//                        response.Message = "Not found decision making setting";
//                        response.StatusCode = (byte)StatusCode.Failed;
//                    }
//                }
//                else
//                {
//                    DecisionMaking decisionMaking = await decissionMakingRepository.FilterOneAsync(x =>
//                        x.InstituteId == token.InstituteID && x.CampusId == token.CampusID);
//                    if (decisionMaking == null)
//                    {
//                        var keys = Enum.GetValues(typeof(DecisionMakings));
//                        foreach (var key in keys)
//                        {
//                            list.Add(new
//                            {
//                                DecisionId = (int)key,
//                                name = Formater.GetEnumValueDescription<DecisionMakings>((int)key),
//                                Decision = true
//                            });
//                        }
//                        response.ResponseObj = list;
//                    }
//                    else
//                    {
//                        response.Message = "You already have a decision making setting";
//                        response.StatusCode = (byte)StatusCode.Failed;
//                    }
//                }
//            }
//            catch (Exception e)
//            {

//            }
//            return response;
//        }
//    }
//}
