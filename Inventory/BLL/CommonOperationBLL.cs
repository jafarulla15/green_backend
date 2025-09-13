using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using Inventory.DAL.Models;
using Inventory.Models;
using Inventory.Repository;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;

namespace Inventory.BLL
{
    public class CommonOperationBLL
    {
        private readonly InventoryDbContext dbContext;
        private readonly IRepository<InventoryCategory> categoryRepository;
        private readonly IRepository<InventoryManufacturer> manufacturerRepository;
        private readonly IRepository<InventoryProduct> productRepository;
        private readonly IRepository<Unit> unitRepository;
        private readonly IRepository<PurchaseItem> purchaseItemRepository;
        private readonly IRepository<PurchaseReturn> purchaseReturnRepository;
        private readonly IRepository<PurchaseReturnItem> purchaseReturnItemRepository;
        private readonly IRepository<SalesReturn> salesReturnRepository;
        private readonly IRepository<InventoryProductItem> productItemRepository;
        private readonly IRepository<InventoryPurchase> purchaseRepository;
        private readonly IRepository<InventorySales> inventorySalesRepository;
        private readonly IRepository<InventoryCollection> inventoryCollectionRepository;
        private readonly InventoryConnectionStrings options;
        public CommonOperationBLL(InventoryDbContext dbContext, IOptions<InventoryConnectionStrings> options,
            IRepository<InventoryCategory> categoryRepository, IRepository<InventoryManufacturer> manufacturerRepository,
            IRepository<InventoryProduct> productRepository, IRepository<Unit> unitRepository,
            IRepository<PurchaseItem> purchaseItemRepository, IRepository<PurchaseReturn> purchaseReturnRepository,
            IRepository<PurchaseReturnItem> purchaseReturnItemRepository, IRepository<SalesReturn> salesReturnRepository,
            IRepository<InventoryProductItem> productItemRepository, IRepository<InventoryPurchase> purchaseRepository,
            IRepository<InventorySales> inventorySalesRepository, IRepository<InventoryCollection> inventoryCollectionRepository)
        {
            this.dbContext = dbContext;
            this.categoryRepository = categoryRepository;
            this.manufacturerRepository = manufacturerRepository;
            this.productRepository = productRepository;
            this.unitRepository = unitRepository;
            this.purchaseItemRepository = purchaseItemRepository;
            this.purchaseReturnRepository = purchaseReturnRepository;
            this.purchaseReturnItemRepository = purchaseReturnItemRepository;
            this.salesReturnRepository = salesReturnRepository;
            this.productItemRepository = productItemRepository;
            this.purchaseRepository = purchaseRepository;
            this.inventorySalesRepository = inventorySalesRepository;
            this.inventoryCollectionRepository = inventoryCollectionRepository;
            this.options = options.Value;
        }
        public async Task<ResponseMessage> ChangeStatus(RequestMessage request, ResponseMessage response, UserAuthorization token)
        {
            try
            {
                var dataSetting = new { ClassName = "", id = 0, status = 0, operationName = "" };
                dynamic dynamic = JsonConvert.DeserializeObject(request.Content, dataSetting.GetType());
                Type type = Type.GetType($"Common.EntityModels.{dynamic.ClassName}, CommonService");
                if (type != null && dynamic.id > 0)
                {
                    dynamic classObject = Activator.CreateInstance(type);
                    var dataSetting2 = new { ClassName = "", classObject.Id, classObject.Status };
                    dynamic dynamic2 = JsonConvert.DeserializeObject(request.Content, dataSetting2.GetType());
                    Type genericClass = typeof(Repository<>);
                    Type constructedClass = genericClass.MakeGenericType(type);
                    dynamic created = Activator.CreateInstance(constructedClass, dbContext);
                    var data = await created.GetAsync(dynamic2.Id);
                    if (data != null)
                    {
                        data.Status = Convert.ToByte(dynamic2.Status);
                        await created.UpdateAsync(data);
                        response.Message = "Data " + dynamic.operationName + " successfully";
                    }
                    else
                    {
                        response.Message = "Not found any data";
                        response.StatusCode = (byte)StatusCode.Failed;
                    }
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchWarehouseData(RequestMessage request, ResponseMessage response,
             UserAuthorization token)
        {
            try
            {
                StockGenerateDataViewModel stockGenerateDataViewModel = new StockGenerateDataViewModel();
                stockGenerateDataViewModel.Manufacturers = await manufacturerRepository.FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID);
                stockGenerateDataViewModel.Categories = await categoryRepository.FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID);
                stockGenerateDataViewModel.Products = await productRepository.FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID);
                stockGenerateDataViewModel.Units = await unitRepository.FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID);
                stockGenerateDataViewModel.PurchaseItems = await purchaseItemRepository.GetAsync();
                stockGenerateDataViewModel.PurchaseReturns = await purchaseReturnRepository.FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID);
                stockGenerateDataViewModel.PurchaseReturnItems = await purchaseReturnItemRepository.GetAsync();
                stockGenerateDataViewModel.SalesReturns = await salesReturnRepository.GetAsync();
                stockGenerateDataViewModel.ProductItems = await productItemRepository.FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID);
                stockGenerateDataViewModel.Purchases = await purchaseRepository.FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID);
                stockGenerateDataViewModel.Sales = await inventorySalesRepository.FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID);
                response.ResponseObj = stockGenerateDataViewModel;
            }
            catch (Exception e)
            {

            }
            return response;
        }
        public async Task<ResponseMessage> SearchStudentLedgerData(ResponseMessage response, UserAuthorization token)
        {
            try
            {
                ReportingDataFromInventoryViewModel model = new ReportingDataFromInventoryViewModel();
                model.InventorySalesList = await inventorySalesRepository.FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID
                    && x.CustomerTypeId == (byte)InventoryCustormerType.Student);
                model.InventoryCollectionList = await inventoryCollectionRepository.FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID
                    && x.CustomerTypeId == (byte)InventoryCustormerType.Student);

                response.ResponseObj = model;
            }
            catch (Exception e)
            {

            }
            return response;
        }
        public async Task<ResponseMessage> SearchStudentStatementData(RequestMessage request, ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long studentId = JsonConvert.DeserializeObject<long>(request.Content);

                ReportingDataFromInventoryViewModel model = new ReportingDataFromInventoryViewModel();
                model.InventorySalesList = await inventorySalesRepository.FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID
                    && x.CustomerTypeId == (byte)InventoryCustormerType.Student && x.CustomerId == studentId);
                model.InventoryCollectionList = await inventoryCollectionRepository.FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID
                    && x.CustomerTypeId == (byte)InventoryCustormerType.Student && x.CustomerId == studentId);

                response.ResponseObj = model;
            }
            catch (Exception e)
            {

            }
            return response;
        }
    }
}
