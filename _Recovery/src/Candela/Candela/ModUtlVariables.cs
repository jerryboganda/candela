using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;
using Model;

namespace Candela;

[StandardModule]
internal sealed class ModUtlVariables
{
	public static ImageList gobjMyImageListForOperationBar;

	public static ImageList gobjMyBigImageListForOperationBar;

	public static SecurityUser gObjUserInfo;

	public static ToolTip gObjToolTip = new ToolTip();

	public static RightToLeft gEnumIsRightToLeft;

	public static int gintProductHelpLeftLocation = 0;

	public static int gintProductHelpTopLocation = 0;

	public static string gstrReportPath;

	public static StringBuilder strLangSQL = new StringBuilder();

	public static StringBuilder strMenuLangSQL = new StringBuilder();

	public static double PageHieght = 11.5;

	public static double PageWidth = 8.5;

	public static double TopMargin = 0.01;

	public static double BottomMargin = 0.01;

	public static double LeftMargin = 0.2;

	public static double RightMargin = 0.2;

	public static string InvoicePrinter = string.Empty;

	public static string InvoiceName = "Custom Invoice";

	public static bool IsSecondryPrinter = false;

	public static bool IsFinjaCustomer = false;

	public static bool RefreshStockOnF5 = true;

	public static string strOfflineTillServerName = string.Empty;

	public static string strOfflineTillDatabase = string.Empty;

	public static bool IsFirstTimeTransfer = false;

	public static bool gblnPendingSalesExist = false;

	public static bool gblnIsTrainingMode = false;

	public static bool gblnRestaurant_Sales = false;

	public static bool gblnTableConfig = false;

	public static double ExchangeRate = 1.0;

	public static double BaseToCurrency = 1.0;

	public static string CurrencySymbol;

	public static bool ActivateIt = false;

	public static bool IsAutoGenerateC25Report = false;

	public static int STRDispatchIDs = 0;

	public static bool gblnIsTouchViewSales = false;

	public static string gstrMsgTitle = "Candela";

	public static string gStrMsgPersonalEdition;

	public static string gStrMsgProfessionalEdition;

	public static string gStrMsgEnterPriseEdition;

	public static int gFlag;

	public static bool gblnShowSaveConfirmationMessages = true;

	public static bool gblnShowAfterUpdateMessages = true;

	public static string gstrComboZeroIndexString = "---Select---";

	public static string gstrMsgSave;

	public static string gstrMsgUpdate;

	public static string gstrMsgAfterUpdate;

	public static string gstrMsgDelete;

	public static string gstrMsgExit;

	public static string gstrValueRequired;

	public static string gstrMsgPasswordMatch;

	public static string gstrMsgDeleteByEndDate;

	public static string gstrMsgNameRequired;

	public static string gstrMsgCodeRequired;

	public static string gstrMsgComboSelectionRequired;

	public static string gstrMsgNumericRequired;

	public static string gstrMsgWrongInput;

	public static string gstrMsgRecordRequiredInGrid = "There must be one records in grid";

	public static string gstrMsgAfterExport;

	public static string gstrMsgAfterCSV;

	public static string gstrMsgAfterPrint;

	public static string gstrMsgAfterPDF;

	public static string gstrMsgRightToViewOption;

	public static string MsgBox_OK;

	public static string MsgBox_Yes;

	public static string MsgBox_No;

	public static bool gblnShowHelp = false;

	public static string gMsgSTRUpdation;

	public static string gMsgAssPrdGrdPopulate;

	public static string gMsgAssRevertPhyAudit;

	public static string gMsgBatchCntZero;

	public static string gMsgNtFoundBussStartDt;

	public static string gMsgCntDeletePO;

	public static string gMsgCntDeleteLastClDt;

	public static string gMsgCntUpdClosedPO;

	public static string gMsgCntUpdShopInv;

	public static string gMsgMustSelectCC;

	public static string gMsgCustSignNtSaved;

	public static string gMsgCClaimsPosted;

	public static string gMsgCustJoinDtSmallThnShopClDt;

	public static string gMsgDBBackupSucc;

	public static string gMsgDBRestoredSucc;

	public static string gMsgPODtCntLessThnClDt;

	public static string gMsgDtRangeCntBeGreaterThnMonth;

	public static string gMsgDelNtAllowed;

	public static string gMsgDeliveryDtCntLesThnOrdDt;

	public static string gMsgDeliveryDtMustGrtThenOrdDt;

	public static string gMsgSTRGenerateFailedDelivMedia;

	public static string gMsgAssuranceSendEmail;

	public static string gMsgAssuranceDeleteEmptyRows;

	public static string gMsgAssuranceDelHoldInvoice;

	public static string gMsgAssuranceToHoldInv;

	public static string gMsgAssuranceUpdtHoldInv;

	public static string gMsgDOBCntGrtThnCDt;

	public static string gMsgDueDtMustGrtThnInvDt;

	public static string gMsgEmailSentSucc;

	public static string gMsgEnterValidComb;

	public static string gMsgFrmDtMustLesThnToDt;

	public static string gMsgEnterValidPrc;

	public static string gMSgEnterValidPassPort;

	public static string gMsgEnterValidRecDt;

	public static string gMsgEnterValidSize;

	public static string gMsgEnterValidInvNo;

	public static string gMsgEnterPrdCdInGrdCnt;

	public static string gMsgEnterReturnInvNo;

	public static string gMsgEnterValidDispDt;

	public static string gMsgSTRCompleteAdjus;

	public static string gMsgDefNewLineItems;

	public static string gMsgDefSuppOpenBal;

	public static string gMsgSelectDistinationShop;

	public static string gMsgFrmTimeMustLesThnToTime;

	public static string gMsgSTRFurtherNotAllowed;

	public static string gMsgInvalidPassword;

	public static string gMsgInvalidPasswordTryAgain;

	public static string gMsgInvalidSizesCntShdBeLess;

	public static string gMsgInvalidValue;

	public static string gMsgInvCntDelBecReturnISThere;

	public static string gMsgInvCntBeDupAgainstSupp;

	public static string gMsgLastClDtCantGrtThanInvDt;

	public static string gMsgLastClDtCantGrtThanRetDt;

	public static string gMsgLenSMSCntBeGreater;

	public static string gMsgLoginInvalid;

	public static string gMsgSTRFromNoMustBeGrtThnToNo;

	public static string gMsgMemberBlockUnblockComp;

	public static string gMsgMemberCardGenerated;

	public static string gMsgSendingMsgFailed;

	public static string gMsgLenOfMessage;

	public static string gMsgSentTo;

	public static string gMsgSTRDispAtleaseOneQty;

	public static string gMsgSTRCntGenerateNegInv;

	public static string gMsgSTRNewProdNotAllowed;

	public static string gMsgSeelctBatchForLables;

	public static string gMsgSelectMemberForPrinting;

	public static string gMsgSelectProCombination;

	public static string gMsgNoDataFound;

	public static string gMsgNoDataFoundInGrid;

	public static string gMsgNoDataToSave;

	public static string gMsgNoParametersToSearch;

	public static string gMsgNoLineItemsDefined;

	public static string gMsgNoLineItemsSelected;

	public static string gMsgNoMemberProvidedForSearch;

	public static string gMsgNoMoreSTRQty;

	public static string gMsgNoProductSelected;

	public static string gMsgNoRecordSelected;

	public static string gMsgNoDataToSaveGenerateCards;

	public static string gMsgNoSizeSelected;

	public static string gMsgNoSTRSelectedForPrinting;

	public static string gMsgTransFailed;

	public static string gMsgNumericValueReq;

	public static string gMsgNoShopSelected;

	public static string gMsgOverlapingRange;

	public static string gMsgPasswordChanged;

	public static string gMsgAmountCantZero;

	public static string gMsgPDategrThanClosingDate;

	public static string gMsgPhAuditReverted;

	public static string gMsgPhAuditRevertedSuccessfully;

	public static string gMsgValidClosingDate;

	public static string gMsgConfirmNewPsw;

	public static string gMsgValidBarredDate;

	public static string gMsgAmountValidation;

	public static string gMsgItemwithOrderQty;

	public static string gMsgBackupFileLocation;

	public static string gMsgBackupFileName;

	public static string gMsgBackupName;

	public static string gMsgCashInHand;

	public static string gMsgCustomerCodeValidation;

	public static string gMsgGLAccountValidation;

	public static string gMsgMessageValidatin;

	public static string gMsgNewPasswordValidation;

	public static string gMsgOldPasswordValidation;

	public static string gMsgAlterationDetailValidation;

	public static string gMsgPositiveAmountValidation;

	public static string gMsgRegKeyValidatin;

	public static string gMsgTemplateNameValidation;

	public static string gMsgMessageDescValidation;

	public static string gMsgSubjectValidatin;

	public static string gMsgValueRangeValidation;

	public static string gMsgGenerateReportValidation;

	public static string gMsgPhAuditReindex;

	public static string gMsgSelectDBValidation;

	public static string gMsgSupplierValidation;

	public static string gMsgAccountValidation;

	public static string gMsgEmailAddValidation;

	public static string gMsgMobNoValidation;

	public static string gMsgLineItemValidation;

	public static string gMsgMemeberShipTypeValidation;

	public static string gMsgFileSendValidation;

	public static string gMsgSTRQuantityValidation;

	public static string gMsgDueBalanceValidation;

	public static string gMsgPOPhysicaAutidDateValidation;

	public static string gMsgPOCloseStatusValidation;

	public static string gMsgProdExistsValidation;

	public static string gMsgProdExistsInGridValidation;

	public static string gMsgFingerPrintConfirm;

	public static string gMsgProductSelectionValidation;

	public static string gMsgPublisherAndPublicationValidation;

	public static string gMsgPublisherNameValidation;

	public static string gMsgPurDateLastPhyValidation;

	public static string gMsgQtyNumericValidation;

	public static string gMsgQtyZeroValidation;

	public static string gMsgReceiptAgainstPOValidation;

	public static string gMsgRecvDispDateValidation;

	public static string gMsgLastClosingDateValidation;

	public static string gMsgRecordNoFoundValidatin;

	public static string gMsgRecordSaveConfirm;

	public static string gMsgRegFailedConfirm;

	public static string gMsgReplicationCompConfirm;

	public static string gMsgQtyNoAvailValidation;

	public static string gMsgRetDateLastPhyValidation;

	public static string gMsgSDRExisitsValidatin;

	public static string gMsgSDRDateValidation;

	public static string gMsgSearchDateValidation;

	public static string gMsgCreditCardValidation;

	public static string gMsgExpenseValidation;

	public static string gMsgSalesTypeValidation;

	public static string gMsgShopSelectionValidation;

	public static string gMsgStatusSelectionValidation;

	public static string gMsgVendorValidation;

	public static string gMsgCustomerGroupValidation;

	public static string gMsgCustomerTypeValidation;

	public static string gMsgDestShopValidation;

	public static string gMsgProductCombValidation;

	public static string gMsgProductCodeValidation;

	public static string gMsgProductSizeValidation;

	public static string gMsgSourceShopValidation;

	public static string gMsgSizeNotExisitsValidation;

	public static string gMsgServerNotFoundValidation;

	public static string gMsgShopInvUpdatedConfirm;

	public static string gMsgShopClosingDateValidation;

	public static string gMsgShopMsgSaveConfirm;

	public static string gMsgShopMsgUpdateConfirm;

	public static string gMsgSizeorPriceValidation;

	public static string gMsgCodeInGivenRangeValidation;

	public static string gMsgProductCantDeactiveValidation;

	public static string gMsgProductZeroPrice;

	public static string gMsgProductNotFoundSTR;

	public static string gMsgSourceRangeValidation;

	public static string gMsgSplictInvAmtGrZeroValidation;

	public static string gMsgSplitInvCantUpdateValidation;

	public static string gMsgSQLRepFailureConfirm;

	public static string gMsgStartMergReplInfo;

	public static string gMsgSTRRecNotExisitValidation;

	public static string gMsgSTRSizeValidation;

	public static string gMsgSTRCloseConfirm;

	public static string gMsgSTRDispConfirm;

	public static string gMsgSTRRecvConfirm;

	public static string gMsgSTRSettedConfirm;

	public static string gMsgSTRNotDispConfirm;

	public static string gMsgSupClosingDateGrInvDateValidation;

	public static string gMsgSupClosingDateGrRetDateValidation;

	public static string gMsgSwapingResValidation;

	public static string gMsgSystemInfoConfirm;

	public static string gMsgTemplateNameExistsValidation;

	public static string gMsgRegLSProductConfirm;

	public static string gMsgNegativeAmtValidation;

	public static string gMsgNoChangeInGridValidation;

	public static string gMsgNoValidRecInGridValidation;

	public static string gMsgOneRecordValidation;

	public static string gMsgWarehouseShopValidation;

	public static string gMsgProductEnteredValidation;

	public static string gMsgProdBlockForShopValidation;

	public static string gMsgRefNotExisitsValidation;

	public static string gMsgSTRNoAdjDataValidation;

	public static string gMsgReplUserValidation;

	public static string gMsgHOUserValiadtion;

	public static string gMsgTransBeforePhyValidation;

	public static string gMsgTransFailedConfirm;

	public static string gMsgTryDateValidation;

	public static string gMsgUserGroupValidation;

	public static string gMsgValueRequired;

	public static string gMsgNewandConfirmPswValidation;

	public static string gMsgNegativeSourceShopValidation;

	public static string gMsgUpdatePOValidation;

	public static string gstrSelectedAttribute = string.Empty;

	public static string gMsgLineItemReqValidation;

	public static string gMsgPrdCodeReqValidation;

	public static string gMsgPrdNameReqValidation;

	public static string gMsgSizeReqValidation;

	public static string gMsgCombReqValidation;

	public static string gMsgPrdCodeExistsValidation;

	public static string gMsgValueGr100Validation;

	public static string gMsgPrdTypeValidation;

	public static string gMsgPrdAssemblyValidation;

	public static string gMsgDuplicatePrdNameValidation;

	public static string gMsgDuplicateVendorValidation;

	public static string gMsgPrdPriceValidation;

	public static string gMsgSelectPrdValidation;

	public static string gMsgRecordDelete;

	public static string gMsgValidImgFile;

	public static string gMsgSelectPrdFirst;

	public static string gMsgSelectCategory;

	public static string gMsgDeleteConfirm_PrdForm;

	public static string gMsgDeleteConfirm1_PrdForm;

	public static string gMsgDeleteDefaultValues;

	public static string gMsgNoDefaultValueSave_PrdForm;

	public static string gMsgNoDefaultValueSave1_PrdForm;

	public static string gMsgShopLicReq;

	public static string gMsgEndDateValidation;

	public static string gMsgAcSeletion_ShopForm;

	public static string gMsgCrCardSeletion;

	public static string gMsgArticlePriceValidation;

	public static string gMsgReadyForSaveInfo;

	public static string gMsgSavingRecInfo;

	public static string gMsgShopSelection_ShopPrice;

	public static string gMsgLoadingDataInfo;

	public static string gMsgLoadingPrdInfo;

	public static string gMsgShopSelection_B4Print;

	public static string gMsgSKUAreadyExist;

	public static string gMsgSelectAtleastOneDay;

	public static string gMsgSelectAtleastOnePrd;

	public static string gMsgDiscExistValidation;

	public static string gMsgUpdatingRecInfo;

	public static string gMsgLoadItemInGrid;

	public static string gMsgCClaimPosted;

	public static string gMsgCClaimHasPosted;

	public static string gMsgMemberCardPrConfirm;

	public static string gMsgNoMemberSelected;

	public static string gMsgSuccessfullyCompleted;

	public static string gMsgErrVerUpdate;

	public static string gMsgSchemaVerMsg;

	public static string gMsgSchemaVerTitle;

	public static string gMsgMemLabelPrinting;

	public static string gMsgMemMailPrinting;

	public static string gMsgMemDiscCoupons;

	public static string gMsgNoDataFoundForBarcode;

	public static string gMsgEnterQtyValidation;

	public static string gMsgAssemblySupplierValidation;

	public static string gMsgAssemblyItemValidation;

	public static string gMsgReqQtyNotAvailableAtShop;

	public static string gMsgAssemblyCrConfir;

	public static string gMsgAssemblyDismentalConfir;

	public static string gMsgSaveDetailValidation;

	public static string gMsgStockExistValidation;

	public static string gMsgSTRCannotGenerated;

	public static string gMsgSTRLoading;

	public static string gMsgSTRGenerating;

	public static string gMsgSTRAdjQtyNotBal;

	public static string gMsgSTRSelectionValidation;

	public static string gMsgSTRCannotCancel;

	public static string gMsgSTRCancelConfirmation;

	public static string gMsgSTRBeCareful;

	public static string gMsgSTRCancelConfirmation1;

	public static string gMsgSTRCanceling;

	public static string gMsgSTRTemplateDelete;

	public static string gMsgSTRTemplateUpdateValidation;

	public static string gMsgAdjAmtValidation;

	public static string gMsgGRNCantOpen;

	public static string gMsgPOClosedOrNotExist;

	public static string gMsgPrdAlreadyExistsGRN;

	public static string gMsgAddMoreQty;

	public static string gMsgConfirmation;

	public static string gMsgPercCostNotChange;

	public static string gMsgRecodNotSaved;

	public static string gMsgClosingDateGrThanLastClosing;

	public static string gMsgConnError;

	public static string gMsgSchemaVerError;

	public static string gMsgFingerPrintEmailConfr;

	public static string gMsgGetRegKey;

	public static string gMsgToolTipValidation;

	public static string gMsgInvalidFile;

	public static string gMsgCompleteBackup;

	public static string gMsgLoadExcelFile;

	public static string gMsgInvalidFileFormat;

	public static string gMsgSpChrFound;

	public static string gMsgInvalidCodeLength;

	public static string gMsgInvalidSourceFileFormat;

	public static string gMsgLicenseReqPOS;

	public static string gMsgPublicationNameNotFound;

	public static string gMsgConnectToServer;

	public static string gMsgClosingDateGrThanLastClosing_Cust;

	public static string gMsgInvalidCustomer;

	public static string gMsgAnniversaryDateValidation;

	public static string gMsgEmployeeSelection;

	public static string gMsgNoPrdFoundatSelectedShop;

	public static string gMsgSavePhysicalAudit;

	public static string gMsgViewDifferentRowsOnly;

	public static string gMsgRowsHighlighted;

	public static string gMsgPhyQtySetZero;

	public static string gMsgPhoneRequired;

	public static string gMsgNoRecordFoundForPrint;

	public static string gMsgProductNotFound;

	public static string gMsgCantDeleteClosing;

	public static string gMsgUpDelNotAllowed;

	public static string gMsgPhysicalCash;

	public static string gMsgNothinginReport;

	public static string gMsgNoDataExists;

	public static string gMsgSelectValidCustomer;

	public static string gMsgFromDateValidation;

	public static string gMsgToDateValidation;

	public static string gMsgValidCustomerNo;

	public static Color gobjRequiredFieldtBKColor = Color.FromArgb(255, 255, 192);

	public static Color gobjDisabledFieldtBKColor = Color.FromArgb(168, 226, 238);

	public static Color gobjDefaultForColorForInputField = Control.DefaultForeColor;

	public static Font gobjDefaultFontSettingForLables;

	public static Font gobjDefaultFontSettingForInput;

	public static Font gobjDefaultFontSettingForTabs;

	public static Font gobjDefaultFontSettingForMenu;

	public static bool gblnTrialVersion;

	public static string whatsappmessage;

	public static string phoneNumber;

	public static string WhatsappreceiptFileName;
}
