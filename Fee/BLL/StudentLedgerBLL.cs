using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using CommonService.Functions;
using Fee.Common;
using Newtonsoft.Json;

namespace Fee.BLL
{
    public class StudentLedgerBLL
    {
        private readonly IRepository<FeePayable> feePayableRepository;
        private readonly IRepository<FeeCollection> feeCollectionRepository;
        private readonly IRepository<FeeDeduction> feeDeductionRepository;

        public StudentLedgerBLL(IRepository<FeePayable> feePayableRepository, IRepository<FeeCollection> feeCollectionRepository,
            IRepository<FeeDeduction> feeDeductionRepository)
        {
            this.feePayableRepository = feePayableRepository;
            this.feeCollectionRepository = feeCollectionRepository;
            this.feeDeductionRepository = feeDeductionRepository;
        }
        public async Task<List<StudentLadgerViewModel>> GetStudentLedger(UserAuthorization token, RequestMessage request,
            ResponseMessage response, string accessToken)
        {
            List<StudentLadgerViewModel> studentLadgerViewModels = new List<StudentLadgerViewModel>();

            try
            {
                InstituteInfoViewModel model = JsonConvert.DeserializeObject<InstituteInfoViewModel>(request.Content);
                List<Student> students = await ApiHelper.ApiPostAsync<List<Student>>("0", "Student/search", accessToken);
                List<InitialValue> initialValues = await ApiHelper.ApiPostAsync<List<InitialValue>>("0", "InitialValue/search", accessToken);
                List<DiningBoarder> diningBoarders = await ApiHelper.ApiPostAsync<List<DiningBoarder>>("0", "DiningBoarder/search", accessToken);
                List<InitialValueDetails> iniValuesDetails = await ApiHelper.ApiPostAsync<List<InitialValueDetails>>("0", "InitialValue/initialDetails", accessToken);
                List<DiningBillDetails> diBillDetails = await ApiHelper.ApiPostAsync<List<DiningBillDetails>>("0", "DiningBillDetails/search", accessToken);
                List<DiningBillCollection> dBillCollections = await ApiHelper.ApiPostAsync<List<DiningBillCollection>>("0", "DiningBillCollection/search", accessToken);
                List<ClassSettingDetailsViewModel> classSettings = await ApiHelper.ApiPostAsync<List<ClassSettingDetailsViewModel>>("0", "ClassSetting/search", accessToken);
                List<InventorySales> inventorySales = await ApiHelper.ApiPostAsync<List<InventorySales>>("0", "InventorySales/search", accessToken);
                List<InventoryCollection> inventoryCollections = await ApiHelper.ApiPostAsync<List<InventoryCollection>>("0", "InventoryCollection/search", accessToken);
                foreach (var student in students)
                {
                    List<InitialValue> initValues = initialValues.FindAll(x => x.Status == (byte)Status.Active
                           && (x.InitialValueType == (byte)InitialValueType.Fee || x.InitialValueType == (byte)InitialValueType.DiningBill)
                           && x.InstituteId == token.InstituteID && x.CampusId == token.CampusID);
                    //List<InitialValue> initialValues = await initialValueRepository.FilterListAsync(x => x.Status == (byte)Status.Active
                    //       //&& x.Date.Date <= searchKeyToDate 
                    //       && (x.InitialValueType == (byte)InitialValueType.Fee || x.InitialValueType == (byte)InitialValueType.DiningBill)
                    //       && x.InstituteId == token.InstituteID && x.CampusId == token.CampusID);
                    DiningBoarder diningBoarder = diningBoarders.Find(x =>
                        x.DiningBoarderId == student.Id && x.BoarderTypeId == (byte)DiningBoarderType.Student);
                    //DiningBoarder diningBoarder = await diningBoarderRepository.FilterOneAsync(x =>
                    //    x.DiningBoarderId == Student.Id && x.BoarderTypeId == (byte)DiningBoarderType.Student);
                    List<InitialValueDetails> initialValuesDetails = new List<InitialValueDetails>();

                    foreach (InitialValue initialValue in initValues)
                    {
                        if (initialValue.InitialValueType == (byte)InitialValueType.Fee)
                        {
                            initialValuesDetails.AddRange(iniValuesDetails.FindAll(x => x.InitialValueId == initialValue.Id && x.PersonId == student.Id));
                        }
                        else
                        {
                            if (diningBoarder != null)
                            {
                                initialValuesDetails.AddRange(iniValuesDetails.FindAll(x => x.InitialValueId == initialValue.Id && x.PersonId == diningBoarder.Id));
                            }
                        }
                    }
                    inventorySales = inventorySales.FindAll(x =>
                        x.CustomerTypeId == (byte)InventoryCustormerType.Student && Convert.ToInt64(x.CustomerId) == student.Id);
                    //List<InventorySales> inventorySales = await inventorySalesRepository.FilterListAsync(x =>
                    //    x.CustomerType == (byte)InventoryCustormerType.Student && Convert.ToInt64(x.Customer) == Student.Id);
                    inventoryCollections = inventoryCollections.FindAll(x =>
                        x.CustomerTypeId == (byte)InventoryCustormerType.Student && Convert.ToInt64(x.CustomerId) == student.Id);
                    //List<InventoryCollection> inventoryCollections = await inventoryCollectionRepository.FilterListAsync(x =>
                    //    x.CustomerTypeId == (byte)InventoryCustormerType.Student && Convert.ToInt64(x.CustomerId) == Student.Id);

                    List<FeeCollection> feeCollection = await feeCollectionRepository.FilterListAsync(x => x.StudentId == student.Id
                        && x.Status == (byte)FeeCollectionStatus.Approved);
                    List<FeeDeduction> feeDeduction = await feeDeductionRepository.FilterListAsync(x => x.StudentId == student.Id
                        && x.Status == (byte)FeeDeductionStatus.Approved);
                    List<FeePayable> feePayables = await feePayableRepository.FilterListAsync(x => x.StudentId == student.Id);
                    StudentLadgerViewModel studentLadgerViewModel = new StudentLadgerViewModel();
                    List<DiningBillCollection> diningBillCollections = new List<DiningBillCollection>();
                    List<DiningBillDetails> diningBillDetails = new List<DiningBillDetails>();
                    //if (await decisionMakingBLL.IsShowDinningBillInStudentStatement(token) && diningBoarder != null)
                    if (diningBoarder != null)
                    {
                        diningBillDetails = diBillDetails.FindAll(x => x.BoarderId == diningBoarder.Id);
                        diningBillCollections = dBillCollections.FindAll(x => x.BoarderId == diningBoarder.Id);
                        //diningBillDetails = await diningBillDetailsRepository.FilterListAsync(x => x.BoarderId == diningBoarder.Id);
                        //diningBillCollections = await diningBillCollectionRepository.FilterListAsync(x => x.BoarderId == diningBoarder.Id);
                    }

                    decimal PaidAmount = feeCollection.Where(x => x.StudentId == student.Id).Sum(x => x.Amount)
                        + (decimal)initialValuesDetails.Sum(x => x.PaidAmount) + diningBillCollections.Sum(x => x.Amount)
                        + inventoryCollections.Sum(x => x.Amount) + feeDeduction.Where(x => x.StudentId == student.Id).Sum(x => x.Amount);
                    decimal PayableAmount = feePayables.Where(x => x.StudentId == student.Id).Sum(x => x.FeeAmount)
                        + (decimal)initialValuesDetails.Sum(x => x.RecieveAmount) + diningBillDetails.Sum(x => x.TotalBill)
                        + inventorySales.Sum(x => x.TotalBill);
                    studentLadgerViewModel.Balance = PayableAmount - PaidAmount;
                    if (studentLadgerViewModel.Balance > 0)
                    {
                        ClassSettingDetailsViewModel classSettingDetails = classSettings.Find(x => x.Id == student.ClassSettingId);

                        //ClassSetting classSetting = await classSettingRepository.GetAsync(Student.ClassSettingId);
                        studentLadgerViewModel.InstituteId = student.InstituteId;
                        studentLadgerViewModel.CampusId = student.CampusId;
                        studentLadgerViewModel.ClassName = classSettingDetails.ClassName;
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
            catch (Exception e)
            {
                // //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return studentLadgerViewModels;
        }
    }
}
