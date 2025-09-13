//using Common.EntityModels;
//using Common.Models;
//using Common.Repository;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace CommonBLL
//{
//    public class BalanceChecker
//    {
//        private readonly ExpenseContext expenseContext;

//        public BalanceChecker(ExpenseContext expenseContext)
//        {
//            this.expenseContext = expenseContext;
//        }
//        public async Task<decimal> CheckBalance(byte paymentModeId, long checkerId, UserAuthorization token)
//        {
//            switch (paymentModeId)
//            {
//                case (byte)PaymentMode.Due:
//                    {
//                        //List<ExternalTransfer> externalTransfers = await expenseContext.externalTransferRepository
//                        //    .FilterListAsync(x => x.ExternalPersonId == checkerId && x.Status == (byte)TransferStatus.Approved
//                        //    && x.InstituteId == token.InstituteID && x.CampusId == token.CampusID);
//                        ////initial value 
//                        //decimal expenseAmount = 0;
//                        //decimal collectedAmount = 0;
//                        //List<InitialValue> initialValues = await expenseContext.initialValueRepository
//                        //    .FilterListAsync(x => x.InitialValueType == (byte)InitialValueType.ExternalTransfer &&
//                        //    x.ResponsibleId == checkerId && x.Status == (byte)TransferStatus.Approved
//                        //    && x.InstituteId == token.InstituteID && x.CampusId == token.CampusID);
//                        //foreach (InitialValue initialValue in initialValues)
//                        //{
//                        //    var initialValueDetailsInternalTransfers = await expenseContext.initialValueDetailsRepository
//                        //        .FilterListAsync(x => x.InitialValueId == initialValue.Id && x.Status == (byte)TransferStatus.Approved);

//                        //    expenseAmount += (decimal)initialValueDetailsInternalTransfers.Sum(x => x.DebitAmount);
//                        //    collectedAmount += (decimal)initialValueDetailsInternalTransfers.Sum(x => x.CreditAmount);
//                        //}

//                        //return (decimal)((externalTransfers.Sum(x => x.Received) + collectedAmount) - (externalTransfers.Sum(x => x.Paid) + expenseAmount));
//                        return 0;
//                    }
//                case (byte)PaymentMode.MobileBanking:
//                    {
//                        List<MobileBankingTransfer> mobileBankingTransfers = await expenseContext.mobileBankingTransferRepository
//                            .FilterListAsync(x => x.MobileBankingAccId == checkerId && 
//                            (x.Status == (byte)TransferStatus.Requested || x.Status == (byte)TransferStatus.Approved)
//                            && x.InstituteId == token.InstituteID && x.CampusId == token.CampusID);
//                        //initial value 
//                        decimal expenseAmount = 0;
//                        decimal collectedAmount = 0;
//                        List<InitialValue> initialValues = await expenseContext.initialValueRepository
//                            .FilterListAsync(x => x.InitialValueType == (byte)InitialValueType.MobileBankingTransfer &&
//                            x.Status == (byte)Status.Active
//                            && x.InstituteId == token.InstituteID && x.CampusId == token.CampusID);
//                        foreach (InitialValue initialValue in initialValues)
//                        {
//                            var initialValueDetailsInternalTransfers = await expenseContext.initialValueDetailsRepository
//                                .FilterListAsync(x => x.InitialValueId == initialValue.Id && x.PersonId == checkerId);

//                            expenseAmount += (decimal)initialValueDetailsInternalTransfers.Sum(x => x.PaidAmount);
//                            collectedAmount += (decimal)initialValueDetailsInternalTransfers.Sum(x => x.RecieveAmount);
//                        }

//                        return (decimal)((mobileBankingTransfers.Sum(x => x.Deposit) + collectedAmount) - 
//                            (mobileBankingTransfers.Sum(x => x.Withdraw) + expenseAmount));
//                    }
//                case (byte)PaymentMode.DepositeToBank:
//                case (byte)PaymentMode.CashCheque:
//                case (byte)PaymentMode.AccountPayeeCheque:
//                    {
//                        List<BankTransfer> bankTransfers = await expenseContext.bankTransferRepository
//                            .FilterListAsync(x => x.BankAccountId == checkerId &&
//                            (x.Status == (byte)TransferStatus.Requested || x.Status == (byte)TransferStatus.Approved)
//                            && x.InstituteId == token.InstituteID && x.CampusId == token.CampusID);
//                        //initial value 
//                        decimal expenseAmount = 0;
//                        decimal collectedAmount = 0;
//                        List<InitialValue> initialValues = await expenseContext.initialValueRepository
//                            .FilterListAsync(x => x.InitialValueType == (byte)InitialValueType.BankTransfer &&
//                            x.Status == (byte)Status.Active
//                            && x.InstituteId == token.InstituteID && x.CampusId == token.CampusID);
//                        foreach (InitialValue initialValue in initialValues)
//                        {
//                            var initialValueDetailsInternalTransfers = await expenseContext.initialValueDetailsRepository
//                                .FilterListAsync(x => x.InitialValueId == initialValue.Id && x.PersonId == checkerId);

//                            expenseAmount += (decimal)initialValueDetailsInternalTransfers.Sum(x => x.PaidAmount);
//                            collectedAmount += (decimal)initialValueDetailsInternalTransfers.Sum(x => x.RecieveAmount);
//                        }

//                        return (decimal)((bankTransfers.Sum(x => x.Deposit) + collectedAmount) - (bankTransfers.Sum(x => x.Withdraw) 
//                            + expenseAmount));
//                    }
//                case (byte)PaymentMode.Cash:
//                    {
//                        //initial value 
//                        decimal expenseAmount = 0;
//                        decimal collectedAmount = 0;
//                        List<InitialValue> initialValues = await expenseContext.initialValueRepository
//                            .FilterListAsync(x => x.Status == (byte)Status.Active 
//                            && x.InitialValueType == (byte)InitialValueType.InternalTransfer
//                            && x.InstituteId == token.InstituteID && x.CampusId == token.CampusID);
//                        List<InternalTransfer> initialValueInternalTransfers = new List<InternalTransfer>();
//                        foreach (InitialValue initialValue in initialValues)
//                        {
//                            var initialValueDetailsInternalTransfers = await expenseContext.initialValueDetailsRepository
//                                .FilterListAsync(x => x.InitialValueId == initialValue.Id && x.PersonId == checkerId);

//                            expenseAmount += (decimal)initialValueDetailsInternalTransfers.Sum(x => x.PaidAmount);
//                            collectedAmount += (decimal)initialValueDetailsInternalTransfers.Sum(x => x.RecieveAmount);
//                        }
//                        //both
//                        List<ExternalTransfer> externalTransfers = await expenseContext.externalTransferRepository
//                            .FilterListAsync(x => x.ObjActionHistory.RequestedBy == checkerId &&
//                            (x.Status == (byte)TransferStatus.Requested || x.Status == (byte)TransferStatus.Approved)
//                            && x.InstituteId == token.InstituteID && x.CampusId == token.CampusID);
//                        List<MobileBankingTransfer> mobileBankingTransfers = await expenseContext.mobileBankingTransferRepository
//                            .FilterListAsync(x => x.ObjActionHistory.RequestedBy == checkerId &&
//                            (x.Status == (byte)TransferStatus.Requested || x.Status == (byte)TransferStatus.Approved)
//                            && x.InstituteId == token.InstituteID && x.CampusId == token.CampusID);
//                        List<BankTransfer> bankTransfers = await expenseContext.bankTransferRepository
//                            .FilterListAsync(x => x.RequestBy == checkerId &&
//                            (x.Status == (byte)TransferStatus.Requested || x.Status == (byte)TransferStatus.Approved)
//                            && x.InstituteId == token.InstituteID && x.CampusId == token.CampusID);

//                        //expense purpose data
//                        List<InternalTransfer> sentInternalTransfers = await expenseContext.internalTransferRepository
//                            .FilterListAsync(x => x.SentBy == checkerId &&
//                            (x.Status == (byte)TransferStatus.Requested || x.Status == (byte)TransferStatus.Approved)
//                            && x.InstituteId == token.InstituteID && x.CampusId == token.CampusID);
//                        List<ExpenseVoucher> expenseVouchers = await expenseContext.expenseVoucherRepository
//                            .FilterListAsync(x => x.ObjActionHistory.CreatedBy == checkerId &&
//                            (x.Status == (byte)ExpenseVoucherStatus.Submitted || x.Status == (byte)ExpenseVoucherStatus.Audited
//                            || x.Status == (byte)ExpenseVoucherStatus.Approved)
//                            && x.InstituteId == token.InstituteID && x.CampusId == token.CampusID);

//                        //collection purpose data
//                        List<DiningBillCollection> diningBillCollections = await expenseContext.diningBillCollectionRepository
//                            .FilterListAsync(x => x.ObjActionHistory.CreatedBy == checkerId &&
//                            (x.Status == (byte)TransferStatus.Requested || x.Status == (byte)TransferStatus.Approved)
//                            && x.InstituteId == token.InstituteID && x.CampusId == token.CampusID);
//                        List<DonationCollection> donationCollections = await expenseContext.donationCollectionRepository
//                            .FilterListAsync(x => x.ObjActionHistory.CreatedBy == checkerId &&
//                            (x.Status == (byte)TransferStatus.Requested || x.Status == (byte)TransferStatus.Approved)
//                            && x.InstituteId == token.InstituteID && x.CampusId == token.CampusID);
//                        List<FeeCollection> feeCollections = await expenseContext.feeCollectionRepository
//                            .FilterListAsync(x => x.CollectedBy == checkerId &&
//                            (x.Status == (byte)TransferStatus.Requested || x.Status == (byte)TransferStatus.Approved)
//                            && x.InstituteId == token.InstituteID && x.CampusId == token.CampusID);
//                        List<InternalTransfer> receiveInternalTransfers = await expenseContext.internalTransferRepository
//                            .FilterListAsync(x => x.SentTo == checkerId &&
//                            (x.Status == (byte)TransferStatus.Requested || x.Status == (byte)TransferStatus.Approved)
//                            && x.InstituteId == token.InstituteID && x.CampusId == token.CampusID);

//                        expenseAmount += ((decimal)externalTransfers.Sum(x => x.Paid) 
//                            + (decimal)mobileBankingTransfers.Sum(x => x.Deposit) + (decimal)bankTransfers.Sum(x => x.Deposit)
//                            + sentInternalTransfers.Sum( x=> x.Amount) + (decimal)expenseVouchers.Sum(x => x.Amount));

//                        collectedAmount += (diningBillCollections.Sum(x => x.Amount) + donationCollections.Sum(x => x.Amount)
//                            + feeCollections.Sum(x => x.Amount) + receiveInternalTransfers.Sum(x => x.Amount)
//                            + (decimal)externalTransfers.Sum(x => x.Received) + (decimal)mobileBankingTransfers.Sum(x => x.Withdraw)
//                            + (decimal)bankTransfers.Sum(x => x.Withdraw));
//                        return collectedAmount - expenseAmount;
//                    }
//                default:
//                    return 0;
//            }
//        }
//    }
//}
