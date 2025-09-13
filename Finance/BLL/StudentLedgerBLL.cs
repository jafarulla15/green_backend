using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using CommonService.Functions;
using Newtonsoft.Json;

namespace Finance.BLL
{
    public class StudentLedgerBLL
    {
        private readonly IRepository<InitialValue> initialValueRepository;
        private readonly IRepository<InitialValueDetails> initialValueDeatilsRepository;

        public StudentLedgerBLL(IRepository<InitialValue> initialValueRepository, IRepository<InitialValueDetails> initialValueDeatilsRepository)
        {
            this.initialValueRepository = initialValueRepository;
            this.initialValueDeatilsRepository = initialValueDeatilsRepository;
        }
        public async Task<List<StudentLadgerViewModel>> GetStudentLedger(UserAuthorization token, RequestMessage request,
            ResponseMessage response, string accessToken)
        {
            List<StudentLadgerViewModel> studentLadgerViewModels = new List<StudentLadgerViewModel>();

            try
            {
                //Dining
                ReportingDataFromDiningViewModel diningData = await ApiHelper.ApiPostAsync<ReportingDataFromDiningViewModel>(request.Content, "DiningCommonOperation/studentLedgerData", accessToken);

                //Inventory
                ReportingDataFromInventoryViewModel inventoryData = await ApiHelper.ApiPostAsync<ReportingDataFromInventoryViewModel>(request.Content, "InventoryCommonOperation/studentLedgerData", accessToken);

                //Education
                ReportingDataFromEducationViewModel educationData = await ApiHelper.ApiPostAsync<ReportingDataFromEducationViewModel>(request.Content, "EducationCommonOperation/studentLedgerData", accessToken);

                if (educationData.StudentList != null)
                {
                    foreach (var student in educationData.StudentList)
                    {
                        List<InitialValue> initValues = await initialValueRepository.FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID
                            && x.Status == (byte)Status.Active && (x.InitialValueType == (byte)InitialValueType.Fee || x.InitialValueType == (byte)InitialValueType.DiningBill));
                        DiningBoarder diningBoarder = null;
                        if (diningData.DiningBoarderList != null)
                            diningBoarder = diningData.DiningBoarderList.Find(x => x.PersonId == student.Id);

                        List<InitialValueDetails> initialValuesDetails = new List<InitialValueDetails>();

                        foreach (InitialValue initialValue in initValues)
                        {
                            if (initialValue.InitialValueType == (byte)InitialValueType.Fee)
                            {
                                initialValuesDetails = await initialValueDeatilsRepository.FilterListAsync(x => x.InitialValueId == initialValue.Id && x.PersonId == student.Id);
                            }
                            else
                            {
                                if (diningBoarder != null)
                                {
                                    initialValuesDetails = await initialValueDeatilsRepository.FilterListAsync(x => x.InitialValueId == initialValue.Id && x.PersonId == diningBoarder.Id);
                                }
                            }
                        }
                        List<InventorySales> inventorySales = new List<InventorySales>();
                        List<InventoryCollection> inventoryCollections = new List<InventoryCollection>();
                        if (inventoryData != null)
                        {
                            if (inventoryData.InventorySalesList != null)
                                inventorySales = inventoryData.InventorySalesList.FindAll(x => x.CustomerId == student.Id);
                            if (inventoryCollections != null)
                                inventoryCollections = inventoryData.InventoryCollectionList.FindAll(x => x.CustomerId == student.Id);
                        }
                        List<FeeCollection> feeCollection = new List<FeeCollection>();
                        List<FeeDeduction> feeDeduction = new List<FeeDeduction>();
                        List<FeePayable> feePayable = new List<FeePayable>();
                        if (educationData != null)
                        {
                            if (educationData.FeeCollectionList != null)
                                feeCollection = educationData.FeeCollectionList.FindAll(x => x.StudentId == student.Id
                                   && x.Status == (byte)FeeCollectionStatus.Approved);
                            if (educationData.FeeDeductionList != null)
                                feeDeduction = educationData.FeeDeductionList.FindAll(x => x.StudentId == student.Id
                                  && x.Status == (byte)FeeDeductionStatus.Approved);
                            if (educationData.FeePayableList != null)
                                feePayable = educationData.FeePayableList.FindAll(x => x.StudentId == student.Id);
                        }
                        StudentLadgerViewModel studentLadgerViewModel = new StudentLadgerViewModel();
                        List<DiningBillCollection> diningBillCollections = new List<DiningBillCollection>();
                        List<DiningBillDetails> diningBillDetails = new List<DiningBillDetails>();
                        if (diningBoarder != null)
                        {
                            diningBillDetails = diningData.DiningBillDetailsList != null ? diningData.DiningBillDetailsList.FindAll(x => x.BoarderId == diningBoarder.Id) : null;
                            diningBillCollections = diningData.DiningBillCollectionList != null ? diningData.DiningBillCollectionList.FindAll(x => x.BoarderId == diningBoarder.Id) : null;
                        }
                        decimal PaidAmount = feeCollection.Count > 0 ? feeCollection.Where(x => x.StudentId == student.Id).Sum(x => x.Amount) : 0
                            + initialValuesDetails.Count > 0 ? (decimal)initialValuesDetails.Sum(x => x.PaidAmount) : 0
                            + diningBillCollections.Count > 0 ? diningBillCollections.Sum(x => x.Amount) : 0
                            + inventoryCollections.Count > 0 ? inventoryCollections.Sum(x => x.Amount) : 0
                            + feeDeduction.Count > 0 ? feeDeduction.Where(x => x.StudentId == student.Id).Sum(x => x.Amount) : 0;
                        decimal PayableAmount = feePayable.Count > 0 ? feePayable.Where(x => x.StudentId == student.Id).Sum(x => x.FeeAmount) : 0
                            + initialValuesDetails.Count > 0 ? (decimal)initialValuesDetails.Sum(x => x.RecieveAmount) : 0
                            + diningBillDetails.Count > 0 ? diningBillDetails.Sum(x => x.TotalBill) : 0
                            + inventorySales.Count > 0 ? inventorySales.Sum(x => x.TotalBill) : 0;
                        studentLadgerViewModel.Balance = PayableAmount - PaidAmount;
                        if (studentLadgerViewModel.Balance > 0)
                        {
                            studentLadgerViewModel.InstituteId = student.InstituteId;
                            studentLadgerViewModel.CampusId = student.CampusId;
                            studentLadgerViewModel.ClassName = educationData.ClassSettingDetailsList.Find(x => x.Id == student.ClassSettingId).ClassName;
                            studentLadgerViewModel.MobileNo = student.MobileNo;
                            studentLadgerViewModel.StudentId = student.Id;
                            studentLadgerViewModel.StudentNo = student.StudentNo;
                            studentLadgerViewModel.StudentNo = student.StudentNo;
                            studentLadgerViewModel.StudentName = student.StudentName;
                            studentLadgerViewModel.ClassRoll = student.ClassRoll;
                            studentLadgerViewModel.StatusName = Formater.GetEnumValueDescription<StudentStatus>(student.Status);
                            var basicInfo = JsonConvert.DeserializeObject<StudentBasicInfoJson>(student.BasicInfo);
                            studentLadgerViewModel.FathersName = basicInfo.FatherName;
                            var studentAddress = JsonConvert.DeserializeObject<StudentAddressJson>(student.BasicInfo);
                            Address address = new Address()
                            {
                                PresentVillageHouse = studentAddress.PresentVillageHouse,
                                PresentRoadBlockSector = studentAddress.PresentRoadBlockSector,
                                PresentPostCode = studentAddress.PresentPostCode
                            };
                            studentLadgerViewModel.Address = address;
                            studentLadgerViewModels.Add(studentLadgerViewModel);
                        }
                    }
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return studentLadgerViewModels;
        }
    }
}
