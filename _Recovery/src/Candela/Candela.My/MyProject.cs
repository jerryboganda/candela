using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Candela.HOWebService;
using Candela.OLoad;
using Candela.Online_Activation;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.ApplicationServices;
using Microsoft.VisualBasic.CompilerServices;

namespace Candela.My;

[GeneratedCode("MyTemplate", "11.0.0.0")]
[HideModuleName]
[StandardModule]
internal sealed class MyProject
{
	[EditorBrowsable(EditorBrowsableState.Never)]
	[MyGroupCollection("System.Windows.Forms.Form", "Create__Instance__", "Dispose__Instance__", "My.MyProject.Forms")]
	internal sealed class MyForms
	{
		public AboutBox1 m_AboutBox1;

		public CustomerLoaderMapper m_CustomerLoaderMapper;

		public DataDeleteUtility m_DataDeleteUtility;

		public Form1 m_Form1;

		public frm543PayTransReport m_frm543PayTransReport;

		public frmAccountHelp m_frmAccountHelp;

		public frmAccountLedger m_frmAccountLedger;

		public frmAddBatchDetail m_frmAddBatchDetail;

		public frmAddConfigValue m_frmAddConfigValue;

		public frmAddDisplayGroup m_frmAddDisplayGroup;

		public frmAddItem m_frmAddItem;

		public frmAddLicenseInfo m_frmAddLicenseInfo;

		public frmAddNewCustomerHomeDelivery m_frmAddNewCustomerHomeDelivery;

		public frmAddSupplier m_frmAddSupplier;

		public frmAdjustmentPercentage m_frmAdjustmentPercentage;

		public frmAdjustmentPercentageGRN m_frmAdjustmentPercentageGRN;

		public frmAdjustmentReason m_frmAdjustmentReason;

		public frmAdvanceOrderDetailReport m_frmAdvanceOrderDetailReport;

		public frmAdvanceOrdering m_frmAdvanceOrdering;

		public frmAdvanceOrderReport m_frmAdvanceOrderReport;

		public frmAdvanceOrderScheduleReport m_frmAdvanceOrderScheduleReport;

		public frmAdvanceOrderSummaryReport m_frmAdvanceOrderSummaryReport;

		public frmAgeingPayableReport m_frmAgeingPayableReport;

		public frmAgeingReceivableReport m_frmAgeingReceivableReport;

		public frmAlertRcmsConfigurations m_frmAlertRcmsConfigurations;

		public frmAllowShopToSearchProduct m_frmAllowShopToSearchProduct;

		public frmAlteration m_frmAlteration;

		public frmAPILicense m_frmAPILicense;

		public frmApplyServiceCharges m_frmApplyServiceCharges;

		public frmApprovePO m_frmApprovePO;

		public frmArticleMovementReportMultipleShop m_frmArticleMovementReportMultipleShop;

		public frmArticleMovementReportMultipleShopMC m_frmArticleMovementReportMultipleShopMC;

		public frmArticleMovementReportSingleShop m_frmArticleMovementReportSingleShop;

		public frmAssemblyProductwithBomDetail m_frmAssemblyProductwithBomDetail;

		public frmATSDailyWiseReconciliation m_frmATSDailyWiseReconciliation;

		public frmATSGrdProductExpired m_frmATSGrdProductExpired;

		public frmAtsHourlySalesReport m_frmAtsHourlySalesReport;

		public frmAtsInventorySnapshot m_frmAtsInventorySnapshot;

		public frmAtsInventorySnapshotWithDiscountedPrice m_frmAtsInventorySnapshotWithDiscountedPrice;

		public frmAtsMonthlySalesReport m_frmAtsMonthlySalesReport;

		public frmAtsSalesTrendAnalysis m_frmAtsSalesTrendAnalysis;

		public frmAtsShopInventory m_frmAtsShopInventory;

		public frmAtsShopInventoryExceeding m_frmAtsShopInventoryExceeding;

		public frmAtsTimeWiseShopSalesReport m_frmAtsTimeWiseShopSalesReport;

		public frmAtsWeeklyShopSalesReport m_frmAtsWeeklyShopSalesReport;

		public frmAttributeSelection m_frmAttributeSelection;

		public frmAuditReportRFID m_frmAuditReportRFID;

		public frmAuditSaleCost m_frmAuditSaleCost;

		public frmAutoAssemblyCreation m_frmAutoAssemblyCreation;

		public frmAutoBackup m_frmAutoBackup;

		public frmAutoReorderLevel m_frmAutoReorderLevel;

		public frmAvailabiltyReport m_frmAvailabiltyReport;

		public frmBackupAndDeletionUtility m_frmBackupAndDeletionUtility;

		public frmBarcodePrintTemplate m_frmBarcodePrintTemplate;

		public frmBarcodeTemplate m_frmBarcodeTemplate;

		public frmBatchManagement m_frmBatchManagement;

		public frmBatchRegister m_frmBatchRegister;

		public frmBatchWiseStockreport m_frmBatchWiseStockreport;

		public frmBelowCostSalereport m_frmBelowCostSalereport;

		public frmBlockItemsForSale m_frmBlockItemsForSale;

		public frmBlockMenuItemsForSale m_frmBlockMenuItemsForSale;

		public frmBlockProducts m_frmBlockProducts;

		public frmBlockProductsforPO m_frmBlockProductsforPO;

		public frmBonusPricingTemplate m_frmBonusPricingTemplate;

		public frmBookOrder m_frmBookOrder;

		public frmBuyingPurpose m_frmBuyingPurpose;

		public frmBuyXGetDiscount m_frmBuyXGetDiscount;

		public frmC69AFBRDuplicateInvoice m_frmC69AFBRDuplicateInvoice;

		public frmC69FBRDuplicateInvoice m_frmC69FBRDuplicateInvoice;

		public frmCampaignHistoryReport m_frmCampaignHistoryReport;

		public frmCardApprovalScreen m_frmCardApprovalScreen;

		public frmCardDispatchCategory m_frmCardDispatchCategory;

		public frmCardDispatchReport m_frmCardDispatchReport;

		public frmCardDuplicateHistory m_frmCardDuplicateHistory;

		public frmCardStatusReport m_frmCardStatusReport;

		public frmCardStatusReprotAndAction m_frmCardStatusReprotAndAction;

		public frmCardType m_frmCardType;

		public frmCardwiseCustomerReport m_frmCardwiseCustomerReport;

		public frmCashFlowNotesEntry m_frmCashFlowNotesEntry;

		public frmCashTendered m_frmCashTendered;

		public frmCashToPosDetails m_frmCashToPosDetails;

		public frmChangeAssemblyItems m_frmChangeAssemblyItems;

		public frmChangePassword m_frmChangePassword;

		public frmChangeProductCostPrice m_frmChangeProductCostPrice;

		public frmChangeProductCostPrice11 m_frmChangeProductCostPrice11;

		public frmChangeProductNo m_frmChangeProductNo;

		public frmCheckAutoReplicationLog m_frmCheckAutoReplicationLog;

		public frmCheckGLIntegration m_frmCheckGLIntegration;

		public frmCheckHealth m_frmCheckHealth;

		public frmConfigTables m_frmConfigTables;

		public frmConfigurationTransferUtility m_frmConfigurationTransferUtility;

		public frmConfigureAttributeCriteria m_frmConfigureAttributeCriteria;

		public frmConfigureLineItem m_frmConfigureLineItem;

		public frmConfirmation m_frmConfirmation;

		public frmConsolidate m_frmConsolidate;

		public frmContactInfoWalkInCustomer m_frmContactInfoWalkInCustomer;

		public frmCostPriceHistory m_frmCostPriceHistory;

		public frmCostPriceUpdate m_frmCostPriceUpdate;

		public frmCoupanPointDiscount m_frmCoupanPointDiscount;

		public frmCouponPopUp m_frmCouponPopUp;

		public frmCouponStatusReport m_frmCouponStatusReport;

		public frmCRDetail m_frmCRDetail;

		public frmCreditCardInfo m_frmCreditCardInfo;

		public frmCreditCardSalesReport m_frmCreditCardSalesReport;

		public frmCrpProductAudit m_frmCrpProductAudit;

		public frmCrptMemberClubList m_frmCrptMemberClubList;

		public frmCtrlScaneNonPaymentBill m_frmCtrlScaneNonPaymentBill;

		public frmCustomerAccountClosing m_frmCustomerAccountClosing;

		public frmCustomerCardActivation m_frmCustomerCardActivation;

		public frmCustomerClaims m_frmCustomerClaims;

		public frmCustomerComent m_frmCustomerComent;

		public frmCustomerComplaint m_frmCustomerComplaint;

		public frmCustomerComplaintHelpKeys m_frmCustomerComplaintHelpKeys;

		public frmCustomerComplaintRpt m_frmCustomerComplaintRpt;

		public frmCustomerEmployee m_frmCustomerEmployee;

		public frmCustomerFeedbackReport m_frmCustomerFeedbackReport;

		public frmCustomerFeedbackSummaryReport m_frmCustomerFeedbackSummaryReport;

		public frmCustomerGroupType m_frmCustomerGroupType;

		public frmCustomerHelp m_frmCustomerHelp;

		public frmCustomerInfo m_frmCustomerInfo;

		public frmCustomerLoader m_frmCustomerLoader;

		public frmCustomerMesseging m_frmCustomerMesseging;

		public frmCustomerOrderConfiguration m_frmCustomerOrderConfiguration;

		public frmCustomerPayment m_frmCustomerPayment;

		public frmCustomerQtybasedDisc m_frmCustomerQtybasedDisc;

		public frmCustomerReceipt m_frmCustomerReceipt;

		public frmCustomerSaleSummary m_frmCustomerSaleSummary;

		public frmCustomerSKUCode m_frmCustomerSKUCode;

		public frmCustomerType m_frmCustomerType;

		public frmCustomerTypeUpgradeExport m_frmCustomerTypeUpgradeExport;

		public frmCustomizeExportToCSV m_frmCustomizeExportToCSV;

		public frmCustomizeformControls m_frmCustomizeformControls;

		public frmCustomReceiptDesigner m_frmCustomReceiptDesigner;

		public frmCustPointsEarnedRedeemdRpt m_frmCustPointsEarnedRedeemdRpt;

		public frmCustReportRemainingBalance m_frmCustReportRemainingBalance;

		public frmCutPieceDiscount m_frmCutPieceDiscount;

		public frmCutSizeReport m_frmCutSizeReport;

		public frmDailyCashPositionReport m_frmDailyCashPositionReport;

		public frmDailyProductionReport m_frmDailyProductionReport;

		public frmDailyProductionReportCustomize m_frmDailyProductionReportCustomize;

		public frmDailyZReport m_frmDailyZReport;

		public frmDashBoardConfiguration m_frmDashBoardConfiguration;

		public frmDataAuditReport m_frmDataAuditReport;

		public frmDataCompletionForHO m_frmDataCompletionForHO;

		public frmDataTransferThroughCD m_frmDataTransferThroughCD;

		public frmDateWiseCustomerReceiptReport m_frmDateWiseCustomerReceiptReport;

		public frmDateWiseSupplierPaymentReport m_frmDateWiseSupplierPaymentReport;

		public frmDaySummaryReport m_frmDaySummaryReport;

		public frmDaywiseBankSummaryreport m_frmDaywiseBankSummaryreport;

		public frmDBBackup m_frmDBBackup;

		public frmDefAccountHeads m_frmDefAccountHeads;

		public frmDefAdditionalAttributes m_frmDefAdditionalAttributes;

		public frmDefAquireType m_frmDefAquireType;

		public frmDefArea m_frmDefArea;

		public frmDefAttrValues m_frmDefAttrValues;

		public frmDefBusDriver m_frmDefBusDriver;

		public frmDefCalendarSeason m_frmDefCalendarSeason;

		public frmDefCategory m_frmDefCategory;

		public frmDefCity m_frmDefCity;

		public frmDefCombinitions m_frmDefCombinitions;

		public frmDefCreditCard m_frmDefCreditCard;

		public frmDefCurrencyRates m_frmDefCurrencyRates;

		public frmDefCustomerPrices m_frmDefCustomerPrices;

		public frmDefDeliveryMan m_frmDefDeliveryMan;

		public frmDefDeptJobs m_frmDefDeptJobs;

		public frmDefDeptUsers m_frmDefDeptUsers;

		public frmDefDoctors m_frmDefDoctors;

		public frmDefEmployeeType m_frmDefEmployeeType;

		public frmDefItemModifiers m_frmDefItemModifiers;

		public frmDefJobTemplates m_frmDefJobTemplates;

		public frmDefKDS m_frmDefKDS;

		public frmDefKitchens m_frmDefKitchens;

		public frmDefLineItem m_frmDefLineItem;

		public frmDefLocation m_frmDefLocation;

		public frmDefMembershipCard m_frmDefMembershipCard;

		public frmDefMultiCurrency m_frmDefMultiCurrency;

		public frmDefOperators m_frmDefOperators;

		public frmDefPatients m_frmDefPatients;

		public frmDefProdcutVariable3 m_frmDefProdcutVariable3;

		public frmDefProduct m_frmDefProduct;

		public frmDefProductGroups m_frmDefProductGroups;

		public frmDefProductionDepts m_frmDefProductionDepts;

		public frmDefProductionLines m_frmDefProductionLines;

		public frmDefProductionWastageType m_frmDefProductionWastageType;

		public frmDefProductVariable2 m_frmDefProductVariable2;

		public frmDefProductVariable4 m_frmDefProductVariable4;

		public frmDefProductVariable5 m_frmDefProductVariable5;

		public frmDefRegisterTransport m_frmDefRegisterTransport;

		public frmDefReportAlerts m_frmDefReportAlerts;

		public frmDefSecurityGroup m_frmDefSecurityGroup;

		public frmDefSecurityUser m_frmDefSecurityUser;

		public frmDefShop m_frmDefShop;

		public frmDefShopDepartments m_frmDefShopDepartments;

		public frmDefShopPrices m_frmDefShopPrices;

		public frmDefShopRegion m_frmDefShopRegion;

		public frmDefSizes m_frmDefSizes;

		public frmDefSubCategory m_frmDefSubCategory;

		public frmDefSupplier m_frmDefSupplier;

		public frmDefTemplate m_frmDefTemplate;

		public frmDefTourCommission m_frmDefTourCommission;

		public frmDefTourCompany m_frmDefTourCompany;

		public frmDefTourguide m_frmDefTourguide;

		public frmDefTourLeader m_frmDefTourLeader;

		public frmDefUnit m_frmDefUnit;

		public frmDefWorkOrderSequenceTemplate m_frmDefWorkOrderSequenceTemplate;

		public frmDeletedSaleItemsReport m_frmDeletedSaleItemsReport;

		public frmDeleteTransactions m_frmDeleteTransactions;

		public frmDepartmentWiseSaleReport m_frmDepartmentWiseSaleReport;

		public frmDeploymentCheckList m_frmDeploymentCheckList;

		public frmDesigner m_frmDesigner;

		public frmDialPad m_frmDialPad;

		public frmDiscountCoupon m_frmDiscountCoupon;

		public frmDiscountPopup m_frmDiscountPopup;

		public frmDiscounts m_frmDiscounts;

		public frmDiscPOSPopUp m_frmDiscPOSPopUp;

		public frmDispatchAdvanceOrder m_frmDispatchAdvanceOrder;

		public frmDispatchManagment m_frmDispatchManagment;

		public frmDoctorQuick m_frmDoctorQuick;

		public frmDuplicateCardInfo m_frmDuplicateCardInfo;

		public frmDuplicateDisplay m_frmDuplicateDisplay;

		public frmDuplicateProducts m_frmDuplicateProducts;

		public frmEmail m_frmEmail;

		public frmEmployeeAttendence m_frmEmployeeAttendence;

		public frmEmployeeHelp m_frmEmployeeHelp;

		public frmEmployeeSwapCard m_frmEmployeeSwapCard;

		public frmEmptyProducts m_frmEmptyProducts;

		public frmExcessPOReport m_frmExcessPOReport;

		public frmExportCustomerInfo m_frmExportCustomerInfo;

		public frmExportDataToThrdParty m_frmExportDataToThrdParty;

		public frmExportProdForLoader m_frmExportProdForLoader;

		public frmFBRSalesSyncStatusReport m_frmFBRSalesSyncStatusReport;

		public frmFileConvertor m_frmFileConvertor;

		public frmFindSSBErrors m_frmFindSSBErrors;

		public frmFinjaCardParsing m_frmFinjaCardParsing;

		public frmFinjaSapphireStatementReport m_frmFinjaSapphireStatementReport;

		public frmFOLineItemConfig m_frmFOLineItemConfig;

		public frmFormatGridControl m_frmFormatGridControl;

		public frmFreeLancerPerformanceReport m_frmFreeLancerPerformanceReport;

		public frmFTPFolders m_frmFTPFolders;

		public frmGenerateXReport m_frmGenerateXReport;

		public frmGftCardTransactionDetail m_frmGftCardTransactionDetail;

		public frmGiftCardDistribution m_frmGiftCardDistribution;

		public frmGiftCardGeneration m_frmGiftCardGeneration;

		public frmGiftCardLiabilityReport m_frmGiftCardLiabilityReport;

		public frmGiftCardSaleReport m_frmGiftCardSaleReport;

		public frmGLAccountsConfig m_frmGLAccountsConfig;

		public frmGoodsTransferToDept m_frmGoodsTransferToDept;

		public frmGrdRptBinCard m_frmGrdRptBinCard;

		public frmGrdRptBinCardProduction m_frmGrdRptBinCardProduction;

		public frmGrdRptControlDrug m_frmGrdRptControlDrug;

		public frmGrdRptPoBalance m_frmGrdRptPoBalance;

		public frmGridFormating m_frmGridFormating;

		public frmGridTemplateSettings m_frmGridTemplateSettings;

		public frmGRN m_frmGRN;

		public frmGrnAndSaleHistory m_frmGrnAndSaleHistory;

		public frmGRNHelpKeys m_frmGRNHelpKeys;

		public frmGRNMatrix m_frmGRNMatrix;

		public frmGRNPosting m_frmGRNPosting;

		public frmGrossMarginReport m_frmGrossMarginReport;

		public frmGroupLineItemRights m_frmGroupLineItemRights;

		public FrmGroupRights m_FrmGroupRights;

		public frmGST03 m_frmGST03;

		public frmHelp m_frmHelp;

		public frmHelpAddNewCustomer m_frmHelpAddNewCustomer;

		public frmHelpDefNewTourCompany m_frmHelpDefNewTourCompany;

		public frmHelpDefNewTourDriver m_frmHelpDefNewTourDriver;

		public frmHelpDefNewTourGuide m_frmHelpDefNewTourGuide;

		public frmHelpDefNewTourLeader m_frmHelpDefNewTourLeader;

		public frmHelpDefNewTourTransport m_frmHelpDefNewTourTransport;

		public frmHelpDownload m_frmHelpDownload;

		public frmHMSSales m_frmHMSSales;

		public frmHoldProduct m_frmHoldProduct;

		public frmHoldProductReport m_frmHoldProductReport;

		public frmHomeDeliverySalesPopUp m_frmHomeDeliverySalesPopUp;

		public frmHScodemapping m_frmHScodemapping;

		public frmImageViewer m_frmImageViewer;

		public frmImportDiscountConfigurations m_frmImportDiscountConfigurations;

		public frmImportExportConfiguration m_frmImportExportConfiguration;

		public frmInputBox m_frmInputBox;

		public frmInputRedemptionPassword m_frmInputRedemptionPassword;

		public frmInstanceMenu m_frmInstanceMenu;

		public frmIntegrationLogReport m_frmIntegrationLogReport;

		public frmInventoryAdjustment m_frmInventoryAdjustment;

		public frmInventoryAgeingReport m_frmInventoryAgeingReport;

		public frmInventoryAgeingReport_SaleBased m_frmInventoryAgeingReport_SaleBased;

		public frmInventoryAverageCostReport m_frmInventoryAverageCostReport;

		public frmInventoryLevelTemplate m_frmInventoryLevelTemplate;

		public frmInventoryMappingReport m_frmInventoryMappingReport;

		public frmInventoryMatrixSnapshot m_frmInventoryMatrixSnapshot;

		public frmInventoryViewer m_frmInventoryViewer;

		public frmInvoiceHelp m_frmInvoiceHelp;

		public frmInvoiceReports m_frmInvoiceReports;

		public frmItemQtyModification m_frmItemQtyModification;

		public frmIvoicePageSettings m_frmIvoicePageSettings;

		public frmKIOSK m_frmKIOSK;

		public frmKitchenDisplay m_frmKitchenDisplay;

		public frmLangScript m_frmLangScript;

		public frmLanguageTranslater m_frmLanguageTranslater;

		public frmLaywaymgmt m_frmLaywaymgmt;

		public frmLearn m_frmLearn;

		public frmListBoxFilter m_frmListBoxFilter;

		public frmLNIntegrationLogReport m_frmLNIntegrationLogReport;

		public frmLoadingform m_frmLoadingform;

		public frmLocationMapping m_frmLocationMapping;

		public frmLocationMappingPopup m_frmLocationMappingPopup;

		public frmLogin m_frmLogin;

		public frmLogisticPartner m_frmLogisticPartner;

		public frmLogViewer m_frmLogViewer;

		public frmLostInTransit m_frmLostInTransit;

		public frmLoyaltyClubSaleReport m_frmLoyaltyClubSaleReport;

		public frmLoyaltyClubThresholdConfigurations m_frmLoyaltyClubThresholdConfigurations;

		public frmManageVendorCost m_frmManageVendorCost;

		public frmManufacturedBy m_frmManufacturedBy;

		public frmMasterSTROneToOne m_frmMasterSTROneToOne;

		public frmMasterSTRView m_frmMasterSTRView;

		public frmMasterSTRViewDetail m_frmMasterSTRViewDetail;

		public frmMaterialIssuance m_frmMaterialIssuance;

		public frmMaterialReturn m_frmMaterialReturn;

		public frmMemberAddressBlockage m_frmMemberAddressBlockage;

		public frmMemberCamplaintHistory m_frmMemberCamplaintHistory;

		public frmMemberConfiguration m_frmMemberConfiguration;

		public frmMemberPointsBalance m_frmMemberPointsBalance;

		public frmMemberpointValueAdjustment m_frmMemberpointValueAdjustment;

		public frmMemberReport m_frmMemberReport;

		public frmMemberSaleWithPointDetailReport m_frmMemberSaleWithPointDetailReport;

		public frmMembershipCardPrinting m_frmMembershipCardPrinting;

		public frmMembershipLetters m_frmMembershipLetters;

		public frmMembershipPolicy m_frmMembershipPolicy;

		public frmMemberTransactionHistoryReport m_frmMemberTransactionHistoryReport;

		public frmMemberTypeUpgradationUtility m_frmMemberTypeUpgradationUtility;

		public frmMemberWelcome m_frmMemberWelcome;

		public frmMenu m_frmMenu;

		public frmMeterReport m_frmMeterReport;

		public frmMissedSales m_frmMissedSales;

		public frmMobilePayment m_frmMobilePayment;

		public frmMobileSecurityCode m_frmMobileSecurityCode;

		public frmMobileSecurityOverrideHistory m_frmMobileSecurityOverrideHistory;

		public frmMonthlySalesAndStock m_frmMonthlySalesAndStock;

		public frmMOQ m_frmMOQ;

		public frmMultiPaymentOptionsPOS m_frmMultiPaymentOptionsPOS;

		public frmMultiTierDiscount m_frmMultiTierDiscount;

		public frmNestedBarcodeLoader m_frmNestedBarcodeLoader;

		public frmNewReleaseVersion m_frmNewReleaseVersion;

		public frmNonPaymentTill m_frmNonPaymentTill;

		public frmOffilePosConfiguration m_frmOffilePosConfiguration;

		public frmOfflineSalesTransferSchedule m_frmOfflineSalesTransferSchedule;

		public frmOneLoadSalesReport m_frmOneLoadSalesReport;

		public frmOnlineItemsStockReport m_frmOnlineItemsStockReport;

		public frmOnlineStore m_frmOnlineStore;

		public frmOpeningStock m_frmOpeningStock;

		public frmOperatorPayables m_frmOperatorPayables;

		public frmOracleIntegration m_frmOracleIntegration;

		public frmOrderAnalysisReport m_frmOrderAnalysisReport;

		public frmOrderDay m_frmOrderDay;

		public frmOrderType m_frmOrderType;

		public frmOverrideLogin m_frmOverrideLogin;

		public frmOverRidePinCode m_frmOverRidePinCode;

		public frmOverrightGLConfiguration m_frmOverrightGLConfiguration;

		public frmPartialSchema m_frmPartialSchema;

		public frmPassword m_frmPassword;

		public frmPatientQuick m_frmPatientQuick;

		public frmPaymentThrough543Pay m_frmPaymentThrough543Pay;

		public frmPaymentThroughAlifPay m_frmPaymentThroughAlifPay;

		public frmPaymetOptions m_frmPaymetOptions;

		public frmPendingSTRs m_frmPendingSTRs;

		public frmPeriodicSalesReportWithTax m_frmPeriodicSalesReportWithTax;

		public frmPhysicalAduitReport m_frmPhysicalAduitReport;

		public frmPhysicalAudit m_frmPhysicalAudit;

		public frmPhysicalAuditReversal m_frmPhysicalAuditReversal;

		public frmPhysicalAuditSearch m_frmPhysicalAuditSearch;

		public frmPhysicalAuditSession m_frmPhysicalAuditSession;

		public frmPOBudgetLimit m_frmPOBudgetLimit;

		public frmPODetailPopup m_frmPODetailPopup;

		public frmPoIntransit m_frmPoIntransit;

		public frmPointRedemption m_frmPointRedemption;

		public frmPoisonWholeSalesBook m_frmPoisonWholeSalesBook;

		public frmPOMatrix m_frmPOMatrix;

		public frmPOS m_frmPOS;

		public frmPOSCashFlow m_frmPOSCashFlow;

		public frmPOSCashManagement m_frmPOSCashManagement;

		public frmPOSdetail m_frmPOSdetail;

		public frmPOSLogin m_frmPOSLogin;

		public frmPOSProductCodeHelp m_frmPOSProductCodeHelp;

		public frmPostDatedEnteries m_frmPostDatedEnteries;

		public frmPoTemplate m_frmPoTemplate;

		public frmPOValidityDays m_frmPOValidityDays;

		public frmPracticeSystem m_frmPracticeSystem;

		public frmPrepareDBforSSBServer m_frmPrepareDBforSSBServer;

		public frmPrintStrs m_frmPrintStrs;

		public frmPrivilegedCustomer m_frmPrivilegedCustomer;

		public frmProcessingWebstoreSales m_frmProcessingWebstoreSales;

		public frmProcessRequisitionReq m_frmProcessRequisitionReq;

		public frmProductAssemblyCreationDismantling m_frmProductAssemblyCreationDismantling;

		public frmProductBarcodeReport m_frmProductBarcodeReport;

		public frmProductBarcodes m_frmProductBarcodes;

		public frmProductCodeHelp m_frmProductCodeHelp;

		public frmProductCombosHelp m_frmProductCombosHelp;

		public frmProductCostSheet m_frmProductCostSheet;

		public frmProductDefinationKeysHelp m_frmProductDefinationKeysHelp;

		public frmProductDetail m_frmProductDetail;

		public frmProductGrouping m_frmProductGrouping;

		public frmProductInventoryLevelAndBlock m_frmProductInventoryLevelAndBlock;

		public frmProductionSystemConfiguration m_frmProductionSystemConfiguration;

		public frmProductLoader m_frmProductLoader;

		public frmProductLoaderAttributes m_frmProductLoaderAttributes;

		public frmProductLoder_Medicine m_frmProductLoder_Medicine;

		public frmProductNameDialog m_frmProductNameDialog;

		public frmProductPurchaseHistory m_frmProductPurchaseHistory;

		public frmProductRegisteration m_frmProductRegisteration;

		public frmProductRetailPriceChange m_frmProductRetailPriceChange;

		public frmProductSalesPurchaseHistory m_frmProductSalesPurchaseHistory;

		public frmProductsShifting m_frmProductsShifting;

		public frmProductSubscriptionExpiry m_frmProductSubscriptionExpiry;

		public frmProductTemplateHelp m_frmProductTemplateHelp;

		public frmProductTemplates m_frmProductTemplates;

		public frmProductVariable1 m_frmProductVariable1;

		public frmProductWiseSalesProfitMargin m_frmProductWiseSalesProfitMargin;

		public frmProductWiseSalesProfitMarginMC m_frmProductWiseSalesProfitMarginMC;

		public frmProgressbar m_frmProgressbar;

		public frmPromoPoints m_frmPromoPoints;

		public frmPruchasePriceHistory m_frmPruchasePriceHistory;

		public frmPurchaseOrder m_frmPurchaseOrder;

		public frmPurchaseReportwithPreviousCostPrice m_frmPurchaseReportwithPreviousCostPrice;

		public frmPurchaseReturn m_frmPurchaseReturn;

		public frmPurchaseReturnMatrix m_frmPurchaseReturnMatrix;

		public frmPurchaseReturnReport m_frmPurchaseReturnReport;

		public frmPurchaseTalkTimeVoucher m_frmPurchaseTalkTimeVoucher;

		public frmPurchaseType m_frmPurchaseType;

		public frmQtyChangeRefund m_frmQtyChangeRefund;

		public frmQtyDiscDetailPopup m_frmQtyDiscDetailPopup;

		public frmRdlcViewer m_frmRdlcViewer;

		public frmReceiptsWithFBRInfo m_frmReceiptsWithFBRInfo;

		public frmRecentlyChangedPrices m_frmRecentlyChangedPrices;

		public frmRefundProducts m_frmRefundProducts;

		public frmRegionWiseDefltSupp m_frmRegionWiseDefltSupp;

		public frmRegisterNewClient m_frmRegisterNewClient;

		public frmRegisterProduct m_frmRegisterProduct;

		public frmRegisterTour m_frmRegisterTour;

		public frmReindex m_frmReindex;

		public frmReleaseUpdate m_frmReleaseUpdate;

		public frmReplication m_frmReplication;

		public frmReplicationLog m_frmReplicationLog;

		public frmReplicationReport m_frmReplicationReport;

		public frmReportAlertsHelp m_frmReportAlertsHelp;

		public frmReportTemplate m_frmReportTemplate;

		public frmRequisitionDetailPopup m_frmRequisitionDetailPopup;

		public frmRequisitionRequest m_frmRequisitionRequest;

		public frmReserveTable m_frmReserveTable;

		public frmRestaurantConfig m_frmRestaurantConfig;

		public frmRestaurantDashboard m_frmRestaurantDashboard;

		public frmRestaurantOrderTracking m_frmRestaurantOrderTracking;

		public frmRestaurantSalesReport m_frmRestaurantSalesReport;

		public frmRestaurantSplitBill m_frmRestaurantSplitBill;

		public frmRetailTourismInformation m_frmRetailTourismInformation;

		public frmRetailTourismNationWiseReport m_frmRetailTourismNationWiseReport;

		public frmReturnReasons m_frmReturnReasons;

		public frmReviewRequisitions m_frmReviewRequisitions;

		public frmRewardPromoPoints m_frmRewardPromoPoints;

		public frmRFIDControl m_frmRFIDControl;

		public frmRFIDMapping m_frmRFIDMapping;

		public frmRFIDTrackingReport m_frmRFIDTrackingReport;

		public frmRPO m_frmRPO;

		public frmRPOReport m_frmRPOReport;

		public frmRptAreaDetail m_frmRptAreaDetail;

		public frmRptAreaWiseSale m_frmRptAreaWiseSale;

		public frmRptAreaWiseStock m_frmRptAreaWiseStock;

		public frmRptBlockProducts m_frmRptBlockProducts;

		public frmRptCustomerProfile m_frmRptCustomerProfile;

		public frmRptCustomerProfitability m_frmRptCustomerProfitability;

		public frmrptEmployeeAttendance m_frmrptEmployeeAttendance;

		public frmRptEnhancedPOSCashDifference m_frmRptEnhancedPOSCashDifference;

		public frmrptGMROI m_frmrptGMROI;

		public frmRptGrnDateWiseReport m_frmRptGrnDateWiseReport;

		public frmRptGrnDateWiseReportMC m_frmRptGrnDateWiseReportMC;

		public frmRptGrnReport m_frmRptGrnReport;

		public frmRptInTransitStock m_frmRptInTransitStock;

		public frmRptPOSCashDifference m_frmRptPOSCashDifference;

		public frmRptPurchaseDetail m_frmRptPurchaseDetail;

		public frmRptPurchaseOrderDetail m_frmRptPurchaseOrderDetail;

		public frmRptStockMasterReportForMultiStore m_frmRptStockMasterReportForMultiStore;

		public frmRptSTRDetail m_frmRptSTRDetail;

		public frmRptSTRRequestDetail m_frmRptSTRRequestDetail;

		public frmSaleAndReturn m_frmSaleAndReturn;

		public frmSaleAndReturnHistory m_frmSaleAndReturnHistory;

		public frmSaleAndReturnKeysHelp m_frmSaleAndReturnKeysHelp;

		public frmSaleAndStockReport m_frmSaleAndStockReport;

		public frmSaleByCampaign m_frmSaleByCampaign;

		public frmSaleCompletePopup m_frmSaleCompletePopup;

		public frmSaleCriteria m_frmSaleCriteria;

		public frmSaleReason m_frmSaleReason;

		public frmSaleReturnNumber m_frmSaleReturnNumber;

		public frmSalesAdvanceOrderGridBaseReport m_frmSalesAdvanceOrderGridBaseReport;

		public frmSalesAnalysisReport m_frmSalesAnalysisReport;

		public frmSalesAuditReport m_frmSalesAuditReport;

		public frmsalesByCompanyMonthly m_frmsalesByCompanyMonthly;

		public frmSalesByTourArrival m_frmSalesByTourArrival;

		public frmSalesExporter m_frmSalesExporter;

		public frmSalesPersonCommission m_frmSalesPersonCommission;

		public frmSalesPersonCommissionReport m_frmSalesPersonCommissionReport;

		public frmSalespersonCommissionSlab m_frmSalespersonCommissionSlab;

		public frmSalespersonPayment m_frmSalespersonPayment;

		public frmSalesStatus m_frmSalesStatus;

		public frmSalesTransfer m_frmSalesTransfer;

		public frmSAPIntegration m_frmSAPIntegration;

		public frmScreenLock m_frmScreenLock;

		public frmSearchProduct m_frmSearchProduct;

		public frmSearchReceiptPopup m_frmSearchReceiptPopup;

		public frmSearchXMLFile m_frmSearchXMLFile;

		public frmSelectShopDialogBox m_frmSelectShopDialogBox;

		public frmSendEmail m_frmSendEmail;

		public frmSerializedInventory m_frmSerializedInventory;

		public frmSessionAdjustment m_frmSessionAdjustment;

		public frmSessionOperations m_frmSessionOperations;

		public frmSetCommisions m_frmSetCommisions;

		public frmSetIdentityValue m_frmSetIdentityValue;

		public frmSetItemAverageCostPrice m_frmSetItemAverageCostPrice;

		public frmSetProductStatus m_frmSetProductStatus;

		public frmSetupOnlineStore m_frmSetupOnlineStore;

		public frmShopAccountClosing m_frmShopAccountClosing;

		public frmShopAccountingTransaction m_frmShopAccountingTransaction;

		public frmShopAuditing m_frmShopAuditing;

		public frmShopBankDepositReport m_frmShopBankDepositReport;

		public frmShopBasedOrderReport m_frmShopBasedOrderReport;

		public frmShopCashManagment m_frmShopCashManagment;

		public frmShopContactNumbers m_frmShopContactNumbers;

		public frmShopCreditCardBankReport m_frmShopCreditCardBankReport;

		public frmShopCreditCardBankReportA m_frmShopCreditCardBankReportA;

		public frmShopDailyPOSClosing m_frmShopDailyPOSClosing;

		public frmShopDeviceConfig m_frmShopDeviceConfig;

		public frmShopExpenseReport m_frmShopExpenseReport;

		public frmShopifyDataValidation m_frmShopifyDataValidation;

		public frmShopInventoryAudit m_frmShopInventoryAudit;

		public frmShopInventoryMatrix m_frmShopInventoryMatrix;

		public frmShopMapping m_frmShopMapping;

		public frmShopMessages m_frmShopMessages;

		public frmShopOpenningBalanceForCreditCardAndFrenchise m_frmShopOpenningBalanceForCreditCardAndFrenchise;

		public frmShopPriorityTemplate m_frmShopPriorityTemplate;

		public frmShopReIndex m_frmShopReIndex;

		public frmShopReplicationStatusReport m_frmShopReplicationStatusReport;

		public frmShopSalesTaxReport m_frmShopSalesTaxReport;

		public frmShopSalesTaxReportA m_frmShopSalesTaxReportA;

		public frmShopSalewithPointsSystem m_frmShopSalewithPointsSystem;

		public frmShopSelectionHelp m_frmShopSelectionHelp;

		public frmShopStockAudit m_frmShopStockAudit;

		public frmShopSTRrequest m_frmShopSTRrequest;

		public frmShopVoucherGeneration m_frmShopVoucherGeneration;

		public frmShopWastage m_frmShopWastage;

		public frmShowDetail m_frmShowDetail;

		public frmShowLastFileNumReport m_frmShowLastFileNumReport;

		public frmShowLoginMessages m_frmShowLoginMessages;

		public frmShowTempPOs m_frmShowTempPOs;

		public frmShowVoucherHelp m_frmShowVoucherHelp;

		public frmSkimCashPopUp m_frmSkimCashPopUp;

		public frmSkimmedCashDetails m_frmSkimmedCashDetails;

		public frmSkipLimitOfCustomerAdvOrder m_frmSkipLimitOfCustomerAdvOrder;

		public frmSKUWisePOCancellation m_frmSKUWisePOCancellation;

		public frmSMSCheckHealth m_frmSMSCheckHealth;

		public frmSMSConfiguration m_frmSMSConfiguration;

		public frmSMSConfigurationHelp m_frmSMSConfigurationHelp;

		public frmSpecialOrder m_frmSpecialOrder;

		public frmSpecialOrderDialog m_frmSpecialOrderDialog;

		public frmSpecialOrderSalesReport m_frmSpecialOrderSalesReport;

		public frmStockShuffeling m_frmStockShuffeling;

		public frmStockTransferReportForShops m_frmStockTransferReportForShops;

		public frmSTRBeforeGeneration m_frmSTRBeforeGeneration;

		public frmSTRByInvLevel m_frmSTRByInvLevel;

		public frmStrBySales m_frmStrBySales;

		public frmSTRHelp m_frmSTRHelp;

		public frmSTRLoaderByGRN m_frmSTRLoaderByGRN;

		public frmSTROneToMany m_frmSTROneToMany;

		public frmSTRProcess m_frmSTRProcess;

		public frmSTRProcess_1 m_frmSTRProcess_1;

		public frmSTRRequestReport m_frmSTRRequestReport;

		public frmSTRSeasonEnd m_frmSTRSeasonEnd;

		public frmSTRShopRequestLoader m_frmSTRShopRequestLoader;

		public frmSTRTemplate m_frmSTRTemplate;

		public frmSuppAccountClosing m_frmSuppAccountClosing;

		public frmSupplierAccountMapping m_frmSupplierAccountMapping;

		public frmSupplierDeliveryPerformance m_frmSupplierDeliveryPerformance;

		public frmSupplierLoader m_frmSupplierLoader;

		public frmSupplierPayments m_frmSupplierPayments;

		public frmSwitchSalespersons m_frmSwitchSalespersons;

		public frmSychData m_frmSychData;

		public frmSychDataAtHO m_frmSychDataAtHO;

		public frmSychDataAtHOWCF m_frmSychDataAtHOWCF;

		public frmSychDataFtp m_frmSychDataFtp;

		public frmSychDataWCF m_frmSychDataWCF;

		public frmSyncTourGuide m_frmSyncTourGuide;

		public frmSysConfigReport m_frmSysConfigReport;

		public frmSystemConfiguration m_frmSystemConfiguration;

		public frmTablesHelp m_frmTablesHelp;

		public frmTaxCodes m_frmTaxCodes;

		public frmTaxReport m_frmTaxReport;

		public frmTempPO m_frmTempPO;

		public frmTempPODetail m_frmTempPODetail;

		public frmTenderPOSPopUp m_frmTenderPOSPopUp;

		public frmToolbarCustomization m_frmToolbarCustomization;

		public frmTouchProduct m_frmTouchProduct;

		public frmTourCompanHelp m_frmTourCompanHelp;

		public frmTourDetailReport m_frmTourDetailReport;

		public frmTourDriverHelp m_frmTourDriverHelp;

		public frmTourGuideHelp m_frmTourGuideHelp;

		public frmTourismCompanyCommission m_frmTourismCompanyCommission;

		public frmTourLeaderHelp m_frmTourLeaderHelp;

		public frmTourVehicleHelp m_frmTourVehicleHelp;

		public frmTransferProudctToShop m_frmTransferProudctToShop;

		public frmTransTypePOPUp m_frmTransTypePOPUp;

		public frmUndefinedPrice m_frmUndefinedPrice;

		public frmUnitDiscountPercentage m_frmUnitDiscountPercentage;

		public frmUnitDiscountPopup m_frmUnitDiscountPopup;

		public frmUpdateHomeDeliveryCustomers m_frmUpdateHomeDeliveryCustomers;

		public frmUpdatePrices m_frmUpdatePrices;

		public frmUpdateProductAttributes m_frmUpdateProductAttributes;

		public frmUpdateProductInformation m_frmUpdateProductInformation;

		public frmUserPrice m_frmUserPrice;

		public frmUserRights m_frmUserRights;

		public frmUserWisePoApprovalLimit m_frmUserWisePoApprovalLimit;

		public frmValidations m_frmValidations;

		public frmVarifiedDataPOPUP m_frmVarifiedDataPOPUP;

		public frmVendorBatchWiseStockreport m_frmVendorBatchWiseStockreport;

		public frmVerifySTRUtility m_frmVerifySTRUtility;

		public frmVeryFirstClosing m_frmVeryFirstClosing;

		public frmVideoHelp m_frmVideoHelp;

		public frmVideoLink m_frmVideoLink;

		public FrmWaiterSelection m_FrmWaiterSelection;

		public frmWalkinCustomerReport m_frmWalkinCustomerReport;

		public frmWalkinCustomerReportWithContactDetails m_frmWalkinCustomerReportWithContactDetails;

		public frmWareHouseStcokTransferReport m_frmWareHouseStcokTransferReport;

		public frmWarehouseTransfer m_frmWarehouseTransfer;

		public frmWebstoreDataTransfer m_frmWebstoreDataTransfer;

		public frmWebstoreDeployment m_frmWebstoreDeployment;

		public frmWebstoreInitialDataPrepare m_frmWebstoreInitialDataPrepare;

		public frmWebstoreIntegration m_frmWebstoreIntegration;

		public frmWebstoreSaleReport m_frmWebstoreSaleReport;

		public frmWebstoreSales m_frmWebstoreSales;

		public frmWelcome m_frmWelcome;

		public frmWelcomeTrainingMode m_frmWelcomeTrainingMode;

		public frmWithholdingTaxRpt m_frmWithholdingTaxRpt;

		public frmWOInProcessMaterialCost m_frmWOInProcessMaterialCost;

		public frmWorkInProcessValuationReport m_frmWorkInProcessValuationReport;

		public frmWorkOrder m_frmWorkOrder;

		public frmWOStockLevel m_frmWOStockLevel;

		public frmWriteRFIDTags m_frmWriteRFIDTags;

		public fromGroupShopsRights m_fromGroupShopsRights;

		public GridExportSettings m_GridExportSettings;

		public LowPriceProductGeneric m_LowPriceProductGeneric;

		public MDIParent1 m_MDIParent1;

		public NPaymentTill m_NPaymentTill;

		public PopupForFBRSyncIntimation m_PopupForFBRSyncIntimation;

		public ProductLoaderMapper m_ProductLoaderMapper;

		public ReportViewerFor2005 m_ReportViewerFor2005;

		public reportViewerForRdlc m_reportViewerForRdlc;

		public rptCardReconciliationReport m_rptCardReconciliationReport;

		public rptCategoryWiseSalesReport m_rptCategoryWiseSalesReport;

		public rptCGMWorkorder m_rptCGMWorkorder;

		public rptControlDrugReport m_rptControlDrugReport;

		public rptCouponSalesReport m_rptCouponSalesReport;

		public rptCustomerLedger m_rptCustomerLedger;

		public rptDateWiseSupplierPaymentReport m_rptDateWiseSupplierPaymentReport;

		public rptDayWiseRestSaleReport m_rptDayWiseRestSaleReport;

		public rptDayWiseSaleReport m_rptDayWiseSaleReport;

		public rptFranchiseMovementANDAccountReport m_rptFranchiseMovementANDAccountReport;

		public rptFranchiseMovementANDAccountReport_A m_rptFranchiseMovementANDAccountReport_A;

		public rptFranchiseSalesReport m_rptFranchiseSalesReport;

		public rptFranchiseSalesReport_A m_rptFranchiseSalesReport_A;

		public rptFranchiseSalesReport_Special m_rptFranchiseSalesReport_Special;

		public rptFranchiseSalesReport_Special_A m_rptFranchiseSalesReport_Special_A;

		public rptGTNReport m_rptGTNReport;

		public rptMaterialPlanningReport m_rptMaterialPlanningReport;

		public rptMaterialProjectionReport m_rptMaterialProjectionReport;

		public rptMemberListShopWise m_rptMemberListShopWise;

		public rptMemberReceivable m_rptMemberReceivable;

		public rptMemberSaleandReceivable m_rptMemberSaleandReceivable;

		public rptMonthlySaleTrendReport m_rptMonthlySaleTrendReport;

		public rptNetInventoryWorth m_rptNetInventoryWorth;

		public rptPayableProduct m_rptPayableProduct;

		public rptPayablesReport m_rptPayablesReport;

		public rptProductExpiredConsolidated m_rptProductExpiredConsolidated;

		public rptProductModificationReport m_rptProductModificationReport;

		public rptProductPriceChangeReport m_rptProductPriceChangeReport;

		public rptProductPriceChangeReportWithSale m_rptProductPriceChangeReportWithSale;

		public rptProductPriceWithProfitMargin m_rptProductPriceWithProfitMargin;

		public rptProductReportWithAllAttributes m_rptProductReportWithAllAttributes;

		public rptProductRetailPriceReport m_rptProductRetailPriceReport;

		public rptProductSpecificationsReport m_rptProductSpecificationsReport;

		public rptPurchaseAndReturn m_rptPurchaseAndReturn;

		public rptReceivableandPayable m_rptReceivableandPayable;

		public rptRegularCustomer m_rptRegularCustomer;

		public rptReplicationErrorLog m_rptReplicationErrorLog;

		public rptSalePersonWiseCommissionCalculationReport m_rptSalePersonWiseCommissionCalculationReport;

		public rptSalePersonWiseSaleReport m_rptSalePersonWiseSaleReport;

		public rptSalesAndStock m_rptSalesAndStock;

		public rptSalesAndStockReport m_rptSalesAndStockReport;

		public rptSalespersonLedger m_rptSalespersonLedger;

		public rptSalesReportWeekWise m_rptSalesReportWeekWise;

		public rptSaletoStockRatio m_rptSaletoStockRatio;

		public rptSerializedInventoryReport m_rptSerializedInventoryReport;

		public rptShopDayWiseMovement m_rptShopDayWiseMovement;

		public rptShopDayWiseMovementA m_rptShopDayWiseMovementA;

		public rptShopDayWiseMovementWithPriceChange m_rptShopDayWiseMovementWithPriceChange;

		public rptShopHoldInvoicesReport m_rptShopHoldInvoicesReport;

		public rptShopIncomeStatement m_rptShopIncomeStatement;

		public rptShopInterTransferReport m_rptShopInterTransferReport;

		public rptShopNonPaymentReport m_rptShopNonPaymentReport;

		public rptShopReplicationStatus m_rptShopReplicationStatus;

		public rptShopSalePosition m_rptShopSalePosition;

		public rptShopSalesAssemlyReport m_rptShopSalesAssemlyReport;

		public rptShopSalesReport m_rptShopSalesReport;

		public rptShopSalesReportforPharmacy m_rptShopSalesReportforPharmacy;

		public rptShopSalesReportHD m_rptShopSalesReportHD;

		public rptShopSalesReportMC m_rptShopSalesReportMC;

		public rptShopSalesReportMP m_rptShopSalesReportMP;

		public rptShopSalesReportProduction m_rptShopSalesReportProduction;

		public rptShopSalesReportUF m_rptShopSalesReportUF;

		public rptShopWiseSalesReport m_rptShopWiseSalesReport;

		public rptSupplierLedger m_rptSupplierLedger;

		public rptTop100ProductsSalesReport m_rptTop100ProductsSalesReport;

		public rptUpdatedPricelistReport m_rptUpdatedPricelistReport;

		public rptViewer m_rptViewer;

		public rptWorkInProcessQty m_rptWorkInProcessQty;

		public SalesPersonCommission m_SalesPersonCommission;

		public ShopAuditingViewer m_ShopAuditingViewer;

		public SMSProgressBar m_SMSProgressBar;

		public Test m_Test;

		public TransferInvoices m_TransferInvoices;

		public uiCtrlLogin m_uiCtrlLogin;

		[ThreadStatic]
		private static Hashtable m_FormBeingCreated;

		public AboutBox1 AboutBox1
		{
			[DebuggerNonUserCode]
			get
			{
				m_AboutBox1 = Create__Instance__(m_AboutBox1);
				return m_AboutBox1;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_AboutBox1)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_AboutBox1);
				}
			}
		}

		public CustomerLoaderMapper CustomerLoaderMapper
		{
			[DebuggerNonUserCode]
			get
			{
				m_CustomerLoaderMapper = Create__Instance__(m_CustomerLoaderMapper);
				return m_CustomerLoaderMapper;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_CustomerLoaderMapper)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_CustomerLoaderMapper);
				}
			}
		}

		public DataDeleteUtility DataDeleteUtility
		{
			[DebuggerNonUserCode]
			get
			{
				m_DataDeleteUtility = Create__Instance__(m_DataDeleteUtility);
				return m_DataDeleteUtility;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_DataDeleteUtility)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_DataDeleteUtility);
				}
			}
		}

		public Form1 Form1
		{
			[DebuggerNonUserCode]
			get
			{
				m_Form1 = Create__Instance__(m_Form1);
				return m_Form1;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Form1)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Form1);
				}
			}
		}

		public frm543PayTransReport frm543PayTransReport
		{
			[DebuggerNonUserCode]
			get
			{
				m_frm543PayTransReport = Create__Instance__(m_frm543PayTransReport);
				return m_frm543PayTransReport;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frm543PayTransReport)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frm543PayTransReport);
				}
			}
		}

		public frmAccountHelp frmAccountHelp
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmAccountHelp = Create__Instance__(m_frmAccountHelp);
				return m_frmAccountHelp;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmAccountHelp)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmAccountHelp);
				}
			}
		}

		public frmAccountLedger frmAccountLedger
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmAccountLedger = Create__Instance__(m_frmAccountLedger);
				return m_frmAccountLedger;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmAccountLedger)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmAccountLedger);
				}
			}
		}

		public frmAddBatchDetail frmAddBatchDetail
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmAddBatchDetail = Create__Instance__(m_frmAddBatchDetail);
				return m_frmAddBatchDetail;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmAddBatchDetail)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmAddBatchDetail);
				}
			}
		}

		public frmAddConfigValue frmAddConfigValue
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmAddConfigValue = Create__Instance__(m_frmAddConfigValue);
				return m_frmAddConfigValue;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmAddConfigValue)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmAddConfigValue);
				}
			}
		}

		public frmAddDisplayGroup frmAddDisplayGroup
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmAddDisplayGroup = Create__Instance__(m_frmAddDisplayGroup);
				return m_frmAddDisplayGroup;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmAddDisplayGroup)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmAddDisplayGroup);
				}
			}
		}

		public frmAddItem frmAddItem
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmAddItem = Create__Instance__(m_frmAddItem);
				return m_frmAddItem;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmAddItem)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmAddItem);
				}
			}
		}

		public frmAddLicenseInfo frmAddLicenseInfo
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmAddLicenseInfo = Create__Instance__(m_frmAddLicenseInfo);
				return m_frmAddLicenseInfo;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmAddLicenseInfo)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmAddLicenseInfo);
				}
			}
		}

		public frmAddNewCustomerHomeDelivery frmAddNewCustomerHomeDelivery
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmAddNewCustomerHomeDelivery = Create__Instance__(m_frmAddNewCustomerHomeDelivery);
				return m_frmAddNewCustomerHomeDelivery;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmAddNewCustomerHomeDelivery)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmAddNewCustomerHomeDelivery);
				}
			}
		}

		public frmAddSupplier frmAddSupplier
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmAddSupplier = Create__Instance__(m_frmAddSupplier);
				return m_frmAddSupplier;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmAddSupplier)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmAddSupplier);
				}
			}
		}

		public frmAdjustmentPercentage frmAdjustmentPercentage
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmAdjustmentPercentage = Create__Instance__(m_frmAdjustmentPercentage);
				return m_frmAdjustmentPercentage;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmAdjustmentPercentage)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmAdjustmentPercentage);
				}
			}
		}

		public frmAdjustmentPercentageGRN frmAdjustmentPercentageGRN
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmAdjustmentPercentageGRN = Create__Instance__(m_frmAdjustmentPercentageGRN);
				return m_frmAdjustmentPercentageGRN;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmAdjustmentPercentageGRN)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmAdjustmentPercentageGRN);
				}
			}
		}

		public frmAdjustmentReason frmAdjustmentReason
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmAdjustmentReason = Create__Instance__(m_frmAdjustmentReason);
				return m_frmAdjustmentReason;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmAdjustmentReason)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmAdjustmentReason);
				}
			}
		}

		public frmAdvanceOrderDetailReport frmAdvanceOrderDetailReport
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmAdvanceOrderDetailReport = Create__Instance__(m_frmAdvanceOrderDetailReport);
				return m_frmAdvanceOrderDetailReport;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmAdvanceOrderDetailReport)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmAdvanceOrderDetailReport);
				}
			}
		}

		public frmAdvanceOrdering frmAdvanceOrdering
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmAdvanceOrdering = Create__Instance__(m_frmAdvanceOrdering);
				return m_frmAdvanceOrdering;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmAdvanceOrdering)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmAdvanceOrdering);
				}
			}
		}

		public frmAdvanceOrderReport frmAdvanceOrderReport
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmAdvanceOrderReport = Create__Instance__(m_frmAdvanceOrderReport);
				return m_frmAdvanceOrderReport;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmAdvanceOrderReport)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmAdvanceOrderReport);
				}
			}
		}

		public frmAdvanceOrderScheduleReport frmAdvanceOrderScheduleReport
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmAdvanceOrderScheduleReport = Create__Instance__(m_frmAdvanceOrderScheduleReport);
				return m_frmAdvanceOrderScheduleReport;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmAdvanceOrderScheduleReport)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmAdvanceOrderScheduleReport);
				}
			}
		}

		public frmAdvanceOrderSummaryReport frmAdvanceOrderSummaryReport
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmAdvanceOrderSummaryReport = Create__Instance__(m_frmAdvanceOrderSummaryReport);
				return m_frmAdvanceOrderSummaryReport;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmAdvanceOrderSummaryReport)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmAdvanceOrderSummaryReport);
				}
			}
		}

		public frmAgeingPayableReport frmAgeingPayableReport
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmAgeingPayableReport = Create__Instance__(m_frmAgeingPayableReport);
				return m_frmAgeingPayableReport;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmAgeingPayableReport)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmAgeingPayableReport);
				}
			}
		}

		public frmAgeingReceivableReport frmAgeingReceivableReport
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmAgeingReceivableReport = Create__Instance__(m_frmAgeingReceivableReport);
				return m_frmAgeingReceivableReport;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmAgeingReceivableReport)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmAgeingReceivableReport);
				}
			}
		}

		public frmAlertRcmsConfigurations frmAlertRcmsConfigurations
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmAlertRcmsConfigurations = Create__Instance__(m_frmAlertRcmsConfigurations);
				return m_frmAlertRcmsConfigurations;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmAlertRcmsConfigurations)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmAlertRcmsConfigurations);
				}
			}
		}

		public frmAllowShopToSearchProduct frmAllowShopToSearchProduct
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmAllowShopToSearchProduct = Create__Instance__(m_frmAllowShopToSearchProduct);
				return m_frmAllowShopToSearchProduct;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmAllowShopToSearchProduct)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmAllowShopToSearchProduct);
				}
			}
		}

		public frmAlteration frmAlteration
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmAlteration = Create__Instance__(m_frmAlteration);
				return m_frmAlteration;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmAlteration)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmAlteration);
				}
			}
		}

		public frmAPILicense frmAPILicense
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmAPILicense = Create__Instance__(m_frmAPILicense);
				return m_frmAPILicense;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmAPILicense)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmAPILicense);
				}
			}
		}

		public frmApplyServiceCharges frmApplyServiceCharges
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmApplyServiceCharges = Create__Instance__(m_frmApplyServiceCharges);
				return m_frmApplyServiceCharges;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmApplyServiceCharges)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmApplyServiceCharges);
				}
			}
		}

		public frmApprovePO frmApprovePO
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmApprovePO = Create__Instance__(m_frmApprovePO);
				return m_frmApprovePO;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmApprovePO)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmApprovePO);
				}
			}
		}

		public frmArticleMovementReportMultipleShop frmArticleMovementReportMultipleShop
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmArticleMovementReportMultipleShop = Create__Instance__(m_frmArticleMovementReportMultipleShop);
				return m_frmArticleMovementReportMultipleShop;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmArticleMovementReportMultipleShop)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmArticleMovementReportMultipleShop);
				}
			}
		}

		public frmArticleMovementReportMultipleShopMC frmArticleMovementReportMultipleShopMC
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmArticleMovementReportMultipleShopMC = Create__Instance__(m_frmArticleMovementReportMultipleShopMC);
				return m_frmArticleMovementReportMultipleShopMC;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmArticleMovementReportMultipleShopMC)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmArticleMovementReportMultipleShopMC);
				}
			}
		}

		public frmArticleMovementReportSingleShop frmArticleMovementReportSingleShop
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmArticleMovementReportSingleShop = Create__Instance__(m_frmArticleMovementReportSingleShop);
				return m_frmArticleMovementReportSingleShop;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmArticleMovementReportSingleShop)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmArticleMovementReportSingleShop);
				}
			}
		}

		public frmAssemblyProductwithBomDetail frmAssemblyProductwithBomDetail
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmAssemblyProductwithBomDetail = Create__Instance__(m_frmAssemblyProductwithBomDetail);
				return m_frmAssemblyProductwithBomDetail;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmAssemblyProductwithBomDetail)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmAssemblyProductwithBomDetail);
				}
			}
		}

		public frmATSDailyWiseReconciliation frmATSDailyWiseReconciliation
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmATSDailyWiseReconciliation = Create__Instance__(m_frmATSDailyWiseReconciliation);
				return m_frmATSDailyWiseReconciliation;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmATSDailyWiseReconciliation)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmATSDailyWiseReconciliation);
				}
			}
		}

		public frmATSGrdProductExpired frmATSGrdProductExpired
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmATSGrdProductExpired = Create__Instance__(m_frmATSGrdProductExpired);
				return m_frmATSGrdProductExpired;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmATSGrdProductExpired)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmATSGrdProductExpired);
				}
			}
		}

		public frmAtsHourlySalesReport frmAtsHourlySalesReport
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmAtsHourlySalesReport = Create__Instance__(m_frmAtsHourlySalesReport);
				return m_frmAtsHourlySalesReport;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmAtsHourlySalesReport)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmAtsHourlySalesReport);
				}
			}
		}

		public frmAtsInventorySnapshot frmAtsInventorySnapshot
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmAtsInventorySnapshot = Create__Instance__(m_frmAtsInventorySnapshot);
				return m_frmAtsInventorySnapshot;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmAtsInventorySnapshot)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmAtsInventorySnapshot);
				}
			}
		}

		public frmAtsInventorySnapshotWithDiscountedPrice frmAtsInventorySnapshotWithDiscountedPrice
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmAtsInventorySnapshotWithDiscountedPrice = Create__Instance__(m_frmAtsInventorySnapshotWithDiscountedPrice);
				return m_frmAtsInventorySnapshotWithDiscountedPrice;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmAtsInventorySnapshotWithDiscountedPrice)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmAtsInventorySnapshotWithDiscountedPrice);
				}
			}
		}

		public frmAtsMonthlySalesReport frmAtsMonthlySalesReport
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmAtsMonthlySalesReport = Create__Instance__(m_frmAtsMonthlySalesReport);
				return m_frmAtsMonthlySalesReport;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmAtsMonthlySalesReport)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmAtsMonthlySalesReport);
				}
			}
		}

		public frmAtsSalesTrendAnalysis frmAtsSalesTrendAnalysis
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmAtsSalesTrendAnalysis = Create__Instance__(m_frmAtsSalesTrendAnalysis);
				return m_frmAtsSalesTrendAnalysis;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmAtsSalesTrendAnalysis)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmAtsSalesTrendAnalysis);
				}
			}
		}

		public frmAtsShopInventory frmAtsShopInventory
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmAtsShopInventory = Create__Instance__(m_frmAtsShopInventory);
				return m_frmAtsShopInventory;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmAtsShopInventory)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmAtsShopInventory);
				}
			}
		}

		public frmAtsShopInventoryExceeding frmAtsShopInventoryExceeding
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmAtsShopInventoryExceeding = Create__Instance__(m_frmAtsShopInventoryExceeding);
				return m_frmAtsShopInventoryExceeding;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmAtsShopInventoryExceeding)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmAtsShopInventoryExceeding);
				}
			}
		}

		public frmAtsTimeWiseShopSalesReport frmAtsTimeWiseShopSalesReport
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmAtsTimeWiseShopSalesReport = Create__Instance__(m_frmAtsTimeWiseShopSalesReport);
				return m_frmAtsTimeWiseShopSalesReport;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmAtsTimeWiseShopSalesReport)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmAtsTimeWiseShopSalesReport);
				}
			}
		}

		public frmAtsWeeklyShopSalesReport frmAtsWeeklyShopSalesReport
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmAtsWeeklyShopSalesReport = Create__Instance__(m_frmAtsWeeklyShopSalesReport);
				return m_frmAtsWeeklyShopSalesReport;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmAtsWeeklyShopSalesReport)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmAtsWeeklyShopSalesReport);
				}
			}
		}

		public frmAttributeSelection frmAttributeSelection
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmAttributeSelection = Create__Instance__(m_frmAttributeSelection);
				return m_frmAttributeSelection;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmAttributeSelection)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmAttributeSelection);
				}
			}
		}

		public frmAuditReportRFID frmAuditReportRFID
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmAuditReportRFID = Create__Instance__(m_frmAuditReportRFID);
				return m_frmAuditReportRFID;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmAuditReportRFID)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmAuditReportRFID);
				}
			}
		}

		public frmAuditSaleCost frmAuditSaleCost
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmAuditSaleCost = Create__Instance__(m_frmAuditSaleCost);
				return m_frmAuditSaleCost;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmAuditSaleCost)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmAuditSaleCost);
				}
			}
		}

		public frmAutoAssemblyCreation frmAutoAssemblyCreation
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmAutoAssemblyCreation = Create__Instance__(m_frmAutoAssemblyCreation);
				return m_frmAutoAssemblyCreation;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmAutoAssemblyCreation)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmAutoAssemblyCreation);
				}
			}
		}

		public frmAutoBackup frmAutoBackup
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmAutoBackup = Create__Instance__(m_frmAutoBackup);
				return m_frmAutoBackup;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmAutoBackup)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmAutoBackup);
				}
			}
		}

		public frmAutoReorderLevel frmAutoReorderLevel
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmAutoReorderLevel = Create__Instance__(m_frmAutoReorderLevel);
				return m_frmAutoReorderLevel;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmAutoReorderLevel)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmAutoReorderLevel);
				}
			}
		}

		public frmAvailabiltyReport frmAvailabiltyReport
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmAvailabiltyReport = Create__Instance__(m_frmAvailabiltyReport);
				return m_frmAvailabiltyReport;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmAvailabiltyReport)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmAvailabiltyReport);
				}
			}
		}

		public frmBackupAndDeletionUtility frmBackupAndDeletionUtility
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmBackupAndDeletionUtility = Create__Instance__(m_frmBackupAndDeletionUtility);
				return m_frmBackupAndDeletionUtility;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmBackupAndDeletionUtility)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmBackupAndDeletionUtility);
				}
			}
		}

		public frmBarcodePrintTemplate frmBarcodePrintTemplate
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmBarcodePrintTemplate = Create__Instance__(m_frmBarcodePrintTemplate);
				return m_frmBarcodePrintTemplate;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmBarcodePrintTemplate)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmBarcodePrintTemplate);
				}
			}
		}

		public frmBarcodeTemplate frmBarcodeTemplate
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmBarcodeTemplate = Create__Instance__(m_frmBarcodeTemplate);
				return m_frmBarcodeTemplate;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmBarcodeTemplate)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmBarcodeTemplate);
				}
			}
		}

		public frmBatchManagement frmBatchManagement
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmBatchManagement = Create__Instance__(m_frmBatchManagement);
				return m_frmBatchManagement;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmBatchManagement)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmBatchManagement);
				}
			}
		}

		public frmBatchRegister frmBatchRegister
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmBatchRegister = Create__Instance__(m_frmBatchRegister);
				return m_frmBatchRegister;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmBatchRegister)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmBatchRegister);
				}
			}
		}

		public frmBatchWiseStockreport frmBatchWiseStockreport
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmBatchWiseStockreport = Create__Instance__(m_frmBatchWiseStockreport);
				return m_frmBatchWiseStockreport;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmBatchWiseStockreport)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmBatchWiseStockreport);
				}
			}
		}

		public frmBelowCostSalereport frmBelowCostSalereport
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmBelowCostSalereport = Create__Instance__(m_frmBelowCostSalereport);
				return m_frmBelowCostSalereport;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmBelowCostSalereport)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmBelowCostSalereport);
				}
			}
		}

		public frmBlockItemsForSale frmBlockItemsForSale
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmBlockItemsForSale = Create__Instance__(m_frmBlockItemsForSale);
				return m_frmBlockItemsForSale;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmBlockItemsForSale)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmBlockItemsForSale);
				}
			}
		}

		public frmBlockMenuItemsForSale frmBlockMenuItemsForSale
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmBlockMenuItemsForSale = Create__Instance__(m_frmBlockMenuItemsForSale);
				return m_frmBlockMenuItemsForSale;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmBlockMenuItemsForSale)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmBlockMenuItemsForSale);
				}
			}
		}

		public frmBlockProducts frmBlockProducts
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmBlockProducts = Create__Instance__(m_frmBlockProducts);
				return m_frmBlockProducts;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmBlockProducts)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmBlockProducts);
				}
			}
		}

		public frmBlockProductsforPO frmBlockProductsforPO
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmBlockProductsforPO = Create__Instance__(m_frmBlockProductsforPO);
				return m_frmBlockProductsforPO;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmBlockProductsforPO)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmBlockProductsforPO);
				}
			}
		}

		public frmBonusPricingTemplate frmBonusPricingTemplate
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmBonusPricingTemplate = Create__Instance__(m_frmBonusPricingTemplate);
				return m_frmBonusPricingTemplate;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmBonusPricingTemplate)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmBonusPricingTemplate);
				}
			}
		}

		public frmBookOrder frmBookOrder
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmBookOrder = Create__Instance__(m_frmBookOrder);
				return m_frmBookOrder;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmBookOrder)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmBookOrder);
				}
			}
		}

		public frmBuyingPurpose frmBuyingPurpose
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmBuyingPurpose = Create__Instance__(m_frmBuyingPurpose);
				return m_frmBuyingPurpose;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmBuyingPurpose)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmBuyingPurpose);
				}
			}
		}

		public frmBuyXGetDiscount frmBuyXGetDiscount
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmBuyXGetDiscount = Create__Instance__(m_frmBuyXGetDiscount);
				return m_frmBuyXGetDiscount;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmBuyXGetDiscount)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmBuyXGetDiscount);
				}
			}
		}

		public frmC69AFBRDuplicateInvoice frmC69AFBRDuplicateInvoice
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmC69AFBRDuplicateInvoice = Create__Instance__(m_frmC69AFBRDuplicateInvoice);
				return m_frmC69AFBRDuplicateInvoice;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmC69AFBRDuplicateInvoice)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmC69AFBRDuplicateInvoice);
				}
			}
		}

		public frmC69FBRDuplicateInvoice frmC69FBRDuplicateInvoice
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmC69FBRDuplicateInvoice = Create__Instance__(m_frmC69FBRDuplicateInvoice);
				return m_frmC69FBRDuplicateInvoice;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmC69FBRDuplicateInvoice)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmC69FBRDuplicateInvoice);
				}
			}
		}

		public frmCampaignHistoryReport frmCampaignHistoryReport
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmCampaignHistoryReport = Create__Instance__(m_frmCampaignHistoryReport);
				return m_frmCampaignHistoryReport;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmCampaignHistoryReport)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmCampaignHistoryReport);
				}
			}
		}

		public frmCardApprovalScreen frmCardApprovalScreen
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmCardApprovalScreen = Create__Instance__(m_frmCardApprovalScreen);
				return m_frmCardApprovalScreen;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmCardApprovalScreen)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmCardApprovalScreen);
				}
			}
		}

		public frmCardDispatchCategory frmCardDispatchCategory
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmCardDispatchCategory = Create__Instance__(m_frmCardDispatchCategory);
				return m_frmCardDispatchCategory;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmCardDispatchCategory)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmCardDispatchCategory);
				}
			}
		}

		public frmCardDispatchReport frmCardDispatchReport
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmCardDispatchReport = Create__Instance__(m_frmCardDispatchReport);
				return m_frmCardDispatchReport;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmCardDispatchReport)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmCardDispatchReport);
				}
			}
		}

		public frmCardDuplicateHistory frmCardDuplicateHistory
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmCardDuplicateHistory = Create__Instance__(m_frmCardDuplicateHistory);
				return m_frmCardDuplicateHistory;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmCardDuplicateHistory)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmCardDuplicateHistory);
				}
			}
		}

		public frmCardStatusReport frmCardStatusReport
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmCardStatusReport = Create__Instance__(m_frmCardStatusReport);
				return m_frmCardStatusReport;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmCardStatusReport)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmCardStatusReport);
				}
			}
		}

		public frmCardStatusReprotAndAction frmCardStatusReprotAndAction
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmCardStatusReprotAndAction = Create__Instance__(m_frmCardStatusReprotAndAction);
				return m_frmCardStatusReprotAndAction;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmCardStatusReprotAndAction)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmCardStatusReprotAndAction);
				}
			}
		}

		public frmCardType frmCardType
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmCardType = Create__Instance__(m_frmCardType);
				return m_frmCardType;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmCardType)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmCardType);
				}
			}
		}

		public frmCardwiseCustomerReport frmCardwiseCustomerReport
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmCardwiseCustomerReport = Create__Instance__(m_frmCardwiseCustomerReport);
				return m_frmCardwiseCustomerReport;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmCardwiseCustomerReport)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmCardwiseCustomerReport);
				}
			}
		}

		public frmCashFlowNotesEntry frmCashFlowNotesEntry
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmCashFlowNotesEntry = Create__Instance__(m_frmCashFlowNotesEntry);
				return m_frmCashFlowNotesEntry;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmCashFlowNotesEntry)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmCashFlowNotesEntry);
				}
			}
		}

		public frmCashTendered frmCashTendered
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmCashTendered = Create__Instance__(m_frmCashTendered);
				return m_frmCashTendered;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmCashTendered)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmCashTendered);
				}
			}
		}

		public frmCashToPosDetails frmCashToPosDetails
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmCashToPosDetails = Create__Instance__(m_frmCashToPosDetails);
				return m_frmCashToPosDetails;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmCashToPosDetails)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmCashToPosDetails);
				}
			}
		}

		public frmChangeAssemblyItems frmChangeAssemblyItems
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmChangeAssemblyItems = Create__Instance__(m_frmChangeAssemblyItems);
				return m_frmChangeAssemblyItems;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmChangeAssemblyItems)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmChangeAssemblyItems);
				}
			}
		}

		public frmChangePassword frmChangePassword
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmChangePassword = Create__Instance__(m_frmChangePassword);
				return m_frmChangePassword;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmChangePassword)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmChangePassword);
				}
			}
		}

		public frmChangeProductCostPrice frmChangeProductCostPrice
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmChangeProductCostPrice = Create__Instance__(m_frmChangeProductCostPrice);
				return m_frmChangeProductCostPrice;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmChangeProductCostPrice)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmChangeProductCostPrice);
				}
			}
		}

		public frmChangeProductCostPrice11 frmChangeProductCostPrice11
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmChangeProductCostPrice11 = Create__Instance__(m_frmChangeProductCostPrice11);
				return m_frmChangeProductCostPrice11;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmChangeProductCostPrice11)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmChangeProductCostPrice11);
				}
			}
		}

		public frmChangeProductNo frmChangeProductNo
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmChangeProductNo = Create__Instance__(m_frmChangeProductNo);
				return m_frmChangeProductNo;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmChangeProductNo)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmChangeProductNo);
				}
			}
		}

		public frmCheckAutoReplicationLog frmCheckAutoReplicationLog
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmCheckAutoReplicationLog = Create__Instance__(m_frmCheckAutoReplicationLog);
				return m_frmCheckAutoReplicationLog;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmCheckAutoReplicationLog)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmCheckAutoReplicationLog);
				}
			}
		}

		public frmCheckGLIntegration frmCheckGLIntegration
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmCheckGLIntegration = Create__Instance__(m_frmCheckGLIntegration);
				return m_frmCheckGLIntegration;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmCheckGLIntegration)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmCheckGLIntegration);
				}
			}
		}

		public frmCheckHealth frmCheckHealth
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmCheckHealth = Create__Instance__(m_frmCheckHealth);
				return m_frmCheckHealth;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmCheckHealth)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmCheckHealth);
				}
			}
		}

		public frmConfigTables frmConfigTables
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmConfigTables = Create__Instance__(m_frmConfigTables);
				return m_frmConfigTables;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmConfigTables)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmConfigTables);
				}
			}
		}

		public frmConfigurationTransferUtility frmConfigurationTransferUtility
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmConfigurationTransferUtility = Create__Instance__(m_frmConfigurationTransferUtility);
				return m_frmConfigurationTransferUtility;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmConfigurationTransferUtility)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmConfigurationTransferUtility);
				}
			}
		}

		public frmConfigureAttributeCriteria frmConfigureAttributeCriteria
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmConfigureAttributeCriteria = Create__Instance__(m_frmConfigureAttributeCriteria);
				return m_frmConfigureAttributeCriteria;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmConfigureAttributeCriteria)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmConfigureAttributeCriteria);
				}
			}
		}

		public frmConfigureLineItem frmConfigureLineItem
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmConfigureLineItem = Create__Instance__(m_frmConfigureLineItem);
				return m_frmConfigureLineItem;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmConfigureLineItem)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmConfigureLineItem);
				}
			}
		}

		public frmConfirmation frmConfirmation
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmConfirmation = Create__Instance__(m_frmConfirmation);
				return m_frmConfirmation;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmConfirmation)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmConfirmation);
				}
			}
		}

		public frmConsolidate frmConsolidate
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmConsolidate = Create__Instance__(m_frmConsolidate);
				return m_frmConsolidate;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmConsolidate)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmConsolidate);
				}
			}
		}

		public frmContactInfoWalkInCustomer frmContactInfoWalkInCustomer
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmContactInfoWalkInCustomer = Create__Instance__(m_frmContactInfoWalkInCustomer);
				return m_frmContactInfoWalkInCustomer;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmContactInfoWalkInCustomer)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmContactInfoWalkInCustomer);
				}
			}
		}

		public frmCostPriceHistory frmCostPriceHistory
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmCostPriceHistory = Create__Instance__(m_frmCostPriceHistory);
				return m_frmCostPriceHistory;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmCostPriceHistory)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmCostPriceHistory);
				}
			}
		}

		public frmCostPriceUpdate frmCostPriceUpdate
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmCostPriceUpdate = Create__Instance__(m_frmCostPriceUpdate);
				return m_frmCostPriceUpdate;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmCostPriceUpdate)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmCostPriceUpdate);
				}
			}
		}

		public frmCoupanPointDiscount frmCoupanPointDiscount
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmCoupanPointDiscount = Create__Instance__(m_frmCoupanPointDiscount);
				return m_frmCoupanPointDiscount;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmCoupanPointDiscount)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmCoupanPointDiscount);
				}
			}
		}

		public frmCouponPopUp frmCouponPopUp
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmCouponPopUp = Create__Instance__(m_frmCouponPopUp);
				return m_frmCouponPopUp;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmCouponPopUp)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmCouponPopUp);
				}
			}
		}

		public frmCouponStatusReport frmCouponStatusReport
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmCouponStatusReport = Create__Instance__(m_frmCouponStatusReport);
				return m_frmCouponStatusReport;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmCouponStatusReport)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmCouponStatusReport);
				}
			}
		}

		public frmCRDetail frmCRDetail
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmCRDetail = Create__Instance__(m_frmCRDetail);
				return m_frmCRDetail;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmCRDetail)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmCRDetail);
				}
			}
		}

		public frmCreditCardInfo frmCreditCardInfo
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmCreditCardInfo = Create__Instance__(m_frmCreditCardInfo);
				return m_frmCreditCardInfo;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmCreditCardInfo)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmCreditCardInfo);
				}
			}
		}

		public frmCreditCardSalesReport frmCreditCardSalesReport
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmCreditCardSalesReport = Create__Instance__(m_frmCreditCardSalesReport);
				return m_frmCreditCardSalesReport;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmCreditCardSalesReport)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmCreditCardSalesReport);
				}
			}
		}

		public frmCrpProductAudit frmCrpProductAudit
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmCrpProductAudit = Create__Instance__(m_frmCrpProductAudit);
				return m_frmCrpProductAudit;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmCrpProductAudit)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmCrpProductAudit);
				}
			}
		}

		public frmCrptMemberClubList frmCrptMemberClubList
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmCrptMemberClubList = Create__Instance__(m_frmCrptMemberClubList);
				return m_frmCrptMemberClubList;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmCrptMemberClubList)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmCrptMemberClubList);
				}
			}
		}

		public frmCtrlScaneNonPaymentBill frmCtrlScaneNonPaymentBill
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmCtrlScaneNonPaymentBill = Create__Instance__(m_frmCtrlScaneNonPaymentBill);
				return m_frmCtrlScaneNonPaymentBill;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmCtrlScaneNonPaymentBill)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmCtrlScaneNonPaymentBill);
				}
			}
		}

		public frmCustomerAccountClosing frmCustomerAccountClosing
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmCustomerAccountClosing = Create__Instance__(m_frmCustomerAccountClosing);
				return m_frmCustomerAccountClosing;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmCustomerAccountClosing)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmCustomerAccountClosing);
				}
			}
		}

		public frmCustomerCardActivation frmCustomerCardActivation
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmCustomerCardActivation = Create__Instance__(m_frmCustomerCardActivation);
				return m_frmCustomerCardActivation;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmCustomerCardActivation)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmCustomerCardActivation);
				}
			}
		}

		public frmCustomerClaims frmCustomerClaims
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmCustomerClaims = Create__Instance__(m_frmCustomerClaims);
				return m_frmCustomerClaims;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmCustomerClaims)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmCustomerClaims);
				}
			}
		}

		public frmCustomerComent frmCustomerComent
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmCustomerComent = Create__Instance__(m_frmCustomerComent);
				return m_frmCustomerComent;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmCustomerComent)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmCustomerComent);
				}
			}
		}

		public frmCustomerComplaint frmCustomerComplaint
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmCustomerComplaint = Create__Instance__(m_frmCustomerComplaint);
				return m_frmCustomerComplaint;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmCustomerComplaint)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmCustomerComplaint);
				}
			}
		}

		public frmCustomerComplaintHelpKeys frmCustomerComplaintHelpKeys
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmCustomerComplaintHelpKeys = Create__Instance__(m_frmCustomerComplaintHelpKeys);
				return m_frmCustomerComplaintHelpKeys;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmCustomerComplaintHelpKeys)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmCustomerComplaintHelpKeys);
				}
			}
		}

		public frmCustomerComplaintRpt frmCustomerComplaintRpt
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmCustomerComplaintRpt = Create__Instance__(m_frmCustomerComplaintRpt);
				return m_frmCustomerComplaintRpt;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmCustomerComplaintRpt)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmCustomerComplaintRpt);
				}
			}
		}

		public frmCustomerEmployee frmCustomerEmployee
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmCustomerEmployee = Create__Instance__(m_frmCustomerEmployee);
				return m_frmCustomerEmployee;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmCustomerEmployee)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmCustomerEmployee);
				}
			}
		}

		public frmCustomerFeedbackReport frmCustomerFeedbackReport
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmCustomerFeedbackReport = Create__Instance__(m_frmCustomerFeedbackReport);
				return m_frmCustomerFeedbackReport;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmCustomerFeedbackReport)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmCustomerFeedbackReport);
				}
			}
		}

		public frmCustomerFeedbackSummaryReport frmCustomerFeedbackSummaryReport
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmCustomerFeedbackSummaryReport = Create__Instance__(m_frmCustomerFeedbackSummaryReport);
				return m_frmCustomerFeedbackSummaryReport;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmCustomerFeedbackSummaryReport)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmCustomerFeedbackSummaryReport);
				}
			}
		}

		public frmCustomerGroupType frmCustomerGroupType
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmCustomerGroupType = Create__Instance__(m_frmCustomerGroupType);
				return m_frmCustomerGroupType;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmCustomerGroupType)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmCustomerGroupType);
				}
			}
		}

		public frmCustomerHelp frmCustomerHelp
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmCustomerHelp = Create__Instance__(m_frmCustomerHelp);
				return m_frmCustomerHelp;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmCustomerHelp)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmCustomerHelp);
				}
			}
		}

		public frmCustomerInfo frmCustomerInfo
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmCustomerInfo = Create__Instance__(m_frmCustomerInfo);
				return m_frmCustomerInfo;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmCustomerInfo)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmCustomerInfo);
				}
			}
		}

		public frmCustomerLoader frmCustomerLoader
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmCustomerLoader = Create__Instance__(m_frmCustomerLoader);
				return m_frmCustomerLoader;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmCustomerLoader)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmCustomerLoader);
				}
			}
		}

		public frmCustomerMesseging frmCustomerMesseging
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmCustomerMesseging = Create__Instance__(m_frmCustomerMesseging);
				return m_frmCustomerMesseging;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmCustomerMesseging)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmCustomerMesseging);
				}
			}
		}

		public frmCustomerOrderConfiguration frmCustomerOrderConfiguration
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmCustomerOrderConfiguration = Create__Instance__(m_frmCustomerOrderConfiguration);
				return m_frmCustomerOrderConfiguration;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmCustomerOrderConfiguration)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmCustomerOrderConfiguration);
				}
			}
		}

		public frmCustomerPayment frmCustomerPayment
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmCustomerPayment = Create__Instance__(m_frmCustomerPayment);
				return m_frmCustomerPayment;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmCustomerPayment)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmCustomerPayment);
				}
			}
		}

		public frmCustomerQtybasedDisc frmCustomerQtybasedDisc
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmCustomerQtybasedDisc = Create__Instance__(m_frmCustomerQtybasedDisc);
				return m_frmCustomerQtybasedDisc;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmCustomerQtybasedDisc)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmCustomerQtybasedDisc);
				}
			}
		}

		public frmCustomerReceipt frmCustomerReceipt
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmCustomerReceipt = Create__Instance__(m_frmCustomerReceipt);
				return m_frmCustomerReceipt;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmCustomerReceipt)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmCustomerReceipt);
				}
			}
		}

		public frmCustomerSaleSummary frmCustomerSaleSummary
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmCustomerSaleSummary = Create__Instance__(m_frmCustomerSaleSummary);
				return m_frmCustomerSaleSummary;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmCustomerSaleSummary)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmCustomerSaleSummary);
				}
			}
		}

		public frmCustomerSKUCode frmCustomerSKUCode
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmCustomerSKUCode = Create__Instance__(m_frmCustomerSKUCode);
				return m_frmCustomerSKUCode;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmCustomerSKUCode)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmCustomerSKUCode);
				}
			}
		}

		public frmCustomerType frmCustomerType
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmCustomerType = Create__Instance__(m_frmCustomerType);
				return m_frmCustomerType;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmCustomerType)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmCustomerType);
				}
			}
		}

		public frmCustomerTypeUpgradeExport frmCustomerTypeUpgradeExport
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmCustomerTypeUpgradeExport = Create__Instance__(m_frmCustomerTypeUpgradeExport);
				return m_frmCustomerTypeUpgradeExport;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmCustomerTypeUpgradeExport)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmCustomerTypeUpgradeExport);
				}
			}
		}

		public frmCustomizeExportToCSV frmCustomizeExportToCSV
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmCustomizeExportToCSV = Create__Instance__(m_frmCustomizeExportToCSV);
				return m_frmCustomizeExportToCSV;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmCustomizeExportToCSV)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmCustomizeExportToCSV);
				}
			}
		}

		public frmCustomizeformControls frmCustomizeformControls
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmCustomizeformControls = Create__Instance__(m_frmCustomizeformControls);
				return m_frmCustomizeformControls;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmCustomizeformControls)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmCustomizeformControls);
				}
			}
		}

		public frmCustomReceiptDesigner frmCustomReceiptDesigner
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmCustomReceiptDesigner = Create__Instance__(m_frmCustomReceiptDesigner);
				return m_frmCustomReceiptDesigner;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmCustomReceiptDesigner)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmCustomReceiptDesigner);
				}
			}
		}

		public frmCustPointsEarnedRedeemdRpt frmCustPointsEarnedRedeemdRpt
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmCustPointsEarnedRedeemdRpt = Create__Instance__(m_frmCustPointsEarnedRedeemdRpt);
				return m_frmCustPointsEarnedRedeemdRpt;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmCustPointsEarnedRedeemdRpt)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmCustPointsEarnedRedeemdRpt);
				}
			}
		}

		public frmCustReportRemainingBalance frmCustReportRemainingBalance
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmCustReportRemainingBalance = Create__Instance__(m_frmCustReportRemainingBalance);
				return m_frmCustReportRemainingBalance;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmCustReportRemainingBalance)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmCustReportRemainingBalance);
				}
			}
		}

		public frmCutPieceDiscount frmCutPieceDiscount
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmCutPieceDiscount = Create__Instance__(m_frmCutPieceDiscount);
				return m_frmCutPieceDiscount;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmCutPieceDiscount)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmCutPieceDiscount);
				}
			}
		}

		public frmCutSizeReport frmCutSizeReport
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmCutSizeReport = Create__Instance__(m_frmCutSizeReport);
				return m_frmCutSizeReport;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmCutSizeReport)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmCutSizeReport);
				}
			}
		}

		public frmDailyCashPositionReport frmDailyCashPositionReport
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmDailyCashPositionReport = Create__Instance__(m_frmDailyCashPositionReport);
				return m_frmDailyCashPositionReport;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmDailyCashPositionReport)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmDailyCashPositionReport);
				}
			}
		}

		public frmDailyProductionReport frmDailyProductionReport
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmDailyProductionReport = Create__Instance__(m_frmDailyProductionReport);
				return m_frmDailyProductionReport;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmDailyProductionReport)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmDailyProductionReport);
				}
			}
		}

		public frmDailyProductionReportCustomize frmDailyProductionReportCustomize
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmDailyProductionReportCustomize = Create__Instance__(m_frmDailyProductionReportCustomize);
				return m_frmDailyProductionReportCustomize;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmDailyProductionReportCustomize)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmDailyProductionReportCustomize);
				}
			}
		}

		public frmDailyZReport frmDailyZReport
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmDailyZReport = Create__Instance__(m_frmDailyZReport);
				return m_frmDailyZReport;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmDailyZReport)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmDailyZReport);
				}
			}
		}

		public frmDashBoardConfiguration frmDashBoardConfiguration
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmDashBoardConfiguration = Create__Instance__(m_frmDashBoardConfiguration);
				return m_frmDashBoardConfiguration;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmDashBoardConfiguration)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmDashBoardConfiguration);
				}
			}
		}

		public frmDataAuditReport frmDataAuditReport
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmDataAuditReport = Create__Instance__(m_frmDataAuditReport);
				return m_frmDataAuditReport;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmDataAuditReport)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmDataAuditReport);
				}
			}
		}

		public frmDataCompletionForHO frmDataCompletionForHO
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmDataCompletionForHO = Create__Instance__(m_frmDataCompletionForHO);
				return m_frmDataCompletionForHO;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmDataCompletionForHO)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmDataCompletionForHO);
				}
			}
		}

		public frmDataTransferThroughCD frmDataTransferThroughCD
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmDataTransferThroughCD = Create__Instance__(m_frmDataTransferThroughCD);
				return m_frmDataTransferThroughCD;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmDataTransferThroughCD)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmDataTransferThroughCD);
				}
			}
		}

		public frmDateWiseCustomerReceiptReport frmDateWiseCustomerReceiptReport
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmDateWiseCustomerReceiptReport = Create__Instance__(m_frmDateWiseCustomerReceiptReport);
				return m_frmDateWiseCustomerReceiptReport;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmDateWiseCustomerReceiptReport)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmDateWiseCustomerReceiptReport);
				}
			}
		}

		public frmDateWiseSupplierPaymentReport frmDateWiseSupplierPaymentReport
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmDateWiseSupplierPaymentReport = Create__Instance__(m_frmDateWiseSupplierPaymentReport);
				return m_frmDateWiseSupplierPaymentReport;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmDateWiseSupplierPaymentReport)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmDateWiseSupplierPaymentReport);
				}
			}
		}

		public frmDaySummaryReport frmDaySummaryReport
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmDaySummaryReport = Create__Instance__(m_frmDaySummaryReport);
				return m_frmDaySummaryReport;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmDaySummaryReport)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmDaySummaryReport);
				}
			}
		}

		public frmDaywiseBankSummaryreport frmDaywiseBankSummaryreport
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmDaywiseBankSummaryreport = Create__Instance__(m_frmDaywiseBankSummaryreport);
				return m_frmDaywiseBankSummaryreport;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmDaywiseBankSummaryreport)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmDaywiseBankSummaryreport);
				}
			}
		}

		public frmDBBackup frmDBBackup
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmDBBackup = Create__Instance__(m_frmDBBackup);
				return m_frmDBBackup;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmDBBackup)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmDBBackup);
				}
			}
		}

		public frmDefAccountHeads frmDefAccountHeads
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmDefAccountHeads = Create__Instance__(m_frmDefAccountHeads);
				return m_frmDefAccountHeads;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmDefAccountHeads)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmDefAccountHeads);
				}
			}
		}

		public frmDefAdditionalAttributes frmDefAdditionalAttributes
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmDefAdditionalAttributes = Create__Instance__(m_frmDefAdditionalAttributes);
				return m_frmDefAdditionalAttributes;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmDefAdditionalAttributes)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmDefAdditionalAttributes);
				}
			}
		}

		public frmDefAquireType frmDefAquireType
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmDefAquireType = Create__Instance__(m_frmDefAquireType);
				return m_frmDefAquireType;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmDefAquireType)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmDefAquireType);
				}
			}
		}

		public frmDefArea frmDefArea
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmDefArea = Create__Instance__(m_frmDefArea);
				return m_frmDefArea;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmDefArea)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmDefArea);
				}
			}
		}

		public frmDefAttrValues frmDefAttrValues
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmDefAttrValues = Create__Instance__(m_frmDefAttrValues);
				return m_frmDefAttrValues;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmDefAttrValues)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmDefAttrValues);
				}
			}
		}

		public frmDefBusDriver frmDefBusDriver
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmDefBusDriver = Create__Instance__(m_frmDefBusDriver);
				return m_frmDefBusDriver;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmDefBusDriver)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmDefBusDriver);
				}
			}
		}

		public frmDefCalendarSeason frmDefCalendarSeason
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmDefCalendarSeason = Create__Instance__(m_frmDefCalendarSeason);
				return m_frmDefCalendarSeason;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmDefCalendarSeason)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmDefCalendarSeason);
				}
			}
		}

		public frmDefCategory frmDefCategory
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmDefCategory = Create__Instance__(m_frmDefCategory);
				return m_frmDefCategory;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmDefCategory)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmDefCategory);
				}
			}
		}

		public frmDefCity frmDefCity
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmDefCity = Create__Instance__(m_frmDefCity);
				return m_frmDefCity;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmDefCity)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmDefCity);
				}
			}
		}

		public frmDefCombinitions frmDefCombinitions
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmDefCombinitions = Create__Instance__(m_frmDefCombinitions);
				return m_frmDefCombinitions;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmDefCombinitions)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmDefCombinitions);
				}
			}
		}

		public frmDefCreditCard frmDefCreditCard
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmDefCreditCard = Create__Instance__(m_frmDefCreditCard);
				return m_frmDefCreditCard;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmDefCreditCard)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmDefCreditCard);
				}
			}
		}

		public frmDefCurrencyRates frmDefCurrencyRates
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmDefCurrencyRates = Create__Instance__(m_frmDefCurrencyRates);
				return m_frmDefCurrencyRates;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmDefCurrencyRates)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmDefCurrencyRates);
				}
			}
		}

		public frmDefCustomerPrices frmDefCustomerPrices
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmDefCustomerPrices = Create__Instance__(m_frmDefCustomerPrices);
				return m_frmDefCustomerPrices;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmDefCustomerPrices)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmDefCustomerPrices);
				}
			}
		}

		public frmDefDeliveryMan frmDefDeliveryMan
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmDefDeliveryMan = Create__Instance__(m_frmDefDeliveryMan);
				return m_frmDefDeliveryMan;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmDefDeliveryMan)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmDefDeliveryMan);
				}
			}
		}

		public frmDefDeptJobs frmDefDeptJobs
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmDefDeptJobs = Create__Instance__(m_frmDefDeptJobs);
				return m_frmDefDeptJobs;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmDefDeptJobs)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmDefDeptJobs);
				}
			}
		}

		public frmDefDeptUsers frmDefDeptUsers
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmDefDeptUsers = Create__Instance__(m_frmDefDeptUsers);
				return m_frmDefDeptUsers;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmDefDeptUsers)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmDefDeptUsers);
				}
			}
		}

		public frmDefDoctors frmDefDoctors
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmDefDoctors = Create__Instance__(m_frmDefDoctors);
				return m_frmDefDoctors;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmDefDoctors)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmDefDoctors);
				}
			}
		}

		public frmDefEmployeeType frmDefEmployeeType
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmDefEmployeeType = Create__Instance__(m_frmDefEmployeeType);
				return m_frmDefEmployeeType;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmDefEmployeeType)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmDefEmployeeType);
				}
			}
		}

		public frmDefItemModifiers frmDefItemModifiers
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmDefItemModifiers = Create__Instance__(m_frmDefItemModifiers);
				return m_frmDefItemModifiers;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmDefItemModifiers)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmDefItemModifiers);
				}
			}
		}

		public frmDefJobTemplates frmDefJobTemplates
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmDefJobTemplates = Create__Instance__(m_frmDefJobTemplates);
				return m_frmDefJobTemplates;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmDefJobTemplates)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmDefJobTemplates);
				}
			}
		}

		public frmDefKDS frmDefKDS
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmDefKDS = Create__Instance__(m_frmDefKDS);
				return m_frmDefKDS;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmDefKDS)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmDefKDS);
				}
			}
		}

		public frmDefKitchens frmDefKitchens
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmDefKitchens = Create__Instance__(m_frmDefKitchens);
				return m_frmDefKitchens;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmDefKitchens)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmDefKitchens);
				}
			}
		}

		public frmDefLineItem frmDefLineItem
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmDefLineItem = Create__Instance__(m_frmDefLineItem);
				return m_frmDefLineItem;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmDefLineItem)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmDefLineItem);
				}
			}
		}

		public frmDefLocation frmDefLocation
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmDefLocation = Create__Instance__(m_frmDefLocation);
				return m_frmDefLocation;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmDefLocation)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmDefLocation);
				}
			}
		}

		public frmDefMembershipCard frmDefMembershipCard
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmDefMembershipCard = Create__Instance__(m_frmDefMembershipCard);
				return m_frmDefMembershipCard;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmDefMembershipCard)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmDefMembershipCard);
				}
			}
		}

		public frmDefMultiCurrency frmDefMultiCurrency
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmDefMultiCurrency = Create__Instance__(m_frmDefMultiCurrency);
				return m_frmDefMultiCurrency;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmDefMultiCurrency)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmDefMultiCurrency);
				}
			}
		}

		public frmDefOperators frmDefOperators
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmDefOperators = Create__Instance__(m_frmDefOperators);
				return m_frmDefOperators;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmDefOperators)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmDefOperators);
				}
			}
		}

		public frmDefPatients frmDefPatients
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmDefPatients = Create__Instance__(m_frmDefPatients);
				return m_frmDefPatients;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmDefPatients)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmDefPatients);
				}
			}
		}

		public frmDefProdcutVariable3 frmDefProdcutVariable3
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmDefProdcutVariable3 = Create__Instance__(m_frmDefProdcutVariable3);
				return m_frmDefProdcutVariable3;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmDefProdcutVariable3)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmDefProdcutVariable3);
				}
			}
		}

		public frmDefProduct frmDefProduct
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmDefProduct = Create__Instance__(m_frmDefProduct);
				return m_frmDefProduct;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmDefProduct)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmDefProduct);
				}
			}
		}

		public frmDefProductGroups frmDefProductGroups
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmDefProductGroups = Create__Instance__(m_frmDefProductGroups);
				return m_frmDefProductGroups;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmDefProductGroups)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmDefProductGroups);
				}
			}
		}

		public frmDefProductionDepts frmDefProductionDepts
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmDefProductionDepts = Create__Instance__(m_frmDefProductionDepts);
				return m_frmDefProductionDepts;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmDefProductionDepts)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmDefProductionDepts);
				}
			}
		}

		public frmDefProductionLines frmDefProductionLines
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmDefProductionLines = Create__Instance__(m_frmDefProductionLines);
				return m_frmDefProductionLines;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmDefProductionLines)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmDefProductionLines);
				}
			}
		}

		public frmDefProductionWastageType frmDefProductionWastageType
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmDefProductionWastageType = Create__Instance__(m_frmDefProductionWastageType);
				return m_frmDefProductionWastageType;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmDefProductionWastageType)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmDefProductionWastageType);
				}
			}
		}

		public frmDefProductVariable2 frmDefProductVariable2
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmDefProductVariable2 = Create__Instance__(m_frmDefProductVariable2);
				return m_frmDefProductVariable2;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmDefProductVariable2)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmDefProductVariable2);
				}
			}
		}

		public frmDefProductVariable4 frmDefProductVariable4
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmDefProductVariable4 = Create__Instance__(m_frmDefProductVariable4);
				return m_frmDefProductVariable4;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmDefProductVariable4)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmDefProductVariable4);
				}
			}
		}

		public frmDefProductVariable5 frmDefProductVariable5
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmDefProductVariable5 = Create__Instance__(m_frmDefProductVariable5);
				return m_frmDefProductVariable5;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmDefProductVariable5)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmDefProductVariable5);
				}
			}
		}

		public frmDefRegisterTransport frmDefRegisterTransport
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmDefRegisterTransport = Create__Instance__(m_frmDefRegisterTransport);
				return m_frmDefRegisterTransport;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmDefRegisterTransport)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmDefRegisterTransport);
				}
			}
		}

		public frmDefReportAlerts frmDefReportAlerts
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmDefReportAlerts = Create__Instance__(m_frmDefReportAlerts);
				return m_frmDefReportAlerts;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmDefReportAlerts)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmDefReportAlerts);
				}
			}
		}

		public frmDefSecurityGroup frmDefSecurityGroup
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmDefSecurityGroup = Create__Instance__(m_frmDefSecurityGroup);
				return m_frmDefSecurityGroup;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmDefSecurityGroup)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmDefSecurityGroup);
				}
			}
		}

		public frmDefSecurityUser frmDefSecurityUser
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmDefSecurityUser = Create__Instance__(m_frmDefSecurityUser);
				return m_frmDefSecurityUser;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmDefSecurityUser)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmDefSecurityUser);
				}
			}
		}

		public frmDefShop frmDefShop
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmDefShop = Create__Instance__(m_frmDefShop);
				return m_frmDefShop;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmDefShop)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmDefShop);
				}
			}
		}

		public frmDefShopDepartments frmDefShopDepartments
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmDefShopDepartments = Create__Instance__(m_frmDefShopDepartments);
				return m_frmDefShopDepartments;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmDefShopDepartments)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmDefShopDepartments);
				}
			}
		}

		public frmDefShopPrices frmDefShopPrices
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmDefShopPrices = Create__Instance__(m_frmDefShopPrices);
				return m_frmDefShopPrices;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmDefShopPrices)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmDefShopPrices);
				}
			}
		}

		public frmDefShopRegion frmDefShopRegion
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmDefShopRegion = Create__Instance__(m_frmDefShopRegion);
				return m_frmDefShopRegion;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmDefShopRegion)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmDefShopRegion);
				}
			}
		}

		public frmDefSizes frmDefSizes
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmDefSizes = Create__Instance__(m_frmDefSizes);
				return m_frmDefSizes;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmDefSizes)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmDefSizes);
				}
			}
		}

		public frmDefSubCategory frmDefSubCategory
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmDefSubCategory = Create__Instance__(m_frmDefSubCategory);
				return m_frmDefSubCategory;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmDefSubCategory)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmDefSubCategory);
				}
			}
		}

		public frmDefSupplier frmDefSupplier
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmDefSupplier = Create__Instance__(m_frmDefSupplier);
				return m_frmDefSupplier;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmDefSupplier)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmDefSupplier);
				}
			}
		}

		public frmDefTemplate frmDefTemplate
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmDefTemplate = Create__Instance__(m_frmDefTemplate);
				return m_frmDefTemplate;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmDefTemplate)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmDefTemplate);
				}
			}
		}

		public frmDefTourCommission frmDefTourCommission
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmDefTourCommission = Create__Instance__(m_frmDefTourCommission);
				return m_frmDefTourCommission;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmDefTourCommission)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmDefTourCommission);
				}
			}
		}

		public frmDefTourCompany frmDefTourCompany
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmDefTourCompany = Create__Instance__(m_frmDefTourCompany);
				return m_frmDefTourCompany;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmDefTourCompany)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmDefTourCompany);
				}
			}
		}

		public frmDefTourguide frmDefTourguide
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmDefTourguide = Create__Instance__(m_frmDefTourguide);
				return m_frmDefTourguide;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmDefTourguide)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmDefTourguide);
				}
			}
		}

		public frmDefTourLeader frmDefTourLeader
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmDefTourLeader = Create__Instance__(m_frmDefTourLeader);
				return m_frmDefTourLeader;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmDefTourLeader)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmDefTourLeader);
				}
			}
		}

		public frmDefUnit frmDefUnit
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmDefUnit = Create__Instance__(m_frmDefUnit);
				return m_frmDefUnit;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmDefUnit)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmDefUnit);
				}
			}
		}

		public frmDefWorkOrderSequenceTemplate frmDefWorkOrderSequenceTemplate
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmDefWorkOrderSequenceTemplate = Create__Instance__(m_frmDefWorkOrderSequenceTemplate);
				return m_frmDefWorkOrderSequenceTemplate;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmDefWorkOrderSequenceTemplate)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmDefWorkOrderSequenceTemplate);
				}
			}
		}

		public frmDeletedSaleItemsReport frmDeletedSaleItemsReport
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmDeletedSaleItemsReport = Create__Instance__(m_frmDeletedSaleItemsReport);
				return m_frmDeletedSaleItemsReport;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmDeletedSaleItemsReport)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmDeletedSaleItemsReport);
				}
			}
		}

		public frmDeleteTransactions frmDeleteTransactions
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmDeleteTransactions = Create__Instance__(m_frmDeleteTransactions);
				return m_frmDeleteTransactions;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmDeleteTransactions)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmDeleteTransactions);
				}
			}
		}

		public frmDepartmentWiseSaleReport frmDepartmentWiseSaleReport
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmDepartmentWiseSaleReport = Create__Instance__(m_frmDepartmentWiseSaleReport);
				return m_frmDepartmentWiseSaleReport;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmDepartmentWiseSaleReport)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmDepartmentWiseSaleReport);
				}
			}
		}

		public frmDeploymentCheckList frmDeploymentCheckList
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmDeploymentCheckList = Create__Instance__(m_frmDeploymentCheckList);
				return m_frmDeploymentCheckList;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmDeploymentCheckList)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmDeploymentCheckList);
				}
			}
		}

		public frmDesigner frmDesigner
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmDesigner = Create__Instance__(m_frmDesigner);
				return m_frmDesigner;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmDesigner)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmDesigner);
				}
			}
		}

		public frmDialPad frmDialPad
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmDialPad = Create__Instance__(m_frmDialPad);
				return m_frmDialPad;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmDialPad)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmDialPad);
				}
			}
		}

		public frmDiscountCoupon frmDiscountCoupon
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmDiscountCoupon = Create__Instance__(m_frmDiscountCoupon);
				return m_frmDiscountCoupon;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmDiscountCoupon)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmDiscountCoupon);
				}
			}
		}

		public frmDiscountPopup frmDiscountPopup
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmDiscountPopup = Create__Instance__(m_frmDiscountPopup);
				return m_frmDiscountPopup;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmDiscountPopup)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmDiscountPopup);
				}
			}
		}

		public frmDiscounts frmDiscounts
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmDiscounts = Create__Instance__(m_frmDiscounts);
				return m_frmDiscounts;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmDiscounts)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmDiscounts);
				}
			}
		}

		public frmDiscPOSPopUp frmDiscPOSPopUp
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmDiscPOSPopUp = Create__Instance__(m_frmDiscPOSPopUp);
				return m_frmDiscPOSPopUp;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmDiscPOSPopUp)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmDiscPOSPopUp);
				}
			}
		}

		public frmDispatchAdvanceOrder frmDispatchAdvanceOrder
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmDispatchAdvanceOrder = Create__Instance__(m_frmDispatchAdvanceOrder);
				return m_frmDispatchAdvanceOrder;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmDispatchAdvanceOrder)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmDispatchAdvanceOrder);
				}
			}
		}

		public frmDispatchManagment frmDispatchManagment
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmDispatchManagment = Create__Instance__(m_frmDispatchManagment);
				return m_frmDispatchManagment;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmDispatchManagment)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmDispatchManagment);
				}
			}
		}

		public frmDoctorQuick frmDoctorQuick
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmDoctorQuick = Create__Instance__(m_frmDoctorQuick);
				return m_frmDoctorQuick;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmDoctorQuick)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmDoctorQuick);
				}
			}
		}

		public frmDuplicateCardInfo frmDuplicateCardInfo
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmDuplicateCardInfo = Create__Instance__(m_frmDuplicateCardInfo);
				return m_frmDuplicateCardInfo;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmDuplicateCardInfo)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmDuplicateCardInfo);
				}
			}
		}

		public frmDuplicateDisplay frmDuplicateDisplay
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmDuplicateDisplay = Create__Instance__(m_frmDuplicateDisplay);
				return m_frmDuplicateDisplay;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmDuplicateDisplay)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmDuplicateDisplay);
				}
			}
		}

		public frmDuplicateProducts frmDuplicateProducts
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmDuplicateProducts = Create__Instance__(m_frmDuplicateProducts);
				return m_frmDuplicateProducts;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmDuplicateProducts)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmDuplicateProducts);
				}
			}
		}

		public frmEmail frmEmail
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmEmail = Create__Instance__(m_frmEmail);
				return m_frmEmail;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmEmail)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmEmail);
				}
			}
		}

		public frmEmployeeAttendence frmEmployeeAttendence
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmEmployeeAttendence = Create__Instance__(m_frmEmployeeAttendence);
				return m_frmEmployeeAttendence;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmEmployeeAttendence)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmEmployeeAttendence);
				}
			}
		}

		public frmEmployeeHelp frmEmployeeHelp
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmEmployeeHelp = Create__Instance__(m_frmEmployeeHelp);
				return m_frmEmployeeHelp;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmEmployeeHelp)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmEmployeeHelp);
				}
			}
		}

		public frmEmployeeSwapCard frmEmployeeSwapCard
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmEmployeeSwapCard = Create__Instance__(m_frmEmployeeSwapCard);
				return m_frmEmployeeSwapCard;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmEmployeeSwapCard)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmEmployeeSwapCard);
				}
			}
		}

		public frmEmptyProducts frmEmptyProducts
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmEmptyProducts = Create__Instance__(m_frmEmptyProducts);
				return m_frmEmptyProducts;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmEmptyProducts)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmEmptyProducts);
				}
			}
		}

		public frmExcessPOReport frmExcessPOReport
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmExcessPOReport = Create__Instance__(m_frmExcessPOReport);
				return m_frmExcessPOReport;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmExcessPOReport)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmExcessPOReport);
				}
			}
		}

		public frmExportCustomerInfo frmExportCustomerInfo
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmExportCustomerInfo = Create__Instance__(m_frmExportCustomerInfo);
				return m_frmExportCustomerInfo;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmExportCustomerInfo)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmExportCustomerInfo);
				}
			}
		}

		public frmExportDataToThrdParty frmExportDataToThrdParty
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmExportDataToThrdParty = Create__Instance__(m_frmExportDataToThrdParty);
				return m_frmExportDataToThrdParty;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmExportDataToThrdParty)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmExportDataToThrdParty);
				}
			}
		}

		public frmExportProdForLoader frmExportProdForLoader
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmExportProdForLoader = Create__Instance__(m_frmExportProdForLoader);
				return m_frmExportProdForLoader;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmExportProdForLoader)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmExportProdForLoader);
				}
			}
		}

		public frmFBRSalesSyncStatusReport frmFBRSalesSyncStatusReport
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmFBRSalesSyncStatusReport = Create__Instance__(m_frmFBRSalesSyncStatusReport);
				return m_frmFBRSalesSyncStatusReport;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmFBRSalesSyncStatusReport)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmFBRSalesSyncStatusReport);
				}
			}
		}

		public frmFileConvertor frmFileConvertor
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmFileConvertor = Create__Instance__(m_frmFileConvertor);
				return m_frmFileConvertor;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmFileConvertor)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmFileConvertor);
				}
			}
		}

		public frmFindSSBErrors frmFindSSBErrors
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmFindSSBErrors = Create__Instance__(m_frmFindSSBErrors);
				return m_frmFindSSBErrors;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmFindSSBErrors)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmFindSSBErrors);
				}
			}
		}

		public frmFinjaCardParsing frmFinjaCardParsing
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmFinjaCardParsing = Create__Instance__(m_frmFinjaCardParsing);
				return m_frmFinjaCardParsing;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmFinjaCardParsing)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmFinjaCardParsing);
				}
			}
		}

		public frmFinjaSapphireStatementReport frmFinjaSapphireStatementReport
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmFinjaSapphireStatementReport = Create__Instance__(m_frmFinjaSapphireStatementReport);
				return m_frmFinjaSapphireStatementReport;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmFinjaSapphireStatementReport)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmFinjaSapphireStatementReport);
				}
			}
		}

		public frmFOLineItemConfig frmFOLineItemConfig
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmFOLineItemConfig = Create__Instance__(m_frmFOLineItemConfig);
				return m_frmFOLineItemConfig;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmFOLineItemConfig)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmFOLineItemConfig);
				}
			}
		}

		public frmFormatGridControl frmFormatGridControl
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmFormatGridControl = Create__Instance__(m_frmFormatGridControl);
				return m_frmFormatGridControl;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmFormatGridControl)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmFormatGridControl);
				}
			}
		}

		public frmFreeLancerPerformanceReport frmFreeLancerPerformanceReport
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmFreeLancerPerformanceReport = Create__Instance__(m_frmFreeLancerPerformanceReport);
				return m_frmFreeLancerPerformanceReport;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmFreeLancerPerformanceReport)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmFreeLancerPerformanceReport);
				}
			}
		}

		public frmFTPFolders frmFTPFolders
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmFTPFolders = Create__Instance__(m_frmFTPFolders);
				return m_frmFTPFolders;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmFTPFolders)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmFTPFolders);
				}
			}
		}

		public frmGenerateXReport frmGenerateXReport
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmGenerateXReport = Create__Instance__(m_frmGenerateXReport);
				return m_frmGenerateXReport;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmGenerateXReport)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmGenerateXReport);
				}
			}
		}

		public frmGftCardTransactionDetail frmGftCardTransactionDetail
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmGftCardTransactionDetail = Create__Instance__(m_frmGftCardTransactionDetail);
				return m_frmGftCardTransactionDetail;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmGftCardTransactionDetail)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmGftCardTransactionDetail);
				}
			}
		}

		public frmGiftCardDistribution frmGiftCardDistribution
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmGiftCardDistribution = Create__Instance__(m_frmGiftCardDistribution);
				return m_frmGiftCardDistribution;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmGiftCardDistribution)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmGiftCardDistribution);
				}
			}
		}

		public frmGiftCardGeneration frmGiftCardGeneration
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmGiftCardGeneration = Create__Instance__(m_frmGiftCardGeneration);
				return m_frmGiftCardGeneration;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmGiftCardGeneration)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmGiftCardGeneration);
				}
			}
		}

		public frmGiftCardLiabilityReport frmGiftCardLiabilityReport
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmGiftCardLiabilityReport = Create__Instance__(m_frmGiftCardLiabilityReport);
				return m_frmGiftCardLiabilityReport;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmGiftCardLiabilityReport)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmGiftCardLiabilityReport);
				}
			}
		}

		public frmGiftCardSaleReport frmGiftCardSaleReport
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmGiftCardSaleReport = Create__Instance__(m_frmGiftCardSaleReport);
				return m_frmGiftCardSaleReport;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmGiftCardSaleReport)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmGiftCardSaleReport);
				}
			}
		}

		public frmGLAccountsConfig frmGLAccountsConfig
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmGLAccountsConfig = Create__Instance__(m_frmGLAccountsConfig);
				return m_frmGLAccountsConfig;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmGLAccountsConfig)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmGLAccountsConfig);
				}
			}
		}

		public frmGoodsTransferToDept frmGoodsTransferToDept
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmGoodsTransferToDept = Create__Instance__(m_frmGoodsTransferToDept);
				return m_frmGoodsTransferToDept;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmGoodsTransferToDept)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmGoodsTransferToDept);
				}
			}
		}

		public frmGrdRptBinCard frmGrdRptBinCard
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmGrdRptBinCard = Create__Instance__(m_frmGrdRptBinCard);
				return m_frmGrdRptBinCard;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmGrdRptBinCard)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmGrdRptBinCard);
				}
			}
		}

		public frmGrdRptBinCardProduction frmGrdRptBinCardProduction
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmGrdRptBinCardProduction = Create__Instance__(m_frmGrdRptBinCardProduction);
				return m_frmGrdRptBinCardProduction;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmGrdRptBinCardProduction)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmGrdRptBinCardProduction);
				}
			}
		}

		public frmGrdRptControlDrug frmGrdRptControlDrug
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmGrdRptControlDrug = Create__Instance__(m_frmGrdRptControlDrug);
				return m_frmGrdRptControlDrug;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmGrdRptControlDrug)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmGrdRptControlDrug);
				}
			}
		}

		public frmGrdRptPoBalance frmGrdRptPoBalance
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmGrdRptPoBalance = Create__Instance__(m_frmGrdRptPoBalance);
				return m_frmGrdRptPoBalance;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmGrdRptPoBalance)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmGrdRptPoBalance);
				}
			}
		}

		public frmGridFormating frmGridFormating
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmGridFormating = Create__Instance__(m_frmGridFormating);
				return m_frmGridFormating;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmGridFormating)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmGridFormating);
				}
			}
		}

		public frmGridTemplateSettings frmGridTemplateSettings
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmGridTemplateSettings = Create__Instance__(m_frmGridTemplateSettings);
				return m_frmGridTemplateSettings;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmGridTemplateSettings)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmGridTemplateSettings);
				}
			}
		}

		public frmGRN frmGRN
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmGRN = Create__Instance__(m_frmGRN);
				return m_frmGRN;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmGRN)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmGRN);
				}
			}
		}

		public frmGrnAndSaleHistory frmGrnAndSaleHistory
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmGrnAndSaleHistory = Create__Instance__(m_frmGrnAndSaleHistory);
				return m_frmGrnAndSaleHistory;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmGrnAndSaleHistory)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmGrnAndSaleHistory);
				}
			}
		}

		public frmGRNHelpKeys frmGRNHelpKeys
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmGRNHelpKeys = Create__Instance__(m_frmGRNHelpKeys);
				return m_frmGRNHelpKeys;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmGRNHelpKeys)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmGRNHelpKeys);
				}
			}
		}

		public frmGRNMatrix frmGRNMatrix
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmGRNMatrix = Create__Instance__(m_frmGRNMatrix);
				return m_frmGRNMatrix;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmGRNMatrix)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmGRNMatrix);
				}
			}
		}

		public frmGRNPosting frmGRNPosting
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmGRNPosting = Create__Instance__(m_frmGRNPosting);
				return m_frmGRNPosting;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmGRNPosting)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmGRNPosting);
				}
			}
		}

		public frmGrossMarginReport frmGrossMarginReport
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmGrossMarginReport = Create__Instance__(m_frmGrossMarginReport);
				return m_frmGrossMarginReport;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmGrossMarginReport)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmGrossMarginReport);
				}
			}
		}

		public frmGroupLineItemRights frmGroupLineItemRights
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmGroupLineItemRights = Create__Instance__(m_frmGroupLineItemRights);
				return m_frmGroupLineItemRights;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmGroupLineItemRights)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmGroupLineItemRights);
				}
			}
		}

		public FrmGroupRights FrmGroupRights
		{
			[DebuggerNonUserCode]
			get
			{
				m_FrmGroupRights = Create__Instance__(m_FrmGroupRights);
				return m_FrmGroupRights;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_FrmGroupRights)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_FrmGroupRights);
				}
			}
		}

		public frmGST03 frmGST03
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmGST03 = Create__Instance__(m_frmGST03);
				return m_frmGST03;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmGST03)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmGST03);
				}
			}
		}

		public frmHelp frmHelp
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmHelp = Create__Instance__(m_frmHelp);
				return m_frmHelp;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmHelp)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmHelp);
				}
			}
		}

		public frmHelpAddNewCustomer frmHelpAddNewCustomer
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmHelpAddNewCustomer = Create__Instance__(m_frmHelpAddNewCustomer);
				return m_frmHelpAddNewCustomer;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmHelpAddNewCustomer)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmHelpAddNewCustomer);
				}
			}
		}

		public frmHelpDefNewTourCompany frmHelpDefNewTourCompany
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmHelpDefNewTourCompany = Create__Instance__(m_frmHelpDefNewTourCompany);
				return m_frmHelpDefNewTourCompany;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmHelpDefNewTourCompany)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmHelpDefNewTourCompany);
				}
			}
		}

		public frmHelpDefNewTourDriver frmHelpDefNewTourDriver
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmHelpDefNewTourDriver = Create__Instance__(m_frmHelpDefNewTourDriver);
				return m_frmHelpDefNewTourDriver;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmHelpDefNewTourDriver)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmHelpDefNewTourDriver);
				}
			}
		}

		public frmHelpDefNewTourGuide frmHelpDefNewTourGuide
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmHelpDefNewTourGuide = Create__Instance__(m_frmHelpDefNewTourGuide);
				return m_frmHelpDefNewTourGuide;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmHelpDefNewTourGuide)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmHelpDefNewTourGuide);
				}
			}
		}

		public frmHelpDefNewTourLeader frmHelpDefNewTourLeader
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmHelpDefNewTourLeader = Create__Instance__(m_frmHelpDefNewTourLeader);
				return m_frmHelpDefNewTourLeader;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmHelpDefNewTourLeader)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmHelpDefNewTourLeader);
				}
			}
		}

		public frmHelpDefNewTourTransport frmHelpDefNewTourTransport
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmHelpDefNewTourTransport = Create__Instance__(m_frmHelpDefNewTourTransport);
				return m_frmHelpDefNewTourTransport;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmHelpDefNewTourTransport)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmHelpDefNewTourTransport);
				}
			}
		}

		public frmHelpDownload frmHelpDownload
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmHelpDownload = Create__Instance__(m_frmHelpDownload);
				return m_frmHelpDownload;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmHelpDownload)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmHelpDownload);
				}
			}
		}

		public frmHMSSales frmHMSSales
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmHMSSales = Create__Instance__(m_frmHMSSales);
				return m_frmHMSSales;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmHMSSales)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmHMSSales);
				}
			}
		}

		public frmHoldProduct frmHoldProduct
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmHoldProduct = Create__Instance__(m_frmHoldProduct);
				return m_frmHoldProduct;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmHoldProduct)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmHoldProduct);
				}
			}
		}

		public frmHoldProductReport frmHoldProductReport
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmHoldProductReport = Create__Instance__(m_frmHoldProductReport);
				return m_frmHoldProductReport;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmHoldProductReport)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmHoldProductReport);
				}
			}
		}

		public frmHomeDeliverySalesPopUp frmHomeDeliverySalesPopUp
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmHomeDeliverySalesPopUp = Create__Instance__(m_frmHomeDeliverySalesPopUp);
				return m_frmHomeDeliverySalesPopUp;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmHomeDeliverySalesPopUp)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmHomeDeliverySalesPopUp);
				}
			}
		}

		public frmHScodemapping frmHScodemapping
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmHScodemapping = Create__Instance__(m_frmHScodemapping);
				return m_frmHScodemapping;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmHScodemapping)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmHScodemapping);
				}
			}
		}

		public frmImageViewer frmImageViewer
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmImageViewer = Create__Instance__(m_frmImageViewer);
				return m_frmImageViewer;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmImageViewer)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmImageViewer);
				}
			}
		}

		public frmImportDiscountConfigurations frmImportDiscountConfigurations
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmImportDiscountConfigurations = Create__Instance__(m_frmImportDiscountConfigurations);
				return m_frmImportDiscountConfigurations;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmImportDiscountConfigurations)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmImportDiscountConfigurations);
				}
			}
		}

		public frmImportExportConfiguration frmImportExportConfiguration
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmImportExportConfiguration = Create__Instance__(m_frmImportExportConfiguration);
				return m_frmImportExportConfiguration;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmImportExportConfiguration)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmImportExportConfiguration);
				}
			}
		}

		public frmInputBox frmInputBox
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmInputBox = Create__Instance__(m_frmInputBox);
				return m_frmInputBox;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmInputBox)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmInputBox);
				}
			}
		}

		public frmInputRedemptionPassword frmInputRedemptionPassword
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmInputRedemptionPassword = Create__Instance__(m_frmInputRedemptionPassword);
				return m_frmInputRedemptionPassword;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmInputRedemptionPassword)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmInputRedemptionPassword);
				}
			}
		}

		public frmInstanceMenu frmInstanceMenu
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmInstanceMenu = Create__Instance__(m_frmInstanceMenu);
				return m_frmInstanceMenu;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmInstanceMenu)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmInstanceMenu);
				}
			}
		}

		public frmIntegrationLogReport frmIntegrationLogReport
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmIntegrationLogReport = Create__Instance__(m_frmIntegrationLogReport);
				return m_frmIntegrationLogReport;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmIntegrationLogReport)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmIntegrationLogReport);
				}
			}
		}

		public frmInventoryAdjustment frmInventoryAdjustment
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmInventoryAdjustment = Create__Instance__(m_frmInventoryAdjustment);
				return m_frmInventoryAdjustment;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmInventoryAdjustment)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmInventoryAdjustment);
				}
			}
		}

		public frmInventoryAgeingReport frmInventoryAgeingReport
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmInventoryAgeingReport = Create__Instance__(m_frmInventoryAgeingReport);
				return m_frmInventoryAgeingReport;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmInventoryAgeingReport)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmInventoryAgeingReport);
				}
			}
		}

		public frmInventoryAgeingReport_SaleBased frmInventoryAgeingReport_SaleBased
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmInventoryAgeingReport_SaleBased = Create__Instance__(m_frmInventoryAgeingReport_SaleBased);
				return m_frmInventoryAgeingReport_SaleBased;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmInventoryAgeingReport_SaleBased)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmInventoryAgeingReport_SaleBased);
				}
			}
		}

		public frmInventoryAverageCostReport frmInventoryAverageCostReport
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmInventoryAverageCostReport = Create__Instance__(m_frmInventoryAverageCostReport);
				return m_frmInventoryAverageCostReport;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmInventoryAverageCostReport)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmInventoryAverageCostReport);
				}
			}
		}

		public frmInventoryLevelTemplate frmInventoryLevelTemplate
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmInventoryLevelTemplate = Create__Instance__(m_frmInventoryLevelTemplate);
				return m_frmInventoryLevelTemplate;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmInventoryLevelTemplate)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmInventoryLevelTemplate);
				}
			}
		}

		public frmInventoryMappingReport frmInventoryMappingReport
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmInventoryMappingReport = Create__Instance__(m_frmInventoryMappingReport);
				return m_frmInventoryMappingReport;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmInventoryMappingReport)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmInventoryMappingReport);
				}
			}
		}

		public frmInventoryMatrixSnapshot frmInventoryMatrixSnapshot
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmInventoryMatrixSnapshot = Create__Instance__(m_frmInventoryMatrixSnapshot);
				return m_frmInventoryMatrixSnapshot;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmInventoryMatrixSnapshot)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmInventoryMatrixSnapshot);
				}
			}
		}

		public frmInventoryViewer frmInventoryViewer
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmInventoryViewer = Create__Instance__(m_frmInventoryViewer);
				return m_frmInventoryViewer;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmInventoryViewer)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmInventoryViewer);
				}
			}
		}

		public frmInvoiceHelp frmInvoiceHelp
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmInvoiceHelp = Create__Instance__(m_frmInvoiceHelp);
				return m_frmInvoiceHelp;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmInvoiceHelp)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmInvoiceHelp);
				}
			}
		}

		public frmInvoiceReports frmInvoiceReports
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmInvoiceReports = Create__Instance__(m_frmInvoiceReports);
				return m_frmInvoiceReports;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmInvoiceReports)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmInvoiceReports);
				}
			}
		}

		public frmItemQtyModification frmItemQtyModification
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmItemQtyModification = Create__Instance__(m_frmItemQtyModification);
				return m_frmItemQtyModification;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmItemQtyModification)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmItemQtyModification);
				}
			}
		}

		public frmIvoicePageSettings frmIvoicePageSettings
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmIvoicePageSettings = Create__Instance__(m_frmIvoicePageSettings);
				return m_frmIvoicePageSettings;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmIvoicePageSettings)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmIvoicePageSettings);
				}
			}
		}

		public frmKIOSK frmKIOSK
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmKIOSK = Create__Instance__(m_frmKIOSK);
				return m_frmKIOSK;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmKIOSK)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmKIOSK);
				}
			}
		}

		public frmKitchenDisplay frmKitchenDisplay
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmKitchenDisplay = Create__Instance__(m_frmKitchenDisplay);
				return m_frmKitchenDisplay;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmKitchenDisplay)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmKitchenDisplay);
				}
			}
		}

		public frmLangScript frmLangScript
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmLangScript = Create__Instance__(m_frmLangScript);
				return m_frmLangScript;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmLangScript)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmLangScript);
				}
			}
		}

		public frmLanguageTranslater frmLanguageTranslater
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmLanguageTranslater = Create__Instance__(m_frmLanguageTranslater);
				return m_frmLanguageTranslater;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmLanguageTranslater)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmLanguageTranslater);
				}
			}
		}

		public frmLaywaymgmt frmLaywaymgmt
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmLaywaymgmt = Create__Instance__(m_frmLaywaymgmt);
				return m_frmLaywaymgmt;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmLaywaymgmt)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmLaywaymgmt);
				}
			}
		}

		public frmLearn frmLearn
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmLearn = Create__Instance__(m_frmLearn);
				return m_frmLearn;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmLearn)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmLearn);
				}
			}
		}

		public frmListBoxFilter frmListBoxFilter
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmListBoxFilter = Create__Instance__(m_frmListBoxFilter);
				return m_frmListBoxFilter;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmListBoxFilter)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmListBoxFilter);
				}
			}
		}

		public frmLNIntegrationLogReport frmLNIntegrationLogReport
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmLNIntegrationLogReport = Create__Instance__(m_frmLNIntegrationLogReport);
				return m_frmLNIntegrationLogReport;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmLNIntegrationLogReport)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmLNIntegrationLogReport);
				}
			}
		}

		public frmLoadingform frmLoadingform
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmLoadingform = Create__Instance__(m_frmLoadingform);
				return m_frmLoadingform;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmLoadingform)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmLoadingform);
				}
			}
		}

		public frmLocationMapping frmLocationMapping
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmLocationMapping = Create__Instance__(m_frmLocationMapping);
				return m_frmLocationMapping;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmLocationMapping)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmLocationMapping);
				}
			}
		}

		public frmLocationMappingPopup frmLocationMappingPopup
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmLocationMappingPopup = Create__Instance__(m_frmLocationMappingPopup);
				return m_frmLocationMappingPopup;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmLocationMappingPopup)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmLocationMappingPopup);
				}
			}
		}

		public frmLogin frmLogin
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmLogin = Create__Instance__(m_frmLogin);
				return m_frmLogin;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmLogin)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmLogin);
				}
			}
		}

		public frmLogisticPartner frmLogisticPartner
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmLogisticPartner = Create__Instance__(m_frmLogisticPartner);
				return m_frmLogisticPartner;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmLogisticPartner)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmLogisticPartner);
				}
			}
		}

		public frmLogViewer frmLogViewer
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmLogViewer = Create__Instance__(m_frmLogViewer);
				return m_frmLogViewer;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmLogViewer)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmLogViewer);
				}
			}
		}

		public frmLostInTransit frmLostInTransit
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmLostInTransit = Create__Instance__(m_frmLostInTransit);
				return m_frmLostInTransit;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmLostInTransit)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmLostInTransit);
				}
			}
		}

		public frmLoyaltyClubSaleReport frmLoyaltyClubSaleReport
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmLoyaltyClubSaleReport = Create__Instance__(m_frmLoyaltyClubSaleReport);
				return m_frmLoyaltyClubSaleReport;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmLoyaltyClubSaleReport)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmLoyaltyClubSaleReport);
				}
			}
		}

		public frmLoyaltyClubThresholdConfigurations frmLoyaltyClubThresholdConfigurations
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmLoyaltyClubThresholdConfigurations = Create__Instance__(m_frmLoyaltyClubThresholdConfigurations);
				return m_frmLoyaltyClubThresholdConfigurations;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmLoyaltyClubThresholdConfigurations)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmLoyaltyClubThresholdConfigurations);
				}
			}
		}

		public frmManageVendorCost frmManageVendorCost
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmManageVendorCost = Create__Instance__(m_frmManageVendorCost);
				return m_frmManageVendorCost;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmManageVendorCost)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmManageVendorCost);
				}
			}
		}

		public frmManufacturedBy frmManufacturedBy
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmManufacturedBy = Create__Instance__(m_frmManufacturedBy);
				return m_frmManufacturedBy;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmManufacturedBy)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmManufacturedBy);
				}
			}
		}

		public frmMasterSTROneToOne frmMasterSTROneToOne
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmMasterSTROneToOne = Create__Instance__(m_frmMasterSTROneToOne);
				return m_frmMasterSTROneToOne;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmMasterSTROneToOne)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmMasterSTROneToOne);
				}
			}
		}

		public frmMasterSTRView frmMasterSTRView
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmMasterSTRView = Create__Instance__(m_frmMasterSTRView);
				return m_frmMasterSTRView;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmMasterSTRView)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmMasterSTRView);
				}
			}
		}

		public frmMasterSTRViewDetail frmMasterSTRViewDetail
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmMasterSTRViewDetail = Create__Instance__(m_frmMasterSTRViewDetail);
				return m_frmMasterSTRViewDetail;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmMasterSTRViewDetail)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmMasterSTRViewDetail);
				}
			}
		}

		public frmMaterialIssuance frmMaterialIssuance
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmMaterialIssuance = Create__Instance__(m_frmMaterialIssuance);
				return m_frmMaterialIssuance;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmMaterialIssuance)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmMaterialIssuance);
				}
			}
		}

		public frmMaterialReturn frmMaterialReturn
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmMaterialReturn = Create__Instance__(m_frmMaterialReturn);
				return m_frmMaterialReturn;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmMaterialReturn)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmMaterialReturn);
				}
			}
		}

		public frmMemberAddressBlockage frmMemberAddressBlockage
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmMemberAddressBlockage = Create__Instance__(m_frmMemberAddressBlockage);
				return m_frmMemberAddressBlockage;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmMemberAddressBlockage)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmMemberAddressBlockage);
				}
			}
		}

		public frmMemberCamplaintHistory frmMemberCamplaintHistory
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmMemberCamplaintHistory = Create__Instance__(m_frmMemberCamplaintHistory);
				return m_frmMemberCamplaintHistory;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmMemberCamplaintHistory)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmMemberCamplaintHistory);
				}
			}
		}

		public frmMemberConfiguration frmMemberConfiguration
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmMemberConfiguration = Create__Instance__(m_frmMemberConfiguration);
				return m_frmMemberConfiguration;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmMemberConfiguration)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmMemberConfiguration);
				}
			}
		}

		public frmMemberPointsBalance frmMemberPointsBalance
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmMemberPointsBalance = Create__Instance__(m_frmMemberPointsBalance);
				return m_frmMemberPointsBalance;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmMemberPointsBalance)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmMemberPointsBalance);
				}
			}
		}

		public frmMemberpointValueAdjustment frmMemberpointValueAdjustment
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmMemberpointValueAdjustment = Create__Instance__(m_frmMemberpointValueAdjustment);
				return m_frmMemberpointValueAdjustment;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmMemberpointValueAdjustment)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmMemberpointValueAdjustment);
				}
			}
		}

		public frmMemberReport frmMemberReport
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmMemberReport = Create__Instance__(m_frmMemberReport);
				return m_frmMemberReport;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmMemberReport)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmMemberReport);
				}
			}
		}

		public frmMemberSaleWithPointDetailReport frmMemberSaleWithPointDetailReport
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmMemberSaleWithPointDetailReport = Create__Instance__(m_frmMemberSaleWithPointDetailReport);
				return m_frmMemberSaleWithPointDetailReport;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmMemberSaleWithPointDetailReport)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmMemberSaleWithPointDetailReport);
				}
			}
		}

		public frmMembershipCardPrinting frmMembershipCardPrinting
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmMembershipCardPrinting = Create__Instance__(m_frmMembershipCardPrinting);
				return m_frmMembershipCardPrinting;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmMembershipCardPrinting)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmMembershipCardPrinting);
				}
			}
		}

		public frmMembershipLetters frmMembershipLetters
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmMembershipLetters = Create__Instance__(m_frmMembershipLetters);
				return m_frmMembershipLetters;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmMembershipLetters)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmMembershipLetters);
				}
			}
		}

		public frmMembershipPolicy frmMembershipPolicy
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmMembershipPolicy = Create__Instance__(m_frmMembershipPolicy);
				return m_frmMembershipPolicy;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmMembershipPolicy)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmMembershipPolicy);
				}
			}
		}

		public frmMemberTransactionHistoryReport frmMemberTransactionHistoryReport
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmMemberTransactionHistoryReport = Create__Instance__(m_frmMemberTransactionHistoryReport);
				return m_frmMemberTransactionHistoryReport;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmMemberTransactionHistoryReport)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmMemberTransactionHistoryReport);
				}
			}
		}

		public frmMemberTypeUpgradationUtility frmMemberTypeUpgradationUtility
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmMemberTypeUpgradationUtility = Create__Instance__(m_frmMemberTypeUpgradationUtility);
				return m_frmMemberTypeUpgradationUtility;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmMemberTypeUpgradationUtility)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmMemberTypeUpgradationUtility);
				}
			}
		}

		public frmMemberWelcome frmMemberWelcome
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmMemberWelcome = Create__Instance__(m_frmMemberWelcome);
				return m_frmMemberWelcome;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmMemberWelcome)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmMemberWelcome);
				}
			}
		}

		public frmMenu frmMenu
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmMenu = Create__Instance__(m_frmMenu);
				return m_frmMenu;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmMenu)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmMenu);
				}
			}
		}

		public frmMeterReport frmMeterReport
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmMeterReport = Create__Instance__(m_frmMeterReport);
				return m_frmMeterReport;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmMeterReport)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmMeterReport);
				}
			}
		}

		public frmMissedSales frmMissedSales
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmMissedSales = Create__Instance__(m_frmMissedSales);
				return m_frmMissedSales;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmMissedSales)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmMissedSales);
				}
			}
		}

		public frmMobilePayment frmMobilePayment
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmMobilePayment = Create__Instance__(m_frmMobilePayment);
				return m_frmMobilePayment;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmMobilePayment)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmMobilePayment);
				}
			}
		}

		public frmMobileSecurityCode frmMobileSecurityCode
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmMobileSecurityCode = Create__Instance__(m_frmMobileSecurityCode);
				return m_frmMobileSecurityCode;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmMobileSecurityCode)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmMobileSecurityCode);
				}
			}
		}

		public frmMobileSecurityOverrideHistory frmMobileSecurityOverrideHistory
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmMobileSecurityOverrideHistory = Create__Instance__(m_frmMobileSecurityOverrideHistory);
				return m_frmMobileSecurityOverrideHistory;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmMobileSecurityOverrideHistory)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmMobileSecurityOverrideHistory);
				}
			}
		}

		public frmMonthlySalesAndStock frmMonthlySalesAndStock
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmMonthlySalesAndStock = Create__Instance__(m_frmMonthlySalesAndStock);
				return m_frmMonthlySalesAndStock;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmMonthlySalesAndStock)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmMonthlySalesAndStock);
				}
			}
		}

		public frmMOQ frmMOQ
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmMOQ = Create__Instance__(m_frmMOQ);
				return m_frmMOQ;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmMOQ)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmMOQ);
				}
			}
		}

		public frmMultiPaymentOptionsPOS frmMultiPaymentOptionsPOS
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmMultiPaymentOptionsPOS = Create__Instance__(m_frmMultiPaymentOptionsPOS);
				return m_frmMultiPaymentOptionsPOS;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmMultiPaymentOptionsPOS)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmMultiPaymentOptionsPOS);
				}
			}
		}

		public frmMultiTierDiscount frmMultiTierDiscount
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmMultiTierDiscount = Create__Instance__(m_frmMultiTierDiscount);
				return m_frmMultiTierDiscount;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmMultiTierDiscount)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmMultiTierDiscount);
				}
			}
		}

		public frmNestedBarcodeLoader frmNestedBarcodeLoader
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmNestedBarcodeLoader = Create__Instance__(m_frmNestedBarcodeLoader);
				return m_frmNestedBarcodeLoader;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmNestedBarcodeLoader)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmNestedBarcodeLoader);
				}
			}
		}

		public frmNewReleaseVersion frmNewReleaseVersion
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmNewReleaseVersion = Create__Instance__(m_frmNewReleaseVersion);
				return m_frmNewReleaseVersion;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmNewReleaseVersion)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmNewReleaseVersion);
				}
			}
		}

		public frmNonPaymentTill frmNonPaymentTill
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmNonPaymentTill = Create__Instance__(m_frmNonPaymentTill);
				return m_frmNonPaymentTill;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmNonPaymentTill)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmNonPaymentTill);
				}
			}
		}

		public frmOffilePosConfiguration frmOffilePosConfiguration
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmOffilePosConfiguration = Create__Instance__(m_frmOffilePosConfiguration);
				return m_frmOffilePosConfiguration;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmOffilePosConfiguration)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmOffilePosConfiguration);
				}
			}
		}

		public frmOfflineSalesTransferSchedule frmOfflineSalesTransferSchedule
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmOfflineSalesTransferSchedule = Create__Instance__(m_frmOfflineSalesTransferSchedule);
				return m_frmOfflineSalesTransferSchedule;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmOfflineSalesTransferSchedule)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmOfflineSalesTransferSchedule);
				}
			}
		}

		public frmOneLoadSalesReport frmOneLoadSalesReport
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmOneLoadSalesReport = Create__Instance__(m_frmOneLoadSalesReport);
				return m_frmOneLoadSalesReport;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmOneLoadSalesReport)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmOneLoadSalesReport);
				}
			}
		}

		public frmOnlineItemsStockReport frmOnlineItemsStockReport
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmOnlineItemsStockReport = Create__Instance__(m_frmOnlineItemsStockReport);
				return m_frmOnlineItemsStockReport;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmOnlineItemsStockReport)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmOnlineItemsStockReport);
				}
			}
		}

		public frmOnlineStore frmOnlineStore
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmOnlineStore = Create__Instance__(m_frmOnlineStore);
				return m_frmOnlineStore;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmOnlineStore)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmOnlineStore);
				}
			}
		}

		public frmOpeningStock frmOpeningStock
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmOpeningStock = Create__Instance__(m_frmOpeningStock);
				return m_frmOpeningStock;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmOpeningStock)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmOpeningStock);
				}
			}
		}

		public frmOperatorPayables frmOperatorPayables
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmOperatorPayables = Create__Instance__(m_frmOperatorPayables);
				return m_frmOperatorPayables;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmOperatorPayables)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmOperatorPayables);
				}
			}
		}

		public frmOracleIntegration frmOracleIntegration
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmOracleIntegration = Create__Instance__(m_frmOracleIntegration);
				return m_frmOracleIntegration;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmOracleIntegration)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmOracleIntegration);
				}
			}
		}

		public frmOrderAnalysisReport frmOrderAnalysisReport
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmOrderAnalysisReport = Create__Instance__(m_frmOrderAnalysisReport);
				return m_frmOrderAnalysisReport;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmOrderAnalysisReport)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmOrderAnalysisReport);
				}
			}
		}

		public frmOrderDay frmOrderDay
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmOrderDay = Create__Instance__(m_frmOrderDay);
				return m_frmOrderDay;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmOrderDay)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmOrderDay);
				}
			}
		}

		public frmOrderType frmOrderType
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmOrderType = Create__Instance__(m_frmOrderType);
				return m_frmOrderType;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmOrderType)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmOrderType);
				}
			}
		}

		public frmOverrideLogin frmOverrideLogin
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmOverrideLogin = Create__Instance__(m_frmOverrideLogin);
				return m_frmOverrideLogin;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmOverrideLogin)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmOverrideLogin);
				}
			}
		}

		public frmOverRidePinCode frmOverRidePinCode
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmOverRidePinCode = Create__Instance__(m_frmOverRidePinCode);
				return m_frmOverRidePinCode;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmOverRidePinCode)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmOverRidePinCode);
				}
			}
		}

		public frmOverrightGLConfiguration frmOverrightGLConfiguration
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmOverrightGLConfiguration = Create__Instance__(m_frmOverrightGLConfiguration);
				return m_frmOverrightGLConfiguration;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmOverrightGLConfiguration)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmOverrightGLConfiguration);
				}
			}
		}

		public frmPartialSchema frmPartialSchema
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmPartialSchema = Create__Instance__(m_frmPartialSchema);
				return m_frmPartialSchema;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmPartialSchema)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmPartialSchema);
				}
			}
		}

		public frmPassword frmPassword
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmPassword = Create__Instance__(m_frmPassword);
				return m_frmPassword;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmPassword)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmPassword);
				}
			}
		}

		public frmPatientQuick frmPatientQuick
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmPatientQuick = Create__Instance__(m_frmPatientQuick);
				return m_frmPatientQuick;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmPatientQuick)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmPatientQuick);
				}
			}
		}

		public frmPaymentThrough543Pay frmPaymentThrough543Pay
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmPaymentThrough543Pay = Create__Instance__(m_frmPaymentThrough543Pay);
				return m_frmPaymentThrough543Pay;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmPaymentThrough543Pay)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmPaymentThrough543Pay);
				}
			}
		}

		public frmPaymentThroughAlifPay frmPaymentThroughAlifPay
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmPaymentThroughAlifPay = Create__Instance__(m_frmPaymentThroughAlifPay);
				return m_frmPaymentThroughAlifPay;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmPaymentThroughAlifPay)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmPaymentThroughAlifPay);
				}
			}
		}

		public frmPaymetOptions frmPaymetOptions
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmPaymetOptions = Create__Instance__(m_frmPaymetOptions);
				return m_frmPaymetOptions;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmPaymetOptions)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmPaymetOptions);
				}
			}
		}

		public frmPendingSTRs frmPendingSTRs
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmPendingSTRs = Create__Instance__(m_frmPendingSTRs);
				return m_frmPendingSTRs;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmPendingSTRs)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmPendingSTRs);
				}
			}
		}

		public frmPeriodicSalesReportWithTax frmPeriodicSalesReportWithTax
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmPeriodicSalesReportWithTax = Create__Instance__(m_frmPeriodicSalesReportWithTax);
				return m_frmPeriodicSalesReportWithTax;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmPeriodicSalesReportWithTax)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmPeriodicSalesReportWithTax);
				}
			}
		}

		public frmPhysicalAduitReport frmPhysicalAduitReport
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmPhysicalAduitReport = Create__Instance__(m_frmPhysicalAduitReport);
				return m_frmPhysicalAduitReport;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmPhysicalAduitReport)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmPhysicalAduitReport);
				}
			}
		}

		public frmPhysicalAudit frmPhysicalAudit
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmPhysicalAudit = Create__Instance__(m_frmPhysicalAudit);
				return m_frmPhysicalAudit;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmPhysicalAudit)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmPhysicalAudit);
				}
			}
		}

		public frmPhysicalAuditReversal frmPhysicalAuditReversal
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmPhysicalAuditReversal = Create__Instance__(m_frmPhysicalAuditReversal);
				return m_frmPhysicalAuditReversal;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmPhysicalAuditReversal)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmPhysicalAuditReversal);
				}
			}
		}

		public frmPhysicalAuditSearch frmPhysicalAuditSearch
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmPhysicalAuditSearch = Create__Instance__(m_frmPhysicalAuditSearch);
				return m_frmPhysicalAuditSearch;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmPhysicalAuditSearch)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmPhysicalAuditSearch);
				}
			}
		}

		public frmPhysicalAuditSession frmPhysicalAuditSession
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmPhysicalAuditSession = Create__Instance__(m_frmPhysicalAuditSession);
				return m_frmPhysicalAuditSession;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmPhysicalAuditSession)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmPhysicalAuditSession);
				}
			}
		}

		public frmPOBudgetLimit frmPOBudgetLimit
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmPOBudgetLimit = Create__Instance__(m_frmPOBudgetLimit);
				return m_frmPOBudgetLimit;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmPOBudgetLimit)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmPOBudgetLimit);
				}
			}
		}

		public frmPODetailPopup frmPODetailPopup
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmPODetailPopup = Create__Instance__(m_frmPODetailPopup);
				return m_frmPODetailPopup;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmPODetailPopup)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmPODetailPopup);
				}
			}
		}

		public frmPoIntransit frmPoIntransit
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmPoIntransit = Create__Instance__(m_frmPoIntransit);
				return m_frmPoIntransit;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmPoIntransit)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmPoIntransit);
				}
			}
		}

		public frmPointRedemption frmPointRedemption
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmPointRedemption = Create__Instance__(m_frmPointRedemption);
				return m_frmPointRedemption;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmPointRedemption)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmPointRedemption);
				}
			}
		}

		public frmPoisonWholeSalesBook frmPoisonWholeSalesBook
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmPoisonWholeSalesBook = Create__Instance__(m_frmPoisonWholeSalesBook);
				return m_frmPoisonWholeSalesBook;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmPoisonWholeSalesBook)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmPoisonWholeSalesBook);
				}
			}
		}

		public frmPOMatrix frmPOMatrix
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmPOMatrix = Create__Instance__(m_frmPOMatrix);
				return m_frmPOMatrix;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmPOMatrix)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmPOMatrix);
				}
			}
		}

		public frmPOS frmPOS
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmPOS = Create__Instance__(m_frmPOS);
				return m_frmPOS;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmPOS)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmPOS);
				}
			}
		}

		public frmPOSCashFlow frmPOSCashFlow
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmPOSCashFlow = Create__Instance__(m_frmPOSCashFlow);
				return m_frmPOSCashFlow;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmPOSCashFlow)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmPOSCashFlow);
				}
			}
		}

		public frmPOSCashManagement frmPOSCashManagement
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmPOSCashManagement = Create__Instance__(m_frmPOSCashManagement);
				return m_frmPOSCashManagement;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmPOSCashManagement)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmPOSCashManagement);
				}
			}
		}

		public frmPOSdetail frmPOSdetail
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmPOSdetail = Create__Instance__(m_frmPOSdetail);
				return m_frmPOSdetail;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmPOSdetail)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmPOSdetail);
				}
			}
		}

		public frmPOSLogin frmPOSLogin
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmPOSLogin = Create__Instance__(m_frmPOSLogin);
				return m_frmPOSLogin;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmPOSLogin)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmPOSLogin);
				}
			}
		}

		public frmPOSProductCodeHelp frmPOSProductCodeHelp
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmPOSProductCodeHelp = Create__Instance__(m_frmPOSProductCodeHelp);
				return m_frmPOSProductCodeHelp;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmPOSProductCodeHelp)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmPOSProductCodeHelp);
				}
			}
		}

		public frmPostDatedEnteries frmPostDatedEnteries
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmPostDatedEnteries = Create__Instance__(m_frmPostDatedEnteries);
				return m_frmPostDatedEnteries;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmPostDatedEnteries)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmPostDatedEnteries);
				}
			}
		}

		public frmPoTemplate frmPoTemplate
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmPoTemplate = Create__Instance__(m_frmPoTemplate);
				return m_frmPoTemplate;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmPoTemplate)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmPoTemplate);
				}
			}
		}

		public frmPOValidityDays frmPOValidityDays
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmPOValidityDays = Create__Instance__(m_frmPOValidityDays);
				return m_frmPOValidityDays;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmPOValidityDays)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmPOValidityDays);
				}
			}
		}

		public frmPracticeSystem frmPracticeSystem
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmPracticeSystem = Create__Instance__(m_frmPracticeSystem);
				return m_frmPracticeSystem;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmPracticeSystem)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmPracticeSystem);
				}
			}
		}

		public frmPrepareDBforSSBServer frmPrepareDBforSSBServer
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmPrepareDBforSSBServer = Create__Instance__(m_frmPrepareDBforSSBServer);
				return m_frmPrepareDBforSSBServer;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmPrepareDBforSSBServer)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmPrepareDBforSSBServer);
				}
			}
		}

		public frmPrintStrs frmPrintStrs
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmPrintStrs = Create__Instance__(m_frmPrintStrs);
				return m_frmPrintStrs;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmPrintStrs)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmPrintStrs);
				}
			}
		}

		public frmPrivilegedCustomer frmPrivilegedCustomer
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmPrivilegedCustomer = Create__Instance__(m_frmPrivilegedCustomer);
				return m_frmPrivilegedCustomer;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmPrivilegedCustomer)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmPrivilegedCustomer);
				}
			}
		}

		public frmProcessingWebstoreSales frmProcessingWebstoreSales
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmProcessingWebstoreSales = Create__Instance__(m_frmProcessingWebstoreSales);
				return m_frmProcessingWebstoreSales;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmProcessingWebstoreSales)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmProcessingWebstoreSales);
				}
			}
		}

		public frmProcessRequisitionReq frmProcessRequisitionReq
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmProcessRequisitionReq = Create__Instance__(m_frmProcessRequisitionReq);
				return m_frmProcessRequisitionReq;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmProcessRequisitionReq)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmProcessRequisitionReq);
				}
			}
		}

		public frmProductAssemblyCreationDismantling frmProductAssemblyCreationDismantling
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmProductAssemblyCreationDismantling = Create__Instance__(m_frmProductAssemblyCreationDismantling);
				return m_frmProductAssemblyCreationDismantling;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmProductAssemblyCreationDismantling)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmProductAssemblyCreationDismantling);
				}
			}
		}

		public frmProductBarcodeReport frmProductBarcodeReport
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmProductBarcodeReport = Create__Instance__(m_frmProductBarcodeReport);
				return m_frmProductBarcodeReport;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmProductBarcodeReport)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmProductBarcodeReport);
				}
			}
		}

		public frmProductBarcodes frmProductBarcodes
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmProductBarcodes = Create__Instance__(m_frmProductBarcodes);
				return m_frmProductBarcodes;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmProductBarcodes)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmProductBarcodes);
				}
			}
		}

		public frmProductCodeHelp frmProductCodeHelp
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmProductCodeHelp = Create__Instance__(m_frmProductCodeHelp);
				return m_frmProductCodeHelp;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmProductCodeHelp)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmProductCodeHelp);
				}
			}
		}

		public frmProductCombosHelp frmProductCombosHelp
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmProductCombosHelp = Create__Instance__(m_frmProductCombosHelp);
				return m_frmProductCombosHelp;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmProductCombosHelp)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmProductCombosHelp);
				}
			}
		}

		public frmProductCostSheet frmProductCostSheet
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmProductCostSheet = Create__Instance__(m_frmProductCostSheet);
				return m_frmProductCostSheet;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmProductCostSheet)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmProductCostSheet);
				}
			}
		}

		public frmProductDefinationKeysHelp frmProductDefinationKeysHelp
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmProductDefinationKeysHelp = Create__Instance__(m_frmProductDefinationKeysHelp);
				return m_frmProductDefinationKeysHelp;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmProductDefinationKeysHelp)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmProductDefinationKeysHelp);
				}
			}
		}

		public frmProductDetail frmProductDetail
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmProductDetail = Create__Instance__(m_frmProductDetail);
				return m_frmProductDetail;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmProductDetail)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmProductDetail);
				}
			}
		}

		public frmProductGrouping frmProductGrouping
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmProductGrouping = Create__Instance__(m_frmProductGrouping);
				return m_frmProductGrouping;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmProductGrouping)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmProductGrouping);
				}
			}
		}

		public frmProductInventoryLevelAndBlock frmProductInventoryLevelAndBlock
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmProductInventoryLevelAndBlock = Create__Instance__(m_frmProductInventoryLevelAndBlock);
				return m_frmProductInventoryLevelAndBlock;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmProductInventoryLevelAndBlock)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmProductInventoryLevelAndBlock);
				}
			}
		}

		public frmProductionSystemConfiguration frmProductionSystemConfiguration
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmProductionSystemConfiguration = Create__Instance__(m_frmProductionSystemConfiguration);
				return m_frmProductionSystemConfiguration;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmProductionSystemConfiguration)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmProductionSystemConfiguration);
				}
			}
		}

		public frmProductLoader frmProductLoader
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmProductLoader = Create__Instance__(m_frmProductLoader);
				return m_frmProductLoader;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmProductLoader)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmProductLoader);
				}
			}
		}

		public frmProductLoaderAttributes frmProductLoaderAttributes
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmProductLoaderAttributes = Create__Instance__(m_frmProductLoaderAttributes);
				return m_frmProductLoaderAttributes;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmProductLoaderAttributes)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmProductLoaderAttributes);
				}
			}
		}

		public frmProductLoder_Medicine frmProductLoder_Medicine
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmProductLoder_Medicine = Create__Instance__(m_frmProductLoder_Medicine);
				return m_frmProductLoder_Medicine;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmProductLoder_Medicine)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmProductLoder_Medicine);
				}
			}
		}

		public frmProductNameDialog frmProductNameDialog
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmProductNameDialog = Create__Instance__(m_frmProductNameDialog);
				return m_frmProductNameDialog;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmProductNameDialog)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmProductNameDialog);
				}
			}
		}

		public frmProductPurchaseHistory frmProductPurchaseHistory
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmProductPurchaseHistory = Create__Instance__(m_frmProductPurchaseHistory);
				return m_frmProductPurchaseHistory;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmProductPurchaseHistory)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmProductPurchaseHistory);
				}
			}
		}

		public frmProductRegisteration frmProductRegisteration
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmProductRegisteration = Create__Instance__(m_frmProductRegisteration);
				return m_frmProductRegisteration;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmProductRegisteration)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmProductRegisteration);
				}
			}
		}

		public frmProductRetailPriceChange frmProductRetailPriceChange
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmProductRetailPriceChange = Create__Instance__(m_frmProductRetailPriceChange);
				return m_frmProductRetailPriceChange;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmProductRetailPriceChange)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmProductRetailPriceChange);
				}
			}
		}

		public frmProductSalesPurchaseHistory frmProductSalesPurchaseHistory
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmProductSalesPurchaseHistory = Create__Instance__(m_frmProductSalesPurchaseHistory);
				return m_frmProductSalesPurchaseHistory;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmProductSalesPurchaseHistory)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmProductSalesPurchaseHistory);
				}
			}
		}

		public frmProductsShifting frmProductsShifting
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmProductsShifting = Create__Instance__(m_frmProductsShifting);
				return m_frmProductsShifting;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmProductsShifting)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmProductsShifting);
				}
			}
		}

		public frmProductSubscriptionExpiry frmProductSubscriptionExpiry
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmProductSubscriptionExpiry = Create__Instance__(m_frmProductSubscriptionExpiry);
				return m_frmProductSubscriptionExpiry;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmProductSubscriptionExpiry)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmProductSubscriptionExpiry);
				}
			}
		}

		public frmProductTemplateHelp frmProductTemplateHelp
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmProductTemplateHelp = Create__Instance__(m_frmProductTemplateHelp);
				return m_frmProductTemplateHelp;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmProductTemplateHelp)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmProductTemplateHelp);
				}
			}
		}

		public frmProductTemplates frmProductTemplates
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmProductTemplates = Create__Instance__(m_frmProductTemplates);
				return m_frmProductTemplates;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmProductTemplates)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmProductTemplates);
				}
			}
		}

		public frmProductVariable1 frmProductVariable1
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmProductVariable1 = Create__Instance__(m_frmProductVariable1);
				return m_frmProductVariable1;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmProductVariable1)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmProductVariable1);
				}
			}
		}

		public frmProductWiseSalesProfitMargin frmProductWiseSalesProfitMargin
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmProductWiseSalesProfitMargin = Create__Instance__(m_frmProductWiseSalesProfitMargin);
				return m_frmProductWiseSalesProfitMargin;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmProductWiseSalesProfitMargin)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmProductWiseSalesProfitMargin);
				}
			}
		}

		public frmProductWiseSalesProfitMarginMC frmProductWiseSalesProfitMarginMC
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmProductWiseSalesProfitMarginMC = Create__Instance__(m_frmProductWiseSalesProfitMarginMC);
				return m_frmProductWiseSalesProfitMarginMC;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmProductWiseSalesProfitMarginMC)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmProductWiseSalesProfitMarginMC);
				}
			}
		}

		public frmProgressbar frmProgressbar
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmProgressbar = Create__Instance__(m_frmProgressbar);
				return m_frmProgressbar;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmProgressbar)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmProgressbar);
				}
			}
		}

		public frmPromoPoints frmPromoPoints
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmPromoPoints = Create__Instance__(m_frmPromoPoints);
				return m_frmPromoPoints;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmPromoPoints)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmPromoPoints);
				}
			}
		}

		public frmPruchasePriceHistory frmPruchasePriceHistory
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmPruchasePriceHistory = Create__Instance__(m_frmPruchasePriceHistory);
				return m_frmPruchasePriceHistory;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmPruchasePriceHistory)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmPruchasePriceHistory);
				}
			}
		}

		public frmPurchaseOrder frmPurchaseOrder
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmPurchaseOrder = Create__Instance__(m_frmPurchaseOrder);
				return m_frmPurchaseOrder;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmPurchaseOrder)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmPurchaseOrder);
				}
			}
		}

		public frmPurchaseReportwithPreviousCostPrice frmPurchaseReportwithPreviousCostPrice
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmPurchaseReportwithPreviousCostPrice = Create__Instance__(m_frmPurchaseReportwithPreviousCostPrice);
				return m_frmPurchaseReportwithPreviousCostPrice;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmPurchaseReportwithPreviousCostPrice)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmPurchaseReportwithPreviousCostPrice);
				}
			}
		}

		public frmPurchaseReturn frmPurchaseReturn
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmPurchaseReturn = Create__Instance__(m_frmPurchaseReturn);
				return m_frmPurchaseReturn;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmPurchaseReturn)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmPurchaseReturn);
				}
			}
		}

		public frmPurchaseReturnMatrix frmPurchaseReturnMatrix
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmPurchaseReturnMatrix = Create__Instance__(m_frmPurchaseReturnMatrix);
				return m_frmPurchaseReturnMatrix;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmPurchaseReturnMatrix)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmPurchaseReturnMatrix);
				}
			}
		}

		public frmPurchaseReturnReport frmPurchaseReturnReport
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmPurchaseReturnReport = Create__Instance__(m_frmPurchaseReturnReport);
				return m_frmPurchaseReturnReport;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmPurchaseReturnReport)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmPurchaseReturnReport);
				}
			}
		}

		public frmPurchaseTalkTimeVoucher frmPurchaseTalkTimeVoucher
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmPurchaseTalkTimeVoucher = Create__Instance__(m_frmPurchaseTalkTimeVoucher);
				return m_frmPurchaseTalkTimeVoucher;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmPurchaseTalkTimeVoucher)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmPurchaseTalkTimeVoucher);
				}
			}
		}

		public frmPurchaseType frmPurchaseType
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmPurchaseType = Create__Instance__(m_frmPurchaseType);
				return m_frmPurchaseType;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmPurchaseType)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmPurchaseType);
				}
			}
		}

		public frmQtyChangeRefund frmQtyChangeRefund
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmQtyChangeRefund = Create__Instance__(m_frmQtyChangeRefund);
				return m_frmQtyChangeRefund;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmQtyChangeRefund)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmQtyChangeRefund);
				}
			}
		}

		public frmQtyDiscDetailPopup frmQtyDiscDetailPopup
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmQtyDiscDetailPopup = Create__Instance__(m_frmQtyDiscDetailPopup);
				return m_frmQtyDiscDetailPopup;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmQtyDiscDetailPopup)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmQtyDiscDetailPopup);
				}
			}
		}

		public frmRdlcViewer frmRdlcViewer
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmRdlcViewer = Create__Instance__(m_frmRdlcViewer);
				return m_frmRdlcViewer;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmRdlcViewer)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmRdlcViewer);
				}
			}
		}

		public frmReceiptsWithFBRInfo frmReceiptsWithFBRInfo
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmReceiptsWithFBRInfo = Create__Instance__(m_frmReceiptsWithFBRInfo);
				return m_frmReceiptsWithFBRInfo;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmReceiptsWithFBRInfo)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmReceiptsWithFBRInfo);
				}
			}
		}

		public frmRecentlyChangedPrices frmRecentlyChangedPrices
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmRecentlyChangedPrices = Create__Instance__(m_frmRecentlyChangedPrices);
				return m_frmRecentlyChangedPrices;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmRecentlyChangedPrices)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmRecentlyChangedPrices);
				}
			}
		}

		public frmRefundProducts frmRefundProducts
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmRefundProducts = Create__Instance__(m_frmRefundProducts);
				return m_frmRefundProducts;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmRefundProducts)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmRefundProducts);
				}
			}
		}

		public frmRegionWiseDefltSupp frmRegionWiseDefltSupp
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmRegionWiseDefltSupp = Create__Instance__(m_frmRegionWiseDefltSupp);
				return m_frmRegionWiseDefltSupp;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmRegionWiseDefltSupp)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmRegionWiseDefltSupp);
				}
			}
		}

		public frmRegisterNewClient frmRegisterNewClient
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmRegisterNewClient = Create__Instance__(m_frmRegisterNewClient);
				return m_frmRegisterNewClient;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmRegisterNewClient)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmRegisterNewClient);
				}
			}
		}

		public frmRegisterProduct frmRegisterProduct
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmRegisterProduct = Create__Instance__(m_frmRegisterProduct);
				return m_frmRegisterProduct;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmRegisterProduct)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmRegisterProduct);
				}
			}
		}

		public frmRegisterTour frmRegisterTour
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmRegisterTour = Create__Instance__(m_frmRegisterTour);
				return m_frmRegisterTour;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmRegisterTour)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmRegisterTour);
				}
			}
		}

		public frmReindex frmReindex
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmReindex = Create__Instance__(m_frmReindex);
				return m_frmReindex;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmReindex)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmReindex);
				}
			}
		}

		public frmReleaseUpdate frmReleaseUpdate
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmReleaseUpdate = Create__Instance__(m_frmReleaseUpdate);
				return m_frmReleaseUpdate;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmReleaseUpdate)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmReleaseUpdate);
				}
			}
		}

		public frmReplication frmReplication
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmReplication = Create__Instance__(m_frmReplication);
				return m_frmReplication;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmReplication)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmReplication);
				}
			}
		}

		public frmReplicationLog frmReplicationLog
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmReplicationLog = Create__Instance__(m_frmReplicationLog);
				return m_frmReplicationLog;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmReplicationLog)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmReplicationLog);
				}
			}
		}

		public frmReplicationReport frmReplicationReport
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmReplicationReport = Create__Instance__(m_frmReplicationReport);
				return m_frmReplicationReport;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmReplicationReport)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmReplicationReport);
				}
			}
		}

		public frmReportAlertsHelp frmReportAlertsHelp
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmReportAlertsHelp = Create__Instance__(m_frmReportAlertsHelp);
				return m_frmReportAlertsHelp;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmReportAlertsHelp)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmReportAlertsHelp);
				}
			}
		}

		public frmReportTemplate frmReportTemplate
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmReportTemplate = Create__Instance__(m_frmReportTemplate);
				return m_frmReportTemplate;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmReportTemplate)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmReportTemplate);
				}
			}
		}

		public frmRequisitionDetailPopup frmRequisitionDetailPopup
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmRequisitionDetailPopup = Create__Instance__(m_frmRequisitionDetailPopup);
				return m_frmRequisitionDetailPopup;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmRequisitionDetailPopup)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmRequisitionDetailPopup);
				}
			}
		}

		public frmRequisitionRequest frmRequisitionRequest
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmRequisitionRequest = Create__Instance__(m_frmRequisitionRequest);
				return m_frmRequisitionRequest;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmRequisitionRequest)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmRequisitionRequest);
				}
			}
		}

		public frmReserveTable frmReserveTable
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmReserveTable = Create__Instance__(m_frmReserveTable);
				return m_frmReserveTable;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmReserveTable)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmReserveTable);
				}
			}
		}

		public frmRestaurantConfig frmRestaurantConfig
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmRestaurantConfig = Create__Instance__(m_frmRestaurantConfig);
				return m_frmRestaurantConfig;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmRestaurantConfig)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmRestaurantConfig);
				}
			}
		}

		public frmRestaurantDashboard frmRestaurantDashboard
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmRestaurantDashboard = Create__Instance__(m_frmRestaurantDashboard);
				return m_frmRestaurantDashboard;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmRestaurantDashboard)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmRestaurantDashboard);
				}
			}
		}

		public frmRestaurantOrderTracking frmRestaurantOrderTracking
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmRestaurantOrderTracking = Create__Instance__(m_frmRestaurantOrderTracking);
				return m_frmRestaurantOrderTracking;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmRestaurantOrderTracking)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmRestaurantOrderTracking);
				}
			}
		}

		public frmRestaurantSalesReport frmRestaurantSalesReport
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmRestaurantSalesReport = Create__Instance__(m_frmRestaurantSalesReport);
				return m_frmRestaurantSalesReport;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmRestaurantSalesReport)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmRestaurantSalesReport);
				}
			}
		}

		public frmRestaurantSplitBill frmRestaurantSplitBill
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmRestaurantSplitBill = Create__Instance__(m_frmRestaurantSplitBill);
				return m_frmRestaurantSplitBill;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmRestaurantSplitBill)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmRestaurantSplitBill);
				}
			}
		}

		public frmRetailTourismInformation frmRetailTourismInformation
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmRetailTourismInformation = Create__Instance__(m_frmRetailTourismInformation);
				return m_frmRetailTourismInformation;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmRetailTourismInformation)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmRetailTourismInformation);
				}
			}
		}

		public frmRetailTourismNationWiseReport frmRetailTourismNationWiseReport
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmRetailTourismNationWiseReport = Create__Instance__(m_frmRetailTourismNationWiseReport);
				return m_frmRetailTourismNationWiseReport;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmRetailTourismNationWiseReport)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmRetailTourismNationWiseReport);
				}
			}
		}

		public frmReturnReasons frmReturnReasons
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmReturnReasons = Create__Instance__(m_frmReturnReasons);
				return m_frmReturnReasons;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmReturnReasons)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmReturnReasons);
				}
			}
		}

		public frmReviewRequisitions frmReviewRequisitions
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmReviewRequisitions = Create__Instance__(m_frmReviewRequisitions);
				return m_frmReviewRequisitions;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmReviewRequisitions)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmReviewRequisitions);
				}
			}
		}

		public frmRewardPromoPoints frmRewardPromoPoints
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmRewardPromoPoints = Create__Instance__(m_frmRewardPromoPoints);
				return m_frmRewardPromoPoints;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmRewardPromoPoints)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmRewardPromoPoints);
				}
			}
		}

		public frmRFIDControl frmRFIDControl
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmRFIDControl = Create__Instance__(m_frmRFIDControl);
				return m_frmRFIDControl;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmRFIDControl)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmRFIDControl);
				}
			}
		}

		public frmRFIDMapping frmRFIDMapping
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmRFIDMapping = Create__Instance__(m_frmRFIDMapping);
				return m_frmRFIDMapping;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmRFIDMapping)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmRFIDMapping);
				}
			}
		}

		public frmRFIDTrackingReport frmRFIDTrackingReport
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmRFIDTrackingReport = Create__Instance__(m_frmRFIDTrackingReport);
				return m_frmRFIDTrackingReport;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmRFIDTrackingReport)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmRFIDTrackingReport);
				}
			}
		}

		public frmRPO frmRPO
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmRPO = Create__Instance__(m_frmRPO);
				return m_frmRPO;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmRPO)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmRPO);
				}
			}
		}

		public frmRPOReport frmRPOReport
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmRPOReport = Create__Instance__(m_frmRPOReport);
				return m_frmRPOReport;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmRPOReport)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmRPOReport);
				}
			}
		}

		public frmRptAreaDetail frmRptAreaDetail
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmRptAreaDetail = Create__Instance__(m_frmRptAreaDetail);
				return m_frmRptAreaDetail;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmRptAreaDetail)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmRptAreaDetail);
				}
			}
		}

		public frmRptAreaWiseSale frmRptAreaWiseSale
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmRptAreaWiseSale = Create__Instance__(m_frmRptAreaWiseSale);
				return m_frmRptAreaWiseSale;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmRptAreaWiseSale)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmRptAreaWiseSale);
				}
			}
		}

		public frmRptAreaWiseStock frmRptAreaWiseStock
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmRptAreaWiseStock = Create__Instance__(m_frmRptAreaWiseStock);
				return m_frmRptAreaWiseStock;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmRptAreaWiseStock)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmRptAreaWiseStock);
				}
			}
		}

		public frmRptBlockProducts frmRptBlockProducts
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmRptBlockProducts = Create__Instance__(m_frmRptBlockProducts);
				return m_frmRptBlockProducts;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmRptBlockProducts)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmRptBlockProducts);
				}
			}
		}

		public frmRptCustomerProfile frmRptCustomerProfile
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmRptCustomerProfile = Create__Instance__(m_frmRptCustomerProfile);
				return m_frmRptCustomerProfile;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmRptCustomerProfile)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmRptCustomerProfile);
				}
			}
		}

		public frmRptCustomerProfitability frmRptCustomerProfitability
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmRptCustomerProfitability = Create__Instance__(m_frmRptCustomerProfitability);
				return m_frmRptCustomerProfitability;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmRptCustomerProfitability)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmRptCustomerProfitability);
				}
			}
		}

		public frmrptEmployeeAttendance frmrptEmployeeAttendance
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmrptEmployeeAttendance = Create__Instance__(m_frmrptEmployeeAttendance);
				return m_frmrptEmployeeAttendance;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmrptEmployeeAttendance)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmrptEmployeeAttendance);
				}
			}
		}

		public frmRptEnhancedPOSCashDifference frmRptEnhancedPOSCashDifference
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmRptEnhancedPOSCashDifference = Create__Instance__(m_frmRptEnhancedPOSCashDifference);
				return m_frmRptEnhancedPOSCashDifference;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmRptEnhancedPOSCashDifference)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmRptEnhancedPOSCashDifference);
				}
			}
		}

		public frmrptGMROI frmrptGMROI
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmrptGMROI = Create__Instance__(m_frmrptGMROI);
				return m_frmrptGMROI;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmrptGMROI)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmrptGMROI);
				}
			}
		}

		public frmRptGrnDateWiseReport frmRptGrnDateWiseReport
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmRptGrnDateWiseReport = Create__Instance__(m_frmRptGrnDateWiseReport);
				return m_frmRptGrnDateWiseReport;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmRptGrnDateWiseReport)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmRptGrnDateWiseReport);
				}
			}
		}

		public frmRptGrnDateWiseReportMC frmRptGrnDateWiseReportMC
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmRptGrnDateWiseReportMC = Create__Instance__(m_frmRptGrnDateWiseReportMC);
				return m_frmRptGrnDateWiseReportMC;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmRptGrnDateWiseReportMC)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmRptGrnDateWiseReportMC);
				}
			}
		}

		public frmRptGrnReport frmRptGrnReport
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmRptGrnReport = Create__Instance__(m_frmRptGrnReport);
				return m_frmRptGrnReport;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmRptGrnReport)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmRptGrnReport);
				}
			}
		}

		public frmRptInTransitStock frmRptInTransitStock
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmRptInTransitStock = Create__Instance__(m_frmRptInTransitStock);
				return m_frmRptInTransitStock;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmRptInTransitStock)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmRptInTransitStock);
				}
			}
		}

		public frmRptPOSCashDifference frmRptPOSCashDifference
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmRptPOSCashDifference = Create__Instance__(m_frmRptPOSCashDifference);
				return m_frmRptPOSCashDifference;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmRptPOSCashDifference)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmRptPOSCashDifference);
				}
			}
		}

		public frmRptPurchaseDetail frmRptPurchaseDetail
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmRptPurchaseDetail = Create__Instance__(m_frmRptPurchaseDetail);
				return m_frmRptPurchaseDetail;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmRptPurchaseDetail)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmRptPurchaseDetail);
				}
			}
		}

		public frmRptPurchaseOrderDetail frmRptPurchaseOrderDetail
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmRptPurchaseOrderDetail = Create__Instance__(m_frmRptPurchaseOrderDetail);
				return m_frmRptPurchaseOrderDetail;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmRptPurchaseOrderDetail)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmRptPurchaseOrderDetail);
				}
			}
		}

		public frmRptStockMasterReportForMultiStore frmRptStockMasterReportForMultiStore
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmRptStockMasterReportForMultiStore = Create__Instance__(m_frmRptStockMasterReportForMultiStore);
				return m_frmRptStockMasterReportForMultiStore;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmRptStockMasterReportForMultiStore)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmRptStockMasterReportForMultiStore);
				}
			}
		}

		public frmRptSTRDetail frmRptSTRDetail
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmRptSTRDetail = Create__Instance__(m_frmRptSTRDetail);
				return m_frmRptSTRDetail;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmRptSTRDetail)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmRptSTRDetail);
				}
			}
		}

		public frmRptSTRRequestDetail frmRptSTRRequestDetail
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmRptSTRRequestDetail = Create__Instance__(m_frmRptSTRRequestDetail);
				return m_frmRptSTRRequestDetail;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmRptSTRRequestDetail)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmRptSTRRequestDetail);
				}
			}
		}

		public frmSaleAndReturn frmSaleAndReturn
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmSaleAndReturn = Create__Instance__(m_frmSaleAndReturn);
				return m_frmSaleAndReturn;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmSaleAndReturn)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmSaleAndReturn);
				}
			}
		}

		public frmSaleAndReturnHistory frmSaleAndReturnHistory
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmSaleAndReturnHistory = Create__Instance__(m_frmSaleAndReturnHistory);
				return m_frmSaleAndReturnHistory;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmSaleAndReturnHistory)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmSaleAndReturnHistory);
				}
			}
		}

		public frmSaleAndReturnKeysHelp frmSaleAndReturnKeysHelp
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmSaleAndReturnKeysHelp = Create__Instance__(m_frmSaleAndReturnKeysHelp);
				return m_frmSaleAndReturnKeysHelp;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmSaleAndReturnKeysHelp)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmSaleAndReturnKeysHelp);
				}
			}
		}

		public frmSaleAndStockReport frmSaleAndStockReport
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmSaleAndStockReport = Create__Instance__(m_frmSaleAndStockReport);
				return m_frmSaleAndStockReport;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmSaleAndStockReport)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmSaleAndStockReport);
				}
			}
		}

		public frmSaleByCampaign frmSaleByCampaign
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmSaleByCampaign = Create__Instance__(m_frmSaleByCampaign);
				return m_frmSaleByCampaign;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmSaleByCampaign)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmSaleByCampaign);
				}
			}
		}

		public frmSaleCompletePopup frmSaleCompletePopup
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmSaleCompletePopup = Create__Instance__(m_frmSaleCompletePopup);
				return m_frmSaleCompletePopup;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmSaleCompletePopup)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmSaleCompletePopup);
				}
			}
		}

		public frmSaleCriteria frmSaleCriteria
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmSaleCriteria = Create__Instance__(m_frmSaleCriteria);
				return m_frmSaleCriteria;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmSaleCriteria)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmSaleCriteria);
				}
			}
		}

		public frmSaleReason frmSaleReason
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmSaleReason = Create__Instance__(m_frmSaleReason);
				return m_frmSaleReason;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmSaleReason)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmSaleReason);
				}
			}
		}

		public frmSaleReturnNumber frmSaleReturnNumber
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmSaleReturnNumber = Create__Instance__(m_frmSaleReturnNumber);
				return m_frmSaleReturnNumber;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmSaleReturnNumber)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmSaleReturnNumber);
				}
			}
		}

		public frmSalesAdvanceOrderGridBaseReport frmSalesAdvanceOrderGridBaseReport
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmSalesAdvanceOrderGridBaseReport = Create__Instance__(m_frmSalesAdvanceOrderGridBaseReport);
				return m_frmSalesAdvanceOrderGridBaseReport;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmSalesAdvanceOrderGridBaseReport)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmSalesAdvanceOrderGridBaseReport);
				}
			}
		}

		public frmSalesAnalysisReport frmSalesAnalysisReport
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmSalesAnalysisReport = Create__Instance__(m_frmSalesAnalysisReport);
				return m_frmSalesAnalysisReport;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmSalesAnalysisReport)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmSalesAnalysisReport);
				}
			}
		}

		public frmSalesAuditReport frmSalesAuditReport
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmSalesAuditReport = Create__Instance__(m_frmSalesAuditReport);
				return m_frmSalesAuditReport;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmSalesAuditReport)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmSalesAuditReport);
				}
			}
		}

		public frmsalesByCompanyMonthly frmsalesByCompanyMonthly
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmsalesByCompanyMonthly = Create__Instance__(m_frmsalesByCompanyMonthly);
				return m_frmsalesByCompanyMonthly;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmsalesByCompanyMonthly)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmsalesByCompanyMonthly);
				}
			}
		}

		public frmSalesByTourArrival frmSalesByTourArrival
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmSalesByTourArrival = Create__Instance__(m_frmSalesByTourArrival);
				return m_frmSalesByTourArrival;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmSalesByTourArrival)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmSalesByTourArrival);
				}
			}
		}

		public frmSalesExporter frmSalesExporter
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmSalesExporter = Create__Instance__(m_frmSalesExporter);
				return m_frmSalesExporter;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmSalesExporter)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmSalesExporter);
				}
			}
		}

		public frmSalesPersonCommission frmSalesPersonCommission
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmSalesPersonCommission = Create__Instance__(m_frmSalesPersonCommission);
				return m_frmSalesPersonCommission;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmSalesPersonCommission)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmSalesPersonCommission);
				}
			}
		}

		public frmSalesPersonCommissionReport frmSalesPersonCommissionReport
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmSalesPersonCommissionReport = Create__Instance__(m_frmSalesPersonCommissionReport);
				return m_frmSalesPersonCommissionReport;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmSalesPersonCommissionReport)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmSalesPersonCommissionReport);
				}
			}
		}

		public frmSalespersonCommissionSlab frmSalespersonCommissionSlab
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmSalespersonCommissionSlab = Create__Instance__(m_frmSalespersonCommissionSlab);
				return m_frmSalespersonCommissionSlab;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmSalespersonCommissionSlab)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmSalespersonCommissionSlab);
				}
			}
		}

		public frmSalespersonPayment frmSalespersonPayment
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmSalespersonPayment = Create__Instance__(m_frmSalespersonPayment);
				return m_frmSalespersonPayment;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmSalespersonPayment)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmSalespersonPayment);
				}
			}
		}

		public frmSalesStatus frmSalesStatus
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmSalesStatus = Create__Instance__(m_frmSalesStatus);
				return m_frmSalesStatus;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmSalesStatus)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmSalesStatus);
				}
			}
		}

		public frmSalesTransfer frmSalesTransfer
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmSalesTransfer = Create__Instance__(m_frmSalesTransfer);
				return m_frmSalesTransfer;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmSalesTransfer)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmSalesTransfer);
				}
			}
		}

		public frmSAPIntegration frmSAPIntegration
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmSAPIntegration = Create__Instance__(m_frmSAPIntegration);
				return m_frmSAPIntegration;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmSAPIntegration)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmSAPIntegration);
				}
			}
		}

		public frmScreenLock frmScreenLock
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmScreenLock = Create__Instance__(m_frmScreenLock);
				return m_frmScreenLock;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmScreenLock)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmScreenLock);
				}
			}
		}

		public frmSearchProduct frmSearchProduct
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmSearchProduct = Create__Instance__(m_frmSearchProduct);
				return m_frmSearchProduct;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmSearchProduct)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmSearchProduct);
				}
			}
		}

		public frmSearchReceiptPopup frmSearchReceiptPopup
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmSearchReceiptPopup = Create__Instance__(m_frmSearchReceiptPopup);
				return m_frmSearchReceiptPopup;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmSearchReceiptPopup)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmSearchReceiptPopup);
				}
			}
		}

		public frmSearchXMLFile frmSearchXMLFile
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmSearchXMLFile = Create__Instance__(m_frmSearchXMLFile);
				return m_frmSearchXMLFile;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmSearchXMLFile)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmSearchXMLFile);
				}
			}
		}

		public frmSelectShopDialogBox frmSelectShopDialogBox
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmSelectShopDialogBox = Create__Instance__(m_frmSelectShopDialogBox);
				return m_frmSelectShopDialogBox;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmSelectShopDialogBox)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmSelectShopDialogBox);
				}
			}
		}

		public frmSendEmail frmSendEmail
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmSendEmail = Create__Instance__(m_frmSendEmail);
				return m_frmSendEmail;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmSendEmail)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmSendEmail);
				}
			}
		}

		public frmSerializedInventory frmSerializedInventory
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmSerializedInventory = Create__Instance__(m_frmSerializedInventory);
				return m_frmSerializedInventory;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmSerializedInventory)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmSerializedInventory);
				}
			}
		}

		public frmSessionAdjustment frmSessionAdjustment
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmSessionAdjustment = Create__Instance__(m_frmSessionAdjustment);
				return m_frmSessionAdjustment;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmSessionAdjustment)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmSessionAdjustment);
				}
			}
		}

		public frmSessionOperations frmSessionOperations
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmSessionOperations = Create__Instance__(m_frmSessionOperations);
				return m_frmSessionOperations;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmSessionOperations)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmSessionOperations);
				}
			}
		}

		public frmSetCommisions frmSetCommisions
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmSetCommisions = Create__Instance__(m_frmSetCommisions);
				return m_frmSetCommisions;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmSetCommisions)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmSetCommisions);
				}
			}
		}

		public frmSetIdentityValue frmSetIdentityValue
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmSetIdentityValue = Create__Instance__(m_frmSetIdentityValue);
				return m_frmSetIdentityValue;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmSetIdentityValue)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmSetIdentityValue);
				}
			}
		}

		public frmSetItemAverageCostPrice frmSetItemAverageCostPrice
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmSetItemAverageCostPrice = Create__Instance__(m_frmSetItemAverageCostPrice);
				return m_frmSetItemAverageCostPrice;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmSetItemAverageCostPrice)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmSetItemAverageCostPrice);
				}
			}
		}

		public frmSetProductStatus frmSetProductStatus
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmSetProductStatus = Create__Instance__(m_frmSetProductStatus);
				return m_frmSetProductStatus;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmSetProductStatus)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmSetProductStatus);
				}
			}
		}

		public frmSetupOnlineStore frmSetupOnlineStore
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmSetupOnlineStore = Create__Instance__(m_frmSetupOnlineStore);
				return m_frmSetupOnlineStore;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmSetupOnlineStore)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmSetupOnlineStore);
				}
			}
		}

		public frmShopAccountClosing frmShopAccountClosing
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmShopAccountClosing = Create__Instance__(m_frmShopAccountClosing);
				return m_frmShopAccountClosing;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmShopAccountClosing)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmShopAccountClosing);
				}
			}
		}

		public frmShopAccountingTransaction frmShopAccountingTransaction
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmShopAccountingTransaction = Create__Instance__(m_frmShopAccountingTransaction);
				return m_frmShopAccountingTransaction;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmShopAccountingTransaction)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmShopAccountingTransaction);
				}
			}
		}

		public frmShopAuditing frmShopAuditing
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmShopAuditing = Create__Instance__(m_frmShopAuditing);
				return m_frmShopAuditing;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmShopAuditing)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmShopAuditing);
				}
			}
		}

		public frmShopBankDepositReport frmShopBankDepositReport
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmShopBankDepositReport = Create__Instance__(m_frmShopBankDepositReport);
				return m_frmShopBankDepositReport;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmShopBankDepositReport)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmShopBankDepositReport);
				}
			}
		}

		public frmShopBasedOrderReport frmShopBasedOrderReport
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmShopBasedOrderReport = Create__Instance__(m_frmShopBasedOrderReport);
				return m_frmShopBasedOrderReport;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmShopBasedOrderReport)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmShopBasedOrderReport);
				}
			}
		}

		public frmShopCashManagment frmShopCashManagment
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmShopCashManagment = Create__Instance__(m_frmShopCashManagment);
				return m_frmShopCashManagment;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmShopCashManagment)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmShopCashManagment);
				}
			}
		}

		public frmShopContactNumbers frmShopContactNumbers
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmShopContactNumbers = Create__Instance__(m_frmShopContactNumbers);
				return m_frmShopContactNumbers;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmShopContactNumbers)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmShopContactNumbers);
				}
			}
		}

		public frmShopCreditCardBankReport frmShopCreditCardBankReport
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmShopCreditCardBankReport = Create__Instance__(m_frmShopCreditCardBankReport);
				return m_frmShopCreditCardBankReport;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmShopCreditCardBankReport)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmShopCreditCardBankReport);
				}
			}
		}

		public frmShopCreditCardBankReportA frmShopCreditCardBankReportA
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmShopCreditCardBankReportA = Create__Instance__(m_frmShopCreditCardBankReportA);
				return m_frmShopCreditCardBankReportA;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmShopCreditCardBankReportA)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmShopCreditCardBankReportA);
				}
			}
		}

		public frmShopDailyPOSClosing frmShopDailyPOSClosing
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmShopDailyPOSClosing = Create__Instance__(m_frmShopDailyPOSClosing);
				return m_frmShopDailyPOSClosing;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmShopDailyPOSClosing)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmShopDailyPOSClosing);
				}
			}
		}

		public frmShopDeviceConfig frmShopDeviceConfig
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmShopDeviceConfig = Create__Instance__(m_frmShopDeviceConfig);
				return m_frmShopDeviceConfig;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmShopDeviceConfig)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmShopDeviceConfig);
				}
			}
		}

		public frmShopExpenseReport frmShopExpenseReport
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmShopExpenseReport = Create__Instance__(m_frmShopExpenseReport);
				return m_frmShopExpenseReport;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmShopExpenseReport)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmShopExpenseReport);
				}
			}
		}

		public frmShopifyDataValidation frmShopifyDataValidation
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmShopifyDataValidation = Create__Instance__(m_frmShopifyDataValidation);
				return m_frmShopifyDataValidation;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmShopifyDataValidation)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmShopifyDataValidation);
				}
			}
		}

		public frmShopInventoryAudit frmShopInventoryAudit
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmShopInventoryAudit = Create__Instance__(m_frmShopInventoryAudit);
				return m_frmShopInventoryAudit;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmShopInventoryAudit)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmShopInventoryAudit);
				}
			}
		}

		public frmShopInventoryMatrix frmShopInventoryMatrix
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmShopInventoryMatrix = Create__Instance__(m_frmShopInventoryMatrix);
				return m_frmShopInventoryMatrix;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmShopInventoryMatrix)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmShopInventoryMatrix);
				}
			}
		}

		public frmShopMapping frmShopMapping
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmShopMapping = Create__Instance__(m_frmShopMapping);
				return m_frmShopMapping;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmShopMapping)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmShopMapping);
				}
			}
		}

		public frmShopMessages frmShopMessages
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmShopMessages = Create__Instance__(m_frmShopMessages);
				return m_frmShopMessages;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmShopMessages)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmShopMessages);
				}
			}
		}

		public frmShopOpenningBalanceForCreditCardAndFrenchise frmShopOpenningBalanceForCreditCardAndFrenchise
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmShopOpenningBalanceForCreditCardAndFrenchise = Create__Instance__(m_frmShopOpenningBalanceForCreditCardAndFrenchise);
				return m_frmShopOpenningBalanceForCreditCardAndFrenchise;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmShopOpenningBalanceForCreditCardAndFrenchise)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmShopOpenningBalanceForCreditCardAndFrenchise);
				}
			}
		}

		public frmShopPriorityTemplate frmShopPriorityTemplate
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmShopPriorityTemplate = Create__Instance__(m_frmShopPriorityTemplate);
				return m_frmShopPriorityTemplate;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmShopPriorityTemplate)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmShopPriorityTemplate);
				}
			}
		}

		public frmShopReIndex frmShopReIndex
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmShopReIndex = Create__Instance__(m_frmShopReIndex);
				return m_frmShopReIndex;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmShopReIndex)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmShopReIndex);
				}
			}
		}

		public frmShopReplicationStatusReport frmShopReplicationStatusReport
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmShopReplicationStatusReport = Create__Instance__(m_frmShopReplicationStatusReport);
				return m_frmShopReplicationStatusReport;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmShopReplicationStatusReport)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmShopReplicationStatusReport);
				}
			}
		}

		public frmShopSalesTaxReport frmShopSalesTaxReport
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmShopSalesTaxReport = Create__Instance__(m_frmShopSalesTaxReport);
				return m_frmShopSalesTaxReport;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmShopSalesTaxReport)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmShopSalesTaxReport);
				}
			}
		}

		public frmShopSalesTaxReportA frmShopSalesTaxReportA
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmShopSalesTaxReportA = Create__Instance__(m_frmShopSalesTaxReportA);
				return m_frmShopSalesTaxReportA;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmShopSalesTaxReportA)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmShopSalesTaxReportA);
				}
			}
		}

		public frmShopSalewithPointsSystem frmShopSalewithPointsSystem
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmShopSalewithPointsSystem = Create__Instance__(m_frmShopSalewithPointsSystem);
				return m_frmShopSalewithPointsSystem;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmShopSalewithPointsSystem)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmShopSalewithPointsSystem);
				}
			}
		}

		public frmShopSelectionHelp frmShopSelectionHelp
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmShopSelectionHelp = Create__Instance__(m_frmShopSelectionHelp);
				return m_frmShopSelectionHelp;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmShopSelectionHelp)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmShopSelectionHelp);
				}
			}
		}

		public frmShopStockAudit frmShopStockAudit
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmShopStockAudit = Create__Instance__(m_frmShopStockAudit);
				return m_frmShopStockAudit;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmShopStockAudit)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmShopStockAudit);
				}
			}
		}

		public frmShopSTRrequest frmShopSTRrequest
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmShopSTRrequest = Create__Instance__(m_frmShopSTRrequest);
				return m_frmShopSTRrequest;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmShopSTRrequest)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmShopSTRrequest);
				}
			}
		}

		public frmShopVoucherGeneration frmShopVoucherGeneration
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmShopVoucherGeneration = Create__Instance__(m_frmShopVoucherGeneration);
				return m_frmShopVoucherGeneration;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmShopVoucherGeneration)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmShopVoucherGeneration);
				}
			}
		}

		public frmShopWastage frmShopWastage
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmShopWastage = Create__Instance__(m_frmShopWastage);
				return m_frmShopWastage;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmShopWastage)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmShopWastage);
				}
			}
		}

		public frmShowDetail frmShowDetail
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmShowDetail = Create__Instance__(m_frmShowDetail);
				return m_frmShowDetail;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmShowDetail)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmShowDetail);
				}
			}
		}

		public frmShowLastFileNumReport frmShowLastFileNumReport
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmShowLastFileNumReport = Create__Instance__(m_frmShowLastFileNumReport);
				return m_frmShowLastFileNumReport;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmShowLastFileNumReport)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmShowLastFileNumReport);
				}
			}
		}

		public frmShowLoginMessages frmShowLoginMessages
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmShowLoginMessages = Create__Instance__(m_frmShowLoginMessages);
				return m_frmShowLoginMessages;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmShowLoginMessages)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmShowLoginMessages);
				}
			}
		}

		public frmShowTempPOs frmShowTempPOs
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmShowTempPOs = Create__Instance__(m_frmShowTempPOs);
				return m_frmShowTempPOs;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmShowTempPOs)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmShowTempPOs);
				}
			}
		}

		public frmShowVoucherHelp frmShowVoucherHelp
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmShowVoucherHelp = Create__Instance__(m_frmShowVoucherHelp);
				return m_frmShowVoucherHelp;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmShowVoucherHelp)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmShowVoucherHelp);
				}
			}
		}

		public frmSkimCashPopUp frmSkimCashPopUp
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmSkimCashPopUp = Create__Instance__(m_frmSkimCashPopUp);
				return m_frmSkimCashPopUp;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmSkimCashPopUp)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmSkimCashPopUp);
				}
			}
		}

		public frmSkimmedCashDetails frmSkimmedCashDetails
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmSkimmedCashDetails = Create__Instance__(m_frmSkimmedCashDetails);
				return m_frmSkimmedCashDetails;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmSkimmedCashDetails)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmSkimmedCashDetails);
				}
			}
		}

		public frmSkipLimitOfCustomerAdvOrder frmSkipLimitOfCustomerAdvOrder
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmSkipLimitOfCustomerAdvOrder = Create__Instance__(m_frmSkipLimitOfCustomerAdvOrder);
				return m_frmSkipLimitOfCustomerAdvOrder;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmSkipLimitOfCustomerAdvOrder)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmSkipLimitOfCustomerAdvOrder);
				}
			}
		}

		public frmSKUWisePOCancellation frmSKUWisePOCancellation
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmSKUWisePOCancellation = Create__Instance__(m_frmSKUWisePOCancellation);
				return m_frmSKUWisePOCancellation;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmSKUWisePOCancellation)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmSKUWisePOCancellation);
				}
			}
		}

		public frmSMSCheckHealth frmSMSCheckHealth
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmSMSCheckHealth = Create__Instance__(m_frmSMSCheckHealth);
				return m_frmSMSCheckHealth;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmSMSCheckHealth)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmSMSCheckHealth);
				}
			}
		}

		public frmSMSConfiguration frmSMSConfiguration
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmSMSConfiguration = Create__Instance__(m_frmSMSConfiguration);
				return m_frmSMSConfiguration;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmSMSConfiguration)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmSMSConfiguration);
				}
			}
		}

		public frmSMSConfigurationHelp frmSMSConfigurationHelp
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmSMSConfigurationHelp = Create__Instance__(m_frmSMSConfigurationHelp);
				return m_frmSMSConfigurationHelp;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmSMSConfigurationHelp)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmSMSConfigurationHelp);
				}
			}
		}

		public frmSpecialOrder frmSpecialOrder
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmSpecialOrder = Create__Instance__(m_frmSpecialOrder);
				return m_frmSpecialOrder;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmSpecialOrder)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmSpecialOrder);
				}
			}
		}

		public frmSpecialOrderDialog frmSpecialOrderDialog
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmSpecialOrderDialog = Create__Instance__(m_frmSpecialOrderDialog);
				return m_frmSpecialOrderDialog;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmSpecialOrderDialog)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmSpecialOrderDialog);
				}
			}
		}

		public frmSpecialOrderSalesReport frmSpecialOrderSalesReport
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmSpecialOrderSalesReport = Create__Instance__(m_frmSpecialOrderSalesReport);
				return m_frmSpecialOrderSalesReport;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmSpecialOrderSalesReport)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmSpecialOrderSalesReport);
				}
			}
		}

		public frmStockShuffeling frmStockShuffeling
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmStockShuffeling = Create__Instance__(m_frmStockShuffeling);
				return m_frmStockShuffeling;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmStockShuffeling)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmStockShuffeling);
				}
			}
		}

		public frmStockTransferReportForShops frmStockTransferReportForShops
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmStockTransferReportForShops = Create__Instance__(m_frmStockTransferReportForShops);
				return m_frmStockTransferReportForShops;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmStockTransferReportForShops)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmStockTransferReportForShops);
				}
			}
		}

		public frmSTRBeforeGeneration frmSTRBeforeGeneration
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmSTRBeforeGeneration = Create__Instance__(m_frmSTRBeforeGeneration);
				return m_frmSTRBeforeGeneration;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmSTRBeforeGeneration)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmSTRBeforeGeneration);
				}
			}
		}

		public frmSTRByInvLevel frmSTRByInvLevel
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmSTRByInvLevel = Create__Instance__(m_frmSTRByInvLevel);
				return m_frmSTRByInvLevel;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmSTRByInvLevel)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmSTRByInvLevel);
				}
			}
		}

		public frmStrBySales frmStrBySales
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmStrBySales = Create__Instance__(m_frmStrBySales);
				return m_frmStrBySales;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmStrBySales)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmStrBySales);
				}
			}
		}

		public frmSTRHelp frmSTRHelp
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmSTRHelp = Create__Instance__(m_frmSTRHelp);
				return m_frmSTRHelp;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmSTRHelp)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmSTRHelp);
				}
			}
		}

		public frmSTRLoaderByGRN frmSTRLoaderByGRN
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmSTRLoaderByGRN = Create__Instance__(m_frmSTRLoaderByGRN);
				return m_frmSTRLoaderByGRN;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmSTRLoaderByGRN)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmSTRLoaderByGRN);
				}
			}
		}

		public frmSTROneToMany frmSTROneToMany
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmSTROneToMany = Create__Instance__(m_frmSTROneToMany);
				return m_frmSTROneToMany;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmSTROneToMany)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmSTROneToMany);
				}
			}
		}

		public frmSTRProcess frmSTRProcess
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmSTRProcess = Create__Instance__(m_frmSTRProcess);
				return m_frmSTRProcess;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmSTRProcess)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmSTRProcess);
				}
			}
		}

		public frmSTRProcess_1 frmSTRProcess_1
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmSTRProcess_1 = Create__Instance__(m_frmSTRProcess_1);
				return m_frmSTRProcess_1;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmSTRProcess_1)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmSTRProcess_1);
				}
			}
		}

		public frmSTRRequestReport frmSTRRequestReport
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmSTRRequestReport = Create__Instance__(m_frmSTRRequestReport);
				return m_frmSTRRequestReport;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmSTRRequestReport)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmSTRRequestReport);
				}
			}
		}

		public frmSTRSeasonEnd frmSTRSeasonEnd
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmSTRSeasonEnd = Create__Instance__(m_frmSTRSeasonEnd);
				return m_frmSTRSeasonEnd;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmSTRSeasonEnd)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmSTRSeasonEnd);
				}
			}
		}

		public frmSTRShopRequestLoader frmSTRShopRequestLoader
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmSTRShopRequestLoader = Create__Instance__(m_frmSTRShopRequestLoader);
				return m_frmSTRShopRequestLoader;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmSTRShopRequestLoader)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmSTRShopRequestLoader);
				}
			}
		}

		public frmSTRTemplate frmSTRTemplate
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmSTRTemplate = Create__Instance__(m_frmSTRTemplate);
				return m_frmSTRTemplate;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmSTRTemplate)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmSTRTemplate);
				}
			}
		}

		public frmSuppAccountClosing frmSuppAccountClosing
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmSuppAccountClosing = Create__Instance__(m_frmSuppAccountClosing);
				return m_frmSuppAccountClosing;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmSuppAccountClosing)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmSuppAccountClosing);
				}
			}
		}

		public frmSupplierAccountMapping frmSupplierAccountMapping
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmSupplierAccountMapping = Create__Instance__(m_frmSupplierAccountMapping);
				return m_frmSupplierAccountMapping;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmSupplierAccountMapping)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmSupplierAccountMapping);
				}
			}
		}

		public frmSupplierDeliveryPerformance frmSupplierDeliveryPerformance
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmSupplierDeliveryPerformance = Create__Instance__(m_frmSupplierDeliveryPerformance);
				return m_frmSupplierDeliveryPerformance;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmSupplierDeliveryPerformance)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmSupplierDeliveryPerformance);
				}
			}
		}

		public frmSupplierLoader frmSupplierLoader
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmSupplierLoader = Create__Instance__(m_frmSupplierLoader);
				return m_frmSupplierLoader;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmSupplierLoader)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmSupplierLoader);
				}
			}
		}

		public frmSupplierPayments frmSupplierPayments
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmSupplierPayments = Create__Instance__(m_frmSupplierPayments);
				return m_frmSupplierPayments;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmSupplierPayments)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmSupplierPayments);
				}
			}
		}

		public frmSwitchSalespersons frmSwitchSalespersons
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmSwitchSalespersons = Create__Instance__(m_frmSwitchSalespersons);
				return m_frmSwitchSalespersons;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmSwitchSalespersons)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmSwitchSalespersons);
				}
			}
		}

		public frmSychData frmSychData
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmSychData = Create__Instance__(m_frmSychData);
				return m_frmSychData;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmSychData)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmSychData);
				}
			}
		}

		public frmSychDataAtHO frmSychDataAtHO
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmSychDataAtHO = Create__Instance__(m_frmSychDataAtHO);
				return m_frmSychDataAtHO;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmSychDataAtHO)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmSychDataAtHO);
				}
			}
		}

		public frmSychDataAtHOWCF frmSychDataAtHOWCF
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmSychDataAtHOWCF = Create__Instance__(m_frmSychDataAtHOWCF);
				return m_frmSychDataAtHOWCF;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmSychDataAtHOWCF)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmSychDataAtHOWCF);
				}
			}
		}

		public frmSychDataFtp frmSychDataFtp
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmSychDataFtp = Create__Instance__(m_frmSychDataFtp);
				return m_frmSychDataFtp;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmSychDataFtp)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmSychDataFtp);
				}
			}
		}

		public frmSychDataWCF frmSychDataWCF
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmSychDataWCF = Create__Instance__(m_frmSychDataWCF);
				return m_frmSychDataWCF;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmSychDataWCF)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmSychDataWCF);
				}
			}
		}

		public frmSyncTourGuide frmSyncTourGuide
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmSyncTourGuide = Create__Instance__(m_frmSyncTourGuide);
				return m_frmSyncTourGuide;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmSyncTourGuide)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmSyncTourGuide);
				}
			}
		}

		public frmSysConfigReport frmSysConfigReport
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmSysConfigReport = Create__Instance__(m_frmSysConfigReport);
				return m_frmSysConfigReport;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmSysConfigReport)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmSysConfigReport);
				}
			}
		}

		public frmSystemConfiguration frmSystemConfiguration
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmSystemConfiguration = Create__Instance__(m_frmSystemConfiguration);
				return m_frmSystemConfiguration;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmSystemConfiguration)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmSystemConfiguration);
				}
			}
		}

		public frmTablesHelp frmTablesHelp
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmTablesHelp = Create__Instance__(m_frmTablesHelp);
				return m_frmTablesHelp;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmTablesHelp)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmTablesHelp);
				}
			}
		}

		public frmTaxCodes frmTaxCodes
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmTaxCodes = Create__Instance__(m_frmTaxCodes);
				return m_frmTaxCodes;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmTaxCodes)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmTaxCodes);
				}
			}
		}

		public frmTaxReport frmTaxReport
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmTaxReport = Create__Instance__(m_frmTaxReport);
				return m_frmTaxReport;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmTaxReport)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmTaxReport);
				}
			}
		}

		public frmTempPO frmTempPO
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmTempPO = Create__Instance__(m_frmTempPO);
				return m_frmTempPO;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmTempPO)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmTempPO);
				}
			}
		}

		public frmTempPODetail frmTempPODetail
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmTempPODetail = Create__Instance__(m_frmTempPODetail);
				return m_frmTempPODetail;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmTempPODetail)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmTempPODetail);
				}
			}
		}

		public frmTenderPOSPopUp frmTenderPOSPopUp
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmTenderPOSPopUp = Create__Instance__(m_frmTenderPOSPopUp);
				return m_frmTenderPOSPopUp;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmTenderPOSPopUp)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmTenderPOSPopUp);
				}
			}
		}

		public frmToolbarCustomization frmToolbarCustomization
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmToolbarCustomization = Create__Instance__(m_frmToolbarCustomization);
				return m_frmToolbarCustomization;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmToolbarCustomization)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmToolbarCustomization);
				}
			}
		}

		public frmTouchProduct frmTouchProduct
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmTouchProduct = Create__Instance__(m_frmTouchProduct);
				return m_frmTouchProduct;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmTouchProduct)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmTouchProduct);
				}
			}
		}

		public frmTourCompanHelp frmTourCompanHelp
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmTourCompanHelp = Create__Instance__(m_frmTourCompanHelp);
				return m_frmTourCompanHelp;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmTourCompanHelp)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmTourCompanHelp);
				}
			}
		}

		public frmTourDetailReport frmTourDetailReport
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmTourDetailReport = Create__Instance__(m_frmTourDetailReport);
				return m_frmTourDetailReport;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmTourDetailReport)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmTourDetailReport);
				}
			}
		}

		public frmTourDriverHelp frmTourDriverHelp
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmTourDriverHelp = Create__Instance__(m_frmTourDriverHelp);
				return m_frmTourDriverHelp;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmTourDriverHelp)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmTourDriverHelp);
				}
			}
		}

		public frmTourGuideHelp frmTourGuideHelp
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmTourGuideHelp = Create__Instance__(m_frmTourGuideHelp);
				return m_frmTourGuideHelp;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmTourGuideHelp)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmTourGuideHelp);
				}
			}
		}

		public frmTourismCompanyCommission frmTourismCompanyCommission
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmTourismCompanyCommission = Create__Instance__(m_frmTourismCompanyCommission);
				return m_frmTourismCompanyCommission;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmTourismCompanyCommission)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmTourismCompanyCommission);
				}
			}
		}

		public frmTourLeaderHelp frmTourLeaderHelp
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmTourLeaderHelp = Create__Instance__(m_frmTourLeaderHelp);
				return m_frmTourLeaderHelp;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmTourLeaderHelp)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmTourLeaderHelp);
				}
			}
		}

		public frmTourVehicleHelp frmTourVehicleHelp
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmTourVehicleHelp = Create__Instance__(m_frmTourVehicleHelp);
				return m_frmTourVehicleHelp;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmTourVehicleHelp)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmTourVehicleHelp);
				}
			}
		}

		public frmTransferProudctToShop frmTransferProudctToShop
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmTransferProudctToShop = Create__Instance__(m_frmTransferProudctToShop);
				return m_frmTransferProudctToShop;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmTransferProudctToShop)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmTransferProudctToShop);
				}
			}
		}

		public frmTransTypePOPUp frmTransTypePOPUp
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmTransTypePOPUp = Create__Instance__(m_frmTransTypePOPUp);
				return m_frmTransTypePOPUp;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmTransTypePOPUp)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmTransTypePOPUp);
				}
			}
		}

		public frmUndefinedPrice frmUndefinedPrice
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmUndefinedPrice = Create__Instance__(m_frmUndefinedPrice);
				return m_frmUndefinedPrice;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmUndefinedPrice)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmUndefinedPrice);
				}
			}
		}

		public frmUnitDiscountPercentage frmUnitDiscountPercentage
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmUnitDiscountPercentage = Create__Instance__(m_frmUnitDiscountPercentage);
				return m_frmUnitDiscountPercentage;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmUnitDiscountPercentage)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmUnitDiscountPercentage);
				}
			}
		}

		public frmUnitDiscountPopup frmUnitDiscountPopup
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmUnitDiscountPopup = Create__Instance__(m_frmUnitDiscountPopup);
				return m_frmUnitDiscountPopup;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmUnitDiscountPopup)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmUnitDiscountPopup);
				}
			}
		}

		public frmUpdateHomeDeliveryCustomers frmUpdateHomeDeliveryCustomers
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmUpdateHomeDeliveryCustomers = Create__Instance__(m_frmUpdateHomeDeliveryCustomers);
				return m_frmUpdateHomeDeliveryCustomers;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmUpdateHomeDeliveryCustomers)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmUpdateHomeDeliveryCustomers);
				}
			}
		}

		public frmUpdatePrices frmUpdatePrices
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmUpdatePrices = Create__Instance__(m_frmUpdatePrices);
				return m_frmUpdatePrices;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmUpdatePrices)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmUpdatePrices);
				}
			}
		}

		public frmUpdateProductAttributes frmUpdateProductAttributes
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmUpdateProductAttributes = Create__Instance__(m_frmUpdateProductAttributes);
				return m_frmUpdateProductAttributes;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmUpdateProductAttributes)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmUpdateProductAttributes);
				}
			}
		}

		public frmUpdateProductInformation frmUpdateProductInformation
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmUpdateProductInformation = Create__Instance__(m_frmUpdateProductInformation);
				return m_frmUpdateProductInformation;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmUpdateProductInformation)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmUpdateProductInformation);
				}
			}
		}

		public frmUserPrice frmUserPrice
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmUserPrice = Create__Instance__(m_frmUserPrice);
				return m_frmUserPrice;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmUserPrice)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmUserPrice);
				}
			}
		}

		public frmUserRights frmUserRights
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmUserRights = Create__Instance__(m_frmUserRights);
				return m_frmUserRights;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmUserRights)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmUserRights);
				}
			}
		}

		public frmUserWisePoApprovalLimit frmUserWisePoApprovalLimit
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmUserWisePoApprovalLimit = Create__Instance__(m_frmUserWisePoApprovalLimit);
				return m_frmUserWisePoApprovalLimit;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmUserWisePoApprovalLimit)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmUserWisePoApprovalLimit);
				}
			}
		}

		public frmValidations frmValidations
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmValidations = Create__Instance__(m_frmValidations);
				return m_frmValidations;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmValidations)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmValidations);
				}
			}
		}

		public frmVarifiedDataPOPUP frmVarifiedDataPOPUP
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmVarifiedDataPOPUP = Create__Instance__(m_frmVarifiedDataPOPUP);
				return m_frmVarifiedDataPOPUP;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmVarifiedDataPOPUP)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmVarifiedDataPOPUP);
				}
			}
		}

		public frmVendorBatchWiseStockreport frmVendorBatchWiseStockreport
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmVendorBatchWiseStockreport = Create__Instance__(m_frmVendorBatchWiseStockreport);
				return m_frmVendorBatchWiseStockreport;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmVendorBatchWiseStockreport)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmVendorBatchWiseStockreport);
				}
			}
		}

		public frmVerifySTRUtility frmVerifySTRUtility
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmVerifySTRUtility = Create__Instance__(m_frmVerifySTRUtility);
				return m_frmVerifySTRUtility;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmVerifySTRUtility)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmVerifySTRUtility);
				}
			}
		}

		public frmVeryFirstClosing frmVeryFirstClosing
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmVeryFirstClosing = Create__Instance__(m_frmVeryFirstClosing);
				return m_frmVeryFirstClosing;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmVeryFirstClosing)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmVeryFirstClosing);
				}
			}
		}

		public frmVideoHelp frmVideoHelp
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmVideoHelp = Create__Instance__(m_frmVideoHelp);
				return m_frmVideoHelp;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmVideoHelp)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmVideoHelp);
				}
			}
		}

		public frmVideoLink frmVideoLink
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmVideoLink = Create__Instance__(m_frmVideoLink);
				return m_frmVideoLink;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmVideoLink)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmVideoLink);
				}
			}
		}

		public FrmWaiterSelection FrmWaiterSelection
		{
			[DebuggerNonUserCode]
			get
			{
				m_FrmWaiterSelection = Create__Instance__(m_FrmWaiterSelection);
				return m_FrmWaiterSelection;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_FrmWaiterSelection)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_FrmWaiterSelection);
				}
			}
		}

		public frmWalkinCustomerReport frmWalkinCustomerReport
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmWalkinCustomerReport = Create__Instance__(m_frmWalkinCustomerReport);
				return m_frmWalkinCustomerReport;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmWalkinCustomerReport)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmWalkinCustomerReport);
				}
			}
		}

		public frmWalkinCustomerReportWithContactDetails frmWalkinCustomerReportWithContactDetails
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmWalkinCustomerReportWithContactDetails = Create__Instance__(m_frmWalkinCustomerReportWithContactDetails);
				return m_frmWalkinCustomerReportWithContactDetails;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmWalkinCustomerReportWithContactDetails)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmWalkinCustomerReportWithContactDetails);
				}
			}
		}

		public frmWareHouseStcokTransferReport frmWareHouseStcokTransferReport
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmWareHouseStcokTransferReport = Create__Instance__(m_frmWareHouseStcokTransferReport);
				return m_frmWareHouseStcokTransferReport;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmWareHouseStcokTransferReport)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmWareHouseStcokTransferReport);
				}
			}
		}

		public frmWarehouseTransfer frmWarehouseTransfer
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmWarehouseTransfer = Create__Instance__(m_frmWarehouseTransfer);
				return m_frmWarehouseTransfer;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmWarehouseTransfer)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmWarehouseTransfer);
				}
			}
		}

		public frmWebstoreDataTransfer frmWebstoreDataTransfer
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmWebstoreDataTransfer = Create__Instance__(m_frmWebstoreDataTransfer);
				return m_frmWebstoreDataTransfer;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmWebstoreDataTransfer)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmWebstoreDataTransfer);
				}
			}
		}

		public frmWebstoreDeployment frmWebstoreDeployment
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmWebstoreDeployment = Create__Instance__(m_frmWebstoreDeployment);
				return m_frmWebstoreDeployment;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmWebstoreDeployment)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmWebstoreDeployment);
				}
			}
		}

		public frmWebstoreInitialDataPrepare frmWebstoreInitialDataPrepare
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmWebstoreInitialDataPrepare = Create__Instance__(m_frmWebstoreInitialDataPrepare);
				return m_frmWebstoreInitialDataPrepare;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmWebstoreInitialDataPrepare)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmWebstoreInitialDataPrepare);
				}
			}
		}

		public frmWebstoreIntegration frmWebstoreIntegration
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmWebstoreIntegration = Create__Instance__(m_frmWebstoreIntegration);
				return m_frmWebstoreIntegration;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmWebstoreIntegration)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmWebstoreIntegration);
				}
			}
		}

		public frmWebstoreSaleReport frmWebstoreSaleReport
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmWebstoreSaleReport = Create__Instance__(m_frmWebstoreSaleReport);
				return m_frmWebstoreSaleReport;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmWebstoreSaleReport)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmWebstoreSaleReport);
				}
			}
		}

		public frmWebstoreSales frmWebstoreSales
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmWebstoreSales = Create__Instance__(m_frmWebstoreSales);
				return m_frmWebstoreSales;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmWebstoreSales)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmWebstoreSales);
				}
			}
		}

		public frmWelcome frmWelcome
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmWelcome = Create__Instance__(m_frmWelcome);
				return m_frmWelcome;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmWelcome)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmWelcome);
				}
			}
		}

		public frmWelcomeTrainingMode frmWelcomeTrainingMode
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmWelcomeTrainingMode = Create__Instance__(m_frmWelcomeTrainingMode);
				return m_frmWelcomeTrainingMode;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmWelcomeTrainingMode)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmWelcomeTrainingMode);
				}
			}
		}

		public frmWithholdingTaxRpt frmWithholdingTaxRpt
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmWithholdingTaxRpt = Create__Instance__(m_frmWithholdingTaxRpt);
				return m_frmWithholdingTaxRpt;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmWithholdingTaxRpt)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmWithholdingTaxRpt);
				}
			}
		}

		public frmWOInProcessMaterialCost frmWOInProcessMaterialCost
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmWOInProcessMaterialCost = Create__Instance__(m_frmWOInProcessMaterialCost);
				return m_frmWOInProcessMaterialCost;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmWOInProcessMaterialCost)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmWOInProcessMaterialCost);
				}
			}
		}

		public frmWorkInProcessValuationReport frmWorkInProcessValuationReport
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmWorkInProcessValuationReport = Create__Instance__(m_frmWorkInProcessValuationReport);
				return m_frmWorkInProcessValuationReport;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmWorkInProcessValuationReport)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmWorkInProcessValuationReport);
				}
			}
		}

		public frmWorkOrder frmWorkOrder
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmWorkOrder = Create__Instance__(m_frmWorkOrder);
				return m_frmWorkOrder;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmWorkOrder)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmWorkOrder);
				}
			}
		}

		public frmWOStockLevel frmWOStockLevel
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmWOStockLevel = Create__Instance__(m_frmWOStockLevel);
				return m_frmWOStockLevel;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmWOStockLevel)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmWOStockLevel);
				}
			}
		}

		public frmWriteRFIDTags frmWriteRFIDTags
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmWriteRFIDTags = Create__Instance__(m_frmWriteRFIDTags);
				return m_frmWriteRFIDTags;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmWriteRFIDTags)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmWriteRFIDTags);
				}
			}
		}

		public fromGroupShopsRights fromGroupShopsRights
		{
			[DebuggerNonUserCode]
			get
			{
				m_fromGroupShopsRights = Create__Instance__(m_fromGroupShopsRights);
				return m_fromGroupShopsRights;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_fromGroupShopsRights)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_fromGroupShopsRights);
				}
			}
		}

		public GridExportSettings GridExportSettings
		{
			[DebuggerNonUserCode]
			get
			{
				m_GridExportSettings = Create__Instance__(m_GridExportSettings);
				return m_GridExportSettings;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_GridExportSettings)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_GridExportSettings);
				}
			}
		}

		public LowPriceProductGeneric LowPriceProductGeneric
		{
			[DebuggerNonUserCode]
			get
			{
				m_LowPriceProductGeneric = Create__Instance__(m_LowPriceProductGeneric);
				return m_LowPriceProductGeneric;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_LowPriceProductGeneric)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_LowPriceProductGeneric);
				}
			}
		}

		public MDIParent1 MDIParent1
		{
			[DebuggerNonUserCode]
			get
			{
				m_MDIParent1 = Create__Instance__(m_MDIParent1);
				return m_MDIParent1;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_MDIParent1)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_MDIParent1);
				}
			}
		}

		public NPaymentTill NPaymentTill
		{
			[DebuggerNonUserCode]
			get
			{
				m_NPaymentTill = Create__Instance__(m_NPaymentTill);
				return m_NPaymentTill;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_NPaymentTill)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_NPaymentTill);
				}
			}
		}

		public PopupForFBRSyncIntimation PopupForFBRSyncIntimation
		{
			[DebuggerNonUserCode]
			get
			{
				m_PopupForFBRSyncIntimation = Create__Instance__(m_PopupForFBRSyncIntimation);
				return m_PopupForFBRSyncIntimation;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_PopupForFBRSyncIntimation)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_PopupForFBRSyncIntimation);
				}
			}
		}

		public ProductLoaderMapper ProductLoaderMapper
		{
			[DebuggerNonUserCode]
			get
			{
				m_ProductLoaderMapper = Create__Instance__(m_ProductLoaderMapper);
				return m_ProductLoaderMapper;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_ProductLoaderMapper)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_ProductLoaderMapper);
				}
			}
		}

		public ReportViewerFor2005 ReportViewerFor2005
		{
			[DebuggerNonUserCode]
			get
			{
				m_ReportViewerFor2005 = Create__Instance__(m_ReportViewerFor2005);
				return m_ReportViewerFor2005;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_ReportViewerFor2005)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_ReportViewerFor2005);
				}
			}
		}

		public reportViewerForRdlc reportViewerForRdlc
		{
			[DebuggerNonUserCode]
			get
			{
				m_reportViewerForRdlc = Create__Instance__(m_reportViewerForRdlc);
				return m_reportViewerForRdlc;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_reportViewerForRdlc)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_reportViewerForRdlc);
				}
			}
		}

		public rptCardReconciliationReport rptCardReconciliationReport
		{
			[DebuggerNonUserCode]
			get
			{
				m_rptCardReconciliationReport = Create__Instance__(m_rptCardReconciliationReport);
				return m_rptCardReconciliationReport;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_rptCardReconciliationReport)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_rptCardReconciliationReport);
				}
			}
		}

		public rptCategoryWiseSalesReport rptCategoryWiseSalesReport
		{
			[DebuggerNonUserCode]
			get
			{
				m_rptCategoryWiseSalesReport = Create__Instance__(m_rptCategoryWiseSalesReport);
				return m_rptCategoryWiseSalesReport;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_rptCategoryWiseSalesReport)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_rptCategoryWiseSalesReport);
				}
			}
		}

		public rptCGMWorkorder rptCGMWorkorder
		{
			[DebuggerNonUserCode]
			get
			{
				m_rptCGMWorkorder = Create__Instance__(m_rptCGMWorkorder);
				return m_rptCGMWorkorder;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_rptCGMWorkorder)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_rptCGMWorkorder);
				}
			}
		}

		public rptControlDrugReport rptControlDrugReport
		{
			[DebuggerNonUserCode]
			get
			{
				m_rptControlDrugReport = Create__Instance__(m_rptControlDrugReport);
				return m_rptControlDrugReport;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_rptControlDrugReport)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_rptControlDrugReport);
				}
			}
		}

		public rptCouponSalesReport rptCouponSalesReport
		{
			[DebuggerNonUserCode]
			get
			{
				m_rptCouponSalesReport = Create__Instance__(m_rptCouponSalesReport);
				return m_rptCouponSalesReport;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_rptCouponSalesReport)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_rptCouponSalesReport);
				}
			}
		}

		public rptCustomerLedger rptCustomerLedger
		{
			[DebuggerNonUserCode]
			get
			{
				m_rptCustomerLedger = Create__Instance__(m_rptCustomerLedger);
				return m_rptCustomerLedger;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_rptCustomerLedger)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_rptCustomerLedger);
				}
			}
		}

		public rptDateWiseSupplierPaymentReport rptDateWiseSupplierPaymentReport
		{
			[DebuggerNonUserCode]
			get
			{
				m_rptDateWiseSupplierPaymentReport = Create__Instance__(m_rptDateWiseSupplierPaymentReport);
				return m_rptDateWiseSupplierPaymentReport;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_rptDateWiseSupplierPaymentReport)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_rptDateWiseSupplierPaymentReport);
				}
			}
		}

		public rptDayWiseRestSaleReport rptDayWiseRestSaleReport
		{
			[DebuggerNonUserCode]
			get
			{
				m_rptDayWiseRestSaleReport = Create__Instance__(m_rptDayWiseRestSaleReport);
				return m_rptDayWiseRestSaleReport;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_rptDayWiseRestSaleReport)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_rptDayWiseRestSaleReport);
				}
			}
		}

		public rptDayWiseSaleReport rptDayWiseSaleReport
		{
			[DebuggerNonUserCode]
			get
			{
				m_rptDayWiseSaleReport = Create__Instance__(m_rptDayWiseSaleReport);
				return m_rptDayWiseSaleReport;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_rptDayWiseSaleReport)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_rptDayWiseSaleReport);
				}
			}
		}

		public rptFranchiseMovementANDAccountReport rptFranchiseMovementANDAccountReport
		{
			[DebuggerNonUserCode]
			get
			{
				m_rptFranchiseMovementANDAccountReport = Create__Instance__(m_rptFranchiseMovementANDAccountReport);
				return m_rptFranchiseMovementANDAccountReport;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_rptFranchiseMovementANDAccountReport)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_rptFranchiseMovementANDAccountReport);
				}
			}
		}

		public rptFranchiseMovementANDAccountReport_A rptFranchiseMovementANDAccountReport_A
		{
			[DebuggerNonUserCode]
			get
			{
				m_rptFranchiseMovementANDAccountReport_A = Create__Instance__(m_rptFranchiseMovementANDAccountReport_A);
				return m_rptFranchiseMovementANDAccountReport_A;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_rptFranchiseMovementANDAccountReport_A)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_rptFranchiseMovementANDAccountReport_A);
				}
			}
		}

		public rptFranchiseSalesReport rptFranchiseSalesReport
		{
			[DebuggerNonUserCode]
			get
			{
				m_rptFranchiseSalesReport = Create__Instance__(m_rptFranchiseSalesReport);
				return m_rptFranchiseSalesReport;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_rptFranchiseSalesReport)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_rptFranchiseSalesReport);
				}
			}
		}

		public rptFranchiseSalesReport_A rptFranchiseSalesReport_A
		{
			[DebuggerNonUserCode]
			get
			{
				m_rptFranchiseSalesReport_A = Create__Instance__(m_rptFranchiseSalesReport_A);
				return m_rptFranchiseSalesReport_A;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_rptFranchiseSalesReport_A)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_rptFranchiseSalesReport_A);
				}
			}
		}

		public rptFranchiseSalesReport_Special rptFranchiseSalesReport_Special
		{
			[DebuggerNonUserCode]
			get
			{
				m_rptFranchiseSalesReport_Special = Create__Instance__(m_rptFranchiseSalesReport_Special);
				return m_rptFranchiseSalesReport_Special;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_rptFranchiseSalesReport_Special)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_rptFranchiseSalesReport_Special);
				}
			}
		}

		public rptFranchiseSalesReport_Special_A rptFranchiseSalesReport_Special_A
		{
			[DebuggerNonUserCode]
			get
			{
				m_rptFranchiseSalesReport_Special_A = Create__Instance__(m_rptFranchiseSalesReport_Special_A);
				return m_rptFranchiseSalesReport_Special_A;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_rptFranchiseSalesReport_Special_A)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_rptFranchiseSalesReport_Special_A);
				}
			}
		}

		public rptGTNReport rptGTNReport
		{
			[DebuggerNonUserCode]
			get
			{
				m_rptGTNReport = Create__Instance__(m_rptGTNReport);
				return m_rptGTNReport;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_rptGTNReport)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_rptGTNReport);
				}
			}
		}

		public rptMaterialPlanningReport rptMaterialPlanningReport
		{
			[DebuggerNonUserCode]
			get
			{
				m_rptMaterialPlanningReport = Create__Instance__(m_rptMaterialPlanningReport);
				return m_rptMaterialPlanningReport;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_rptMaterialPlanningReport)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_rptMaterialPlanningReport);
				}
			}
		}

		public rptMaterialProjectionReport rptMaterialProjectionReport
		{
			[DebuggerNonUserCode]
			get
			{
				m_rptMaterialProjectionReport = Create__Instance__(m_rptMaterialProjectionReport);
				return m_rptMaterialProjectionReport;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_rptMaterialProjectionReport)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_rptMaterialProjectionReport);
				}
			}
		}

		public rptMemberListShopWise rptMemberListShopWise
		{
			[DebuggerNonUserCode]
			get
			{
				m_rptMemberListShopWise = Create__Instance__(m_rptMemberListShopWise);
				return m_rptMemberListShopWise;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_rptMemberListShopWise)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_rptMemberListShopWise);
				}
			}
		}

		public rptMemberReceivable rptMemberReceivable
		{
			[DebuggerNonUserCode]
			get
			{
				m_rptMemberReceivable = Create__Instance__(m_rptMemberReceivable);
				return m_rptMemberReceivable;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_rptMemberReceivable)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_rptMemberReceivable);
				}
			}
		}

		public rptMemberSaleandReceivable rptMemberSaleandReceivable
		{
			[DebuggerNonUserCode]
			get
			{
				m_rptMemberSaleandReceivable = Create__Instance__(m_rptMemberSaleandReceivable);
				return m_rptMemberSaleandReceivable;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_rptMemberSaleandReceivable)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_rptMemberSaleandReceivable);
				}
			}
		}

		public rptMonthlySaleTrendReport rptMonthlySaleTrendReport
		{
			[DebuggerNonUserCode]
			get
			{
				m_rptMonthlySaleTrendReport = Create__Instance__(m_rptMonthlySaleTrendReport);
				return m_rptMonthlySaleTrendReport;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_rptMonthlySaleTrendReport)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_rptMonthlySaleTrendReport);
				}
			}
		}

		public rptNetInventoryWorth rptNetInventoryWorth
		{
			[DebuggerNonUserCode]
			get
			{
				m_rptNetInventoryWorth = Create__Instance__(m_rptNetInventoryWorth);
				return m_rptNetInventoryWorth;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_rptNetInventoryWorth)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_rptNetInventoryWorth);
				}
			}
		}

		public rptPayableProduct rptPayableProduct
		{
			[DebuggerNonUserCode]
			get
			{
				m_rptPayableProduct = Create__Instance__(m_rptPayableProduct);
				return m_rptPayableProduct;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_rptPayableProduct)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_rptPayableProduct);
				}
			}
		}

		public rptPayablesReport rptPayablesReport
		{
			[DebuggerNonUserCode]
			get
			{
				m_rptPayablesReport = Create__Instance__(m_rptPayablesReport);
				return m_rptPayablesReport;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_rptPayablesReport)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_rptPayablesReport);
				}
			}
		}

		public rptProductExpiredConsolidated rptProductExpiredConsolidated
		{
			[DebuggerNonUserCode]
			get
			{
				m_rptProductExpiredConsolidated = Create__Instance__(m_rptProductExpiredConsolidated);
				return m_rptProductExpiredConsolidated;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_rptProductExpiredConsolidated)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_rptProductExpiredConsolidated);
				}
			}
		}

		public rptProductModificationReport rptProductModificationReport
		{
			[DebuggerNonUserCode]
			get
			{
				m_rptProductModificationReport = Create__Instance__(m_rptProductModificationReport);
				return m_rptProductModificationReport;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_rptProductModificationReport)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_rptProductModificationReport);
				}
			}
		}

		public rptProductPriceChangeReport rptProductPriceChangeReport
		{
			[DebuggerNonUserCode]
			get
			{
				m_rptProductPriceChangeReport = Create__Instance__(m_rptProductPriceChangeReport);
				return m_rptProductPriceChangeReport;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_rptProductPriceChangeReport)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_rptProductPriceChangeReport);
				}
			}
		}

		public rptProductPriceChangeReportWithSale rptProductPriceChangeReportWithSale
		{
			[DebuggerNonUserCode]
			get
			{
				m_rptProductPriceChangeReportWithSale = Create__Instance__(m_rptProductPriceChangeReportWithSale);
				return m_rptProductPriceChangeReportWithSale;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_rptProductPriceChangeReportWithSale)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_rptProductPriceChangeReportWithSale);
				}
			}
		}

		public rptProductPriceWithProfitMargin rptProductPriceWithProfitMargin
		{
			[DebuggerNonUserCode]
			get
			{
				m_rptProductPriceWithProfitMargin = Create__Instance__(m_rptProductPriceWithProfitMargin);
				return m_rptProductPriceWithProfitMargin;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_rptProductPriceWithProfitMargin)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_rptProductPriceWithProfitMargin);
				}
			}
		}

		public rptProductReportWithAllAttributes rptProductReportWithAllAttributes
		{
			[DebuggerNonUserCode]
			get
			{
				m_rptProductReportWithAllAttributes = Create__Instance__(m_rptProductReportWithAllAttributes);
				return m_rptProductReportWithAllAttributes;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_rptProductReportWithAllAttributes)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_rptProductReportWithAllAttributes);
				}
			}
		}

		public rptProductRetailPriceReport rptProductRetailPriceReport
		{
			[DebuggerNonUserCode]
			get
			{
				m_rptProductRetailPriceReport = Create__Instance__(m_rptProductRetailPriceReport);
				return m_rptProductRetailPriceReport;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_rptProductRetailPriceReport)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_rptProductRetailPriceReport);
				}
			}
		}

		public rptProductSpecificationsReport rptProductSpecificationsReport
		{
			[DebuggerNonUserCode]
			get
			{
				m_rptProductSpecificationsReport = Create__Instance__(m_rptProductSpecificationsReport);
				return m_rptProductSpecificationsReport;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_rptProductSpecificationsReport)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_rptProductSpecificationsReport);
				}
			}
		}

		public rptPurchaseAndReturn rptPurchaseAndReturn
		{
			[DebuggerNonUserCode]
			get
			{
				m_rptPurchaseAndReturn = Create__Instance__(m_rptPurchaseAndReturn);
				return m_rptPurchaseAndReturn;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_rptPurchaseAndReturn)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_rptPurchaseAndReturn);
				}
			}
		}

		public rptReceivableandPayable rptReceivableandPayable
		{
			[DebuggerNonUserCode]
			get
			{
				m_rptReceivableandPayable = Create__Instance__(m_rptReceivableandPayable);
				return m_rptReceivableandPayable;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_rptReceivableandPayable)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_rptReceivableandPayable);
				}
			}
		}

		public rptRegularCustomer rptRegularCustomer
		{
			[DebuggerNonUserCode]
			get
			{
				m_rptRegularCustomer = Create__Instance__(m_rptRegularCustomer);
				return m_rptRegularCustomer;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_rptRegularCustomer)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_rptRegularCustomer);
				}
			}
		}

		public rptReplicationErrorLog rptReplicationErrorLog
		{
			[DebuggerNonUserCode]
			get
			{
				m_rptReplicationErrorLog = Create__Instance__(m_rptReplicationErrorLog);
				return m_rptReplicationErrorLog;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_rptReplicationErrorLog)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_rptReplicationErrorLog);
				}
			}
		}

		public rptSalePersonWiseCommissionCalculationReport rptSalePersonWiseCommissionCalculationReport
		{
			[DebuggerNonUserCode]
			get
			{
				m_rptSalePersonWiseCommissionCalculationReport = Create__Instance__(m_rptSalePersonWiseCommissionCalculationReport);
				return m_rptSalePersonWiseCommissionCalculationReport;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_rptSalePersonWiseCommissionCalculationReport)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_rptSalePersonWiseCommissionCalculationReport);
				}
			}
		}

		public rptSalePersonWiseSaleReport rptSalePersonWiseSaleReport
		{
			[DebuggerNonUserCode]
			get
			{
				m_rptSalePersonWiseSaleReport = Create__Instance__(m_rptSalePersonWiseSaleReport);
				return m_rptSalePersonWiseSaleReport;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_rptSalePersonWiseSaleReport)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_rptSalePersonWiseSaleReport);
				}
			}
		}

		public rptSalesAndStock rptSalesAndStock
		{
			[DebuggerNonUserCode]
			get
			{
				m_rptSalesAndStock = Create__Instance__(m_rptSalesAndStock);
				return m_rptSalesAndStock;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_rptSalesAndStock)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_rptSalesAndStock);
				}
			}
		}

		public rptSalesAndStockReport rptSalesAndStockReport
		{
			[DebuggerNonUserCode]
			get
			{
				m_rptSalesAndStockReport = Create__Instance__(m_rptSalesAndStockReport);
				return m_rptSalesAndStockReport;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_rptSalesAndStockReport)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_rptSalesAndStockReport);
				}
			}
		}

		public rptSalespersonLedger rptSalespersonLedger
		{
			[DebuggerNonUserCode]
			get
			{
				m_rptSalespersonLedger = Create__Instance__(m_rptSalespersonLedger);
				return m_rptSalespersonLedger;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_rptSalespersonLedger)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_rptSalespersonLedger);
				}
			}
		}

		public rptSalesReportWeekWise rptSalesReportWeekWise
		{
			[DebuggerNonUserCode]
			get
			{
				m_rptSalesReportWeekWise = Create__Instance__(m_rptSalesReportWeekWise);
				return m_rptSalesReportWeekWise;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_rptSalesReportWeekWise)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_rptSalesReportWeekWise);
				}
			}
		}

		public rptSaletoStockRatio rptSaletoStockRatio
		{
			[DebuggerNonUserCode]
			get
			{
				m_rptSaletoStockRatio = Create__Instance__(m_rptSaletoStockRatio);
				return m_rptSaletoStockRatio;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_rptSaletoStockRatio)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_rptSaletoStockRatio);
				}
			}
		}

		public rptSerializedInventoryReport rptSerializedInventoryReport
		{
			[DebuggerNonUserCode]
			get
			{
				m_rptSerializedInventoryReport = Create__Instance__(m_rptSerializedInventoryReport);
				return m_rptSerializedInventoryReport;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_rptSerializedInventoryReport)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_rptSerializedInventoryReport);
				}
			}
		}

		public rptShopDayWiseMovement rptShopDayWiseMovement
		{
			[DebuggerNonUserCode]
			get
			{
				m_rptShopDayWiseMovement = Create__Instance__(m_rptShopDayWiseMovement);
				return m_rptShopDayWiseMovement;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_rptShopDayWiseMovement)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_rptShopDayWiseMovement);
				}
			}
		}

		public rptShopDayWiseMovementA rptShopDayWiseMovementA
		{
			[DebuggerNonUserCode]
			get
			{
				m_rptShopDayWiseMovementA = Create__Instance__(m_rptShopDayWiseMovementA);
				return m_rptShopDayWiseMovementA;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_rptShopDayWiseMovementA)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_rptShopDayWiseMovementA);
				}
			}
		}

		public rptShopDayWiseMovementWithPriceChange rptShopDayWiseMovementWithPriceChange
		{
			[DebuggerNonUserCode]
			get
			{
				m_rptShopDayWiseMovementWithPriceChange = Create__Instance__(m_rptShopDayWiseMovementWithPriceChange);
				return m_rptShopDayWiseMovementWithPriceChange;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_rptShopDayWiseMovementWithPriceChange)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_rptShopDayWiseMovementWithPriceChange);
				}
			}
		}

		public rptShopHoldInvoicesReport rptShopHoldInvoicesReport
		{
			[DebuggerNonUserCode]
			get
			{
				m_rptShopHoldInvoicesReport = Create__Instance__(m_rptShopHoldInvoicesReport);
				return m_rptShopHoldInvoicesReport;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_rptShopHoldInvoicesReport)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_rptShopHoldInvoicesReport);
				}
			}
		}

		public rptShopIncomeStatement rptShopIncomeStatement
		{
			[DebuggerNonUserCode]
			get
			{
				m_rptShopIncomeStatement = Create__Instance__(m_rptShopIncomeStatement);
				return m_rptShopIncomeStatement;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_rptShopIncomeStatement)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_rptShopIncomeStatement);
				}
			}
		}

		public rptShopInterTransferReport rptShopInterTransferReport
		{
			[DebuggerNonUserCode]
			get
			{
				m_rptShopInterTransferReport = Create__Instance__(m_rptShopInterTransferReport);
				return m_rptShopInterTransferReport;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_rptShopInterTransferReport)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_rptShopInterTransferReport);
				}
			}
		}

		public rptShopNonPaymentReport rptShopNonPaymentReport
		{
			[DebuggerNonUserCode]
			get
			{
				m_rptShopNonPaymentReport = Create__Instance__(m_rptShopNonPaymentReport);
				return m_rptShopNonPaymentReport;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_rptShopNonPaymentReport)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_rptShopNonPaymentReport);
				}
			}
		}

		public rptShopReplicationStatus rptShopReplicationStatus
		{
			[DebuggerNonUserCode]
			get
			{
				m_rptShopReplicationStatus = Create__Instance__(m_rptShopReplicationStatus);
				return m_rptShopReplicationStatus;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_rptShopReplicationStatus)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_rptShopReplicationStatus);
				}
			}
		}

		public rptShopSalePosition rptShopSalePosition
		{
			[DebuggerNonUserCode]
			get
			{
				m_rptShopSalePosition = Create__Instance__(m_rptShopSalePosition);
				return m_rptShopSalePosition;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_rptShopSalePosition)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_rptShopSalePosition);
				}
			}
		}

		public rptShopSalesAssemlyReport rptShopSalesAssemlyReport
		{
			[DebuggerNonUserCode]
			get
			{
				m_rptShopSalesAssemlyReport = Create__Instance__(m_rptShopSalesAssemlyReport);
				return m_rptShopSalesAssemlyReport;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_rptShopSalesAssemlyReport)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_rptShopSalesAssemlyReport);
				}
			}
		}

		public rptShopSalesReport rptShopSalesReport
		{
			[DebuggerNonUserCode]
			get
			{
				m_rptShopSalesReport = Create__Instance__(m_rptShopSalesReport);
				return m_rptShopSalesReport;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_rptShopSalesReport)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_rptShopSalesReport);
				}
			}
		}

		public rptShopSalesReportforPharmacy rptShopSalesReportforPharmacy
		{
			[DebuggerNonUserCode]
			get
			{
				m_rptShopSalesReportforPharmacy = Create__Instance__(m_rptShopSalesReportforPharmacy);
				return m_rptShopSalesReportforPharmacy;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_rptShopSalesReportforPharmacy)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_rptShopSalesReportforPharmacy);
				}
			}
		}

		public rptShopSalesReportHD rptShopSalesReportHD
		{
			[DebuggerNonUserCode]
			get
			{
				m_rptShopSalesReportHD = Create__Instance__(m_rptShopSalesReportHD);
				return m_rptShopSalesReportHD;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_rptShopSalesReportHD)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_rptShopSalesReportHD);
				}
			}
		}

		public rptShopSalesReportMC rptShopSalesReportMC
		{
			[DebuggerNonUserCode]
			get
			{
				m_rptShopSalesReportMC = Create__Instance__(m_rptShopSalesReportMC);
				return m_rptShopSalesReportMC;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_rptShopSalesReportMC)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_rptShopSalesReportMC);
				}
			}
		}

		public rptShopSalesReportMP rptShopSalesReportMP
		{
			[DebuggerNonUserCode]
			get
			{
				m_rptShopSalesReportMP = Create__Instance__(m_rptShopSalesReportMP);
				return m_rptShopSalesReportMP;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_rptShopSalesReportMP)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_rptShopSalesReportMP);
				}
			}
		}

		public rptShopSalesReportProduction rptShopSalesReportProduction
		{
			[DebuggerNonUserCode]
			get
			{
				m_rptShopSalesReportProduction = Create__Instance__(m_rptShopSalesReportProduction);
				return m_rptShopSalesReportProduction;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_rptShopSalesReportProduction)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_rptShopSalesReportProduction);
				}
			}
		}

		public rptShopSalesReportUF rptShopSalesReportUF
		{
			[DebuggerNonUserCode]
			get
			{
				m_rptShopSalesReportUF = Create__Instance__(m_rptShopSalesReportUF);
				return m_rptShopSalesReportUF;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_rptShopSalesReportUF)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_rptShopSalesReportUF);
				}
			}
		}

		public rptShopWiseSalesReport rptShopWiseSalesReport
		{
			[DebuggerNonUserCode]
			get
			{
				m_rptShopWiseSalesReport = Create__Instance__(m_rptShopWiseSalesReport);
				return m_rptShopWiseSalesReport;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_rptShopWiseSalesReport)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_rptShopWiseSalesReport);
				}
			}
		}

		public rptSupplierLedger rptSupplierLedger
		{
			[DebuggerNonUserCode]
			get
			{
				m_rptSupplierLedger = Create__Instance__(m_rptSupplierLedger);
				return m_rptSupplierLedger;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_rptSupplierLedger)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_rptSupplierLedger);
				}
			}
		}

		public rptTop100ProductsSalesReport rptTop100ProductsSalesReport
		{
			[DebuggerNonUserCode]
			get
			{
				m_rptTop100ProductsSalesReport = Create__Instance__(m_rptTop100ProductsSalesReport);
				return m_rptTop100ProductsSalesReport;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_rptTop100ProductsSalesReport)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_rptTop100ProductsSalesReport);
				}
			}
		}

		public rptUpdatedPricelistReport rptUpdatedPricelistReport
		{
			[DebuggerNonUserCode]
			get
			{
				m_rptUpdatedPricelistReport = Create__Instance__(m_rptUpdatedPricelistReport);
				return m_rptUpdatedPricelistReport;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_rptUpdatedPricelistReport)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_rptUpdatedPricelistReport);
				}
			}
		}

		public rptViewer rptViewer
		{
			[DebuggerNonUserCode]
			get
			{
				m_rptViewer = Create__Instance__(m_rptViewer);
				return m_rptViewer;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_rptViewer)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_rptViewer);
				}
			}
		}

		public rptWorkInProcessQty rptWorkInProcessQty
		{
			[DebuggerNonUserCode]
			get
			{
				m_rptWorkInProcessQty = Create__Instance__(m_rptWorkInProcessQty);
				return m_rptWorkInProcessQty;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_rptWorkInProcessQty)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_rptWorkInProcessQty);
				}
			}
		}

		public SalesPersonCommission SalesPersonCommission
		{
			[DebuggerNonUserCode]
			get
			{
				m_SalesPersonCommission = Create__Instance__(m_SalesPersonCommission);
				return m_SalesPersonCommission;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_SalesPersonCommission)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_SalesPersonCommission);
				}
			}
		}

		public ShopAuditingViewer ShopAuditingViewer
		{
			[DebuggerNonUserCode]
			get
			{
				m_ShopAuditingViewer = Create__Instance__(m_ShopAuditingViewer);
				return m_ShopAuditingViewer;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_ShopAuditingViewer)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_ShopAuditingViewer);
				}
			}
		}

		public SMSProgressBar SMSProgressBar
		{
			[DebuggerNonUserCode]
			get
			{
				m_SMSProgressBar = Create__Instance__(m_SMSProgressBar);
				return m_SMSProgressBar;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_SMSProgressBar)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_SMSProgressBar);
				}
			}
		}

		public Test Test
		{
			[DebuggerNonUserCode]
			get
			{
				m_Test = Create__Instance__(m_Test);
				return m_Test;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Test)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Test);
				}
			}
		}

		public TransferInvoices TransferInvoices
		{
			[DebuggerNonUserCode]
			get
			{
				m_TransferInvoices = Create__Instance__(m_TransferInvoices);
				return m_TransferInvoices;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_TransferInvoices)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_TransferInvoices);
				}
			}
		}

		public uiCtrlLogin uiCtrlLogin
		{
			[DebuggerNonUserCode]
			get
			{
				m_uiCtrlLogin = Create__Instance__(m_uiCtrlLogin);
				return m_uiCtrlLogin;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_uiCtrlLogin)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_uiCtrlLogin);
				}
			}
		}

		[DebuggerHidden]
		private static T Create__Instance__<T>(T Instance) where T : Form, new()
		{
			if (Instance == null || (Instance.IsDisposed ? true : false))
			{
				if (m_FormBeingCreated != null)
				{
					if (m_FormBeingCreated.ContainsKey(typeof(T)))
					{
						throw new InvalidOperationException(Utils.GetResourceString("WinForms_RecursiveFormCreate"));
					}
				}
				else
				{
					m_FormBeingCreated = new Hashtable();
				}
				m_FormBeingCreated.Add(typeof(T), null);
				try
				{
					return new T();
				}
				catch (TargetInvocationException ex2) when (((Func<bool>)delegate
				{
					// Could not convert BlockContainer to single expression
					ProjectData.SetProjectError(ex2);
					return ex2.InnerException != null;
				}).Invoke())
				{
					string resourceString = Utils.GetResourceString("WinForms_SeeInnerException", ex2.InnerException.Message);
					throw new InvalidOperationException(resourceString, ex2.InnerException);
				}
				finally
				{
					m_FormBeingCreated.Remove(typeof(T));
				}
			}
			return Instance;
		}

		[DebuggerHidden]
		private void Dispose__Instance__<T>(ref T instance) where T : Form
		{
			instance.Dispose();
			instance = null;
		}

		[DebuggerHidden]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public MyForms()
		{
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public override bool Equals(object o)
		{
			return base.Equals(RuntimeHelpers.GetObjectValue(o));
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		internal new Type GetType()
		{
			return typeof(MyForms);
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public override string ToString()
		{
			return base.ToString();
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	[MyGroupCollection("System.Web.Services.Protocols.SoapHttpClientProtocol", "Create__Instance__", "Dispose__Instance__", "")]
	internal sealed class MyWebServices
	{
		public oneloadpartnterService m_oneloadpartnterService;

		public oneloadpartnterServiceWse m_oneloadpartnterServiceWse;

		public Service m_Service;

		public Testing_Service m_Testing_Service;

		public oneloadpartnterService oneloadpartnterService
		{
			[DebuggerNonUserCode]
			get
			{
				m_oneloadpartnterService = Create__Instance__(m_oneloadpartnterService);
				return m_oneloadpartnterService;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_oneloadpartnterService)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_oneloadpartnterService);
				}
			}
		}

		public oneloadpartnterServiceWse oneloadpartnterServiceWse
		{
			[DebuggerNonUserCode]
			get
			{
				m_oneloadpartnterServiceWse = Create__Instance__(m_oneloadpartnterServiceWse);
				return m_oneloadpartnterServiceWse;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_oneloadpartnterServiceWse)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_oneloadpartnterServiceWse);
				}
			}
		}

		public Service Service
		{
			[DebuggerNonUserCode]
			get
			{
				m_Service = Create__Instance__(m_Service);
				return m_Service;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Service)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Service);
				}
			}
		}

		public Testing_Service Testing_Service
		{
			[DebuggerNonUserCode]
			get
			{
				m_Testing_Service = Create__Instance__(m_Testing_Service);
				return m_Testing_Service;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Testing_Service)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Testing_Service);
				}
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		[DebuggerHidden]
		public override bool Equals(object o)
		{
			return base.Equals(RuntimeHelpers.GetObjectValue(o));
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		[DebuggerHidden]
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		[DebuggerHidden]
		[EditorBrowsable(EditorBrowsableState.Never)]
		internal new Type GetType()
		{
			return typeof(MyWebServices);
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		[DebuggerHidden]
		public override string ToString()
		{
			return base.ToString();
		}

		[DebuggerHidden]
		private static T Create__Instance__<T>(T instance) where T : new()
		{
			if (instance == null)
			{
				return new T();
			}
			return instance;
		}

		[DebuggerHidden]
		private void Dispose__Instance__<T>(ref T instance)
		{
			instance = default(T);
		}

		[DebuggerHidden]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public MyWebServices()
		{
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	[ComVisible(false)]
	internal sealed class ThreadSafeObjectProvider<T> where T : new()
	{
		[CompilerGenerated]
		[ThreadStatic]
		private static T m_ThreadStaticValue;

		internal T GetInstance
		{
			[DebuggerHidden]
			get
			{
				if (m_ThreadStaticValue == null)
				{
					m_ThreadStaticValue = new T();
				}
				return m_ThreadStaticValue;
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		[DebuggerHidden]
		public ThreadSafeObjectProvider()
		{
		}
	}

	private static readonly ThreadSafeObjectProvider<MyComputer> m_ComputerObjectProvider = new ThreadSafeObjectProvider<MyComputer>();

	private static readonly ThreadSafeObjectProvider<MyApplication> m_AppObjectProvider = new ThreadSafeObjectProvider<MyApplication>();

	private static readonly ThreadSafeObjectProvider<User> m_UserObjectProvider = new ThreadSafeObjectProvider<User>();

	private static ThreadSafeObjectProvider<MyForms> m_MyFormsObjectProvider = new ThreadSafeObjectProvider<MyForms>();

	private static readonly ThreadSafeObjectProvider<MyWebServices> m_MyWebServicesObjectProvider = new ThreadSafeObjectProvider<MyWebServices>();

	[HelpKeyword("My.Computer")]
	internal static MyComputer Computer
	{
		[DebuggerHidden]
		get
		{
			return m_ComputerObjectProvider.GetInstance;
		}
	}

	[HelpKeyword("My.Application")]
	internal static MyApplication Application
	{
		[DebuggerHidden]
		get
		{
			return m_AppObjectProvider.GetInstance;
		}
	}

	[HelpKeyword("My.User")]
	internal static User User
	{
		[DebuggerHidden]
		get
		{
			return m_UserObjectProvider.GetInstance;
		}
	}

	[HelpKeyword("My.Forms")]
	internal static MyForms Forms
	{
		[DebuggerHidden]
		get
		{
			return m_MyFormsObjectProvider.GetInstance;
		}
	}

	[HelpKeyword("My.WebServices")]
	internal static MyWebServices WebServices
	{
		[DebuggerHidden]
		get
		{
			return m_MyWebServicesObjectProvider.GetInstance;
		}
	}
}
