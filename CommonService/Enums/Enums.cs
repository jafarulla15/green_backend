using System.ComponentModel;

namespace CommonBLL
{
    public enum CitizenshipStatus
    {
        BIRTH = 1,
        PARENTAGE,
        MIGRATION,
        ATURALIZATION,
        OTHERS
    }
    public enum Gender
    {
        MALE = 1,
        FEMALE,
        OTHERS
    }
    public enum Religion
    {
        ISLAM = 1,
        CHRISTIANITY,
        HINDUISM,
        BUDDHISM,
        JAINISM,
        JUDAISM,
        SIKHISM,
        OTHERS
    }
    public enum ProfessionEnum
    {
        ACCOUNTANT = 1,
        ARTIST,
        BACHELOR,
        BANKER,
        BARBER,
        [Description("BARRISTER AT LAW")]
        BARRISTERATLAW,
        BLACKSMITH,
        BOATMAN,
        BUSINESSMAN,
        [Description("CHIEF JUSTICE")]
        CHIEFJUSTICE,
        CLEANER,
        CONTRACTOR,
        COOK,
        [Description("DEPENDENT ON DIPLOMAT")]
        DEPENDENTONDIPLOMAT,
        DOCTOR,
        DRIVER,
        ENGINEER,
        FARMER,
        FISHERMAN,
        [Description("GOVERNMENT SERVICE")]
        GOVERNMENTSERVICE,
        GUARD,
        [Description("HOUSE WIFE")]
        HOUSEWIFE,
        JOURNALIST,
        JUDGE,
        JUSTICE,
        LABOR,
        LAWYER,
        MECHANIC,
        [Description("MEMBER OF LOCAL GOVERNMENT")]
        MEMBEROFLOCALGOVERNMENT,
        [Description("MEMBER OF PARLIAMENT")]
        MEMBEROFPARLIAMENT,
        [Description("MERCHANT MARINE OFFICER")]
        MERCHANTMARINEOFFICER,
        MINISTER,
        NURSE,
        PAINTER,
        POLITICIAN,
        PORTER,
        POTTER,
        PRESIDENT,
        [Description("PRIME MINISTER")]
        PRIMEMINISTER,
        [Description("PRIVATE SERVICE")]
        PRIVATESERVICE,
        [Description("RETIRED (GOVERNMENT SERVICE)")]
        RETIREDGOVERNMENTSERVICE,
        [Description("RETIRED (PRIVATE SERVICE)")]
        RETIREDPRIVATESERVICE,
        [Description("RETIRED TECHNOCRAT")]
        RETIREDTECHNOCRAT,
        SALESMAN,
        [Description("SATUARY BODY")]
        SATUARYBODY,
        [Description("SEMI GOVERNMENT SERVICE")]
        SEMIGOVERNMENTSERVICE,
        SPEAKER,
        STUDENT,
        SWEEPER,
        TAILOR,
        TEACHER,
        UNEMPLOYED,
        WASHERMAN,
        OTHERS,
        [Description("NOT APPLICABLE")]
        NOTAPPLICABLE
    }
    public enum BloodGroup
    {
        [Description("O+")]
        OPositive = 1,
        [Description("O-")]
        ONegative,
        [Description("A+")]
        APositive,
        [Description("A-")]
        ANegative,
        [Description("B+")]
        BPositive,
        [Description("B-")]
        BNegative,
        [Description("AB+")]
        ABPositive,
        [Description("AB-")]
        ABNegative
    }
    public enum ApplicationStatus
    {
        Drafted = 1,
        Saved = 2,
        Submitted = 3,
        Forwarded = 4,
        Approved = 5,
        Rejected = 6,
        Imported = 7
    }
    public enum StatusCode
    {
        Success = 1,
        Failed,
        Exception,
        [Description("Not-Found")]
        NotFound,
        Unauthorized,
        ServerError
    }
    public enum LeaveApplicationStatus
    {
        Drafted = 1,
        Applied,
        Cancelled,
        Forwarded,
        Rejected,
        Approved
    }
    public enum Status
    {
        Active = 1,
        InActive = 2,
        Delete = 3
    }
    public enum HostelType
    {
        Man = 1,
        Woman = 2
    }
    public enum HotelType
    {
        [Description("One Star")]
        OneStar = 1,
        [Description("Two Star")]
        TwoStar = 2,
        [Description("Three Star")]
        ThreeStar = 3,
        [Description("Four Star")]
        FourStar = 4,
        [Description("Five Star")]
        FiveStar = 5,
    }
    public enum BedType
    {
        Single = 1,
        Duble = 2,
        Ward = 3,
        Suite = 4
    }
    public enum RoomType
    {
        AC = 1,
        Non_AC = 2,
    }
    public enum DiningBillStatus
    {
        Declared = 1,
        Generated
    }
    public enum ApplicableType
    {
        Once = 1,
        Yearly,
        [Description("Half Yearly")]
        Halfyearly,
        [Description("Tri-Annually")]
        TriAnnually,
        Quarterly,
        Monthly,
        Weekly,
        Daily,
        [Description("Working Day")]
        WorkingDay,
        [Description("In Specific Month")]
        InSpecificMonth,
        [Description("Specific Date")]
        SpecificDate,
        AcademicYearly
    }
    public enum ExamApplicableType
    {
        Daily = 1,
        Weekly,
        Monthly,
        [Description("In Specific Month")]
        InSpecificMonth
    }
    public enum LoginStatus
    {
        [Description("Logged In")]
        LoggedIn = 1,
        [Description("Logged Out")]
        LoggedOut
    }
    public enum Actions
    {
        Insert = 1,
        Update,
        Delete,
        Search
    }

    public enum LogType
    {
        [Description("System Log")]
        SystemLog
    }
    public enum Module
    {
        Web
    }
    public enum ExpenseType
    {
        [Description("General Expense")]
        GeneralExpense = 1,
        [Description("Fixed Expense")]
        FixedExpense,
        [Description("Purchase Goods")]
        PurchaseGoods,
        [Description("Project Expense")]
        ProjectExpense,
        [Description("Salary Payment")]
        SalaryPayment,
        [Description("Dining Expense")]
        DiningExpense,
        DonationDistribution
    }
    public enum DiningProductUint
    {
        KG = 1,
        Pc,
        Packet
    }
    public enum FeeCollectionStatus
    {
        Requested = 1,
        Approved,
        Rejected
    }
    public enum FeeDeductionStatus
    {
        Requested = 1,
        Approved,
        Rejected
    }
    public enum InitialValueTransactionStatus
    {
        Requested = 1,
        Approved,
        Rejected
    }
    public enum PaymentMode
    {
        Cash = 1,
        [Description("VISA Card")]
        VISACard = 7,
        [Description("Master Card")]
        MasterCard = 8,
        [Description("Mobile Banking")]
        MobileBanking = 6,
        [Description("Internet Banking")]
        InternetBanking = 9,
        [Description("Cash Cheque")]
        CashCheque = 3,
        [Description("Account Payee Cheque")]
        AccountPayeeCheque = 4,
        [Description("Deposite To Bank")]
        DepositeToBank = 5,
        Due = 2
    }
    public enum MobileBankingType
    {
        bKash = 1,
        mCash,
        uCash,
        Rocket
    }
    public enum MobileBankingAccType
    {
        Personal = 1,
        Agent,
        Merchant
    }
    public enum BankAccountType
    {
        [Description("Savings Account")]
        Savings = 1,
        [Description("Current Account")]
        Current = 2,
        [Description("Cash Credit CC")]
        CashCredit = 3
    }
    public enum AccountTransectionType
    {
        Debit = 1,
        Credit
    }
    public enum StudentStatus
    {
        Drafted = 1,
        Saved,
        Submitted,
        Forwarded,
        Approved,
        Rejected,
        Imported,
        Student,
        Terminated,
        Passed,
        Transfered,
        Expelled
    }
    public enum EmployeeStatus
    {
        Drafted = 1,
        Saved,
        Submitted,
        Cancelled,
        Forwarded,
        Approved,
        Suspended,
        Terminated,
        Rejected
    }
    public enum ExpenseVoucherStatus
    {
        Created = 1,
        Initialized,
        Locked,
        Saved,
        Submitted,
        Cancelled,
        Audited,
        Rejected,
        Approved
    }
    public enum TransferStatus
    {
        Saved = 1,
        Requested,
        Rejected,
        Approved,
        Cancelled
    }
    public enum DonationAllocationStatus
    {
        Saved = 1,
        Requested,
        Cancelled,
        Forwarded,
        Rejected,
        Approved
    }
    public enum TransferMode
    {
        [Description("Cash Deposit")]
        CashDeposit = 1,
        [Description("Cheque Withdraw")]
        ChequeWithdraw,
        [Description("Romte Transfer")]
        RomteTransfer,//Transfer one account to another account
        [Description("Remote Collection")]
        RemoteCollection //When fee collection and deposited to bank or mobile banking
    }
    public enum TransferFromForm
    {
        [Description("Fee Collection")]
        FeeCollection = 1,
        [Description("External Transfer")]
        ExternalTransfer,
        [Description("Bank Transfer")]
        BankTransfer,
        [Description("Donation Collection")]
        DonationCollection,
        [Description("SW Donation Distribution")]
        SwDonationDistribution,
        [Description("Expense Voucher")]
        ExpenseVoucher,
        InitialValue,
        [Description("Mobile Bank Transfer")]
        MobileBankingTranfer,
        [Description("Inventory Collection")]
        InventoryCollection,
        [Description("Inventory Payment")]
        InventoryPayment
    }
    public enum RequestConfirmation
    {
        Pending = 1,
        Expired,
        Confirmed
    }
    public enum DecisionMakings
    {
        [Description("Is logedin user responsible?")]
        IsLoggedinUserResponsible = 1,
        [Description("Is Applicant Approve Manually?")]
        IsApplicantApproveManually,
        [Description("Is Student Pass by Examination?")]
        IsStudentPassByExamination,
        [Description("Is Employee Approve Manually?")]
        IsEmployeeApproveManually,
        [Description("Is Hide Dinning Bill from Student Statement?")]
        IsHideDinningBillFromStudentStatement,
        [Description("Is Taking Class Attendance with Date And Period?")]
        IsTakingClassAttendanceWithDateAndPeriod,
        [Description("Can Employee Apply For Leave Application Without Aquiring Leave?")]
        CanEmployeeApplyForLeaveApplicationWithoutAquiringLeave,
        [Description("Will Period Be Created For Classes")]
        IsPeriodWillBeCreateForClasses,
        [Description("Is Student Can Only Pass Next Class With Changing Academic Year?")]
        IsStudentCanOnlyPassNextClassWithChangingAcademicYear,
        [Description("Is Student Ledger Shown For Student Who Has Due Amount?")]
        IsStudentLedgerShownForDueStudent,
        [Description("Is Expense Voucher Submitable With Multiple Employee?")]
        IsExpenseVoucherSubmitableWithMultipleEmployee,
        [Description("Is Syndicate Member Approve Manually?")]
        IsSyndicateMemberApproveManually,
        //the opposite of this decision is 100%
        [Description("Is Agenda Desicion Approve With Majority?")]
        IsAgendaDesicionApproveWithMajority,
        [Description("Is Show All Fee's in Fee Collection Form Though There Is No Due?")]
        IsShowAllFeeInFeeCollectionFormThoughThereIsNoDue
    }
    public enum InstituteType
    {
        Primary = 1,
        Secondary,
        [Description("Higher Secondary")]
        HigherSecondary,
        Graduate,
        [Description("Post Graduate")]
        PostGraduate
    }
    public enum PersonType
    {
        Student = 1,
        Employee = 2,
        Guardian = 3,
        NonEmployee = 4
    }
    public enum UserAccessType
    {
        [Description("Super Admin")]
        SuperAdmin = 1,
        [Description("Institute Admin")]
        InstituteAdmin,
        [Description("Campus Admin")]
        CampusAdmin,
        [Description("Faculty Admin")]
        FacultyAdmin,
        [Description("Department Admin")]
        DepartmentAdmin,
        Admin
    }
    public enum PayScaleGrade
    {
        Grade01 = 1,
        Grade02,
        Grade03,
        Grade04,
        Grade05,
        Grade06,
        Grade07,
        Grade08,
        Grade09,
        Grade10,
        Grade11,
        Grade12,
        Grade13,
        Grade14,
        Grade15,
        Grade16,
        Grade17,
        Grade18,
        Grade19,
        Grade20,
    }
    public enum EmployeeSalaryType
    {
        [Description("Pay-scale Holder")]
        PayscaleHolder = 1,
        [Description("Contract Based")]
        ContractBased,
        Hourly
    }
    public enum Relationship
    {
        Aunt = 1,
        Brother,
        [Description("Brother-In-Law")]
        BrotherInLaw,
        [Description("Business Partner")]
        BusinessPartner,
        Colleague,
        Cousin,
        Daughter,
        [Description("Daughter-In-Law")]
        DaughterInLaw,
        Employer,
        Father,
        [Description("Father-In-Law")]
        FatherInLaw,
        Friend,
        Grandfather,
        Grandmother,
        Grandson,
        Mother,
        [Description("Mother-In-Law")]
        MotherInLaw,
        Nephew,
        Niece,
        Others,
        Sister,
        [Description("Sister-In-Law")]
        SisterInLaw,
        Son,
        [Description("Son-In-Law")]
        SonInLaw,
        Spouse,
        Uncle
    }
    public enum ClassRoutineStatus
    {
        Drafted = 1,
        Published
    }
    public enum CommonData
    {
        lstNationalities = 1,
        lstCountries,
        lstDivisions,
        lstDistricts,
        lstUpazilas,
        lstPostOffices,
        lstCampuses,
        lstProfessions,
        lstMonthlyIncomes,
        lstRelationShips,
        lstAcademicYears,
        lstShiftSection,
        lstClassGroups,
        lstClassNames,
        lstClassSetting,
        lstClassSubjects,
        lstEducationBoards,
        lstAcademicInstitutes,
        lstInstitute,
        lstEmployeeDesignations,
        lstSubjects,
        lstClassPeriod,
        lstTeachers,
        lstExamName,
        lstHolidayName,
        lstEmployeeType,
        lstPrevEduQualClassSetting,
        lstClassSettingDetails
    }
    public enum FeeTypes
    {
        [Description("Application Fee")]
        ApplicationFee = 1,
        [Description("Admission Test Fee")]
        AdmissionTestFee,
        [Description("Admission Fee")]
        AdmissionFee,
        [Description("Session Fee")]
        SessionFee
    }
    public enum FeeType
    {
        Collection = 1,
        Deduction,
        Addition
    }
    public enum DonationType
    {
        [Description("General Donation")]
        GeneralDonation = 1,
        [Description("Student Welfare")]
        StudentWelfare
    }
    public enum AttendanceType
    {
        Present = 1,
        [Description("Not-Present")]
        NotPresent = 2
    }
    public enum AttendanceStatus
    {
        Present = 1,
        Late = 2,
        Absent = 3,
        Leave = 4,
        Overday = 5,
        Early = 6,
        [Description("Late-Early")]
        LateEarly = 7
    }
    public enum StudentAttendanceStatus
    {
        Present = 1,
        [Description("Not-Present")]
        NotPresent,
        Absent,
        Leave
    }
    public enum DayType
    {
        [Description("Working Day")]
        WorkingDay = 1,
        Weekend,
        [Description("Government Holiday")]
        GovernmentHoliday,
        [Description("National Holiday")]
        NationalHoliday,
        [Description("Internal Holiday")]
        InternalHoliday
    }
    public enum ExamType
    {
        Written = 1,
        MCQ,
        InCourse,
        Tutorial,
        VIVA
    }
    public enum ExaminerEnum
    {
        Employee = 2,
        [Description("Non Employee")]
        NonEmployee = 4
    }
    public enum ExaminerType
    {
        [Description("First Examiner")]
        FirstExaminer = 1,
        [Description("Second Examiner")]
        SecondExaminer,
        [Description("Third Examiner")]
        ThirdExaminer
    }
    public enum MonthsOfYear
    {
        January = 1,
        February,
        Macrh,
        April,
        May,
        June,
        July,
        August,
        September,
        October,
        November,
        December
    }
    public enum DaysOfWeek
    {
        Saturday = 1,
        Sunday,
        Monday,
        Tuesday,
        Wednesday,
        Thursday,
        Friday
    }
    public enum DiningStockAdjustmentStatus
    {
        Created = 1,
        Running,
        Closed
    }
    public enum DiningStockManageStatus
    {
        Created = 1,
        Running,
        Closed,
        Deducted
    }
    public enum Months
    {
        January = 1,
        February,
        March,
        April,
        May,
        June,
        July,
        August,
        September,
        October,
        November,
        December
    }
    public enum ShorthMonths
    {
        Jan = 1,
        Feb,
        Mar,
        Apr,
        May,
        Jun,
        Jul,
        Aug,
        Sep,
        Oct,
        Nov,
        Dec
    }
    public enum DiningMealNumber
    {
        M0 = 1,
        M1,
        M2,
        M3,
        M4,
        M5,
        M6,
        M7,
        M8,
        M9
    }
    public enum Result
    {
        [Description("First Class")]
        FirstClass = 1,
        [Description("Second Class")]
        SecondClass,
        [Description("Third Class")]
        ThirdClass,
        CGPA
    }
    public enum GpaScale
    {
        Scale_5 = 1,
        Scale_4
    }
    public enum ExamResultState
    {
        Absent = 1,
        Pass,
        Fail
    }
    public enum InitialValueType
    {
        [Description("Internal Transfer")]
        InternalTransfer = 1,
        [Description("External Transfer")]
        ExternalTransfer,
        [Description("Bank Transfer")]
        BankTransfer,
        [Description("Mobile Banking Transfer")]
        MobileBankingTransfer,
        Fee,
        [Description("Dining Bill")]
        DiningBill,
        Donation,
        [Description("Salary Payment")]
        SalaryPayment,
        [Description("Allowance Payment")]
        AllowancePayment
    }
    public enum Reports
    {
        [Description("Admission Application")]
        AdmissionApplication = 1,
        Admission,
        [Description("Fee Collection")]
        FeeCollection,
        [Description("Student Statement")]
        StudentStatement
    }
    public enum CodeGenerateName
    {
        [Description("Academic Institute")]
        AcademicInstitute = 1,
        [Description("Academic Year")]
        AcademicYear,
        Applicant,
        [Description("Applicant Document")]
        ApplicantDocument,
        [Description("Bank Account")]
        BankAccount,
        [Description("Bank Transfer")]
        BankTransfer,
        [Description("Biometric Attendance")]
        BiometricAttendance,
        [Description("Class Group")]
        ClassGroup,
        [Description("Class Name")]
        ClassName,
        [Description("Class Period")]
        ClassPeriod,
        [Description("Class Routine")]
        ClassRoutine,
        [Description("Class Subject")]
        ClassSubject,
        [Description("Code Generate")]
        CodeGenerate,
        [Description("Decision Making")]
        DecisionMaking,
        Designation,
        [Description("Dining Bill")]
        DiningBill,
        [Description("Dining Bill Collection")]
        DiningBillCollection,
        [Description("Dining Boarder")]
        DiningBoarder,
        [Description("Dining Expense")]
        DiningExpense,
        [Description("Dining Meal")]
        DiningMeal,
        [Description("Dining Meal Manage")]
        DiningMealManage,
        [Description("Dining Stock Adjustment")]
        DiningStockAdjustment,
        [Description("Dining Stock Manage")]
        DiningStockManage,
        [Description("Stock Product")]
        StockProduct,
        [Description("Donation Allocation")]
        DonationAllocation,
        [Description("Donation Candidate")]
        DonationCandidate,
        [Description("Donation Collection")]
        DonationCollection,
        [Description("Donation Distribution")]
        DonationDistribution,
        [Description("Donation Head")]
        DonationHead,
        [Description("Donation Payable")]
        DonationPayable,
        [Description("Donation Setting")]
        DonationSetting,
        Donor,
        [Description("Education Board")]
        EducationBoard,
        Employee,
        [Description("Employee Acquired Leave")]
        EmployeeAcquiredLeave,
        [Description("Employee Acquired Leave Name")]
        EmployeeAcquiredLeaveName,
        [Description("Employee Acquired Leave Setting")]
        EmployeeAcquiredLeaveSetting,
        [Description("Employee Address")]
        EmployeeAddress,
        [Description("Employee Allowance Name")]
        EmployeeAllowanceName,
        [Description("Employee Allowance Payable")]
        EmployeeAllowancePayable,
        [Description("Employee Allowance Setting")]
        EmployeeAllowanceSetting,
        [Description("Employee Attendance")]
        EmployeeAttendance,
        [Description("Employee Availed Leave")]
        EmployeeAvailedLeave,
        [Description("Employee Basic Info")]
        EmployeeBasicInfo,
        [Description("Employee Bio-Metric Attendence")]
        EmployeeBioMetric,
        [Description("Employee Document")]
        EmployeeDocument,
        [Description("Employee Education Qualification")]
        EmployeeEduQual,
        [Description("Employee Leave Application")]
        EmployeeLeaveApplication,
        [Description("Employee Pay Scale")]
        EmployeePayScale,
        [Description("Employee Provident Fund")]
        EmployeeProvidentFund,
        [Description("Employee Provident Fund Name")]
        EmployeeProvidentFundName,
        [Description("Employee Provident Fund Setting")]
        EmployeeProvidentFundSetting,
        [Description("Employee Salary Allowance Payment")]
        EmployeeSalaryAllowancePayment,
        [Description("")]
        EmployeeSalaryPayable,
        [Description("Employee Salary Setting")]
        EmployeeSalarySetting,
        [Description("Exam Applicable")]
        ExamApplicable,
        Examiner,
        [Description("Examine Setting")]
        ExamineSetting,
        ExamName,
        [Description("Exam Obtained Mark")]
        ExamObtainedMark,
        [Description("Exam Routine")]
        ExamRoutine,
        [Description("Exam Setting")]
        ExamSetting,
        [Description("Expense Head")]
        ExpenseHead,
        [Description("Expense Voucher")]
        ExpenseVoucher,
        [Description("External Person")]
        ExternalPerson,
        [Description("External Transfer")]
        ExternalTransfer,
        Fees,
        [Description("Fee Collection")]
        FeeCollection,
        [Description("Fee Waiver")]
        FeeDeduction,
        [Description("Fee Payable")]
        FeePayable,
        [Description("Fee Setting")]
        FeeSetting,
        [Description("Fee Specific Date")]
        FeeSpecificDate,
        [Description("Fixed Expense")]
        FixedExpense,
        [Description("Fixed Expense Payable")]
        FixedExpensePayable,
        [Description("Fixed Expense Setting")]
        FixedExpenseSetting,
        [Description("General Expense")]
        GeneralExpense,
        [Description("Holiday Name")]
        HolidayName,
        [Description("Holiday Setting")]
        HolidaySetting,
        [Description("Initial Value")]
        InitialValue,
        [Description("Internal Transfer")]
        InternalTransfer,
        [Description("Login Info")]
        LoginInfo,
        [Description("Merp Payment")]
        MerpPayment,
        [Description("Mobile Banking Account")]
        MobileBankingAccount,
        [Description("Mobile Banking Transfer")]
        MobileBankingTransfer,
        [Description("Monthly Income")]
        MonthlyIncome,
        [Description("Password Change Request")]
        PasswordChangeRequest,
        Profession,
        [Description("Purchased Product")]
        PurchasedProduct,
        [Description("Purchase Good")]
        PurchaseGood,
        [Description("Relation Ship")]
        RelationShip,
        Report,
        [Description("Report Template")]
        ReportTemplate,
        [Description("Service Provider")]
        ServiceProviders,
        [Description("Shift Section")]
        ShiftSection,
        Student,
        [Description("Student Address")]
        StudentAddress,
        [Description("Student Attendance")]
        StudentAttendance,
        [Description("Student Basic Info")]
        StudentBasicInfo,
        [Description("Student Document")]
        StudentDocument,
        [Description("Student Previous Education Qualification")]
        StudentPrevEduQual,
        Subject,
        [Description("Student Welfare Donation Allocation Payable")]
        SwAllocationPayable,
        User,
        [Description("User Role Manage")]
        UserRoleManage,
        [Description("User Create Request")]
        UserCreateRequest,
        [Description("User Details")]
        UserDetails,
        [Description("User Role Distribution")]
        UserRoleDistribution,
        [Description("User Role")]
        UserRole,
        [Description("Supplier Company")]
        SupplierCompany,
        [Description("Dining Meal Attendance")]
        DiningMealAttendance,
        [Description("EmployeeType Type")]
        EmployeeType,
        [Description("Message Setting")]
        MessageSetting,
        [Description("Message Api Setting")]
        MessageApiSetting,
        [Description("Message Purchase")]
        MessagePurchase,
        [Description("Class Setting")]
        ClassSetting,
        [Description("Inventory Product")]
        InventoryProduct,
        [Description("Inventory Product Item")]
        InventoryProductItem,
        [Description("Inventory Purchase")]
        InventoryPurchase,
        [Description("Inventory Sales")]
        InventorySales,
        [Description("Inventory Collection")]
        InventoryCollection,
        [Description("Inventory Payment")]
        InventoryPayment,
        [Description("Syndicate Member")]
        SyndicateMember,
        [Description("Syndicate Election")]
        SyndicateElection,
        [Description("Syndicate Board Session")]
        SyndicateBoardSession,
        [Description("Syndicate Meeting")]
        SyndicateMeeting,
        [Description("Exam Question")]
        ExamQuestion,
        [Description("Inventory Category")]
        InventoryCategory,
        [Description("Inventory Manufacturer")]
        InventoryManufacturer,
        Warehouse,
        [Description("Member Designation")]
        MemberDesignation,
        [Description("Hostel Name")]
        HostelName,
        [Description("Hostel Boarder")]
        HostelBoarder,
        [Description("Hostel Seat Allocation And Vacant")]
        HostelSeatAllocationAndVacant,
        [Description("Examine Committee")]
        ExamineCommittee,
        [Description("Exam Schedule")]
        ExamSchedule,
        [Description("Library Book")]
        LibraryBook,
        [Description("Book Category")]
        BookCategory,
        [Description("Library Member")]
        LibraryMember,
        [Description("Library Book Issue")]
        LibraryBookIssue,
        Student2,
        Syllabus,
        [Description("Class Work And Home Work")]
        ClassWorkAndHomeWork,
        [Description("Employee Leave Application Setting")]
        EmployeeLeaveApplicationSetting,
        [Description("Student Leave Application Setting")]
        StudentLeaveApplicationSetting,
        [Description("Student Leave Application")]
        StudentLeaveApplication,
        [Description("Initial Value Transaction")]
        InitialValueTransaction,
        [Description("Non Employee")]
        NonEmployee,
        StudentGurdian,
        Visitors,
        [Description("Biometric Device")]
        BiometricDevice,
        [Description("Employee Attendance Time Schedule")]
        EmployeeAttendanceTimeSchedule,
        [Description("Employee Biometric")]
        EmployeeBiometric,
        [Description("Visitor Appointment")]
        VisitorAppointment,
        [Description("Biometric Log")]
        BiometricLog,
        [Description("Biometric Info")]
        BiometricInfo,
        [Description("Hotel Name")]
        HotelName,
        [Description("Hotel Floor")]
        HotelFloor,
        [Description("Hotel Room")]
        HotelRoom,
        [Description("Hotel Seat")]
        HotelSeat,
        [Description("Hotel Agent")]
        HotelAgent,
        [Description("Hotel Reservation")]
        HotelReservation,
        Unit,
        [Description("Unit Conversion")]
        UnitConversion,
        Supplier,
        [Description("Purchase Return")]
        PurchaseReturn,
        [Description("Inventory Customer")]
        InventoryCustomer,
        Vendor,
        [Description("Sales Return")]
        SalesReturn,
        [Description("Warehouse Transfer")]
        WarehouseTransfer,
        [Description("Warehouse Adjustment")]
        WarehouseAdjustment,
        [Description("Stock Adjustment Type")]
        StockAdjustmentType,
        [Description("Stock Adjustment")]
        StockAdjustment,
        [Description("Biometric Device Communication")]
        BiometricDeviceCommunication,
        [Description("Inventory Price Setting")]
        InventoryPriceSetting,
        [Description("Payment Installment")]
        PaymentInstallment
    }
    public enum ExternalType
    {
        [Description("External Person")]
        ExternalPerson = 1,
        [Description("Suplier Company")]
        SuplierCompany
    }
    public enum StockProductType
    {
        [Description("Dining Stock Product")]
        DiningStockProduct = 1,
        [Description("General Stock Product")]
        GeneralStockProduct,
        [Description("Purchased Product")]
        PurchasedProduct
    }
    public enum DiningMealStatus
    {
        Taken = 1,
        Locked
    }
    public enum InventoryCustormerType
    {
        Employee = 1,
        Student,
        External
    }
    public enum SalesMode
    {
        Paid = 1,
        Partial,
        Due
    }
    public enum SalesStatus
    {
        Drafted = 1,
        Orderd,
        Accepted,
        Sold,
        Transported,
        Delivered,
        Canceled,
        Rejected
    }
    public enum PurchaseStatus
    {
        Saved = 1,
        Orderd,
        Canceled,
        Purchased,
        Received,
        Rejected
    }
    public enum SalesReturnStatus
    {
        Created = 1,
        Requested,
        Returned,
        Received,
        Cancelled,
        Rejected
    }
    public enum PurchaseReturnStatus
    {
        Created = 1,
        Requested,
        Returned,
        Delivered,
        Cancelled,
        Rejected
    }
    public enum CollectionStatus
    {
        Requested = 1,
        Approved,
        Rejected
    }
    public enum PaymentStatus
    {
        Requested = 1,
        Approved,
        Rejected
    }
    public enum CustomerType
    {
        Customer = 1,
        Vendor,
        External
    }
    public enum ProductType
    {
        [Description("Sales Product")]
        SalesProduct = 1,
        [Description("Raw Prodcut")]
        RawProdcut = 2,
        Both = 3
    }
    public enum StockStatementDataType
    {
        PurchaseItem = 1,
        PurchaeReturnItem,
        SalesItem,
        SalesReturnItem
    }
    public enum CollectionMode
    {
        Cash = 1,
        CashCheque,
        AccountPayeeCheque,
        DepositeToBank,
        MobileBanking,
        VISACard,
        MasterCard,
        Online
    }
    public enum SupplierLedgerDataType
    {
        Purchase = 1,
        PurchaeReturn,
        Payment
    }
    public enum PriorityCode
    {
        First = 1,
        Second,
        Third,
        Fourth,
        Fifth,
        Seventh,
        Eighth,
        Nineth,
        Tenth
    }
    public enum AttributeFormatType
    {
        Selectable = 1,
        Formated = 2,
        Plan = 3
    }
    public enum ExamObtainedMarkStatus
    {
        Drafted = 1,
        Saved,
        Interval,
        Submitted,
        Cancelled,
        Forwarded,
        Approved,
        Rejected,
        Published
    }
    public enum ExamineSettingStatus
    {
        Saved = 1,
        Submitted,
        Cancelled,
        Forwarded,
        Rejected,
        Approved
    }
    public enum ExamineCommitteeStatus
    {
        Saved = 1,
        Submitted,
        Cancelled,
        Forwarded,
        Rejected,
        Approved,
        Completed
    }
    public enum ExamineCommitteeDesignation
    {
        Chairman = 1,
        Member
    }
    public enum ExamQuestionStatus
    {
        Saved = 1,
        Submitted,
        Cancelled,
        Moderated,
        Rejected,
        Published
    }
    public enum ExamSettingStatus
    {
        Saved = 1,
        Submitted,
        Cancelled,
        Forwarded,
        Rejected,
        Approved
    }
    public enum ExamSubjectSchedule
    {
        Running = 1,
        Completed,
        Withheld,
        ReScheduled
    }
    public enum ExamScheduleStatus
    {
        Saved = 1,
        Submitted,
        Cancelled,
        Forwared,
        Rejected,
        Declared
    }
    public enum FeeSettingStatus
    {
        Saved = 1,
        Submitted,
        Cancelled,
        Forwarded,
        Rejected,
        Approved,
        Closed
    }
    public enum FeePaybleStatus
    {
        Active = 1,
        Inactive,
        Requested,
        Cancelled,
        Forwarded,
        Approved,
        Rejected
    }
    public enum SyllabusStatus
    {
        Drafted = 1,
        Saved,
        Submitted,
        Cancelled,
        Forwarded,
        Rejected,
        Approved
    }
    public enum SalarySettingStatus
    {
        Saved = 1,
        Submitted,
        Cancelled,
        Forwarded,
        Rejected,
        Approved,
        Closed
    }
    public enum SalarySettingType
    {
        New = 1,
        Increment,
        Decrement
    }
    public enum StatementDataType
    {
        InitialValue = 1,
        FeePayable,
        FeeCollection,
        DiningBill,
        DiningBillCollection,
        InventoryCollection,
        InventorySales
    }
    public enum PersonalLedgerDataType
    {
        InitialValue = 1,
        BankTransfer,
        MobileBankingTransfer,
        InternalTransfer,
        ExternalTransfer,
        DiningBillCollection,
        DonationCollection,
        FeeCollection,
        ExpenseVoucher
    }
    public enum ExaminerStatus
    {
        Saved = 1,
        Submitted,
        Cancelled,
        Forwarded,
        Rejected,
        Approved,
        Active,
        Inactive
    }
    public enum LeaveApplicationSettingStatus
    {
        Saved = 1,
        Submitted,
        Cancelled,
        Forwarded,
        Rejected,
        Approved
    }
    public enum SyndicateMemberStatus
    {
        Saved = 1,
        Submitted,
        Cancelled,
        Forwarded,
        Rejected,
        Approved,
        Terminated,
        Suspended
    }
    public enum SyndicateMeetingStatus
    {
        Saved = 1,
        Submitted,
        Cancelled,
        Forwarded,
        Rejected,
        Called,
        Running,
        Published,
        Withheld,
        Recalled,
        Suspended
    }
    public enum AgendaDecisionStatus
    {
        Approved = 1,
        Drew,
        Vetoed
    }
    public enum BoardOrUniversityType
    {
        [Description("Education Board")]
        EducationBoard = 1,
        University
    }
    public enum NonEmployeeStatus
    {
        Saved = 1,
        Submitted,
        Cancelled,
        Forwarded,
        Approved,
        Rejected,
        Active,
        InActive
    }
    public enum NonEmployeeType
    {
        ExternalExaminer = 1,
        Founder,
        ExternalDiningBoarder,
        SyndicateMember
    }
    public enum QuestionType
    {
        Written = 1,
        Mcq,
        InCourse,
        Tutorial,
        Viva
    }
    public enum VisitorStatus
    {
        Saved = 1,
        Submitted,
        Forwarded,
        Approved,
        Cancelled,
        Rejected
    }
    public enum VisitorAppointmentStatus
    {
        Saved = 1,
        Applied,
        Appointed,
        Cancelled,
        Rejected,
        Visiting,
        Visited
    }
    public enum MessageSendTo
    {
        Student = 1,
        Employee = 2,
        [Description("Student Gurdian")]
        StudentGurdian = 3,
        [Description("Dining Boarder")]
        DiningBoarder = 4,
        [Description("External Dining Boarder")]
        ExternalDiningBoarder = 5,
        [Description("External Person")]
        ExternalPerson = 6,
        [Description("Suplier Company")]
        SuplierCompany = 7,
        [Description("Service Provider")]
        ServiceProvider = 8,
        Manufacturer = 9,
        [Description("Donation Candidate")]
        DonationCandidate = 10,
        Teacher = 11,
        [Description("Examine Committee")]
        ExamineCommittee = 12,
        Examiner = 13,
        [Description("External Examiner")]
        ExternalExaminer = 14,
        [Description("Library Member")]
        LibraryMember = 15,
        [Description("Hostel Boarder")]
        HostelBoarder = 16,
        Donor = 17,
        Founder = 18,
        User = 19,
        [Description("Syndicate Member")]
        SyndicateMember = 20,
        Visitor = 21,
        NonEmployee = 22,
        Others = 50
    }
    public enum MessageSendAction
    {
        [Description("On Applicant Approve")]
        OnApplicantApprove = 1,
        [Description("On Applicant Submit")]
        OnApplicantSubmit = 2,
        [Description("On Applicant Reject")]
        OnApplicantReject = 3,
        [Description("On Admission Test Result")]
        AdmissionTestResult = 4,
        [Description("On Student Import")]
        OnImportStudent = 5,
        [Description("On Approve Student")]
        OnStudent = 6,
        [Description("On Student Reject")]
        OnStudentReject = 7,
        [Description("On Student Pass")]
        OnStudentPass = 8,
        [Description("On Student Expel")]
        OnStudentExpel = 9,
        [Description("On Student Terminate")]
        OnStudentTerminate = 10,
        [Description("On Student Transfer")]
        OnStudentTransfer = 11,
        [Description("On Fee Payable")]
        OnFeePayable = 12,
        [Description("On Fee Collection")]
        OnFeeCollection = 13,
        [Description("On Add Dining Boarder")]
        OnAddDiningBoarder = 14,
        [Description("On Allocate Donation")]
        OnAllocateDonation = 15,
        [Description("On Distribute Donation")]
        OnDistributeDonation = 16,
        [Description("On Dining Bill Collection")]
        OnDiningBillCollection = 17,
        [Description("On Dining Bill Generate")]
        OnDiningBillGenerate = 18,
        [Description("On Bio-Metric Attendance")]
        OnBioMetricAttendance = 19,
        [Description("On Class Attendance")]
        OnClassAttendance = 20,
        [Description("On Add Employee Dining Boarder")]
        OnAddEmpDiningBoarder = 21,
        [Description("On Employee Dining Bill Collection")]
        OnEmpDiningBillCollection = 22,
        [Description("On Dining Bill Generate")]
        OnEmpDiningBillGenerate = 23,
        [Description("On Add External Dining Boarder")]
        OnAddExternalDiningBoarder = 24,
        [Description("On External Dining Bill Collection")]
        OnExternalDiningBillCollection = 25,
        [Description("On External Dining Bill Generate")]
        OnExternalDiningBillGenerate = 26,
        [Description("On Send Instant Message")]
        OnSendInstantMessage = 27
    }
    public enum DeviceType
    {
        Fingerprint = 1,
        Facial = 2,
        [Description("Voice Recognition")]
        VoiceRecognition = 3,
        [Description("Iris Recognition")]
        IrisRecognition = 4,
        [Description("Signature Recognition")]
        SignatureRecognition = 5,
        [Description("Smart Card")]
        SmartCard = 6,
        [Description("DNA Matching")]
        DNAMatching = 7,
        [Description("Retina Recognition")]
        RetinaRecognition = 8,
        [Description("Vein Recognition")]
        VeinRecognition = 9
    }
    public enum ReservationEnum
    {
        Drafted = 1,
        Booked = 2,
        Confirmed = 3,
        CheckIn = 4,
        CheckOut = 5
    }
    public enum PrivilegeType
    {
        General = 0,
        Register = 1,
        Administrator = 2,
        [Description("Super Admin")]
        SuperAdmin = 3
    }
    public enum BioDeviceFeatureEnum
    {
        Password = 1,
        Fingerprint = 2,
        Facial = 3,
        [Description("Voice Recognition")]
        VoiceRecognition = 4,
        [Description("Iris Recognition")]
        IrisRecognition = 5,
        [Description("Signature Recognition")]
        SignatureRecognition = 6,
        [Description("Smart Card")]
        SmartCard = 7,
        [Description("DNA Matching")]
        DNAMatching = 8,
        [Description("Retina Recognition")]
        RetinaRecognition = 9,
        [Description("Vein Recognition")]
        VeinRecognition = 10,
        [Description("Palm Recognition")]
        PalmRecognition = 11,
        [Description("Ear Shap Recognition")]
        EarShapRecognition = 12
    }
}