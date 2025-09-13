//using GreenLeafServiceHelper.EntityModels;
//using GreenLeafServiceHelper.Models;
//using GreenLeafServiceHelper.Repository;
//using System.Transactions;
//namespace CommonBLL
//{
//    public class AppDataBLL
//    {
//        //this class should be used to insert all common and constant data in database that need to our application
//        public async static void SeedData()
//        {
//            try
//            {
//                //SQL server connection instance
//                GreenLeafServiceHelperDbContext mERPDbContext = new GreenLeafServiceHelperDbContext();
//                //MongoDb connection instance
//                //IMongoDbSettings mERPDbContext = MongoDbSetting.GetMongoDbSettings();
//                //Repository<User> userRepository = new Repository<User>(mERPDbContext);
//                //Repository<UserRole> userTypeRepository = new Repository<UserRole>(mERPDbContext);
//                //Repository<Fee> feeRepository = new Repository<Fee>(mERPDbContext);
//                Repository<Country> countryRepository = new Repository<Country>(mERPDbContext);
//                Repository<District> districtRepository = new Repository<District>(mERPDbContext);
//                Repository<DistrictPostOffice> districtPostOfficeRepository = new Repository<DistrictPostOffice>(mERPDbContext);
//                Repository<DistrictUpazila> districtUpazilaRepository = new Repository<DistrictUpazila>(mERPDbContext);
//                Repository<Division> divisionRepository = new Repository<Division>(mERPDbContext);
//                Repository<Profession> professionRepository = new Repository<Profession>(mERPDbContext);
//                Repository<RelationShip> relationShipRepository = new Repository<RelationShip>(mERPDbContext);
//                //Repository<DecisionMaking> decisionMakingRepository = new Repository<DecisionMaking>(mERPDbContext);
//                //Repository<EmployeeType> employeeTypeRepository = new Repository<EmployeeType>(mERPDbContext);
//                Repository<ReportTemplate> reportTemplateRepository = new Repository<ReportTemplate>(mERPDbContext);
//                //IEnumerable<User> users = await userRepository.GetAsync();
//                //IEnumerable<Fee> fees1 = await feeRepository.GetAsync();
//                //IEnumerable<EmployeeType> employeeTypes1 = await employeeTypeRepository.GetAsync();
//                //IEnumerable<DecisionMaking> decisionMakings = await decisionMakingRepository.GetAsync();
//                List<ReportTemplate> reports = await reportTemplateRepository.GetAsync();
//                //if (users.Count() == 0)
//                //{
//                using (TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
//                {
//                    //if (users.Count() == 0)
//                    //{
//                        //List<User> newUsers = new List<User>
//                        //{

//                        //    new User
//                        //    {
//                        //        Id = 1,
//                        //        CampusId = 0,
//                        //        InstituteId = 0,
//                        //        Email = "greenleaftechs@gmail.com",
//                        //        PersonId = 0,
//                        //        FullName = "Abul Hasanat",
//                        //        MobileNo = "01720859850",
//                        //        Password = Encrypter.Encrypt("123"),
//                        //        ActionHistory = "{\"RequestedBy\":1,\"RequestedDate\": \"" + DateTime.UtcNow.ToString() + "\"}",
//                        //        Status = 1,
//                        //        UserNo = "14536435"
//                        //    },
//                        //     new User
//                        //    {
//                        //        Id = 2,
//                        //        CampusId = 0,
//                        //        InstituteId = 0,
//                        //        Email = "greenleaftechbd@gmail.com",
//                        //        PersonId = 0,
//                        //        FullName = "Green Leaf Technology",
//                        //        MobileNo = "01715627285",
//                        //        Password = Encrypter.Encrypt("123"),
//                        //        ActionHistory = "{\"RequestedBy\":1,\"RequestedDate\": \"" + DateTime.UtcNow.ToString() + "\"}",
//                        //        Status = 1,
//                        //        UserNo = "14536436"
//                        //    },
//                        //};
//                        //await userRepository.AddRangeAsync(newUsers);

//                        //List<UserRole> userTypes1 = new List<UserRole>()
//                        //{
//                        //    new UserRole{ Id = 1, CampusId = 0, InstituteId = 0, ActionHistory = "{\"CreatedBy\":1,\"CreatedDate\": \"" + DateTime.UtcNow.ToString() + "\"}",
//                        //        Name = "Super Admin", Status = 1},
//                        //    new UserRole{ Id = 2, CampusId = 0, InstituteId = 0, ActionHistory = "{\"CreatedBy\":1,\"CreatedDate\": \"" + DateTime.UtcNow.ToString() + "\"}",
//                        //        Name = "Institute Admin", Status = 1},
//                        //    new UserRole{ Id = 3, CampusId = 0, InstituteId = 0, ActionHistory = "{\"CreatedBy\":1,\"CreatedDate\": \"" + DateTime.UtcNow.ToString() + "\"}",
//                        //        Name = "Campus Admin", Status = 1},
//                        //    new UserRole{ Id = 4, CampusId = 0, InstituteId = 0, ActionHistory = "{\"CreatedBy\":1,\"CreatedDate\": \"" + DateTime.UtcNow.ToString() + "\"}",
//                        //        Name = "Faculty Admin", Status = 1},
//                        //    new UserRole{ Id = 5, CampusId = 0, InstituteId = 0, ActionHistory = "{\"CreatedBy\":1,\"CreatedDate\": \"" + DateTime.UtcNow.ToString() + "\"}",
//                        //        Name = "Department Admin", Status = 1},
//                        //    new UserRole{ Id = 6, CampusId = 0, InstituteId = 0, ActionHistory = "{\"CreatedBy\":1,\"CreatedDate\": \"" + DateTime.UtcNow.ToString() + "\"}",
//                        //        Name = "Admin", Status = 1},
//                        //    new UserRole{ Id = 7, CampusId = 0, InstituteId = 0, ActionHistory = "{\"CreatedBy\":1,\"CreatedDate\": \"" + DateTime.UtcNow.ToString() + "\"}",
//                        //        Name = "Employee", Status = 1},
//                        //    new UserRole{ Id = 8, CampusId = 0, InstituteId = 0, ActionHistory = "{\"CreatedBy\":1,\"CreatedDate\": \"" + DateTime.UtcNow.ToString() + "\"}",
//                        //        Name = "Student", Status = 1},
//                        //    new UserRole{ Id = 9, CampusId = 0, InstituteId = 0, ActionHistory = "{\"CreatedBy\":1,\"CreatedDate\": \"" + DateTime.UtcNow.ToString() + "\"}",
//                        //        Name = "Guardian", Status = 1},
//                        //    new UserRole{ Id = 10, CampusId = 0, InstituteId = 0, ActionHistory = "{\"CreatedBy\":1,\"CreatedDate\": \"" + DateTime.UtcNow.ToString() + "\"}",
//                        //        Name = "Examiner", Status = 1},
//                        //    new UserRole{ Id = 11, CampusId = 0, InstituteId = 0, ActionHistory = "{\"CreatedBy\":1,\"CreatedDate\": \"" + DateTime.UtcNow.ToString() + "\"}",
//                        //        Name = "Guest", Status = 1},
//                        //    new UserRole{ Id = 12, CampusId = 0, InstituteId = 0, ActionHistory = "{\"CreatedBy\":1,\"CreatedDate\": \"" + DateTime.UtcNow.ToString() + "\"}",
//                        //        Name = "Auditor", Status = 1},
//                        //    new UserRole{ Id = 14, CampusId = 0, InstituteId = 0, ActionHistory = "{\"CreatedBy\":1,\"CreatedDate\": \"" + DateTime.UtcNow.ToString() + "\"}",
//                        //        Name = "Teacher", Status = 1},
//                        //     new UserRole{ Id = 18, CampusId = 0, InstituteId = 0, ActionHistory = "{\"CreatedBy\":1,\"CreatedDate\": \"" + DateTime.UtcNow.ToString() + "\"}",
//                        //        Name = "Syndicate Memeber", Status = 1}
//                        //};
//                        //await userTypeRepository.AddRangeAsync(userTypes1);
//                        //List<UserRoleDistribution> userRoleDistributions = new List<UserRoleDistribution>
//                        //{
//                        //    new UserRoleDistribution
//                        //    {
//                        //        Id = 1,
//                        //        ActionHistory = "{\"CreatedBy\":1,\"CreatedDate\": \"" + DateTime.UtcNow.ToString() + "\"}",
//                        //        FormDate = DateTime.UtcNow,
//                        //        UserId = 1,
//                        //        UserTypeId = 1,
//                        //        Status = 1
//                        //    },
//                        //    new UserRoleDistribution
//                        //    {
//                        //        Id = 2,
//                        //        FormDate = DateTime.UtcNow,
//                        //        UserId = 2,
//                        //        UserTypeId = 1,
//                        //        ActionHistory = "{\"CreatedBy\":1,\"CreatedDate\": \"" + DateTime.UtcNow.ToString() + "\"}",
//                        //        Status = 1
//                        //    }
//                        //};
//                        //await userRoleDistributionRepository.AddRangeAsync(userRoleDistributions);
//                        await countryRepository.AddRangeAsync(GetCountries());
//                        await districtRepository.AddRangeAsync(GetDistricts());
//                        await divisionRepository.AddRangeAsync(GetDivisions());
//                        await districtPostOfficeRepository.AddRangeAsync(GetDistrictPostOffices());
//                        await districtUpazilaRepository.AddRangeAsync(GetDistrictUpazilas());
//                        await professionRepository.AddRangeAsync(GetProfessions());
//                        await relationShipRepository.AddRangeAsync(GetRelationShips());
//                   // }
//                    //if (fees1.Count() == 0)
//                    //{
//                    //    List<Fee> fees = new List<Fee>
//                    //    {
//                    //        new Fee{ Id = 1, ActionHistory = "{\"CreatedBy\":1,\"CreatedDate\": \"" + DateTime.UtcNow.ToString() + "\"}", CampusId = 0, InstituteId = 0,
//                    //            FeeName = "Application Fee", Status = 1},
//                    //        new Fee{ Id = 2, ActionHistory = "{\"CreatedBy\":1,\"CreatedDate\": \"" + DateTime.UtcNow.ToString() + "\"}", CampusId = 0, InstituteId = 0,
//                    //            FeeName = "Admission Test Fee", Status = 1},
//                    //        new Fee{ Id = 3, ActionHistory = "{\"CreatedBy\":1,\"CreatedDate\": \"" + DateTime.UtcNow.ToString() + "\"}", CampusId = 0, InstituteId = 0,
//                    //            FeeName = "Admission Fee", Status = 1},
//                    //        new Fee{ Id = 4, ActionHistory = "{\"CreatedBy\":1,\"CreatedDate\": \"" + DateTime.UtcNow.ToString() + "\"}", CampusId = 0, InstituteId = 0,
//                    //            FeeName = "Session Fee", Status = 1}
//                    //    };
//                    //    await feeRepository.AddRangeAsync(fees);
//                    //}
//                    //if (employeeTypes1.Count() == 0)
//                    //{
//                    //    List<EmployeeType> employeeTypes = new List<EmployeeType>
//                    //    {
//                    //        new EmployeeType{ Id = 1, ActionHistory = "{\"CreatedBy\":1,\"CreatedDate\": \"" + DateTime.UtcNow.ToString() + "\"}", CampusId = 0, InstituteId = 0,
//                    //            Name = "Teacher", Status = 1, EmployeeTypeNo = "24234J56JK"}
//                    //    };
//                    //    await employeeTypeRepository.AddRangeAsync(employeeTypes);
//                    //}
//                    //if (decisionMakings.Count() == 0)
//                    //{
//                    //    DecisionMaking decision = new DecisionMaking()
//                    //    {
//                    //        CampusId = 0,
//                    //        CapturedBy = 1,
//                    //        CapturedDate = DateTime.UtcNow,
//                    //        DecisionId = (byte)DecisionMakings.IsLoggedinUserResponsible,
//                    //        DecisionName = "Login User Responsible",
//                    //        IsTrueOrFalse = true,
//                    //        Status = (byte)Status.Active,
//                    //        InstituteId = 0,
//                    //        Id = 1
//                    //    };
//                    //    DecisionMaking applicantAdmissionDecision = new DecisionMaking()
//                    //    {
//                    //        CampusId = 0,
//                    //        CapturedBy = 1,
//                    //        CapturedDate = DateTime.UtcNow,
//                    //        DecisionId = (byte)DecisionMakings.IsApplicantApproveManually,
//                    //        DecisionName = "Applicant Approve by Admission Test?",
//                    //        IsTrueOrFalse = true,
//                    //        Status = (byte)Status.Active,
//                    //        InstituteId = 0,
//                    //        Id = 2
//                    //    };
//                    //    DecisionMaking studentExamDecision = new DecisionMaking()
//                    //    {
//                    //        CampusId = 0,
//                    //        CapturedBy = 1,
//                    //        CapturedDate = DateTime.UtcNow,
//                    //        DecisionId = (byte)DecisionMakings.IsStudentPassByExamination,
//                    //        DecisionName = "Student Pass By Examination?",
//                    //        IsTrueOrFalse = true,
//                    //        Status = (byte)Status.Active,
//                    //        InstituteId = 0,
//                    //        Id = 3
//                    //    };
//                    //    DecisionMaking employeeInterviewDecison = new DecisionMaking()
//                    //    {
//                    //        CampusId = 0,
//                    //        CapturedBy = 1,
//                    //        CapturedDate = DateTime.UtcNow,
//                    //        DecisionId = (byte)DecisionMakings.IsEmployeeApproveManually,
//                    //        DecisionName = "Employee Approve By Interview?",
//                    //        IsTrueOrFalse = true,
//                    //        Status = (byte)Status.Active,
//                    //        InstituteId = 0,
//                    //        Id = 4
//                    //    };
//                    //    await decisionMakingRepository.AddAsync(decision);
//                    //}
//                    if (reports.Count == 0)
//                    {
//                        List<ReportTemplate> reportTemplates = new List<ReportTemplate>();
//                        ReportTemplate feeCollectionReportTemplate = new ReportTemplate
//                        {
//                            CampusId = 0,
//                            InstituteId = 0,
//                            Css = ".fee-collection-report-heading{" +
//                                    "height: 35px;" +
//                                    "background - color: #fff;" +
//                                    "width: auto;" +
//                                    "font - size: 29px;" +
//                                    "padding: 5px 15px 5px 15px;" +
//                                    "font - weight: 600;" +
//                            "}" +
//                            ".fee - collection - student - info - table th{" +
//                            "        font - family: roboto;" +
//                            "}" +
//                            ".fee - collection - student - info - table tr{" +
//                                "height: 30px;" +
//                            "}" +
//                            "# feeRecordTable th{" +
//                                "text - align: center;" +
//                            "}" +
//                            "# feeRecordTable tr td:first-child {" +
//                                "text - align: left!important;" +
//                            "}" +
//                            "#feeRecordTable tr td {" +
//                                "text - align: right!important;" +
//                            "}" +
//                            "# feeRecordTable tr:last-child td {" +
//                                "font-weight: 900;" +
//                            "}" +
//                            ".fee-collection-report-bold-text{" +
//                                "font-weight: 900;" +
//                            "}",
//                            Html = "<div class='row d - flex justify - content - center' style='background: #fff; width: 642px'>" +
//                                 "<div class='row d-flex justify-content-center' style='margin-top: 20px;'>" +
//                                "<img id = 'instituteLogoImage' style='height: 65px; width: 65px;'> " +
//                                "<div class='text -center col-sm-12 mt-3'>" +
//                                  "<h5 class='report -text-uppercase' style='line-height: 1.5rem;'>(InstituteName)</h5>" +
//                                  "<h5 class='report -text-uppercase' style='line-height: 1.5rem;'>(CampusName)</h5>" +
//                                "</div>" +
//                              "</div>" +
//                              "<div class='text -center' style='height: 40px; background-color: #555; width: 100%;'>" +
//                                "<span class='fee -collection-report-heading'>Payment Receipt</span>" +
//                              "</div>" +
//                              "<div class='col -sm-8' style='margin-top: 17px;'>" +
//                                "<table class='fee -collection-student-info-table'>" +
//                                  "<tr>" +
//                                    "<th>Student Id</th>" +
//                                    "<td>(StudentNo)</td>" +
//                                  "</tr>" +
//                                  "<tr>" +
//                                    "<th>Student Name</th>" +
//                                    "<td>(StudentName)</td>" +
//                                  "</tr>" +
//                                  "<tr>" +
//                                    "<th>Address</th>" +
//                                    "<td>(StudentAddress)</td>" +
//                                  "</tr>" +
//                                  "<tr>" +
//                                    "<th>Fee Collection Id</th>" +
//                                    "<td>(FeeCollectionNo)</td>" +
//                                  "</tr>" +
//                                  "<tr>" +
//                                    "<th>Payment Date</th>" +
//                                    "<td>(PaymentDate)</td>" +
//                                  "</tr>" +
//                                  "<tr>" +
//                                    "<th>Payment Method</th>" +
//                                    "<td>" +
//                                      "<span style = 'background: #555; color: #fff; width: auto; height: 35px; padding: 8px;" +
//                                      "border -radius: 5px;'> " +
//                                        "(PaymentMethod)" +
//                                      "</span>" +
//                                    "</td>" +
//                                  "</tr>" +
//                                "</table>" +
//                              "</div>" +
//                              "<div style = 'margin -top: 20px; margin-bottom: 10px; height: 2px; border-top: 1px dashed #575656;' class='col-sm-10'>" +

//                              "</div>" +
//                              "<div class='col -sm-10'>" +
//                                "<h3 class='mb -2'>Fees:</h3>" +
//                                "<table id = 'feeRecordTable' class='table table-bordered table-sm table-condensed'>" +
//                                  "<tr>" +
//                                    "<th class='text -center'>Fee Name</th>" +
//                                    "<th class='text -center'>Fee Payable</th>" +
//                                    "<th class='text -center'>Fee Paid</th>" +
//                                    "<th class='text -center'>Fee Due</th>" +
//                                  "</tr>" +
//                                "</table>" +
//                                "<div>" +
//                                  "<span style = 'font -weight: 800;'> Total paid in word: </span>" +
//                                  "<span id = 'totalPaidInWord' style= 'font-style: italic;'></span> " +
//                                "</div> " +
//                                "<div class='row mt-2'>" +
//                                  "<div class='col -sm-4'>" +
//                                    "<div class='text -center'>" +
//                                      "(CollectedBy)" +
//                                    "</div>" +
//                                    "<div class='text -center'>" +
//                                      "(CollectedDate)" +
//                                    "</div>" +
//                                    "<div class='fee -collection-report-bold-text text-center'>" +
//                                      "Collected By" +
//                                    "</div>" +
//                                  "</div>" +
//                                  "<div class='col -sm-4'>" +
//                                    "<div class='text -center'>" +
//                                      "(ForwardedBy)" +
//                                    "</div>" +
//                                    "<div class='text -center'>" +
//                                      "(ForwardedDate)" +
//                                    "</div>" +
//                                    "<div class='fee -collection-report-bold-text text-center'>" +
//                                      "Forwarded By" +
//                                    "</div>" +
//                                  "</div>" +
//                                  "<div class='col -sm-4'>" +
//                                    "<div class='text -center'>" +
//                                      "(ApprovedBy)" +
//                                    "</div>" +
//                                    "<div class='text -center'>" +
//                                      "(ApprovedDate)" +
//                                    "</div>" +
//                                    "<div class='fee -collection-report-bold-text text-center'>" +
//                                      "Approved By" +
//                                    "</div>" +
//                                  "</div>" +
//                                "</div>" +
//                                "<span id = 'history' style= 'font-style: italic;'>" +
//                                "</span>" +
//                                "<div class='mt -2'>" +
//                                  "<span style = 'font -weight: 800;' > Note:</span>" +
//                                  "<span> This is system generated report.Don't need to sign in this paper</span>" +
//                                "</div>" +
//                              "</div>" +
//                            "</div>",
//                            Id = 3,
//                            ReportTemplateNo = "JH7482B776J",
//                            ReportId = 3,
//                            Status = 1
//                        };
//                        ReportTemplate applicationReportTemplate = new ReportTemplate
//                        {
//                            CampusId = 0,
//                            InstituteId = 0,
//                            Css = ".fee-collection-report-heading{" +
//                                    "height: 35px;" +
//                                    "background - color: #fff;" +
//                                    "width: auto;" +
//                                    "font - size: 29px;" +
//                                    "padding: 5px 15px 5px 15px;" +
//                                    "font - weight: 600;" +
//                            "}" +
//                            ".fee - collection - student - info - table th{" +
//                            "        font - family: roboto;" +
//                            "}" +
//                            ".fee - collection - student - info - table tr{" +
//                                "height: 30px;" +
//                            "}" +
//                            "# feeRecordTable th{" +
//                                "text - align: center;" +
//                            "}" +
//                            "# feeRecordTable tr td:first-child {" +
//                                "text - align: left!important;" +
//                            "}" +
//                            "#feeRecordTable tr td {" +
//                                "text - align: right!important;" +
//                            "}" +
//                            "# feeRecordTable tr:last-child td {" +
//                                "font-weight: 900;" +
//                            "}" +
//                            ".fee-collection-report-bold-text{" +
//                                "font-weight: 900;" +
//                            "}",
//                            Html = "<div class='row d - flex justify - content - center' style='background: #fff; width: 642px'>" +
//                                 "<div class='row d-flex justify-content-center' style='margin-top: 20px;'>" +
//                                "<img id = 'instituteLogoImage' style='height: 65px; width: 65px;'> " +
//                                "<div class='text -center col-sm-12 mt-3'>" +
//                                  "<h5 class='report -text-uppercase' style='line-height: 1.5rem;'>(InstituteName)</h5>" +
//                                  "<h5 class='report -text-uppercase' style='line-height: 1.5rem;'>(CampusName)</h5>" +
//                                "</div>" +
//                              "</div>" +
//                              "<div class='text -center' style='height: 40px; background-color: #555; width: 100%;'>" +
//                                "<span class='fee -collection-report-heading'>Payment Receipt</span>" +
//                              "</div>" +
//                              "<div class='col -sm-8' style='margin-top: 17px;'>" +
//                                "<table class='fee -collection-student-info-table'>" +
//                                  "<tr>" +
//                                    "<th>Student Id</th>" +
//                                    "<td>(StudentNo)</td>" +
//                                  "</tr>" +
//                                  "<tr>" +
//                                    "<th>Student Name</th>" +
//                                    "<td>(StudentName)</td>" +
//                                  "</tr>" +
//                                  "<tr>" +
//                                    "<th>Address</th>" +
//                                    "<td>(StudentAddress)</td>" +
//                                  "</tr>" +
//                                  "<tr>" +
//                                    "<th>Fee Collection Id</th>" +
//                                    "<td>(FeeCollectionNo)</td>" +
//                                  "</tr>" +
//                                  "<tr>" +
//                                    "<th>Payment Date</th>" +
//                                    "<td>(PaymentDate)</td>" +
//                                  "</tr>" +
//                                  "<tr>" +
//                                    "<th>Payment Method</th>" +
//                                    "<td>" +
//                                      "<span style = 'background: #555; color: #fff; width: auto; height: 35px; padding: 8px;" +
//                                      "border -radius: 5px;'> " +
//                                        "(PaymentMethod)" +
//                                      "</span>" +
//                                    "</td>" +
//                                  "</tr>" +
//                                "</table>" +
//                              "</div>" +
//                              "<div style = 'margin -top: 20px; margin-bottom: 10px; height: 2px; border-top: 1px dashed #575656;' class='col-sm-10'>" +

//                              "</div>" +
//                              "<div class='col -sm-10'>" +
//                                "<h3 class='mb -2'>Fees:</h3>" +
//                                "<table id = 'feeRecordTable' class='table table-bordered table-sm table-condensed'>" +
//                                  "<tr>" +
//                                    "<th class='text -center'>Fee Name</th>" +
//                                    "<th class='text -center'>Fee Payable</th>" +
//                                    "<th class='text -center'>Fee Paid</th>" +
//                                    "<th class='text -center'>Fee Due</th>" +
//                                  "</tr>" +
//                                "</table>" +
//                                "<div>" +
//                                  "<span style = 'font -weight: 800;'> Total paid in word: </span>" +
//                                  "<span id = 'totalPaidInWord' style= 'font-style: italic;'></span> " +
//                                "</div> " +
//                                "<div class='row mt-2'>" +
//                                  "<div class='col -sm-4'>" +
//                                    "<div class='text -center'>" +
//                                      "(CollectedBy)" +
//                                    "</div>" +
//                                    "<div class='text -center'>" +
//                                      "(CollectedDate)" +
//                                    "</div>" +
//                                    "<div class='fee -collection-report-bold-text text-center'>" +
//                                      "Collected By" +
//                                    "</div>" +
//                                  "</div>" +
//                                  "<div class='col -sm-4'>" +
//                                    "<div class='text -center'>" +
//                                      "(ForwardedBy)" +
//                                    "</div>" +
//                                    "<div class='text -center'>" +
//                                      "(ForwardedDate)" +
//                                    "</div>" +
//                                    "<div class='fee -collection-report-bold-text text-center'>" +
//                                      "Forwarded By" +
//                                    "</div>" +
//                                  "</div>" +
//                                  "<div class='col -sm-4'>" +
//                                    "<div class='text -center'>" +
//                                      "(ApprovedBy)" +
//                                    "</div>" +
//                                    "<div class='text -center'>" +
//                                      "(ApprovedDate)" +
//                                    "</div>" +
//                                    "<div class='fee -collection-report-bold-text text-center'>" +
//                                      "Approved By" +
//                                    "</div>" +
//                                  "</div>" +
//                                "</div>" +
//                                "<span id = 'history' style= 'font-style: italic;'>" +
//                                "</span>" +
//                                "<div class='mt -2'>" +
//                                  "<span style = 'font -weight: 800;' > Note:</span>" +
//                                  "<span> This is system generated report.Don't need to sign in this paper</span>" +
//                                "</div>" +
//                              "</div>" +
//                            "</div>",
//                            Id = 1,
//                            ReportTemplateNo = "KH7482B776J",
//                            ReportId = 1,
//                            Status = 1
//                        };
//                        ReportTemplate addmissionReportTemplate = new ReportTemplate
//                        {
//                            CampusId = 0,
//                            InstituteId = 0,
//                            Css = ".fee-collection-report-heading{" +
//                                    "height: 35px;" +
//                                    "background - color: #fff;" +
//                                    "width: auto;" +
//                                    "font - size: 29px;" +
//                                    "padding: 5px 15px 5px 15px;" +
//                                    "font - weight: 600;" +
//                            "}" +
//                            ".fee - collection - student - info - table th{" +
//                            "        font - family: roboto;" +
//                            "}" +
//                            ".fee - collection - student - info - table tr{" +
//                                "height: 30px;" +
//                            "}" +
//                            "# feeRecordTable th{" +
//                                "text - align: center;" +
//                            "}" +
//                            "# feeRecordTable tr td:first-child {" +
//                                "text - align: left!important;" +
//                            "}" +
//                            "#feeRecordTable tr td {" +
//                                "text - align: right!important;" +
//                            "}" +
//                            "# feeRecordTable tr:last-child td {" +
//                                "font-weight: 900;" +
//                            "}" +
//                            ".fee-collection-report-bold-text{" +
//                                "font-weight: 900;" +
//                            "}",
//                            Html = "<div class='row d - flex justify - content - center' style='background: #fff; width: 642px'>" +
//                                 "<div class='row d-flex justify-content-center' style='margin-top: 20px;'>" +
//                                "<img id = 'instituteLogoImage' style='height: 65px; width: 65px;'> " +
//                                "<div class='text -center col-sm-12 mt-3'>" +
//                                  "<h5 class='report -text-uppercase' style='line-height: 1.5rem;'>(InstituteName)</h5>" +
//                                  "<h5 class='report -text-uppercase' style='line-height: 1.5rem;'>(CampusName)</h5>" +
//                                "</div>" +
//                              "</div>" +
//                              "<div class='text -center' style='height: 40px; background-color: #555; width: 100%;'>" +
//                                "<span class='fee -collection-report-heading'>Payment Receipt</span>" +
//                              "</div>" +
//                              "<div class='col -sm-8' style='margin-top: 17px;'>" +
//                                "<table class='fee -collection-student-info-table'>" +
//                                  "<tr>" +
//                                    "<th>Student Id</th>" +
//                                    "<td>(StudentNo)</td>" +
//                                  "</tr>" +
//                                  "<tr>" +
//                                    "<th>Student Name</th>" +
//                                    "<td>(StudentName)</td>" +
//                                  "</tr>" +
//                                  "<tr>" +
//                                    "<th>Address</th>" +
//                                    "<td>(StudentAddress)</td>" +
//                                  "</tr>" +
//                                  "<tr>" +
//                                    "<th>Fee Collection Id</th>" +
//                                    "<td>(FeeCollectionNo)</td>" +
//                                  "</tr>" +
//                                  "<tr>" +
//                                    "<th>Payment Date</th>" +
//                                    "<td>(PaymentDate)</td>" +
//                                  "</tr>" +
//                                  "<tr>" +
//                                    "<th>Payment Method</th>" +
//                                    "<td>" +
//                                      "<span style = 'background: #555; color: #fff; width: auto; height: 35px; padding: 8px;" +
//                                      "border -radius: 5px;'> " +
//                                        "(PaymentMethod)" +
//                                      "</span>" +
//                                    "</td>" +
//                                  "</tr>" +
//                                "</table>" +
//                              "</div>" +
//                              "<div style = 'margin -top: 20px; margin-bottom: 10px; height: 2px; border-top: 1px dashed #575656;' class='col-sm-10'>" +

//                              "</div>" +
//                              "<div class='col -sm-10'>" +
//                                "<h3 class='mb -2'>Fees:</h3>" +
//                                "<table id = 'feeRecordTable' class='table table-bordered table-sm table-condensed'>" +
//                                  "<tr>" +
//                                    "<th class='text -center'>Fee Name</th>" +
//                                    "<th class='text -center'>Fee Payable</th>" +
//                                    "<th class='text -center'>Fee Paid</th>" +
//                                    "<th class='text -center'>Fee Due</th>" +
//                                  "</tr>" +
//                                "</table>" +
//                                "<div>" +
//                                  "<span style = 'font -weight: 800;'> Total paid in word: </span>" +
//                                  "<span id = 'totalPaidInWord' style= 'font-style: italic;'></span> " +
//                                "</div> " +
//                                "<div class='row mt-2'>" +
//                                  "<div class='col -sm-4'>" +
//                                    "<div class='text -center'>" +
//                                      "(CollectedBy)" +
//                                    "</div>" +
//                                    "<div class='text -center'>" +
//                                      "(CollectedDate)" +
//                                    "</div>" +
//                                    "<div class='fee -collection-report-bold-text text-center'>" +
//                                      "Collected By" +
//                                    "</div>" +
//                                  "</div>" +
//                                  "<div class='col -sm-4'>" +
//                                    "<div class='text -center'>" +
//                                      "(ForwardedBy)" +
//                                    "</div>" +
//                                    "<div class='text -center'>" +
//                                      "(ForwardedDate)" +
//                                    "</div>" +
//                                    "<div class='fee -collection-report-bold-text text-center'>" +
//                                      "Forwarded By" +
//                                    "</div>" +
//                                  "</div>" +
//                                  "<div class='col -sm-4'>" +
//                                    "<div class='text -center'>" +
//                                      "(ApprovedBy)" +
//                                    "</div>" +
//                                    "<div class='text -center'>" +
//                                      "(ApprovedDate)" +
//                                    "</div>" +
//                                    "<div class='fee -collection-report-bold-text text-center'>" +
//                                      "Approved By" +
//                                    "</div>" +
//                                  "</div>" +
//                                "</div>" +
//                                "<span id = 'history' style= 'font-style: italic;'>" +
//                                "</span>" +
//                                "<div class='mt -2'>" +
//                                  "<span style = 'font -weight: 800;' > Note:</span>" +
//                                  "<span> This is system generated report.Don't need to sign in this paper</span>" +
//                                "</div>" +
//                              "</div>" +
//                            "</div>",
//                            Id = 2,
//                            ReportTemplateNo = "JH70982776J",
//                            ReportId = 2,
//                            Status = 1
//                        };
//                        ReportTemplate StudentStatementReportTemplate = new ReportTemplate
//                        {
//                            CampusId = 0,
//                            InstituteId = 0,
//                            Id = 4,
//                            Status = 1,
//                            ReportId = 4,
//                            ReportTemplateNo = "JH8978J7887",
//                            Css = "#studentStatementTable th {" +
//                                "padding: 0.05rem!important; " +
//                                "font-size: 13px!important; " +
//                                "border-top: 1px solid black!important; " +
//                                "border-bottom: 1px solid black!important; " +
//                                "background: #ccc;" +
//                            "}" +
//                            ".student-statement-student-details-table th{" +
//                                                "width: 145px; " +
//                                                "}" +
//                            ".student-statement-student-details-table th{" +
//                                                "width: 145px; " +
//                                                "}" +
//                            "#studentStatementTable tr td:nth-child(1)," +
//                            "#studentStatementTable tr td:nth-child(2)," +
//                            "#studentStatementTable tr td:nth-child(3){" +
//                                               "text-align: center; " +
//                                           "}" +
//                            "#studentStatementTable tr td:nth-child(2)," +
//                            "#studentStatementTable tr td:nth-child(3){" +
//                                            "text-align: left; " +
//                                        "}" +
//                            "#studentStatementTable tr td:nth-child(4)," +
//                            "#studentStatementTable tr td:nth-child(5)," +
//                            "#studentStatementTable tr td:nth-child(6){" +
//                                "text-align: right; " +
//                                    "}" +
//                            "#studentStatementTable tr:last-child td:nth-child(1)," +
//                            "#studentStatementTable tr:last-child td:nth-child(2)," +
//                            "#studentStatementTable tr:last-child td:nth-child(3)," +
//                            "#studentStatementTable tr:last-child td:nth-child(4){" +
//                                    "text-align: right;" +
//                                "font-weight: 900;" +
//                            "}" +
//                            "#studentStatementTable tr:last-child{" +
//                                "border-top: 1px solid black!important;" +
//                                "border-bottom: 1px solid black!important;" +
//                            "}",
//                            Html = "<div class='row d-flex justify-content-center' style='margin-top: 20px; background: #fff;'>" +
//                              "<div class='col-sm-10'>" +
//                                "<div class='col-sm-12'>" +
//                                  "<div class='row d-flex justify-content-center' style='margin-top: 20px;'>" +
//                                    "<img id='instituteLogoImage' style='height: 65px; width: 65px; position: absolute;" +
//                                    "left: 14px;'> " +
//                                    "<div class='text-center col-sm-12 mt-3'>" +
//                                      "<h5 class='report-text-uppercase' style='line-height: 1.5rem;'>(InstituteName)</h5>" +
//                                      "<h5 class='report-text-uppercase' style='line-height: 1.5rem;'>(CampusName)</h5>" +
//                                      "<span class='text-center'>Account Statement for the period of(StartDate) to(EndDate)</span>" +
//                                    "</div>" +

//                                    "<div class='mt-2 mb-2 float-center' style='height: 2px; width: 77%; border-top: 1px solid black;'>" +

//                                    "</div>" +
//                                  "</div>" +
//                                "</div>" +
//                                "<div class='col-sm-12' style='margin-top: 17px;'>" +
//                                  "<table class='student-statement-student-details-table'>" +
//                                    "<tr>" +
//                                      "<th>Student Id</th>" +
//                                      "<td>(StudentNo)</td>" +
//                                    "</tr>" +
//                                    "<tr>" +
//                                      "<th>Student Name</th>" +
//                                      "<td>(StudentName)</td>" +
//                                    "</tr>" +
//                                    "<tr>" +
//                                      "<th>Father's Name</th>" +
//                                      "<td>(FatherName)</td>" +
//                                    "</tr>" +
//                                    "<tr>" +
//                                      "<th>Class</th>" +
//                                      "<td>(ClassName)</td>" +
//                                    "</tr>" +
//                                    "<tr>" +
//                                      "<th>Class Roll</th>" +
//                                      "<td>(ClassRoll)</td>" +
//                                    "</tr>" +
//                                    "<tr>" +
//                                      "<th>Mobile</th>" +
//                                      "<td>(Mobile)</td>" +
//                                    "</tr>" +
//                                    "<tr>" +
//                                      "<th>Address</th>" +
//                                      "<td>(StudentAddress)</td>" +
//                                    "</tr>" +
//                                  "</table>" +
//                                "</div>" +
//                              "</div>" +
//                              "<div class='col-sm-11 text-right'>" +
//                                "<span style = 'font-style: italic;' > Report taken on(TodayDate)</span>" +
//                              "</div>" +
//                              "<div class='col-sm-11'>" +
//                                "<table id='studentStatementTable' class='table table-sm table-condensed'>" +
//                                  "<tr>" +
//                                    "<th class='text-center'>Date</th>" +
//                                    "<th class='text-center'>Particulars</th>" +
//                                    "<th class='text-center'>Instruments</th>" +
//                                    "<th class='text-center'>Payble</th>" +
//                                    "<th class='text-center'>Paid</th>" +
//                                    "<th class='text-center'>Balance</th>" +
//                                  "</tr>" +
//                                "</table>" +
//                              "</div>" +
//                            "</div>"
//                        };
//                        reportTemplates.Add(feeCollectionReportTemplate);
//                        reportTemplates.Add(applicationReportTemplate);
//                        reportTemplates.Add(addmissionReportTemplate);
//                        reportTemplates.Add(StudentStatementReportTemplate);
//                        await reportTemplateRepository.AddRangeAsync(reportTemplates);
//                    }
//                    transaction.Complete();
//                }
//            }
//            //}
//            catch (Exception e)
//            {

//            }
//        }
//        public static List<Country> GetCountries()
//        {
//            List<Country> countries = new List<Country>()
//            {
//                new Country { Id = 1,  Alpha2Code = "AF", Alpha3Code = "AFG", CountryName = "Afghanistan", NationalityName = "Afghan" },
//                new Country { Id = 2,  Alpha2Code = "AL", Alpha3Code = "ALB", CountryName = "Albania", NationalityName = "Albanian" },
//                new Country { Id = 3,  Alpha2Code = "AQ", Alpha3Code = "ATA", CountryName = "Antarctica", NationalityName = "Antarctic" },
//                new Country { Id = 4,  Alpha2Code = "DZ", Alpha3Code = "DZA", CountryName = "Algeria", NationalityName = "Algerian" },
//                new Country { Id = 5,  Alpha2Code = "AS", Alpha3Code = "ASM", CountryName = "American Samoa", NationalityName = "American Samoan" },
//                new Country { Id = 6,  Alpha2Code = "AD", Alpha3Code = "AND", CountryName = "Andorra", NationalityName = "Andorran" },
//                new Country { Id = 7,  Alpha2Code = "AO", Alpha3Code = "AGO", CountryName = "Angola", NationalityName = "Angolan" },
//                new Country { Id = 8,  Alpha2Code = "AG", Alpha3Code = "ATG", CountryName = "Antigua and Barbuda", NationalityName = "Antiguan or Barbudan" },
//                new Country { Id = 9,  Alpha2Code = "AZ", Alpha3Code = "AZE", CountryName = "Azerbaijan", NationalityName = "Azerbaijani, Azeri" },
//                new Country { Id = 10, Alpha2Code = "AR", Alpha3Code = "ARG", CountryName = "Argentina", NationalityName = "Argentine" },
//                new Country { Id = 11, Alpha2Code = "AU", Alpha3Code = "AUS", CountryName = "Australia", NationalityName = "Australian" },
//                new Country { Id = 12, Alpha2Code = "AT", Alpha3Code = "AUT", CountryName = "Austria", NationalityName = "Austrian" },
//                new Country { Id = 13, Alpha2Code = "BS", Alpha3Code = "BHS", CountryName = "Bahamas", NationalityName = "Bahamian" },
//                new Country { Id = 14, Alpha2Code = "BH", Alpha3Code = "BHR", CountryName = "Bahrain", NationalityName = "Bahraini" },
//                new Country { Id = 15, Alpha2Code = "BD", Alpha3Code = "BGD", CountryName = "Bangladesh", NationalityName = "Bangladeshi" },
//                new Country { Id = 16, Alpha2Code = "AM", Alpha3Code = "ARM", CountryName = "Armenia", NationalityName = "Armenian" },
//                new Country { Id = 17, Alpha2Code = "BB", Alpha3Code = "BRB", CountryName = "Barbados", NationalityName = "Barbadian" },
//                new Country { Id = 18, Alpha2Code = "BE", Alpha3Code = "BEL", CountryName = "Belgium", NationalityName = "Belgian" },
//                new Country { Id = 19, Alpha2Code = "BM", Alpha3Code = "BMU", CountryName = "Bermuda", NationalityName = "Bermudian, Bermudan" },
//                new Country { Id = 20, Alpha2Code = "BT", Alpha3Code = "BTN", CountryName = "Bhutan", NationalityName = "Bhutanese" },
//                new Country { Id = 21, Alpha2Code = "BO", Alpha3Code = "BOL", CountryName = "Bolivia (Plurinational State of)", NationalityName = "Bolivian" },
//                new Country { Id = 22, Alpha2Code = "BA", Alpha3Code = "BIH", CountryName = "Bosnia and Herzegovina", NationalityName = "Bosnian or Herzegovinian" },
//                new Country { Id = 23, Alpha2Code = "BW", Alpha3Code = "BWA", CountryName = "Botswana", NationalityName = "Motswana, Botswanan" },
//                new Country { Id = 24, Alpha2Code = "BV", Alpha3Code = "BVT", CountryName = "Bouvet Island", NationalityName = "Bouvet Island" },
//                new Country { Id = 25, Alpha2Code = "BR", Alpha3Code = "BRA", CountryName = "Brazil", NationalityName = "Brazilian" },
//                new Country { Id = 26, Alpha2Code = "BZ", Alpha3Code = "BLZ", CountryName = "Belize", NationalityName = "Belizean" },
//                new Country { Id = 27, Alpha2Code = "IO", Alpha3Code = "IOT", CountryName = "British Indian Ocean Territory", NationalityName = "BIOT" },
//                new Country { Id = 28, Alpha2Code = "SB", Alpha3Code = "SLB", CountryName = "Solomon Islands", NationalityName = "Solomon Island" },
//                new Country { Id = 29, Alpha2Code = "VG", Alpha3Code = "VGB", CountryName = "Virgin Islands (British)", NationalityName = "British Virgin Island" },
//                new Country { Id = 30, Alpha2Code = "BN", Alpha3Code = "BRN", CountryName = "Brunei Darussalam", NationalityName = "Bruneian" },
//                new Country { Id = 31, Alpha2Code = "BG", Alpha3Code = "BGR", CountryName = "Bulgaria", NationalityName = "Bulgarian" },
//                new Country { Id = 32, Alpha2Code = "MM", Alpha3Code = "MMR", CountryName = "Myanmar", NationalityName = "Burmese" },
//                new Country { Id = 33, Alpha2Code = "BI", Alpha3Code = "BDI", CountryName = "Burundi", NationalityName = "Burundian" },
//                new Country { Id = 34, Alpha2Code = "BY", Alpha3Code = "BLR", CountryName = "Belarus", NationalityName = "Belarusian" },
//                new Country { Id = 35, Alpha2Code = "KH", Alpha3Code = "KHM", CountryName = "Cambodia", NationalityName = "Cambodian" },
//                new Country { Id = 36, Alpha2Code = "CM", Alpha3Code = "CMR", CountryName = "Cameroon", NationalityName = "Cameroonian" },
//                new Country { Id = 37, Alpha2Code = "CA", Alpha3Code = "CAN", CountryName = "Canada", NationalityName = "Canadian" },
//                new Country { Id = 38, Alpha2Code = "CV", Alpha3Code = "CPV", CountryName = "Cabo Verde", NationalityName = "Cabo Verdean" },
//                new Country { Id = 39, Alpha2Code = "KY", Alpha3Code = "CYM", CountryName = "Cayman Islands", NationalityName = "Caymanian" },
//                new Country { Id = 40, Alpha2Code = "CF", Alpha3Code = "CAF", CountryName = "Central African Republic", NationalityName = "Central African" },
//                new Country { Id = 41, Alpha2Code = "LK", Alpha3Code = "LKA", CountryName = "Sri Lanka", NationalityName = "Sri Lankan" },
//                new Country { Id = 42, Alpha2Code = "TD", Alpha3Code = "TCD", CountryName = "Chad", NationalityName = "Chadian" },
//                new Country { Id = 43, Alpha2Code = "CL", Alpha3Code = "CHL", CountryName = "Chile", NationalityName = "Chilean" },
//                new Country { Id = 44, Alpha2Code = "CN", Alpha3Code = "CHN", CountryName = "China", NationalityName = "Chinese" },
//                new Country { Id = 45, Alpha2Code = "TW", Alpha3Code = "TWN", CountryName = "Taiwan, Province of China", NationalityName = "Chinese, Taiwanese" },
//                new Country { Id = 46, Alpha2Code = "CX", Alpha3Code = "CXR", CountryName = "Christmas Island", NationalityName = "Christmas Island" },
//                new Country { Id = 47, Alpha2Code = "CC", Alpha3Code = "CCK", CountryName = "Cocos (Keeling) Islands", NationalityName = "Cocos Island" },
//                new Country { Id = 48, Alpha2Code = "CO", Alpha3Code = "COL", CountryName = "Colombia", NationalityName = "Colombian" },
//                new Country { Id = 49, Alpha2Code = "KM", Alpha3Code = "COM", CountryName = "Comoros", NationalityName = "Comoran, Comorian" },
//                new Country { Id = 50, Alpha2Code = "YT", Alpha3Code = "MYT", CountryName = "Mayotte", NationalityName = "Mahoran" },
//                new Country { Id = 51, Alpha2Code = "CG", Alpha3Code = "COG", CountryName = "Congo (Republic of the)", NationalityName = "Congolese" },
//                new Country { Id = 52, Alpha2Code = "CD", Alpha3Code = "COD", CountryName = "Congo (Democratic Republic of the)", NationalityName = "Congolese" },
//                new Country { Id = 53, Alpha2Code = "CK", Alpha3Code = "COK", CountryName = "Cook Islands", NationalityName = "Cook Island" },
//                new Country { Id = 54, Alpha2Code = "CR", Alpha3Code = "CRI", CountryName = "Costa Rica", NationalityName = "Costa Rican" },
//                new Country { Id = 55, Alpha2Code = "HR", Alpha3Code = "HRV", CountryName = "Croatia", NationalityName = "Croatian" },
//                new Country { Id = 56, Alpha2Code = "CU", Alpha3Code = "CUB", CountryName = "Cuba", NationalityName = "Cuban" },
//                new Country { Id = 57, Alpha2Code = "CY", Alpha3Code = "CYP", CountryName = "Cyprus", NationalityName = "Cypriot" },
//                new Country { Id = 58, Alpha2Code = "CZ", Alpha3Code = "CZE", CountryName = "Czech Republic", NationalityName = "Czech" },
//                new Country { Id = 59, Alpha2Code = "BJ", Alpha3Code = "BEN", CountryName = "Benin", NationalityName = "Beninese, Beninois" },
//                new Country { Id = 60, Alpha2Code = "DK", Alpha3Code = "DNK", CountryName = "Denmark", NationalityName = "Danish" },
//                new Country { Id = 61, Alpha2Code = "DM", Alpha3Code = "DMA", CountryName = "Dominica", NationalityName = "Dominican" },
//                new Country { Id = 62, Alpha2Code = "DO", Alpha3Code = "DOM", CountryName = "Dominican Republic", NationalityName = "Dominican" },
//                new Country { Id = 63, Alpha2Code = "EC", Alpha3Code = "ECU", CountryName = "Ecuador", NationalityName = "Ecuadorian" },
//                new Country { Id = 64, Alpha2Code = "SV", Alpha3Code = "SLV", CountryName = "El Salvador", NationalityName = "Salvadoran" },
//                new Country { Id = 65, Alpha2Code = "GQ", Alpha3Code = "GNQ", CountryName = "Equatorial Guinea", NationalityName = "Equatorial Guinean, Equatoguinean" },
//                new Country { Id = 66, Alpha2Code = "ET", Alpha3Code = "ETH", CountryName = "Ethiopia", NationalityName = "Ethiopian" },
//                new Country { Id = 67, Alpha2Code = "ER", Alpha3Code = "ERI", CountryName = "Eritrea", NationalityName = "Eritrean" },
//                new Country { Id = 68, Alpha2Code = "EE", Alpha3Code = "EST", CountryName = "Estonia", NationalityName = "Estonian" },
//                new Country { Id = 69, Alpha2Code = "FO", Alpha3Code = "FRO", CountryName = "Faroe Islands", NationalityName = "Faroese" },
//                new Country { Id = 70, Alpha2Code = "FK", Alpha3Code = "FLK", CountryName = "Falkland Islands (Malvinas)", NationalityName = "Falkland Island" },
//                new Country { Id = 71, Alpha2Code = "GS", Alpha3Code = "SGS", CountryName = "South Georgia and the South Sandwich Islands", NationalityName = "South Georgia or South Sandwich Islands" },
//                new Country { Id = 72, Alpha2Code = "FJ", Alpha3Code = "FJI", CountryName = "Fiji", NationalityName = "Fijian" },
//                new Country { Id = 73, Alpha2Code = "FI", Alpha3Code = "FIN", CountryName = "Finland", NationalityName = "Finnish" },
//                new Country { Id = 74, Alpha2Code = "AX", Alpha3Code = "ALA", CountryName = "Åland Islands", NationalityName = "Åland Island" },
//                new Country { Id = 75, Alpha2Code = "FR", Alpha3Code = "FRA", CountryName = "France", NationalityName = "French" },
//                new Country { Id = 76, Alpha2Code = "GF", Alpha3Code = "GUF", CountryName = "French Guiana", NationalityName = "French Guianese" },
//                new Country { Id = 77, Alpha2Code = "PF", Alpha3Code = "PYF", CountryName = "French Polynesia", NationalityName = "French Polynesian" },
//                new Country { Id = 78, Alpha2Code = "TF", Alpha3Code = "ATF", CountryName = "French Southern Territories", NationalityName = "French Southern Territories" },
//                new Country { Id = 79, Alpha2Code = "DJ", Alpha3Code = "DJI", CountryName = "Djibouti", NationalityName = "Djiboutian" },
//                new Country { Id = 80, Alpha2Code = "GA", Alpha3Code = "GAB", CountryName = "Gabon", NationalityName = "Gabonese" },
//                new Country { Id = 81, Alpha2Code = "GE", Alpha3Code = "GEO", CountryName = "Georgia", NationalityName = "Georgian" },
//                new Country { Id = 82, Alpha2Code = "GM", Alpha3Code = "GMB", CountryName = "Gambia", NationalityName = "Gambian" },
//                new Country { Id = 83, Alpha2Code = "PS", Alpha3Code = "PSE", CountryName = "Palestine, State of", NationalityName = "Palestinian" },
//                new Country { Id = 84, Alpha2Code = "DE", Alpha3Code = "DEU", CountryName = "Germany", NationalityName = "German" },
//                new Country { Id = 85, Alpha2Code = "GH", Alpha3Code = "GHA", CountryName = "Ghana", NationalityName = "Ghanaian" },
//                new Country { Id = 86, Alpha2Code = "GI", Alpha3Code = "GIB", CountryName = "Gibraltar", NationalityName = "Gibraltar" },
//                new Country { Id = 87, Alpha2Code = "KI", Alpha3Code = "KIR", CountryName = "Kiribati", NationalityName = "I-Kiribati" },
//                new Country { Id = 88, Alpha2Code = "GR", Alpha3Code = "GRC", CountryName = "Greece", NationalityName = "Greek, Hellenic" },
//                new Country { Id = 89, Alpha2Code = "GL", Alpha3Code = "GRL", CountryName = "Greenland", NationalityName = "Greenlandic" },
//                new Country { Id = 90, Alpha2Code = "GD", Alpha3Code = "GRD", CountryName = "Grenada", NationalityName = "Grenadian" },
//                new Country { Id = 91, Alpha2Code = "GP", Alpha3Code = "GLP", CountryName = "Guadeloupe", NationalityName = "Guadeloupe" },
//                new Country { Id = 92, Alpha2Code = "GU", Alpha3Code = "GUM", CountryName = "Guam", NationalityName = "Guamanian, Guambat" },
//                new Country { Id = 93, Alpha2Code = "GT", Alpha3Code = "GTM", CountryName = "Guatemala", NationalityName = "Guatemalan" },
//                new Country { Id = 94, Alpha2Code = "GN", Alpha3Code = "GIN", CountryName = "Guinea", NationalityName = "Guinean" },
//                new Country { Id = 95, Alpha2Code = "GY", Alpha3Code = "GUY", CountryName = "Guyana", NationalityName = "Guyanese" },
//                new Country { Id = 96, Alpha2Code = "HT", Alpha3Code = "HTI", CountryName = "Haiti", NationalityName = "Haitian" },
//                new Country { Id = 97, Alpha2Code = "HM", Alpha3Code = "HMD", CountryName = "Heard Island and McDonald Islands", NationalityName = "Heard Island or McDonald Islands" },
//                new Country { Id = 98, Alpha2Code = "VA", Alpha3Code = "VAT", CountryName = "Vatican City State", NationalityName = "Vatican" },
//                new Country { Id = 99, Alpha2Code = "HN", Alpha3Code = "HND", CountryName = "Honduras", NationalityName = "Honduran" },
//                new Country { Id = 100, Alpha2Code ="HK", Alpha3Code = "HKG", CountryName = "Hong Kong", NationalityName = "Hong Kong, Hong Kongese" },
//                new Country { Id = 101, Alpha2Code ="HU", Alpha3Code = "HUN", CountryName = "Hungary", NationalityName = "Hungarian, Magyar" },
//                new Country { Id = 102, Alpha2Code ="IS", Alpha3Code = "ISL", CountryName = "Iceland", NationalityName = "Icelandic" },
//                new Country { Id = 103, Alpha2Code ="IN", Alpha3Code = "IND", CountryName = "India", NationalityName = "Indian" },
//                new Country { Id = 104, Alpha2Code ="ID", Alpha3Code = "IDN", CountryName = "Indonesia", NationalityName = "Indonesian" },
//                new Country { Id = 105, Alpha2Code ="IR", Alpha3Code = "IRN", CountryName = "Iran", NationalityName = "Iranian, Persian" },
//                new Country { Id = 106, Alpha2Code ="IQ", Alpha3Code = "IRQ", CountryName = "Iraq", NationalityName = "Iraqi" },
//                new Country { Id = 107, Alpha2Code ="IE", Alpha3Code = "IRL", CountryName = "Ireland", NationalityName = "Irish" },
//                new Country { Id = 108, Alpha2Code ="IL", Alpha3Code = "ISR", CountryName = "Israel", NationalityName = "Israeli" },
//                new Country { Id = 109, Alpha2Code ="IT", Alpha3Code = "ITA", CountryName = "Italy", NationalityName = "Italian" },
//                new Country { Id = 110, Alpha2Code ="CI", Alpha3Code = "CIV", CountryName = "Cote d", NationalityName = "Ivoire or Ivorian" },
//                new Country { Id = 111, Alpha2Code ="JM", Alpha3Code = "JAM", CountryName = "Jamaica", NationalityName = "Jamaican" },
//                new Country { Id = 112, Alpha2Code ="JP", Alpha3Code = "JPN", CountryName = "Japan", NationalityName = "Japanese" },
//                new Country { Id = 113, Alpha2Code ="KZ", Alpha3Code = "KAZ", CountryName = "Kazakhstan", NationalityName = "Kazakhstani, Kazakh" },
//                new Country { Id = 114, Alpha2Code ="JO", Alpha3Code = "JOR", CountryName = "Jordan", NationalityName = "Jordanian" },
//                new Country { Id = 115, Alpha2Code ="KE", Alpha3Code = "KEN", CountryName = "Kenya", NationalityName = "Kenyan" },
//                new Country { Id = 116, Alpha2Code ="KP", Alpha3Code = "PRK", CountryName = "Korea (Democratic Peoples Republic of)", NationalityName = "North Korean" },
//                new Country { Id = 117, Alpha2Code ="KR", Alpha3Code = "KOR", CountryName = "Korea (Republic of)", NationalityName = "South Korean" },
//                new Country { Id = 118, Alpha2Code ="KW", Alpha3Code = "KWT", CountryName = "Kuwait", NationalityName = "Kuwaiti" },
//                new Country { Id = 119, Alpha2Code ="KG", Alpha3Code = "KGZ", CountryName = "Kyrgyzstan", NationalityName = "Kyrgyzstani, Kyrgyz, Kirgiz, Kirghiz" },
//                new Country { Id = 120, Alpha2Code ="LA", Alpha3Code = "LAO", CountryName = "Lao Peoples Democratic Republic", NationalityName = "Lao, Laotian" },
//                new Country { Id = 121, Alpha2Code ="LB", Alpha3Code = "LBN", CountryName = "Lebanon", NationalityName = "Lebanese" },
//                new Country { Id = 122, Alpha2Code ="LS", Alpha3Code = "LSO", CountryName = "Lesotho", NationalityName = "Basotho" },
//                new Country { Id = 123, Alpha2Code ="LV", Alpha3Code = "LVA", CountryName = "Latvia", NationalityName = "Latvian" },
//                new Country { Id = 124, Alpha2Code ="LR", Alpha3Code = "LBR", CountryName = "Liberia", NationalityName = "Liberian" },
//                new Country { Id = 125, Alpha2Code ="LY", Alpha3Code = "LBY", CountryName = "Libya", NationalityName = "Libyan" },
//                new Country { Id = 126, Alpha2Code ="LI", Alpha3Code = "LIE", CountryName = "Liechtenstein", NationalityName = "Liechtenstein" },
//                new Country { Id = 127, Alpha2Code ="LT", Alpha3Code = "LTU", CountryName = "Lithuania", NationalityName = "Lithuanian" },
//                new Country { Id = 128, Alpha2Code ="LU", Alpha3Code = "LUX", CountryName = "Luxembourg", NationalityName = "Luxembourg, Luxembourgish" },
//                new Country { Id = 129, Alpha2Code ="MO", Alpha3Code = "MAC", CountryName = "Macao", NationalityName = "Macanese, Chinese" },
//                new Country { Id = 130, Alpha2Code ="MG", Alpha3Code = "MDG", CountryName = "Madagascar", NationalityName = "Malagasy" },
//                new Country { Id = 131, Alpha2Code ="MW", Alpha3Code = "MWI", CountryName = "Malawi", NationalityName = "Malawian" },
//                new Country { Id = 132, Alpha2Code ="MY", Alpha3Code = "MYS", CountryName = "Malaysia", NationalityName = "Malaysian" },
//                new Country { Id = 133, Alpha2Code ="MV", Alpha3Code = "MDV", CountryName = "Maldives", NationalityName = "Maldivian" },
//                new Country { Id = 134, Alpha2Code ="ML", Alpha3Code = "MLI", CountryName = "Mali", NationalityName = "Malian, Malinese" },
//                new Country { Id = 135, Alpha2Code ="MT", Alpha3Code = "MLT", CountryName = "Malta", NationalityName = "Maltese" },
//                new Country { Id = 136, Alpha2Code ="MQ", Alpha3Code = "MTQ", CountryName = "Martinique", NationalityName = "Martiniquais, Martinican" },
//                new Country { Id = 137, Alpha2Code ="MR", Alpha3Code = "MRT", CountryName = "Mauritania", NationalityName = "Mauritanian" },
//                new Country { Id = 138, Alpha2Code ="MU", Alpha3Code = "MUS", CountryName = "Mauritius", NationalityName = "Mauritian" },
//                new Country { Id = 139, Alpha2Code ="MX", Alpha3Code = "MEX", CountryName = "Mexico", NationalityName = "Mexican" },
//                new Country { Id = 140, Alpha2Code ="MC", Alpha3Code = "MCO", CountryName = "Monaco", NationalityName = "Monégasque, Monacan" },
//                new Country { Id = 141, Alpha2Code ="MN", Alpha3Code = "MNG", CountryName = "Mongolia", NationalityName = "Mongolian" },
//                new Country { Id = 142, Alpha2Code ="MD", Alpha3Code = "MDA", CountryName = "Moldova (Republic of)", NationalityName = "Moldovan" },
//                new Country { Id = 143, Alpha2Code ="ME", Alpha3Code = "MNE", CountryName = "Montenegro", NationalityName = "Montenegrin" },
//                new Country { Id = 144, Alpha2Code ="MS", Alpha3Code = "MSR", CountryName = "Montserrat", NationalityName = "Montserratian" },
//                new Country { Id = 145, Alpha2Code ="MA", Alpha3Code = "MAR", CountryName = "Morocco", NationalityName = "Moroccan" },
//                new Country { Id = 146, Alpha2Code ="MZ", Alpha3Code = "MOZ", CountryName = "Mozambique", NationalityName = "Mozambican" },
//                new Country { Id = 147, Alpha2Code ="OM", Alpha3Code = "OMN", CountryName = "Oman", NationalityName = "Omani" },
//                new Country { Id = 148, Alpha2Code ="NA", Alpha3Code = "NAM", CountryName = "Namibia", NationalityName = "Namibian" },
//                new Country { Id = 149, Alpha2Code ="NR", Alpha3Code = "NRU", CountryName = "Nauru", NationalityName = "Nauruan" },
//                new Country { Id = 150, Alpha2Code ="NP", Alpha3Code = "NPL", CountryName = "Nepal", NationalityName = "Nepali, Nepalese" },
//                new Country { Id = 151, Alpha2Code ="NL", Alpha3Code = "NLD", CountryName = "Netherlands", NationalityName = "Dutch, Netherlandic" },
//                new Country { Id = 152, Alpha2Code ="CW", Alpha3Code = "CUW", CountryName = "Curaçao", NationalityName = "Curaçaoan" },
//                new Country { Id = 153, Alpha2Code ="AW", Alpha3Code = "ABW", CountryName = "Aruba", NationalityName = "Aruban" },
//                new Country { Id = 154, Alpha2Code ="SX", Alpha3Code = "SXM", CountryName = "Sint Maarten (Dutch part)", NationalityName = "Sint Maarten" },
//                new Country { Id = 155, Alpha2Code ="BQ", Alpha3Code = "BES", CountryName = "Bonaire, Sint Eustatius and Saba", NationalityName = "Bonaire" },
//                new Country { Id = 156, Alpha2Code ="NC", Alpha3Code = "NCL", CountryName = "New Caledonia", NationalityName = "New Caledonian" },
//                new Country { Id = 157, Alpha2Code ="VU", Alpha3Code = "VUT", CountryName = "Vanuatu", NationalityName = "Ni-Vanuatu, Vanuatuan" },
//                new Country { Id = 158, Alpha2Code ="NZ", Alpha3Code = "NZL", CountryName = "New Zealand", NationalityName = "New Zealand, NZ" },
//                new Country { Id = 159, Alpha2Code ="NI", Alpha3Code = "NIC", CountryName = "Nicaragua", NationalityName = "Nicaraguan" },
//                new Country { Id = 160, Alpha2Code ="NE", Alpha3Code = "NER", CountryName = "Niger", NationalityName = "Nigerien" },
//                new Country { Id = 161, Alpha2Code ="NG", Alpha3Code = "NGA", CountryName = "Nigeria", NationalityName = "Nigerian" },
//                new Country { Id = 162, Alpha2Code ="NU", Alpha3Code = "NIU", CountryName = "Niue", NationalityName = "Niuean" },
//                new Country { Id = 163, Alpha2Code ="NF", Alpha3Code = "NFK", CountryName = "Norfolk Island", NationalityName = "Norfolk Island" },
//                new Country { Id = 164, Alpha2Code ="NO", Alpha3Code = "NOR", CountryName = "Norway", NationalityName = "Norwegian" },
//                new Country { Id = 165, Alpha2Code ="MP", Alpha3Code = "MNP", CountryName = "Northern Mariana Islands", NationalityName = "Northern Marianan" },
//                new Country { Id = 166, Alpha2Code ="UM", Alpha3Code = "UMI", CountryName = "United States Minor Outlying Islands", NationalityName = "American" },
//                new Country { Id = 167, Alpha2Code ="FM", Alpha3Code = "FSM", CountryName = "Micronesia (Federated States of)", NationalityName = "Micronesian" },
//                new Country { Id = 168, Alpha2Code ="MH", Alpha3Code = "MHL", CountryName = "Marshall Islands", NationalityName = "Marshallese" },
//                new Country { Id = 169, Alpha2Code ="PW", Alpha3Code = "PLW", CountryName = "Palau", NationalityName = "Palauan" },
//                new Country { Id = 170, Alpha2Code ="PK", Alpha3Code = "PAK", CountryName = "Pakistan", NationalityName = "Pakistani" },
//                new Country { Id = 171, Alpha2Code ="PA", Alpha3Code = "PAN", CountryName = "Panama", NationalityName = "Panamanian" },
//                new Country { Id = 172, Alpha2Code ="PG", Alpha3Code = "PNG", CountryName = "Papua New Guinea", NationalityName = "Papua New Guinean, Papuan" },
//                new Country { Id = 173, Alpha2Code ="PY", Alpha3Code = "PRY", CountryName = "Paraguay", NationalityName = "Paraguayan" },
//                new Country { Id = 174, Alpha2Code ="PE", Alpha3Code = "PER", CountryName = "Peru", NationalityName = "Peruvian" },
//                new Country { Id = 175, Alpha2Code ="PH", Alpha3Code = "PHL", CountryName = "Philippines", NationalityName = "Philippine, Filipino" },
//                new Country { Id = 176, Alpha2Code ="PN", Alpha3Code = "PCN", CountryName = "Pitcairn", NationalityName = "Pitcairn Island" },
//                new Country { Id = 177, Alpha2Code ="PL", Alpha3Code = "POL", CountryName = "Poland", NationalityName = "Polish" },
//                new Country { Id = 178, Alpha2Code ="PT", Alpha3Code = "PRT", CountryName = "Portugal", NationalityName = "Portuguese" },
//                new Country { Id = 179, Alpha2Code ="GW", Alpha3Code = "GNB", CountryName = "Guinea-Bissau", NationalityName = "Bissau-Guinean" },
//                new Country { Id = 180, Alpha2Code ="TL", Alpha3Code = "TLS", CountryName = "Timor-Leste", NationalityName = "Timorese" },
//                new Country { Id = 181, Alpha2Code ="PR", Alpha3Code = "PRI", CountryName = "Puerto Rico", NationalityName = "Puerto Rican" },
//                new Country { Id = 182, Alpha2Code ="QA", Alpha3Code = "QAT", CountryName = "Qatar", NationalityName = "Qatari" },
//                new Country { Id = 183, Alpha2Code ="RE", Alpha3Code = "REU", CountryName = "Réunion", NationalityName = "Réunionese, Réunionnais" },
//                new Country { Id = 184, Alpha2Code ="RO", Alpha3Code = "ROU", CountryName = "Romania", NationalityName = "Romanian" },
//                new Country { Id = 185, Alpha2Code ="RU", Alpha3Code = "RUS", CountryName = "Russian Federation", NationalityName = "Russian" },
//                new Country { Id = 186, Alpha2Code ="RW", Alpha3Code = "RWA", CountryName = "Rwanda", NationalityName = "Rwandan" },
//                new Country { Id = 187, Alpha2Code ="BL", Alpha3Code = "BLM", CountryName = "Saint Barthélemy", NationalityName = "Barthélemois" },
//                new Country { Id = 188, Alpha2Code ="SH", Alpha3Code = "SHN", CountryName = "Saint Helena, Ascension and Tristan da Cunha", NationalityName = "Saint Helenian" },
//                new Country { Id = 189, Alpha2Code ="KN", Alpha3Code = "KNA", CountryName = "Saint Kitts and Nevis", NationalityName = "Kittitian or Nevisian" },
//                new Country { Id = 190, Alpha2Code ="AI", Alpha3Code = "AIA", CountryName = "Anguilla", NationalityName = "Anguillan" },
//                new Country { Id = 191, Alpha2Code ="LC", Alpha3Code = "LCA", CountryName = "Saint Lucia", NationalityName = "Saint Lucian" },
//                new Country { Id = 192, Alpha2Code ="MF", Alpha3Code = "MAF", CountryName = "Saint Martin (French part)", NationalityName = "Saint-Martinoise" },
//                new Country { Id = 193, Alpha2Code ="PM", Alpha3Code = "SPM", CountryName = "Saint Pierre and Miquelon", NationalityName = "Saint-Pierrais or Miquelonnais" },
//                new Country { Id = 194, Alpha2Code ="VC", Alpha3Code = "VCT", CountryName = "Saint Vincent and the Grenadines", NationalityName = "Saint Vincentian, Vincentian" },
//                new Country { Id = 195, Alpha2Code ="SM", Alpha3Code = "SMR", CountryName = "San Marino", NationalityName = "Sammarinese" },
//                new Country { Id = 196, Alpha2Code ="ST", Alpha3Code = "STP", CountryName = "Sao Tome and Principe", NationalityName = "São Toméan" },
//                new Country { Id = 197, Alpha2Code ="SA", Alpha3Code = "SAU", CountryName = "Saudi Arabia", NationalityName = "Saudi, Saudi Arabian" },
//                new Country { Id = 198, Alpha2Code ="SN", Alpha3Code = "SEN", CountryName = "Senegal", NationalityName = "Senegalese" },
//                new Country { Id = 199, Alpha2Code ="RS", Alpha3Code = "SRB", CountryName = "Serbia", NationalityName = "Serbian" },
//                new Country { Id = 200, Alpha2Code ="SC", Alpha3Code = "SYC", CountryName = "Seychelles", NationalityName = "Seychellois" }
//            };
//            return countries;
//        }
//        public static List<Division> GetDivisions()
//        {
//            List<Division> divisions = new List<Division>()
//            {
//                new Division { Id = 1, CountryId = 15, DivisionName = "Barishal" },
//                new Division { Id = 2, CountryId = 15, DivisionName = "Chattogram" },
//                new Division { Id = 3, CountryId = 15, DivisionName = "Dhaka" },
//                new Division { Id = 4, CountryId = 15, DivisionName = "Khulna" },
//                new Division { Id = 5, CountryId = 15, DivisionName = "Rajshahi" },
//                new Division { Id = 6, CountryId = 15, DivisionName = "Rangpur" },
//                new Division { Id = 7, CountryId = 15, DivisionName = "Sylhet" },
//                new Division { Id = 8, CountryId = 15, DivisionName = "Mymensingh" },
//            };
//            return divisions;
//        }
//        public static List<District> GetDistricts()
//        {
//            List<District> districts = new List<District>()
//            {
//                new District { Id = 1,  DivisionId = 3, DistrictName = "Dhaka", CountryId = 15 },
//                new District { Id = 2,  DivisionId = 3, DistrictName = "Faridpur", CountryId = 15 },
//                new District { Id = 3,  DivisionId = 3, DistrictName = "Gazipur", CountryId = 15 },
//                new District { Id = 4,  DivisionId = 3, DistrictName = "Gopalganj", CountryId = 15 },
//                new District { Id = 5,  DivisionId = 8, DistrictName = "Jamalpur", CountryId = 15 },
//                new District { Id = 6,  DivisionId = 3, DistrictName = "Kishoreganj", CountryId = 15 },
//                new District { Id = 7,  DivisionId = 3, DistrictName = "Madaripur", CountryId = 15 },
//                new District { Id = 8,  DivisionId = 3, DistrictName = "Manikganj", CountryId = 15 },
//                new District { Id = 9,  DivisionId = 3, DistrictName = "Munshiganj", CountryId = 15 },
//                new District { Id = 10, DivisionId = 8, DistrictName = "Mymensingh", CountryId = 15 },
//                new District { Id = 11, DivisionId = 3, DistrictName = "Narayanganj", CountryId = 15 },
//                new District { Id = 12, DivisionId = 3, DistrictName = "Narsingdi", CountryId = 15 },
//                new District { Id = 13, DivisionId = 8, DistrictName = "Netrakona", CountryId = 15 },
//                new District { Id = 14, DivisionId = 3, DistrictName = "Rajbari", CountryId = 15 },
//                new District { Id = 15, DivisionId = 3, DistrictName = "Shariatpur", CountryId = 15 },
//                new District { Id = 16, DivisionId = 8, DistrictName = "Sherpur", CountryId = 15 },
//                new District { Id = 17, DivisionId = 3, DistrictName = "Tangail", CountryId = 15 },
//                new District { Id = 18, DivisionId = 5, DistrictName = "Bogura", CountryId = 15 },
//                new District { Id = 19, DivisionId = 5, DistrictName = "Joypurhat", CountryId = 15 },
//                new District { Id = 20, DivisionId = 5, DistrictName = "Naogaon", CountryId = 15 },
//                new District { Id = 21, DivisionId = 5, DistrictName = "Natore", CountryId = 15 },
//                new District { Id = 22, DivisionId = 5, DistrictName = "Chapai Nawabganj", CountryId = 15 },
//                new District { Id = 23, DivisionId = 5, DistrictName = "Pabna", CountryId = 15 },
//                new District { Id = 24, DivisionId = 5, DistrictName = "Rajshahi", CountryId = 15 },
//                new District { Id = 25, DivisionId = 5, DistrictName = "Sirajganj", CountryId = 15 },
//                new District { Id = 26, DivisionId = 6, DistrictName = "Dinajpur", CountryId = 15 },
//                new District { Id = 27, DivisionId = 6, DistrictName = "Gaibandha", CountryId = 15 },
//                new District { Id = 28, DivisionId = 6, DistrictName = "Kurigram", CountryId = 15 },
//                new District { Id = 29, DivisionId = 6, DistrictName = "Lalmonirhat", CountryId = 15 },
//                new District { Id = 30, DivisionId = 6, DistrictName = "Nilphamari", CountryId = 15 },
//                new District { Id = 31, DivisionId = 6, DistrictName = "Panchagarh", CountryId = 15 },
//                new District { Id = 32, DivisionId = 6, DistrictName = "Rangpur", CountryId = 15 },
//                new District { Id = 33, DivisionId = 6, DistrictName = "Thakurgaon", CountryId = 15 },
//                new District { Id = 34, DivisionId = 1, DistrictName = "Barguna", CountryId = 15 },
//                new District { Id = 35, DivisionId = 1, DistrictName = "Barishal", CountryId = 15 },
//                new District { Id = 36, DivisionId = 1, DistrictName = "Bhola", CountryId = 15 },
//                new District { Id = 37, DivisionId = 1, DistrictName = "Jhalokati", CountryId = 15 },
//                new District { Id = 38, DivisionId = 1, DistrictName = "Patuakhali", CountryId = 15 },
//                new District { Id = 39, DivisionId = 1, DistrictName = "Pirojpur", CountryId = 15 },
//                new District { Id = 40, DivisionId = 2, DistrictName = "Bandarban", CountryId = 15 },
//                new District { Id = 41, DivisionId = 2, DistrictName = "Brahmanbaria", CountryId = 15 },
//                new District { Id = 42, DivisionId = 2, DistrictName = "Chandpur", CountryId = 15 },
//                new District { Id = 43, DivisionId = 2, DistrictName = "Chattogram", CountryId = 15 },
//                new District { Id = 44, DivisionId = 2, DistrictName = "Cumilla", CountryId = 15 },
//                new District { Id = 45, DivisionId = 2, DistrictName = "Cox''s Bazar", CountryId = 15 },
//                new District { Id = 46, DivisionId = 2, DistrictName = "Feni", CountryId = 15 },
//                new District { Id = 47, DivisionId = 2, DistrictName = "Khagrachari", CountryId = 15 },
//                new District { Id = 48, DivisionId = 2, DistrictName = "Lakshmipur", CountryId = 15 },
//                new District { Id = 49, DivisionId = 2, DistrictName = "Noakhali", CountryId = 15 },
//                new District { Id = 50, DivisionId = 2, DistrictName = "Rangamati", CountryId = 15 },
//                new District { Id = 51, DivisionId = 7, DistrictName = "Habiganj", CountryId = 15 },
//                new District { Id = 52, DivisionId = 7, DistrictName = "Moulvibazar", CountryId = 15 },
//                new District { Id = 53, DivisionId = 7, DistrictName = "Sunamganj", CountryId = 15 },
//                new District { Id = 54, DivisionId = 7, DistrictName = "Sylhet", CountryId = 15 },
//                new District { Id = 55, DivisionId = 4, DistrictName = "Bagerhat", CountryId = 15 },
//                new District { Id = 56, DivisionId = 4, DistrictName = "Chuadanga", CountryId = 15 },
//                new District { Id = 57, DivisionId = 4, DistrictName = "Jashore", CountryId = 15 },
//                new District { Id = 58, DivisionId = 4, DistrictName = "Jhenaidah", CountryId = 15 },
//                new District { Id = 59, DivisionId = 4, DistrictName = "Khulna", CountryId = 15 },
//                new District { Id = 60, DivisionId = 4, DistrictName = "Kushtia", CountryId = 15 },
//                new District { Id = 61, DivisionId = 4, DistrictName = "Magura", CountryId = 15 },
//                new District { Id = 62, DivisionId = 4, DistrictName = "Meherpur", CountryId = 15 },
//                new District { Id = 63, DivisionId = 4, DistrictName = "Narail", CountryId = 15 },
//                new District { Id = 64, DivisionId = 4, DistrictName = "Satkhira", CountryId = 15 }
//            };
//            return districts;
//        }
//        public static List<DistrictUpazila> GetDistrictUpazilas()
//        {
//            List<DistrictUpazila> districtUpazilas = new List<DistrictUpazila>()
//            {
//                new DistrictUpazila{Id  =   1   ,    DistrictId     =   1   ,    UpazilaName    =    "Dhaka" }  ,
//                new DistrictUpazila{Id  =   2   ,    DistrictId     =   1   ,    UpazilaName    =    "Dhamrai" }    ,
//                new DistrictUpazila{Id  =   3   ,    DistrictId     =   1   ,    UpazilaName    =    "Dhanmondi" }  ,
//                new DistrictUpazila{Id  =   4   ,    DistrictId     =   1   ,    UpazilaName    =    "Gulshan" }    ,
//                new DistrictUpazila{Id  =   5   ,    DistrictId     =   1   ,    UpazilaName    =    "Jatrabari" }  ,
//                new DistrictUpazila{Id  =   6   ,    DistrictId     =   1   ,    UpazilaName    =    "Joypara" }    ,
//                new DistrictUpazila{Id  =   7   ,    DistrictId     =   1   ,    UpazilaName    =    "Kalabagan (Old New market)" } ,
//                new DistrictUpazila{Id  =   8   ,    DistrictId     =   1   ,    UpazilaName    =    "Keraniganj" } ,
//                new DistrictUpazila{Id  =   9   ,    DistrictId     =   1   ,    UpazilaName    =    "Khilgaon" }   ,
//                new DistrictUpazila{Id  =   10  ,    DistrictId     =   1   ,    UpazilaName    =    "Khilkhet" }   ,
//                new DistrictUpazila{Id  =   11  ,    DistrictId     =   1   ,    UpazilaName    =    "Lalbag" } ,
//                new DistrictUpazila{Id  =   12  ,    DistrictId     =   1   ,    UpazilaName    =    "Mirpur" } ,
//                new DistrictUpazila{Id  =   13  ,    DistrictId     =   1   ,    UpazilaName    =    "Mohammadpur" }    ,
//                new DistrictUpazila{Id  =   14  ,    DistrictId     =   1   ,    UpazilaName    =    "Motijheel" }  ,
//                new DistrictUpazila{Id  =   15  ,    DistrictId     =   1   ,    UpazilaName    =    "Nawabganj" }  ,
//                new DistrictUpazila{Id  =   16  ,    DistrictId     =   1   ,    UpazilaName    =    "Palton" } ,
//                new DistrictUpazila{Id  =   17  ,    DistrictId     =   1   ,    UpazilaName    =    "Ramna" }  ,
//                new DistrictUpazila{Id  =   18  ,    DistrictId     =   1   ,    UpazilaName    =    "Sabujbag" }   ,
//                new DistrictUpazila{Id  =   19  ,    DistrictId     =   1   ,    UpazilaName    =    "Savar" }  ,
//                new DistrictUpazila{Id  =   20  ,    DistrictId     =   1   ,    UpazilaName    =    "Sutrapur" }   ,
//                new DistrictUpazila{Id  =   21  ,    DistrictId     =   1   ,    UpazilaName    =    "Tejgaon" }    ,
//                new DistrictUpazila{Id  =   22  ,    DistrictId     =   1   ,    UpazilaName    =    "Tejgaon Industrial Area" }    ,
//                new DistrictUpazila{Id  =   23  ,    DistrictId     =   1   ,    UpazilaName    =    "Uttara" } ,
//                new DistrictUpazila{Id  =   24  ,    DistrictId     =   2   ,    UpazilaName    =    "Alfadanga" }  ,
//                new DistrictUpazila{Id  =   25  ,    DistrictId     =   2   ,    UpazilaName    =    "Bhanga" } ,
//                new DistrictUpazila{Id  =   26  ,    DistrictId     =   2   ,    UpazilaName    =    "Boalmari" }   ,
//                new DistrictUpazila{Id  =   27  ,    DistrictId     =   2   ,    UpazilaName    =    "Charbhadrasan" }  ,
//                new DistrictUpazila{Id  =   28  ,    DistrictId     =   2   ,    UpazilaName    =    "Faridpur Sadar" } ,
//                new DistrictUpazila{Id  =   29  ,    DistrictId     =   2   ,    UpazilaName    =    "Madukhali" }  ,
//                new DistrictUpazila{Id  =   30  ,    DistrictId     =   2   ,    UpazilaName    =    "Nagarkanda" } ,
//                new DistrictUpazila{Id  =   31  ,    DistrictId     =   2   ,    UpazilaName    =    "Sadarpur" }   ,
//                new DistrictUpazila{Id  =   32  ,    DistrictId     =   2   ,    UpazilaName    =    "Shriangan" }  ,
//                new DistrictUpazila{Id  =   33  ,    DistrictId     =   3   ,    UpazilaName    =    "Gazipur Sadar" }  ,
//                new DistrictUpazila{Id  =   34  ,    DistrictId     =   3   ,    UpazilaName    =    "Kaliakaar" }  ,
//                new DistrictUpazila{Id  =   35  ,    DistrictId     =   3   ,    UpazilaName    =    "Kaliganj" }   ,
//                new DistrictUpazila{Id  =   36  ,    DistrictId     =   3   ,    UpazilaName    =    "Kapashia" }   ,
//                new DistrictUpazila{Id  =   37  ,    DistrictId     =   3   ,    UpazilaName    =    "Monnunagar" } ,
//                new DistrictUpazila{Id  =   38  ,    DistrictId     =   3   ,    UpazilaName    =    "Sreepur" }    ,
//                new DistrictUpazila{Id  =   39  ,    DistrictId     =   3   ,    UpazilaName    =    "Sripur" } ,
//                new DistrictUpazila{Id  =   40  ,    DistrictId     =   3   ,    UpazilaName    =    "Turag" }  ,
//                new DistrictUpazila{Id  =   41  ,    DistrictId     =   4   ,    UpazilaName    =    "Gopalganj Sadar" }    ,
//                new DistrictUpazila{Id  =   42  ,    DistrictId     =   4   ,    UpazilaName    =    "Kashiani" }   ,
//                new DistrictUpazila{Id  =   43  ,    DistrictId     =   4   ,    UpazilaName    =    "Kotalipara" } ,
//                new DistrictUpazila{Id  =   44  ,    DistrictId     =   4   ,    UpazilaName    =    "Maksudpur" }  ,
//                new DistrictUpazila{Id  =   45  ,    DistrictId     =   4   ,    UpazilaName    =    "Muksudpur" }  ,
//                new DistrictUpazila{Id  =   46  ,    DistrictId     =   4   ,    UpazilaName    =    "Tungipara" }  ,
//                new DistrictUpazila{Id  =   47  ,    DistrictId     =   6   ,    UpazilaName    =    "Bajitpur" }   ,
//                new DistrictUpazila{Id  =   48  ,    DistrictId     =   6   ,    UpazilaName    =    "Bhairob" }    ,
//                new DistrictUpazila{Id  =   49  ,    DistrictId     =   6   ,    UpazilaName    =    "Hossenpur" }  ,
//                new DistrictUpazila{Id  =   50  ,    DistrictId     =   6   ,    UpazilaName    =    "Itna" }   ,
//                new DistrictUpazila{Id  =   51  ,    DistrictId     =   6   ,    UpazilaName    =    "Karimganj" }  ,
//                new DistrictUpazila{Id  =   52  ,    DistrictId     =   6   ,    UpazilaName    =    "Katiadi" }    ,
//                new DistrictUpazila{Id  =   53  ,    DistrictId     =   6   ,    UpazilaName    =    "Kishoreganj Sadar" }  ,
//                new DistrictUpazila{Id  =   54  ,    DistrictId     =   6   ,    UpazilaName    =    "Kuliarchar" } ,
//                new DistrictUpazila{Id  =   55  ,    DistrictId     =   6   ,    UpazilaName    =    "Mithamoin" }  ,
//                new DistrictUpazila{Id  =   56  ,    DistrictId     =   6   ,    UpazilaName    =    "Nikli" }  ,
//                new DistrictUpazila{Id  =   57  ,    DistrictId     =   6   ,    UpazilaName    =    "Ostagram" }   ,
//                new DistrictUpazila{Id  =   58  ,    DistrictId     =   6   ,    UpazilaName    =    "Pakundia" }   ,
//                new DistrictUpazila{Id  =   59  ,    DistrictId     =   6   ,    UpazilaName    =    "Tarial" } ,
//                new DistrictUpazila{Id  =   60  ,    DistrictId     =   7   ,    UpazilaName    =    "Barhamganj" } ,
//                new DistrictUpazila{Id  =   61  ,    DistrictId     =   7   ,    UpazilaName    =    "kalkini" }    ,
//                new DistrictUpazila{Id  =   62  ,    DistrictId     =   7   ,    UpazilaName    =    "Madaripur Sadar" }    ,
//                new DistrictUpazila{Id  =   63  ,    DistrictId     =   7   ,    UpazilaName    =    "Rajoir" } ,
//                new DistrictUpazila{Id  =   64  ,    DistrictId     =   8   ,    UpazilaName    =    "Doulatpur" }  ,
//                new DistrictUpazila{Id  =   65  ,    DistrictId     =   8   ,    UpazilaName    =    "Ghior" }  ,
//                new DistrictUpazila{Id  =   66  ,    DistrictId     =   8   ,    UpazilaName    =    "Lechhraganj" }    ,
//                new DistrictUpazila{Id  =   67  ,    DistrictId     =   8   ,    UpazilaName    =    "Manikganj Sadar" }    ,
//                new DistrictUpazila{Id  =   68  ,    DistrictId     =   8   ,    UpazilaName    =    "Saturia" }    ,
//                new DistrictUpazila{Id  =   69  ,    DistrictId     =   8   ,    UpazilaName    =    "Shibloya" }   ,
//                new DistrictUpazila{Id  =   70  ,    DistrictId     =   8   ,    UpazilaName    =    "Singari" }    ,
//                new DistrictUpazila{Id  =   71  ,    DistrictId     =   9   ,    UpazilaName    =    "Gajaria" }    ,
//                new DistrictUpazila{Id  =   72  ,    DistrictId     =   9   ,    UpazilaName    =    "Lohajong" }   ,
//                new DistrictUpazila{Id  =   73  ,    DistrictId     =   9   ,    UpazilaName    =    "Munshiganj Sadar" }   ,
//                new DistrictUpazila{Id  =   74  ,    DistrictId     =   9   ,    UpazilaName    =    "Sirajdikhan" }    ,
//                new DistrictUpazila{Id  =   75  ,    DistrictId     =   9   ,    UpazilaName    =    "Sreenagar" }  ,
//                new DistrictUpazila{Id  =   76  ,    DistrictId     =   9   ,    UpazilaName    =    "Tangibari" }  ,
//                new DistrictUpazila{Id  =   77  ,    DistrictId     =   11  ,    UpazilaName    =    "Araihazar" }  ,
//                new DistrictUpazila{Id  =   78  ,    DistrictId     =   11  ,    UpazilaName    =    "Baidder Bazar" }  ,
//                new DistrictUpazila{Id  =   79  ,    DistrictId     =   11  ,    UpazilaName    =    "Bandar" } ,
//                new DistrictUpazila{Id  =   80  ,    DistrictId     =   11  ,    UpazilaName    =    "Fatullah" }   ,
//                new DistrictUpazila{Id  =   81  ,    DistrictId     =   11  ,    UpazilaName    =    "Narayanganj Sadar" }  ,
//                new DistrictUpazila{Id  =   82  ,    DistrictId     =   11  ,    UpazilaName    =    "Rupganj" }    ,
//                new DistrictUpazila{Id  =   83  ,    DistrictId     =   11  ,    UpazilaName    =    "Siddirganj" } ,
//                new DistrictUpazila{Id  =   84  ,    DistrictId     =   11  ,    UpazilaName    =    "Sonargaon" }  ,
//                new DistrictUpazila{Id  =   85  ,    DistrictId     =   12  ,    UpazilaName    =    "Belabo" } ,
//                new DistrictUpazila{Id  =   86  ,    DistrictId     =   12  ,    UpazilaName    =    "Madhabdi" }   ,
//                new DistrictUpazila{Id  =   87  ,    DistrictId     =   12  ,    UpazilaName    =    "Monohordi" }  ,
//                new DistrictUpazila{Id  =   88  ,    DistrictId     =   12  ,    UpazilaName    =    "Narsingdi Sadar" }    ,
//                new DistrictUpazila{Id  =   89  ,    DistrictId     =   12  ,    UpazilaName    =    "Palash" } ,
//                new DistrictUpazila{Id  =   90  ,    DistrictId     =   12  ,    UpazilaName    =    "Raypura" }    ,
//                new DistrictUpazila{Id  =   91  ,    DistrictId     =   12  ,    UpazilaName    =    "Shibpur" }    ,
//                new DistrictUpazila{Id  =   92  ,    DistrictId     =   14  ,    UpazilaName    =    "Baliakandi" } ,
//                new DistrictUpazila{Id  =   93  ,    DistrictId     =   14  ,    UpazilaName    =    "Pangsha" }    ,
//                new DistrictUpazila{Id  =   94  ,    DistrictId     =   14  ,    UpazilaName    =    "Rajbari Sadar" }  ,
//                new DistrictUpazila{Id  =   95  ,    DistrictId     =   15  ,    UpazilaName    =    "Bhedorganj" } ,
//                new DistrictUpazila{Id  =   96  ,    DistrictId     =   15  ,    UpazilaName    =    "Damudhya" }   ,
//                new DistrictUpazila{Id  =   97  ,    DistrictId     =   15  ,    UpazilaName    =    "Gosairhat" }  ,
//                new DistrictUpazila{Id  =   98  ,    DistrictId     =   15  ,    UpazilaName    =    "Jajira" } ,
//                new DistrictUpazila{Id  =   99  ,    DistrictId     =   15  ,    UpazilaName    =    "Naria" }  ,
//                new DistrictUpazila{Id  =   100 ,    DistrictId     =   15  ,    UpazilaName    =    "Shariatpur Sadar" }   ,
//                new DistrictUpazila{Id  =   101 ,    DistrictId     =   17  ,    UpazilaName    =    "Basail" } ,
//                new DistrictUpazila{Id  =   102 ,    DistrictId     =   17  ,    UpazilaName    =    "Bhuapur" }    ,
//                new DistrictUpazila{Id  =   103 ,    DistrictId     =   17  ,    UpazilaName    =    "Delduar" }    ,
//                new DistrictUpazila{Id  =   104 ,    DistrictId     =   17  ,    UpazilaName    =    "Ghatail" }    ,
//                new DistrictUpazila{Id  =   105 ,    DistrictId     =   17  ,    UpazilaName    =    "Gopalpur" }   ,
//                new DistrictUpazila{Id  =   106 ,    DistrictId     =   17  ,    UpazilaName    =    "Kalihati" }   ,
//                new DistrictUpazila{Id  =   107 ,    DistrictId     =   17  ,    UpazilaName    =    "Kashkaolia" } ,
//                new DistrictUpazila{Id  =   108 ,    DistrictId     =   17  ,    UpazilaName    =    "Madhupur" }   ,
//                new DistrictUpazila{Id  =   109 ,    DistrictId     =   17  ,    UpazilaName    =    "Mirzapur" }   ,
//                new DistrictUpazila{Id  =   110 ,    DistrictId     =   17  ,    UpazilaName    =    "Nagarpur" }   ,
//                new DistrictUpazila{Id  =   111 ,    DistrictId     =   17  ,    UpazilaName    =    "Sakhipur" }   ,
//                new DistrictUpazila{Id  =   112 ,    DistrictId     =   17  ,    UpazilaName    =    "Tangail Sadar" }  ,
//                new DistrictUpazila{Id  =   113 ,    DistrictId     =   5   ,    UpazilaName    =    "Bakshiganj" } ,
//                new DistrictUpazila{Id  =   114 ,    DistrictId     =   5   ,    UpazilaName    =    "Dewangonj" }  ,
//                new DistrictUpazila{Id  =   115 ,    DistrictId     =   5   ,    UpazilaName    =    "Islampur" }   ,
//                new DistrictUpazila{Id  =   116 ,    DistrictId     =   5   ,    UpazilaName    =    "Jamalpur" }   ,
//                new DistrictUpazila{Id  =   117 ,    DistrictId     =   5   ,    UpazilaName    =    "Madarganj" }  ,
//                new DistrictUpazila{Id  =   118 ,    DistrictId     =   5   ,    UpazilaName    =    "Melandah" }   ,
//                new DistrictUpazila{Id  =   119 ,    DistrictId     =   5   ,    UpazilaName    =    "Sharishabari" }   ,
//                new DistrictUpazila{Id  =   120 ,    DistrictId     =   10  ,    UpazilaName    =    "Bhaluka" }    ,
//                new DistrictUpazila{Id  =   121 ,    DistrictId     =   10  ,    UpazilaName    =    "Fulbaria" }   ,
//                new DistrictUpazila{Id  =   122 ,    DistrictId     =   10  ,    UpazilaName    =    "Gaforgaon" }  ,
//                new DistrictUpazila{Id  =   123 ,    DistrictId     =   10  ,    UpazilaName    =    "Gouripur" }   ,
//                new DistrictUpazila{Id  =   124 ,    DistrictId     =   10  ,    UpazilaName    =    "Haluaghat" }  ,
//                new DistrictUpazila{Id  =   125 ,    DistrictId     =   10  ,    UpazilaName    =    "Isshwargonj" }    ,
//                new DistrictUpazila{Id  =   126 ,    DistrictId     =   10  ,    UpazilaName    =    "Muktagachha" }    ,
//                new DistrictUpazila{Id  =   127 ,    DistrictId     =   10  ,    UpazilaName    =    "Mymensingh Sadar" }   ,
//                new DistrictUpazila{Id  =   128 ,    DistrictId     =   10  ,    UpazilaName    =    "Nandail" }    ,
//                new DistrictUpazila{Id  =   129 ,    DistrictId     =   10  ,    UpazilaName    =    "Phulpur" }    ,
//                new DistrictUpazila{Id  =   130 ,    DistrictId     =   10  ,    UpazilaName    =    "Trishal" }    ,
//                new DistrictUpazila{Id  =   131 ,    DistrictId     =   13  ,    UpazilaName    =    "Atpara" } ,
//                new DistrictUpazila{Id  =   132 ,    DistrictId     =   13  ,    UpazilaName    =    "Barhatta" }   ,
//                new DistrictUpazila{Id  =   133 ,    DistrictId     =   13  ,    UpazilaName    =    "Dharmapasha" }    ,
//                new DistrictUpazila{Id  =   134 ,    DistrictId     =   13  ,    UpazilaName    =    "Dhobaura" }   ,
//                new DistrictUpazila{Id  =   135 ,    DistrictId     =   13  ,    UpazilaName    =    "Kalmakanda" } ,
//                new DistrictUpazila{Id  =   136 ,    DistrictId     =   13  ,    UpazilaName    =    "Kendua" } ,
//                new DistrictUpazila{Id  =   137 ,    DistrictId     =   13  ,    UpazilaName    =    "Khaliajuri" } ,
//                new DistrictUpazila{Id  =   138 ,    DistrictId     =   13  ,    UpazilaName    =    "Madan" }  ,
//                new DistrictUpazila{Id  =   139 ,    DistrictId     =   13  ,    UpazilaName    =    "Moddhynagar" }    ,
//                new DistrictUpazila{Id  =   140 ,    DistrictId     =   13  ,    UpazilaName    =    "Mohanganj" }  ,
//                new DistrictUpazila{Id  =   141 ,    DistrictId     =   13  ,    UpazilaName    =    "Netrakona Sadar" }    ,
//                new DistrictUpazila{Id  =   142 ,    DistrictId     =   13  ,    UpazilaName    =    "Purbadhola" } ,
//                new DistrictUpazila{Id  =   143 ,    DistrictId     =   13  ,    UpazilaName    =    "Susung Durgapur" }    ,
//                new DistrictUpazila{Id  =   144 ,    DistrictId     =   16  ,    UpazilaName    =    "Bakshigonj" } ,
//                new DistrictUpazila{Id  =   145 ,    DistrictId     =   16  ,    UpazilaName    =    "Jhinaigati" } ,
//                new DistrictUpazila{Id  =   146 ,    DistrictId     =   16  ,    UpazilaName    =    "Nakla" }  ,
//                new DistrictUpazila{Id  =   147 ,    DistrictId     =   16  ,    UpazilaName    =    "Nalitabari" } ,
//                new DistrictUpazila{Id  =   148 ,    DistrictId     =   16  ,    UpazilaName    =    "Sherpur Shadar" } ,
//                new DistrictUpazila{Id  =   149 ,    DistrictId     =   16  ,    UpazilaName    =    "Shribardi" }  ,
//                new DistrictUpazila{Id  =   150 ,    DistrictId     =   51  ,    UpazilaName    =    "Azmireeganj" }    ,
//                new DistrictUpazila{Id  =   151 ,    DistrictId     =   51  ,    UpazilaName    =    "Bahubal" }    ,
//                new DistrictUpazila{Id  =   152 ,    DistrictId     =   51  ,    UpazilaName    =    "Baniachang" } ,
//                new DistrictUpazila{Id  =   153 ,    DistrictId     =   51  ,    UpazilaName    =    "Chunarughat" }    ,
//                new DistrictUpazila{Id  =   154 ,    DistrictId     =   51  ,    UpazilaName    =    "Habiganj Sadar" } ,
//                new DistrictUpazila{Id  =   155 ,    DistrictId     =   51  ,    UpazilaName    =    "Kalauk" } ,
//                new DistrictUpazila{Id  =   156 ,    DistrictId     =   51  ,    UpazilaName    =    "Madhabpur" }  ,
//                new DistrictUpazila{Id  =   157 ,    DistrictId     =   51  ,    UpazilaName    =    "Nabiganj" }   ,
//                new DistrictUpazila{Id  =   158 ,    DistrictId     =   52  ,    UpazilaName    =    "Baralekha" }  ,
//                new DistrictUpazila{Id  =   159 ,    DistrictId     =   52  ,    UpazilaName    =    "Kamalganj" }  ,
//                new DistrictUpazila{Id  =   160 ,    DistrictId     =   52  ,    UpazilaName    =    "Kulaura" }    ,
//                new DistrictUpazila{Id  =   161 ,    DistrictId     =   52  ,    UpazilaName    =    "Moulvibazar Sadar" }  ,
//                new DistrictUpazila{Id  =   162 ,    DistrictId     =   52  ,    UpazilaName    =    "Rajnagar" }   ,
//                new DistrictUpazila{Id  =   163 ,    DistrictId     =   52  ,    UpazilaName    =    "Srimangal" }  ,
//                new DistrictUpazila{Id  =   164 ,    DistrictId     =   53  ,    UpazilaName    =    "Bishamsarpur" }   ,
//                new DistrictUpazila{Id  =   165 ,    DistrictId     =   53  ,    UpazilaName    =    "Chhatak" }    ,
//                new DistrictUpazila{Id  =   166 ,    DistrictId     =   53  ,    UpazilaName    =    "Dhirai Chandpur" }    ,
//                new DistrictUpazila{Id  =   167 ,    DistrictId     =   53  ,    UpazilaName    =    "Duara bazar" }    ,
//                new DistrictUpazila{Id  =   168 ,    DistrictId     =   53  ,    UpazilaName    =    "Ghungiar" }   ,
//                new DistrictUpazila{Id  =   169 ,    DistrictId     =   53  ,    UpazilaName    =    "Jagnnathpur" }    ,
//                new DistrictUpazila{Id  =   170 ,    DistrictId     =   53  ,    UpazilaName    =    "Sachna" } ,
//                new DistrictUpazila{Id  =   171 ,    DistrictId     =   53  ,    UpazilaName    =    "Sunamganj Sadar" }    ,
//                new DistrictUpazila{Id  =   172 ,    DistrictId     =   53  ,    UpazilaName    =    "Tahirpur" }   ,
//                new DistrictUpazila{Id  =   173 ,    DistrictId     =   54  ,    UpazilaName    =    "Balaganj" }   ,
//                new DistrictUpazila{Id  =   174 ,    DistrictId     =   54  ,    UpazilaName    =    "Balaganjgfhfghj" }    ,
//                new DistrictUpazila{Id  =   175 ,    DistrictId     =   54  ,    UpazilaName    =    "Bianibazar" } ,
//                new DistrictUpazila{Id  =   176 ,    DistrictId     =   54  ,    UpazilaName    =    "Bishwanath" } ,
//                new DistrictUpazila{Id  =   177 ,    DistrictId     =   54  ,    UpazilaName    =    "Fenchuganj" } ,
//                new DistrictUpazila{Id  =   178 ,    DistrictId     =   54  ,    UpazilaName    =    "Goainghat" }  ,
//                new DistrictUpazila{Id  =   179 ,    DistrictId     =   54  ,    UpazilaName    =    "Golapganj" }  ,
//                new DistrictUpazila{Id  =   180 ,    DistrictId     =   54  ,    UpazilaName    =    "Jaintapur" }  ,
//                new DistrictUpazila{Id  =   181 ,    DistrictId     =   54  ,    UpazilaName    =    "Jakiganj" }   ,
//                new DistrictUpazila{Id  =   182 ,    DistrictId     =   54  ,    UpazilaName    =    "Kanaighat" }  ,
//                new DistrictUpazila{Id  =   183 ,    DistrictId     =   54  ,    UpazilaName    =    "Kompanyganj" }    ,
//                new DistrictUpazila{Id  =   184 ,    DistrictId     =   54  ,    UpazilaName    =    "Sylhet Sadar" }   ,
//                new DistrictUpazila{Id  =   185 ,    DistrictId     =   40  ,    UpazilaName    =    "Alikadam" }   ,
//                new DistrictUpazila{Id  =   186 ,    DistrictId     =   40  ,    UpazilaName    =    "Bandarban Sadar" }    ,
//                new DistrictUpazila{Id  =   187 ,    DistrictId     =   40  ,    UpazilaName    =    "Naikhong" }   ,
//                new DistrictUpazila{Id  =   188 ,    DistrictId     =   40  ,    UpazilaName    =    "Roanchhari" } ,
//                new DistrictUpazila{Id  =   189 ,    DistrictId     =   40  ,    UpazilaName    =    "Ruma" }   ,
//                new DistrictUpazila{Id  =   190 ,    DistrictId     =   40  ,    UpazilaName    =    "Thanchi" }    ,
//                new DistrictUpazila{Id  =   191 ,    DistrictId     =   41  ,    UpazilaName    =    "Akhaura" }    ,
//                new DistrictUpazila{Id  =   192 ,    DistrictId     =   41  ,    UpazilaName    =    "Banchharampur" }  ,
//                new DistrictUpazila{Id  =   193 ,    DistrictId     =   41  ,    UpazilaName    =    "Brahamanbaria Sadar" }    ,
//                new DistrictUpazila{Id  =   194 ,    DistrictId     =   41  ,    UpazilaName    =    "Kasba" }  ,
//                new DistrictUpazila{Id  =   195 ,    DistrictId     =   41  ,    UpazilaName    =    "Nabinagar" }  ,
//                new DistrictUpazila{Id  =   196 ,    DistrictId     =   41  ,    UpazilaName    =    "Nasirnagar" } ,
//                new DistrictUpazila{Id  =   197 ,    DistrictId     =   41  ,    UpazilaName    =    "Sarail" } ,
//                new DistrictUpazila{Id  =   198 ,    DistrictId     =   42  ,    UpazilaName    =    "Chandpur Sadar" } ,
//                new DistrictUpazila{Id  =   199 ,    DistrictId     =   42  ,    UpazilaName    =    "Faridganj" }  ,
//                new DistrictUpazila{Id  =   200 ,    DistrictId     =   42  ,    UpazilaName    =    "Hajiganj" }   ,
//                new DistrictUpazila{Id  =   201 ,    DistrictId     =   42  ,    UpazilaName    =    "Hayemchar" }  ,
//                new DistrictUpazila{Id  =   202 ,    DistrictId     =   42  ,    UpazilaName    =    "Kachua" } ,
//                new DistrictUpazila{Id  =   203 ,    DistrictId     =   42  ,    UpazilaName    =    "Matlobganj" } ,
//                new DistrictUpazila{Id  =   204 ,    DistrictId     =   42  ,    UpazilaName    =    "Shahrasti" }  ,
//                new DistrictUpazila{Id  =   205 ,    DistrictId     =   43  ,    UpazilaName    =    "Anawara" }    ,
//                new DistrictUpazila{Id  =   206 ,    DistrictId     =   43  ,    UpazilaName    =    "Boalkhali" }  ,
//                new DistrictUpazila{Id  =   207 ,    DistrictId     =   43  ,    UpazilaName    =    "Chattogram Sadar" }   ,
//                new DistrictUpazila{Id  =   208 ,    DistrictId     =   43  ,    UpazilaName    =    "East Joara" } ,
//                new DistrictUpazila{Id  =   209 ,    DistrictId     =   43  ,    UpazilaName    =    "Fatikchhari" }    ,
//                new DistrictUpazila{Id  =   210 ,    DistrictId     =   43  ,    UpazilaName    =    "Hathazari" }  ,
//                new DistrictUpazila{Id  =   211 ,    DistrictId     =   43  ,    UpazilaName    =    "Jaldi" }  ,
//                new DistrictUpazila{Id  =   212 ,    DistrictId     =   43  ,    UpazilaName    =    "Lohagara" }   ,
//                new DistrictUpazila{Id  =   213 ,    DistrictId     =   43  ,    UpazilaName    =    "Mirsharai" }  ,
//                new DistrictUpazila{Id  =   214 ,    DistrictId     =   43  ,    UpazilaName    =    "Patiya" } ,
//                new DistrictUpazila{Id  =   215 ,    DistrictId     =   43  ,    UpazilaName    =    "Rangunia" }   ,
//                new DistrictUpazila{Id  =   216 ,    DistrictId     =   43  ,    UpazilaName    =    "Raozan" } ,
//                new DistrictUpazila{Id  =   217 ,    DistrictId     =   43  ,    UpazilaName    =    "Rouzan" } ,
//                new DistrictUpazila{Id  =   218 ,    DistrictId     =   43  ,    UpazilaName    =    "Sandwip" }    ,
//                new DistrictUpazila{Id  =   219 ,    DistrictId     =   43  ,    UpazilaName    =    "Satkania" }   ,
//                new DistrictUpazila{Id  =   220 ,    DistrictId     =   43  ,    UpazilaName    =    "Sitakunda" }  ,
//                new DistrictUpazila{Id  =   221 ,    DistrictId     =   45  ,    UpazilaName    =    "Chiringga" }  ,
//                new DistrictUpazila{Id  =   222 ,    DistrictId     =   45  ,    UpazilaName    =    "Coxs Bazar Sadar" }   ,
//                new DistrictUpazila{Id  =   223 ,    DistrictId     =   45  ,    UpazilaName    =    "Gorakghat" }  ,
//                new DistrictUpazila{Id  =   224 ,    DistrictId     =   45  ,    UpazilaName    =    "Kutubdia" }   ,
//                new DistrictUpazila{Id  =   225 ,    DistrictId     =   45  ,    UpazilaName    =    "Ramu" }   ,
//                new DistrictUpazila{Id  =   226 ,    DistrictId     =   45  ,    UpazilaName    =    "Teknaf" } ,
//                new DistrictUpazila{Id  =   227 ,    DistrictId     =   45  ,    UpazilaName    =    "Ukhia" }  ,
//                new DistrictUpazila{Id  =   228 ,    DistrictId     =   44  ,    UpazilaName    =    "Barura" } ,
//                new DistrictUpazila{Id  =   229 ,    DistrictId     =   44  ,    UpazilaName    =    "Brahmanpara" }    ,
//                new DistrictUpazila{Id  =   230 ,    DistrictId     =   44  ,    UpazilaName    =    "Burichang" }  ,
//                new DistrictUpazila{Id  =   231 ,    DistrictId     =   44  ,    UpazilaName    =    "Chandina" }   ,
//                new DistrictUpazila{Id  =   232 ,    DistrictId     =   44  ,    UpazilaName    =    "Chouddagram" }    ,
//                new DistrictUpazila{Id  =   233 ,    DistrictId     =   44  ,    UpazilaName    =    "Comilla Sadar" }  ,
//                new DistrictUpazila{Id  =   234 ,    DistrictId     =   44  ,    UpazilaName    =    "Daudkandi" }  ,
//                new DistrictUpazila{Id  =   235 ,    DistrictId     =   44  ,    UpazilaName    =    "Davidhar" }   ,
//                new DistrictUpazila{Id  =   236 ,    DistrictId     =   44  ,    UpazilaName    =    "Homna" }  ,
//                new DistrictUpazila{Id  =   237 ,    DistrictId     =   44  ,    UpazilaName    =    "Laksam" } ,
//                new DistrictUpazila{Id  =   238 ,    DistrictId     =   44  ,    UpazilaName    =    "Langalkot" }  ,
//                new DistrictUpazila{Id  =   239 ,    DistrictId     =   44  ,    UpazilaName    =    "Muradnagar" } ,
//                new DistrictUpazila{Id  =   240 ,    DistrictId     =   46  ,    UpazilaName    =    "Chhagalnaia" }    ,
//                new DistrictUpazila{Id  =   241 ,    DistrictId     =   46  ,    UpazilaName    =    "Dagonbhuia" } ,
//                new DistrictUpazila{Id  =   242 ,    DistrictId     =   46  ,    UpazilaName    =    "Feni Sadar" } ,
//                new DistrictUpazila{Id  =   243 ,    DistrictId     =   46  ,    UpazilaName    =    "Pashurampur" }    ,
//                new DistrictUpazila{Id  =   244 ,    DistrictId     =   46  ,    UpazilaName    =    "Sonagazi" }   ,
//                new DistrictUpazila{Id  =   245 ,    DistrictId     =   47  ,    UpazilaName    =    "Diginala" }   ,
//                new DistrictUpazila{Id  =   246 ,    DistrictId     =   47  ,    UpazilaName    =    "Khagrachari Sadar" }  ,
//                new DistrictUpazila{Id  =   247 ,    DistrictId     =   47  ,    UpazilaName    =    "Laxmichhari" }    ,
//                new DistrictUpazila{Id  =   248 ,    DistrictId     =   47  ,    UpazilaName    =    "Mahalchhari" }    ,
//                new DistrictUpazila{Id  =   249 ,    DistrictId     =   47  ,    UpazilaName    =    "Manikchhari" }    ,
//                new DistrictUpazila{Id  =   250 ,    DistrictId     =   47  ,    UpazilaName    =    "Matiranga" }  ,
//                new DistrictUpazila{Id  =   251 ,    DistrictId     =   47  ,    UpazilaName    =    "Panchhari" }  ,
//                new DistrictUpazila{Id  =   252 ,    DistrictId     =   47  ,    UpazilaName    =    "Ramghar Head Office" }    ,
//                new DistrictUpazila{Id  =   253 ,    DistrictId     =   48  ,    UpazilaName    =    "Char Alexgander" }    ,
//                new DistrictUpazila{Id  =   254 ,    DistrictId     =   48  ,    UpazilaName    =    "Lakshimpur Sadar" }   ,
//                new DistrictUpazila{Id  =   255 ,    DistrictId     =   48  ,    UpazilaName    =    "Ramganj" }    ,
//                new DistrictUpazila{Id  =   256 ,    DistrictId     =   48  ,    UpazilaName    =    "Raypur" } ,
//                new DistrictUpazila{Id  =   257 ,    DistrictId     =   49  ,    UpazilaName    =    "Basurhat" }   ,
//                new DistrictUpazila{Id  =   258 ,    DistrictId     =   49  ,    UpazilaName    =    "Begumganj" }  ,
//                new DistrictUpazila{Id  =   259 ,    DistrictId     =   49  ,    UpazilaName    =    "Chatkhil" }   ,
//                new DistrictUpazila{Id  =   260 ,    DistrictId     =   49  ,    UpazilaName    =    "Hatiya" } ,
//                new DistrictUpazila{Id  =   261 ,    DistrictId     =   49  ,    UpazilaName    =    "Noakhali Sadar" } ,
//                new DistrictUpazila{Id  =   262 ,    DistrictId     =   49  ,    UpazilaName    =    "Senbag" } ,
//                new DistrictUpazila{Id  =   263 ,    DistrictId     =   50  ,    UpazilaName    =    "Barakal" }    ,
//                new DistrictUpazila{Id  =   264 ,    DistrictId     =   50  ,    UpazilaName    =    "Bilaichhari" }    ,
//                new DistrictUpazila{Id  =   265 ,    DistrictId     =   50  ,    UpazilaName    =    "Jarachhari" } ,
//                new DistrictUpazila{Id  =   266 ,    DistrictId     =   50  ,    UpazilaName    =    "Kalampati" }  ,
//                new DistrictUpazila{Id  =   267 ,    DistrictId     =   50  ,    UpazilaName    =    "kaptai" } ,
//                new DistrictUpazila{Id  =   268 ,    DistrictId     =   50  ,    UpazilaName    =    "Longachh" }   ,
//                new DistrictUpazila{Id  =   269 ,    DistrictId     =   50  ,    UpazilaName    =    "Marishya" }   ,
//                new DistrictUpazila{Id  =   270 ,    DistrictId     =   50  ,    UpazilaName    =    "Naniachhar" } ,
//                new DistrictUpazila{Id  =   271 ,    DistrictId     =   50  ,    UpazilaName    =    "Rajsthali" }  ,
//                new DistrictUpazila{Id  =   272 ,    DistrictId     =   50  ,    UpazilaName    =    "Rangamati Sadar" }    ,
//                new DistrictUpazila{Id  =   273 ,    DistrictId     =   26  ,    UpazilaName    =    "Bangla Hili" }    ,
//                new DistrictUpazila{Id  =   274 ,    DistrictId     =   26  ,    UpazilaName    =    "Biral" }  ,
//                new DistrictUpazila{Id  =   275 ,    DistrictId     =   26  ,    UpazilaName    =    "Birganj" }    ,
//                new DistrictUpazila{Id  =   276 ,    DistrictId     =   26  ,    UpazilaName    =    "Chirirbandar" }   ,
//                new DistrictUpazila{Id  =   277 ,    DistrictId     =   26  ,    UpazilaName    =    "Dinajpur Sadar" } ,
//                new DistrictUpazila{Id  =   278 ,    DistrictId     =   26  ,    UpazilaName    =    "Ghoraghat" }  ,
//                new DistrictUpazila{Id  =   279 ,    DistrictId     =   26  ,    UpazilaName    =    "Khansama" }   ,
//                new DistrictUpazila{Id  =   280 ,    DistrictId     =   26  ,    UpazilaName    =    "Maharajganj" }    ,
//                new DistrictUpazila{Id  =   281 ,    DistrictId     =   26  ,    UpazilaName    =    "Mohakhali" }  ,
//                new DistrictUpazila{Id  =   282 ,    DistrictId     =   26  ,    UpazilaName    =    "Nawabganj" }  ,
//                new DistrictUpazila{Id  =   283 ,    DistrictId     =   26  ,    UpazilaName    =    "Parbatipur" } ,
//                new DistrictUpazila{Id  =   284 ,    DistrictId     =   26  ,    UpazilaName    =    "Phulbari" }   ,
//                new DistrictUpazila{Id  =   285 ,    DistrictId     =   26  ,    UpazilaName    =    "Setabganj" }  ,
//                new DistrictUpazila{Id  =   286 ,    DistrictId     =   27  ,    UpazilaName    =    "Bonarpara" }  ,
//                new DistrictUpazila{Id  =   287 ,    DistrictId     =   27  ,    UpazilaName    =    "Gaibandha Sadar" }    ,
//                new DistrictUpazila{Id  =   288 ,    DistrictId     =   27  ,    UpazilaName    =    "Gobindaganj" }    ,
//                new DistrictUpazila{Id  =   289 ,    DistrictId     =   27  ,    UpazilaName    =    "Palashbari" } ,
//                new DistrictUpazila{Id  =   290 ,    DistrictId     =   27  ,    UpazilaName    =    "Phulchhari" } ,
//                new DistrictUpazila{Id  =   291 ,    DistrictId     =   27  ,    UpazilaName    =    "Saadullapur" }    ,
//                new DistrictUpazila{Id  =   292 ,    DistrictId     =   27  ,    UpazilaName    =    "Sundarganj" } ,
//                new DistrictUpazila{Id  =   293 ,    DistrictId     =   28  ,    UpazilaName    =    "Bhurungamari" }   ,
//                new DistrictUpazila{Id  =   294 ,    DistrictId     =   28  ,    UpazilaName    =    "Chilmari" }   ,
//                new DistrictUpazila{Id  =   295 ,    DistrictId     =   28  ,    UpazilaName    =    "Kurigram Sadar" } ,
//                new DistrictUpazila{Id  =   296 ,    DistrictId     =   28  ,    UpazilaName    =    "Nageshwar" }  ,
//                new DistrictUpazila{Id  =   297 ,    DistrictId     =   28  ,    UpazilaName    =    "Rajarhat" }   ,
//                new DistrictUpazila{Id  =   298 ,    DistrictId     =   28  ,    UpazilaName    =    "Rajibpur" }   ,
//                new DistrictUpazila{Id  =   299 ,    DistrictId     =   28  ,    UpazilaName    =    "Roumari" }    ,
//                new DistrictUpazila{Id  =   300 ,    DistrictId     =   28  ,    UpazilaName    =    "Ulipur" } ,
//                new DistrictUpazila{Id  =   301 ,    DistrictId     =   29  ,    UpazilaName    =    "Aditmari" }   ,
//                new DistrictUpazila{Id  =   302 ,    DistrictId     =   29  ,    UpazilaName    =    "Hatibandha" } ,
//                new DistrictUpazila{Id  =   303 ,    DistrictId     =   29  ,    UpazilaName    =    "Lalmonirhat Sadar" }  ,
//                new DistrictUpazila{Id  =   304 ,    DistrictId     =   29  ,    UpazilaName    =    "Patgram" }    ,
//                new DistrictUpazila{Id  =   305 ,    DistrictId     =   29  ,    UpazilaName    =    "Tushbhandar" }    ,
//                new DistrictUpazila{Id  =   306 ,    DistrictId     =   30  ,    UpazilaName    =    "Dimla" }  ,
//                new DistrictUpazila{Id  =   307 ,    DistrictId     =   30  ,    UpazilaName    =    "Domar" }  ,
//                new DistrictUpazila{Id  =   308 ,    DistrictId     =   30  ,    UpazilaName    =    "Jaldhaka" }   ,
//                new DistrictUpazila{Id  =   309 ,    DistrictId     =   30  ,    UpazilaName    =    "Kishoriganj" }    ,
//                new DistrictUpazila{Id  =   310 ,    DistrictId     =   30  ,    UpazilaName    =    "Nilphamari Sadar" }   ,
//                new DistrictUpazila{Id  =   311 ,    DistrictId     =   30  ,    UpazilaName    =    "Saidpur" }    ,
//                new DistrictUpazila{Id  =   312 ,    DistrictId     =   31  ,    UpazilaName    =    "Boda" }   ,
//                new DistrictUpazila{Id  =   313 ,    DistrictId     =   31  ,    UpazilaName    =    "Chotto Dab" } ,
//                new DistrictUpazila{Id  =   314 ,    DistrictId     =   31  ,    UpazilaName    =    "Dabiganj" }   ,
//                new DistrictUpazila{Id  =   315 ,    DistrictId     =   31  ,    UpazilaName    =    "Panchagra Sadar" }    ,
//                new DistrictUpazila{Id  =   316 ,    DistrictId     =   31  ,    UpazilaName    =    "Tetulia" }    ,
//                new DistrictUpazila{Id  =   317 ,    DistrictId     =   32  ,    UpazilaName    =    "Badarganj" }  ,
//                new DistrictUpazila{Id  =   318 ,    DistrictId     =   32  ,    UpazilaName    =    "Gangachara" } ,
//                new DistrictUpazila{Id  =   319 ,    DistrictId     =   32  ,    UpazilaName    =    "Kaunia" } ,
//                new DistrictUpazila{Id  =   320 ,    DistrictId     =   32  ,    UpazilaName    =    "Mithapukur" } ,
//                new DistrictUpazila{Id  =   321 ,    DistrictId     =   32  ,    UpazilaName    =    "Pirgachha" }  ,
//                new DistrictUpazila{Id  =   322 ,    DistrictId     =   32  ,    UpazilaName    =    "Pirganj" }    ,
//                new DistrictUpazila{Id  =   323 ,    DistrictId     =   32  ,    UpazilaName    =    "Pirgonj" }    ,
//                new DistrictUpazila{Id  =   324 ,    DistrictId     =   32  ,    UpazilaName    =    "Rangpur Sadar" }  ,
//                new DistrictUpazila{Id  =   325 ,    DistrictId     =   32  ,    UpazilaName    =    "Taraganj" }   ,
//                new DistrictUpazila{Id  =   326 ,    DistrictId     =   33  ,    UpazilaName    =    "Baliadangi" } ,
//                new DistrictUpazila{Id  =   327 ,    DistrictId     =   33  ,    UpazilaName    =    "Jibanpur" }   ,
//                new DistrictUpazila{Id  =   328 ,    DistrictId     =   33  ,    UpazilaName    =    "Pirganj" }    ,
//                new DistrictUpazila{Id  =   329 ,    DistrictId     =   33  ,    UpazilaName    =    "Rani Sankail" }   ,
//                new DistrictUpazila{Id  =   330 ,    DistrictId     =   33  ,    UpazilaName    =    "Thakurgaon Sadar" }   ,
//                new DistrictUpazila{Id  =   331 ,    DistrictId     =   18  ,    UpazilaName    =    "Adamdighi" }  ,
//                new DistrictUpazila{Id  =   332 ,    DistrictId     =   18  ,    UpazilaName    =    "Bogura Sadar" }   ,
//                new DistrictUpazila{Id  =   333 ,    DistrictId     =   18  ,    UpazilaName    =    "Dhunat" } ,
//                new DistrictUpazila{Id  =   334 ,    DistrictId     =   18  ,    UpazilaName    =    "Dupchachia" } ,
//                new DistrictUpazila{Id  =   335 ,    DistrictId     =   18  ,    UpazilaName    =    "Dupchanchia" }    ,
//                new DistrictUpazila{Id  =   336 ,    DistrictId     =   18  ,    UpazilaName    =    "Gabtoli" }    ,
//                new DistrictUpazila{Id  =   337 ,    DistrictId     =   18  ,    UpazilaName    =    "Kahalu" } ,
//                new DistrictUpazila{Id  =   338 ,    DistrictId     =   18  ,    UpazilaName    =    "Nandigram" }  ,
//                new DistrictUpazila{Id  =   339 ,    DistrictId     =   18  ,    UpazilaName    =    "Sariakandi" } ,
//                new DistrictUpazila{Id  =   340 ,    DistrictId     =   18  ,    UpazilaName    =    "Sherpur" }    ,
//                new DistrictUpazila{Id  =   341 ,    DistrictId     =   18  ,    UpazilaName    =    "Shibganj" }   ,
//                new DistrictUpazila{Id  =   342 ,    DistrictId     =   18  ,    UpazilaName    =    "Sonatola" }   ,
//                new DistrictUpazila{Id  =   343 ,    DistrictId     =   22  ,    UpazilaName    =    "Bholahat" }   ,
//                new DistrictUpazila{Id  =   344 ,    DistrictId     =   22  ,    UpazilaName    =    "Chapai Nawabganj Sadar" } ,
//                new DistrictUpazila{Id  =   345 ,    DistrictId     =   22  ,    UpazilaName    =    "Nachol" } ,
//                new DistrictUpazila{Id  =   346 ,    DistrictId     =   22  ,    UpazilaName    =    "Rohanpur" }   ,
//                new DistrictUpazila{Id  =   347 ,    DistrictId     =   22  ,    UpazilaName    =    "Shibganj U.P.O" } ,
//                new DistrictUpazila{Id  =   348 ,    DistrictId     =   19  ,    UpazilaName    =    "Akkelpur" }   ,
//                new DistrictUpazila{Id  =   349 ,    DistrictId     =   19  ,    UpazilaName    =    "Joypurhat Sadar" }    ,
//                new DistrictUpazila{Id  =   350 ,    DistrictId     =   19  ,    UpazilaName    =    "kalai" }  ,
//                new DistrictUpazila{Id  =   351 ,    DistrictId     =   19  ,    UpazilaName    =    "Khetlal" }    ,
//                new DistrictUpazila{Id  =   352 ,    DistrictId     =   19  ,    UpazilaName    =    "panchbibi" }  ,
//                new DistrictUpazila{Id  =   353 ,    DistrictId     =   20  ,    UpazilaName    =    "Ahsanganj" }  ,
//                new DistrictUpazila{Id  =   354 ,    DistrictId     =   20  ,    UpazilaName    =    "Badalgachhi" }    ,
//                new DistrictUpazila{Id  =   355 ,    DistrictId     =   20  ,    UpazilaName    =    "Dhamuirhat" } ,
//                new DistrictUpazila{Id  =   356 ,    DistrictId     =   20  ,    UpazilaName    =    "Mahadebpur" } ,
//                new DistrictUpazila{Id  =   357 ,    DistrictId     =   20  ,    UpazilaName    =    "Naogaon Sadar" }  ,
//                new DistrictUpazila{Id  =   358 ,    DistrictId     =   20  ,    UpazilaName    =    "Niamatpur" }  ,
//                new DistrictUpazila{Id  =   359 ,    DistrictId     =   20  ,    UpazilaName    =    "Nitpur" } ,
//                new DistrictUpazila{Id  =   360 ,    DistrictId     =   20  ,    UpazilaName    =    "Patnitala" }  ,
//                new DistrictUpazila{Id  =   361 ,    DistrictId     =   20  ,    UpazilaName    =    "Prasadpur" }  ,
//                new DistrictUpazila{Id  =   362 ,    DistrictId     =   20  ,    UpazilaName    =    "Raninagar" }  ,
//                new DistrictUpazila{Id  =   363 ,    DistrictId     =   20  ,    UpazilaName    =    "Sapahar" }    ,
//                new DistrictUpazila{Id  =   364 ,    DistrictId     =   21  ,    UpazilaName    =    "Gopalpur UPO" }   ,
//                new DistrictUpazila{Id  =   365 ,    DistrictId     =   21  ,    UpazilaName    =    "Harua" }  ,
//                new DistrictUpazila{Id  =   366 ,    DistrictId     =   21  ,    UpazilaName    =    "Hatgurudaspur" }  ,
//                new DistrictUpazila{Id  =   367 ,    DistrictId     =   21  ,    UpazilaName    =    "Laxman" } ,
//                new DistrictUpazila{Id  =   368 ,    DistrictId     =   21  ,    UpazilaName    =    "Natore Sadar" }   ,
//                new DistrictUpazila{Id  =   369 ,    DistrictId     =   21  ,    UpazilaName    =    "Singra" } ,
//                new DistrictUpazila{Id  =   370 ,    DistrictId     =   23  ,    UpazilaName    =    "Atghoria" }   ,
//                new DistrictUpazila{Id  =   371 ,    DistrictId     =   23  ,    UpazilaName    =    "Banwarinagar" }   ,
//                new DistrictUpazila{Id  =   372 ,    DistrictId     =   23  ,    UpazilaName    =    "Bera" }   ,
//                new DistrictUpazila{Id  =   373 ,    DistrictId     =   23  ,    UpazilaName    =    "Bhangura" }   ,
//                new DistrictUpazila{Id  =   374 ,    DistrictId     =   23  ,    UpazilaName    =    "Chatmohar" }  ,
//                new DistrictUpazila{Id  =   375 ,    DistrictId     =   23  ,    UpazilaName    =    "Ishwardi" }   ,
//                new DistrictUpazila{Id  =   376 ,    DistrictId     =   23  ,    UpazilaName    =    "Pabna Sadar" }    ,
//                new DistrictUpazila{Id  =   377 ,    DistrictId     =   23  ,    UpazilaName    =    "Sathia" } ,
//                new DistrictUpazila{Id  =   378 ,    DistrictId     =   23  ,    UpazilaName    =    "Sujanagar" }  ,
//                new DistrictUpazila{Id  =   379 ,    DistrictId     =   24  ,    UpazilaName    =    "Bagha" }  ,
//                new DistrictUpazila{Id  =   380 ,    DistrictId     =   24  ,    UpazilaName    =    "Bagmara" }    ,
//                new DistrictUpazila{Id  =   381 ,    DistrictId     =   24  ,    UpazilaName    =    "Charghat" }   ,
//                new DistrictUpazila{Id  =   382 ,    DistrictId     =   24  ,    UpazilaName    =    "Durgapur" }   ,
//                new DistrictUpazila{Id  =   383 ,    DistrictId     =   24  ,    UpazilaName    =    "Godagari" }   ,
//                new DistrictUpazila{Id  =   384 ,    DistrictId     =   24  ,    UpazilaName    =    "Khod Mohanpur" }  ,
//                new DistrictUpazila{Id  =   385 ,    DistrictId     =   24  ,    UpazilaName    =    "Lalitganj" }  ,
//                new DistrictUpazila{Id  =   386 ,    DistrictId     =   24  ,    UpazilaName    =    "Putia" }  ,
//                new DistrictUpazila{Id  =   387 ,    DistrictId     =   24  ,    UpazilaName    =    "Rajshahi Sadar" } ,
//                new DistrictUpazila{Id  =   388 ,    DistrictId     =   24  ,    UpazilaName    =    "Tanor" }  ,
//                new DistrictUpazila{Id  =   389 ,    DistrictId     =   25  ,    UpazilaName    =    "Baiddya Jam Toil" }   ,
//                new DistrictUpazila{Id  =   390 ,    DistrictId     =   25  ,    UpazilaName    =    "Belkuchi" }   ,
//                new DistrictUpazila{Id  =   391 ,    DistrictId     =   25  ,    UpazilaName    =    "Dhangora" }   ,
//                new DistrictUpazila{Id  =   392 ,    DistrictId     =   25  ,    UpazilaName    =    "Kazipur" }    ,
//                new DistrictUpazila{Id  =   393 ,    DistrictId     =   25  ,    UpazilaName    =    "Shahjadpur" } ,
//                new DistrictUpazila{Id  =   394 ,    DistrictId     =   25  ,    UpazilaName    =    "Sirajganj Sadar" }    ,
//                new DistrictUpazila{Id  =   395 ,    DistrictId     =   25  ,    UpazilaName    =    "Tarash" } ,
//                new DistrictUpazila{Id  =   396 ,    DistrictId     =   25  ,    UpazilaName    =    "Ullapara" }   ,
//                new DistrictUpazila{Id  =   397 ,    DistrictId     =   34  ,    UpazilaName    =    "Amtali" } ,
//                new DistrictUpazila{Id  =   398 ,    DistrictId     =   34  ,    UpazilaName    =    "Bamna" }  ,
//                new DistrictUpazila{Id  =   399 ,    DistrictId     =   34  ,    UpazilaName    =    "Barguna Sadar" }  ,
//                new DistrictUpazila{Id  =   400 ,    DistrictId     =   34  ,    UpazilaName    =    "Betagi" } ,
//                new DistrictUpazila{Id  =   401 ,    DistrictId     =   34  ,    UpazilaName    =    "Patharghata" }    ,
//                new DistrictUpazila{Id  =   402 ,    DistrictId     =   35  ,    UpazilaName    =    "Agailzhara" } ,
//                new DistrictUpazila{Id  =   403 ,    DistrictId     =   35  ,    UpazilaName    =    "Babuganj" }   ,
//                new DistrictUpazila{Id  =   404 ,    DistrictId     =   35  ,    UpazilaName    =    "Bakerganj" }  ,
//                new DistrictUpazila{Id  =   405 ,    DistrictId     =   35  ,    UpazilaName    =    "Banaripara" } ,
//                new DistrictUpazila{Id  =   406 ,    DistrictId     =   35  ,    UpazilaName    =    "Barajalia" }  ,
//                new DistrictUpazila{Id  =   407 ,    DistrictId     =   35  ,    UpazilaName    =    "Barishal Sadar" } ,
//                new DistrictUpazila{Id  =   408 ,    DistrictId     =   35  ,    UpazilaName    =    "Gouranadi" }  ,
//                new DistrictUpazila{Id  =   409 ,    DistrictId     =   35  ,    UpazilaName    =    "Mahendiganj" }    ,
//                new DistrictUpazila{Id  =   410 ,    DistrictId     =   35  ,    UpazilaName    =    "Muladi" } ,
//                new DistrictUpazila{Id  =   411 ,    DistrictId     =   35  ,    UpazilaName    =    "Uzirpur" }    ,
//                new DistrictUpazila{Id  =   412 ,    DistrictId     =   36  ,    UpazilaName    =    "Bhola Sadar" }    ,
//                new DistrictUpazila{Id  =   413 ,    DistrictId     =   36  ,    UpazilaName    =    "Borhanuddin UPO" }    ,
//                new DistrictUpazila{Id  =   414 ,    DistrictId     =   36  ,    UpazilaName    =    "Charfashion" }    ,
//                new DistrictUpazila{Id  =   415 ,    DistrictId     =   36  ,    UpazilaName    =    "Doulatkhan" } ,
//                new DistrictUpazila{Id  =   416 ,    DistrictId     =   36  ,    UpazilaName    =    "Hajirhat" }   ,
//                new DistrictUpazila{Id  =   417 ,    DistrictId     =   36  ,    UpazilaName    =    "Hatshoshiganj" }  ,
//                new DistrictUpazila{Id  =   418 ,    DistrictId     =   36  ,    UpazilaName    =    "Lalmohan UPO" }   ,
//                new DistrictUpazila{Id  =   419 ,    DistrictId     =   37  ,    UpazilaName    =    "Jhalokati Sadar" }    ,
//                new DistrictUpazila{Id  =   420 ,    DistrictId     =   37  ,    UpazilaName    =    "Kathalia" }   ,
//                new DistrictUpazila{Id  =   421 ,    DistrictId     =   37  ,    UpazilaName    =    "Nalchhiti" }  ,
//                new DistrictUpazila{Id  =   422 ,    DistrictId     =   37  ,    UpazilaName    =    "Rajapur" }    ,
//                new DistrictUpazila{Id  =   423 ,    DistrictId     =   38  ,    UpazilaName    =    "Bauphal" }    ,
//                new DistrictUpazila{Id  =   424 ,    DistrictId     =   38  ,    UpazilaName    =    "Dashmina" }   ,
//                new DistrictUpazila{Id  =   425 ,    DistrictId     =   38  ,    UpazilaName    =    "Galachipa" }  ,
//                new DistrictUpazila{Id  =   426 ,    DistrictId     =   38  ,    UpazilaName    =    "Khepupara" }  ,
//                new DistrictUpazila{Id  =   427 ,    DistrictId     =   38  ,    UpazilaName    =    "Patuakhali Sadar" }   ,
//                new DistrictUpazila{Id  =   428 ,    DistrictId     =   38  ,    UpazilaName    =    "Subidkhali" } ,
//                new DistrictUpazila{Id  =   429 ,    DistrictId     =   39  ,    UpazilaName    =    "Bhandaria" }  ,
//                new DistrictUpazila{Id  =   430 ,    DistrictId     =   39  ,    UpazilaName    =    "kaukhali" }   ,
//                new DistrictUpazila{Id  =   431 ,    DistrictId     =   39  ,    UpazilaName    =    "Mathbaria" }  ,
//                new DistrictUpazila{Id  =   432 ,    DistrictId     =   39  ,    UpazilaName    =    "Nazirpur" }   ,
//                new DistrictUpazila{Id  =   433 ,    DistrictId     =   39  ,    UpazilaName    =    "Pirojpur Sadar" } ,
//                new DistrictUpazila{Id  =   434 ,    DistrictId     =   39  ,    UpazilaName    =    "Swarupkathi" }    ,
//                new DistrictUpazila{Id  =   435 ,    DistrictId     =   55  ,    UpazilaName    =    "Bagerhat Sadar" } ,
//                new DistrictUpazila{Id  =   436 ,    DistrictId     =   55  ,    UpazilaName    =    "Chalna Ankorage" }    ,
//                new DistrictUpazila{Id  =   437 ,    DistrictId     =   55  ,    UpazilaName    =    "Chitalmari" } ,
//                new DistrictUpazila{Id  =   438 ,    DistrictId     =   55  ,    UpazilaName    =    "Fakirhat" }   ,
//                new DistrictUpazila{Id  =   439 ,    DistrictId     =   55  ,    UpazilaName    =    "Kachua UPO" } ,
//                new DistrictUpazila{Id  =   440 ,    DistrictId     =   55  ,    UpazilaName    =    "Mollahat" }   ,
//                new DistrictUpazila{Id  =   441 ,    DistrictId     =   55  ,    UpazilaName    =    "Morelganj" }  ,
//                new DistrictUpazila{Id  =   442 ,    DistrictId     =   55  ,    UpazilaName    =    "Rampal" } ,
//                new DistrictUpazila{Id  =   443 ,    DistrictId     =   55  ,    UpazilaName    =    "Rayenda" }    ,
//                new DistrictUpazila{Id  =   444 ,    DistrictId     =   56  ,    UpazilaName    =    "Alamdanga" }  ,
//                new DistrictUpazila{Id  =   445 ,    DistrictId     =   56  ,    UpazilaName    =    "Chuadanga Sadar" }    ,
//                new DistrictUpazila{Id  =   446 ,    DistrictId     =   56  ,    UpazilaName    =    "Damurhuda" }  ,
//                new DistrictUpazila{Id  =   447 ,    DistrictId     =   56  ,    UpazilaName    =    "Doulatganj" } ,
//                new DistrictUpazila{Id  =   448 ,    DistrictId     =   57  ,    UpazilaName    =    "Bagharpara" } ,
//                new DistrictUpazila{Id  =   449 ,    DistrictId     =   57  ,    UpazilaName    =    "Chaugachha" } ,
//                new DistrictUpazila{Id  =   450 ,    DistrictId     =   57  ,    UpazilaName    =    "Jashore Sadar" }  ,
//                new DistrictUpazila{Id  =   451 ,    DistrictId     =   57  ,    UpazilaName    =    "Jhikargachha" }   ,
//                new DistrictUpazila{Id  =   452 ,    DistrictId     =   57  ,    UpazilaName    =    "Keshabpur" }  ,
//                new DistrictUpazila{Id  =   453 ,    DistrictId     =   57  ,    UpazilaName    =    "Monirampur" } ,
//                new DistrictUpazila{Id  =   454 ,    DistrictId     =   57  ,    UpazilaName    =    "Noapara" }    ,
//                new DistrictUpazila{Id  =   455 ,    DistrictId     =   57  ,    UpazilaName    =    "Sarsa" }  ,
//                new DistrictUpazila{Id  =   456 ,    DistrictId     =   58  ,    UpazilaName    =    "Harinakundu" }    ,
//                new DistrictUpazila{Id  =   457 ,    DistrictId     =   58  ,    UpazilaName    =    "Jhenaidah Sadar" }    ,
//                new DistrictUpazila{Id  =   458 ,    DistrictId     =   58  ,    UpazilaName    =    "Kotchandpur" }    ,
//                new DistrictUpazila{Id  =   459 ,    DistrictId     =   58  ,    UpazilaName    =    "Maheshpur" }  ,
//                new DistrictUpazila{Id  =   460 ,    DistrictId     =   58  ,    UpazilaName    =    "Naldanga" }   ,
//                new DistrictUpazila{Id  =   461 ,    DistrictId     =   58  ,    UpazilaName    =    "Shailakupa" } ,
//                new DistrictUpazila{Id  =   462 ,    DistrictId     =   59  ,    UpazilaName    =    "Alaipur" }    ,
//                new DistrictUpazila{Id  =   463 ,    DistrictId     =   59  ,    UpazilaName    =    "Batiaghat" }  ,
//                new DistrictUpazila{Id  =   464 ,    DistrictId     =   59  ,    UpazilaName    =    "Chalna Bazar" }   ,
//                new DistrictUpazila{Id  =   465 ,    DistrictId     =   59  ,    UpazilaName    =    "Digalia" }    ,
//                new DistrictUpazila{Id  =   466 ,    DistrictId     =   59  ,    UpazilaName    =    "Khulna Sadar" }   ,
//                new DistrictUpazila{Id  =   467 ,    DistrictId     =   59  ,    UpazilaName    =    "Koyra" }  ,
//                new DistrictUpazila{Id  =   468 ,    DistrictId     =   59  ,    UpazilaName    =    "Paikgachha" } ,
//                new DistrictUpazila{Id  =   469 ,    DistrictId     =   59  ,    UpazilaName    =    "Phultala" }   ,
//                new DistrictUpazila{Id  =   470 ,    DistrictId     =   59  ,    UpazilaName    =    "Sajiara" }    ,
//                new DistrictUpazila{Id  =   471 ,    DistrictId     =   59  ,    UpazilaName    =    "Terakhada" }  ,
//                new DistrictUpazila{Id  =   472 ,    DistrictId     =   60  ,    UpazilaName    =    "Bheramara" }  ,
//                new DistrictUpazila{Id  =   473 ,    DistrictId     =   60  ,    UpazilaName    =    "Janipur" }    ,
//                new DistrictUpazila{Id  =   474 ,    DistrictId     =   60  ,    UpazilaName    =    "Kumarkhali" } ,
//                new DistrictUpazila{Id  =   475 ,    DistrictId     =   60  ,    UpazilaName    =    "Kushtia Sadar" }  ,
//                new DistrictUpazila{Id  =   476 ,    DistrictId     =   60  ,    UpazilaName    =    "Mirpur" } ,
//                new DistrictUpazila{Id  =   477 ,    DistrictId     =   60  ,    UpazilaName    =    "Rafayetpur" } ,
//                new DistrictUpazila{Id  =   478 ,    DistrictId     =   61  ,    UpazilaName    =    "Arpara" } ,
//                new DistrictUpazila{Id  =   479 ,    DistrictId     =   61  ,    UpazilaName    =    "Magura Sadar" }   ,
//                new DistrictUpazila{Id  =   480 ,    DistrictId     =   61  ,    UpazilaName    =    "Mohammadpur" }    ,
//                new DistrictUpazila{Id  =   481 ,    DistrictId     =   61  ,    UpazilaName    =    "Shripur" }    ,
//                new DistrictUpazila{Id  =   482 ,    DistrictId     =   62  ,    UpazilaName    =    "Gangni" } ,
//                new DistrictUpazila{Id  =   483 ,    DistrictId     =   62  ,    UpazilaName    =    "Meherpur Sadar" } ,
//                new DistrictUpazila{Id  =   484 ,    DistrictId     =   63  ,    UpazilaName    =    "Kalia" }  ,
//                new DistrictUpazila{Id  =   485 ,    DistrictId     =   63  ,    UpazilaName    =    "Laxmipasha" } ,
//                new DistrictUpazila{Id  =   486 ,    DistrictId     =   63  ,    UpazilaName    =    "Mohajan" }    ,
//                new DistrictUpazila{Id  =   487 ,    DistrictId     =   63  ,    UpazilaName    =    "Narail Sadar" }   ,
//                new DistrictUpazila{Id  =   488 ,    DistrictId     =   64  ,    UpazilaName    =    "Ashashuni" }  ,
//                new DistrictUpazila{Id  =   489 ,    DistrictId     =   64  ,    UpazilaName    =    "Debbhata" }   ,
//                new DistrictUpazila{Id  =   490 ,    DistrictId     =   64  ,    UpazilaName    =    "kalaroa" }    ,
//                new DistrictUpazila{Id  =   491 ,    DistrictId     =   64  ,    UpazilaName    =    "Kaliganj UPO" }   ,
//                new DistrictUpazila{Id  =   492 ,    DistrictId     =   64  ,    UpazilaName    =    "Nakipur" }    ,
//                new DistrictUpazila{Id  =   493 ,    DistrictId     =   64  ,    UpazilaName    =    "Satkhira Sadar" } ,
//                new DistrictUpazila{Id  =   494 ,    DistrictId     =   64  ,    UpazilaName    =    "Taala" }
//            };
//            return districtUpazilas;
//        }
//        public static List<DistrictPostOffice> GetDistrictPostOffices()
//        {
//            List<DistrictPostOffice> districtPostOffices = new List<DistrictPostOffice>()
//            {
//                new DistrictPostOffice{ Id = 1, UpazilaId = 1, PostOfficeName = "Dhaka Cantonment-TSO", PostCode = "1200"},
//                new DistrictPostOffice{ Id = 2, UpazilaId = 2, PostOfficeName = "Dhamrai", PostCode = "1350"},
//                new DistrictPostOffice{ Id = 3, UpazilaId = 2, PostOfficeName = "Kalampur", PostCode = "1351"},
//                new DistrictPostOffice{ Id = 4, UpazilaId = 3, PostOfficeName = "Jigatala TSO", PostCode = "1209"},
//                new DistrictPostOffice{ Id = 5, UpazilaId = 4, PostOfficeName = "Banani TSO", PostCode = "1213"},
//                new DistrictPostOffice{ Id = 6, UpazilaId = 4, PostOfficeName = "Badda", PostCode = "1212"},
//                new DistrictPostOffice{ Id = 7, UpazilaId = 4, PostOfficeName = "Gulshan Model Town", PostCode = "1212"},
//                new DistrictPostOffice{ Id = 8, UpazilaId = 5, PostOfficeName = "Dhania TSO", PostCode = "1236"},
//                new DistrictPostOffice{ Id = 9, UpazilaId = 6, PostOfficeName = "Joypara", PostCode = "1331"},
//                new DistrictPostOffice{ Id = 10, UpazilaId = 6, PostOfficeName = "Narisha", PostCode = "1332"},
//                new DistrictPostOffice{ Id = 11, UpazilaId = 6, PostOfficeName = "Palamganj", PostCode = "1331"},
//                new DistrictPostOffice{ Id = 12, UpazilaId = 7, PostOfficeName = "Kalabagan", PostCode = "1205"},
//                new DistrictPostOffice{ Id = 13, UpazilaId = 8, PostOfficeName = "Ati", PostCode = "1312"},
//                new DistrictPostOffice{ Id = 14, UpazilaId = 8, PostOfficeName = "Dhaka Jute Mills", PostCode = "1311"},
//                new DistrictPostOffice{ Id = 15, UpazilaId = 8, PostOfficeName = "Kalatia", PostCode = "1313"},
//                new DistrictPostOffice{ Id = 16, UpazilaId = 8, PostOfficeName = "Keraniganj", PostCode = "1310"},
//                new DistrictPostOffice{ Id = 17, UpazilaId = 9, PostOfficeName = "KhilgaonTSO", PostCode = "1219"},
//                new DistrictPostOffice{ Id = 18, UpazilaId = 10, PostOfficeName = "KhilkhetTSO", PostCode = "1229"},
//                new DistrictPostOffice{ Id = 19, UpazilaId = 11, PostOfficeName = "Posta TSO", PostCode = "1211"},
//                new DistrictPostOffice{ Id = 20, UpazilaId = 12, PostOfficeName = "Mirpur TSO", PostCode = "1216"},
//                new DistrictPostOffice{ Id = 21, UpazilaId = 13, PostOfficeName = "Mohammadpur Housing", PostCode = "1207"},
//                new DistrictPostOffice{ Id = 22, UpazilaId = 13, PostOfficeName = "Sangsad BhabanTSO", PostCode = "1225"},
//                new DistrictPostOffice{ Id = 23, UpazilaId = 14, PostOfficeName = "BangabhabanTSO", PostCode = "1222"},
//                new DistrictPostOffice{ Id = 24, UpazilaId = 14, PostOfficeName = "DilkushaTSO", PostCode = "1223"},
//                new DistrictPostOffice{ Id = 25, UpazilaId = 15, PostOfficeName = "Agla", PostCode = "1323"},
//                new DistrictPostOffice{ Id = 26, UpazilaId = 15, PostOfficeName = "Churain", PostCode = "1325"},
//                new DistrictPostOffice{ Id = 27, UpazilaId = 15, PostOfficeName = "Daudpur", PostCode = "1322"},
//                new DistrictPostOffice{ Id = 28, UpazilaId = 15, PostOfficeName = "Hasnabad", PostCode = "1321"},
//                new DistrictPostOffice{ Id = 29, UpazilaId = 15, PostOfficeName = "Khalpar", PostCode = "1324"},
//                new DistrictPostOffice{ Id = 30, UpazilaId = 15, PostOfficeName = "Nawabganj", PostCode = "1320"},
//                new DistrictPostOffice{ Id = 31, UpazilaId = 16, PostOfficeName = "Dhaka GPO", PostCode = "1000"},
//                new DistrictPostOffice{ Id = 32, UpazilaId = 17, PostOfficeName = "Shantinagr TSO", PostCode = "1217"},
//                new DistrictPostOffice{ Id = 33, UpazilaId = 18, PostOfficeName = "Basabo TSO", PostCode = "1214"},
//                new DistrictPostOffice{ Id = 34, UpazilaId = 19, PostOfficeName = "Amin Bazar", PostCode = "1348"},
//                new DistrictPostOffice{ Id = 35, UpazilaId = 19, PostOfficeName = "Dairy Farm", PostCode = "1341"},
//                new DistrictPostOffice{ Id = 36, UpazilaId = 19, PostOfficeName = "EPZ", PostCode = "1349"},
//                new DistrictPostOffice{ Id = 37, UpazilaId = 19, PostOfficeName = "Jahangirnagar University", PostCode = "1342"},
//                new DistrictPostOffice{ Id = 38, UpazilaId = 19, PostOfficeName = "Kashem Cotton Mills", PostCode = "1346"},
//                new DistrictPostOffice{ Id = 39, UpazilaId = 19, PostOfficeName = "Rajphulbaria", PostCode = "1347"},
//                new DistrictPostOffice{ Id = 40, UpazilaId = 19, PostOfficeName = "Savar", PostCode = "1340"},
//                new DistrictPostOffice{ Id = 41, UpazilaId = 19, PostOfficeName = "Savar Canttonment", PostCode = "1344"},
//                new DistrictPostOffice{ Id = 42, UpazilaId = 19, PostOfficeName = "Saver P.A.T.C", PostCode = "1343"},
//                new DistrictPostOffice{ Id = 43, UpazilaId = 19, PostOfficeName = "Shimulia", PostCode = "1345"},
//                new DistrictPostOffice{ Id = 44, UpazilaId = 20, PostOfficeName = "Dhaka Sadar HO", PostCode = "1100"},
//                new DistrictPostOffice{ Id = 45, UpazilaId = 20, PostOfficeName = "Gandaria TSO", PostCode = "1204"},
//                new DistrictPostOffice{ Id = 46, UpazilaId = 20, PostOfficeName = "Wari TSO", PostCode = "1203"},
//                new DistrictPostOffice{ Id = 47, UpazilaId = 21, PostOfficeName = "Tejgaon TSO", PostCode = "1215"},
//                new DistrictPostOffice{ Id = 48, UpazilaId = 22, PostOfficeName = "Dhaka Politechnic", PostCode = "1208"},
//                new DistrictPostOffice{ Id = 49, UpazilaId = 23, PostOfficeName = "Uttara Model TownTSO", PostCode = "1230"},
//                new DistrictPostOffice{ Id = 50, UpazilaId = 24, PostOfficeName = "Alfadanga", PostCode = "7870"},
//                new DistrictPostOffice{ Id = 51, UpazilaId = 25, PostOfficeName = "Bhanga", PostCode = "7830"},
//                new DistrictPostOffice{ Id = 52, UpazilaId = 26, PostOfficeName = "Boalmari", PostCode = "7860"},
//                new DistrictPostOffice{ Id = 53, UpazilaId = 26, PostOfficeName = "Rupatpat", PostCode = "7861"},
//                new DistrictPostOffice{ Id = 54, UpazilaId = 27, PostOfficeName = "Charbadrashan", PostCode = "7810"},
//                new DistrictPostOffice{ Id = 55, UpazilaId = 28, PostOfficeName = "Ambikapur", PostCode = "7802"},
//                new DistrictPostOffice{ Id = 56, UpazilaId = 28, PostOfficeName = "Baitulaman Politecni", PostCode = "7803"},
//                new DistrictPostOffice{ Id = 57, UpazilaId = 28, PostOfficeName = "Faridpursadar", PostCode = "7800"},
//                new DistrictPostOffice{ Id = 58, UpazilaId = 28, PostOfficeName = "Kanaipur", PostCode = "7801"},
//                new DistrictPostOffice{ Id = 59, UpazilaId = 29, PostOfficeName = "Kamarkali", PostCode = "7851"},
//                new DistrictPostOffice{ Id = 60, UpazilaId = 29, PostOfficeName = "Madukhali", PostCode = "7850"},
//                new DistrictPostOffice{ Id = 61, UpazilaId = 30, PostOfficeName = "Nagarkanda", PostCode = "7840"},
//                new DistrictPostOffice{ Id = 62, UpazilaId = 30, PostOfficeName = "Talma", PostCode = "7841"},
//                new DistrictPostOffice{ Id = 63, UpazilaId = 31, PostOfficeName = "Bishwa jaker Manjil", PostCode = "7822"},
//                new DistrictPostOffice{ Id = 64, UpazilaId = 31, PostOfficeName = "Hat Krishapur", PostCode = "7821"},
//                new DistrictPostOffice{ Id = 65, UpazilaId = 31, PostOfficeName = "Sadarpur", PostCode = "7820"},
//                new DistrictPostOffice{ Id = 66, UpazilaId = 32, PostOfficeName = "Shriangan", PostCode = "7804"},
//                new DistrictPostOffice{ Id = 67, UpazilaId = 33, PostOfficeName = "B.O.F", PostCode = "1703"},
//                new DistrictPostOffice{ Id = 68, UpazilaId = 33, PostOfficeName = "B.R.R", PostCode = "1701"},
//                new DistrictPostOffice{ Id = 69, UpazilaId = 33, PostOfficeName = "Chandna", PostCode = "1702"},
//                new DistrictPostOffice{ Id = 70, UpazilaId = 33, PostOfficeName = "Gazipur Sadar", PostCode = "1700"},
//                new DistrictPostOffice{ Id = 71, UpazilaId = 33, PostOfficeName = "National University", PostCode = "1704"},
//                new DistrictPostOffice{ Id = 72, UpazilaId = 34, PostOfficeName = "Kaliakaar", PostCode = "1750"},
//                new DistrictPostOffice{ Id = 73, UpazilaId = 34, PostOfficeName = "Safipur", PostCode = "1751"},
//                new DistrictPostOffice{ Id = 74, UpazilaId = 35, PostOfficeName = "Kaliganj", PostCode = "1720"},
//                new DistrictPostOffice{ Id = 75, UpazilaId = 35, PostOfficeName = "Pubail", PostCode = "1721"},
//                new DistrictPostOffice{ Id = 76, UpazilaId = 35, PostOfficeName = "Santanpara", PostCode = "1722"},
//                new DistrictPostOffice{ Id = 77, UpazilaId = 35, PostOfficeName = "Vaoal Jamalpur", PostCode = "1723"},
//                new DistrictPostOffice{ Id = 78, UpazilaId = 36, PostOfficeName = "kapashia", PostCode = "1730"},
//                new DistrictPostOffice{ Id = 79, UpazilaId = 37, PostOfficeName = "Ershad Nagar", PostCode = "1712"},
//                new DistrictPostOffice{ Id = 80, UpazilaId = 37, PostOfficeName = "Monnunagar", PostCode = "1710"},
//                new DistrictPostOffice{ Id = 81, UpazilaId = 38, PostOfficeName = "Barmi", PostCode = "1743"},
//                new DistrictPostOffice{ Id = 82, UpazilaId = 38, PostOfficeName = "Bashamur", PostCode = "1747"},
//                new DistrictPostOffice{ Id = 83, UpazilaId = 38, PostOfficeName = "Boubi", PostCode = "1748"},
//                new DistrictPostOffice{ Id = 84, UpazilaId = 38, PostOfficeName = "Kawraid", PostCode = "1745"},
//                new DistrictPostOffice{ Id = 85, UpazilaId = 38, PostOfficeName = "Satkhamair", PostCode = "1744"},
//                new DistrictPostOffice{ Id = 86, UpazilaId = 38, PostOfficeName = "Sreepur", PostCode = "1740"},
//                new DistrictPostOffice{ Id = 87, UpazilaId = 39, PostOfficeName = "Tepirbari", PostCode = "1740"},
//                new DistrictPostOffice{ Id = 88, UpazilaId = 39, PostOfficeName = "Tengra", PostCode = "1740"},
//                new DistrictPostOffice{ Id = 89, UpazilaId = 39, PostOfficeName = "Rajendrapur", PostCode = "1741"},
//                new DistrictPostOffice{ Id = 90, UpazilaId = 39, PostOfficeName = "Rajendrapur Canttome", PostCode = "1742"},
//                new DistrictPostOffice{ Id = 91, UpazilaId = 40, PostOfficeName = "Nishat Nagar", PostCode = "1711"},
//                new DistrictPostOffice{ Id = 92, UpazilaId = 41, PostOfficeName = "Barfa", PostCode = "8102"},
//                new DistrictPostOffice{ Id = 93, UpazilaId = 41, PostOfficeName = "Chandradighalia", PostCode = "8013"},
//                new DistrictPostOffice{ Id = 94, UpazilaId = 41, PostOfficeName = "Gopalganj Sadar", PostCode = "8100"},
//                new DistrictPostOffice{ Id = 95, UpazilaId = 41, PostOfficeName = "Ulpur", PostCode = "8101"},
//                new DistrictPostOffice{ Id = 96, UpazilaId = 42, PostOfficeName = "Jonapur", PostCode = "8133"},
//                new DistrictPostOffice{ Id = 97, UpazilaId = 42, PostOfficeName = "Kashiani", PostCode = "8130"},
//                new DistrictPostOffice{ Id = 98, UpazilaId = 42, PostOfficeName = "Ramdia College", PostCode = "8131"},
//                new DistrictPostOffice{ Id = 99, UpazilaId = 42, PostOfficeName = "Ratoil", PostCode = "8132"},
//                new DistrictPostOffice{ Id = 100, UpazilaId = 43, PostOfficeName = "Kotalipara", PostCode = "8110"},
//                new DistrictPostOffice{ Id = 101, UpazilaId = 44, PostOfficeName = "Batkiamari", PostCode = "8141"},
//                new DistrictPostOffice{ Id = 102, UpazilaId = 44, PostOfficeName = "Khandarpara", PostCode = "8142"},
//                new DistrictPostOffice{ Id = 103, UpazilaId = 45, PostOfficeName = "Muksudpur", PostCode = "8140"},
//                new DistrictPostOffice{ Id = 104, UpazilaId = 46, PostOfficeName = "Patgati", PostCode = "8121"},
//                new DistrictPostOffice{ Id = 105, UpazilaId = 46, PostOfficeName = "Tungipara", PostCode = "8120"},
//                new DistrictPostOffice{ Id = 106, UpazilaId = 47, PostOfficeName = "Bajitpur", PostCode = "2336"},
//                new DistrictPostOffice{ Id = 107, UpazilaId = 47, PostOfficeName = "Sararchar", PostCode = "2337"},
//                new DistrictPostOffice{ Id = 108, UpazilaId = 48, PostOfficeName = "Bhairab", PostCode = "2350"},
//                new DistrictPostOffice{ Id = 109, UpazilaId = 49, PostOfficeName = "Hossenpur", PostCode = "2320"},
//                new DistrictPostOffice{ Id = 110, UpazilaId = 50, PostOfficeName = "Itna", PostCode = "2390"},
//                new DistrictPostOffice{ Id = 111, UpazilaId = 51, PostOfficeName = "Karimganj", PostCode = "2310"},
//                new DistrictPostOffice{ Id = 112, UpazilaId = 52, PostOfficeName = "Gochhihata", PostCode = "2331"},
//                new DistrictPostOffice{ Id = 113, UpazilaId = 52, PostOfficeName = "Katiadi", PostCode = "2330"},
//                new DistrictPostOffice{ Id = 114, UpazilaId = 53, PostOfficeName = "Kishoreganj S.Mills", PostCode = "2301"},
//                new DistrictPostOffice{ Id = 115, UpazilaId = 53, PostOfficeName = "Kishoreganj Sadar", PostCode = "2300"},
//                new DistrictPostOffice{ Id = 116, UpazilaId = 53, PostOfficeName = "Maizhati", PostCode = "2302"},
//                new DistrictPostOffice{ Id = 117, UpazilaId = 53, PostOfficeName = "Nilganj", PostCode = "2303"},
//                new DistrictPostOffice{ Id = 118, UpazilaId = 54, PostOfficeName = "Laksmipur", PostCode = "2338"},
//                new DistrictPostOffice{ Id = 119, UpazilaId = 54, PostOfficeName = "Chhoysuti", PostCode = "2341"},
//                new DistrictPostOffice{ Id = 120, UpazilaId = 54, PostOfficeName = "Kuliarchar", PostCode = "2340"},
//                new DistrictPostOffice{ Id = 121, UpazilaId = 55, PostOfficeName = "Abdullahpur", PostCode = "2371"},
//                new DistrictPostOffice{ Id = 122, UpazilaId = 55, PostOfficeName = "MIthamoin", PostCode = "2370"},
//                new DistrictPostOffice{ Id = 123, UpazilaId = 56, PostOfficeName = "Nikli", PostCode = "2360"},
//                new DistrictPostOffice{ Id = 124, UpazilaId = 57, PostOfficeName = "Ostagram", PostCode = "2380"},
//                new DistrictPostOffice{ Id = 125, UpazilaId = 58, PostOfficeName = "Pakundia", PostCode = "2326"},
//                new DistrictPostOffice{ Id = 126, UpazilaId = 59, PostOfficeName = "Tarial", PostCode = "2316"},
//                new DistrictPostOffice{ Id = 127, UpazilaId = 60, PostOfficeName = "Bahadurpur", PostCode = "7932"},
//                new DistrictPostOffice{ Id = 128, UpazilaId = 60, PostOfficeName = "Barhamganj", PostCode = "7930"},
//                new DistrictPostOffice{ Id = 129, UpazilaId = 60, PostOfficeName = "Nilaksmibandar", PostCode = "7931"},
//                new DistrictPostOffice{ Id = 130, UpazilaId = 60, PostOfficeName = "Umedpur", PostCode = "7933"},
//                new DistrictPostOffice{ Id = 131, UpazilaId = 61, PostOfficeName = "Kalkini", PostCode = "7920"},
//                new DistrictPostOffice{ Id = 132, UpazilaId = 61, PostOfficeName = "Sahabrampur", PostCode = "7921"},
//                new DistrictPostOffice{ Id = 133, UpazilaId = 62, PostOfficeName = "Charmugria", PostCode = "7901"},
//                new DistrictPostOffice{ Id = 134, UpazilaId = 62, PostOfficeName = "Habiganj", PostCode = "7903"},
//                new DistrictPostOffice{ Id = 135, UpazilaId = 62, PostOfficeName = "Kulpaddi", PostCode = "7902"},
//                new DistrictPostOffice{ Id = 136, UpazilaId = 62, PostOfficeName = "Madaripur Sadar", PostCode = "7900"},
//                new DistrictPostOffice{ Id = 137, UpazilaId = 62, PostOfficeName = "Mustafapur", PostCode = "7904"},
//                new DistrictPostOffice{ Id = 138, UpazilaId = 63, PostOfficeName = "Khalia", PostCode = "7911"},
//                new DistrictPostOffice{ Id = 139, UpazilaId = 63, PostOfficeName = "Rajoir", PostCode = "7910"},
//                new DistrictPostOffice{ Id = 140, UpazilaId = 64, PostOfficeName = "Doulatpur", PostCode = "1860"},
//                new DistrictPostOffice{ Id = 141, UpazilaId = 65, PostOfficeName = "Ghior", PostCode = "1840"},
//                new DistrictPostOffice{ Id = 142, UpazilaId = 66, PostOfficeName = "Jhitka", PostCode = "1831"},
//                new DistrictPostOffice{ Id = 143, UpazilaId = 66, PostOfficeName = "Lechhraganj", PostCode = "1830"},
//                new DistrictPostOffice{ Id = 144, UpazilaId = 67, PostOfficeName = "Barangail", PostCode = "1804"},
//                new DistrictPostOffice{ Id = 145, UpazilaId = 67, PostOfficeName = "Gorpara", PostCode = "1802"},
//                new DistrictPostOffice{ Id = 146, UpazilaId = 67, PostOfficeName = "Mahadebpur", PostCode = "1803"},
//                new DistrictPostOffice{ Id = 147, UpazilaId = 67, PostOfficeName = "Manikganj Bazar", PostCode = "1801"},
//                new DistrictPostOffice{ Id = 148, UpazilaId = 67, PostOfficeName = "Manikganj Sadar", PostCode = "1800"},
//                new DistrictPostOffice{ Id = 149, UpazilaId = 68, PostOfficeName = "Baliati", PostCode = "1811"},
//                new DistrictPostOffice{ Id = 150, UpazilaId = 68, PostOfficeName = "Saturia", PostCode = "1810"},
//                new DistrictPostOffice{ Id = 151, UpazilaId = 69, PostOfficeName = "Aricha", PostCode = "1851"},
//                new DistrictPostOffice{ Id = 152, UpazilaId = 69, PostOfficeName = "Shibaloy", PostCode = "1850"},
//                new DistrictPostOffice{ Id = 153, UpazilaId = 69, PostOfficeName = "Tewta", PostCode = "1852"},
//                new DistrictPostOffice{ Id = 154, UpazilaId = 69, PostOfficeName = "Uthli", PostCode = "1853"},
//                new DistrictPostOffice{ Id = 155, UpazilaId = 70, PostOfficeName = "Baira", PostCode = "1821"},
//                new DistrictPostOffice{ Id = 156, UpazilaId = 70, PostOfficeName = "joymantop", PostCode = "1822"},
//                new DistrictPostOffice{ Id = 157, UpazilaId = 70, PostOfficeName = "Singair", PostCode = "1820"},
//                new DistrictPostOffice{ Id = 158, UpazilaId = 71, PostOfficeName = "Gajaria", PostCode = "1510"},
//                new DistrictPostOffice{ Id = 159, UpazilaId = 71, PostOfficeName = "Hossendi", PostCode = "1511"},
//                new DistrictPostOffice{ Id = 160, UpazilaId = 71, PostOfficeName = "Rasulpur", PostCode = "1512"},
//                new DistrictPostOffice{ Id = 161, UpazilaId = 72, PostOfficeName = "Gouragonj", PostCode = "1334"},
//                new DistrictPostOffice{ Id = 162, UpazilaId = 72, PostOfficeName = "Gouragonj", PostCode = "1534"},
//                new DistrictPostOffice{ Id = 163, UpazilaId = 72, PostOfficeName = "Haldia SO", PostCode = "1532"},
//                new DistrictPostOffice{ Id = 164, UpazilaId = 72, PostOfficeName = "Haridia", PostCode = "1333"},
//                new DistrictPostOffice{ Id = 165, UpazilaId = 72, PostOfficeName = "Haridia DESO", PostCode = "1533"},
//                new DistrictPostOffice{ Id = 166, UpazilaId = 72, PostOfficeName = "Korhati", PostCode = "1531"},
//                new DistrictPostOffice{ Id = 167, UpazilaId = 72, PostOfficeName = "Lohajang", PostCode = "1530"},
//                new DistrictPostOffice{ Id = 168, UpazilaId = 72, PostOfficeName = "Madini Mandal", PostCode = "1335"},
//                new DistrictPostOffice{ Id = 169, UpazilaId = 72, PostOfficeName = "Medini Mandal EDSO", PostCode = "1535"},
//                new DistrictPostOffice{ Id = 170, UpazilaId = 73, PostOfficeName = "Kathakhali", PostCode = "1503"},
//                new DistrictPostOffice{ Id = 171, UpazilaId = 73, PostOfficeName = "Mirkadim", PostCode = "1502"},
//                new DistrictPostOffice{ Id = 172, UpazilaId = 73, PostOfficeName = "Munshiganj Sadar", PostCode = "1500"},
//                new DistrictPostOffice{ Id = 173, UpazilaId = 73, PostOfficeName = "Rikabibazar", PostCode = "1501"},
//                new DistrictPostOffice{ Id = 174, UpazilaId = 74, PostOfficeName = "Ichapur", PostCode = "1542"},
//                new DistrictPostOffice{ Id = 175, UpazilaId = 74, PostOfficeName = "Kola", PostCode = "1541"},
//                new DistrictPostOffice{ Id = 176, UpazilaId = 74, PostOfficeName = "Malkha Nagar", PostCode = "1543"},
//                new DistrictPostOffice{ Id = 177, UpazilaId = 74, PostOfficeName = "Shekher Nagar", PostCode = "1544"},
//                new DistrictPostOffice{ Id = 178, UpazilaId = 74, PostOfficeName = "Sirajdikhan", PostCode = "1540"},
//                new DistrictPostOffice{ Id = 179, UpazilaId = 75, PostOfficeName = "Baghra", PostCode = "1557"},
//                new DistrictPostOffice{ Id = 180, UpazilaId = 75, PostOfficeName = "Rarikhal", PostCode = "1551"},
//                new DistrictPostOffice{ Id = 181, UpazilaId = 75, PostOfficeName = "Bhaggyakul", PostCode = "1558"},
//                new DistrictPostOffice{ Id = 182, UpazilaId = 75, PostOfficeName = "Hashara", PostCode = "1553"},
//                new DistrictPostOffice{ Id = 183, UpazilaId = 75, PostOfficeName = "Kolapara", PostCode = "1554"},
//                new DistrictPostOffice{ Id = 184, UpazilaId = 75, PostOfficeName = "Kumarbhog", PostCode = "1555"},
//                new DistrictPostOffice{ Id = 185, UpazilaId = 75, PostOfficeName = "Maijpara", PostCode = "1552"},
//                new DistrictPostOffice{ Id = 186, UpazilaId = 75, PostOfficeName = "Sreenagar", PostCode = "1550"},
//                new DistrictPostOffice{ Id = 187, UpazilaId = 75, PostOfficeName = "Vaggyakul SO", PostCode = "1556"},
//                new DistrictPostOffice{ Id = 188, UpazilaId = 76, PostOfficeName = "Bajrajugini", PostCode = "1523"},
//                new DistrictPostOffice{ Id = 189, UpazilaId = 76, PostOfficeName = "Baligao", PostCode = "1522"},
//                new DistrictPostOffice{ Id = 190, UpazilaId = 76, PostOfficeName = "Betkahat", PostCode = "1521"},
//                new DistrictPostOffice{ Id = 191, UpazilaId = 76, PostOfficeName = "Dighirpar", PostCode = "1525"},
//                new DistrictPostOffice{ Id = 192, UpazilaId = 76, PostOfficeName = "Hasail", PostCode = "1524"},
//                new DistrictPostOffice{ Id = 193, UpazilaId = 76, PostOfficeName = "Pura", PostCode = "1527"},
//                new DistrictPostOffice{ Id = 194, UpazilaId = 76, PostOfficeName = "Pura EDSO", PostCode = "1526"},
//                new DistrictPostOffice{ Id = 195, UpazilaId = 76, PostOfficeName = "Tangibari", PostCode = "1520"},
//                new DistrictPostOffice{ Id = 196, UpazilaId = 77, PostOfficeName = "Araihazar", PostCode = "1450"},
//                new DistrictPostOffice{ Id = 197, UpazilaId = 77, PostOfficeName = "Gopaldi", PostCode = "1451"},
//                new DistrictPostOffice{ Id = 198, UpazilaId = 78, PostOfficeName = "Baidder Bazar", PostCode = "1440"},
//                new DistrictPostOffice{ Id = 199, UpazilaId = 78, PostOfficeName = "Bara Nagar", PostCode = "1441"},
//                new DistrictPostOffice{ Id = 200, UpazilaId = 78, PostOfficeName = "Barodi", PostCode = "1442"},
//                new DistrictPostOffice{ Id = 201, UpazilaId = 79, PostOfficeName = "Bandar", PostCode = "1410"},
//                new DistrictPostOffice{ Id = 202, UpazilaId = 79, PostOfficeName = "BIDS", PostCode = "1413"},
//                new DistrictPostOffice{ Id = 203, UpazilaId = 79, PostOfficeName = "D.C Mills", PostCode = "1411"},
//                new DistrictPostOffice{ Id = 204, UpazilaId = 79, PostOfficeName = "Madanganj", PostCode = "1414"},
//                new DistrictPostOffice{ Id = 205, UpazilaId = 79, PostOfficeName = "Nabiganj", PostCode = "1412"},
//                new DistrictPostOffice{ Id = 206, UpazilaId = 80, PostOfficeName = "Fatulla Bazar", PostCode = "1421"},
//                new DistrictPostOffice{ Id = 207, UpazilaId = 80, PostOfficeName = "Fatullah", PostCode = "1420"},
//                new DistrictPostOffice{ Id = 208, UpazilaId = 81, PostOfficeName = "Narayanganj Sadar", PostCode = "1400"},
//                new DistrictPostOffice{ Id = 209, UpazilaId = 82, PostOfficeName = "Bhulta", PostCode = "1462"},
//                new DistrictPostOffice{ Id = 210, UpazilaId = 82, PostOfficeName = "Kanchan", PostCode = "1461"},
//                new DistrictPostOffice{ Id = 211, UpazilaId = 82, PostOfficeName = "Murapara", PostCode = "1464"},
//                new DistrictPostOffice{ Id = 212, UpazilaId = 82, PostOfficeName = "Nagri", PostCode = "1463"},
//                new DistrictPostOffice{ Id = 213, UpazilaId = 82, PostOfficeName = "Rupganj", PostCode = "1460"},
//                new DistrictPostOffice{ Id = 214, UpazilaId = 83, PostOfficeName = "Adamjeenagar", PostCode = "1431"},
//                new DistrictPostOffice{ Id = 215, UpazilaId = 83, PostOfficeName = "LN Mills", PostCode = "1432"},
//                new DistrictPostOffice{ Id = 216, UpazilaId = 83, PostOfficeName = "Siddirganj", PostCode = "1430"},
//                new DistrictPostOffice{ Id = 217, UpazilaId = 84, PostOfficeName = "Jampur", PostCode = "1460"},
//                new DistrictPostOffice{ Id = 218, UpazilaId = 85, PostOfficeName = "Belabo", PostCode = "1640"},
//                new DistrictPostOffice{ Id = 219, UpazilaId = 86, PostOfficeName = "Madhabdi", PostCode = "1604"},
//                new DistrictPostOffice{ Id = 220, UpazilaId = 87, PostOfficeName = "Hatirdia", PostCode = "1651"},
//                new DistrictPostOffice{ Id = 221, UpazilaId = 87, PostOfficeName = "Katabaria", PostCode = "1652"},
//                new DistrictPostOffice{ Id = 222, UpazilaId = 87, PostOfficeName = "Monohordi", PostCode = "1650"},
//                new DistrictPostOffice{ Id = 223, UpazilaId = 88, PostOfficeName = "Karimpur", PostCode = "1605"},
//                new DistrictPostOffice{ Id = 224, UpazilaId = 88, PostOfficeName = "Narsingdi College", PostCode = "1602"},
//                new DistrictPostOffice{ Id = 225, UpazilaId = 88, PostOfficeName = "Narsingdi Sadar", PostCode = "1600"},
//                new DistrictPostOffice{ Id = 226, UpazilaId = 88, PostOfficeName = "Panchdona", PostCode = "1603"},
//                new DistrictPostOffice{ Id = 227, UpazilaId = 88, PostOfficeName = "UMC Jute Mills", PostCode = "1601"},
//                new DistrictPostOffice{ Id = 228, UpazilaId = 89, PostOfficeName = "Char Sindhur", PostCode = "1612"},
//                new DistrictPostOffice{ Id = 229, UpazilaId = 89, PostOfficeName = "Ghorashal", PostCode = "1613"},
//                new DistrictPostOffice{ Id = 230, UpazilaId = 89, PostOfficeName = "Sarkarkhana", PostCode = "1611"},
//                new DistrictPostOffice{ Id = 231, UpazilaId = 89, PostOfficeName = "Palash", PostCode = "1610"},
//                new DistrictPostOffice{ Id = 232, UpazilaId = 90, PostOfficeName = "Bazar Hasnabad", PostCode = "1631"},
//                new DistrictPostOffice{ Id = 233, UpazilaId = 90, PostOfficeName = "Radhaganj bazar", PostCode = "1632"},
//                new DistrictPostOffice{ Id = 234, UpazilaId = 90, PostOfficeName = "Raypura", PostCode = "1630"},
//                new DistrictPostOffice{ Id = 235, UpazilaId = 91, PostOfficeName = "Shibpur", PostCode = "1620"},
//                new DistrictPostOffice{ Id = 236, UpazilaId = 92, PostOfficeName = "Baliakandi", PostCode = "7730"},
//                new DistrictPostOffice{ Id = 237, UpazilaId = 92, PostOfficeName = "Nalia", PostCode = "7731"},
//                new DistrictPostOffice{ Id = 238, UpazilaId = 93, PostOfficeName = "Mrigibazar", PostCode = "7723"},
//                new DistrictPostOffice{ Id = 239, UpazilaId = 93, PostOfficeName = "Pangsha", PostCode = "7720"},
//                new DistrictPostOffice{ Id = 240, UpazilaId = 93, PostOfficeName = "Ramkol", PostCode = "7721"},
//                new DistrictPostOffice{ Id = 241, UpazilaId = 93, PostOfficeName = "Ratandia", PostCode = "7722"},
//                new DistrictPostOffice{ Id = 242, UpazilaId = 94, PostOfficeName = "Goalanda", PostCode = "7710"},
//                new DistrictPostOffice{ Id = 243, UpazilaId = 94, PostOfficeName = "Khankhanapur", PostCode = "7711"},
//                new DistrictPostOffice{ Id = 244, UpazilaId = 94, PostOfficeName = "Rajbari Sadar", PostCode = "7700"},
//                new DistrictPostOffice{ Id = 245, UpazilaId = 95, PostOfficeName = "Bhedorganj", PostCode = "8030"},
//                new DistrictPostOffice{ Id = 246, UpazilaId = 96, PostOfficeName = "Damudhya", PostCode = "8040"},
//                new DistrictPostOffice{ Id = 247, UpazilaId = 97, PostOfficeName = "Gosairhat", PostCode = "8050"},
//                new DistrictPostOffice{ Id = 248, UpazilaId = 98, PostOfficeName = "Jajira", PostCode = "8010"},
//                new DistrictPostOffice{ Id = 249, UpazilaId = 99, PostOfficeName = "Bhozeshwar", PostCode = "8021"},
//                new DistrictPostOffice{ Id = 250, UpazilaId = 99, PostOfficeName = "Gharisar", PostCode = "8022"},
//                new DistrictPostOffice{ Id = 251, UpazilaId = 99, PostOfficeName = "Kartikpur", PostCode = "8024"},
//                new DistrictPostOffice{ Id = 252, UpazilaId = 99, PostOfficeName = "Naria", PostCode = "8020"},
//                new DistrictPostOffice{ Id = 253, UpazilaId = 99, PostOfficeName = "Upshi", PostCode = "8023"},
//                new DistrictPostOffice{ Id = 254, UpazilaId = 100, PostOfficeName = "Angaria", PostCode = "8001"},
//                new DistrictPostOffice{ Id = 255, UpazilaId = 100, PostOfficeName = "Chikandi", PostCode = "8002"},
//                new DistrictPostOffice{ Id = 256, UpazilaId = 100, PostOfficeName = "Shariatpur Sadar", PostCode = "8000"},
//                new DistrictPostOffice{ Id = 257, UpazilaId = 101, PostOfficeName = "Basail", PostCode = "1920"},
//                new DistrictPostOffice{ Id = 258, UpazilaId = 102, PostOfficeName = "Bhuapur", PostCode = "1960"},
//                new DistrictPostOffice{ Id = 259, UpazilaId = 103, PostOfficeName = "Delduar", PostCode = "1910"},
//                new DistrictPostOffice{ Id = 260, UpazilaId = 103, PostOfficeName = "Elasin", PostCode = "1913"},
//                new DistrictPostOffice{ Id = 261, UpazilaId = 103, PostOfficeName = "Hinga Nagar", PostCode = "1914"},
//                new DistrictPostOffice{ Id = 262, UpazilaId = 103, PostOfficeName = "Jangalia", PostCode = "1911"},
//                new DistrictPostOffice{ Id = 263, UpazilaId = 103, PostOfficeName = "Lowhati", PostCode = "1915"},
//                new DistrictPostOffice{ Id = 264, UpazilaId = 103, PostOfficeName = "Patharail", PostCode = "1912"},
//                new DistrictPostOffice{ Id = 265, UpazilaId = 104, PostOfficeName = "D. Pakutia", PostCode = "1982"},
//                new DistrictPostOffice{ Id = 266, UpazilaId = 104, PostOfficeName = "Dhalapara", PostCode = "1983"},
//                new DistrictPostOffice{ Id = 267, UpazilaId = 104, PostOfficeName = "Ghatial", PostCode = "1980"},
//                new DistrictPostOffice{ Id = 268, UpazilaId = 104, PostOfficeName = "Lohani", PostCode = "1984"},
//                new DistrictPostOffice{ Id = 269, UpazilaId = 104, PostOfficeName = "Zahidganj", PostCode = "1981"},
//                new DistrictPostOffice{ Id = 270, UpazilaId = 105, PostOfficeName = "Gopalpur", PostCode = "1990"},
//                new DistrictPostOffice{ Id = 271, UpazilaId = 105, PostOfficeName = "Hemnagar", PostCode = "1992"},
//                new DistrictPostOffice{ Id = 272, UpazilaId = 105, PostOfficeName = "Jhowail", PostCode = "1991"},
//                new DistrictPostOffice{ Id = 273, UpazilaId = 105, PostOfficeName = "Chatutia", PostCode = "1991"},
//                new DistrictPostOffice{ Id = 274, UpazilaId = 106, PostOfficeName = "Ballabazar", PostCode = "1973"},
//                new DistrictPostOffice{ Id = 275, UpazilaId = 106, PostOfficeName = "Elinga", PostCode = "1974"},
//                new DistrictPostOffice{ Id = 276, UpazilaId = 106, PostOfficeName = "Kalihati", PostCode = "1970"},
//                new DistrictPostOffice{ Id = 277, UpazilaId = 106, PostOfficeName = "Nagarbari", PostCode = "1977"},
//                new DistrictPostOffice{ Id = 278, UpazilaId = 106, PostOfficeName = "Nagarbari SO", PostCode = "1976"},
//                new DistrictPostOffice{ Id = 279, UpazilaId = 106, PostOfficeName = "Nagbari", PostCode = "1972"},
//                new DistrictPostOffice{ Id = 280, UpazilaId = 106, PostOfficeName = "Palisha", PostCode = "1975"},
//                new DistrictPostOffice{ Id = 281, UpazilaId = 106, PostOfficeName = "Rajafair", PostCode = "1971"},
//                new DistrictPostOffice{ Id = 282, UpazilaId = 107, PostOfficeName = "Kashkawlia", PostCode = "1930"},
//                new DistrictPostOffice{ Id = 283, UpazilaId = 108, PostOfficeName = "Dhonbari", PostCode = "1997"},
//                new DistrictPostOffice{ Id = 284, UpazilaId = 108, PostOfficeName = "Madhupur", PostCode = "1996"},
//                new DistrictPostOffice{ Id = 285, UpazilaId = 109, PostOfficeName = "Gorai", PostCode = "1941"},
//                new DistrictPostOffice{ Id = 286, UpazilaId = 109, PostOfficeName = "Jarmuki", PostCode = "1944"},
//                new DistrictPostOffice{ Id = 287, UpazilaId = 109, PostOfficeName = "M.C. College", PostCode = "1942"},
//                new DistrictPostOffice{ Id = 288, UpazilaId = 109, PostOfficeName = "Mirzapur", PostCode = "1940"},
//                new DistrictPostOffice{ Id = 289, UpazilaId = 109, PostOfficeName = "Mohera", PostCode = "1945"},
//                new DistrictPostOffice{ Id = 290, UpazilaId = 109, PostOfficeName = "Warri paikpara", PostCode = "1943"},
//                new DistrictPostOffice{ Id = 291, UpazilaId = 110, PostOfficeName = "Dhuburia", PostCode = "1937"},
//                new DistrictPostOffice{ Id = 292, UpazilaId = 110, PostOfficeName = "Nagarpur", PostCode = "1936"},
//                new DistrictPostOffice{ Id = 293, UpazilaId = 110, PostOfficeName = "Salimabad", PostCode = "1938"},
//                new DistrictPostOffice{ Id = 294, UpazilaId = 111, PostOfficeName = "Kochua", PostCode = "1951"},
//                new DistrictPostOffice{ Id = 295, UpazilaId = 111, PostOfficeName = "Sakhipur", PostCode = "1950"},
//                new DistrictPostOffice{ Id = 296, UpazilaId = 112, PostOfficeName = "Kagmari", PostCode = "1901"},
//                new DistrictPostOffice{ Id = 297, UpazilaId = 112, PostOfficeName = "Korotia", PostCode = "1903"},
//                new DistrictPostOffice{ Id = 298, UpazilaId = 112, PostOfficeName = "Purabari", PostCode = "1904"},
//                new DistrictPostOffice{ Id = 299, UpazilaId = 112, PostOfficeName = "Santosh", PostCode = "1902"},
//                new DistrictPostOffice{ Id = 300, UpazilaId = 112, PostOfficeName = "Tangail Sadar", PostCode = "1900"},
//                new DistrictPostOffice{ Id = 301, UpazilaId = 113, PostOfficeName = "Bakshiganj", PostCode = "2140"},
//                new DistrictPostOffice{ Id = 302, UpazilaId = 114, PostOfficeName = "Dewangonj", PostCode = "2030"},
//                new DistrictPostOffice{ Id = 303, UpazilaId = 114, PostOfficeName = "Dewangonj S. Mills", PostCode = "2032"},
//                new DistrictPostOffice{ Id = 304, UpazilaId = 115, PostOfficeName = "Durmoot", PostCode = "2021"},
//                new DistrictPostOffice{ Id = 305, UpazilaId = 115, PostOfficeName = "Gilabari", PostCode = "2022"},
//                new DistrictPostOffice{ Id = 306, UpazilaId = 115, PostOfficeName = "Islampur", PostCode = "2020"},
//                new DistrictPostOffice{ Id = 307, UpazilaId = 116, PostOfficeName = "Jamalpur", PostCode = "2000"},
//                new DistrictPostOffice{ Id = 308, UpazilaId = 116, PostOfficeName = "Nandina", PostCode = "2001"},
//                new DistrictPostOffice{ Id = 309, UpazilaId = 116, PostOfficeName = "Narundi", PostCode = "2002"},
//                new DistrictPostOffice{ Id = 310, UpazilaId = 117, PostOfficeName = "Balijhuri", PostCode = "2041"},
//                new DistrictPostOffice{ Id = 311, UpazilaId = 117, PostOfficeName = "Madarganj", PostCode = "2040"},
//                new DistrictPostOffice{ Id = 312, UpazilaId = 117, PostOfficeName = "Adarvita", PostCode = "2051"},
//                new DistrictPostOffice{ Id = 313, UpazilaId = 118, PostOfficeName = "Jalalpur", PostCode = "2011"},
//                new DistrictPostOffice{ Id = 314, UpazilaId = 118, PostOfficeName = "Mahmudpur", PostCode = "2013"},
//                new DistrictPostOffice{ Id = 315, UpazilaId = 118, PostOfficeName = "Malancha", PostCode = "2012"},
//                new DistrictPostOffice{ Id = 316, UpazilaId = 118, PostOfficeName = "Melandah", PostCode = "2010"},
//                new DistrictPostOffice{ Id = 317, UpazilaId = 119, PostOfficeName = "Bausee", PostCode = "2052"},
//                new DistrictPostOffice{ Id = 318, UpazilaId = 119, PostOfficeName = "Jagannath Ghat", PostCode = "2053"},
//                new DistrictPostOffice{ Id = 319, UpazilaId = 119, PostOfficeName = "Jamuna Sar Karkhana", PostCode = "2055"},
//                new DistrictPostOffice{ Id = 320, UpazilaId = 119, PostOfficeName = "Pingna", PostCode = "2054"},
//                new DistrictPostOffice{ Id = 321, UpazilaId = 119, PostOfficeName = "Sharishabari", PostCode = "2050"},
//                new DistrictPostOffice{ Id = 322, UpazilaId = 120, PostOfficeName = "Bhaluka", PostCode = "2240"},
//                new DistrictPostOffice{ Id = 323, UpazilaId = 121, PostOfficeName = "Fulbaria", PostCode = "2216"},
//                new DistrictPostOffice{ Id = 324, UpazilaId = 122, PostOfficeName = "Dobasia", PostCode = "2234"},
//                new DistrictPostOffice{ Id = 325, UpazilaId = 122, PostOfficeName = "Gaforgaon", PostCode = "2230"},
//                new DistrictPostOffice{ Id = 326, UpazilaId = 122, PostOfficeName = "Kandipara", PostCode = "2233"},
//                new DistrictPostOffice{ Id = 327, UpazilaId = 122, PostOfficeName = "Shibganj", PostCode = "2231"},
//                new DistrictPostOffice{ Id = 328, UpazilaId = 122, PostOfficeName = "Usti", PostCode = "2232"},
//                new DistrictPostOffice{ Id = 329, UpazilaId = 123, PostOfficeName = "Gouripur", PostCode = "2270"},
//                new DistrictPostOffice{ Id = 330, UpazilaId = 123, PostOfficeName = "Ramgopalpur", PostCode = "2271"},
//                new DistrictPostOffice{ Id = 331, UpazilaId = 124, PostOfficeName = "Dhara", PostCode = "2261"},
//                new DistrictPostOffice{ Id = 332, UpazilaId = 124, PostOfficeName = "Haluaghat", PostCode = "2260"},
//                new DistrictPostOffice{ Id = 333, UpazilaId = 124, PostOfficeName = "Munshirhat", PostCode = "2262"},
//                new DistrictPostOffice{ Id = 334, UpazilaId = 125, PostOfficeName = "Atharabari", PostCode = "2282"},
//                new DistrictPostOffice{ Id = 335, UpazilaId = 125, PostOfficeName = "Isshwargonj", PostCode = "2280"},
//                new DistrictPostOffice{ Id = 336, UpazilaId = 125, PostOfficeName = "Sohagi", PostCode = "2281"},
//                new DistrictPostOffice{ Id = 337, UpazilaId = 126, PostOfficeName = "Muktagachha", PostCode = "2210"},
//                new DistrictPostOffice{ Id = 338, UpazilaId = 127, PostOfficeName = "Agriculture Universi", PostCode = "2202"},
//                new DistrictPostOffice{ Id = 339, UpazilaId = 127, PostOfficeName = "Biddyaganj", PostCode = "2204"},
//                new DistrictPostOffice{ Id = 340, UpazilaId = 127, PostOfficeName = "Kawatkhali", PostCode = "2201"},
//                new DistrictPostOffice{ Id = 341, UpazilaId = 127, PostOfficeName = "Mymensingh Sadar", PostCode = "2200"},
//                new DistrictPostOffice{ Id = 342, UpazilaId = 127, PostOfficeName = "Pearpur", PostCode = "2205"},
//                new DistrictPostOffice{ Id = 343, UpazilaId = 127, PostOfficeName = "Shombhuganj", PostCode = "2203"},
//                new DistrictPostOffice{ Id = 344, UpazilaId = 128, PostOfficeName = "Gangail", PostCode = "2291"},
//                new DistrictPostOffice{ Id = 345, UpazilaId = 128, PostOfficeName = "Nandail", PostCode = "2290"},
//                new DistrictPostOffice{ Id = 346, UpazilaId = 129, PostOfficeName = "Beltia", PostCode = "2251"},
//                new DistrictPostOffice{ Id = 347, UpazilaId = 129, PostOfficeName = "Phulpur", PostCode = "2250"},
//                new DistrictPostOffice{ Id = 348, UpazilaId = 129, PostOfficeName = "Tarakanda", PostCode = "2252"},
//                new DistrictPostOffice{ Id = 349, UpazilaId = 130, PostOfficeName = "Ahmadbad", PostCode = "2221"},
//                new DistrictPostOffice{ Id = 350, UpazilaId = 130, PostOfficeName = "Dhala", PostCode = "2223"},
//                new DistrictPostOffice{ Id = 351, UpazilaId = 130, PostOfficeName = "Ram Amritaganj", PostCode = "2222"},
//                new DistrictPostOffice{ Id = 352, UpazilaId = 130, PostOfficeName = "Trishal", PostCode = "2220"},
//                new DistrictPostOffice{ Id = 353, UpazilaId = 131, PostOfficeName = "Atpara", PostCode = "2470"},
//                new DistrictPostOffice{ Id = 354, UpazilaId = 132, PostOfficeName = "Barhatta", PostCode = "2440"},
//                new DistrictPostOffice{ Id = 355, UpazilaId = 133, PostOfficeName = "Dharampasha", PostCode = "2450"},
//                new DistrictPostOffice{ Id = 356, UpazilaId = 134, PostOfficeName = "Dhobaura", PostCode = "2416"},
//                new DistrictPostOffice{ Id = 357, UpazilaId = 134, PostOfficeName = "Sakoai", PostCode = "2417"},
//                new DistrictPostOffice{ Id = 358, UpazilaId = 135, PostOfficeName = "Kalmakanda", PostCode = "2430"},
//                new DistrictPostOffice{ Id = 359, UpazilaId = 136, PostOfficeName = "Kendua", PostCode = "2480"},
//                new DistrictPostOffice{ Id = 360, UpazilaId = 137, PostOfficeName = "Khaliajhri", PostCode = "2460"},
//                new DistrictPostOffice{ Id = 361, UpazilaId = 137, PostOfficeName = "Shaldigha", PostCode = "2462"},
//                new DistrictPostOffice{ Id = 362, UpazilaId = 138, PostOfficeName = "Madan", PostCode = "2490"},
//                new DistrictPostOffice{ Id = 363, UpazilaId = 139, PostOfficeName = "Moddoynagar", PostCode = "2456"},
//                new DistrictPostOffice{ Id = 364, UpazilaId = 140, PostOfficeName = "Mohanganj", PostCode = "2446"},
//                new DistrictPostOffice{ Id = 365, UpazilaId = 141, PostOfficeName = "Baikherhati", PostCode = "2401"},
//                new DistrictPostOffice{ Id = 366, UpazilaId = 141, PostOfficeName = "Netrakona Sadar", PostCode = "2400"},
//                new DistrictPostOffice{ Id = 367, UpazilaId = 142, PostOfficeName = "Jaria Jhanjhail", PostCode = "2412"},
//                new DistrictPostOffice{ Id = 368, UpazilaId = 142, PostOfficeName = "Purbadhola", PostCode = "2410"},
//                new DistrictPostOffice{ Id = 369, UpazilaId = 142, PostOfficeName = "Shamgonj", PostCode = "2411"},
//                new DistrictPostOffice{ Id = 370, UpazilaId = 143, PostOfficeName = "Susnng Durgapur", PostCode = "2420"},
//                new DistrictPostOffice{ Id = 371, UpazilaId = 144, PostOfficeName = "Bakshigonj", PostCode = "2140"},
//                new DistrictPostOffice{ Id = 372, UpazilaId = 145, PostOfficeName = "Jhinaigati", PostCode = "2120"},
//                new DistrictPostOffice{ Id = 373, UpazilaId = 146, PostOfficeName = "Gonopaddi", PostCode = "2151"},
//                new DistrictPostOffice{ Id = 374, UpazilaId = 146, PostOfficeName = "Nakla", PostCode = "2150"},
//                new DistrictPostOffice{ Id = 375, UpazilaId = 147, PostOfficeName = "Hatibandha", PostCode = "2111"},
//                new DistrictPostOffice{ Id = 376, UpazilaId = 147, PostOfficeName = "Nalitabari", PostCode = "2110"},
//                new DistrictPostOffice{ Id = 377, UpazilaId = 148, PostOfficeName = "Sherpur Shadar", PostCode = "2100"},
//                new DistrictPostOffice{ Id = 378, UpazilaId = 149, PostOfficeName = "Shribardi", PostCode = "2130"},
//                new DistrictPostOffice{ Id = 379, UpazilaId = 150, PostOfficeName = "Azmireeganj", PostCode = "3360"},
//                new DistrictPostOffice{ Id = 380, UpazilaId = 151, PostOfficeName = "Bahubal", PostCode = "3310"},
//                new DistrictPostOffice{ Id = 381, UpazilaId = 152, PostOfficeName = "Baniachang", PostCode = "3350"},
//                new DistrictPostOffice{ Id = 382, UpazilaId = 152, PostOfficeName = "Jatrapasha", PostCode = "3351"},
//                new DistrictPostOffice{ Id = 383, UpazilaId = 152, PostOfficeName = "Kadirganj", PostCode = "3352"},
//                new DistrictPostOffice{ Id = 384, UpazilaId = 153, PostOfficeName = "Chandpurbagan", PostCode = "3321"},
//                new DistrictPostOffice{ Id = 385, UpazilaId = 153, PostOfficeName = "Chunarughat", PostCode = "3320"},
//                new DistrictPostOffice{ Id = 386, UpazilaId = 153, PostOfficeName = "Narapati", PostCode = "3322"},
//                new DistrictPostOffice{ Id = 387, UpazilaId = 154, PostOfficeName = "Gopaya", PostCode = "3302"},
//                new DistrictPostOffice{ Id = 388, UpazilaId = 154, PostOfficeName = "Habiganj Sadar", PostCode = "3300"},
//                new DistrictPostOffice{ Id = 389, UpazilaId = 154, PostOfficeName = "Shaestaganj", PostCode = "3301"},
//                new DistrictPostOffice{ Id = 390, UpazilaId = 155, PostOfficeName = "Kalauk", PostCode = "3340"},
//                new DistrictPostOffice{ Id = 391, UpazilaId = 155, PostOfficeName = "Lakhai", PostCode = "3341"},
//                new DistrictPostOffice{ Id = 392, UpazilaId = 156, PostOfficeName = "Itakhola", PostCode = "3331"},
//                new DistrictPostOffice{ Id = 393, UpazilaId = 156, PostOfficeName = "Madhabpur", PostCode = "3330"},
//                new DistrictPostOffice{ Id = 394, UpazilaId = 156, PostOfficeName = "Saihamnagar", PostCode = "3333"},
//                new DistrictPostOffice{ Id = 395, UpazilaId = 156, PostOfficeName = "Shahajibazar", PostCode = "3332"},
//                new DistrictPostOffice{ Id = 396, UpazilaId = 157, PostOfficeName = "Digalbak", PostCode = "3373"},
//                new DistrictPostOffice{ Id = 397, UpazilaId = 157, PostOfficeName = "Golduba", PostCode = "3372"},
//                new DistrictPostOffice{ Id = 398, UpazilaId = 157, PostOfficeName = "Goplarbazar", PostCode = "3371"},
//                new DistrictPostOffice{ Id = 399, UpazilaId = 157, PostOfficeName = "Inathganj", PostCode = "3374"},
//                new DistrictPostOffice{ Id = 400, UpazilaId = 157, PostOfficeName = "Nabiganj", PostCode = "3370"},
//                new DistrictPostOffice{ Id = 401, UpazilaId = 158, PostOfficeName = "Baralekha", PostCode = "3250"},
//                new DistrictPostOffice{ Id = 402, UpazilaId = 158, PostOfficeName = "Dhakkhinbag", PostCode = "3252"},
//                new DistrictPostOffice{ Id = 403, UpazilaId = 158, PostOfficeName = "Juri", PostCode = "3251"},
//                new DistrictPostOffice{ Id = 404, UpazilaId = 158, PostOfficeName = "Purbashahabajpur", PostCode = "3253"},
//                new DistrictPostOffice{ Id = 405, UpazilaId = 159, PostOfficeName = "Kamalganj", PostCode = "3220"},
//                new DistrictPostOffice{ Id = 406, UpazilaId = 159, PostOfficeName = "Keramatnaga", PostCode = "3221"},
//                new DistrictPostOffice{ Id = 407, UpazilaId = 159, PostOfficeName = "Munshibazar", PostCode = "3224"},
//                new DistrictPostOffice{ Id = 408, UpazilaId = 159, PostOfficeName = "Patrakhola", PostCode = "3222"},
//                new DistrictPostOffice{ Id = 409, UpazilaId = 159, PostOfficeName = "Shamsher Nagar", PostCode = "3223"},
//                new DistrictPostOffice{ Id = 410, UpazilaId = 160, PostOfficeName = "Baramchal", PostCode = "3237"},
//                new DistrictPostOffice{ Id = 411, UpazilaId = 160, PostOfficeName = "Kajaldhara", PostCode = "3234"},
//                new DistrictPostOffice{ Id = 412, UpazilaId = 160, PostOfficeName = "Karimpur", PostCode = "3235"},
//                new DistrictPostOffice{ Id = 413, UpazilaId = 160, PostOfficeName = "Kulaura", PostCode = "3230"},
//                new DistrictPostOffice{ Id = 414, UpazilaId = 160, PostOfficeName = "Langla", PostCode = "3232"},
//                new DistrictPostOffice{ Id = 415, UpazilaId = 160, PostOfficeName = "Prithimpasha", PostCode = "3233"},
//                new DistrictPostOffice{ Id = 416, UpazilaId = 160, PostOfficeName = "Tillagaon", PostCode = "3231"},
//                new DistrictPostOffice{ Id = 417, UpazilaId = 161, PostOfficeName = "Afrozganj", PostCode = "3203"},
//                new DistrictPostOffice{ Id = 418, UpazilaId = 161, PostOfficeName = "Barakapan", PostCode = "3201"},
//                new DistrictPostOffice{ Id = 419, UpazilaId = 161, PostOfficeName = "Monumukh", PostCode = "3202"},
//                new DistrictPostOffice{ Id = 420, UpazilaId = 161, PostOfficeName = "Moulvibazar Sadar", PostCode = "3200"},
//                new DistrictPostOffice{ Id = 421, UpazilaId = 162, PostOfficeName = "Rajnagar", PostCode = "3240"},
//                new DistrictPostOffice{ Id = 422, UpazilaId = 163, PostOfficeName = "Kalighat", PostCode = "3212"},
//                new DistrictPostOffice{ Id = 423, UpazilaId = 163, PostOfficeName = "Khejurichhara", PostCode = "3213"},
//                new DistrictPostOffice{ Id = 424, UpazilaId = 163, PostOfficeName = "Narain Chora", PostCode = "3211"},
//                new DistrictPostOffice{ Id = 425, UpazilaId = 163, PostOfficeName = "Satgaon", PostCode = "3214"},
//                new DistrictPostOffice{ Id = 426, UpazilaId = 163, PostOfficeName = "Srimangal", PostCode = "3210"},
//                new DistrictPostOffice{ Id = 427, UpazilaId = 164, PostOfficeName = "Bishamsapur", PostCode = "3010"},
//                new DistrictPostOffice{ Id = 428, UpazilaId = 165, PostOfficeName = "Chhatak", PostCode = "3080"},
//                new DistrictPostOffice{ Id = 429, UpazilaId = 165, PostOfficeName = "Chhatak Cement Facto", PostCode = "3081"},
//                new DistrictPostOffice{ Id = 430, UpazilaId = 165, PostOfficeName = "Chhatak Paper Mills", PostCode = "3082"},
//                new DistrictPostOffice{ Id = 431, UpazilaId = 165, PostOfficeName = "Chourangi Bazar", PostCode = "3893"},
//                new DistrictPostOffice{ Id = 432, UpazilaId = 165, PostOfficeName = "Gabindaganj", PostCode = "3083"},
//                new DistrictPostOffice{ Id = 433, UpazilaId = 165, PostOfficeName = "Gabindaganj Natun Ba", PostCode = "3084"},
//                new DistrictPostOffice{ Id = 434, UpazilaId = 165, PostOfficeName = "Islamabad", PostCode = "3088"},
//                new DistrictPostOffice{ Id = 435, UpazilaId = 165, PostOfficeName = "jahidpur", PostCode = "3087"},
//                new DistrictPostOffice{ Id = 436, UpazilaId = 165, PostOfficeName = "Khurma", PostCode = "3085"},
//                new DistrictPostOffice{ Id = 437, UpazilaId = 165, PostOfficeName = "Moinpur", PostCode = "3086"},
//                new DistrictPostOffice{ Id = 438, UpazilaId = 166, PostOfficeName = "Dhirai Chandpur", PostCode = "3040"},
//                new DistrictPostOffice{ Id = 439, UpazilaId = 166, PostOfficeName = "Jagdal", PostCode = "3041"},
//                new DistrictPostOffice{ Id = 440, UpazilaId = 167, PostOfficeName = "Duara bazar", PostCode = "3070"},
//                new DistrictPostOffice{ Id = 441, UpazilaId = 168, PostOfficeName = "Ghungiar", PostCode = "3050"},
//                new DistrictPostOffice{ Id = 442, UpazilaId = 169, PostOfficeName = "Atuajan", PostCode = "3062"},
//                new DistrictPostOffice{ Id = 443, UpazilaId = 169, PostOfficeName = "Hasan Fatemapur", PostCode = "3063"},
//                new DistrictPostOffice{ Id = 444, UpazilaId = 169, PostOfficeName = "Jagnnathpur", PostCode = "3060"},
//                new DistrictPostOffice{ Id = 445, UpazilaId = 169, PostOfficeName = "Rasulganj", PostCode = "3064"},
//                new DistrictPostOffice{ Id = 446, UpazilaId = 169, PostOfficeName = "Shiramsi", PostCode = "3065"},
//                new DistrictPostOffice{ Id = 447, UpazilaId = 169, PostOfficeName = "Syedpur", PostCode = "3061"},
//                new DistrictPostOffice{ Id = 448, UpazilaId = 169, PostOfficeName = "Dawrai Bazar", PostCode = "3127"},
//                new DistrictPostOffice{ Id = 449, UpazilaId = 170, PostOfficeName = "Sachna", PostCode = "3020"},
//                new DistrictPostOffice{ Id = 450, UpazilaId = 171, PostOfficeName = "Pagla", PostCode = "3001"},
//                new DistrictPostOffice{ Id = 451, UpazilaId = 171, PostOfficeName = "Patharia", PostCode = "3002"},
//                new DistrictPostOffice{ Id = 452, UpazilaId = 171, PostOfficeName = "Sunamganj Sadar", PostCode = "3000"},
//                new DistrictPostOffice{ Id = 453, UpazilaId = 172, PostOfficeName = "Tahirpur", PostCode = "3030"},
//                new DistrictPostOffice{ Id = 454, UpazilaId = 173, PostOfficeName = "Balaganj", PostCode = "3120"},
//                new DistrictPostOffice{ Id = 455, UpazilaId = 173, PostOfficeName = "Begumpur", PostCode = "3125"},
//                new DistrictPostOffice{ Id = 456, UpazilaId = 173, PostOfficeName = "Brahman Shashon", PostCode = "3122"},
//                new DistrictPostOffice{ Id = 457, UpazilaId = 173, PostOfficeName = "Gaharpur", PostCode = "3128"},
//                new DistrictPostOffice{ Id = 458, UpazilaId = 173, PostOfficeName = "Goala Bazar", PostCode = "3124"},
//                new DistrictPostOffice{ Id = 459, UpazilaId = 173, PostOfficeName = "Karua", PostCode = "3121"},
//                new DistrictPostOffice{ Id = 460, UpazilaId = 173, PostOfficeName = "Kathal Khair", PostCode = "3127"},
//                new DistrictPostOffice{ Id = 461, UpazilaId = 173, PostOfficeName = "Natun Bazar", PostCode = "3129"},
//                new DistrictPostOffice{ Id = 462, UpazilaId = 173, PostOfficeName = "Omarpur", PostCode = "3126"},
//                new DistrictPostOffice{ Id = 463, UpazilaId = 174, PostOfficeName = "Tajpur", PostCode = "3123"},
//                new DistrictPostOffice{ Id = 464, UpazilaId = 175, PostOfficeName = "Bianibazar", PostCode = "3170"},
//                new DistrictPostOffice{ Id = 465, UpazilaId = 175, PostOfficeName = "Churkai", PostCode = "3175"},
//                new DistrictPostOffice{ Id = 466, UpazilaId = 175, PostOfficeName = "jaldup", PostCode = "3171"},
//                new DistrictPostOffice{ Id = 467, UpazilaId = 175, PostOfficeName = "Kurar bazar", PostCode = "3173"},
//                new DistrictPostOffice{ Id = 468, UpazilaId = 175, PostOfficeName = "Mathiura", PostCode = "3172"},
//                new DistrictPostOffice{ Id = 469, UpazilaId = 175, PostOfficeName = "Salia bazar", PostCode = "3174"},
//                new DistrictPostOffice{ Id = 470, UpazilaId = 176, PostOfficeName = "Bishwanath", PostCode = "3130"},
//                new DistrictPostOffice{ Id = 471, UpazilaId = 176, PostOfficeName = "Dashghar", PostCode = "3131"},
//                new DistrictPostOffice{ Id = 472, UpazilaId = 176, PostOfficeName = "Deokalas", PostCode = "3133"},
//                new DistrictPostOffice{ Id = 473, UpazilaId = 176, PostOfficeName = "Doulathpur", PostCode = "3132"},
//                new DistrictPostOffice{ Id = 474, UpazilaId = 176, PostOfficeName = "Singer kanch", PostCode = "3134"},
//                new DistrictPostOffice{ Id = 475, UpazilaId = 177, PostOfficeName = "Fenchuganj", PostCode = "3116"},
//                new DistrictPostOffice{ Id = 476, UpazilaId = 177, PostOfficeName = "Fenchuganj SareKarkh", PostCode = "3117"},
//                new DistrictPostOffice{ Id = 477, UpazilaId = 178, PostOfficeName = "Chiknagul", PostCode = "3152"},
//                new DistrictPostOffice{ Id = 478, UpazilaId = 178, PostOfficeName = "Goainghat", PostCode = "3150"},
//                new DistrictPostOffice{ Id = 479, UpazilaId = 178, PostOfficeName = "Jaflong", PostCode = "3151"},
//                new DistrictPostOffice{ Id = 480, UpazilaId = 179, PostOfficeName = "banigram", PostCode = "3164"},
//                new DistrictPostOffice{ Id = 481, UpazilaId = 179, PostOfficeName = "Chandanpur", PostCode = "3165"},
//                new DistrictPostOffice{ Id = 482, UpazilaId = 179, PostOfficeName = "Dakkhin Bhadashore", PostCode = "3162"},
//                new DistrictPostOffice{ Id = 483, UpazilaId = 179, PostOfficeName = "Dhaka Dakkshin", PostCode = "3161"},
//                new DistrictPostOffice{ Id = 484, UpazilaId = 179, PostOfficeName = "Golapganj", PostCode = "3160"},
//                new DistrictPostOffice{ Id = 485, UpazilaId = 179, PostOfficeName = "Ranaping", PostCode = "3163"},
//                new DistrictPostOffice{ Id = 486, UpazilaId = 180, PostOfficeName = "Jaintapur", PostCode = "3156"},
//                new DistrictPostOffice{ Id = 487, UpazilaId = 181, PostOfficeName = "Ichhamati", PostCode = "3191"},
//                new DistrictPostOffice{ Id = 488, UpazilaId = 181, PostOfficeName = "Jakiganj", PostCode = "3190"},
//                new DistrictPostOffice{ Id = 489, UpazilaId = 182, PostOfficeName = "Chatulbazar", PostCode = "3181"},
//                new DistrictPostOffice{ Id = 490, UpazilaId = 182, PostOfficeName = "Gachbari", PostCode = "3183"},
//                new DistrictPostOffice{ Id = 491, UpazilaId = 182, PostOfficeName = "Kanaighat", PostCode = "3180"},
//                new DistrictPostOffice{ Id = 492, UpazilaId = 182, PostOfficeName = "Manikganj", PostCode = "3182"},
//                new DistrictPostOffice{ Id = 493, UpazilaId = 183, PostOfficeName = "Kompanyganj", PostCode = "3140"},
//                new DistrictPostOffice{ Id = 494, UpazilaId = 184, PostOfficeName = "Birahimpur", PostCode = "3106"},
//                new DistrictPostOffice{ Id = 495, UpazilaId = 184, PostOfficeName = "Jalalabad", PostCode = "3107"},
//                new DistrictPostOffice{ Id = 496, UpazilaId = 184, PostOfficeName = "Jalalabad Cantoment", PostCode = "3104"},
//                new DistrictPostOffice{ Id = 497, UpazilaId = 184, PostOfficeName = "Kadamtali", PostCode = "3111"},
//                new DistrictPostOffice{ Id = 498, UpazilaId = 184, PostOfficeName = "Kamalbazer", PostCode = "3112"},
//                new DistrictPostOffice{ Id = 499, UpazilaId = 184, PostOfficeName = "Khadimnagar", PostCode = "3103"},
//                new DistrictPostOffice{ Id = 500, UpazilaId = 184, PostOfficeName = "Lalbazar", PostCode = "3113"},
//                new DistrictPostOffice{ Id = 501, UpazilaId = 184, PostOfficeName = "Mogla", PostCode = "3108"},
//                new DistrictPostOffice{ Id = 502, UpazilaId = 184, PostOfficeName = "Ranga Hajiganj", PostCode = "3109"},
//                new DistrictPostOffice{ Id = 503, UpazilaId = 184, PostOfficeName = "Shahajalal Science &", PostCode = "3114"},
//                new DistrictPostOffice{ Id = 504, UpazilaId = 184, PostOfficeName = "Silam", PostCode = "3105"},
//                new DistrictPostOffice{ Id = 505, UpazilaId = 184, PostOfficeName = "Sylhet Sadar", PostCode = "3100"},
//                new DistrictPostOffice{ Id = 506, UpazilaId = 184, PostOfficeName = "Sylhet Biman Bondar", PostCode = "3102"},
//                new DistrictPostOffice{ Id = 507, UpazilaId = 184, PostOfficeName = "Sylhet Cadet Col", PostCode = "3101"},
//                new DistrictPostOffice{ Id = 508, UpazilaId = 185, PostOfficeName = "Alikadam", PostCode = "4650"},
//                new DistrictPostOffice{ Id = 509, UpazilaId = 186, PostOfficeName = "Bandarban Sadar", PostCode = "4600"},
//                new DistrictPostOffice{ Id = 510, UpazilaId = 187, PostOfficeName = "Naikhong", PostCode = "4660"},
//                new DistrictPostOffice{ Id = 511, UpazilaId = 188, PostOfficeName = "Roanchhari", PostCode = "4610"},
//                new DistrictPostOffice{ Id = 512, UpazilaId = 189, PostOfficeName = "Ruma", PostCode = "4620"},
//                new DistrictPostOffice{ Id = 513, UpazilaId = 190, PostOfficeName = "Lama", PostCode = "4641"},
//                new DistrictPostOffice{ Id = 514, UpazilaId = 190, PostOfficeName = "Thanchi", PostCode = "4630"},
//                new DistrictPostOffice{ Id = 515, UpazilaId = 191, PostOfficeName = "Akhaura", PostCode = "3450"},
//                new DistrictPostOffice{ Id = 516, UpazilaId = 191, PostOfficeName = "Azampur", PostCode = "3451"},
//                new DistrictPostOffice{ Id = 517, UpazilaId = 191, PostOfficeName = "Gangasagar", PostCode = "3452"},
//                new DistrictPostOffice{ Id = 518, UpazilaId = 192, PostOfficeName = "Banchharampur", PostCode = "3420"},
//                new DistrictPostOffice{ Id = 519, UpazilaId = 193, PostOfficeName = "Ashuganj", PostCode = "3402"},
//                new DistrictPostOffice{ Id = 520, UpazilaId = 193, PostOfficeName = "Ashuganj Share", PostCode = "3403"},
//                new DistrictPostOffice{ Id = 521, UpazilaId = 193, PostOfficeName = "Brahamanbaria Sadar", PostCode = "3400"},
//                new DistrictPostOffice{ Id = 522, UpazilaId = 193, PostOfficeName = "Poun", PostCode = "3404"},
//                new DistrictPostOffice{ Id = 523, UpazilaId = 193, PostOfficeName = "Talshahar", PostCode = "3401"},
//                new DistrictPostOffice{ Id = 524, UpazilaId = 194, PostOfficeName = "Chandidar", PostCode = "3462"},
//                new DistrictPostOffice{ Id = 525, UpazilaId = 194, PostOfficeName = "Chargachh", PostCode = "3463"},
//                new DistrictPostOffice{ Id = 526, UpazilaId = 194, PostOfficeName = "Gopinathpur", PostCode = "3464"},
//                new DistrictPostOffice{ Id = 527, UpazilaId = 194, PostOfficeName = "Kasba", PostCode = "3460"},
//                new DistrictPostOffice{ Id = 528, UpazilaId = 194, PostOfficeName = "Kuti", PostCode = "3461"},
//                new DistrictPostOffice{ Id = 529, UpazilaId = 195, PostOfficeName = "Jibanganj", PostCode = "3419"},
//                new DistrictPostOffice{ Id = 530, UpazilaId = 195, PostOfficeName = "Kaitala", PostCode = "3417"},
//                new DistrictPostOffice{ Id = 531, UpazilaId = 195, PostOfficeName = "Laubfatehpur", PostCode = "3411"},
//                new DistrictPostOffice{ Id = 532, UpazilaId = 195, PostOfficeName = "Nabinagar", PostCode = "3410"},
//                new DistrictPostOffice{ Id = 533, UpazilaId = 195, PostOfficeName = "Rasullabad", PostCode = "3412"},
//                new DistrictPostOffice{ Id = 534, UpazilaId = 195, PostOfficeName = "Ratanpur", PostCode = "3414"},
//                new DistrictPostOffice{ Id = 535, UpazilaId = 195, PostOfficeName = "Salimganj", PostCode = "3418"},
//                new DistrictPostOffice{ Id = 536, UpazilaId = 195, PostOfficeName = "Shahapur", PostCode = "3415"},
//                new DistrictPostOffice{ Id = 537, UpazilaId = 195, PostOfficeName = "Shamgram", PostCode = "3413"},
//                new DistrictPostOffice{ Id = 538, UpazilaId = 196, PostOfficeName = "Fandauk", PostCode = "3441"},
//                new DistrictPostOffice{ Id = 539, UpazilaId = 196, PostOfficeName = "Nasirnagar", PostCode = "3440"},
//                new DistrictPostOffice{ Id = 540, UpazilaId = 197, PostOfficeName = "Chandura", PostCode = "3432"},
//                new DistrictPostOffice{ Id = 541, UpazilaId = 197, PostOfficeName = "Sarial", PostCode = "3430"},
//                new DistrictPostOffice{ Id = 542, UpazilaId = 197, PostOfficeName = "Shahbajpur", PostCode = "3431"},
//                new DistrictPostOffice{ Id = 543, UpazilaId = 198, PostOfficeName = "Baburhat", PostCode = "3602"},
//                new DistrictPostOffice{ Id = 544, UpazilaId = 198, PostOfficeName = "Chandpur Sadar", PostCode = "3600"},
//                new DistrictPostOffice{ Id = 545, UpazilaId = 198, PostOfficeName = "Puranbazar", PostCode = "3601"},
//                new DistrictPostOffice{ Id = 546, UpazilaId = 198, PostOfficeName = "Sahatali", PostCode = "3603"},
//                new DistrictPostOffice{ Id = 547, UpazilaId = 199, PostOfficeName = "Chandra", PostCode = "3651"},
//                new DistrictPostOffice{ Id = 548, UpazilaId = 199, PostOfficeName = "Faridganj", PostCode = "3650"},
//                new DistrictPostOffice{ Id = 549, UpazilaId = 199, PostOfficeName = "Gridkaliandia", PostCode = "3653"},
//                new DistrictPostOffice{ Id = 550, UpazilaId = 199, PostOfficeName = "Islampur Shah Isain", PostCode = "3655"},
//                new DistrictPostOffice{ Id = 551, UpazilaId = 199, PostOfficeName = "Rampurbazar", PostCode = "3654"},
//                new DistrictPostOffice{ Id = 552, UpazilaId = 199, PostOfficeName = "Rupsha", PostCode = "3652"},
//                new DistrictPostOffice{ Id = 553, UpazilaId = 200, PostOfficeName = "Bolakhal", PostCode = "3611"},
//                new DistrictPostOffice{ Id = 554, UpazilaId = 200, PostOfficeName = "Hajiganj", PostCode = "3610"},
//                new DistrictPostOffice{ Id = 555, UpazilaId = 201, PostOfficeName = "Gandamara", PostCode = "3661"},
//                new DistrictPostOffice{ Id = 556, UpazilaId = 201, PostOfficeName = "Hayemchar", PostCode = "3660"},
//                new DistrictPostOffice{ Id = 557, UpazilaId = 202, PostOfficeName = "Kachua", PostCode = "3630"},
//                new DistrictPostOffice{ Id = 558, UpazilaId = 202, PostOfficeName = "Pak Shrirampur", PostCode = "3631"},
//                new DistrictPostOffice{ Id = 559, UpazilaId = 202, PostOfficeName = "Rahima Nagar", PostCode = "3632"},
//                new DistrictPostOffice{ Id = 560, UpazilaId = 202, PostOfficeName = "Shachar", PostCode = "3633"},
//                new DistrictPostOffice{ Id = 561, UpazilaId = 203, PostOfficeName = "Kalipur", PostCode = "3642"},
//                new DistrictPostOffice{ Id = 562, UpazilaId = 203, PostOfficeName = "Matlobganj", PostCode = "3640"},
//                new DistrictPostOffice{ Id = 563, UpazilaId = 203, PostOfficeName = "Mohanpur", PostCode = "3641"},
//                new DistrictPostOffice{ Id = 564, UpazilaId = 204, PostOfficeName = "Chotoshi", PostCode = "3623"},
//                new DistrictPostOffice{ Id = 565, UpazilaId = 204, PostOfficeName = "Islamia Madrasha", PostCode = "3624"},
//                new DistrictPostOffice{ Id = 566, UpazilaId = 204, PostOfficeName = "Khilabazar", PostCode = "3621"},
//                new DistrictPostOffice{ Id = 567, UpazilaId = 204, PostOfficeName = "Pashchim Kherihar Al", PostCode = "3622"},
//                new DistrictPostOffice{ Id = 568, UpazilaId = 204, PostOfficeName = "UNKILA", PostCode = "3620"},
//                new DistrictPostOffice{ Id = 569, UpazilaId = 205, PostOfficeName = "Anowara", PostCode = "4376"},
//                new DistrictPostOffice{ Id = 570, UpazilaId = 205, PostOfficeName = "Battali", PostCode = "4378"},
//                new DistrictPostOffice{ Id = 571, UpazilaId = 205, PostOfficeName = "Paroikora", PostCode = "4377"},
//                new DistrictPostOffice{ Id = 572, UpazilaId = 206, PostOfficeName = "Boalkhali", PostCode = "4366"},
//                new DistrictPostOffice{ Id = 573, UpazilaId = 206, PostOfficeName = "Charandwip", PostCode = "4369"},
//                new DistrictPostOffice{ Id = 574, UpazilaId = 206, PostOfficeName = "Iqbal Park", PostCode = "4365"},
//                new DistrictPostOffice{ Id = 575, UpazilaId = 206, PostOfficeName = "Kadurkhal", PostCode = "4368"},
//                new DistrictPostOffice{ Id = 576, UpazilaId = 206, PostOfficeName = "Kanungopara", PostCode = "4363"},
//                new DistrictPostOffice{ Id = 577, UpazilaId = 206, PostOfficeName = "Sakpura", PostCode = "4367"},
//                new DistrictPostOffice{ Id = 578, UpazilaId = 206, PostOfficeName = "Saroatoli", PostCode = "4364"},
//                new DistrictPostOffice{ Id = 579, UpazilaId = 207, PostOfficeName = "Al- Amin Baria Madra", PostCode = "4221"},
//                new DistrictPostOffice{ Id = 580, UpazilaId = 207, PostOfficeName = "Amin Jute Mills", PostCode = "4211"},
//                new DistrictPostOffice{ Id = 581, UpazilaId = 207, PostOfficeName = "Anandabazar", PostCode = "4215"},
//                new DistrictPostOffice{ Id = 582, UpazilaId = 207, PostOfficeName = "Bayezid Bostami", PostCode = "4210"},
//                new DistrictPostOffice{ Id = 583, UpazilaId = 207, PostOfficeName = "Chandgaon", PostCode = "4212"},
//                new DistrictPostOffice{ Id = 584, UpazilaId = 207, PostOfficeName = "Chawkbazar", PostCode = "4203"},
//                new DistrictPostOffice{ Id = 585, UpazilaId = 207, PostOfficeName = "Chitt. Cantonment", PostCode = "4220"},
//                new DistrictPostOffice{ Id = 586, UpazilaId = 207, PostOfficeName = "Chitt. Customs Acca", PostCode = "4219"},
//                new DistrictPostOffice{ Id = 587, UpazilaId = 207, PostOfficeName = "Chitt. Politechnic In", PostCode = "4209"},
//                new DistrictPostOffice{ Id = 588, UpazilaId = 207, PostOfficeName = "Chitt. Sailers Colon", PostCode = "4218"},
//                new DistrictPostOffice{ Id = 589, UpazilaId = 207, PostOfficeName = "Chattogram Airport", PostCode = "4205"},
//                new DistrictPostOffice{ Id = 590, UpazilaId = 207, PostOfficeName = "Chattogram Bandar", PostCode = "4100"},
//                new DistrictPostOffice{ Id = 591, UpazilaId = 207, PostOfficeName = "Chattogram GPO", PostCode = "4000"},
//                new DistrictPostOffice{ Id = 592, UpazilaId = 207, PostOfficeName = "Export Processing", PostCode = "4223"},
//                new DistrictPostOffice{ Id = 593, UpazilaId = 207, PostOfficeName = "Firozshah", PostCode = "4207"},
//                new DistrictPostOffice{ Id = 594, UpazilaId = 207, PostOfficeName = "Halishahar", PostCode = "4216"},
//                new DistrictPostOffice{ Id = 595, UpazilaId = 207, PostOfficeName = "Khulshi", PostCode = "4225"},
//                new DistrictPostOffice{ Id = 596, UpazilaId = 207, PostOfficeName = "Jalalabad", PostCode = "4214"},
//                new DistrictPostOffice{ Id = 597, UpazilaId = 207, PostOfficeName = "Jaldia Merine Accade", PostCode = "4206"},
//                new DistrictPostOffice{ Id = 598, UpazilaId = 207, PostOfficeName = "Middle Patenga", PostCode = "4222"},
//                new DistrictPostOffice{ Id = 599, UpazilaId = 207, PostOfficeName = "Mohard", PostCode = "4208"},
//                new DistrictPostOffice{ Id = 600, UpazilaId = 207, PostOfficeName = "North Halishahar", PostCode = "4226"},
//                new DistrictPostOffice{ Id = 601, UpazilaId = 207, PostOfficeName = "North Katuli", PostCode = "4217"},
//                new DistrictPostOffice{ Id = 602, UpazilaId = 207, PostOfficeName = "Pahartoli", PostCode = "4202"},
//                new DistrictPostOffice{ Id = 603, UpazilaId = 207, PostOfficeName = "Patenga", PostCode = "4204"},
//                new DistrictPostOffice{ Id = 604, UpazilaId = 207, PostOfficeName = "Rampur TSO", PostCode = "4224"},
//                new DistrictPostOffice{ Id = 605, UpazilaId = 207, PostOfficeName = "Wazedia", PostCode = "4213"},
//                new DistrictPostOffice{ Id = 606, UpazilaId = 208, PostOfficeName = "Barma", PostCode = "4383"},
//                new DistrictPostOffice{ Id = 607, UpazilaId = 208, PostOfficeName = "Dohazari", PostCode = "4382"},
//                new DistrictPostOffice{ Id = 608, UpazilaId = 208, PostOfficeName = "East Joara", PostCode = "4380"},
//                new DistrictPostOffice{ Id = 609, UpazilaId = 208, PostOfficeName = "Gachbaria", PostCode = "4381"},
//                new DistrictPostOffice{ Id = 610, UpazilaId = 209, PostOfficeName = "Bhandar Sharif", PostCode = "4352"},
//                new DistrictPostOffice{ Id = 611, UpazilaId = 209, PostOfficeName = "Fatikchhari", PostCode = "4350"},
//                new DistrictPostOffice{ Id = 612, UpazilaId = 209, PostOfficeName = "Harualchhari", PostCode = "4354"},
//                new DistrictPostOffice{ Id = 613, UpazilaId = 209, PostOfficeName = "Najirhat", PostCode = "4353"},
//                new DistrictPostOffice{ Id = 614, UpazilaId = 209, PostOfficeName = "Nanupur", PostCode = "4351"},
//                new DistrictPostOffice{ Id = 615, UpazilaId = 209, PostOfficeName = "Narayanhat", PostCode = "4355"},
//                new DistrictPostOffice{ Id = 616, UpazilaId = 210, PostOfficeName = "Chitt.University", PostCode = "4331"},
//                new DistrictPostOffice{ Id = 617, UpazilaId = 210, PostOfficeName = "Fatahabad", PostCode = "4335"},
//                new DistrictPostOffice{ Id = 618, UpazilaId = 210, PostOfficeName = "Gorduara", PostCode = "4332"},
//                new DistrictPostOffice{ Id = 619, UpazilaId = 210, PostOfficeName = "Hathazari", PostCode = "4330"},
//                new DistrictPostOffice{ Id = 620, UpazilaId = 210, PostOfficeName = "Katirhat", PostCode = "4333"},
//                new DistrictPostOffice{ Id = 621, UpazilaId = 210, PostOfficeName = "Madrasa", PostCode = "4339"},
//                new DistrictPostOffice{ Id = 622, UpazilaId = 210, PostOfficeName = "Mirzapur", PostCode = "4334"},
//                new DistrictPostOffice{ Id = 623, UpazilaId = 210, PostOfficeName = "Nuralibari", PostCode = "4337"},
//                new DistrictPostOffice{ Id = 624, UpazilaId = 210, PostOfficeName = "Yunus Nagar", PostCode = "4338"},
//                new DistrictPostOffice{ Id = 625, UpazilaId = 211, PostOfficeName = "Banigram", PostCode = "4393"},
//                new DistrictPostOffice{ Id = 626, UpazilaId = 211, PostOfficeName = "Gunagari", PostCode = "4392"},
//                new DistrictPostOffice{ Id = 627, UpazilaId = 211, PostOfficeName = "Jaldi", PostCode = "4390"},
//                new DistrictPostOffice{ Id = 628, UpazilaId = 211, PostOfficeName = "Khan Bahadur", PostCode = "4391"},
//                new DistrictPostOffice{ Id = 629, UpazilaId = 212, PostOfficeName = "Chunti", PostCode = "4398"},
//                new DistrictPostOffice{ Id = 630, UpazilaId = 212, PostOfficeName = "Lohagara", PostCode = "4396"},
//                new DistrictPostOffice{ Id = 631, UpazilaId = 212, PostOfficeName = "Padua", PostCode = "4397"},
//                new DistrictPostOffice{ Id = 632, UpazilaId = 213, PostOfficeName = "Abutorab", PostCode = "4321"},
//                new DistrictPostOffice{ Id = 633, UpazilaId = 213, PostOfficeName = "Azampur", PostCode = "4325"},
//                new DistrictPostOffice{ Id = 634, UpazilaId = 213, PostOfficeName = "Bharawazhat", PostCode = "4323"},
//                new DistrictPostOffice{ Id = 635, UpazilaId = 213, PostOfficeName = "Darrogahat", PostCode = "4322"},
//                new DistrictPostOffice{ Id = 636, UpazilaId = 213, PostOfficeName = "Joarganj", PostCode = "4324"},
//                new DistrictPostOffice{ Id = 637, UpazilaId = 213, PostOfficeName = "Korerhat", PostCode = "4327"},
//                new DistrictPostOffice{ Id = 638, UpazilaId = 213, PostOfficeName = "Mirsharai", PostCode = "4320"},
//                new DistrictPostOffice{ Id = 639, UpazilaId = 213, PostOfficeName = "Mohazanhat", PostCode = "4328"},
//                new DistrictPostOffice{ Id = 640, UpazilaId = 214, PostOfficeName = "Budhpara", PostCode = "4371"},
//                new DistrictPostOffice{ Id = 641, UpazilaId = 214, PostOfficeName = "Patiya Head Office", PostCode = "4370"},
//                new DistrictPostOffice{ Id = 642, UpazilaId = 215, PostOfficeName = "Dhamair", PostCode = "4361"},
//                new DistrictPostOffice{ Id = 643, UpazilaId = 215, PostOfficeName = "Rangunia", PostCode = "4360"},
//                new DistrictPostOffice{ Id = 644, UpazilaId = 216, PostOfficeName = "B.I.T Post Office", PostCode = "4349"},
//                new DistrictPostOffice{ Id = 645, UpazilaId = 216, PostOfficeName = "Beenajuri", PostCode = "4341"},
//                new DistrictPostOffice{ Id = 646, UpazilaId = 216, PostOfficeName = "Dewanpur", PostCode = "4347"},
//                new DistrictPostOffice{ Id = 647, UpazilaId = 216, PostOfficeName = "Fatepur", PostCode = "4345"},
//                new DistrictPostOffice{ Id = 648, UpazilaId = 216, PostOfficeName = "Gahira", PostCode = "4343"},
//                new DistrictPostOffice{ Id = 649, UpazilaId = 217, PostOfficeName = "Guzra Noapara", PostCode = "4346"},
//                new DistrictPostOffice{ Id = 650, UpazilaId = 217, PostOfficeName = "jagannath Hat", PostCode = "4344"},
//                new DistrictPostOffice{ Id = 651, UpazilaId = 217, PostOfficeName = "Kundeshwari", PostCode = "4342"},
//                new DistrictPostOffice{ Id = 652, UpazilaId = 217, PostOfficeName = "Mohamuni", PostCode = "4348"},
//                new DistrictPostOffice{ Id = 653, UpazilaId = 217, PostOfficeName = "Rouzan", PostCode = "4340"},
//                new DistrictPostOffice{ Id = 654, UpazilaId = 218, PostOfficeName = "Sandwip", PostCode = "4300"},
//                new DistrictPostOffice{ Id = 655, UpazilaId = 218, PostOfficeName = "Shiberhat", PostCode = "4301"},
//                new DistrictPostOffice{ Id = 656, UpazilaId = 218, PostOfficeName = "Urirchar", PostCode = "4302"},
//                new DistrictPostOffice{ Id = 657, UpazilaId = 219, PostOfficeName = "Baitul Ijjat", PostCode = "4387"},
//                new DistrictPostOffice{ Id = 658, UpazilaId = 219, PostOfficeName = "Bazalia", PostCode = "4388"},
//                new DistrictPostOffice{ Id = 659, UpazilaId = 219, PostOfficeName = "Satkania", PostCode = "4386"},
//                new DistrictPostOffice{ Id = 660, UpazilaId = 220, PostOfficeName = "Barabkunda", PostCode = "4312"},
//                new DistrictPostOffice{ Id = 661, UpazilaId = 220, PostOfficeName = "Baroidhala", PostCode = "4311"},
//                new DistrictPostOffice{ Id = 662, UpazilaId = 220, PostOfficeName = "Bawashbaria", PostCode = "4313"},
//                new DistrictPostOffice{ Id = 663, UpazilaId = 220, PostOfficeName = "Bhatiari", PostCode = "4315"},
//                new DistrictPostOffice{ Id = 664, UpazilaId = 220, PostOfficeName = "Fouzdarhat", PostCode = "4316"},
//                new DistrictPostOffice{ Id = 665, UpazilaId = 220, PostOfficeName = "Jafrabad", PostCode = "4317"},
//                new DistrictPostOffice{ Id = 666, UpazilaId = 220, PostOfficeName = "Kumira", PostCode = "4314"},
//                new DistrictPostOffice{ Id = 667, UpazilaId = 220, PostOfficeName = "Sitakunda", PostCode = "4310"},
//                new DistrictPostOffice{ Id = 668, UpazilaId = 221, PostOfficeName = "Badarkali", PostCode = "4742"},
//                new DistrictPostOffice{ Id = 669, UpazilaId = 221, PostOfficeName = "Chiringga", PostCode = "4740"},
//                new DistrictPostOffice{ Id = 670, UpazilaId = 221, PostOfficeName = "Chiringga S.O", PostCode = "4741"},
//                new DistrictPostOffice{ Id = 671, UpazilaId = 221, PostOfficeName = "Malumghat", PostCode = "4743"},
//                new DistrictPostOffice{ Id = 672, UpazilaId = 222, PostOfficeName = "Coxs Bazar Sadar", PostCode = "4700"},
//                new DistrictPostOffice{ Id = 673, UpazilaId = 222, PostOfficeName = "Eidga", PostCode = "4702"},
//                new DistrictPostOffice{ Id = 674, UpazilaId = 222, PostOfficeName = "Zhilanja", PostCode = "4701"},
//                new DistrictPostOffice{ Id = 675, UpazilaId = 223, PostOfficeName = "Gorakghat", PostCode = "4710"},
//                new DistrictPostOffice{ Id = 676, UpazilaId = 224, PostOfficeName = "Kutubdia", PostCode = "4720"},
//                new DistrictPostOffice{ Id = 677, UpazilaId = 225, PostOfficeName = "Ramu", PostCode = "4730"},
//                new DistrictPostOffice{ Id = 678, UpazilaId = 226, PostOfficeName = "Hnila", PostCode = "4761"},
//                new DistrictPostOffice{ Id = 679, UpazilaId = 226, PostOfficeName = "St.Martin", PostCode = "4762"},
//                new DistrictPostOffice{ Id = 680, UpazilaId = 226, PostOfficeName = "Teknaf", PostCode = "4760"},
//                new DistrictPostOffice{ Id = 681, UpazilaId = 227, PostOfficeName = "Ukhia", PostCode = "4750"},
//                new DistrictPostOffice{ Id = 682, UpazilaId = 228, PostOfficeName = "Barura", PostCode = "3560"},
//                new DistrictPostOffice{ Id = 683, UpazilaId = 228, PostOfficeName = "Murdafarganj", PostCode = "3562"},
//                new DistrictPostOffice{ Id = 684, UpazilaId = 228, PostOfficeName = "Poyalgachha", PostCode = "3561"},
//                new DistrictPostOffice{ Id = 685, UpazilaId = 229, PostOfficeName = "Brahmanpara", PostCode = "3526"},
//                new DistrictPostOffice{ Id = 686, UpazilaId = 230, PostOfficeName = "Burichang", PostCode = "3520"},
//                new DistrictPostOffice{ Id = 687, UpazilaId = 230, PostOfficeName = "Maynamoti bazar", PostCode = "3521"},
//                new DistrictPostOffice{ Id = 688, UpazilaId = 231, PostOfficeName = "Chandia", PostCode = "3510"},
//                new DistrictPostOffice{ Id = 689, UpazilaId = 231, PostOfficeName = "Madhaiabazar", PostCode = "3511"},
//                new DistrictPostOffice{ Id = 690, UpazilaId = 231, PostOfficeName = "Mohichail", PostCode = "3510"},
//                new DistrictPostOffice{ Id = 691, UpazilaId = 232, PostOfficeName = "Batisa", PostCode = "3551"},
//                new DistrictPostOffice{ Id = 692, UpazilaId = 232, PostOfficeName = "Chiora", PostCode = "3552"},
//                new DistrictPostOffice{ Id = 693, UpazilaId = 232, PostOfficeName = "Chouddagram", PostCode = "3550"},
//                new DistrictPostOffice{ Id = 694, UpazilaId = 233, PostOfficeName = "Comilla Contoment", PostCode = "3501"},
//                new DistrictPostOffice{ Id = 695, UpazilaId = 233, PostOfficeName = "Comilla Sadar", PostCode = "3500"},
//                new DistrictPostOffice{ Id = 696, UpazilaId = 233, PostOfficeName = "Courtbari", PostCode = "3503"},
//                new DistrictPostOffice{ Id = 697, UpazilaId = 233, PostOfficeName = "Halimanagar", PostCode = "3502"},
//                new DistrictPostOffice{ Id = 698, UpazilaId = 233, PostOfficeName = "Suaganj", PostCode = "3504"},
//                new DistrictPostOffice{ Id = 699, UpazilaId = 234, PostOfficeName = "Dashpara", PostCode = "3518"},
//                new DistrictPostOffice{ Id = 700, UpazilaId = 234, PostOfficeName = "Daudkandi", PostCode = "3516"},
//                new DistrictPostOffice{ Id = 701, UpazilaId = 234, PostOfficeName = "Eliotganj", PostCode = "3519"},
//                new DistrictPostOffice{ Id = 702, UpazilaId = 234, PostOfficeName = "Gouripur", PostCode = "3517"},
//                new DistrictPostOffice{ Id = 703, UpazilaId = 235, PostOfficeName = "Barashalghar", PostCode = "3532"},
//                new DistrictPostOffice{ Id = 704, UpazilaId = 235, PostOfficeName = "Davidhar", PostCode = "3530"},
//                new DistrictPostOffice{ Id = 705, UpazilaId = 235, PostOfficeName = "Dhamtee", PostCode = "3533"},
//                new DistrictPostOffice{ Id = 706, UpazilaId = 235, PostOfficeName = "Gangamandal", PostCode = "3531"},
//                new DistrictPostOffice{ Id = 707, UpazilaId = 236, PostOfficeName = "Homna", PostCode = "3546"},
//                new DistrictPostOffice{ Id = 708, UpazilaId = 237, PostOfficeName = "Bipulasar", PostCode = "3572"},
//                new DistrictPostOffice{ Id = 709, UpazilaId = 237, PostOfficeName = "Laksam", PostCode = "3570"},
//                new DistrictPostOffice{ Id = 710, UpazilaId = 237, PostOfficeName = "Lakshamanpur", PostCode = "3571"},
//                new DistrictPostOffice{ Id = 711, UpazilaId = 238, PostOfficeName = "Chhariabazar", PostCode = "3582"},
//                new DistrictPostOffice{ Id = 712, UpazilaId = 238, PostOfficeName = "Dhalua", PostCode = "3581"},
//                new DistrictPostOffice{ Id = 713, UpazilaId = 238, PostOfficeName = "Gunabati", PostCode = "3583"},
//                new DistrictPostOffice{ Id = 714, UpazilaId = 238, PostOfficeName = "Langalkot", PostCode = "3580"},
//                new DistrictPostOffice{ Id = 715, UpazilaId = 239, PostOfficeName = "Bangra", PostCode = "3543"},
//                new DistrictPostOffice{ Id = 716, UpazilaId = 239, PostOfficeName = "Companyganj", PostCode = "3542"},
//                new DistrictPostOffice{ Id = 717, UpazilaId = 239, PostOfficeName = "Muradnagar", PostCode = "3540"},
//                new DistrictPostOffice{ Id = 718, UpazilaId = 239, PostOfficeName = "Pantibazar", PostCode = "3545"},
//                new DistrictPostOffice{ Id = 719, UpazilaId = 239, PostOfficeName = "Ramchandarpur", PostCode = "3541"},
//                new DistrictPostOffice{ Id = 720, UpazilaId = 239, PostOfficeName = "Sonakanda", PostCode = "3544"},
//                new DistrictPostOffice{ Id = 721, UpazilaId = 240, PostOfficeName = "Chhagalnaia", PostCode = "3910"},
//                new DistrictPostOffice{ Id = 722, UpazilaId = 240, PostOfficeName = "Daraga Hat", PostCode = "3912"},
//                new DistrictPostOffice{ Id = 723, UpazilaId = 240, PostOfficeName = "Maharajganj", PostCode = "3911"},
//                new DistrictPostOffice{ Id = 724, UpazilaId = 240, PostOfficeName = "Puabashimulia", PostCode = "3913"},
//                new DistrictPostOffice{ Id = 725, UpazilaId = 241, PostOfficeName = "Silonia", PostCode = "3922"},
//                new DistrictPostOffice{ Id = 726, UpazilaId = 241, PostOfficeName = "Dagondhuia", PostCode = "3920"},
//                new DistrictPostOffice{ Id = 727, UpazilaId = 241, PostOfficeName = "Dudmukha", PostCode = "3921"},
//                new DistrictPostOffice{ Id = 728, UpazilaId = 241, PostOfficeName = "Rajapur", PostCode = "3923"},
//                new DistrictPostOffice{ Id = 729, UpazilaId = 242, PostOfficeName = "Fazilpur", PostCode = "3901"},
//                new DistrictPostOffice{ Id = 730, UpazilaId = 242, PostOfficeName = "Feni Sadar", PostCode = "3900"},
//                new DistrictPostOffice{ Id = 731, UpazilaId = 242, PostOfficeName = "Laskarhat", PostCode = "3903"},
//                new DistrictPostOffice{ Id = 732, UpazilaId = 242, PostOfficeName = "Sharshadie", PostCode = "3902"},
//                new DistrictPostOffice{ Id = 733, UpazilaId = 243, PostOfficeName = "Fulgazi", PostCode = "3942"},
//                new DistrictPostOffice{ Id = 734, UpazilaId = 243, PostOfficeName = "Munshirhat", PostCode = "3943"},
//                new DistrictPostOffice{ Id = 735, UpazilaId = 243, PostOfficeName = "Pashurampur", PostCode = "3940"},
//                new DistrictPostOffice{ Id = 736, UpazilaId = 243, PostOfficeName = "Shuarbazar", PostCode = "3941"},
//                new DistrictPostOffice{ Id = 737, UpazilaId = 244, PostOfficeName = "Mangal Kandi", PostCode = "3937"},
//                new DistrictPostOffice{ Id = 738, UpazilaId = 244, PostOfficeName = "Ahmadpur", PostCode = "3932"},
//                new DistrictPostOffice{ Id = 739, UpazilaId = 244, PostOfficeName = "Kazirhat", PostCode = "3933"},
//                new DistrictPostOffice{ Id = 740, UpazilaId = 244, PostOfficeName = "Motiganj", PostCode = "3931"},
//                new DistrictPostOffice{ Id = 741, UpazilaId = 244, PostOfficeName = "Sonagazi", PostCode = "3930"},
//                new DistrictPostOffice{ Id = 742, UpazilaId = 245, PostOfficeName = "Diginala", PostCode = "4420"},
//                new DistrictPostOffice{ Id = 743, UpazilaId = 246, PostOfficeName = "Khagrachari Sadar", PostCode = "4400"},
//                new DistrictPostOffice{ Id = 744, UpazilaId = 247, PostOfficeName = "Laxmichhari", PostCode = "4470"},
//                new DistrictPostOffice{ Id = 745, UpazilaId = 248, PostOfficeName = "Mahalchhari", PostCode = "4430"},
//                new DistrictPostOffice{ Id = 746, UpazilaId = 249, PostOfficeName = "Manikchhari", PostCode = "4460"},
//                new DistrictPostOffice{ Id = 747, UpazilaId = 250, PostOfficeName = "Matiranga", PostCode = "4450"},
//                new DistrictPostOffice{ Id = 748, UpazilaId = 251, PostOfficeName = "Panchhari", PostCode = "4410"},
//                new DistrictPostOffice{ Id = 749, UpazilaId = 252, PostOfficeName = "Ramghar Head Office", PostCode = "4440"},
//                new DistrictPostOffice{ Id = 750, UpazilaId = 253, PostOfficeName = "Char Alexgander", PostCode = "3730"},
//                new DistrictPostOffice{ Id = 751, UpazilaId = 253, PostOfficeName = "Hajirghat", PostCode = "3731"},
//                new DistrictPostOffice{ Id = 752, UpazilaId = 253, PostOfficeName = "Ramgatirhat", PostCode = "3732"},
//                new DistrictPostOffice{ Id = 753, UpazilaId = 254, PostOfficeName = "Amani Lakshimpur", PostCode = "3709"},
//                new DistrictPostOffice{ Id = 754, UpazilaId = 254, PostOfficeName = "Bhabaniganj", PostCode = "3702"},
//                new DistrictPostOffice{ Id = 755, UpazilaId = 254, PostOfficeName = "Chandraganj", PostCode = "3708"},
//                new DistrictPostOffice{ Id = 756, UpazilaId = 254, PostOfficeName = "Choupalli", PostCode = "3707"},
//                new DistrictPostOffice{ Id = 757, UpazilaId = 254, PostOfficeName = "Dalal Bazar", PostCode = "3701"},
//                new DistrictPostOffice{ Id = 758, UpazilaId = 254, PostOfficeName = "Duttapara", PostCode = "3706"},
//                new DistrictPostOffice{ Id = 759, UpazilaId = 254, PostOfficeName = "Keramatganj", PostCode = "3704"},
//                new DistrictPostOffice{ Id = 760, UpazilaId = 254, PostOfficeName = "Lakshimpur Sadar", PostCode = "3700"},
//                new DistrictPostOffice{ Id = 761, UpazilaId = 254, PostOfficeName = "Mandari", PostCode = "3703"},
//                new DistrictPostOffice{ Id = 762, UpazilaId = 254, PostOfficeName = "Rupchara", PostCode = "3705"},
//                new DistrictPostOffice{ Id = 763, UpazilaId = 255, PostOfficeName = "Alipur", PostCode = "3721"},
//                new DistrictPostOffice{ Id = 764, UpazilaId = 255, PostOfficeName = "Dolta", PostCode = "3725"},
//                new DistrictPostOffice{ Id = 765, UpazilaId = 255, PostOfficeName = "Kanchanpur", PostCode = "3723"},
//                new DistrictPostOffice{ Id = 766, UpazilaId = 255, PostOfficeName = "Naagmud", PostCode = "3724"},
//                new DistrictPostOffice{ Id = 767, UpazilaId = 255, PostOfficeName = "Panpara", PostCode = "3722"},
//                new DistrictPostOffice{ Id = 768, UpazilaId = 255, PostOfficeName = "Ramganj", PostCode = "3720"},
//                new DistrictPostOffice{ Id = 769, UpazilaId = 256, PostOfficeName = "Bhuiyanbari", PostCode = "3714"},
//                new DistrictPostOffice{ Id = 770, UpazilaId = 256, PostOfficeName = "Haydarganj", PostCode = "3713"},
//                new DistrictPostOffice{ Id = 771, UpazilaId = 256, PostOfficeName = "Khaser Hat", PostCode = "3713"},
//                new DistrictPostOffice{ Id = 772, UpazilaId = 256, PostOfficeName = "Nagerdighirpar", PostCode = "3712"},
//                new DistrictPostOffice{ Id = 773, UpazilaId = 256, PostOfficeName = "Rakhallia", PostCode = "3711"},
//                new DistrictPostOffice{ Id = 774, UpazilaId = 256, PostOfficeName = "Raypur", PostCode = "3710"},
//                new DistrictPostOffice{ Id = 775, UpazilaId = 257, PostOfficeName = "Basur Hat", PostCode = "3850"},
//                new DistrictPostOffice{ Id = 776, UpazilaId = 257, PostOfficeName = "Charhajari", PostCode = "3851"},
//                new DistrictPostOffice{ Id = 777, UpazilaId = 258, PostOfficeName = "Alaiarpur", PostCode = "3831"},
//                new DistrictPostOffice{ Id = 778, UpazilaId = 258, PostOfficeName = "Amisha Para", PostCode = "3847"},
//                new DistrictPostOffice{ Id = 779, UpazilaId = 258, PostOfficeName = "Banglabazar", PostCode = "3822"},
//                new DistrictPostOffice{ Id = 780, UpazilaId = 258, PostOfficeName = "Bazra", PostCode = "3824"},
//                new DistrictPostOffice{ Id = 781, UpazilaId = 258, PostOfficeName = "Begumganj", PostCode = "3820"},
//                new DistrictPostOffice{ Id = 782, UpazilaId = 258, PostOfficeName = "Bhabani Jibanpur", PostCode = "3837"},
//                new DistrictPostOffice{ Id = 783, UpazilaId = 258, PostOfficeName = "Choumohani", PostCode = "3821"},
//                new DistrictPostOffice{ Id = 784, UpazilaId = 258, PostOfficeName = "Dauti", PostCode = "3843"},
//                new DistrictPostOffice{ Id = 785, UpazilaId = 258, PostOfficeName = "Durgapur", PostCode = "3848"},
//                new DistrictPostOffice{ Id = 786, UpazilaId = 258, PostOfficeName = "Gopalpur", PostCode = "3828"},
//                new DistrictPostOffice{ Id = 787, UpazilaId = 258, PostOfficeName = "Jamidar Hat", PostCode = "3825"},
//                new DistrictPostOffice{ Id = 788, UpazilaId = 258, PostOfficeName = "Joyag", PostCode = "3844"},
//                new DistrictPostOffice{ Id = 789, UpazilaId = 258, PostOfficeName = "Joynarayanpur", PostCode = "3829"},
//                new DistrictPostOffice{ Id = 790, UpazilaId = 258, PostOfficeName = "Khalafat Bazar", PostCode = "3833"},
//                new DistrictPostOffice{ Id = 791, UpazilaId = 258, PostOfficeName = "Khalishpur", PostCode = "3842"},
//                new DistrictPostOffice{ Id = 792, UpazilaId = 258, PostOfficeName = "Maheshganj", PostCode = "3838"},
//                new DistrictPostOffice{ Id = 793, UpazilaId = 258, PostOfficeName = "Mir Owarishpur", PostCode = "3823"},
//                new DistrictPostOffice{ Id = 794, UpazilaId = 258, PostOfficeName = "Nadona", PostCode = "3839"},
//                new DistrictPostOffice{ Id = 795, UpazilaId = 258, PostOfficeName = "Nandiapara", PostCode = "3841"},
//                new DistrictPostOffice{ Id = 796, UpazilaId = 258, PostOfficeName = "Oachhekpur", PostCode = "3835"},
//                new DistrictPostOffice{ Id = 797, UpazilaId = 258, PostOfficeName = "Rajganj", PostCode = "3834"},
//                new DistrictPostOffice{ Id = 798, UpazilaId = 258, PostOfficeName = "Sonaimuri", PostCode = "3827"},
//                new DistrictPostOffice{ Id = 799, UpazilaId = 258, PostOfficeName = "Tangirpar", PostCode = "3832"},
//                new DistrictPostOffice{ Id = 800, UpazilaId = 258, PostOfficeName = "Thanar Hat", PostCode = "3845"},
//                new DistrictPostOffice{ Id = 801, UpazilaId = 259, PostOfficeName = "Bansa Bazar", PostCode = "3879"},
//                new DistrictPostOffice{ Id = 802, UpazilaId = 259, PostOfficeName = "Bodalcourt", PostCode = "3873"},
//                new DistrictPostOffice{ Id = 803, UpazilaId = 259, PostOfficeName = "Chatkhil", PostCode = "3870"},
//                new DistrictPostOffice{ Id = 804, UpazilaId = 259, PostOfficeName = "Dosh Gharia", PostCode = "3878"},
//                new DistrictPostOffice{ Id = 805, UpazilaId = 259, PostOfficeName = "Karihati", PostCode = "3877"},
//                new DistrictPostOffice{ Id = 806, UpazilaId = 259, PostOfficeName = "Khilpara", PostCode = "3872"},
//                new DistrictPostOffice{ Id = 807, UpazilaId = 259, PostOfficeName = "Palla", PostCode = "3871"},
//                new DistrictPostOffice{ Id = 808, UpazilaId = 259, PostOfficeName = "Rezzakpur", PostCode = "3874"},
//                new DistrictPostOffice{ Id = 809, UpazilaId = 259, PostOfficeName = "Sahapur", PostCode = "3881"},
//                new DistrictPostOffice{ Id = 810, UpazilaId = 259, PostOfficeName = "Sampara", PostCode = "3882"},
//                new DistrictPostOffice{ Id = 811, UpazilaId = 259, PostOfficeName = "Shingbahura", PostCode = "3883"},
//                new DistrictPostOffice{ Id = 812, UpazilaId = 259, PostOfficeName = "Solla", PostCode = "3875"},
//                new DistrictPostOffice{ Id = 813, UpazilaId = 260, PostOfficeName = "Afazia", PostCode = "3891"},
//                new DistrictPostOffice{ Id = 814, UpazilaId = 260, PostOfficeName = "Hatiya", PostCode = "3890"},
//                new DistrictPostOffice{ Id = 815, UpazilaId = 260, PostOfficeName = "Tamoraddi", PostCode = "3892"},
//                new DistrictPostOffice{ Id = 816, UpazilaId = 261, PostOfficeName = "Chaprashir Hat", PostCode = "3811"},
//                new DistrictPostOffice{ Id = 817, UpazilaId = 261, PostOfficeName = "Char Jabbar", PostCode = "3812"},
//                new DistrictPostOffice{ Id = 818, UpazilaId = 261, PostOfficeName = "Charam Tua", PostCode = "3809"},
//                new DistrictPostOffice{ Id = 819, UpazilaId = 261, PostOfficeName = "Din Monir Hat", PostCode = "3803"},
//                new DistrictPostOffice{ Id = 820, UpazilaId = 261, PostOfficeName = "Kabirhat", PostCode = "3807"},
//                new DistrictPostOffice{ Id = 821, UpazilaId = 261, PostOfficeName = "Khalifar Hat", PostCode = "3808"},
//                new DistrictPostOffice{ Id = 822, UpazilaId = 261, PostOfficeName = "Mriddarhat", PostCode = "3806"},
//                new DistrictPostOffice{ Id = 823, UpazilaId = 261, PostOfficeName = "Noakhali College", PostCode = "3801"},
//                new DistrictPostOffice{ Id = 824, UpazilaId = 261, PostOfficeName = "Noakhali Sadar", PostCode = "3800"},
//                new DistrictPostOffice{ Id = 825, UpazilaId = 261, PostOfficeName = "Pak Kishoreganj", PostCode = "3804"},
//                new DistrictPostOffice{ Id = 826, UpazilaId = 261, PostOfficeName = "Sonapur", PostCode = "3802"},
//                new DistrictPostOffice{ Id = 827, UpazilaId = 262, PostOfficeName = "Beezbag", PostCode = "3862"},
//                new DistrictPostOffice{ Id = 828, UpazilaId = 262, PostOfficeName = "Chatarpaia", PostCode = "3864"},
//                new DistrictPostOffice{ Id = 829, UpazilaId = 262, PostOfficeName = "Kallyandi", PostCode = "3861"},
//                new DistrictPostOffice{ Id = 830, UpazilaId = 262, PostOfficeName = "Kankirhat", PostCode = "3863"},
//                new DistrictPostOffice{ Id = 831, UpazilaId = 262, PostOfficeName = "Senbag", PostCode = "3860"},
//                new DistrictPostOffice{ Id = 832, UpazilaId = 262, PostOfficeName = "T.P. Lamua", PostCode = "3865"},
//                new DistrictPostOffice{ Id = 833, UpazilaId = 263, PostOfficeName = "Barakal", PostCode = "4570"},
//                new DistrictPostOffice{ Id = 834, UpazilaId = 264, PostOfficeName = "Bilaichhari", PostCode = "4550"},
//                new DistrictPostOffice{ Id = 835, UpazilaId = 265, PostOfficeName = "Jarachhari", PostCode = "4560"},
//                new DistrictPostOffice{ Id = 836, UpazilaId = 266, PostOfficeName = "Betbunia", PostCode = "4511"},
//                new DistrictPostOffice{ Id = 837, UpazilaId = 266, PostOfficeName = "Kalampati", PostCode = "4510"},
//                new DistrictPostOffice{ Id = 838, UpazilaId = 267, PostOfficeName = "Chandraghona", PostCode = "4531"},
//                new DistrictPostOffice{ Id = 839, UpazilaId = 267, PostOfficeName = "Kaptai", PostCode = "4530"},
//                new DistrictPostOffice{ Id = 840, UpazilaId = 267, PostOfficeName = "Kaptai Nuton Bazar", PostCode = "4533"},
//                new DistrictPostOffice{ Id = 841, UpazilaId = 267, PostOfficeName = "Kaptai Project", PostCode = "4532"},
//                new DistrictPostOffice{ Id = 842, UpazilaId = 268, PostOfficeName = "Longachh", PostCode = "4580"},
//                new DistrictPostOffice{ Id = 843, UpazilaId = 269, PostOfficeName = "Marishya", PostCode = "4590"},
//                new DistrictPostOffice{ Id = 844, UpazilaId = 270, PostOfficeName = "Nanichhar", PostCode = "4520"},
//                new DistrictPostOffice{ Id = 845, UpazilaId = 271, PostOfficeName = "Rajsthali", PostCode = "4540"},
//                new DistrictPostOffice{ Id = 846, UpazilaId = 272, PostOfficeName = "Rangamati Sadar", PostCode = "4500"},
//                new DistrictPostOffice{ Id = 847, UpazilaId = 273, PostOfficeName = "Bangla Hili", PostCode = "5270"},
//                new DistrictPostOffice{ Id = 848, UpazilaId = 274, PostOfficeName = "Biral", PostCode = "5210"},
//                new DistrictPostOffice{ Id = 849, UpazilaId = 275, PostOfficeName = "Birganj", PostCode = "5220"},
//                new DistrictPostOffice{ Id = 850, UpazilaId = 276, PostOfficeName = "Chirirbandar", PostCode = "5240"},
//                new DistrictPostOffice{ Id = 851, UpazilaId = 276, PostOfficeName = "Ranirbandar", PostCode = "5241"},
//                new DistrictPostOffice{ Id = 852, UpazilaId = 277, PostOfficeName = "Dinajpur Rajbari", PostCode = "5201"},
//                new DistrictPostOffice{ Id = 853, UpazilaId = 277, PostOfficeName = "Dinajpur Sadar", PostCode = "5200"},
//                new DistrictPostOffice{ Id = 854, UpazilaId = 278, PostOfficeName = "Ghoraghat", PostCode = "5291"},
//                new DistrictPostOffice{ Id = 855, UpazilaId = 278, PostOfficeName = "Osmanpur", PostCode = "5290"},
//                new DistrictPostOffice{ Id = 856, UpazilaId = 279, PostOfficeName = "Khansama", PostCode = "5230"},
//                new DistrictPostOffice{ Id = 857, UpazilaId = 279, PostOfficeName = "Pakarhat", PostCode = "5231"},
//                new DistrictPostOffice{ Id = 858, UpazilaId = 280, PostOfficeName = "Maharajganj", PostCode = "5226"},
//                new DistrictPostOffice{ Id = 859, UpazilaId = 281, PostOfficeName = "Birampur", PostCode = "5266"},
//                new DistrictPostOffice{ Id = 860, UpazilaId = 15, PostOfficeName = "Daudpur", PostCode = "5281"},
//                new DistrictPostOffice{ Id = 861, UpazilaId = 15, PostOfficeName = "Gopalpur", PostCode = "5282"},
//                new DistrictPostOffice{ Id = 862, UpazilaId = 15, PostOfficeName = "Nawabganj", PostCode = "5280"},
//                new DistrictPostOffice{ Id = 863, UpazilaId = 283, PostOfficeName = "Parbatipur", PostCode = "5250"},
//                new DistrictPostOffice{ Id = 864, UpazilaId = 284, PostOfficeName = "Phulbari", PostCode = "5260"},
//                new DistrictPostOffice{ Id = 865, UpazilaId = 285, PostOfficeName = "Setabganj", PostCode = "5216"},
//                new DistrictPostOffice{ Id = 866, UpazilaId = 286, PostOfficeName = "Bonarpara", PostCode = "5750"},
//                new DistrictPostOffice{ Id = 867, UpazilaId = 286, PostOfficeName = "saghata", PostCode = "5751"},
//                new DistrictPostOffice{ Id = 868, UpazilaId = 287, PostOfficeName = "Gaibandha Sadar", PostCode = "5700"},
//                new DistrictPostOffice{ Id = 869, UpazilaId = 288, PostOfficeName = "Gobindhaganj", PostCode = "5740"},
//                new DistrictPostOffice{ Id = 870, UpazilaId = 288, PostOfficeName = "Mahimaganj", PostCode = "5741"},
//                new DistrictPostOffice{ Id = 871, UpazilaId = 289, PostOfficeName = "Palashbari", PostCode = "5730"},
//                new DistrictPostOffice{ Id = 872, UpazilaId = 290, PostOfficeName = "Bharatkhali", PostCode = "5761"},
//                new DistrictPostOffice{ Id = 873, UpazilaId = 290, PostOfficeName = "Phulchhari", PostCode = "5760"},
//                new DistrictPostOffice{ Id = 874, UpazilaId = 291, PostOfficeName = "Naldanga", PostCode = "5711"},
//                new DistrictPostOffice{ Id = 875, UpazilaId = 291, PostOfficeName = "Saadullapur", PostCode = "5710"},
//                new DistrictPostOffice{ Id = 876, UpazilaId = 292, PostOfficeName = "Bamandanga", PostCode = "5721"},
//                new DistrictPostOffice{ Id = 877, UpazilaId = 292, PostOfficeName = "Sundarganj", PostCode = "5720"},
//                new DistrictPostOffice{ Id = 878, UpazilaId = 293, PostOfficeName = "Bhurungamari", PostCode = "5670"},
//                new DistrictPostOffice{ Id = 879, UpazilaId = 294, PostOfficeName = "Chilmari", PostCode = "5630"},
//                new DistrictPostOffice{ Id = 880, UpazilaId = 294, PostOfficeName = "Jorgachh", PostCode = "5631"},
//                new DistrictPostOffice{ Id = 881, UpazilaId = 295, PostOfficeName = "Kurigram Sadar", PostCode = "5600"},
//                new DistrictPostOffice{ Id = 882, UpazilaId = 295, PostOfficeName = "Pandul", PostCode = "5601"},
//                new DistrictPostOffice{ Id = 883, UpazilaId = 295, PostOfficeName = "Phulbari", PostCode = "5680"},
//                new DistrictPostOffice{ Id = 884, UpazilaId = 296, PostOfficeName = "Nageshwar", PostCode = "5660"},
//                new DistrictPostOffice{ Id = 885, UpazilaId = 297, PostOfficeName = "Nazimkhan", PostCode = "5611"},
//                new DistrictPostOffice{ Id = 886, UpazilaId = 297, PostOfficeName = "Rajarhat", PostCode = "5610"},
//                new DistrictPostOffice{ Id = 887, UpazilaId = 298, PostOfficeName = "Rajibpur", PostCode = "5650"},
//                new DistrictPostOffice{ Id = 888, UpazilaId = 299, PostOfficeName = "Roumari", PostCode = "5640"},
//                new DistrictPostOffice{ Id = 889, UpazilaId = 300, PostOfficeName = "Bozra hat", PostCode = "5621"},
//                new DistrictPostOffice{ Id = 890, UpazilaId = 300, PostOfficeName = "Ulipur", PostCode = "5620"},
//                new DistrictPostOffice{ Id = 891, UpazilaId = 301, PostOfficeName = "Aditmari", PostCode = "5510"},
//                new DistrictPostOffice{ Id = 892, UpazilaId = 302, PostOfficeName = "Hatibandha", PostCode = "5530"},
//                new DistrictPostOffice{ Id = 893, UpazilaId = 303, PostOfficeName = "Kulaghat SO", PostCode = "5502"},
//                new DistrictPostOffice{ Id = 894, UpazilaId = 303, PostOfficeName = "Lalmonirhat Sadar", PostCode = "5500"},
//                new DistrictPostOffice{ Id = 895, UpazilaId = 303, PostOfficeName = "Moghalhat", PostCode = "5501"},
//                new DistrictPostOffice{ Id = 896, UpazilaId = 304, PostOfficeName = "Baura", PostCode = "5541"},
//                new DistrictPostOffice{ Id = 897, UpazilaId = 304, PostOfficeName = "Burimari", PostCode = "5542"},
//                new DistrictPostOffice{ Id = 898, UpazilaId = 304, PostOfficeName = "Patgram", PostCode = "5540"},
//                new DistrictPostOffice{ Id = 899, UpazilaId = 305, PostOfficeName = "Tushbhandar", PostCode = "5520"},
//                new DistrictPostOffice{ Id = 900, UpazilaId = 306, PostOfficeName = "Dimla", PostCode = "5350"},
//                new DistrictPostOffice{ Id = 901, UpazilaId = 306, PostOfficeName = "Ghaga Kharibari", PostCode = "5351"},
//                new DistrictPostOffice{ Id = 902, UpazilaId = 307, PostOfficeName = "Chilahati", PostCode = "5341"},
//                new DistrictPostOffice{ Id = 903, UpazilaId = 307, PostOfficeName = "Domar", PostCode = "5340"},
//                new DistrictPostOffice{ Id = 904, UpazilaId = 308, PostOfficeName = "Jaldhaka", PostCode = "5330"},
//                new DistrictPostOffice{ Id = 905, UpazilaId = 309, PostOfficeName = "Kishoriganj", PostCode = "5320"},
//                new DistrictPostOffice{ Id = 906, UpazilaId = 310, PostOfficeName = "Nilphamari Sadar", PostCode = "5300"},
//                new DistrictPostOffice{ Id = 907, UpazilaId = 310, PostOfficeName = "Nilphamari Sugar Mil", PostCode = "5301"},
//                new DistrictPostOffice{ Id = 908, UpazilaId = 311, PostOfficeName = "Saidpur", PostCode = "5310"},
//                new DistrictPostOffice{ Id = 909, UpazilaId = 311, PostOfficeName = "Saidpur Upashahar", PostCode = "5311"},
//                new DistrictPostOffice{ Id = 910, UpazilaId = 312, PostOfficeName = "Boda", PostCode = "5010"},
//                new DistrictPostOffice{ Id = 911, UpazilaId = 313, PostOfficeName = "Chotto Dab", PostCode = "4050"},
//                new DistrictPostOffice{ Id = 912, UpazilaId = 313, PostOfficeName = "Mirjapur", PostCode = "5041"},
//                new DistrictPostOffice{ Id = 913, UpazilaId = 314, PostOfficeName = "Dabiganj", PostCode = "5020"},
//                new DistrictPostOffice{ Id = 914, UpazilaId = 315, PostOfficeName = "Panchagar Sadar", PostCode = "5000"},
//                new DistrictPostOffice{ Id = 915, UpazilaId = 316, PostOfficeName = "Tetulia", PostCode = "5030"},
//                new DistrictPostOffice{ Id = 916, UpazilaId = 317, PostOfficeName = "Shyampur", PostCode = "5431"},
//                new DistrictPostOffice{ Id = 917, UpazilaId = 317, PostOfficeName = "Badarganj", PostCode = "5430"},
//                new DistrictPostOffice{ Id = 918, UpazilaId = 318, PostOfficeName = "Gangachara", PostCode = "5410"},
//                new DistrictPostOffice{ Id = 919, UpazilaId = 319, PostOfficeName = "Haragachh", PostCode = "5441"},
//                new DistrictPostOffice{ Id = 920, UpazilaId = 319, PostOfficeName = "Kaunia", PostCode = "5440"},
//                new DistrictPostOffice{ Id = 921, UpazilaId = 320, PostOfficeName = "Mithapukur", PostCode = "5460"},
//                new DistrictPostOffice{ Id = 922, UpazilaId = 321, PostOfficeName = "Pirgachha", PostCode = "5450"},
//                new DistrictPostOffice{ Id = 923, UpazilaId = 322, PostOfficeName = "Pirganj", PostCode = "5470"},
//                new DistrictPostOffice{ Id = 924, UpazilaId = 323, PostOfficeName = "Gujjipara", PostCode = "5470"},
//                new DistrictPostOffice{ Id = 925, UpazilaId = 324, PostOfficeName = "Alamnagar", PostCode = "5402"},
//                new DistrictPostOffice{ Id = 926, UpazilaId = 324, PostOfficeName = "Mahiganj", PostCode = "5403"},
//                new DistrictPostOffice{ Id = 927, UpazilaId = 324, PostOfficeName = "Rangpur Cadet Colleg", PostCode = "5404"},
//                new DistrictPostOffice{ Id = 928, UpazilaId = 324, PostOfficeName = "Rangpur Carmiecal Col", PostCode = "5405"},
//                new DistrictPostOffice{ Id = 929, UpazilaId = 324, PostOfficeName = "Rangpur Sadar", PostCode = "5400"},
//                new DistrictPostOffice{ Id = 930, UpazilaId = 324, PostOfficeName = "Rangpur Upa-Shahar", PostCode = "5401"},
//                new DistrictPostOffice{ Id = 931, UpazilaId = 325, PostOfficeName = "Taraganj", PostCode = "5420"},
//                new DistrictPostOffice{ Id = 932, UpazilaId = 326, PostOfficeName = "Baliadangi", PostCode = "5140"},
//                new DistrictPostOffice{ Id = 933, UpazilaId = 326, PostOfficeName = "Lahiri", PostCode = "5141"},
//                new DistrictPostOffice{ Id = 934, UpazilaId = 327, PostOfficeName = "Jibanpur", PostCode = "5130"},
//                new DistrictPostOffice{ Id = 935, UpazilaId = 322, PostOfficeName = "Pirganj", PostCode = "5110"},
//                new DistrictPostOffice{ Id = 936, UpazilaId = 329, PostOfficeName = "Nekmarad", PostCode = "5121"},
//                new DistrictPostOffice{ Id = 937, UpazilaId = 329, PostOfficeName = "Rani Sankail", PostCode = "5120"},
//                new DistrictPostOffice{ Id = 938, UpazilaId = 330, PostOfficeName = "Ruhia", PostCode = "5103"},
//                new DistrictPostOffice{ Id = 939, UpazilaId = 330, PostOfficeName = "Shibganj", PostCode = "5102"},
//                new DistrictPostOffice{ Id = 940, UpazilaId = 330, PostOfficeName = "Thakurgaon Road", PostCode = "5101"},
//                new DistrictPostOffice{ Id = 941, UpazilaId = 330, PostOfficeName = "Thakurgaon Sadar", PostCode = "5100"},
//                new DistrictPostOffice{ Id = 942, UpazilaId = 331, PostOfficeName = "Adamdighi", PostCode = "5890"},
//                new DistrictPostOffice{ Id = 943, UpazilaId = 331, PostOfficeName = "Nasharatpur", PostCode = "5892"},
//                new DistrictPostOffice{ Id = 944, UpazilaId = 331, PostOfficeName = "Santahar", PostCode = "5891"},
//                new DistrictPostOffice{ Id = 945, UpazilaId = 332, PostOfficeName = "Bogura Canttonment", PostCode = "5801"},
//                new DistrictPostOffice{ Id = 946, UpazilaId = 332, PostOfficeName = "Bogura Sadar", PostCode = "5800"},
//                new DistrictPostOffice{ Id = 947, UpazilaId = 333, PostOfficeName = "Dhunat", PostCode = "5850"},
//                new DistrictPostOffice{ Id = 948, UpazilaId = 333, PostOfficeName = "Gosaibari", PostCode = "5851"},
//                new DistrictPostOffice{ Id = 949, UpazilaId = 334, PostOfficeName = "Talora", PostCode = "5881"},
//                new DistrictPostOffice{ Id = 950, UpazilaId = 335, PostOfficeName = "Dupchanchia", PostCode = "5880"},
//                new DistrictPostOffice{ Id = 951, UpazilaId = 336, PostOfficeName = "-", PostCode = "5820"},
//                new DistrictPostOffice{ Id = 952, UpazilaId = 336, PostOfficeName = "Sukhanpukur", PostCode = "5821"},
//                new DistrictPostOffice{ Id = 953, UpazilaId = 337, PostOfficeName = "Kahalu", PostCode = "5870"},
//                new DistrictPostOffice{ Id = 954, UpazilaId = 338, PostOfficeName = "Nandigram", PostCode = "5860"},
//                new DistrictPostOffice{ Id = 955, UpazilaId = 339, PostOfficeName = "Chandan Baisha", PostCode = "5831"},
//                new DistrictPostOffice{ Id = 956, UpazilaId = 339, PostOfficeName = "Sariakandi", PostCode = "5830"},
//                new DistrictPostOffice{ Id = 957, UpazilaId = 340, PostOfficeName = "Chandaikona", PostCode = "5841"},
//                new DistrictPostOffice{ Id = 958, UpazilaId = 340, PostOfficeName = "Palli Unnyan Accadem", PostCode = "5842"},
//                new DistrictPostOffice{ Id = 959, UpazilaId = 340, PostOfficeName = "Sherpur", PostCode = "5840"},
//                new DistrictPostOffice{ Id = 960, UpazilaId = 341, PostOfficeName = "Shibganj", PostCode = "5810"},
//                new DistrictPostOffice{ Id = 961, UpazilaId = 342, PostOfficeName = "Sonatola", PostCode = "5826"},
//                new DistrictPostOffice{ Id = 962, UpazilaId = 343, PostOfficeName = "Bholahat", PostCode = "6330"},
//                new DistrictPostOffice{ Id = 963, UpazilaId = 344, PostOfficeName = "Amnura", PostCode = "6303"},
//                new DistrictPostOffice{ Id = 964, UpazilaId = 344, PostOfficeName = "Chapai Nawabganj Sadar", PostCode = "6300"},
//                new DistrictPostOffice{ Id = 965, UpazilaId = 344, PostOfficeName = "Rajarampur", PostCode = "6301"},
//                new DistrictPostOffice{ Id = 966, UpazilaId = 344, PostOfficeName = "Ramchandrapur", PostCode = "6302"},
//                new DistrictPostOffice{ Id = 967, UpazilaId = 345, PostOfficeName = "Mandumala", PostCode = "6311"},
//                new DistrictPostOffice{ Id = 968, UpazilaId = 345, PostOfficeName = "Nachol", PostCode = "6310"},
//                new DistrictPostOffice{ Id = 969, UpazilaId = 346, PostOfficeName = "Gomashtapur", PostCode = "6321"},
//                new DistrictPostOffice{ Id = 970, UpazilaId = 346, PostOfficeName = "Rohanpur", PostCode = "6320"},
//                new DistrictPostOffice{ Id = 971, UpazilaId = 347, PostOfficeName = "Kansart", PostCode = "6341"},
//                new DistrictPostOffice{ Id = 972, UpazilaId = 347, PostOfficeName = "Manaksha", PostCode = "6342"},
//                new DistrictPostOffice{ Id = 973, UpazilaId = 347, PostOfficeName = "Shibganj U.P.O", PostCode = "6340"},
//                new DistrictPostOffice{ Id = 974, UpazilaId = 348, PostOfficeName = "Akklepur", PostCode = "5940"},
//                new DistrictPostOffice{ Id = 975, UpazilaId = 348, PostOfficeName = "jamalganj", PostCode = "5941"},
//                new DistrictPostOffice{ Id = 976, UpazilaId = 348, PostOfficeName = "Tilakpur", PostCode = "5942"},
//                new DistrictPostOffice{ Id = 977, UpazilaId = 349, PostOfficeName = "Joypurhat Sadar", PostCode = "5900"},
//                new DistrictPostOffice{ Id = 978, UpazilaId = 350, PostOfficeName = "kalai", PostCode = "5930"},
//                new DistrictPostOffice{ Id = 979, UpazilaId = 351, PostOfficeName = "Khetlal", PostCode = "5920"},
//                new DistrictPostOffice{ Id = 980, UpazilaId = 352, PostOfficeName = "Panchbibi", PostCode = "5910"},
//                new DistrictPostOffice{ Id = 981, UpazilaId = 353, PostOfficeName = "Ahsanganj", PostCode = "6596"},
//                new DistrictPostOffice{ Id = 982, UpazilaId = 353, PostOfficeName = "Bandai", PostCode = "6597"},
//                new DistrictPostOffice{ Id = 983, UpazilaId = 354, PostOfficeName = "Badalgachhi", PostCode = "6570"},
//                new DistrictPostOffice{ Id = 984, UpazilaId = 355, PostOfficeName = "Dhamuirhat", PostCode = "6580"},
//                new DistrictPostOffice{ Id = 985, UpazilaId = 356, PostOfficeName = "Mahadebpur", PostCode = "6530"},
//                new DistrictPostOffice{ Id = 986, UpazilaId = 357, PostOfficeName = "Naogaon Sadar", PostCode = "6500"},
//                new DistrictPostOffice{ Id = 987, UpazilaId = 358, PostOfficeName = "Niamatpur", PostCode = "6520"},
//                new DistrictPostOffice{ Id = 988, UpazilaId = 359, PostOfficeName = "Nitpur", PostCode = "6550"},
//                new DistrictPostOffice{ Id = 989, UpazilaId = 359, PostOfficeName = "Panguria", PostCode = "6552"},
//                new DistrictPostOffice{ Id = 990, UpazilaId = 359, PostOfficeName = "Porsa", PostCode = "6551"},
//                new DistrictPostOffice{ Id = 991, UpazilaId = 360, PostOfficeName = "Patnitala", PostCode = "6540"},
//                new DistrictPostOffice{ Id = 992, UpazilaId = 361, PostOfficeName = "Balihar", PostCode = "6512"},
//                new DistrictPostOffice{ Id = 993, UpazilaId = 361, PostOfficeName = "Manda", PostCode = "6511"},
//                new DistrictPostOffice{ Id = 994, UpazilaId = 361, PostOfficeName = "Prasadpur", PostCode = "6510"},
//                new DistrictPostOffice{ Id = 995, UpazilaId = 362, PostOfficeName = "Kashimpur", PostCode = "6591"},
//                new DistrictPostOffice{ Id = 996, UpazilaId = 362, PostOfficeName = "Raninagar", PostCode = "6590"},
//                new DistrictPostOffice{ Id = 997, UpazilaId = 363, PostOfficeName = "Moduhil", PostCode = "6561"},
//                new DistrictPostOffice{ Id = 998, UpazilaId = 363, PostOfficeName = "Sapahar", PostCode = "6560"},
//                new DistrictPostOffice{ Id = 999, UpazilaId = 364, PostOfficeName = "Abdulpur", PostCode = "6422"},
//                new DistrictPostOffice{ Id = 1000, UpazilaId = 364, PostOfficeName = "Gopalpur U.P.O", PostCode = "6420"},
//                new DistrictPostOffice{ Id = 1001, UpazilaId = 364, PostOfficeName = "Lalpur S.O", PostCode = "6421"},
//                new DistrictPostOffice{ Id = 1002, UpazilaId = 365, PostOfficeName = "Baraigram", PostCode = "6432"},
//                new DistrictPostOffice{ Id = 1003, UpazilaId = 365, PostOfficeName = "Dayarampur", PostCode = "6431"},
//                new DistrictPostOffice{ Id = 1004, UpazilaId = 365, PostOfficeName = "Harua", PostCode = "6430"},
//                new DistrictPostOffice{ Id = 1005, UpazilaId = 366, PostOfficeName = "Hatgurudaspur", PostCode = "6440"},
//                new DistrictPostOffice{ Id = 1006, UpazilaId = 367, PostOfficeName = "Laxman", PostCode = "6410"},
//                new DistrictPostOffice{ Id = 1007, UpazilaId = 368, PostOfficeName = "Baiddyabal Gharia", PostCode = "6402"},
//                new DistrictPostOffice{ Id = 1008, UpazilaId = 368, PostOfficeName = "Digapatia", PostCode = "6401"},
//                new DistrictPostOffice{ Id = 1009, UpazilaId = 368, PostOfficeName = "Madhnagar", PostCode = "6403"},
//                new DistrictPostOffice{ Id = 1010, UpazilaId = 368, PostOfficeName = "Natore Sadar", PostCode = "6400"},
//                new DistrictPostOffice{ Id = 1011, UpazilaId = 369, PostOfficeName = "Singra", PostCode = "6450"},
//                new DistrictPostOffice{ Id = 1012, UpazilaId = 370, PostOfficeName = "Atghoria", PostCode = "6610"},
//                new DistrictPostOffice{ Id = 1013, UpazilaId = 371, PostOfficeName = "Banwarinagar", PostCode = "6650"},
//                new DistrictPostOffice{ Id = 1014, UpazilaId = 372, PostOfficeName = "Bera", PostCode = "6680"},
//                new DistrictPostOffice{ Id = 1015, UpazilaId = 372, PostOfficeName = "Kashinathpur", PostCode = "6682"},
//                new DistrictPostOffice{ Id = 1016, UpazilaId = 372, PostOfficeName = "Nakalia", PostCode = "6681"},
//                new DistrictPostOffice{ Id = 1017, UpazilaId = 372, PostOfficeName = "Puran Bharenga", PostCode = "6683"},
//                new DistrictPostOffice{ Id = 1018, UpazilaId = 373, PostOfficeName = "Bhangura", PostCode = "6640"},
//                new DistrictPostOffice{ Id = 1019, UpazilaId = 374, PostOfficeName = "Chatmohar", PostCode = "6630"},
//                new DistrictPostOffice{ Id = 1020, UpazilaId = 375, PostOfficeName = "Dhapari", PostCode = "6621"},
//                new DistrictPostOffice{ Id = 1021, UpazilaId = 375, PostOfficeName = "Ishwardi", PostCode = "6620"},
//                new DistrictPostOffice{ Id = 1022, UpazilaId = 375, PostOfficeName = "Pakshi", PostCode = "6622"},
//                new DistrictPostOffice{ Id = 1023, UpazilaId = 375, PostOfficeName = "Rajapur", PostCode = "6623"},
//                new DistrictPostOffice{ Id = 1024, UpazilaId = 376, PostOfficeName = "Hamayetpur", PostCode = "6602"},
//                new DistrictPostOffice{ Id = 1025, UpazilaId = 376, PostOfficeName = "Kaliko Cotton Mills", PostCode = "6601"},
//                new DistrictPostOffice{ Id = 1026, UpazilaId = 376, PostOfficeName = "Pabna Sadar", PostCode = "6600"},
//                new DistrictPostOffice{ Id = 1027, UpazilaId = 377, PostOfficeName = "Sathia", PostCode = "6670"},
//                new DistrictPostOffice{ Id = 1028, UpazilaId = 378, PostOfficeName = "Sagarkandi", PostCode = "6661"},
//                new DistrictPostOffice{ Id = 1029, UpazilaId = 378, PostOfficeName = "Sujanagar", PostCode = "6660"},
//                new DistrictPostOffice{ Id = 1030, UpazilaId = 379, PostOfficeName = "Arani", PostCode = "6281"},
//                new DistrictPostOffice{ Id = 1031, UpazilaId = 379, PostOfficeName = "Bagha", PostCode = "6280"},
//                new DistrictPostOffice{ Id = 1032, UpazilaId = 380, PostOfficeName = "Bhabaniganj", PostCode = "6250"},
//                new DistrictPostOffice{ Id = 1033, UpazilaId = 380, PostOfficeName = "Taharpur", PostCode = "6251"},
//                new DistrictPostOffice{ Id = 1034, UpazilaId = 381, PostOfficeName = "Charghat", PostCode = "6270"},
//                new DistrictPostOffice{ Id = 1035, UpazilaId = 381, PostOfficeName = "Sarda", PostCode = "6271"},
//                new DistrictPostOffice{ Id = 1036, UpazilaId = 382, PostOfficeName = "Durgapur", PostCode = "6240"},
//                new DistrictPostOffice{ Id = 1037, UpazilaId = 383, PostOfficeName = "Godagari", PostCode = "6290"},
//                new DistrictPostOffice{ Id = 1038, UpazilaId = 383, PostOfficeName = "Premtoli", PostCode = "6291"},
//                new DistrictPostOffice{ Id = 1039, UpazilaId = 384, PostOfficeName = "Khodmohanpur", PostCode = "6220"},
//                new DistrictPostOffice{ Id = 1040, UpazilaId = 385, PostOfficeName = "Lalitganj", PostCode = "6210"},
//                new DistrictPostOffice{ Id = 1041, UpazilaId = 385, PostOfficeName = "Rajshahi Sugar Mills", PostCode = "6211"},
//                new DistrictPostOffice{ Id = 1042, UpazilaId = 385, PostOfficeName = "Shyampur", PostCode = "6212"},
//                new DistrictPostOffice{ Id = 1043, UpazilaId = 386, PostOfficeName = "Putia", PostCode = "6260"},
//                new DistrictPostOffice{ Id = 1044, UpazilaId = 387, PostOfficeName = "Binodpur Bazar", PostCode = "6206"},
//                new DistrictPostOffice{ Id = 1045, UpazilaId = 387, PostOfficeName = "Ghuramara", PostCode = "6100"},
//                new DistrictPostOffice{ Id = 1046, UpazilaId = 387, PostOfficeName = "Kazla", PostCode = "6204"},
//                new DistrictPostOffice{ Id = 1047, UpazilaId = 387, PostOfficeName = "Rajshahi Canttonment", PostCode = "6202"},
//                new DistrictPostOffice{ Id = 1048, UpazilaId = 387, PostOfficeName = "Rajshahi Court", PostCode = "6201"},
//                new DistrictPostOffice{ Id = 1049, UpazilaId = 387, PostOfficeName = "Rajshahi Sadar", PostCode = "6000"},
//                new DistrictPostOffice{ Id = 1050, UpazilaId = 387, PostOfficeName = "Rajshahi University", PostCode = "6205"},
//                new DistrictPostOffice{ Id = 1051, UpazilaId = 387, PostOfficeName = "Sapura", PostCode = "6203"},
//                new DistrictPostOffice{ Id = 1052, UpazilaId = 388, PostOfficeName = "Tanor", PostCode = "6230"},
//                new DistrictPostOffice{ Id = 1053, UpazilaId = 389, PostOfficeName = "Baiddya Jam Toil", PostCode = "6730"},
//                new DistrictPostOffice{ Id = 1054, UpazilaId = 390, PostOfficeName = "Belkuchi", PostCode = "6740"},
//                new DistrictPostOffice{ Id = 1055, UpazilaId = 390, PostOfficeName = "Enayetpur", PostCode = "6751"},
//                new DistrictPostOffice{ Id = 1056, UpazilaId = 390, PostOfficeName = "Rajapur", PostCode = "6742"},
//                new DistrictPostOffice{ Id = 1057, UpazilaId = 390, PostOfficeName = "Sohagpur", PostCode = "6741"},
//                new DistrictPostOffice{ Id = 1058, UpazilaId = 390, PostOfficeName = "Sthal", PostCode = "6752"},
//                new DistrictPostOffice{ Id = 1059, UpazilaId = 391, PostOfficeName = "Dhangora", PostCode = "6720"},
//                new DistrictPostOffice{ Id = 1060, UpazilaId = 391, PostOfficeName = "Malonga", PostCode = "6721"},
//                new DistrictPostOffice{ Id = 1061, UpazilaId = 392, PostOfficeName = "Gandail", PostCode = "6712"},
//                new DistrictPostOffice{ Id = 1062, UpazilaId = 392, PostOfficeName = "Kazipur", PostCode = "6710"},
//                new DistrictPostOffice{ Id = 1063, UpazilaId = 392, PostOfficeName = "Shuvgachha", PostCode = "6711"},
//                new DistrictPostOffice{ Id = 1064, UpazilaId = 393, PostOfficeName = "Jamirta", PostCode = "6772"},
//                new DistrictPostOffice{ Id = 1065, UpazilaId = 393, PostOfficeName = "Kaijuri", PostCode = "6773"},
//                new DistrictPostOffice{ Id = 1066, UpazilaId = 393, PostOfficeName = "Porjana", PostCode = "6771"},
//                new DistrictPostOffice{ Id = 1067, UpazilaId = 393, PostOfficeName = "Shahjadpur", PostCode = "6770"},
//                new DistrictPostOffice{ Id = 1068, UpazilaId = 394, PostOfficeName = "Raipur", PostCode = "6701"},
//                new DistrictPostOffice{ Id = 1069, UpazilaId = 394, PostOfficeName = "Rashidabad", PostCode = "6702"},
//                new DistrictPostOffice{ Id = 1070, UpazilaId = 394, PostOfficeName = "Sirajganj Sadar", PostCode = "6700"},
//                new DistrictPostOffice{ Id = 1071, UpazilaId = 395, PostOfficeName = "Tarash", PostCode = "6780"},
//                new DistrictPostOffice{ Id = 1072, UpazilaId = 396, PostOfficeName = "Lahiri Mohanpur", PostCode = "6762"},
//                new DistrictPostOffice{ Id = 1073, UpazilaId = 396, PostOfficeName = "Salap", PostCode = "6763"},
//                new DistrictPostOffice{ Id = 1074, UpazilaId = 396, PostOfficeName = "Ullapara", PostCode = "6760"},
//                new DistrictPostOffice{ Id = 1075, UpazilaId = 396, PostOfficeName = "Ullapara R.S", PostCode = "6761"},
//                new DistrictPostOffice{ Id = 1076, UpazilaId = 397, PostOfficeName = "Amtali", PostCode = "8710"},
//                new DistrictPostOffice{ Id = 1077, UpazilaId = 398, PostOfficeName = "Bamna", PostCode = "8730"},
//                new DistrictPostOffice{ Id = 1078, UpazilaId = 399, PostOfficeName = "Barguna Sadar", PostCode = "8700"},
//                new DistrictPostOffice{ Id = 1079, UpazilaId = 399, PostOfficeName = "Nali Bandar", PostCode = "8701"},
//                new DistrictPostOffice{ Id = 1080, UpazilaId = 400, PostOfficeName = "Betagi", PostCode = "8740"},
//                new DistrictPostOffice{ Id = 1081, UpazilaId = 400, PostOfficeName = "Darul Ulam", PostCode = "8741"},
//                new DistrictPostOffice{ Id = 1082, UpazilaId = 401, PostOfficeName = "Kakchira", PostCode = "8721"},
//                new DistrictPostOffice{ Id = 1083, UpazilaId = 401, PostOfficeName = "Patharghata", PostCode = "8720"},
//                new DistrictPostOffice{ Id = 1084, UpazilaId = 402, PostOfficeName = "Agailzhara", PostCode = "8240"},
//                new DistrictPostOffice{ Id = 1085, UpazilaId = 402, PostOfficeName = "Gaila", PostCode = "8241"},
//                new DistrictPostOffice{ Id = 1086, UpazilaId = 402, PostOfficeName = "Paisarhat", PostCode = "8242"},
//                new DistrictPostOffice{ Id = 1087, UpazilaId = 403, PostOfficeName = "Babuganj", PostCode = "8210"},
//                new DistrictPostOffice{ Id = 1088, UpazilaId = 403, PostOfficeName = "Barishal Cadet", PostCode = "8216"},
//                new DistrictPostOffice{ Id = 1089, UpazilaId = 403, PostOfficeName = "Chandpasha", PostCode = "8212"},
//                new DistrictPostOffice{ Id = 1090, UpazilaId = 403, PostOfficeName = "Madhabpasha", PostCode = "8213"},
//                new DistrictPostOffice{ Id = 1091, UpazilaId = 403, PostOfficeName = "Nizamuddin College", PostCode = "8215"},
//                new DistrictPostOffice{ Id = 1092, UpazilaId = 403, PostOfficeName = "Rahamatpur", PostCode = "8211"},
//                new DistrictPostOffice{ Id = 1093, UpazilaId = 403, PostOfficeName = "Thakur Mallik", PostCode = "8214"},
//                new DistrictPostOffice{ Id = 1094, UpazilaId = 404, PostOfficeName = "Charamandi", PostCode = "8281"},
//                new DistrictPostOffice{ Id = 1095, UpazilaId = 404, PostOfficeName = "kalaskati", PostCode = "8284"},
//                new DistrictPostOffice{ Id = 1096, UpazilaId = 404, PostOfficeName = "Padri Shibpur", PostCode = "8282"},
//                new DistrictPostOffice{ Id = 1097, UpazilaId = 404, PostOfficeName = "Luxmibardhan", PostCode = "8280"},
//                new DistrictPostOffice{ Id = 1098, UpazilaId = 404, PostOfficeName = "Shialguni", PostCode = "8283"},
//                new DistrictPostOffice{ Id = 1099, UpazilaId = 405, PostOfficeName = "Banaripara", PostCode = "8530"},
//                new DistrictPostOffice{ Id = 1100, UpazilaId = 405, PostOfficeName = "Chakhar", PostCode = "8531"},
//                new DistrictPostOffice{ Id = 1101, UpazilaId = 406, PostOfficeName = "Barajalia", PostCode = "8260"},
//                new DistrictPostOffice{ Id = 1102, UpazilaId = 406, PostOfficeName = "Osman Manjil", PostCode = "8261"},
//                new DistrictPostOffice{ Id = 1103, UpazilaId = 407, PostOfficeName = "Barishal Sadar", PostCode = "8200"},
//                new DistrictPostOffice{ Id = 1104, UpazilaId = 407, PostOfficeName = "Chandramohon", PostCode = "8200"},
//                new DistrictPostOffice{ Id = 1105, UpazilaId = 407, PostOfficeName = "Bukhainagar", PostCode = "8201"},
//                new DistrictPostOffice{ Id = 1106, UpazilaId = 407, PostOfficeName = "Jaguarhat", PostCode = "8206"},
//                new DistrictPostOffice{ Id = 1107, UpazilaId = 407, PostOfficeName = "Kashipur", PostCode = "8205"},
//                new DistrictPostOffice{ Id = 1108, UpazilaId = 407, PostOfficeName = "Patang", PostCode = "8204"},
//                new DistrictPostOffice{ Id = 1109, UpazilaId = 407, PostOfficeName = "Saheberhat", PostCode = "8202"},
//                new DistrictPostOffice{ Id = 1110, UpazilaId = 407, PostOfficeName = "Sugandia", PostCode = "8203"},
//                new DistrictPostOffice{ Id = 1111, UpazilaId = 408, PostOfficeName = "Batajor", PostCode = "8233"},
//                new DistrictPostOffice{ Id = 1112, UpazilaId = 408, PostOfficeName = "Gouranadi", PostCode = "8230"},
//                new DistrictPostOffice{ Id = 1113, UpazilaId = 408, PostOfficeName = "Kashemabad", PostCode = "8232"},
//                new DistrictPostOffice{ Id = 1114, UpazilaId = 408, PostOfficeName = "Tarki Bandar", PostCode = "8231"},
//                new DistrictPostOffice{ Id = 1115, UpazilaId = 409, PostOfficeName = "Langutia", PostCode = "8274"},
//                new DistrictPostOffice{ Id = 1116, UpazilaId = 409, PostOfficeName = "Laskarpur", PostCode = "8271"},
//                new DistrictPostOffice{ Id = 1117, UpazilaId = 409, PostOfficeName = "Mahendiganj", PostCode = "8270"},
//                new DistrictPostOffice{ Id = 1118, UpazilaId = 409, PostOfficeName = "Nalgora", PostCode = "8273"},
//                new DistrictPostOffice{ Id = 1119, UpazilaId = 409, PostOfficeName = "Ulania", PostCode = "8272"},
//                new DistrictPostOffice{ Id = 1120, UpazilaId = 410, PostOfficeName = "Charkalekhan", PostCode = "8252"},
//                new DistrictPostOffice{ Id = 1121, UpazilaId = 410, PostOfficeName = "Kazirchar", PostCode = "8251"},
//                new DistrictPostOffice{ Id = 1122, UpazilaId = 410, PostOfficeName = "Muladi", PostCode = "8250"},
//                new DistrictPostOffice{ Id = 1123, UpazilaId = 411, PostOfficeName = "Dakuarhat", PostCode = "8223"},
//                new DistrictPostOffice{ Id = 1124, UpazilaId = 411, PostOfficeName = "Dhamura", PostCode = "8221"},
//                new DistrictPostOffice{ Id = 1125, UpazilaId = 411, PostOfficeName = "Jugirkanda", PostCode = "8222"},
//                new DistrictPostOffice{ Id = 1126, UpazilaId = 411, PostOfficeName = "Shikarpur", PostCode = "8224"},
//                new DistrictPostOffice{ Id = 1127, UpazilaId = 411, PostOfficeName = "Uzirpur", PostCode = "8220"},
//                new DistrictPostOffice{ Id = 1128, UpazilaId = 412, PostOfficeName = "Bhola Sadar", PostCode = "8300"},
//                new DistrictPostOffice{ Id = 1129, UpazilaId = 412, PostOfficeName = "Joynagar", PostCode = "8301"},
//                new DistrictPostOffice{ Id = 1130, UpazilaId = 413, PostOfficeName = "Borhanuddin UPO", PostCode = "8320"},
//                new DistrictPostOffice{ Id = 1131, UpazilaId = 413, PostOfficeName = "Mirzakalu", PostCode = "8321"},
//                new DistrictPostOffice{ Id = 1132, UpazilaId = 414, PostOfficeName = "Charfashion", PostCode = "8340"},
//                new DistrictPostOffice{ Id = 1133, UpazilaId = 414, PostOfficeName = "Dularhat", PostCode = "8341"},
//                new DistrictPostOffice{ Id = 1134, UpazilaId = 414, PostOfficeName = "Keramatganj", PostCode = "8342"},
//                new DistrictPostOffice{ Id = 1135, UpazilaId = 415, PostOfficeName = "Doulatkhan", PostCode = "8310"},
//                new DistrictPostOffice{ Id = 1136, UpazilaId = 415, PostOfficeName = "Hajipur", PostCode = "8311"},
//                new DistrictPostOffice{ Id = 1137, UpazilaId = 416, PostOfficeName = "Hajirhat", PostCode = "8360"},
//                new DistrictPostOffice{ Id = 1138, UpazilaId = 417, PostOfficeName = "Hatshoshiganj", PostCode = "8350"},
//                new DistrictPostOffice{ Id = 1139, UpazilaId = 418, PostOfficeName = "Daurihat", PostCode = "8331"},
//                new DistrictPostOffice{ Id = 1140, UpazilaId = 418, PostOfficeName = "Gazaria", PostCode = "8332"},
//                new DistrictPostOffice{ Id = 1141, UpazilaId = 418, PostOfficeName = "Lalmohan UPO", PostCode = "8330"},
//                new DistrictPostOffice{ Id = 1142, UpazilaId = 419, PostOfficeName = "Baukathi", PostCode = "8402"},
//                new DistrictPostOffice{ Id = 1143, UpazilaId = 419, PostOfficeName = "Gabha", PostCode = "8403"},
//                new DistrictPostOffice{ Id = 1144, UpazilaId = 419, PostOfficeName = "Jhalokati Sadar", PostCode = "8400"},
//                new DistrictPostOffice{ Id = 1145, UpazilaId = 419, PostOfficeName = "Nabagram", PostCode = "8401"},
//                new DistrictPostOffice{ Id = 1146, UpazilaId = 419, PostOfficeName = "Shekherhat", PostCode = "8404"},
//                new DistrictPostOffice{ Id = 1147, UpazilaId = 420, PostOfficeName = "Amua", PostCode = "8431"},
//                new DistrictPostOffice{ Id = 1148, UpazilaId = 420, PostOfficeName = "Kathalia", PostCode = "8430"},
//                new DistrictPostOffice{ Id = 1149, UpazilaId = 420, PostOfficeName = "Niamatee", PostCode = "8432"},
//                new DistrictPostOffice{ Id = 1150, UpazilaId = 420, PostOfficeName = "Shoulajalia", PostCode = "8433"},
//                new DistrictPostOffice{ Id = 1151, UpazilaId = 421, PostOfficeName = "Beerkathi", PostCode = "8421"},
//                new DistrictPostOffice{ Id = 1152, UpazilaId = 421, PostOfficeName = "Nalchhiti", PostCode = "8420"},
//                new DistrictPostOffice{ Id = 1153, UpazilaId = 422, PostOfficeName = "Rajapur", PostCode = "8410"},
//                new DistrictPostOffice{ Id = 1154, UpazilaId = 423, PostOfficeName = "Bagabandar", PostCode = "8621"},
//                new DistrictPostOffice{ Id = 1155, UpazilaId = 423, PostOfficeName = "Bauphal", PostCode = "8620"},
//                new DistrictPostOffice{ Id = 1156, UpazilaId = 423, PostOfficeName = "Birpasha", PostCode = "8622"},
//                new DistrictPostOffice{ Id = 1157, UpazilaId = 423, PostOfficeName = "Kalaia", PostCode = "8624"},
//                new DistrictPostOffice{ Id = 1158, UpazilaId = 423, PostOfficeName = "Kalishari", PostCode = "8623"},
//                new DistrictPostOffice{ Id = 1159, UpazilaId = 424, PostOfficeName = "Dashmina", PostCode = "8630"},
//                new DistrictPostOffice{ Id = 1160, UpazilaId = 425, PostOfficeName = "Galachipa", PostCode = "8640"},
//                new DistrictPostOffice{ Id = 1161, UpazilaId = 425, PostOfficeName = "Gazipur Bandar", PostCode = "8641"},
//                new DistrictPostOffice{ Id = 1162, UpazilaId = 426, PostOfficeName = "Khepupara", PostCode = "8650"},
//                new DistrictPostOffice{ Id = 1163, UpazilaId = 426, PostOfficeName = "Mahipur", PostCode = "8651"},
//                new DistrictPostOffice{ Id = 1164, UpazilaId = 427, PostOfficeName = "Dumkee", PostCode = "8602"},
//                new DistrictPostOffice{ Id = 1165, UpazilaId = 427, PostOfficeName = "Moukaran", PostCode = "8601"},
//                new DistrictPostOffice{ Id = 1166, UpazilaId = 427, PostOfficeName = "Patuakhali Sadar", PostCode = "8600"},
//                new DistrictPostOffice{ Id = 1167, UpazilaId = 427, PostOfficeName = "Rahimabad", PostCode = "8603"},
//                new DistrictPostOffice{ Id = 1168, UpazilaId = 428, PostOfficeName = "Subidkhali", PostCode = "8610"},
//                new DistrictPostOffice{ Id = 1169, UpazilaId = 429, PostOfficeName = "Bhandaria", PostCode = "8550"},
//                new DistrictPostOffice{ Id = 1170, UpazilaId = 429, PostOfficeName = "Dhaoa", PostCode = "8552"},
//                new DistrictPostOffice{ Id = 1171, UpazilaId = 429, PostOfficeName = "Kanudashkathi", PostCode = "8551"},
//                new DistrictPostOffice{ Id = 1172, UpazilaId = 430, PostOfficeName = "Jolagati", PostCode = "8513"},
//                new DistrictPostOffice{ Id = 1173, UpazilaId = 430, PostOfficeName = "Joykul", PostCode = "8512"},
//                new DistrictPostOffice{ Id = 1174, UpazilaId = 430, PostOfficeName = "Kaukhali", PostCode = "8510"},
//                new DistrictPostOffice{ Id = 1175, UpazilaId = 430, PostOfficeName = "Keundia", PostCode = "8511"},
//                new DistrictPostOffice{ Id = 1176, UpazilaId = 431, PostOfficeName = "Betmor Natun Hat", PostCode = "8565"},
//                new DistrictPostOffice{ Id = 1177, UpazilaId = 431, PostOfficeName = "Gulishakhali", PostCode = "8563"},
//                new DistrictPostOffice{ Id = 1178, UpazilaId = 431, PostOfficeName = "Halta", PostCode = "8562"},
//                new DistrictPostOffice{ Id = 1179, UpazilaId = 431, PostOfficeName = "Mathbaria", PostCode = "8560"},
//                new DistrictPostOffice{ Id = 1180, UpazilaId = 431, PostOfficeName = "Shilarganj", PostCode = "8566"},
//                new DistrictPostOffice{ Id = 1181, UpazilaId = 431, PostOfficeName = "Tiarkhali", PostCode = "8564"},
//                new DistrictPostOffice{ Id = 1182, UpazilaId = 431, PostOfficeName = "Tushkhali", PostCode = "8561"},
//                new DistrictPostOffice{ Id = 1183, UpazilaId = 432, PostOfficeName = "Nazirpur", PostCode = "8540"},
//                new DistrictPostOffice{ Id = 1184, UpazilaId = 432, PostOfficeName = "Sriramkathi", PostCode = "8541"},
//                new DistrictPostOffice{ Id = 1185, UpazilaId = 433, PostOfficeName = "Hularhat", PostCode = "8501"},
//                new DistrictPostOffice{ Id = 1186, UpazilaId = 433, PostOfficeName = "Parerhat", PostCode = "8502"},
//                new DistrictPostOffice{ Id = 1187, UpazilaId = 433, PostOfficeName = "Pirojpur Sadar", PostCode = "8500"},
//                new DistrictPostOffice{ Id = 1188, UpazilaId = 434, PostOfficeName = "Darus Sunnat", PostCode = "8521"},
//                new DistrictPostOffice{ Id = 1189, UpazilaId = 434, PostOfficeName = "Jalabari", PostCode = "8523"},
//                new DistrictPostOffice{ Id = 1190, UpazilaId = 434, PostOfficeName = "Kaurikhara", PostCode = "8522"},
//                new DistrictPostOffice{ Id = 1191, UpazilaId = 434, PostOfficeName = "Swarupkathi", PostCode = "8520"},
//                new DistrictPostOffice{ Id = 1192, UpazilaId = 435, PostOfficeName = "Bagerhat Sadar", PostCode = "9300"},
//                new DistrictPostOffice{ Id = 1193, UpazilaId = 435, PostOfficeName = "P.C College", PostCode = "9301"},
//                new DistrictPostOffice{ Id = 1194, UpazilaId = 435, PostOfficeName = "Rangdia", PostCode = "9302"},
//                new DistrictPostOffice{ Id = 1195, UpazilaId = 436, PostOfficeName = "Chalna Ankorage", PostCode = "9350"},
//                new DistrictPostOffice{ Id = 1196, UpazilaId = 436, PostOfficeName = "Mongla Port", PostCode = "9351"},
//                new DistrictPostOffice{ Id = 1197, UpazilaId = 437, PostOfficeName = "Barabaria", PostCode = "9361"},
//                new DistrictPostOffice{ Id = 1198, UpazilaId = 437, PostOfficeName = "Chitalmari", PostCode = "9360"},
//                new DistrictPostOffice{ Id = 1199, UpazilaId = 438, PostOfficeName = "Bhanganpar Bazar", PostCode = "9372"},
//                new DistrictPostOffice{ Id = 1200, UpazilaId = 438, PostOfficeName = "Fakirhat", PostCode = "9370"},
//                new DistrictPostOffice{ Id = 1201, UpazilaId = 438, PostOfficeName = "Mansa", PostCode = "9371"},
//                new DistrictPostOffice{ Id = 1202, UpazilaId = 439, PostOfficeName = "Kachua", PostCode = "9310"},
//                new DistrictPostOffice{ Id = 1203, UpazilaId = 439, PostOfficeName = "Sonarkola", PostCode = "9311"},
//                new DistrictPostOffice{ Id = 1204, UpazilaId = 440, PostOfficeName = "Charkulia", PostCode = "9383"},
//                new DistrictPostOffice{ Id = 1205, UpazilaId = 440, PostOfficeName = "Dariala", PostCode = "9382"},
//                new DistrictPostOffice{ Id = 1206, UpazilaId = 440, PostOfficeName = "Kahalpur", PostCode = "9381"},
//                new DistrictPostOffice{ Id = 1207, UpazilaId = 440, PostOfficeName = "Mollahat", PostCode = "9380"},
//                new DistrictPostOffice{ Id = 1208, UpazilaId = 440, PostOfficeName = "Nagarkandi", PostCode = "9384"},
//                new DistrictPostOffice{ Id = 1209, UpazilaId = 440, PostOfficeName = "Pak Gangni", PostCode = "9385"},
//                new DistrictPostOffice{ Id = 1210, UpazilaId = 441, PostOfficeName = "Morelganj", PostCode = "9320"},
//                new DistrictPostOffice{ Id = 1211, UpazilaId = 441, PostOfficeName = "Sannasi Bazar", PostCode = "9321"},
//                new DistrictPostOffice{ Id = 1212, UpazilaId = 441, PostOfficeName = "Teligatee", PostCode = "9322"},
//                new DistrictPostOffice{ Id = 1213, UpazilaId = 442, PostOfficeName = "Foylahat", PostCode = "9341"},
//                new DistrictPostOffice{ Id = 1214, UpazilaId = 442, PostOfficeName = "Gourambha", PostCode = "9343"},
//                new DistrictPostOffice{ Id = 1215, UpazilaId = 442, PostOfficeName = "Rampal", PostCode = "9340"},
//                new DistrictPostOffice{ Id = 1216, UpazilaId = 442, PostOfficeName = "Sonatunia", PostCode = "9342"},
//                new DistrictPostOffice{ Id = 1217, UpazilaId = 443, PostOfficeName = "Rayenda", PostCode = "9330"},
//                new DistrictPostOffice{ Id = 1218, UpazilaId = 444, PostOfficeName = "Alamdanga", PostCode = "7210"},
//                new DistrictPostOffice{ Id = 1219, UpazilaId = 444, PostOfficeName = "Hardi", PostCode = "7211"},
//                new DistrictPostOffice{ Id = 1220, UpazilaId = 445, PostOfficeName = "Chuadanga Sadar", PostCode = "7200"},
//                new DistrictPostOffice{ Id = 1221, UpazilaId = 445, PostOfficeName = "Munshiganj", PostCode = "7201"},
//                new DistrictPostOffice{ Id = 1222, UpazilaId = 446, PostOfficeName = "Andulbaria", PostCode = "7222"},
//                new DistrictPostOffice{ Id = 1223, UpazilaId = 446, PostOfficeName = "Damurhuda", PostCode = "7220"},
//                new DistrictPostOffice{ Id = 1224, UpazilaId = 446, PostOfficeName = "Darshana", PostCode = "7221"},
//                new DistrictPostOffice{ Id = 1225, UpazilaId = 447, PostOfficeName = "Doulatganj", PostCode = "7230"},
//                new DistrictPostOffice{ Id = 1226, UpazilaId = 448, PostOfficeName = "Bagharpara", PostCode = "7470"},
//                new DistrictPostOffice{ Id = 1227, UpazilaId = 448, PostOfficeName = "Gouranagar", PostCode = "7471"},
//                new DistrictPostOffice{ Id = 1228, UpazilaId = 449, PostOfficeName = "Chougachha", PostCode = "7410"},
//                new DistrictPostOffice{ Id = 1229, UpazilaId = 450, PostOfficeName = "Basundia", PostCode = "7406"},
//                new DistrictPostOffice{ Id = 1230, UpazilaId = 450, PostOfficeName = "Chanchra", PostCode = "7402"},
//                new DistrictPostOffice{ Id = 1231, UpazilaId = 450, PostOfficeName = "Churamankathi", PostCode = "7407"},
//                new DistrictPostOffice{ Id = 1232, UpazilaId = 450, PostOfficeName = "Jashore Airbach", PostCode = "7404"},
//                new DistrictPostOffice{ Id = 1233, UpazilaId = 450, PostOfficeName = "Jashore canttonment", PostCode = "7403"},
//                new DistrictPostOffice{ Id = 1234, UpazilaId = 450, PostOfficeName = "Jashore Sadar", PostCode = "7400"},
//                new DistrictPostOffice{ Id = 1235, UpazilaId = 450, PostOfficeName = "Jashore Upa-Shahar", PostCode = "7401"},
//                new DistrictPostOffice{ Id = 1236, UpazilaId = 450, PostOfficeName = "Rupdia", PostCode = "7405"},
//                new DistrictPostOffice{ Id = 1237, UpazilaId = 451, PostOfficeName = "Jhikargachha", PostCode = "7420"},
//                new DistrictPostOffice{ Id = 1238, UpazilaId = 452, PostOfficeName = "Keshobpur", PostCode = "7450"},
//                new DistrictPostOffice{ Id = 1239, UpazilaId = 453, PostOfficeName = "Monirampur", PostCode = "7440"},
//                new DistrictPostOffice{ Id = 1240, UpazilaId = 454, PostOfficeName = "Bhugilhat", PostCode = "7462"},
//                new DistrictPostOffice{ Id = 1241, UpazilaId = 454, PostOfficeName = "Noapara", PostCode = "7460"},
//                new DistrictPostOffice{ Id = 1242, UpazilaId = 454, PostOfficeName = "Rajghat", PostCode = "7461"},
//                new DistrictPostOffice{ Id = 1243, UpazilaId = 455, PostOfficeName = "Bag Achra", PostCode = "7433"},
//                new DistrictPostOffice{ Id = 1244, UpazilaId = 455, PostOfficeName = "Benapole", PostCode = "7431"},
//                new DistrictPostOffice{ Id = 1245, UpazilaId = 455, PostOfficeName = "Jadabpur", PostCode = "7432"},
//                new DistrictPostOffice{ Id = 1246, UpazilaId = 455, PostOfficeName = "Sarsa", PostCode = "7430"},
//                new DistrictPostOffice{ Id = 1247, UpazilaId = 456, PostOfficeName = "Harinakundu", PostCode = "7310"},
//                new DistrictPostOffice{ Id = 1248, UpazilaId = 457, PostOfficeName = "Jhenaidah Cadet College", PostCode = "7301"},
//                new DistrictPostOffice{ Id = 1249, UpazilaId = 457, PostOfficeName = "Jhenaidah Sadar", PostCode = "7300"},
//                new DistrictPostOffice{ Id = 1250, UpazilaId = 458, PostOfficeName = "Kotchandpur", PostCode = "7330"},
//                new DistrictPostOffice{ Id = 1251, UpazilaId = 459, PostOfficeName = "Maheshpur", PostCode = "7340"},
//                new DistrictPostOffice{ Id = 1252, UpazilaId = 460, PostOfficeName = "Hatbar Bazar", PostCode = "7351"},
//                new DistrictPostOffice{ Id = 1253, UpazilaId = 460, PostOfficeName = "Naldanga", PostCode = "7350"},
//                new DistrictPostOffice{ Id = 1254, UpazilaId = 461, PostOfficeName = "Kumiradaha", PostCode = "7321"},
//                new DistrictPostOffice{ Id = 1255, UpazilaId = 461, PostOfficeName = "Shailakupa", PostCode = "7320"},
//                new DistrictPostOffice{ Id = 1256, UpazilaId = 462, PostOfficeName = "Alaipur", PostCode = "9240"},
//                new DistrictPostOffice{ Id = 1257, UpazilaId = 462, PostOfficeName = "Belphulia", PostCode = "9242"},
//                new DistrictPostOffice{ Id = 1258, UpazilaId = 462, PostOfficeName = "Rupsha", PostCode = "9241"},
//                new DistrictPostOffice{ Id = 1259, UpazilaId = 463, PostOfficeName = "Batiaghat", PostCode = "9260"},
//                new DistrictPostOffice{ Id = 1260, UpazilaId = 463, PostOfficeName = "Surkalee", PostCode = "9261"},
//                new DistrictPostOffice{ Id = 1261, UpazilaId = 464, PostOfficeName = "Bajua", PostCode = "9272"},
//                new DistrictPostOffice{ Id = 1262, UpazilaId = 464, PostOfficeName = "Chalna Bazar", PostCode = "9270"},
//                new DistrictPostOffice{ Id = 1263, UpazilaId = 464, PostOfficeName = "Dakup", PostCode = "9271"},
//                new DistrictPostOffice{ Id = 1264, UpazilaId = 464, PostOfficeName = "Nalian", PostCode = "9273"},
//                new DistrictPostOffice{ Id = 1265, UpazilaId = 465, PostOfficeName = "Chandni Mahal", PostCode = "9221"},
//                new DistrictPostOffice{ Id = 1266, UpazilaId = 465, PostOfficeName = "Digalia", PostCode = "9220"},
//                new DistrictPostOffice{ Id = 1267, UpazilaId = 465, PostOfficeName = "Gazirhat", PostCode = "9224"},
//                new DistrictPostOffice{ Id = 1268, UpazilaId = 465, PostOfficeName = "Ghoshghati", PostCode = "9223"},
//                new DistrictPostOffice{ Id = 1269, UpazilaId = 465, PostOfficeName = "Senhati", PostCode = "9222"},
//                new DistrictPostOffice{ Id = 1270, UpazilaId = 466, PostOfficeName = "Atra Shilpa Area", PostCode = "9207"},
//                new DistrictPostOffice{ Id = 1271, UpazilaId = 466, PostOfficeName = "BIT Khulna", PostCode = "9203"},
//                new DistrictPostOffice{ Id = 1272, UpazilaId = 466, PostOfficeName = "Doulatpur", PostCode = "9202"},
//                new DistrictPostOffice{ Id = 1273, UpazilaId = 466, PostOfficeName = "Jahanabad Canttonmen", PostCode = "9205"},
//                new DistrictPostOffice{ Id = 1274, UpazilaId = 466, PostOfficeName = "Khula Sadar", PostCode = "9100"},
//                new DistrictPostOffice{ Id = 1275, UpazilaId = 466, PostOfficeName = "Khulna G.P.O", PostCode = "9000"},
//                new DistrictPostOffice{ Id = 1276, UpazilaId = 466, PostOfficeName = "Khulna Shipyard", PostCode = "9201"},
//                new DistrictPostOffice{ Id = 1277, UpazilaId = 466, PostOfficeName = "Khulna University", PostCode = "9208"},
//                new DistrictPostOffice{ Id = 1278, UpazilaId = 466, PostOfficeName = "Siramani", PostCode = "9204"},
//                new DistrictPostOffice{ Id = 1279, UpazilaId = 466, PostOfficeName = "Sonali Jute Mills", PostCode = "9206"},
//                new DistrictPostOffice{ Id = 1280, UpazilaId = 467, PostOfficeName = "Amadee", PostCode = "9291"},
//                new DistrictPostOffice{ Id = 1281, UpazilaId = 467, PostOfficeName = "Koyra", PostCode = "9290"},
//                new DistrictPostOffice{ Id = 1282, UpazilaId = 468, PostOfficeName = "Chandkhali", PostCode = "9284"},
//                new DistrictPostOffice{ Id = 1283, UpazilaId = 468, PostOfficeName = "Garaikhali", PostCode = "9285"},
//                new DistrictPostOffice{ Id = 1284, UpazilaId = 468, PostOfficeName = "Godaipur", PostCode = "9281"},
//                new DistrictPostOffice{ Id = 1285, UpazilaId = 468, PostOfficeName = "Kapilmoni", PostCode = "9282"},
//                new DistrictPostOffice{ Id = 1286, UpazilaId = 468, PostOfficeName = "Katipara", PostCode = "9283"},
//                new DistrictPostOffice{ Id = 1287, UpazilaId = 468, PostOfficeName = "Paikgachha", PostCode = "9280"},
//                new DistrictPostOffice{ Id = 1288, UpazilaId = 469, PostOfficeName = "Phultala", PostCode = "9210"},
//                new DistrictPostOffice{ Id = 1289, UpazilaId = 470, PostOfficeName = "Chuknagar", PostCode = "9252"},
//                new DistrictPostOffice{ Id = 1290, UpazilaId = 470, PostOfficeName = "Ghonabanda", PostCode = "9251"},
//                new DistrictPostOffice{ Id = 1291, UpazilaId = 470, PostOfficeName = "Sajiara", PostCode = "9250"},
//                new DistrictPostOffice{ Id = 1292, UpazilaId = 470, PostOfficeName = "Shahapur", PostCode = "9253"},
//                new DistrictPostOffice{ Id = 1293, UpazilaId = 471, PostOfficeName = "Pak Barasat", PostCode = "9231"},
//                new DistrictPostOffice{ Id = 1294, UpazilaId = 471, PostOfficeName = "Terakhada", PostCode = "9230"},
//                new DistrictPostOffice{ Id = 1295, UpazilaId = 472, PostOfficeName = "Allardarga", PostCode = "7042"},
//                new DistrictPostOffice{ Id = 1296, UpazilaId = 472, PostOfficeName = "Bheramara", PostCode = "7040"},
//                new DistrictPostOffice{ Id = 1297, UpazilaId = 472, PostOfficeName = "Ganges Bheramara", PostCode = "7041"},
//                new DistrictPostOffice{ Id = 1298, UpazilaId = 473, PostOfficeName = "Janipur", PostCode = "7020"},
//                new DistrictPostOffice{ Id = 1299, UpazilaId = 473, PostOfficeName = "Khoksa", PostCode = "7021"},
//                new DistrictPostOffice{ Id = 1300, UpazilaId = 474, PostOfficeName = "Kumarkhali", PostCode = "7010"},
//                new DistrictPostOffice{ Id = 1301, UpazilaId = 474, PostOfficeName = "Panti", PostCode = "7011"},
//                new DistrictPostOffice{ Id = 1302, UpazilaId = 475, PostOfficeName = "Islami University", PostCode = "7003"},
//                new DistrictPostOffice{ Id = 1303, UpazilaId = 475, PostOfficeName = "Jagati", PostCode = "7002"},
//                new DistrictPostOffice{ Id = 1304, UpazilaId = 475, PostOfficeName = "Kushtia Mohini", PostCode = "7001"},
//                new DistrictPostOffice{ Id = 1305, UpazilaId = 475, PostOfficeName = "Kushtia Sadar", PostCode = "7000"},
//                new DistrictPostOffice{ Id = 1306, UpazilaId = 12, PostOfficeName = "Amla Sadarpur", PostCode = "7032"},
//                new DistrictPostOffice{ Id = 1307, UpazilaId = 12, PostOfficeName = "Mirpur", PostCode = "7030"},
//                new DistrictPostOffice{ Id = 1308, UpazilaId = 12, PostOfficeName = "Poradaha", PostCode = "7031"},
//                new DistrictPostOffice{ Id = 1309, UpazilaId = 477, PostOfficeName = "Khasmathurapur", PostCode = "7052"},
//                new DistrictPostOffice{ Id = 1310, UpazilaId = 477, PostOfficeName = "Rafayetpur", PostCode = "7050"},
//                new DistrictPostOffice{ Id = 1311, UpazilaId = 477, PostOfficeName = "Taragunia", PostCode = "7051"},
//                new DistrictPostOffice{ Id = 1312, UpazilaId = 478, PostOfficeName = "Arpara", PostCode = "7620"},
//                new DistrictPostOffice{ Id = 1313, UpazilaId = 479, PostOfficeName = "Magura Sadar", PostCode = "7600"},
//                new DistrictPostOffice{ Id = 1314, UpazilaId = 13, PostOfficeName = "Binodpur", PostCode = "7631"},
//                new DistrictPostOffice{ Id = 1315, UpazilaId = 13, PostOfficeName = "Mohammadpur", PostCode = "7630"},
//                new DistrictPostOffice{ Id = 1316, UpazilaId = 13, PostOfficeName = "Nahata", PostCode = "7632"},
//                new DistrictPostOffice{ Id = 1317, UpazilaId = 481, PostOfficeName = "Langalbadh", PostCode = "7611"},
//                new DistrictPostOffice{ Id = 1318, UpazilaId = 481, PostOfficeName = "Nachol", PostCode = "7612"},
//                new DistrictPostOffice{ Id = 1319, UpazilaId = 481, PostOfficeName = "Shripur", PostCode = "7610"},
//                new DistrictPostOffice{ Id = 1320, UpazilaId = 482, PostOfficeName = "Gangni", PostCode = "7110"},
//                new DistrictPostOffice{ Id = 1321, UpazilaId = 483, PostOfficeName = "Amjhupi", PostCode = "7101"},
//                new DistrictPostOffice{ Id = 1322, UpazilaId = 483, PostOfficeName = "Amjhupi", PostCode = "7152"},
//                new DistrictPostOffice{ Id = 1323, UpazilaId = 483, PostOfficeName = "Meherpur Sadar", PostCode = "7100"},
//                new DistrictPostOffice{ Id = 1324, UpazilaId = 483, PostOfficeName = "Mujib Nagar Complex", PostCode = "7102"},
//                new DistrictPostOffice{ Id = 1325, UpazilaId = 484, PostOfficeName = "Kalia", PostCode = "7520"},
//                new DistrictPostOffice{ Id = 1326, UpazilaId = 485, PostOfficeName = "Baradia", PostCode = "7514"},
//                new DistrictPostOffice{ Id = 1327, UpazilaId = 485, PostOfficeName = "Itna", PostCode = "7512"},
//                new DistrictPostOffice{ Id = 1328, UpazilaId = 485, PostOfficeName = "Laxmipasha", PostCode = "7510"},
//                new DistrictPostOffice{ Id = 1329, UpazilaId = 485, PostOfficeName = "Lohagora", PostCode = "7511"},
//                new DistrictPostOffice{ Id = 1330, UpazilaId = 485, PostOfficeName = "Naldi", PostCode = "7513"},
//                new DistrictPostOffice{ Id = 1331, UpazilaId = 486, PostOfficeName = "Mohajan", PostCode = "7521"},
//                new DistrictPostOffice{ Id = 1332, UpazilaId = 487, PostOfficeName = "Narail Sadar", PostCode = "7500"},
//                new DistrictPostOffice{ Id = 1333, UpazilaId = 487, PostOfficeName = "Ratanganj", PostCode = "7501"},
//                new DistrictPostOffice{ Id = 1334, UpazilaId = 488, PostOfficeName = "Ashashuni", PostCode = "9460"},
//                new DistrictPostOffice{ Id = 1335, UpazilaId = 488, PostOfficeName = "Baradal", PostCode = "9461"},
//                new DistrictPostOffice{ Id = 1336, UpazilaId = 489, PostOfficeName = "Debbhata", PostCode = "9430"},
//                new DistrictPostOffice{ Id = 1337, UpazilaId = 489, PostOfficeName = "Gurugram", PostCode = "9431"},
//                new DistrictPostOffice{ Id = 1338, UpazilaId = 490, PostOfficeName = "Chandanpur", PostCode = "9415"},
//                new DistrictPostOffice{ Id = 1339, UpazilaId = 490, PostOfficeName = "Hamidpur", PostCode = "9413"},
//                new DistrictPostOffice{ Id = 1340, UpazilaId = 490, PostOfficeName = "Jhaudanga", PostCode = "9412"},
//                new DistrictPostOffice{ Id = 1341, UpazilaId = 490, PostOfficeName = "kalaroa", PostCode = "9410"},
//                new DistrictPostOffice{ Id = 1342, UpazilaId = 490, PostOfficeName = "Khordo", PostCode = "9414"},
//                new DistrictPostOffice{ Id = 1343, UpazilaId = 490, PostOfficeName = "Murarikati", PostCode = "9410"},
//                new DistrictPostOffice{ Id = 1344, UpazilaId = 491, PostOfficeName = "Kaliganj UPO", PostCode = "9440"},
//                new DistrictPostOffice{ Id = 1345, UpazilaId = 491, PostOfficeName = "Nalta Mubaroknagar", PostCode = "9441"},
//                new DistrictPostOffice{ Id = 1346, UpazilaId = 491, PostOfficeName = "Ratanpur", PostCode = "9442"},
//                new DistrictPostOffice{ Id = 1347, UpazilaId = 492, PostOfficeName = "Buri Goalini", PostCode = "9453"},
//                new DistrictPostOffice{ Id = 1348, UpazilaId = 492, PostOfficeName = "Gabura", PostCode = "9454"},
//                new DistrictPostOffice{ Id = 1349, UpazilaId = 492, PostOfficeName = "Habinagar", PostCode = "9455"},
//                new DistrictPostOffice{ Id = 1350, UpazilaId = 492, PostOfficeName = "Nakipur", PostCode = "9450"},
//                new DistrictPostOffice{ Id = 1351, UpazilaId = 492, PostOfficeName = "Naobeki", PostCode = "9452"},
//                new DistrictPostOffice{ Id = 1352, UpazilaId = 492, PostOfficeName = "Noornagar", PostCode = "9451"},
//                new DistrictPostOffice{ Id = 1353, UpazilaId = 493, PostOfficeName = "Budhhat", PostCode = "9403"},
//                new DistrictPostOffice{ Id = 1354, UpazilaId = 493, PostOfficeName = "Gunakar kati", PostCode = "9402"},
//                new DistrictPostOffice{ Id = 1355, UpazilaId = 493, PostOfficeName = "Satkhira Islamia Acc", PostCode = "9401"},
//                new DistrictPostOffice{ Id = 1356, UpazilaId = 493, PostOfficeName = "Satkhira Sadar", PostCode = "9400"},
//                new DistrictPostOffice{ Id = 1357, UpazilaId = 494, PostOfficeName = "Patkelghata", PostCode = "9421"},
//                new DistrictPostOffice{ Id = 1358, UpazilaId = 494, PostOfficeName = "Taala", PostCode = "9420"}
//            };
//            return districtPostOffices;
//        }
//        public static List<Profession> GetProfessions()
//        {
//            List<Profession> professions = new List<Profession>
//            {
//                new Profession { Id = 1,  ProfessionName = "ACCOUNTANT", Status = 1 },
//                new Profession { Id = 2,  ProfessionName = "ARTIST" , Status = 1 },
//                new Profession { Id = 3,  ProfessionName = " BACHELOR" , Status = 1 },
//                new Profession { Id = 4,  ProfessionName = "BANKER" , Status = 1 },
//                new Profession { Id = 5,  ProfessionName = "BARBER" , Status = 1 },
//                new Profession { Id = 6,  ProfessionName = "BARRISTER AT LAW" , Status = 1 },
//                new Profession { Id = 7,  ProfessionName = "BLACKSMITH" , Status = 1 },
//                new Profession { Id = 8,  ProfessionName = "BOATMAN" , Status = 1 },
//                new Profession { Id = 9,  ProfessionName = "BUSINESS" , Status = 1 },
//                new Profession { Id = 10, ProfessionName = "8CHIEF JUSTICE" , Status = 1 },
//                new Profession { Id = 11, ProfessionName = "CLEANER" , Status = 1 },
//                new Profession { Id = 12, ProfessionName = "CONTRACTOR" , Status = 1 },
//                new Profession { Id = 13, ProfessionName = "COOK" , Status = 1 },
//                new Profession { Id = 14, ProfessionName = "DEPENDENT ON DIPLOMAT" , Status = 1 },
//                new Profession { Id = 15, ProfessionName = "DOCTOR" , Status = 1 },
//                new Profession { Id = 16, ProfessionName = "DRIVER" , Status = 1 },
//                new Profession { Id = 17, ProfessionName = "ENGINEER" , Status = 1 },
//                new Profession { Id = 18, ProfessionName = "FARMER" , Status = 1 },
//                new Profession { Id = 19, ProfessionName = "FISHERMAN" , Status = 1 },
//                new Profession { Id = 20, ProfessionName = "GOVERNMENT SERVICE" , Status = 1 },
//                new Profession { Id = 21, ProfessionName = "GUARD" , Status = 1 },
//                new Profession { Id = 22, ProfessionName = "HOUSE WIFE" , Status = 1 },
//                new Profession { Id = 23, ProfessionName = "JOURNALIST" , Status = 1 },
//                new Profession { Id = 24, ProfessionName = "JUDGE" , Status = 1 },
//                new Profession { Id = 25, ProfessionName = "JUSTICE" , Status = 1 },
//                new Profession { Id = 26, ProfessionName = "LABOR" , Status = 1 },
//                new Profession { Id = 27, ProfessionName = "LAWYER" , Status = 1 },
//                new Profession { Id = 28, ProfessionName = "MECHANIC" , Status = 1 },
//                new Profession { Id = 29, ProfessionName = "MEMBER OF LOCAL GOVERNMENT" , Status = 1 },
//                new Profession { Id = 30, ProfessionName = "MEMBER OF PARLIAMENT" , Status = 1 },
//                new Profession { Id = 31, ProfessionName = "MERCHANT MARINE OFFICER" , Status = 1 },
//                new Profession { Id = 32, ProfessionName = "MINISTER" , Status = 1 },
//                new Profession { Id = 33, ProfessionName = "NURSE" , Status = 1 },
//                new Profession { Id = 34, ProfessionName = "OTHERS" , Status = 1 },
//                new Profession { Id = 35, ProfessionName = "PAINTER" , Status = 1 },
//                new Profession { Id = 38, ProfessionName = "POLITICIAN" , Status = 1 },
//                new Profession { Id = 39, ProfessionName = "PORTER" , Status = 1 },
//                new Profession { Id = 40, ProfessionName = "POTTER" , Status = 1 },
//                new Profession { Id = 41, ProfessionName = "PRESIDENT" , Status = 1 },
//                new Profession { Id = 42, ProfessionName = "PRIME MINISTER" , Status = 1 },
//                new Profession { Id = 43, ProfessionName = "PRIVATE SERVICE" , Status = 1 },
//                new Profession { Id = 44, ProfessionName = "RETIRED (GOVERNMENT SERVICE)" , Status = 1 },
//                new Profession { Id = 45, ProfessionName = "RETIRED (PRIVATE SERVICE) " , Status = 1 },
//                new Profession { Id = 46, ProfessionName = "RETIRED TECHNOCRAT" , Status = 1 },
//                new Profession { Id = 47, ProfessionName = "SALESMAN" , Status = 1 },
//                new Profession { Id = 48, ProfessionName = "SATUARY BODY" , Status = 1 },
//                new Profession { Id = 49, ProfessionName = "SEMI GOVERNMENT SERVICE" , Status = 1 },
//                new Profession { Id = 50, ProfessionName = "SPEAKER" , Status = 1 },
//                new Profession { Id = 51, ProfessionName = "STUDENT" , Status = 1 },
//                new Profession { Id = 52, ProfessionName = "SWEEPER" , Status = 1 },
//                new Profession { Id = 53, ProfessionName = "TAILOR" , Status = 1 },
//                new Profession { Id = 54, ProfessionName = "TEACHER" , Status = 1 },
//                new Profession { Id = 55, ProfessionName = "UNEMPLOYED" , Status = 1 },
//                new Profession { Id = 56, ProfessionName = "WASHERMAN" , Status = 1 },
//            };
//            return professions;
//        }
//        public static List<RelationShip> GetRelationShips()
//        {
//            List<RelationShip> relationShips = new List<RelationShip>()
//            {
//                new RelationShip { Id = 1,  RelationShipName = "AUNT", Status = 1 },
//                new RelationShip { Id = 2,  RelationShipName = "BROTHER" , Status = 1 },
//                new RelationShip { Id = 3,  RelationShipName = "BROTHER-IN-LAW" , Status = 1 },
//                new RelationShip { Id = 4,  RelationShipName = "BUSINESS PARTNER" , Status = 1 },
//                new RelationShip { Id = 5,  RelationShipName = "COLLEAGUE" , Status = 1 },
//                new RelationShip { Id = 6,  RelationShipName = "COUSIN" , Status = 1 },
//                new RelationShip { Id = 7,  RelationShipName = "DAUGHTER" , Status = 1 },
//                new RelationShip { Id = 8,  RelationShipName = "DAUGHTER-IN-LAW" , Status = 1 },
//                new RelationShip { Id = 9,  RelationShipName = "EMPLOYER" , Status = 1 },
//                new RelationShip { Id = 10, RelationShipName = "FATHER" , Status = 1 },
//                new RelationShip { Id = 11, RelationShipName = "FATHER-IN-LAW" , Status = 1 },
//                new RelationShip { Id = 12, RelationShipName = "FRIEND" , Status = 1 },
//                new RelationShip { Id = 13, RelationShipName = "GRANDFATHER" , Status = 1 },
//                new RelationShip { Id = 14, RelationShipName = "GRANDMOTHER" , Status = 1 },
//                new RelationShip { Id = 15, RelationShipName = "GRANDSON" , Status = 1 },
//                new RelationShip { Id = 16, RelationShipName = "MOTHER" , Status = 1 },
//                new RelationShip { Id = 17, RelationShipName = "MOTHER-IN-LAW" , Status = 1 },
//                new RelationShip { Id = 18, RelationShipName = "NEPHEW" , Status = 1 },
//                new RelationShip { Id = 19, RelationShipName = "NIECE" , Status = 1 },
//                new RelationShip { Id = 20, RelationShipName = "OTHERS" , Status = 1 },
//                new RelationShip { Id = 21, RelationShipName = "SISTER" , Status = 1 },
//                new RelationShip { Id = 22, RelationShipName = "SISTER-IN-LAW" , Status = 1 },
//                new RelationShip { Id = 23, RelationShipName = "SON" , Status = 1 },
//                new RelationShip { Id = 24, RelationShipName = "SON-IN-LAW" , Status = 1 },
//                new RelationShip { Id = 25, RelationShipName = "SPOUSE" , Status = 1 },
//                new RelationShip { Id = 26, RelationShipName = "UNCLE" , Status = 1 },
//            };
//            return relationShips;
//        }
//    }
//}
