using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using Candela.My;
using Candela.My.Resources;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Newtonsoft.Json;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmSTRProcess_1 : Form, IGeneral, IReportsInterface
{
	private enum EnumGridSTRProcessMaster
	{
		STR_ID,
		Master_STR_ID,
		STR_Number,
		Order_Qty,
		Dispatch_Qty,
		Dispatch_Value,
		Dispatch_CostValue,
		Receive_Qty,
		Receive_Value,
		Receive_CostValue,
		Issue_Date,
		Dispatch_Date,
		Dispatch_ShopID,
		Dispatched_From,
		Dispatch_Status,
		Dispatched_By,
		Receive_Date,
		Receive_shop_ID,
		Received_on,
		Receive_Status,
		Received_By,
		StrStatus,
		Str_Mode,
		Dispatch_Mode,
		UserName,
		Ref_No,
		Comments,
		Delivery_Media,
		IssueTime,
		DispatchTime,
		ReceiveTime
	}

	private enum EnumTabPages
	{
		STRViewer,
		DispatchReceipt,
		AdjustmentNewSTR,
		AdjusmentViewer
	}

	private enum EnumGridAdjusment
	{
		STRItemAdjID,
		STRItemID,
		Product_ItemID,
		Product,
		ProductName,
		DispatchQty,
		ReceiveQty,
		STRSwapped,
		STRLoss,
		STRAccess,
		STRNew,
		STRTotal,
		AdjustedQty,
		ShopAdj,
		TempCol
	}

	private enum EnumgrdDiaptachReceipt
	{
		STRItemAdjID,
		STRItemID,
		Product_ItemID,
		Product,
		ProductName,
		DispatchQty,
		ReceiveQty,
		STRSwapped,
		STRLoss,
		STRAccess,
		STRNew,
		STRTotal,
		AdjustedQty,
		ShopAdj
	}

	private enum EnumDipatchCopy
	{
		LineItemID,
		ProductItemID,
		Product,
		ProductName,
		Existing_Qty,
		STRQty,
		STRQty_inPacka,
		CartonNumber,
		DispatchQty,
		DispatchQty_inPacks,
		DispatchedValue,
		ReceiveQty,
		ReceiveQty_inPacks,
		ReceivedValue,
		STRItemID,
		Desc,
		Pur_conv_Factor,
		BatchNo,
		ShowBatch
	}

	private enum EnumGridCartoons
	{
		ProductItemId,
		Count,
		Quantity,
		Total,
		Delete
	}

	private enum EnumNewSTRGrid
	{
		ProductItemID,
		ProductCode,
		ProductName,
		DispatchQuantity,
		DispatchShop,
		DispatchShopID,
		ReceiveShopID,
		ReceiveShop,
		DeliveryMode
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct VB_0024StateMachine_1_GeneratePO : IAsyncStateMachine
	{
		internal object _0024awaiter_0;

		internal AsyncTaskMethodBuilder _0024Builder;

		internal object _0024Stack;

		internal int _0024State;

		internal POAPI.str _0024VB_0024Local_s;

		internal string _0024VB_0024Local_strNumber;

		internal frmSTRProcess_1 _0024VB_0024Me;

		internal object _0024VB_0024ResumableLocal_client_00241;

		internal object _0024VB_0024ResumableLocal_json_00241;

		internal string _0024VB_0024ResumableLocal_message_00241;

		internal object _0024VB_0024ResumableLocal_req_00241;

		internal object _0024VB_0024ResumableLocal_response_00241;

		internal string _0024VB_0024ResumableLocal_responseBody_00241;

		internal object _0024VB_0024ResumableLocal_responseStatus_00241;

		internal object _0024VB_0024ResumableLocal_responseText_00241;

		internal string _0024VB_0024ResumableLocal_secretKey_00241;

		internal string _0024VB_0024ResumableLocal_strSQL_00241;

		internal object[] _0024VB_0024ResumableLocal_VB_0024t_array_0024S0_00241;

		internal object[] _0024VB_0024ResumableLocal_VB_0024t_array_0024S1_00241;

		internal bool[] _0024VB_0024ResumableLocal_VB_0024t_array_0024S2_00241;

		internal HttpRequestMessage _0024VB_0024ResumableLocal_VB_0024t_ref_0024S0_00241;

		[CompilerGenerated]
		internal void MoveNext()
		{
			bool flag = true;
			try
			{
				switch (_0024State)
				{
				default:
					try
					{
						object obj;
						object objectValue2;
						object objectValue;
						switch (_0024State)
						{
						default:
						{
							_0024VB_0024ResumableLocal_secretKey_00241 = global::Utility.Utility.GetSystemConfigurationValue("tesSystemsecretKey");
							_0024VB_0024ResumableLocal_json_00241 = JsonConvert.SerializeObject(_0024VB_0024Local_s);
							_0024VB_0024ResumableLocal_VB_0024t_ref_0024S0_00241 = new HttpRequestMessage(HttpMethod.Post, global::Utility.Utility.GetSystemConfigurationValue("tesApiLinkForPO"));
							_0024VB_0024ResumableLocal_VB_0024t_ref_0024S0_00241.Content = new StringContent(Conversions.ToString(_0024VB_0024ResumableLocal_json_00241), Encoding.UTF8, "application/json");
							_0024VB_0024ResumableLocal_req_00241 = _0024VB_0024ResumableLocal_VB_0024t_ref_0024S0_00241;
							_0024VB_0024ResumableLocal_message_00241 = CreateToken(Conversions.ToString(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(_0024VB_0024ResumableLocal_req_00241, null, "Content", new object[0], null, null, null), null, "ReadAsStringAsync", new object[0], null, null, null), null, "Result", new object[0], null, null, null)), _0024VB_0024ResumableLocal_secretKey_00241);
							_0024VB_0024ResumableLocal_client_00241 = new HttpClient();
							object instance = NewLateBinding.LateGet(_0024VB_0024ResumableLocal_client_00241, null, "DefaultRequestHeaders", new object[0], null, null, null);
							_0024VB_0024ResumableLocal_VB_0024t_array_0024S0_00241 = new object[2];
							_0024VB_0024ResumableLocal_VB_0024t_array_0024S0_00241[0] = "x-tes-hmac-sha256";
							_0024VB_0024ResumableLocal_VB_0024t_array_0024S0_00241[1] = _0024VB_0024ResumableLocal_message_00241;
							_0024VB_0024ResumableLocal_VB_0024t_array_0024S1_00241 = _0024VB_0024ResumableLocal_VB_0024t_array_0024S0_00241;
							object[] arguments = _0024VB_0024ResumableLocal_VB_0024t_array_0024S1_00241;
							_0024VB_0024ResumableLocal_VB_0024t_array_0024S2_00241 = new bool[2];
							_0024VB_0024ResumableLocal_VB_0024t_array_0024S2_00241[0] = false;
							_0024VB_0024ResumableLocal_VB_0024t_array_0024S2_00241[1] = true;
							NewLateBinding.LateCall(instance, null, "TryAddWithoutValidation", arguments, null, null, _0024VB_0024ResumableLocal_VB_0024t_array_0024S2_00241, IgnoreReturn: true);
							if (_0024VB_0024ResumableLocal_VB_0024t_array_0024S2_00241[1])
							{
								_0024VB_0024ResumableLocal_message_00241 = (string)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(_0024VB_0024ResumableLocal_VB_0024t_array_0024S1_00241[1]), typeof(string));
							}
							object instance2 = _0024VB_0024ResumableLocal_client_00241;
							_0024VB_0024ResumableLocal_VB_0024t_array_0024S1_00241 = new object[1];
							_0024VB_0024ResumableLocal_VB_0024t_array_0024S1_00241[0] = RuntimeHelpers.GetObjectValue(_0024VB_0024ResumableLocal_req_00241);
							_0024VB_0024ResumableLocal_VB_0024t_array_0024S0_00241 = _0024VB_0024ResumableLocal_VB_0024t_array_0024S1_00241;
							object[] arguments2 = _0024VB_0024ResumableLocal_VB_0024t_array_0024S0_00241;
							_0024VB_0024ResumableLocal_VB_0024t_array_0024S2_00241 = new bool[1];
							_0024VB_0024ResumableLocal_VB_0024t_array_0024S2_00241[0] = true;
							object instance3 = NewLateBinding.LateGet(instance2, null, "SendAsync", arguments2, null, null, _0024VB_0024ResumableLocal_VB_0024t_array_0024S2_00241);
							if (_0024VB_0024ResumableLocal_VB_0024t_array_0024S2_00241[0])
							{
								_0024VB_0024ResumableLocal_req_00241 = RuntimeHelpers.GetObjectValue(_0024VB_0024ResumableLocal_VB_0024t_array_0024S0_00241[0]);
							}
							objectValue = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(instance3, null, "GetAwaiter", new object[0], null, null, null));
							if (!Conversions.ToBoolean(NewLateBinding.LateGet(objectValue, null, "IsCompleted", new object[0], null, null, null)))
							{
								_0024State = 0;
								_0024awaiter_0 = RuntimeHelpers.GetObjectValue(objectValue);
								ICriticalNotifyCompletion awaiter = objectValue as ICriticalNotifyCompletion;
								if (awaiter != null)
								{
									_0024Builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								}
								else
								{
									INotifyCompletion awaiter2 = (INotifyCompletion)objectValue;
									_0024Builder.AwaitOnCompleted(ref awaiter2, ref this);
								}
								flag = false;
								return;
							}
							goto IL_02cb;
						}
						case 0:
							_0024State = -1;
							objectValue = RuntimeHelpers.GetObjectValue(_0024awaiter_0);
							goto IL_02cb;
						case 1:
							{
								_0024State = -1;
								objectValue = RuntimeHelpers.GetObjectValue(_0024awaiter_0);
								break;
							}
							IL_02cb:
							obj = NewLateBinding.LateGet(objectValue, null, "GetResult", new object[0], null, null, null);
							objectValue = null;
							objectValue2 = RuntimeHelpers.GetObjectValue(obj);
							_0024VB_0024ResumableLocal_response_00241 = objectValue2;
							_0024VB_0024ResumableLocal_responseStatus_00241 = NewLateBinding.LateGet(_0024VB_0024ResumableLocal_response_00241, null, "StatusCode", new object[0], null, null, null).ToString();
							_0024VB_0024ResumableLocal_responseText_00241 = _0024VB_0024ResumableLocal_response_00241.ToString();
							objectValue = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(_0024VB_0024ResumableLocal_response_00241, null, "Content", new object[0], null, null, null), null, "ReadAsStringAsync", new object[0], null, null, null), null, "GetAwaiter", new object[0], null, null, null));
							if (!Conversions.ToBoolean(NewLateBinding.LateGet(objectValue, null, "IsCompleted", new object[0], null, null, null)))
							{
								_0024State = 1;
								_0024awaiter_0 = RuntimeHelpers.GetObjectValue(objectValue);
								ICriticalNotifyCompletion awaiter = objectValue as ICriticalNotifyCompletion;
								if (awaiter != null)
								{
									_0024Builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								}
								else
								{
									INotifyCompletion awaiter2 = (INotifyCompletion)objectValue;
									_0024Builder.AwaitOnCompleted(ref awaiter2, ref this);
								}
								flag = false;
								return;
							}
							break;
						}
						object obj2 = NewLateBinding.LateGet(objectValue, null, "GetResult", new object[0], null, null, null);
						objectValue = null;
						string text = Conversions.ToString(obj2);
						_0024VB_0024ResumableLocal_responseBody_00241 = text;
						_0024VB_0024ResumableLocal_strSQL_00241 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat("Insert into [dbo].[tbltestsystemlog]  ([TimeStamp] ,[SKU_Code] ,[Response], [ResponceType] ) VALUES('" + Strings.Format(DateAndTime.Now, "yyyy-MM-dd HH:mm:ss tt"), "', '"), _0024VB_0024Local_strNumber), "', '"), _0024VB_0024ResumableLocal_responseStatus_00241), "', '"), _0024VB_0024ResumableLocal_responseBody_00241), "')"));
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, _0024VB_0024ResumableLocal_strSQL_00241, null);
					}
					catch (Exception ex)
					{
						ProjectData.SetProjectError(ex);
						Exception ex2 = ex;
						ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
						ProjectData.ClearProjectError();
					}
					break;
				}
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception exception = ex3;
				_0024State = 2;
				_0024Builder.SetException(exception);
				ProjectData.ClearProjectError();
				return;
			}
			_0024State = 2;
			_0024Builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerNonUserCode]
		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine sm)
		{
			_0024Builder.SetStateMachine(sm);
		}
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

	[AccessedThroughProperty("TabSTRProcess")]
	private TabControl _TabSTRProcess;

	[AccessedThroughProperty("TabPgSTRViewer")]
	private TabPage _TabPgSTRViewer;

	[AccessedThroughProperty("grdResult")]
	private GroupBox _grdResult;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("grpDates")]
	private GroupBox _grpDates;

	[AccessedThroughProperty("Button2")]
	private Button _Button2;

	[AccessedThroughProperty("uiReceiveDateToUpdate")]
	private DateTimePicker _uiReceiveDateToUpdate;

	[AccessedThroughProperty("uiDispatchDateToUpdate")]
	private DateTimePicker _uiDispatchDateToUpdate;

	[AccessedThroughProperty("uibtnDatesUpdates")]
	private Button _uibtnDatesUpdates;

	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	[AccessedThroughProperty("Label8")]
	private Label _Label8;

	[AccessedThroughProperty("lstSTRChain")]
	private ListView _lstSTRChain;

	[AccessedThroughProperty("grpShowValues")]
	private GroupBox _grpShowValues;

	[AccessedThroughProperty("optBothRC")]
	private RadioButton _optBothRC;

	[AccessedThroughProperty("optRetail")]
	private RadioButton _optRetail;

	[AccessedThroughProperty("optCost")]
	private RadioButton _optCost;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("btnCancelSTR")]
	private Button _btnCancelSTR;

	[AccessedThroughProperty("btnShowAdjsutment")]
	private Button _btnShowAdjsutment;

	[AccessedThroughProperty("grpFilterGrid")]
	private GroupBox _grpFilterGrid;

	[AccessedThroughProperty("grpFilterDateRange")]
	private GroupBox _grpFilterDateRange;

	[AccessedThroughProperty("chkIsDateRangeForFilter")]
	private CheckBox _chkIsDateRangeForFilter;

	[AccessedThroughProperty("optReceive")]
	private RadioButton _optReceive;

	[AccessedThroughProperty("dtpEndDate")]
	private DateTimePicker _dtpEndDate;

	[AccessedThroughProperty("optIssue")]
	private RadioButton _optIssue;

	[AccessedThroughProperty("lblDateSeperation")]
	private Label _lblDateSeperation;

	[AccessedThroughProperty("dtpStartDate")]
	private DateTimePicker _dtpStartDate;

	[AccessedThroughProperty("optDispatch")]
	private RadioButton _optDispatch;

	[AccessedThroughProperty("ddlDispatchShopFilter")]
	private ComboBox _ddlDispatchShopFilter;

	[AccessedThroughProperty("lblDispatchShopFilter")]
	private Label _lblDispatchShopFilter;

	[AccessedThroughProperty("ddlReceiveShopFilter")]
	private ComboBox _ddlReceiveShopFilter;

	[AccessedThroughProperty("lblReceiveShopFilter")]
	private Label _lblReceiveShopFilter;

	[AccessedThroughProperty("grpMasterNo")]
	private GroupBox _grpMasterNo;

	[AccessedThroughProperty("lblSTRNoDash")]
	private Label _lblSTRNoDash;

	[AccessedThroughProperty("txtMasterSTRNoTo")]
	private TextBox _txtMasterSTRNoTo;

	[AccessedThroughProperty("chkISSTRNo")]
	private CheckBox _chkISSTRNo;

	[AccessedThroughProperty("txtMasterSTRNoFrom")]
	private TextBox _txtMasterSTRNoFrom;

	[AccessedThroughProperty("btnSearch")]
	private Button _btnSearch;

	[AccessedThroughProperty("ddlSTRStatusFilter")]
	private ComboBox _ddlSTRStatusFilter;

	[AccessedThroughProperty("lblSTRStatusFilter")]
	private Label _lblSTRStatusFilter;

	[AccessedThroughProperty("grpActivityType")]
	private GroupBox _grpActivityType;

	[AccessedThroughProperty("optDispatchFilter")]
	private RadioButton _optDispatchFilter;

	[AccessedThroughProperty("OptReceiveFilter")]
	private RadioButton _OptReceiveFilter;

	[AccessedThroughProperty("TabPgSTRReceiver")]
	private TabPage _TabPgSTRReceiver;

	[AccessedThroughProperty("GroupBox7")]
	private GroupBox _GroupBox7;

	[AccessedThroughProperty("btnInProcess")]
	private Button _btnInProcess;

	[AccessedThroughProperty("grdDispatchReceipt")]
	private GridEX _grdDispatchReceipt;

	[AccessedThroughProperty("UiCtrlGridBar2")]
	private uiCtrlGridBar _UiCtrlGridBar2;

	[AccessedThroughProperty("GroupBox8")]
	private GroupBox _GroupBox8;

	[AccessedThroughProperty("GroupBox11")]
	private GroupBox _GroupBox11;

	[AccessedThroughProperty("SessionControl")]
	private uiCtrlSessions _SessionControl;

	[AccessedThroughProperty("grpReceive")]
	private GroupBox _grpReceive;

	[AccessedThroughProperty("dtpReceiveDate")]
	private DateTimePicker _dtpReceiveDate;

	[AccessedThroughProperty("dtpReceiveDate1")]
	private DateTimePicker _dtpReceiveDate1;

	[AccessedThroughProperty("lblRecStatusShow")]
	private TextBox _lblRecStatusShow;

	[AccessedThroughProperty("lblReceivedBy")]
	private TextBox _lblReceivedBy;

	[AccessedThroughProperty("lblRecStatus")]
	private Label _lblRecStatus;

	[AccessedThroughProperty("btnReceivedCopy")]
	private Button _btnReceivedCopy;

	[AccessedThroughProperty("lblScanProduct")]
	private Label _lblScanProduct;

	[AccessedThroughProperty("txtReceiveProducts")]
	private uiCtrlProductCode _txtReceiveProducts;

	[AccessedThroughProperty("lblReceiveBy")]
	private Label _lblReceiveBy;

	[AccessedThroughProperty("lbldtpReecDate")]
	private Label _lbldtpReecDate;

	[AccessedThroughProperty("grpDispatch")]
	private GroupBox _grpDispatch;

	[AccessedThroughProperty("dtpDispatchDateShow")]
	private DateTimePicker _dtpDispatchDateShow;

	[AccessedThroughProperty("dtpDispatchDateShow1")]
	private DateTimePicker _dtpDispatchDateShow1;

	[AccessedThroughProperty("lblDispatchStatus")]
	private TextBox _lblDispatchStatus;

	[AccessedThroughProperty("lblDispatchDeliveryMode")]
	private TextBox _lblDispatchDeliveryMode;

	[AccessedThroughProperty("lblDispatchPerson")]
	private TextBox _lblDispatchPerson;

	[AccessedThroughProperty("lblCarton")]
	private Label _lblCarton;

	[AccessedThroughProperty("lblStatus")]
	private Label _lblStatus;

	[AccessedThroughProperty("lblRefNo")]
	private Label _lblRefNo;

	[AccessedThroughProperty("txtDispatchRefNo")]
	private TextBox _txtDispatchRefNo;

	[AccessedThroughProperty("lblScanProducts")]
	private Label _lblScanProducts;

	[AccessedThroughProperty("txtDispatchedProducts")]
	private uiCtrlProductCode _txtDispatchedProducts;

	[AccessedThroughProperty("btnDispatchCopy")]
	private Button _btnDispatchCopy;

	[AccessedThroughProperty("lblDispatchBy")]
	private Label _lblDispatchBy;

	[AccessedThroughProperty("dtpDispatchDate")]
	private Label _dtpDispatchDate;

	[AccessedThroughProperty("TabPgSTRAdjustment")]
	private TabPage _TabPgSTRAdjustment;

	[AccessedThroughProperty("GroupBox17")]
	private GroupBox _GroupBox17;

	[AccessedThroughProperty("btnShiftQuantity")]
	private Button _btnShiftQuantity;

	[AccessedThroughProperty("btnSetShop")]
	private Button _btnSetShop;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("UiCtrlGridBar5")]
	private uiCtrlGridBar _UiCtrlGridBar5;

	[AccessedThroughProperty("grdNewSTR")]
	private GridEX _grdNewSTR;

	[AccessedThroughProperty("lstReceivingShops")]
	private ListBox _lstReceivingShops;

	[AccessedThroughProperty("Label19")]
	private Label _Label19;

	[AccessedThroughProperty("grdSTRAdjustment")]
	private GridEX _grdSTRAdjustment;

	[AccessedThroughProperty("UiCtrlGridBar4")]
	private uiCtrlGridBar _UiCtrlGridBar4;

	[AccessedThroughProperty("TbPagAdjustmentViewer")]
	private TabPage _TbPagAdjustmentViewer;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("grdAdjustmentViewer")]
	private GridEX _grdAdjustmentViewer;

	[AccessedThroughProperty("UiCtrlGridBar3")]
	private uiCtrlGridBar _UiCtrlGridBar3;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("lblSTRStatusShow")]
	private TextBox _lblSTRStatusShow;

	[AccessedThroughProperty("dtpIssueDate")]
	private TextBox _dtpIssueDate;

	[AccessedThroughProperty("lblIssBy")]
	private TextBox _lblIssBy;

	[AccessedThroughProperty("lblDeliveryModeInput")]
	private TextBox _lblDeliveryModeInput;

	[AccessedThroughProperty("lblReceiveShop")]
	private TextBox _lblReceiveShop;

	[AccessedThroughProperty("lblSTRNumber")]
	private TextBox _lblSTRNumber;

	[AccessedThroughProperty("lblDipatchShop")]
	private TextBox _lblDipatchShop;

	[AccessedThroughProperty("lblMasterSTRNo")]
	private TextBox _lblMasterSTRNo;

	[AccessedThroughProperty("btnUpdateDates")]
	private Button _btnUpdateDates;

	[AccessedThroughProperty("btnComments")]
	private Button _btnComments;

	[AccessedThroughProperty("grprptCriteria")]
	private GroupBox _grprptCriteria;

	[AccessedThroughProperty("ToolStrip1")]
	private ToolStrip _ToolStrip1;

	[AccessedThroughProperty("btnReports")]
	private ToolStripSplitButton _btnReports;

	[AccessedThroughProperty("btnSTRPrintSKU")]
	private ToolStripMenuItem _btnSTRPrintSKU;

	[AccessedThroughProperty("btnPrintSTR")]
	private ToolStripMenuItem _btnPrintSTR;

	[AccessedThroughProperty("btnSTRPrintSS")]
	private ToolStripMenuItem _btnSTRPrintSS;

	[AccessedThroughProperty("btnSTRPrintPrice")]
	private ToolStripMenuItem _btnSTRPrintPrice;

	[AccessedThroughProperty("btnSTRDiscount")]
	private ToolStripMenuItem _btnSTRDiscount;

	[AccessedThroughProperty("btnSTRPharma")]
	private ToolStripMenuItem _btnSTRPharma;

	[AccessedThroughProperty("chk_3inch")]
	private CheckBox _chk_3inch;

	[AccessedThroughProperty("frmReportRetailCostFrame")]
	private GroupBox _frmReportRetailCostFrame;

	[AccessedThroughProperty("optRetailShow")]
	private RadioButton _optRetailShow;

	[AccessedThroughProperty("optCostShow")]
	private RadioButton _optCostShow;

	[AccessedThroughProperty("optBoth")]
	private RadioButton _optBoth;

	[AccessedThroughProperty("optProductName")]
	private RadioButton _optProductName;

	[AccessedThroughProperty("optProductCode")]
	private RadioButton _optProductCode;

	[AccessedThroughProperty("txtComments")]
	private TextBox _txtComments;

	[AccessedThroughProperty("lblComments")]
	private Label _lblComments;

	[AccessedThroughProperty("lblIssueDate")]
	private Label _lblIssueDate;

	[AccessedThroughProperty("lblIssuedBy")]
	private Label _lblIssuedBy;

	[AccessedThroughProperty("lblDeliveryMode")]
	private Label _lblDeliveryMode;

	[AccessedThroughProperty("lblSTRStatus")]
	private Label _lblSTRStatus;

	[AccessedThroughProperty("lblSTRNo")]
	private Label _lblSTRNo;

	[AccessedThroughProperty("lblDispatchShop")]
	private Label _lblDispatchShop;

	[AccessedThroughProperty("lblSTRMasterNunber")]
	private Label _lblSTRMasterNunber;

	[AccessedThroughProperty("lblReceive")]
	private Label _lblReceive;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("btnFirst")]
	private Button _btnFirst;

	[AccessedThroughProperty("btnCancel")]
	private Button _btnCancel;

	[AccessedThroughProperty("btnPrevious")]
	private Button _btnPrevious;

	[AccessedThroughProperty("btnDelete")]
	private Button _btnDelete;

	[AccessedThroughProperty("btnNext")]
	private Button _btnNext;

	[AccessedThroughProperty("btnUpdate")]
	private Button _btnUpdate;

	[AccessedThroughProperty("btnLast")]
	private Button _btnLast;

	[AccessedThroughProperty("btnSave")]
	private Button _btnSave;

	[AccessedThroughProperty("btnNew")]
	private Button _btnNew;

	[AccessedThroughProperty("chkShowPack")]
	private CheckBox _chkShowPack;

	[AccessedThroughProperty("btnSTRPrintSKULandscape")]
	private ToolStripMenuItem _btnSTRPrintSKULandscape;

	[AccessedThroughProperty("BtnStrPharmaManufacturer")]
	private ToolStripMenuItem _BtnStrPharmaManufacturer;

	[AccessedThroughProperty("btnStrPharmaBatchWise")]
	private ToolStripMenuItem _btnStrPharmaBatchWise;

	[AccessedThroughProperty("btnSTRPharmaDistBatch")]
	private ToolStripMenuItem _btnSTRPharmaDistBatch;

	[AccessedThroughProperty("btnSTRSignedOrderReport")]
	private ToolStripMenuItem _btnSTRSignedOrderReport;

	[AccessedThroughProperty("cmdShowLogisticDetail")]
	private Button _cmdShowLogisticDetail;

	[AccessedThroughProperty("ddlLogisticPartner")]
	private ComboBox _ddlLogisticPartner;

	[AccessedThroughProperty("lblLogistic")]
	private Label _lblLogistic;

	[AccessedThroughProperty("grpCartoonsDetail")]
	private GroupBox _grpCartoonsDetail;

	[AccessedThroughProperty("btnCartoonCancel")]
	private Button _btnCartoonCancel;

	[AccessedThroughProperty("btnCloseDialog")]
	private Button _btnCloseDialog;

	[AccessedThroughProperty("txtCartoonsQuantity")]
	private TextBox _txtCartoonsQuantity;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("txtCartoonsCount")]
	private TextBox _txtCartoonsCount;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("grdCartoons")]
	private GridEX _grdCartoons;

	[AccessedThroughProperty("grpLogisticDetail")]
	private GroupBox _grpLogisticDetail;

	[AccessedThroughProperty("txtWeight")]
	private TextBox _txtWeight;

	[AccessedThroughProperty("Label11")]
	private Label _Label11;

	[AccessedThroughProperty("txtBoxes")]
	private TextBox _txtBoxes;

	[AccessedThroughProperty("txtVehicleNo")]
	private TextBox _txtVehicleNo;

	[AccessedThroughProperty("txtDriverName")]
	private TextBox _txtDriverName;

	[AccessedThroughProperty("Label10")]
	private Label _Label10;

	[AccessedThroughProperty("Label9")]
	private Label _Label9;

	[AccessedThroughProperty("txtConsignmentNo")]
	private TextBox _txtConsignmentNo;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("txtGatePass")]
	private TextBox _txtGatePass;

	[AccessedThroughProperty("Label12")]
	private Label _Label12;

	[AccessedThroughProperty("btnSTRWithLocationsPrintandscape")]
	private ToolStripMenuItem _btnSTRWithLocationsPrintandscape;

	[AccessedThroughProperty("LocationMapping")]
	private Button _LocationMapping;

	[AccessedThroughProperty("ToolTip1")]
	private ToolTip _ToolTip1;

	[AccessedThroughProperty("UpdateInfo")]
	private Button _UpdateInfo;

	[AccessedThroughProperty("BtnSTRDispatchReport")]
	private ToolStripMenuItem _BtnSTRDispatchReport;

	[AccessedThroughProperty("btnSTRDisc_Rack")]
	private ToolStripMenuItem _btnSTRDisc_Rack;

	[AccessedThroughProperty("btnSTRPickList")]
	private ToolStripMenuItem _btnSTRPickList;

	[AccessedThroughProperty("Label13")]
	private Label _Label13;

	[AccessedThroughProperty("txtTop")]
	private NumericUpDown _txtTop;

	private NameValueCollection mobjControlList;

	private STRProcess mobjModel;

	private int intDiscountType;

	private bool is3InchReport;

	private int intPKID;

	private bool blnDiscountLoad;

	private bool blnNewSelection;

	private string SelectedShopsID;

	private string SelectedProductItemID;

	private string ListOfSelectedProductDisc;

	private string ListOfSelectedProductDiscType;

	private bool blnIsHOAccount;

	private bool blnIsFormLoading;

	private bool blnIsDispatchFrame;

	private bool blnIsReceiptFrame;

	private bool blnIsComboLoading;

	private string WhichProduct;

	private string PvtMODE;

	private bool blnIsDispatchOrder;

	private bool blnProductCodeOnly;

	private bool BlnFirstTime;

	private bool blnAllowNewItemInDispatch;

	private bool BlnIsUpdateAdjustment;

	private bool BlnStrStatus;

	private DataTable ObjNewSTRGridControl;

	private DataView ObjDataView;

	private Color strColorDispatchColumns;

	private Color strColorReceiviedColumns;

	private Color strSTRColumns;

	private DataTable ObjDataTableCartoons;

	private DataTable ObjDataTableCartoonsFinal;

	private object ObjProductInfo;

	private bool blnFound;

	private DataTable ObjReportDataTable;

	private DataTable ObjReportDataTable2;

	private string strbtnControl;

	private bool blnIsFormLoadMode;

	private double dblSessionQty;

	private string dblSessionName;

	private bool blnSession;

	private int rptSizeCount;

	private bool blnDisallowDispatchQty;

	private SMSConfigurationDAL objdall;

	private string strMSQForInProcess;

	private bool IsDispatch;

	private bool isInprocess;

	private bool IsSetShopClicked;

	private bool isTalkTimeSTR;

	private bool blnDisallowReceivingQty;

	private int TotalCarton;

	internal virtual Panel Panel2
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel2 = value;
		}
	}

	internal virtual TabControl TabSTRProcess
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabSTRProcess;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			TabControlCancelEventHandler value2 = TabSTRProcess_Selecting;
			if (_TabSTRProcess != null)
			{
				_TabSTRProcess.Selecting -= value2;
			}
			_TabSTRProcess = value;
			if (_TabSTRProcess != null)
			{
				_TabSTRProcess.Selecting += value2;
			}
		}
	}

	internal virtual TabPage TabPgSTRViewer
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgSTRViewer;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgSTRViewer = value;
		}
	}

	internal virtual GroupBox grdResult
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdResult;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grdResult = value;
		}
	}

	internal virtual Label Label2
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label2 = value;
		}
	}

	internal virtual GroupBox grpDates
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpDates;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpDates = value;
		}
	}

	internal virtual Button Button2
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Button2_Click;
			if (_Button2 != null)
			{
				_Button2.Click -= value2;
			}
			_Button2 = value;
			if (_Button2 != null)
			{
				_Button2.Click += value2;
			}
		}
	}

	internal virtual DateTimePicker uiReceiveDateToUpdate
	{
		[DebuggerNonUserCode]
		get
		{
			return _uiReceiveDateToUpdate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_uiReceiveDateToUpdate = value;
		}
	}

	internal virtual DateTimePicker uiDispatchDateToUpdate
	{
		[DebuggerNonUserCode]
		get
		{
			return _uiDispatchDateToUpdate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_uiDispatchDateToUpdate = value;
		}
	}

	internal virtual Button uibtnDatesUpdates
	{
		[DebuggerNonUserCode]
		get
		{
			return _uibtnDatesUpdates;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = uibtnDatesUpdates_Click;
			if (_uibtnDatesUpdates != null)
			{
				_uibtnDatesUpdates.Click -= value2;
			}
			_uibtnDatesUpdates = value;
			if (_uibtnDatesUpdates != null)
			{
				_uibtnDatesUpdates.Click += value2;
			}
		}
	}

	internal virtual Label Label7
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label7 = value;
		}
	}

	internal virtual Label Label8
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label8 = value;
		}
	}

	internal virtual ListView lstSTRChain
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstSTRChain;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lstSTRChain = value;
		}
	}

	internal virtual GroupBox grpShowValues
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpShowValues;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpShowValues = value;
		}
	}

	internal virtual RadioButton optBothRC
	{
		[DebuggerNonUserCode]
		get
		{
			return _optBothRC;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = optBothRC_CheckedChanged;
			if (_optBothRC != null)
			{
				_optBothRC.CheckedChanged -= value2;
			}
			_optBothRC = value;
			if (_optBothRC != null)
			{
				_optBothRC.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton optRetail
	{
		[DebuggerNonUserCode]
		get
		{
			return _optRetail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = optRetail_CheckedChanged;
			if (_optRetail != null)
			{
				_optRetail.CheckedChanged -= value2;
			}
			_optRetail = value;
			if (_optRetail != null)
			{
				_optRetail.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton optCost
	{
		[DebuggerNonUserCode]
		get
		{
			return _optCost;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = optCost_CheckedChanged;
			if (_optCost != null)
			{
				_optCost.CheckedChanged -= value2;
			}
			_optCost = value;
			if (_optCost != null)
			{
				_optCost.CheckedChanged += value2;
			}
		}
	}

	internal virtual GridEX grdAllRecords
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdAllRecords;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			MouseEventHandler value2 = grdAllRecords_MouseClick;
			EventHandler value3 = grdAllRecords_SelectionChanged1;
			EventHandler value4 = grdAllRecords_DoubleClick;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.MouseClick -= value2;
				_grdAllRecords.SelectionChanged -= value3;
				_grdAllRecords.DoubleClick -= value4;
			}
			_grdAllRecords = value;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.MouseClick += value2;
				_grdAllRecords.SelectionChanged += value3;
				_grdAllRecords.DoubleClick += value4;
			}
		}
	}

	internal virtual uiCtrlGridBar UiCtrlGridBar1
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlGridBar1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UiCtrlGridBar1 = value;
		}
	}

	internal virtual GroupBox GroupBox1
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox1 = value;
		}
	}

	internal virtual Button btnCancelSTR
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnCancelSTR;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnCancelSTR_Click;
			if (_btnCancelSTR != null)
			{
				_btnCancelSTR.Click -= value2;
			}
			_btnCancelSTR = value;
			if (_btnCancelSTR != null)
			{
				_btnCancelSTR.Click += value2;
			}
		}
	}

	internal virtual Button btnShowAdjsutment
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnShowAdjsutment;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnShowAdjsutment_Click;
			if (_btnShowAdjsutment != null)
			{
				_btnShowAdjsutment.Click -= value2;
			}
			_btnShowAdjsutment = value;
			if (_btnShowAdjsutment != null)
			{
				_btnShowAdjsutment.Click += value2;
			}
		}
	}

	internal virtual GroupBox grpFilterGrid
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpFilterGrid;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = grpFilterGrid_Enter;
			if (_grpFilterGrid != null)
			{
				_grpFilterGrid.Enter -= value2;
			}
			_grpFilterGrid = value;
			if (_grpFilterGrid != null)
			{
				_grpFilterGrid.Enter += value2;
			}
		}
	}

	internal virtual GroupBox grpFilterDateRange
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpFilterDateRange;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpFilterDateRange = value;
		}
	}

	internal virtual CheckBox chkIsDateRangeForFilter
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkIsDateRangeForFilter;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkIsDateRangeForFilter_CheckedChanged;
			if (_chkIsDateRangeForFilter != null)
			{
				_chkIsDateRangeForFilter.CheckedChanged -= value2;
			}
			_chkIsDateRangeForFilter = value;
			if (_chkIsDateRangeForFilter != null)
			{
				_chkIsDateRangeForFilter.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton optReceive
	{
		[DebuggerNonUserCode]
		get
		{
			return _optReceive;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = optReceive_CheckedChanged;
			if (_optReceive != null)
			{
				_optReceive.CheckedChanged -= value2;
			}
			_optReceive = value;
			if (_optReceive != null)
			{
				_optReceive.CheckedChanged += value2;
			}
		}
	}

	internal virtual DateTimePicker dtpEndDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpEndDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = dtpEndDate_ValueChanged;
			if (_dtpEndDate != null)
			{
				_dtpEndDate.ValueChanged -= value2;
			}
			_dtpEndDate = value;
			if (_dtpEndDate != null)
			{
				_dtpEndDate.ValueChanged += value2;
			}
		}
	}

	internal virtual RadioButton optIssue
	{
		[DebuggerNonUserCode]
		get
		{
			return _optIssue;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = optIssue_CheckedChanged;
			if (_optIssue != null)
			{
				_optIssue.CheckedChanged -= value2;
			}
			_optIssue = value;
			if (_optIssue != null)
			{
				_optIssue.CheckedChanged += value2;
			}
		}
	}

	internal virtual Label lblDateSeperation
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblDateSeperation;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblDateSeperation = value;
		}
	}

	internal virtual DateTimePicker dtpStartDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpStartDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = dtpStartDate_ValueChanged;
			if (_dtpStartDate != null)
			{
				_dtpStartDate.ValueChanged -= value2;
			}
			_dtpStartDate = value;
			if (_dtpStartDate != null)
			{
				_dtpStartDate.ValueChanged += value2;
			}
		}
	}

	internal virtual RadioButton optDispatch
	{
		[DebuggerNonUserCode]
		get
		{
			return _optDispatch;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = optDispatch_CheckedChanged;
			if (_optDispatch != null)
			{
				_optDispatch.CheckedChanged -= value2;
			}
			_optDispatch = value;
			if (_optDispatch != null)
			{
				_optDispatch.CheckedChanged += value2;
			}
		}
	}

	internal virtual ComboBox ddlDispatchShopFilter
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlDispatchShopFilter;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = ddlDispatchShopFilter_SelectedIndexChanged;
			if (_ddlDispatchShopFilter != null)
			{
				_ddlDispatchShopFilter.SelectedIndexChanged -= value2;
			}
			_ddlDispatchShopFilter = value;
			if (_ddlDispatchShopFilter != null)
			{
				_ddlDispatchShopFilter.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual Label lblDispatchShopFilter
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblDispatchShopFilter;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblDispatchShopFilter = value;
		}
	}

	internal virtual ComboBox ddlReceiveShopFilter
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlReceiveShopFilter;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = ddlReceiveShopFilter_SelectedIndexChanged;
			if (_ddlReceiveShopFilter != null)
			{
				_ddlReceiveShopFilter.SelectedIndexChanged -= value2;
			}
			_ddlReceiveShopFilter = value;
			if (_ddlReceiveShopFilter != null)
			{
				_ddlReceiveShopFilter.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual Label lblReceiveShopFilter
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblReceiveShopFilter;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblReceiveShopFilter = value;
		}
	}

	internal virtual GroupBox grpMasterNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpMasterNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpMasterNo = value;
		}
	}

	internal virtual Label lblSTRNoDash
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblSTRNoDash;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblSTRNoDash = value;
		}
	}

	internal virtual TextBox txtMasterSTRNoTo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtMasterSTRNoTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtMasterSTRNoTo_LostFocus;
			KeyPressEventHandler value3 = txtMasterSTRNoTo_KeyPress;
			if (_txtMasterSTRNoTo != null)
			{
				_txtMasterSTRNoTo.LostFocus -= value2;
				_txtMasterSTRNoTo.KeyPress -= value3;
			}
			_txtMasterSTRNoTo = value;
			if (_txtMasterSTRNoTo != null)
			{
				_txtMasterSTRNoTo.LostFocus += value2;
				_txtMasterSTRNoTo.KeyPress += value3;
			}
		}
	}

	internal virtual CheckBox chkISSTRNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkISSTRNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkISSTRNo_CheckedChanged;
			if (_chkISSTRNo != null)
			{
				_chkISSTRNo.CheckedChanged -= value2;
			}
			_chkISSTRNo = value;
			if (_chkISSTRNo != null)
			{
				_chkISSTRNo.CheckedChanged += value2;
			}
		}
	}

	internal virtual TextBox txtMasterSTRNoFrom
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtMasterSTRNoFrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyPressEventHandler value2 = txtMasterSTRNoFrom_KeyPress;
			if (_txtMasterSTRNoFrom != null)
			{
				_txtMasterSTRNoFrom.KeyPress -= value2;
			}
			_txtMasterSTRNoFrom = value;
			if (_txtMasterSTRNoFrom != null)
			{
				_txtMasterSTRNoFrom.KeyPress += value2;
			}
		}
	}

	internal virtual Button btnSearch
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSearch;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSearch_Click;
			if (_btnSearch != null)
			{
				_btnSearch.Click -= value2;
			}
			_btnSearch = value;
			if (_btnSearch != null)
			{
				_btnSearch.Click += value2;
			}
		}
	}

	internal virtual ComboBox ddlSTRStatusFilter
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlSTRStatusFilter;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = ddlSTRStatusFilter_SelectedIndexChanged;
			if (_ddlSTRStatusFilter != null)
			{
				_ddlSTRStatusFilter.SelectedIndexChanged -= value2;
			}
			_ddlSTRStatusFilter = value;
			if (_ddlSTRStatusFilter != null)
			{
				_ddlSTRStatusFilter.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual Label lblSTRStatusFilter
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblSTRStatusFilter;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblSTRStatusFilter = value;
		}
	}

	internal virtual GroupBox grpActivityType
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpActivityType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpActivityType = value;
		}
	}

	internal virtual RadioButton optDispatchFilter
	{
		[DebuggerNonUserCode]
		get
		{
			return _optDispatchFilter;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = optDispatchFilter_CheckedChanged;
			if (_optDispatchFilter != null)
			{
				_optDispatchFilter.CheckedChanged -= value2;
			}
			_optDispatchFilter = value;
			if (_optDispatchFilter != null)
			{
				_optDispatchFilter.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton OptReceiveFilter
	{
		[DebuggerNonUserCode]
		get
		{
			return _OptReceiveFilter;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = OptReceiveFilter_CheckedChanged;
			if (_OptReceiveFilter != null)
			{
				_OptReceiveFilter.CheckedChanged -= value2;
			}
			_OptReceiveFilter = value;
			if (_OptReceiveFilter != null)
			{
				_OptReceiveFilter.CheckedChanged += value2;
			}
		}
	}

	internal virtual TabPage TabPgSTRReceiver
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgSTRReceiver;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgSTRReceiver = value;
		}
	}

	internal virtual GroupBox GroupBox7
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox7 = value;
		}
	}

	internal virtual Button btnInProcess
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnInProcess;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSave_Click;
			if (_btnInProcess != null)
			{
				_btnInProcess.Click -= value2;
			}
			_btnInProcess = value;
			if (_btnInProcess != null)
			{
				_btnInProcess.Click += value2;
			}
		}
	}

	internal virtual GridEX grdDispatchReceipt
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdDispatchReceipt;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			UpdatingCellEventHandler value2 = grdDispatchReceipt_UpdatingCell;
			EventHandler value3 = grdDispatchReceipt_RecordUpdated;
			RowLoadEventHandler value4 = grdDispatchReceipt_LoadingRow;
			ColumnActionEventHandler value5 = grdDispatchReceipt_CellUpdated;
			RowLoadEventHandler value6 = grdDispatchReceipt_FormattingRow;
			ColumnActionEventHandler value7 = grdDispatchReceipt_ColumnButtonClick;
			if (_grdDispatchReceipt != null)
			{
				_grdDispatchReceipt.UpdatingCell -= value2;
				_grdDispatchReceipt.RecordUpdated -= value3;
				_grdDispatchReceipt.LoadingRow -= value4;
				_grdDispatchReceipt.CellUpdated -= value5;
				_grdDispatchReceipt.FormattingRow -= value6;
				_grdDispatchReceipt.ColumnButtonClick -= value7;
			}
			_grdDispatchReceipt = value;
			if (_grdDispatchReceipt != null)
			{
				_grdDispatchReceipt.UpdatingCell += value2;
				_grdDispatchReceipt.RecordUpdated += value3;
				_grdDispatchReceipt.LoadingRow += value4;
				_grdDispatchReceipt.CellUpdated += value5;
				_grdDispatchReceipt.FormattingRow += value6;
				_grdDispatchReceipt.ColumnButtonClick += value7;
			}
		}
	}

	internal virtual uiCtrlGridBar UiCtrlGridBar2
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlGridBar2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UiCtrlGridBar2 = value;
		}
	}

	internal virtual GroupBox GroupBox8
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox8 = value;
		}
	}

	internal virtual GroupBox GroupBox11
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox11;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox11 = value;
		}
	}

	internal virtual uiCtrlSessions SessionControl
	{
		[DebuggerNonUserCode]
		get
		{
			return _SessionControl;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiCtrlSessions.UpdateData obj = SessionControl_GetUpdatedData;
			if (_SessionControl != null)
			{
				_SessionControl.GetUpdatedData -= obj;
			}
			_SessionControl = value;
			if (_SessionControl != null)
			{
				_SessionControl.GetUpdatedData += obj;
			}
		}
	}

	internal virtual GroupBox grpReceive
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpReceive;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpReceive = value;
		}
	}

	internal virtual DateTimePicker dtpReceiveDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpReceiveDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpReceiveDate = value;
		}
	}

	internal virtual DateTimePicker dtpReceiveDate1
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpReceiveDate1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpReceiveDate1 = value;
		}
	}

	internal virtual TextBox lblRecStatusShow
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblRecStatusShow;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblRecStatusShow = value;
		}
	}

	internal virtual TextBox lblReceivedBy
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblReceivedBy;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblReceivedBy = value;
		}
	}

	internal virtual Label lblRecStatus
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblRecStatus;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblRecStatus = value;
		}
	}

	internal virtual Button btnReceivedCopy
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnReceivedCopy;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnReceivedCopy_Click;
			if (_btnReceivedCopy != null)
			{
				_btnReceivedCopy.Click -= value2;
			}
			_btnReceivedCopy = value;
			if (_btnReceivedCopy != null)
			{
				_btnReceivedCopy.Click += value2;
			}
		}
	}

	internal virtual Label lblScanProduct
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblScanProduct;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblScanProduct = value;
		}
	}

	internal virtual uiCtrlProductCode txtReceiveProducts
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtReceiveProducts;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiCtrlProductCode.Product obj = txtReceiveProducts_GetProduct;
			EventHandler value2 = txtReceiveProducts_Load;
			if (_txtReceiveProducts != null)
			{
				_txtReceiveProducts.GetProduct -= obj;
				_txtReceiveProducts.Load -= value2;
			}
			_txtReceiveProducts = value;
			if (_txtReceiveProducts != null)
			{
				_txtReceiveProducts.GetProduct += obj;
				_txtReceiveProducts.Load += value2;
			}
		}
	}

	internal virtual Label lblReceiveBy
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblReceiveBy;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblReceiveBy = value;
		}
	}

	internal virtual Label lbldtpReecDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _lbldtpReecDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lbldtpReecDate = value;
		}
	}

	internal virtual GroupBox grpDispatch
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpDispatch;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpDispatch = value;
		}
	}

	internal virtual DateTimePicker dtpDispatchDateShow
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpDispatchDateShow;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpDispatchDateShow = value;
		}
	}

	internal virtual DateTimePicker dtpDispatchDateShow1
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpDispatchDateShow1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpDispatchDateShow1 = value;
		}
	}

	internal virtual TextBox lblDispatchStatus
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblDispatchStatus;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblDispatchStatus = value;
		}
	}

	internal virtual TextBox lblDispatchDeliveryMode
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblDispatchDeliveryMode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblDispatchDeliveryMode = value;
		}
	}

	internal virtual TextBox lblDispatchPerson
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblDispatchPerson;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblDispatchPerson = value;
		}
	}

	internal virtual Label lblCarton
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblCarton;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblCarton = value;
		}
	}

	internal virtual Label lblStatus
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblStatus;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblStatus = value;
		}
	}

	internal virtual Label lblRefNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblRefNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblRefNo = value;
		}
	}

	internal virtual TextBox txtDispatchRefNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtDispatchRefNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtDispatchRefNo = value;
		}
	}

	internal virtual Label lblScanProducts
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblScanProducts;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblScanProducts = value;
		}
	}

	internal virtual uiCtrlProductCode txtDispatchedProducts
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtDispatchedProducts;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiCtrlProductCode.Product obj = txtDispatchedProducts_GetProduct;
			EventHandler value2 = txtDispatchedProducts_Load;
			if (_txtDispatchedProducts != null)
			{
				_txtDispatchedProducts.GetProduct -= obj;
				_txtDispatchedProducts.Load -= value2;
			}
			_txtDispatchedProducts = value;
			if (_txtDispatchedProducts != null)
			{
				_txtDispatchedProducts.GetProduct += obj;
				_txtDispatchedProducts.Load += value2;
			}
		}
	}

	internal virtual Button btnDispatchCopy
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnDispatchCopy;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnDispatchCopy_Click;
			if (_btnDispatchCopy != null)
			{
				_btnDispatchCopy.Click -= value2;
			}
			_btnDispatchCopy = value;
			if (_btnDispatchCopy != null)
			{
				_btnDispatchCopy.Click += value2;
			}
		}
	}

	internal virtual Label lblDispatchBy
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblDispatchBy;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblDispatchBy = value;
		}
	}

	internal virtual Label dtpDispatchDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpDispatchDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpDispatchDate = value;
		}
	}

	internal virtual TabPage TabPgSTRAdjustment
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgSTRAdjustment;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgSTRAdjustment = value;
		}
	}

	internal virtual GroupBox GroupBox17
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox17;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox17 = value;
		}
	}

	internal virtual Button btnShiftQuantity
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnShiftQuantity;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnShiftQuantity_Click;
			if (_btnShiftQuantity != null)
			{
				_btnShiftQuantity.Click -= value2;
			}
			_btnShiftQuantity = value;
			if (_btnShiftQuantity != null)
			{
				_btnShiftQuantity.Click += value2;
			}
		}
	}

	internal virtual Button btnSetShop
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSetShop;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSetShop_Click;
			if (_btnSetShop != null)
			{
				_btnSetShop.Click -= value2;
			}
			_btnSetShop = value;
			if (_btnSetShop != null)
			{
				_btnSetShop.Click += value2;
			}
		}
	}

	internal virtual Label Label1
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label1 = value;
		}
	}

	internal virtual uiCtrlGridBar UiCtrlGridBar5
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlGridBar5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UiCtrlGridBar5 = value;
		}
	}

	internal virtual GridEX grdNewSTR
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdNewSTR;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grdNewSTR = value;
		}
	}

	internal virtual ListBox lstReceivingShops
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstReceivingShops;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lstReceivingShops = value;
		}
	}

	internal virtual Label Label19
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label19;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label19 = value;
		}
	}

	internal virtual GridEX grdSTRAdjustment
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdSTRAdjustment;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			UpdatingCellEventHandler value2 = grdSTRAdjustment_UpdatingCell;
			EventHandler value3 = grdSTRAdjustment_SelectionChanged;
			if (_grdSTRAdjustment != null)
			{
				_grdSTRAdjustment.UpdatingCell -= value2;
				_grdSTRAdjustment.SelectionChanged -= value3;
			}
			_grdSTRAdjustment = value;
			if (_grdSTRAdjustment != null)
			{
				_grdSTRAdjustment.UpdatingCell += value2;
				_grdSTRAdjustment.SelectionChanged += value3;
			}
		}
	}

	internal virtual uiCtrlGridBar UiCtrlGridBar4
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlGridBar4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UiCtrlGridBar4 = value;
		}
	}

	internal virtual TabPage TbPagAdjustmentViewer
	{
		[DebuggerNonUserCode]
		get
		{
			return _TbPagAdjustmentViewer;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TbPagAdjustmentViewer = value;
		}
	}

	internal virtual GroupBox GroupBox3
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox3 = value;
		}
	}

	internal virtual GridEX grdAdjustmentViewer
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdAdjustmentViewer;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grdAdjustmentViewer = value;
		}
	}

	internal virtual uiCtrlGridBar UiCtrlGridBar3
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlGridBar3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UiCtrlGridBar3 = value;
		}
	}

	internal virtual GroupBox GroupBox2
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox2 = value;
		}
	}

	internal virtual TextBox lblSTRStatusShow
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblSTRStatusShow;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblSTRStatusShow = value;
		}
	}

	internal virtual TextBox dtpIssueDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpIssueDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpIssueDate = value;
		}
	}

	internal virtual TextBox lblIssBy
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblIssBy;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblIssBy = value;
		}
	}

	internal virtual TextBox lblDeliveryModeInput
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblDeliveryModeInput;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblDeliveryModeInput = value;
		}
	}

	internal virtual TextBox lblReceiveShop
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblReceiveShop;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblReceiveShop = value;
		}
	}

	internal virtual TextBox lblSTRNumber
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblSTRNumber;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblSTRNumber = value;
		}
	}

	internal virtual TextBox lblDipatchShop
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblDipatchShop;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblDipatchShop = value;
		}
	}

	internal virtual TextBox lblMasterSTRNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblMasterSTRNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblMasterSTRNo = value;
		}
	}

	internal virtual Button btnUpdateDates
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnUpdateDates;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnUpdateDates_Click;
			if (_btnUpdateDates != null)
			{
				_btnUpdateDates.Click -= value2;
			}
			_btnUpdateDates = value;
			if (_btnUpdateDates != null)
			{
				_btnUpdateDates.Click += value2;
			}
		}
	}

	internal virtual Button btnComments
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnComments;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnComments_Click;
			if (_btnComments != null)
			{
				_btnComments.Click -= value2;
			}
			_btnComments = value;
			if (_btnComments != null)
			{
				_btnComments.Click += value2;
			}
		}
	}

	internal virtual GroupBox grprptCriteria
	{
		[DebuggerNonUserCode]
		get
		{
			return _grprptCriteria;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grprptCriteria = value;
		}
	}

	internal virtual ToolStrip ToolStrip1
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolStrip1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ToolStrip1 = value;
		}
	}

	internal virtual ToolStripSplitButton btnReports
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnReports;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnReports_Click;
			if (_btnReports != null)
			{
				_btnReports.ButtonClick -= value2;
			}
			_btnReports = value;
			if (_btnReports != null)
			{
				_btnReports.ButtonClick += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem btnSTRPrintSKU
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSTRPrintSKU;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSTRPrintSKU_Click1;
			if (_btnSTRPrintSKU != null)
			{
				_btnSTRPrintSKU.Click -= value2;
			}
			_btnSTRPrintSKU = value;
			if (_btnSTRPrintSKU != null)
			{
				_btnSTRPrintSKU.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem btnPrintSTR
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnPrintSTR;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSTRPrintSKU_Click1;
			if (_btnPrintSTR != null)
			{
				_btnPrintSTR.Click -= value2;
			}
			_btnPrintSTR = value;
			if (_btnPrintSTR != null)
			{
				_btnPrintSTR.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem btnSTRPrintSS
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSTRPrintSS;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSTRPrintSKU_Click1;
			if (_btnSTRPrintSS != null)
			{
				_btnSTRPrintSS.Click -= value2;
			}
			_btnSTRPrintSS = value;
			if (_btnSTRPrintSS != null)
			{
				_btnSTRPrintSS.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem btnSTRPrintPrice
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSTRPrintPrice;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSTRPrintSKU_Click1;
			if (_btnSTRPrintPrice != null)
			{
				_btnSTRPrintPrice.Click -= value2;
			}
			_btnSTRPrintPrice = value;
			if (_btnSTRPrintPrice != null)
			{
				_btnSTRPrintPrice.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem btnSTRDiscount
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSTRDiscount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSTRPrintSKU_Click1;
			if (_btnSTRDiscount != null)
			{
				_btnSTRDiscount.Click -= value2;
			}
			_btnSTRDiscount = value;
			if (_btnSTRDiscount != null)
			{
				_btnSTRDiscount.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem btnSTRPharma
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSTRPharma;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSTRPrintSKU_Click1;
			if (_btnSTRPharma != null)
			{
				_btnSTRPharma.Click -= value2;
			}
			_btnSTRPharma = value;
			if (_btnSTRPharma != null)
			{
				_btnSTRPharma.Click += value2;
			}
		}
	}

	internal virtual CheckBox chk_3inch
	{
		[DebuggerNonUserCode]
		get
		{
			return _chk_3inch;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chk_3inch = value;
		}
	}

	internal virtual GroupBox frmReportRetailCostFrame
	{
		[DebuggerNonUserCode]
		get
		{
			return _frmReportRetailCostFrame;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_frmReportRetailCostFrame = value;
		}
	}

	internal virtual RadioButton optRetailShow
	{
		[DebuggerNonUserCode]
		get
		{
			return _optRetailShow;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optRetailShow = value;
		}
	}

	internal virtual RadioButton optCostShow
	{
		[DebuggerNonUserCode]
		get
		{
			return _optCostShow;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optCostShow = value;
		}
	}

	internal virtual RadioButton optBoth
	{
		[DebuggerNonUserCode]
		get
		{
			return _optBoth;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optBoth = value;
		}
	}

	internal virtual RadioButton optProductName
	{
		[DebuggerNonUserCode]
		get
		{
			return _optProductName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optProductName = value;
		}
	}

	internal virtual RadioButton optProductCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _optProductCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optProductCode = value;
		}
	}

	internal virtual TextBox txtComments
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtComments;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtComments = value;
		}
	}

	internal virtual Label lblComments
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblComments;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblComments = value;
		}
	}

	internal virtual Label lblIssueDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblIssueDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblIssueDate = value;
		}
	}

	internal virtual Label lblIssuedBy
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblIssuedBy;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblIssuedBy = value;
		}
	}

	internal virtual Label lblDeliveryMode
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblDeliveryMode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblDeliveryMode = value;
		}
	}

	internal virtual Label lblSTRStatus
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblSTRStatus;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblSTRStatus = value;
		}
	}

	internal virtual Label lblSTRNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblSTRNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblSTRNo = value;
		}
	}

	internal virtual Label lblDispatchShop
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblDispatchShop;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblDispatchShop = value;
		}
	}

	internal virtual Label lblSTRMasterNunber
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblSTRMasterNunber;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblSTRMasterNunber = value;
		}
	}

	internal virtual Label lblReceive
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblReceive;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblReceive = value;
		}
	}

	internal virtual Panel Panel1
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel1 = value;
		}
	}

	internal virtual Button btnExit
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnExit;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSave_Click;
			if (_btnExit != null)
			{
				_btnExit.Click -= value2;
			}
			_btnExit = value;
			if (_btnExit != null)
			{
				_btnExit.Click += value2;
			}
		}
	}

	internal virtual Button btnFirst
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnFirst;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnFirst_Click;
			if (_btnFirst != null)
			{
				_btnFirst.Click -= value2;
			}
			_btnFirst = value;
			if (_btnFirst != null)
			{
				_btnFirst.Click += value2;
			}
		}
	}

	internal virtual Button btnCancel
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnCancel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSave_Click;
			if (_btnCancel != null)
			{
				_btnCancel.Click -= value2;
			}
			_btnCancel = value;
			if (_btnCancel != null)
			{
				_btnCancel.Click += value2;
			}
		}
	}

	internal virtual Button btnPrevious
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnPrevious;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnFirst_Click;
			if (_btnPrevious != null)
			{
				_btnPrevious.Click -= value2;
			}
			_btnPrevious = value;
			if (_btnPrevious != null)
			{
				_btnPrevious.Click += value2;
			}
		}
	}

	internal virtual Button btnDelete
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnDelete;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSave_Click;
			if (_btnDelete != null)
			{
				_btnDelete.Click -= value2;
			}
			_btnDelete = value;
			if (_btnDelete != null)
			{
				_btnDelete.Click += value2;
			}
		}
	}

	internal virtual Button btnNext
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnNext;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnFirst_Click;
			if (_btnNext != null)
			{
				_btnNext.Click -= value2;
			}
			_btnNext = value;
			if (_btnNext != null)
			{
				_btnNext.Click += value2;
			}
		}
	}

	internal virtual Button btnUpdate
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnUpdate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSave_Click;
			if (_btnUpdate != null)
			{
				_btnUpdate.Click -= value2;
			}
			_btnUpdate = value;
			if (_btnUpdate != null)
			{
				_btnUpdate.Click += value2;
			}
		}
	}

	internal virtual Button btnLast
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnLast;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnFirst_Click;
			if (_btnLast != null)
			{
				_btnLast.Click -= value2;
			}
			_btnLast = value;
			if (_btnLast != null)
			{
				_btnLast.Click += value2;
			}
		}
	}

	internal virtual Button btnSave
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSave;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSave_Click;
			if (_btnSave != null)
			{
				_btnSave.Click -= value2;
			}
			_btnSave = value;
			if (_btnSave != null)
			{
				_btnSave.Click += value2;
			}
		}
	}

	internal virtual Button btnNew
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnNew;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSave_Click;
			if (_btnNew != null)
			{
				_btnNew.Click -= value2;
			}
			_btnNew = value;
			if (_btnNew != null)
			{
				_btnNew.Click += value2;
			}
		}
	}

	internal virtual CheckBox chkShowPack
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkShowPack;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkShowPack_CheckedChanged;
			if (_chkShowPack != null)
			{
				_chkShowPack.CheckedChanged -= value2;
			}
			_chkShowPack = value;
			if (_chkShowPack != null)
			{
				_chkShowPack.CheckedChanged += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem btnSTRPrintSKULandscape
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSTRPrintSKULandscape;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSTRPrintSKU_Click1;
			if (_btnSTRPrintSKULandscape != null)
			{
				_btnSTRPrintSKULandscape.Click -= value2;
			}
			_btnSTRPrintSKULandscape = value;
			if (_btnSTRPrintSKULandscape != null)
			{
				_btnSTRPrintSKULandscape.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem BtnStrPharmaManufacturer
	{
		[DebuggerNonUserCode]
		get
		{
			return _BtnStrPharmaManufacturer;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSTRPrintSKU_Click1;
			if (_BtnStrPharmaManufacturer != null)
			{
				_BtnStrPharmaManufacturer.Click -= value2;
			}
			_BtnStrPharmaManufacturer = value;
			if (_BtnStrPharmaManufacturer != null)
			{
				_BtnStrPharmaManufacturer.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem btnStrPharmaBatchWise
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnStrPharmaBatchWise;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSTRPrintSKU_Click1;
			if (_btnStrPharmaBatchWise != null)
			{
				_btnStrPharmaBatchWise.Click -= value2;
			}
			_btnStrPharmaBatchWise = value;
			if (_btnStrPharmaBatchWise != null)
			{
				_btnStrPharmaBatchWise.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem btnSTRPharmaDistBatch
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSTRPharmaDistBatch;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSTRPrintSKU_Click1;
			if (_btnSTRPharmaDistBatch != null)
			{
				_btnSTRPharmaDistBatch.Click -= value2;
			}
			_btnSTRPharmaDistBatch = value;
			if (_btnSTRPharmaDistBatch != null)
			{
				_btnSTRPharmaDistBatch.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem btnSTRSignedOrderReport
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSTRSignedOrderReport;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSTRPrintSKU_Click1;
			if (_btnSTRSignedOrderReport != null)
			{
				_btnSTRSignedOrderReport.Click -= value2;
			}
			_btnSTRSignedOrderReport = value;
			if (_btnSTRSignedOrderReport != null)
			{
				_btnSTRSignedOrderReport.Click += value2;
			}
		}
	}

	internal virtual Button cmdShowLogisticDetail
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmdShowLogisticDetail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cmdShowLogisticDetail_Click;
			if (_cmdShowLogisticDetail != null)
			{
				_cmdShowLogisticDetail.Click -= value2;
			}
			_cmdShowLogisticDetail = value;
			if (_cmdShowLogisticDetail != null)
			{
				_cmdShowLogisticDetail.Click += value2;
			}
		}
	}

	internal virtual ComboBox ddlLogisticPartner
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlLogisticPartner;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = ddlLogisticPartner_SelectedIndexChanged;
			if (_ddlLogisticPartner != null)
			{
				_ddlLogisticPartner.SelectedIndexChanged -= value2;
			}
			_ddlLogisticPartner = value;
			if (_ddlLogisticPartner != null)
			{
				_ddlLogisticPartner.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual Label lblLogistic
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblLogistic;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblLogistic = value;
		}
	}

	internal virtual GroupBox grpCartoonsDetail
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpCartoonsDetail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpCartoonsDetail = value;
		}
	}

	internal virtual Button btnCartoonCancel
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnCartoonCancel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnCartoonCancel_Click;
			if (_btnCartoonCancel != null)
			{
				_btnCartoonCancel.Click -= value2;
			}
			_btnCartoonCancel = value;
			if (_btnCartoonCancel != null)
			{
				_btnCartoonCancel.Click += value2;
			}
		}
	}

	internal virtual Button btnCloseDialog
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnCloseDialog;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnCloseDialog_Click;
			if (_btnCloseDialog != null)
			{
				_btnCloseDialog.Click -= value2;
			}
			_btnCloseDialog = value;
			if (_btnCloseDialog != null)
			{
				_btnCloseDialog.Click += value2;
			}
		}
	}

	internal virtual TextBox txtCartoonsQuantity
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCartoonsQuantity;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyPressEventHandler value2 = txtCartoonsQuantity_KeyPress;
			if (_txtCartoonsQuantity != null)
			{
				_txtCartoonsQuantity.KeyPress -= value2;
			}
			_txtCartoonsQuantity = value;
			if (_txtCartoonsQuantity != null)
			{
				_txtCartoonsQuantity.KeyPress += value2;
			}
		}
	}

	internal virtual Label Label4
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label4 = value;
		}
	}

	internal virtual TextBox txtCartoonsCount
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCartoonsCount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtCartoonsCount = value;
		}
	}

	internal virtual Label Label3
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label3 = value;
		}
	}

	internal virtual GridEX grdCartoons
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdCartoons;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			ColumnActionEventHandler value2 = grdCartoons_ColumnButtonClick;
			if (_grdCartoons != null)
			{
				_grdCartoons.ColumnButtonClick -= value2;
			}
			_grdCartoons = value;
			if (_grdCartoons != null)
			{
				_grdCartoons.ColumnButtonClick += value2;
			}
		}
	}

	internal virtual GroupBox grpLogisticDetail
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpLogisticDetail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpLogisticDetail = value;
		}
	}

	internal virtual TextBox txtWeight
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtWeight;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtWeight_TextChanged;
			KeyPressEventHandler value3 = txtWeight_KeyPress;
			if (_txtWeight != null)
			{
				_txtWeight.TextChanged -= value2;
				_txtWeight.KeyPress -= value3;
			}
			_txtWeight = value;
			if (_txtWeight != null)
			{
				_txtWeight.TextChanged += value2;
				_txtWeight.KeyPress += value3;
			}
		}
	}

	internal virtual Label Label11
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label11;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label11 = value;
		}
	}

	internal virtual TextBox txtBoxes
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtBoxes;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyPressEventHandler value2 = txtBoxes_KeyPress;
			if (_txtBoxes != null)
			{
				_txtBoxes.KeyPress -= value2;
			}
			_txtBoxes = value;
			if (_txtBoxes != null)
			{
				_txtBoxes.KeyPress += value2;
			}
		}
	}

	internal virtual TextBox txtVehicleNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtVehicleNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtVehicleNo = value;
		}
	}

	internal virtual TextBox txtDriverName
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtDriverName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtDriverName = value;
		}
	}

	internal virtual Label Label10
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label10 = value;
		}
	}

	internal virtual Label Label9
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label9 = value;
		}
	}

	internal virtual TextBox txtConsignmentNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtConsignmentNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtConsignmentNo = value;
		}
	}

	internal virtual Label Label6
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label6 = value;
		}
	}

	internal virtual Label Label5
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label5 = value;
		}
	}

	internal virtual TextBox txtGatePass
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtGatePass;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyPressEventHandler value2 = txtGatePass_KeyPress;
			if (_txtGatePass != null)
			{
				_txtGatePass.KeyPress -= value2;
			}
			_txtGatePass = value;
			if (_txtGatePass != null)
			{
				_txtGatePass.KeyPress += value2;
			}
		}
	}

	internal virtual Label Label12
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label12;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label12 = value;
		}
	}

	internal virtual ToolStripMenuItem btnSTRWithLocationsPrintandscape
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSTRWithLocationsPrintandscape;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSTRPrintSKU_Click1;
			if (_btnSTRWithLocationsPrintandscape != null)
			{
				_btnSTRWithLocationsPrintandscape.Click -= value2;
			}
			_btnSTRWithLocationsPrintandscape = value;
			if (_btnSTRWithLocationsPrintandscape != null)
			{
				_btnSTRWithLocationsPrintandscape.Click += value2;
			}
		}
	}

	internal virtual Button LocationMapping
	{
		[DebuggerNonUserCode]
		get
		{
			return _LocationMapping;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = LocationMapping_Click;
			if (_LocationMapping != null)
			{
				_LocationMapping.Click -= value2;
			}
			_LocationMapping = value;
			if (_LocationMapping != null)
			{
				_LocationMapping.Click += value2;
			}
		}
	}

	internal virtual ToolTip ToolTip1
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolTip1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ToolTip1 = value;
		}
	}

	internal virtual Button UpdateInfo
	{
		[DebuggerNonUserCode]
		get
		{
			return _UpdateInfo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = UpdateInfo_Click;
			if (_UpdateInfo != null)
			{
				_UpdateInfo.Click -= value2;
			}
			_UpdateInfo = value;
			if (_UpdateInfo != null)
			{
				_UpdateInfo.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem BtnSTRDispatchReport
	{
		[DebuggerNonUserCode]
		get
		{
			return _BtnSTRDispatchReport;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSTRPrintSKU_Click1;
			if (_BtnSTRDispatchReport != null)
			{
				_BtnSTRDispatchReport.Click -= value2;
			}
			_BtnSTRDispatchReport = value;
			if (_BtnSTRDispatchReport != null)
			{
				_BtnSTRDispatchReport.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem btnSTRDisc_Rack
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSTRDisc_Rack;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSTRPrintSKU_Click1;
			if (_btnSTRDisc_Rack != null)
			{
				_btnSTRDisc_Rack.Click -= value2;
			}
			_btnSTRDisc_Rack = value;
			if (_btnSTRDisc_Rack != null)
			{
				_btnSTRDisc_Rack.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem btnSTRPickList
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSTRPickList;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSTRPrintSKU_Click1;
			if (_btnSTRPickList != null)
			{
				_btnSTRPickList.Click -= value2;
			}
			_btnSTRPickList = value;
			if (_btnSTRPickList != null)
			{
				_btnSTRPickList.Click += value2;
			}
		}
	}

	internal virtual Label Label13
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label13;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label13 = value;
		}
	}

	internal virtual NumericUpDown txtTop
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtTop;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtTop = value;
		}
	}

	public frmSTRProcess_1()
	{
		base.FormClosing += frmSTRProcess_1_FormClosing;
		base.Load += frmSTRProcess_Load;
		base.KeyDown += frmDiscount_KeyDown;
		__ENCAddToList(this);
		ObjNewSTRGridControl = new DataTable();
		strColorDispatchColumns = Color.FromArgb(212, 208, 200);
		strColorReceiviedColumns = Color.FromArgb(215, 215, 215);
		strSTRColumns = Color.DarkGray;
		ObjDataTableCartoons = new DataTable();
		ObjDataTableCartoonsFinal = new DataTable();
		blnFound = false;
		ObjReportDataTable = new DataTable();
		ObjReportDataTable2 = new DataTable();
		strbtnControl = "";
		blnIsFormLoadMode = false;
		dblSessionQty = 0.0;
		dblSessionName = "";
		objdall = new SMSConfigurationDAL();
		strMSQForInProcess = string.Empty;
		IsDispatch = false;
		isInprocess = false;
		isTalkTimeSTR = false;
		TotalCarton = 0;
		InitializeComponent();
	}

	[DebuggerNonUserCode]
	private static void __ENCAddToList(object value)
	{
		checked
		{
			lock (__ENCList)
			{
				if (__ENCList.Count == __ENCList.Capacity)
				{
					int num = 0;
					int num2 = __ENCList.Count - 1;
					int num3 = 0;
					while (true)
					{
						int num4 = num3;
						int num5 = num2;
						if (num4 > num5)
						{
							break;
						}
						WeakReference weakReference = __ENCList[num3];
						if (weakReference.IsAlive)
						{
							if (num3 != num)
							{
								__ENCList[num] = __ENCList[num3];
							}
							num++;
						}
						num3++;
					}
					__ENCList.RemoveRange(num, __ENCList.Count - num);
					__ENCList.Capacity = __ENCList.Count;
				}
				__ENCList.Add(new WeakReference(RuntimeHelpers.GetObjectValue(value)));
			}
		}
	}

	[DebuggerNonUserCode]
	protected override void Dispose(bool disposing)
	{
		if ((disposing && components != null) ? true : false)
		{
			components.Dispose();
		}
		base.Dispose(disposing);
	}

	[System.Diagnostics.DebuggerStepThrough]
	private void InitializeComponent()
	{
		this.components = new System.ComponentModel.Container();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.frmSTRProcess_1));
		this.Panel2 = new System.Windows.Forms.Panel();
		this.TabSTRProcess = new System.Windows.Forms.TabControl();
		this.TabPgSTRViewer = new System.Windows.Forms.TabPage();
		this.grdResult = new System.Windows.Forms.GroupBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.grpDates = new System.Windows.Forms.GroupBox();
		this.Button2 = new System.Windows.Forms.Button();
		this.uiReceiveDateToUpdate = new System.Windows.Forms.DateTimePicker();
		this.uiDispatchDateToUpdate = new System.Windows.Forms.DateTimePicker();
		this.uibtnDatesUpdates = new System.Windows.Forms.Button();
		this.Label7 = new System.Windows.Forms.Label();
		this.Label8 = new System.Windows.Forms.Label();
		this.lstSTRChain = new System.Windows.Forms.ListView();
		this.grpShowValues = new System.Windows.Forms.GroupBox();
		this.optBothRC = new System.Windows.Forms.RadioButton();
		this.optRetail = new System.Windows.Forms.RadioButton();
		this.optCost = new System.Windows.Forms.RadioButton();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.btnCancelSTR = new System.Windows.Forms.Button();
		this.btnShowAdjsutment = new System.Windows.Forms.Button();
		this.grpFilterGrid = new System.Windows.Forms.GroupBox();
		this.txtTop = new System.Windows.Forms.NumericUpDown();
		this.Label13 = new System.Windows.Forms.Label();
		this.grpFilterDateRange = new System.Windows.Forms.GroupBox();
		this.chkIsDateRangeForFilter = new System.Windows.Forms.CheckBox();
		this.optReceive = new System.Windows.Forms.RadioButton();
		this.dtpEndDate = new System.Windows.Forms.DateTimePicker();
		this.optIssue = new System.Windows.Forms.RadioButton();
		this.lblDateSeperation = new System.Windows.Forms.Label();
		this.dtpStartDate = new System.Windows.Forms.DateTimePicker();
		this.optDispatch = new System.Windows.Forms.RadioButton();
		this.ddlDispatchShopFilter = new System.Windows.Forms.ComboBox();
		this.lblDispatchShopFilter = new System.Windows.Forms.Label();
		this.ddlReceiveShopFilter = new System.Windows.Forms.ComboBox();
		this.lblReceiveShopFilter = new System.Windows.Forms.Label();
		this.grpMasterNo = new System.Windows.Forms.GroupBox();
		this.lblSTRNoDash = new System.Windows.Forms.Label();
		this.txtMasterSTRNoTo = new System.Windows.Forms.TextBox();
		this.chkISSTRNo = new System.Windows.Forms.CheckBox();
		this.txtMasterSTRNoFrom = new System.Windows.Forms.TextBox();
		this.btnSearch = new System.Windows.Forms.Button();
		this.ddlSTRStatusFilter = new System.Windows.Forms.ComboBox();
		this.lblSTRStatusFilter = new System.Windows.Forms.Label();
		this.grpActivityType = new System.Windows.Forms.GroupBox();
		this.optDispatchFilter = new System.Windows.Forms.RadioButton();
		this.OptReceiveFilter = new System.Windows.Forms.RadioButton();
		this.TabPgSTRReceiver = new System.Windows.Forms.TabPage();
		this.GroupBox7 = new System.Windows.Forms.GroupBox();
		this.grpLogisticDetail = new System.Windows.Forms.GroupBox();
		this.UpdateInfo = new System.Windows.Forms.Button();
		this.txtGatePass = new System.Windows.Forms.TextBox();
		this.Label12 = new System.Windows.Forms.Label();
		this.txtWeight = new System.Windows.Forms.TextBox();
		this.Label11 = new System.Windows.Forms.Label();
		this.txtBoxes = new System.Windows.Forms.TextBox();
		this.txtVehicleNo = new System.Windows.Forms.TextBox();
		this.txtDriverName = new System.Windows.Forms.TextBox();
		this.Label10 = new System.Windows.Forms.Label();
		this.Label9 = new System.Windows.Forms.Label();
		this.txtConsignmentNo = new System.Windows.Forms.TextBox();
		this.Label6 = new System.Windows.Forms.Label();
		this.Label5 = new System.Windows.Forms.Label();
		this.grpCartoonsDetail = new System.Windows.Forms.GroupBox();
		this.btnCartoonCancel = new System.Windows.Forms.Button();
		this.btnCloseDialog = new System.Windows.Forms.Button();
		this.txtCartoonsQuantity = new System.Windows.Forms.TextBox();
		this.Label4 = new System.Windows.Forms.Label();
		this.txtCartoonsCount = new System.Windows.Forms.TextBox();
		this.Label3 = new System.Windows.Forms.Label();
		this.grdCartoons = new Janus.Windows.GridEX.GridEX();
		this.btnInProcess = new System.Windows.Forms.Button();
		this.grdDispatchReceipt = new Janus.Windows.GridEX.GridEX();
		this.GroupBox8 = new System.Windows.Forms.GroupBox();
		this.LocationMapping = new System.Windows.Forms.Button();
		this.chkShowPack = new System.Windows.Forms.CheckBox();
		this.GroupBox11 = new System.Windows.Forms.GroupBox();
		this.grpReceive = new System.Windows.Forms.GroupBox();
		this.dtpReceiveDate = new System.Windows.Forms.DateTimePicker();
		this.dtpReceiveDate1 = new System.Windows.Forms.DateTimePicker();
		this.lblRecStatusShow = new System.Windows.Forms.TextBox();
		this.lblReceivedBy = new System.Windows.Forms.TextBox();
		this.lblRecStatus = new System.Windows.Forms.Label();
		this.btnReceivedCopy = new System.Windows.Forms.Button();
		this.lblScanProduct = new System.Windows.Forms.Label();
		this.lblReceiveBy = new System.Windows.Forms.Label();
		this.lbldtpReecDate = new System.Windows.Forms.Label();
		this.grpDispatch = new System.Windows.Forms.GroupBox();
		this.dtpDispatchDateShow = new System.Windows.Forms.DateTimePicker();
		this.dtpDispatchDateShow1 = new System.Windows.Forms.DateTimePicker();
		this.lblDispatchStatus = new System.Windows.Forms.TextBox();
		this.lblDispatchDeliveryMode = new System.Windows.Forms.TextBox();
		this.lblDispatchPerson = new System.Windows.Forms.TextBox();
		this.lblCarton = new System.Windows.Forms.Label();
		this.lblStatus = new System.Windows.Forms.Label();
		this.lblRefNo = new System.Windows.Forms.Label();
		this.txtDispatchRefNo = new System.Windows.Forms.TextBox();
		this.lblScanProducts = new System.Windows.Forms.Label();
		this.btnDispatchCopy = new System.Windows.Forms.Button();
		this.lblDispatchBy = new System.Windows.Forms.Label();
		this.dtpDispatchDate = new System.Windows.Forms.Label();
		this.TabPgSTRAdjustment = new System.Windows.Forms.TabPage();
		this.GroupBox17 = new System.Windows.Forms.GroupBox();
		this.btnShiftQuantity = new System.Windows.Forms.Button();
		this.btnSetShop = new System.Windows.Forms.Button();
		this.Label1 = new System.Windows.Forms.Label();
		this.grdNewSTR = new Janus.Windows.GridEX.GridEX();
		this.lstReceivingShops = new System.Windows.Forms.ListBox();
		this.Label19 = new System.Windows.Forms.Label();
		this.grdSTRAdjustment = new Janus.Windows.GridEX.GridEX();
		this.TbPagAdjustmentViewer = new System.Windows.Forms.TabPage();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.grdAdjustmentViewer = new Janus.Windows.GridEX.GridEX();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.cmdShowLogisticDetail = new System.Windows.Forms.Button();
		this.ddlLogisticPartner = new System.Windows.Forms.ComboBox();
		this.lblLogistic = new System.Windows.Forms.Label();
		this.lblSTRStatusShow = new System.Windows.Forms.TextBox();
		this.dtpIssueDate = new System.Windows.Forms.TextBox();
		this.lblIssBy = new System.Windows.Forms.TextBox();
		this.lblDeliveryModeInput = new System.Windows.Forms.TextBox();
		this.lblReceiveShop = new System.Windows.Forms.TextBox();
		this.lblSTRNumber = new System.Windows.Forms.TextBox();
		this.lblDipatchShop = new System.Windows.Forms.TextBox();
		this.lblMasterSTRNo = new System.Windows.Forms.TextBox();
		this.btnUpdateDates = new System.Windows.Forms.Button();
		this.btnComments = new System.Windows.Forms.Button();
		this.grprptCriteria = new System.Windows.Forms.GroupBox();
		this.ToolStrip1 = new System.Windows.Forms.ToolStrip();
		this.btnReports = new System.Windows.Forms.ToolStripSplitButton();
		this.btnSTRPrintSKU = new System.Windows.Forms.ToolStripMenuItem();
		this.btnPrintSTR = new System.Windows.Forms.ToolStripMenuItem();
		this.btnSTRPrintSS = new System.Windows.Forms.ToolStripMenuItem();
		this.btnSTRPrintPrice = new System.Windows.Forms.ToolStripMenuItem();
		this.btnSTRDiscount = new System.Windows.Forms.ToolStripMenuItem();
		this.btnSTRPharma = new System.Windows.Forms.ToolStripMenuItem();
		this.btnSTRWithLocationsPrintandscape = new System.Windows.Forms.ToolStripMenuItem();
		this.btnSTRPrintSKULandscape = new System.Windows.Forms.ToolStripMenuItem();
		this.BtnStrPharmaManufacturer = new System.Windows.Forms.ToolStripMenuItem();
		this.btnStrPharmaBatchWise = new System.Windows.Forms.ToolStripMenuItem();
		this.btnSTRPharmaDistBatch = new System.Windows.Forms.ToolStripMenuItem();
		this.btnSTRSignedOrderReport = new System.Windows.Forms.ToolStripMenuItem();
		this.BtnSTRDispatchReport = new System.Windows.Forms.ToolStripMenuItem();
		this.btnSTRDisc_Rack = new System.Windows.Forms.ToolStripMenuItem();
		this.btnSTRPickList = new System.Windows.Forms.ToolStripMenuItem();
		this.chk_3inch = new System.Windows.Forms.CheckBox();
		this.frmReportRetailCostFrame = new System.Windows.Forms.GroupBox();
		this.optRetailShow = new System.Windows.Forms.RadioButton();
		this.optCostShow = new System.Windows.Forms.RadioButton();
		this.optBoth = new System.Windows.Forms.RadioButton();
		this.optProductName = new System.Windows.Forms.RadioButton();
		this.optProductCode = new System.Windows.Forms.RadioButton();
		this.txtComments = new System.Windows.Forms.TextBox();
		this.lblComments = new System.Windows.Forms.Label();
		this.lblIssueDate = new System.Windows.Forms.Label();
		this.lblIssuedBy = new System.Windows.Forms.Label();
		this.lblDeliveryMode = new System.Windows.Forms.Label();
		this.lblSTRStatus = new System.Windows.Forms.Label();
		this.lblSTRNo = new System.Windows.Forms.Label();
		this.lblDispatchShop = new System.Windows.Forms.Label();
		this.lblSTRMasterNunber = new System.Windows.Forms.Label();
		this.lblReceive = new System.Windows.Forms.Label();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.btnExit = new System.Windows.Forms.Button();
		this.btnFirst = new System.Windows.Forms.Button();
		this.btnCancel = new System.Windows.Forms.Button();
		this.btnPrevious = new System.Windows.Forms.Button();
		this.btnDelete = new System.Windows.Forms.Button();
		this.btnNext = new System.Windows.Forms.Button();
		this.btnUpdate = new System.Windows.Forms.Button();
		this.btnLast = new System.Windows.Forms.Button();
		this.btnSave = new System.Windows.Forms.Button();
		this.btnNew = new System.Windows.Forms.Button();
		this.ToolTip1 = new System.Windows.Forms.ToolTip(this.components);
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.UiCtrlGridBar2 = new Candela.uiCtrlGridBar();
		this.SessionControl = new Candela.uiCtrlSessions();
		this.txtReceiveProducts = new Candela.uiCtrlProductCode();
		this.txtDispatchedProducts = new Candela.uiCtrlProductCode();
		this.UiCtrlGridBar5 = new Candela.uiCtrlGridBar();
		this.UiCtrlGridBar4 = new Candela.uiCtrlGridBar();
		this.UiCtrlGridBar3 = new Candela.uiCtrlGridBar();
		this.Panel2.SuspendLayout();
		this.TabSTRProcess.SuspendLayout();
		this.TabPgSTRViewer.SuspendLayout();
		this.grdResult.SuspendLayout();
		this.grpDates.SuspendLayout();
		this.grpShowValues.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.GroupBox1.SuspendLayout();
		this.grpFilterGrid.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.txtTop).BeginInit();
		this.grpFilterDateRange.SuspendLayout();
		this.grpMasterNo.SuspendLayout();
		this.grpActivityType.SuspendLayout();
		this.TabPgSTRReceiver.SuspendLayout();
		this.GroupBox7.SuspendLayout();
		this.grpLogisticDetail.SuspendLayout();
		this.grpCartoonsDetail.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdCartoons).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.grdDispatchReceipt).BeginInit();
		this.GroupBox8.SuspendLayout();
		this.GroupBox11.SuspendLayout();
		this.grpReceive.SuspendLayout();
		this.grpDispatch.SuspendLayout();
		this.TabPgSTRAdjustment.SuspendLayout();
		this.GroupBox17.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdNewSTR).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.grdSTRAdjustment).BeginInit();
		this.TbPagAdjustmentViewer.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAdjustmentViewer).BeginInit();
		this.GroupBox2.SuspendLayout();
		this.grprptCriteria.SuspendLayout();
		this.ToolStrip1.SuspendLayout();
		this.frmReportRetailCostFrame.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.SuspendLayout();
		this.Panel2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.Panel2.Controls.Add(this.TabSTRProcess);
		this.Panel2.Controls.Add(this.GroupBox2);
		System.Windows.Forms.Panel panel = this.Panel2;
		System.Drawing.Point location = new System.Drawing.Point(3, 1);
		panel.Location = location;
		this.Panel2.Name = "Panel2";
		System.Windows.Forms.Panel panel2 = this.Panel2;
		System.Drawing.Size size = new System.Drawing.Size(1132, 676);
		panel2.Size = size;
		this.Panel2.TabIndex = 19;
		this.TabSTRProcess.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.TabSTRProcess.Controls.Add(this.TabPgSTRViewer);
		this.TabSTRProcess.Controls.Add(this.TabPgSTRReceiver);
		this.TabSTRProcess.Controls.Add(this.TabPgSTRAdjustment);
		this.TabSTRProcess.Controls.Add(this.TbPagAdjustmentViewer);
		System.Windows.Forms.TabControl tabSTRProcess = this.TabSTRProcess;
		location = new System.Drawing.Point(5, 119);
		tabSTRProcess.Location = location;
		System.Windows.Forms.TabControl tabSTRProcess2 = this.TabSTRProcess;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		tabSTRProcess2.Margin = margin;
		this.TabSTRProcess.Name = "TabSTRProcess";
		System.Windows.Forms.TabControl tabSTRProcess3 = this.TabSTRProcess;
		location = new System.Drawing.Point(0, 0);
		tabSTRProcess3.Padding = location;
		this.TabSTRProcess.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabSTRProcess4 = this.TabSTRProcess;
		size = new System.Drawing.Size(1129, 556);
		tabSTRProcess4.Size = size;
		this.TabSTRProcess.TabIndex = 18;
		this.TabPgSTRViewer.Controls.Add(this.grdResult);
		this.TabPgSTRViewer.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPgSTRViewer = this.TabPgSTRViewer;
		location = new System.Drawing.Point(4, 22);
		tabPgSTRViewer.Location = location;
		System.Windows.Forms.TabPage tabPgSTRViewer2 = this.TabPgSTRViewer;
		margin = new System.Windows.Forms.Padding(0);
		tabPgSTRViewer2.Margin = margin;
		this.TabPgSTRViewer.Name = "TabPgSTRViewer";
		System.Windows.Forms.TabPage tabPgSTRViewer3 = this.TabPgSTRViewer;
		size = new System.Drawing.Size(1121, 530);
		tabPgSTRViewer3.Size = size;
		this.TabPgSTRViewer.TabIndex = 0;
		this.TabPgSTRViewer.Text = "STR Viewer";
		this.TabPgSTRViewer.UseVisualStyleBackColor = true;
		this.grdResult.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grdResult.Controls.Add(this.Label2);
		this.grdResult.Controls.Add(this.grpDates);
		this.grdResult.Controls.Add(this.lstSTRChain);
		this.grdResult.Controls.Add(this.grpShowValues);
		this.grdResult.Controls.Add(this.grdAllRecords);
		this.grdResult.Controls.Add(this.UiCtrlGridBar1);
		this.grdResult.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.grdResult;
		location = new System.Drawing.Point(5, 110);
		groupBox.Location = location;
		this.grdResult.Name = "grdResult";
		System.Windows.Forms.GroupBox groupBox2 = this.grdResult;
		size = new System.Drawing.Size(1113, 443);
		groupBox2.Size = size;
		this.grdResult.TabIndex = 1;
		this.grdResult.TabStop = false;
		this.Label2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.Label2.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label = this.Label2;
		location = new System.Drawing.Point(1047, 53);
		label.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label2 = this.Label2;
		size = new System.Drawing.Size(60, 30);
		label2.Size = size;
		this.Label2.TabIndex = 79;
		this.Label2.Text = "STR Chain";
		this.grpDates.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grpDates.Controls.Add(this.Button2);
		this.grpDates.Controls.Add(this.uiReceiveDateToUpdate);
		this.grpDates.Controls.Add(this.uiDispatchDateToUpdate);
		this.grpDates.Controls.Add(this.uibtnDatesUpdates);
		this.grpDates.Controls.Add(this.Label7);
		this.grpDates.Controls.Add(this.Label8);
		System.Windows.Forms.GroupBox groupBox3 = this.grpDates;
		location = new System.Drawing.Point(153, 77);
		groupBox3.Location = location;
		this.grpDates.Name = "grpDates";
		System.Windows.Forms.GroupBox groupBox4 = this.grpDates;
		size = new System.Drawing.Size(727, 44);
		groupBox4.Size = size;
		this.grpDates.TabIndex = 56;
		this.grpDates.TabStop = false;
		this.grpDates.Visible = false;
		System.Windows.Forms.Button button = this.Button2;
		location = new System.Drawing.Point(501, 14);
		button.Location = location;
		this.Button2.Name = "Button2";
		System.Windows.Forms.Button button2 = this.Button2;
		size = new System.Drawing.Size(104, 23);
		button2.Size = size;
		this.Button2.TabIndex = 60;
		this.Button2.Tag = "HideText";
		this.Button2.Text = "Close";
		this.Button2.UseVisualStyleBackColor = true;
		this.uiReceiveDateToUpdate.Checked = false;
		this.uiReceiveDateToUpdate.CustomFormat = "dd-MMM-yyyy";
		this.uiReceiveDateToUpdate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.uiReceiveDateToUpdate;
		location = new System.Drawing.Point(295, 14);
		dateTimePicker.Location = location;
		this.uiReceiveDateToUpdate.Name = "uiReceiveDateToUpdate";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.uiReceiveDateToUpdate;
		size = new System.Drawing.Size(94, 20);
		dateTimePicker2.Size = size;
		this.uiReceiveDateToUpdate.TabIndex = 59;
		this.uiDispatchDateToUpdate.Checked = false;
		this.uiDispatchDateToUpdate.CustomFormat = "dd-MMM-yyyy";
		this.uiDispatchDateToUpdate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.uiDispatchDateToUpdate;
		location = new System.Drawing.Point(106, 14);
		dateTimePicker3.Location = location;
		this.uiDispatchDateToUpdate.Name = "uiDispatchDateToUpdate";
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.uiDispatchDateToUpdate;
		size = new System.Drawing.Size(94, 20);
		dateTimePicker4.Size = size;
		this.uiDispatchDateToUpdate.TabIndex = 58;
		System.Windows.Forms.Button button3 = this.uibtnDatesUpdates;
		location = new System.Drawing.Point(395, 14);
		button3.Location = location;
		this.uibtnDatesUpdates.Name = "uibtnDatesUpdates";
		System.Windows.Forms.Button button4 = this.uibtnDatesUpdates;
		size = new System.Drawing.Size(104, 23);
		button4.Size = size;
		this.uibtnDatesUpdates.TabIndex = 57;
		this.uibtnDatesUpdates.Tag = "HideText";
		this.uibtnDatesUpdates.Text = "Update";
		this.uibtnDatesUpdates.UseVisualStyleBackColor = true;
		this.Label7.AutoSize = true;
		this.Label7.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label3 = this.Label7;
		location = new System.Drawing.Point(206, 16);
		label3.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label4 = this.Label7;
		size = new System.Drawing.Size(83, 13);
		label4.Size = size;
		this.Label7.TabIndex = 55;
		this.Label7.Text = "Receive Date";
		this.Label8.AutoSize = true;
		this.Label8.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label5 = this.Label8;
		location = new System.Drawing.Point(10, 16);
		label5.Location = location;
		this.Label8.Name = "Label8";
		System.Windows.Forms.Label label6 = this.Label8;
		size = new System.Drawing.Size(87, 13);
		label6.Size = size;
		this.Label8.TabIndex = 51;
		this.Label8.Text = "Dispatch Date";
		this.lstSTRChain.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.lstSTRChain.HideSelection = false;
		System.Windows.Forms.ListView listView = this.lstSTRChain;
		location = new System.Drawing.Point(1046, 92);
		listView.Location = location;
		this.lstSTRChain.Name = "lstSTRChain";
		System.Windows.Forms.ListView listView2 = this.lstSTRChain;
		size = new System.Drawing.Size(65, 325);
		listView2.Size = size;
		this.lstSTRChain.TabIndex = 51;
		this.lstSTRChain.UseCompatibleStateImageBehavior = false;
		this.grpShowValues.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.grpShowValues.Controls.Add(this.optBothRC);
		this.grpShowValues.Controls.Add(this.optRetail);
		this.grpShowValues.Controls.Add(this.optCost);
		System.Windows.Forms.GroupBox groupBox5 = this.grpShowValues;
		location = new System.Drawing.Point(916, 8);
		groupBox5.Location = location;
		this.grpShowValues.Name = "grpShowValues";
		System.Windows.Forms.GroupBox groupBox6 = this.grpShowValues;
		size = new System.Drawing.Size(193, 32);
		groupBox6.Size = size;
		this.grpShowValues.TabIndex = 55;
		this.grpShowValues.TabStop = false;
		this.optBothRC.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton = this.optBothRC;
		location = new System.Drawing.Point(140, 11);
		radioButton.Location = location;
		this.optBothRC.Name = "optBothRC";
		System.Windows.Forms.RadioButton radioButton2 = this.optBothRC;
		size = new System.Drawing.Size(47, 17);
		radioButton2.Size = size;
		this.optBothRC.TabIndex = 32;
		this.optBothRC.TabStop = true;
		this.optBothRC.Text = "Both";
		this.optBothRC.UseVisualStyleBackColor = true;
		this.optRetail.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton3 = this.optRetail;
		location = new System.Drawing.Point(8, 11);
		radioButton3.Location = location;
		this.optRetail.Name = "optRetail";
		System.Windows.Forms.RadioButton radioButton4 = this.optRetail;
		size = new System.Drawing.Size(52, 17);
		radioButton4.Size = size;
		this.optRetail.TabIndex = 30;
		this.optRetail.TabStop = true;
		this.optRetail.Text = "Retail";
		this.optRetail.UseVisualStyleBackColor = true;
		this.optCost.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton5 = this.optCost;
		location = new System.Drawing.Point(77, 11);
		radioButton5.Location = location;
		this.optCost.Name = "optCost";
		System.Windows.Forms.RadioButton radioButton6 = this.optCost;
		size = new System.Drawing.Size(46, 17);
		radioButton6.Size = size;
		this.optCost.TabIndex = 31;
		this.optCost.TabStop = true;
		this.optCost.Text = "Cost";
		this.optCost.UseVisualStyleBackColor = true;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.EmptyRows = true;
		this.grdAllRecords.FilterMode = Janus.Windows.GridEX.FilterMode.Automatic;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(7, 43);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(1034, 377);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 7;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.Tag = "NotSearchScreen";
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.GroupBox1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox1.Controls.Add(this.btnCancelSTR);
		this.GroupBox1.Controls.Add(this.btnShowAdjsutment);
		this.GroupBox1.Controls.Add(this.grpFilterGrid);
		this.GroupBox1.Controls.Add(this.grpActivityType);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox1;
		location = new System.Drawing.Point(4, 3);
		groupBox7.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox1;
		size = new System.Drawing.Size(1113, 107);
		groupBox8.Size = size;
		this.GroupBox1.TabIndex = 0;
		this.GroupBox1.TabStop = false;
		this.btnCancelSTR.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.btnCancelSTR.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button5 = this.btnCancelSTR;
		location = new System.Drawing.Point(936, 75);
		button5.Location = location;
		this.btnCancelSTR.Name = "btnCancelSTR";
		System.Windows.Forms.Button button6 = this.btnCancelSTR;
		size = new System.Drawing.Size(168, 26);
		button6.Size = size;
		this.btnCancelSTR.TabIndex = 51;
		this.btnCancelSTR.Tag = "HideText";
		this.btnCancelSTR.Text = "Cancel STR";
		this.btnCancelSTR.UseVisualStyleBackColor = true;
		this.btnShowAdjsutment.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.btnShowAdjsutment.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button7 = this.btnShowAdjsutment;
		location = new System.Drawing.Point(936, 48);
		button7.Location = location;
		this.btnShowAdjsutment.Name = "btnShowAdjsutment";
		System.Windows.Forms.Button button8 = this.btnShowAdjsutment;
		size = new System.Drawing.Size(168, 26);
		button8.Size = size;
		this.btnShowAdjsutment.TabIndex = 32;
		this.btnShowAdjsutment.Tag = "HideText";
		this.btnShowAdjsutment.Text = "Show Adjustment";
		this.btnShowAdjsutment.UseVisualStyleBackColor = true;
		this.grpFilterGrid.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grpFilterGrid.Controls.Add(this.txtTop);
		this.grpFilterGrid.Controls.Add(this.Label13);
		this.grpFilterGrid.Controls.Add(this.grpFilterDateRange);
		this.grpFilterGrid.Controls.Add(this.ddlDispatchShopFilter);
		this.grpFilterGrid.Controls.Add(this.lblDispatchShopFilter);
		this.grpFilterGrid.Controls.Add(this.ddlReceiveShopFilter);
		this.grpFilterGrid.Controls.Add(this.lblReceiveShopFilter);
		this.grpFilterGrid.Controls.Add(this.grpMasterNo);
		this.grpFilterGrid.Controls.Add(this.btnSearch);
		this.grpFilterGrid.Controls.Add(this.ddlSTRStatusFilter);
		this.grpFilterGrid.Controls.Add(this.lblSTRStatusFilter);
		System.Windows.Forms.GroupBox groupBox9 = this.grpFilterGrid;
		location = new System.Drawing.Point(3, 7);
		groupBox9.Location = location;
		this.grpFilterGrid.Name = "grpFilterGrid";
		System.Windows.Forms.GroupBox groupBox10 = this.grpFilterGrid;
		size = new System.Drawing.Size(925, 94);
		groupBox10.Size = size;
		this.grpFilterGrid.TabIndex = 31;
		this.grpFilterGrid.TabStop = false;
		this.grpFilterGrid.Text = "Filter Grid";
		System.Windows.Forms.NumericUpDown numericUpDown = this.txtTop;
		location = new System.Drawing.Point(617, 23);
		numericUpDown.Location = location;
		this.txtTop.Name = "txtTop";
		System.Windows.Forms.NumericUpDown numericUpDown2 = this.txtTop;
		size = new System.Drawing.Size(60, 20);
		numericUpDown2.Size = size;
		this.txtTop.TabIndex = 58;
		System.Windows.Forms.Label label7 = this.Label13;
		location = new System.Drawing.Point(625, 9);
		label7.Location = location;
		this.Label13.Name = "Label13";
		System.Windows.Forms.Label label8 = this.Label13;
		size = new System.Drawing.Size(46, 16);
		label8.Size = size;
		this.Label13.TabIndex = 56;
		this.Label13.Text = "Top";
		this.grpFilterDateRange.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.grpFilterDateRange.Controls.Add(this.chkIsDateRangeForFilter);
		this.grpFilterDateRange.Controls.Add(this.optReceive);
		this.grpFilterDateRange.Controls.Add(this.dtpEndDate);
		this.grpFilterDateRange.Controls.Add(this.optIssue);
		this.grpFilterDateRange.Controls.Add(this.lblDateSeperation);
		this.grpFilterDateRange.Controls.Add(this.dtpStartDate);
		this.grpFilterDateRange.Controls.Add(this.optDispatch);
		System.Windows.Forms.GroupBox groupBox11 = this.grpFilterDateRange;
		location = new System.Drawing.Point(382, 49);
		groupBox11.Location = location;
		this.grpFilterDateRange.Name = "grpFilterDateRange";
		System.Windows.Forms.GroupBox groupBox12 = this.grpFilterDateRange;
		size = new System.Drawing.Size(537, 34);
		groupBox12.Size = size;
		this.grpFilterDateRange.TabIndex = 55;
		this.grpFilterDateRange.TabStop = false;
		this.grpFilterDateRange.Text = "     Date";
		this.chkIsDateRangeForFilter.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox checkBox = this.chkIsDateRangeForFilter;
		location = new System.Drawing.Point(2, 1);
		checkBox.Location = location;
		this.chkIsDateRangeForFilter.Name = "chkIsDateRangeForFilter";
		System.Windows.Forms.CheckBox checkBox2 = this.chkIsDateRangeForFilter;
		size = new System.Drawing.Size(18, 13);
		checkBox2.Size = size;
		this.chkIsDateRangeForFilter.TabIndex = 57;
		this.chkIsDateRangeForFilter.UseVisualStyleBackColor = true;
		this.optReceive.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton7 = this.optReceive;
		location = new System.Drawing.Point(380, 12);
		radioButton7.Location = location;
		this.optReceive.Name = "optReceive";
		System.Windows.Forms.RadioButton radioButton8 = this.optReceive;
		size = new System.Drawing.Size(65, 17);
		radioButton8.Size = size;
		this.optReceive.TabIndex = 32;
		this.optReceive.TabStop = true;
		this.optReceive.Text = "Receive";
		this.optReceive.UseVisualStyleBackColor = true;
		this.dtpEndDate.Checked = false;
		this.dtpEndDate.CustomFormat = "dd/MM/yyyy";
		this.dtpEndDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker5 = this.dtpEndDate;
		location = new System.Drawing.Point(183, 11);
		dateTimePicker5.Location = location;
		this.dtpEndDate.Name = "dtpEndDate";
		System.Windows.Forms.DateTimePicker dateTimePicker6 = this.dtpEndDate;
		size = new System.Drawing.Size(103, 20);
		dateTimePicker6.Size = size;
		this.dtpEndDate.TabIndex = 35;
		this.optIssue.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton9 = this.optIssue;
		location = new System.Drawing.Point(316, 12);
		radioButton9.Location = location;
		this.optIssue.Name = "optIssue";
		System.Windows.Forms.RadioButton radioButton10 = this.optIssue;
		size = new System.Drawing.Size(50, 17);
		radioButton10.Size = size;
		this.optIssue.TabIndex = 30;
		this.optIssue.TabStop = true;
		this.optIssue.Text = "Issue";
		this.optIssue.UseVisualStyleBackColor = true;
		System.Windows.Forms.Label label9 = this.lblDateSeperation;
		location = new System.Drawing.Point(161, 12);
		label9.Location = location;
		this.lblDateSeperation.Name = "lblDateSeperation";
		System.Windows.Forms.Label label10 = this.lblDateSeperation;
		size = new System.Drawing.Size(16, 16);
		label10.Size = size;
		this.lblDateSeperation.TabIndex = 34;
		this.lblDateSeperation.Text = "_";
		this.dtpStartDate.Checked = false;
		this.dtpStartDate.CustomFormat = "dd/MM/yyyy";
		this.dtpStartDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker7 = this.dtpStartDate;
		location = new System.Drawing.Point(52, 11);
		dateTimePicker7.Location = location;
		this.dtpStartDate.Name = "dtpStartDate";
		System.Windows.Forms.DateTimePicker dateTimePicker8 = this.dtpStartDate;
		size = new System.Drawing.Size(103, 20);
		dateTimePicker8.Size = size;
		this.dtpStartDate.TabIndex = 33;
		this.optDispatch.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton11 = this.optDispatch;
		location = new System.Drawing.Point(460, 12);
		radioButton11.Location = location;
		this.optDispatch.Name = "optDispatch";
		System.Windows.Forms.RadioButton radioButton12 = this.optDispatch;
		size = new System.Drawing.Size(67, 17);
		radioButton12.Size = size;
		this.optDispatch.TabIndex = 31;
		this.optDispatch.TabStop = true;
		this.optDispatch.Text = "Dispatch";
		this.optDispatch.UseVisualStyleBackColor = true;
		this.ddlDispatchShopFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ddlDispatchShopFilter.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.ddlDispatchShopFilter;
		location = new System.Drawing.Point(81, 19);
		comboBox.Location = location;
		this.ddlDispatchShopFilter.Name = "ddlDispatchShopFilter";
		System.Windows.Forms.ComboBox comboBox2 = this.ddlDispatchShopFilter;
		size = new System.Drawing.Size(124, 21);
		comboBox2.Size = size;
		this.ddlDispatchShopFilter.TabIndex = 52;
		this.ddlDispatchShopFilter.Tag = "IsRequired";
		System.Windows.Forms.Label label11 = this.lblDispatchShopFilter;
		location = new System.Drawing.Point(2, 19);
		label11.Location = location;
		this.lblDispatchShopFilter.Name = "lblDispatchShopFilter";
		System.Windows.Forms.Label label12 = this.lblDispatchShopFilter;
		size = new System.Drawing.Size(79, 16);
		label12.Size = size;
		this.lblDispatchShopFilter.TabIndex = 51;
		this.lblDispatchShopFilter.Text = "Dispatch Shop";
		this.ddlReceiveShopFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ddlReceiveShopFilter.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox3 = this.ddlReceiveShopFilter;
		location = new System.Drawing.Point(283, 19);
		comboBox3.Location = location;
		this.ddlReceiveShopFilter.Name = "ddlReceiveShopFilter";
		System.Windows.Forms.ComboBox comboBox4 = this.ddlReceiveShopFilter;
		size = new System.Drawing.Size(133, 21);
		comboBox4.Size = size;
		this.ddlReceiveShopFilter.TabIndex = 54;
		this.ddlReceiveShopFilter.Tag = "IsRequired";
		System.Windows.Forms.Label label13 = this.lblReceiveShopFilter;
		location = new System.Drawing.Point(206, 19);
		label13.Location = location;
		this.lblReceiveShopFilter.Name = "lblReceiveShopFilter";
		System.Windows.Forms.Label label14 = this.lblReceiveShopFilter;
		size = new System.Drawing.Size(76, 16);
		label14.Size = size;
		this.lblReceiveShopFilter.TabIndex = 53;
		this.lblReceiveShopFilter.Text = "Receive Shop";
		this.grpMasterNo.Controls.Add(this.lblSTRNoDash);
		this.grpMasterNo.Controls.Add(this.txtMasterSTRNoTo);
		this.grpMasterNo.Controls.Add(this.chkISSTRNo);
		this.grpMasterNo.Controls.Add(this.txtMasterSTRNoFrom);
		System.Windows.Forms.GroupBox groupBox13 = this.grpMasterNo;
		location = new System.Drawing.Point(6, 49);
		groupBox13.Location = location;
		this.grpMasterNo.Name = "grpMasterNo";
		System.Windows.Forms.GroupBox groupBox14 = this.grpMasterNo;
		size = new System.Drawing.Size(242, 35);
		groupBox14.Size = size;
		this.grpMasterNo.TabIndex = 49;
		this.grpMasterNo.TabStop = false;
		this.grpMasterNo.Text = "     Master STR #";
		System.Windows.Forms.Label label15 = this.lblSTRNoDash;
		location = new System.Drawing.Point(156, 12);
		label15.Location = location;
		this.lblSTRNoDash.Name = "lblSTRNoDash";
		System.Windows.Forms.Label label16 = this.lblSTRNoDash;
		size = new System.Drawing.Size(10, 15);
		label16.Size = size;
		this.lblSTRNoDash.TabIndex = 45;
		this.lblSTRNoDash.Text = "_";
		System.Windows.Forms.TextBox textBox = this.txtMasterSTRNoTo;
		location = new System.Drawing.Point(173, 11);
		textBox.Location = location;
		this.txtMasterSTRNoTo.MaxLength = 10;
		this.txtMasterSTRNoTo.Name = "txtMasterSTRNoTo";
		System.Windows.Forms.TextBox textBox2 = this.txtMasterSTRNoTo;
		size = new System.Drawing.Size(55, 20);
		textBox2.Size = size;
		this.txtMasterSTRNoTo.TabIndex = 44;
		this.txtMasterSTRNoTo.Tag = "";
		this.chkISSTRNo.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox checkBox3 = this.chkISSTRNo;
		location = new System.Drawing.Point(1, -3);
		checkBox3.Location = location;
		this.chkISSTRNo.Name = "chkISSTRNo";
		System.Windows.Forms.CheckBox checkBox4 = this.chkISSTRNo;
		size = new System.Drawing.Size(18, 21);
		checkBox4.Size = size;
		this.chkISSTRNo.TabIndex = 19;
		this.chkISSTRNo.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox3 = this.txtMasterSTRNoFrom;
		location = new System.Drawing.Point(97, 11);
		textBox3.Location = location;
		this.txtMasterSTRNoFrom.MaxLength = 10;
		this.txtMasterSTRNoFrom.Name = "txtMasterSTRNoFrom";
		System.Windows.Forms.TextBox textBox4 = this.txtMasterSTRNoFrom;
		size = new System.Drawing.Size(58, 20);
		textBox4.Size = size;
		this.txtMasterSTRNoFrom.TabIndex = 42;
		this.txtMasterSTRNoFrom.Tag = "";
		System.Windows.Forms.Button button9 = this.btnSearch;
		location = new System.Drawing.Point(680, 21);
		button9.Location = location;
		this.btnSearch.Name = "btnSearch";
		System.Windows.Forms.Button button10 = this.btnSearch;
		size = new System.Drawing.Size(128, 23);
		button10.Size = size;
		this.btnSearch.TabIndex = 29;
		this.btnSearch.Tag = "HideText";
		this.btnSearch.Text = "Search";
		this.btnSearch.UseVisualStyleBackColor = true;
		this.ddlSTRStatusFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ddlSTRStatusFilter.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox5 = this.ddlSTRStatusFilter;
		location = new System.Drawing.Point(484, 21);
		comboBox5.Location = location;
		this.ddlSTRStatusFilter.Name = "ddlSTRStatusFilter";
		System.Windows.Forms.ComboBox comboBox6 = this.ddlSTRStatusFilter;
		size = new System.Drawing.Size(127, 21);
		comboBox6.Size = size;
		this.ddlSTRStatusFilter.TabIndex = 48;
		this.ddlSTRStatusFilter.Tag = "IsRequired";
		System.Windows.Forms.Label label17 = this.lblSTRStatusFilter;
		location = new System.Drawing.Point(417, 24);
		label17.Location = location;
		this.lblSTRStatusFilter.Name = "lblSTRStatusFilter";
		System.Windows.Forms.Label label18 = this.lblSTRStatusFilter;
		size = new System.Drawing.Size(65, 16);
		label18.Size = size;
		this.lblSTRStatusFilter.TabIndex = 47;
		this.lblSTRStatusFilter.Text = "STR Status";
		this.grpActivityType.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.grpActivityType.Controls.Add(this.optDispatchFilter);
		this.grpActivityType.Controls.Add(this.OptReceiveFilter);
		this.grpActivityType.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.GroupBox groupBox15 = this.grpActivityType;
		location = new System.Drawing.Point(933, 10);
		groupBox15.Location = location;
		this.grpActivityType.Name = "grpActivityType";
		System.Windows.Forms.GroupBox groupBox16 = this.grpActivityType;
		size = new System.Drawing.Size(171, 32);
		groupBox16.Size = size;
		this.grpActivityType.TabIndex = 50;
		this.grpActivityType.TabStop = false;
		this.grpActivityType.Text = "Action";
		this.optDispatchFilter.AutoSize = true;
		this.optDispatchFilter.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.RadioButton radioButton13 = this.optDispatchFilter;
		location = new System.Drawing.Point(9, 11);
		radioButton13.Location = location;
		this.optDispatchFilter.Name = "optDispatchFilter";
		System.Windows.Forms.RadioButton radioButton14 = this.optDispatchFilter;
		size = new System.Drawing.Size(74, 17);
		radioButton14.Size = size;
		this.optDispatchFilter.TabIndex = 31;
		this.optDispatchFilter.TabStop = true;
		this.optDispatchFilter.Text = "Dispatch";
		this.optDispatchFilter.UseVisualStyleBackColor = true;
		this.OptReceiveFilter.AutoSize = true;
		this.OptReceiveFilter.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.RadioButton optReceiveFilter = this.OptReceiveFilter;
		location = new System.Drawing.Point(89, 11);
		optReceiveFilter.Location = location;
		this.OptReceiveFilter.Name = "OptReceiveFilter";
		System.Windows.Forms.RadioButton optReceiveFilter2 = this.OptReceiveFilter;
		size = new System.Drawing.Size(70, 17);
		optReceiveFilter2.Size = size;
		this.OptReceiveFilter.TabIndex = 32;
		this.OptReceiveFilter.TabStop = true;
		this.OptReceiveFilter.Text = "Receive";
		this.OptReceiveFilter.UseVisualStyleBackColor = true;
		this.TabPgSTRReceiver.Controls.Add(this.GroupBox7);
		this.TabPgSTRReceiver.Controls.Add(this.GroupBox8);
		System.Windows.Forms.TabPage tabPgSTRReceiver = this.TabPgSTRReceiver;
		location = new System.Drawing.Point(4, 22);
		tabPgSTRReceiver.Location = location;
		this.TabPgSTRReceiver.Name = "TabPgSTRReceiver";
		System.Windows.Forms.TabPage tabPgSTRReceiver2 = this.TabPgSTRReceiver;
		margin = new System.Windows.Forms.Padding(3);
		tabPgSTRReceiver2.Padding = margin;
		System.Windows.Forms.TabPage tabPgSTRReceiver3 = this.TabPgSTRReceiver;
		size = new System.Drawing.Size(1121, 530);
		tabPgSTRReceiver3.Size = size;
		this.TabPgSTRReceiver.TabIndex = 1;
		this.TabPgSTRReceiver.Text = "Dispatch/Receive";
		this.TabPgSTRReceiver.UseVisualStyleBackColor = true;
		this.GroupBox7.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox7.Controls.Add(this.grpLogisticDetail);
		this.GroupBox7.Controls.Add(this.grpCartoonsDetail);
		this.GroupBox7.Controls.Add(this.btnInProcess);
		this.GroupBox7.Controls.Add(this.grdDispatchReceipt);
		this.GroupBox7.Controls.Add(this.UiCtrlGridBar2);
		this.GroupBox7.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox17 = this.GroupBox7;
		location = new System.Drawing.Point(5, 103);
		groupBox17.Location = location;
		this.GroupBox7.Name = "GroupBox7";
		System.Windows.Forms.GroupBox groupBox18 = this.GroupBox7;
		size = new System.Drawing.Size(1005, 424);
		groupBox18.Size = size;
		this.GroupBox7.TabIndex = 3;
		this.GroupBox7.TabStop = false;
		this.grpLogisticDetail.BackColor = System.Drawing.Color.LightBlue;
		this.grpLogisticDetail.Controls.Add(this.UpdateInfo);
		this.grpLogisticDetail.Controls.Add(this.txtGatePass);
		this.grpLogisticDetail.Controls.Add(this.Label12);
		this.grpLogisticDetail.Controls.Add(this.txtWeight);
		this.grpLogisticDetail.Controls.Add(this.Label11);
		this.grpLogisticDetail.Controls.Add(this.txtBoxes);
		this.grpLogisticDetail.Controls.Add(this.txtVehicleNo);
		this.grpLogisticDetail.Controls.Add(this.txtDriverName);
		this.grpLogisticDetail.Controls.Add(this.Label10);
		this.grpLogisticDetail.Controls.Add(this.Label9);
		this.grpLogisticDetail.Controls.Add(this.txtConsignmentNo);
		this.grpLogisticDetail.Controls.Add(this.Label6);
		this.grpLogisticDetail.Controls.Add(this.Label5);
		this.grpLogisticDetail.Font = new System.Drawing.Font("Microsoft Sans Serif", 10f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.GroupBox groupBox19 = this.grpLogisticDetail;
		location = new System.Drawing.Point(381, 0);
		groupBox19.Location = location;
		this.grpLogisticDetail.Name = "grpLogisticDetail";
		System.Windows.Forms.GroupBox groupBox20 = this.grpLogisticDetail;
		size = new System.Drawing.Size(367, 185);
		groupBox20.Size = size;
		this.grpLogisticDetail.TabIndex = 85;
		this.grpLogisticDetail.TabStop = false;
		this.grpLogisticDetail.Text = "Logistic Detail";
		this.UpdateInfo.BackColor = System.Drawing.Color.SteelBlue;
		this.UpdateInfo.ForeColor = System.Drawing.SystemColors.Control;
		System.Windows.Forms.Button updateInfo = this.UpdateInfo;
		location = new System.Drawing.Point(247, 151);
		updateInfo.Location = location;
		this.UpdateInfo.Name = "UpdateInfo";
		System.Windows.Forms.Button updateInfo2 = this.UpdateInfo;
		size = new System.Drawing.Size(93, 28);
		updateInfo2.Size = size;
		this.UpdateInfo.TabIndex = 82;
		this.UpdateInfo.Tag = "HideText";
		this.UpdateInfo.Text = "Update";
		this.UpdateInfo.UseVisualStyleBackColor = false;
		System.Windows.Forms.TextBox textBox5 = this.txtGatePass;
		location = new System.Drawing.Point(128, 69);
		textBox5.Location = location;
		this.txtGatePass.Name = "txtGatePass";
		System.Windows.Forms.TextBox textBox6 = this.txtGatePass;
		size = new System.Drawing.Size(211, 23);
		textBox6.Size = size;
		this.txtGatePass.TabIndex = 57;
		this.Label12.AutoSize = true;
		System.Windows.Forms.Label label19 = this.Label12;
		location = new System.Drawing.Point(9, 73);
		label19.Location = location;
		this.Label12.Name = "Label12";
		System.Windows.Forms.Label label20 = this.Label12;
		size = new System.Drawing.Size(104, 17);
		label20.Size = size;
		this.Label12.TabIndex = 56;
		this.Label12.Text = "Gate Pass No.:";
		System.Windows.Forms.TextBox textBox7 = this.txtWeight;
		location = new System.Drawing.Point(269, 121);
		textBox7.Location = location;
		this.txtWeight.Name = "txtWeight";
		System.Windows.Forms.TextBox textBox8 = this.txtWeight;
		size = new System.Drawing.Size(71, 23);
		textBox8.Size = size;
		this.txtWeight.TabIndex = 55;
		this.Label11.AutoSize = true;
		System.Windows.Forms.Label label21 = this.Label11;
		location = new System.Drawing.Point(214, 124);
		label21.Location = location;
		this.Label11.Name = "Label11";
		System.Windows.Forms.Label label22 = this.Label11;
		size = new System.Drawing.Size(56, 17);
		label22.Size = size;
		this.Label11.TabIndex = 54;
		this.Label11.Text = "Weight:";
		System.Windows.Forms.TextBox textBox9 = this.txtBoxes;
		location = new System.Drawing.Point(128, 121);
		textBox9.Location = location;
		this.txtBoxes.Name = "txtBoxes";
		System.Windows.Forms.TextBox textBox10 = this.txtBoxes;
		size = new System.Drawing.Size(71, 23);
		textBox10.Size = size;
		this.txtBoxes.TabIndex = 53;
		System.Windows.Forms.TextBox textBox11 = this.txtVehicleNo;
		location = new System.Drawing.Point(128, 95);
		textBox11.Location = location;
		this.txtVehicleNo.Name = "txtVehicleNo";
		System.Windows.Forms.TextBox textBox12 = this.txtVehicleNo;
		size = new System.Drawing.Size(211, 23);
		textBox12.Size = size;
		this.txtVehicleNo.TabIndex = 52;
		System.Windows.Forms.TextBox textBox13 = this.txtDriverName;
		location = new System.Drawing.Point(128, 44);
		textBox13.Location = location;
		this.txtDriverName.Name = "txtDriverName";
		System.Windows.Forms.TextBox textBox14 = this.txtDriverName;
		size = new System.Drawing.Size(211, 23);
		textBox14.Size = size;
		this.txtDriverName.TabIndex = 51;
		this.Label10.AutoSize = true;
		System.Windows.Forms.Label label23 = this.Label10;
		location = new System.Drawing.Point(10, 124);
		label23.Location = location;
		this.Label10.Name = "Label10";
		System.Windows.Forms.Label label24 = this.Label10;
		size = new System.Drawing.Size(92, 17);
		label24.Size = size;
		this.Label10.TabIndex = 50;
		this.Label10.Text = "No. of Boxes:";
		this.Label9.AutoSize = true;
		System.Windows.Forms.Label label25 = this.Label9;
		location = new System.Drawing.Point(10, 98);
		label25.Location = location;
		this.Label9.Name = "Label9";
		System.Windows.Forms.Label label26 = this.Label9;
		size = new System.Drawing.Size(84, 17);
		label26.Size = size;
		this.Label9.TabIndex = 49;
		this.Label9.Text = "Vehicle No.:";
		System.Windows.Forms.TextBox textBox15 = this.txtConsignmentNo;
		location = new System.Drawing.Point(128, 18);
		textBox15.Location = location;
		this.txtConsignmentNo.Name = "txtConsignmentNo";
		System.Windows.Forms.TextBox textBox16 = this.txtConsignmentNo;
		size = new System.Drawing.Size(209, 23);
		textBox16.Size = size;
		this.txtConsignmentNo.TabIndex = 48;
		this.Label6.AutoSize = true;
		System.Windows.Forms.Label label27 = this.Label6;
		location = new System.Drawing.Point(10, 47);
		label27.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label28 = this.Label6;
		size = new System.Drawing.Size(91, 17);
		label28.Size = size;
		this.Label6.TabIndex = 47;
		this.Label6.Text = "Driver Name:";
		this.Label5.AutoSize = true;
		System.Windows.Forms.Label label29 = this.Label5;
		location = new System.Drawing.Point(10, 21);
		label29.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label30 = this.Label5;
		size = new System.Drawing.Size(120, 17);
		label30.Size = size;
		this.Label5.TabIndex = 46;
		this.Label5.Text = "Consignment No.:";
		this.grpCartoonsDetail.Controls.Add(this.btnCartoonCancel);
		this.grpCartoonsDetail.Controls.Add(this.btnCloseDialog);
		this.grpCartoonsDetail.Controls.Add(this.txtCartoonsQuantity);
		this.grpCartoonsDetail.Controls.Add(this.Label4);
		this.grpCartoonsDetail.Controls.Add(this.txtCartoonsCount);
		this.grpCartoonsDetail.Controls.Add(this.Label3);
		this.grpCartoonsDetail.Controls.Add(this.grdCartoons);
		System.Windows.Forms.GroupBox groupBox21 = this.grpCartoonsDetail;
		location = new System.Drawing.Point(241, 30);
		groupBox21.Location = location;
		this.grpCartoonsDetail.Name = "grpCartoonsDetail";
		System.Windows.Forms.GroupBox groupBox22 = this.grpCartoonsDetail;
		size = new System.Drawing.Size(531, 220);
		groupBox22.Size = size;
		this.grpCartoonsDetail.TabIndex = 51;
		this.grpCartoonsDetail.TabStop = false;
		this.grpCartoonsDetail.Visible = false;
		System.Windows.Forms.Button button11 = this.btnCartoonCancel;
		location = new System.Drawing.Point(366, 14);
		button11.Location = location;
		this.btnCartoonCancel.Name = "btnCartoonCancel";
		System.Windows.Forms.Button button12 = this.btnCartoonCancel;
		size = new System.Drawing.Size(81, 23);
		button12.Size = size;
		this.btnCartoonCancel.TabIndex = 58;
		this.btnCartoonCancel.Tag = "HideText";
		this.btnCartoonCancel.Text = "Cancel";
		this.btnCartoonCancel.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button13 = this.btnCloseDialog;
		location = new System.Drawing.Point(279, 14);
		button13.Location = location;
		this.btnCloseDialog.Name = "btnCloseDialog";
		System.Windows.Forms.Button button14 = this.btnCloseDialog;
		size = new System.Drawing.Size(81, 23);
		button14.Size = size;
		this.btnCloseDialog.TabIndex = 57;
		this.btnCloseDialog.Tag = "HideText";
		this.btnCloseDialog.Text = "Ok";
		this.btnCloseDialog.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox17 = this.txtCartoonsQuantity;
		location = new System.Drawing.Point(190, 16);
		textBox17.Location = location;
		this.txtCartoonsQuantity.MaxLength = 250;
		this.txtCartoonsQuantity.Name = "txtCartoonsQuantity";
		System.Windows.Forms.TextBox textBox18 = this.txtCartoonsQuantity;
		size = new System.Drawing.Size(75, 20);
		textBox18.Size = size;
		this.txtCartoonsQuantity.TabIndex = 56;
		this.txtCartoonsQuantity.Tag = "";
		this.Label4.AutoSize = true;
		this.Label4.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label31 = this.Label4;
		location = new System.Drawing.Point(132, 16);
		label31.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label32 = this.Label4;
		size = new System.Drawing.Size(55, 13);
		label32.Size = size;
		this.Label4.TabIndex = 55;
		this.Label4.Text = "Quantity";
		System.Windows.Forms.TextBox textBox19 = this.txtCartoonsCount;
		location = new System.Drawing.Point(54, 16);
		textBox19.Location = location;
		this.txtCartoonsCount.MaxLength = 250;
		this.txtCartoonsCount.Name = "txtCartoonsCount";
		System.Windows.Forms.TextBox textBox20 = this.txtCartoonsCount;
		size = new System.Drawing.Size(75, 20);
		textBox20.Size = size;
		this.txtCartoonsCount.TabIndex = 54;
		this.txtCartoonsCount.Tag = "";
		this.Label3.AutoSize = true;
		this.Label3.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label33 = this.Label3;
		location = new System.Drawing.Point(10, 16);
		label33.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label34 = this.Label3;
		size = new System.Drawing.Size(41, 13);
		label34.Size = size;
		this.Label3.TabIndex = 51;
		this.Label3.Text = "Count";
		this.grdCartoons.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdCartoons.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdCartoons.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdCartoons.GroupByBoxVisible = false;
		this.grdCartoons.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX3 = this.grdCartoons;
		location = new System.Drawing.Point(9, 40);
		gridEX3.Location = location;
		this.grdCartoons.Name = "grdCartoons";
		this.grdCartoons.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX4 = this.grdCartoons;
		size = new System.Drawing.Size(516, 174);
		gridEX4.Size = size;
		this.grdCartoons.TabIndex = 8;
		this.grdCartoons.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdCartoons.Tag = "NotSearchScreen";
		this.grdCartoons.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.btnInProcess.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button15 = this.btnInProcess;
		location = new System.Drawing.Point(852, 384);
		button15.Location = location;
		this.btnInProcess.Name = "btnInProcess";
		System.Windows.Forms.Button button16 = this.btnInProcess;
		size = new System.Drawing.Size(149, 23);
		button16.Size = size;
		this.btnInProcess.TabIndex = 34;
		this.btnInProcess.Tag = "HideText";
		this.btnInProcess.Text = "In Process";
		this.btnInProcess.UseVisualStyleBackColor = true;
		this.grdDispatchReceipt.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grdDispatchReceipt.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdDispatchReceipt.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdDispatchReceipt.GroupByBoxVisible = false;
		this.grdDispatchReceipt.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX5 = this.grdDispatchReceipt;
		location = new System.Drawing.Point(6, 39);
		gridEX5.Location = location;
		this.grdDispatchReceipt.Name = "grdDispatchReceipt";
		this.grdDispatchReceipt.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX6 = this.grdDispatchReceipt;
		size = new System.Drawing.Size(993, 339);
		gridEX6.Size = size;
		this.grdDispatchReceipt.TabIndex = 7;
		this.grdDispatchReceipt.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdDispatchReceipt.Tag = "NotSearchScreen";
		this.grdDispatchReceipt.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.GroupBox8.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox8.Controls.Add(this.LocationMapping);
		this.GroupBox8.Controls.Add(this.chkShowPack);
		this.GroupBox8.Controls.Add(this.GroupBox11);
		this.GroupBox8.Controls.Add(this.grpReceive);
		this.GroupBox8.Controls.Add(this.grpDispatch);
		this.GroupBox8.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox23 = this.GroupBox8;
		location = new System.Drawing.Point(5, 3);
		groupBox23.Location = location;
		this.GroupBox8.Name = "GroupBox8";
		System.Windows.Forms.GroupBox groupBox24 = this.GroupBox8;
		size = new System.Drawing.Size(1004, 99);
		groupBox24.Size = size;
		this.GroupBox8.TabIndex = 2;
		this.GroupBox8.TabStop = false;
		this.LocationMapping.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.LocationMapping.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		System.Windows.Forms.Button locationMapping = this.LocationMapping;
		location = new System.Drawing.Point(908, 67);
		locationMapping.Location = location;
		this.LocationMapping.Name = "LocationMapping";
		System.Windows.Forms.Button locationMapping2 = this.LocationMapping;
		size = new System.Drawing.Size(90, 25);
		locationMapping2.Size = size;
		this.LocationMapping.TabIndex = 60;
		this.LocationMapping.Text = "Loc Mapping";
		this.ToolTip1.SetToolTip(this.LocationMapping, "Location Mapping");
		this.LocationMapping.UseVisualStyleBackColor = true;
		this.chkShowPack.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.chkShowPack.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox5 = this.chkShowPack;
		location = new System.Drawing.Point(821, 71);
		checkBox5.Location = location;
		this.chkShowPack.Name = "chkShowPack";
		System.Windows.Forms.CheckBox checkBox6 = this.chkShowPack;
		size = new System.Drawing.Size(81, 17);
		checkBox6.Size = size;
		this.chkShowPack.TabIndex = 59;
		this.chkShowPack.Text = "Show Pack";
		this.chkShowPack.UseVisualStyleBackColor = true;
		this.GroupBox11.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox11.Controls.Add(this.SessionControl);
		this.GroupBox11.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.GroupBox groupBox25 = this.GroupBox11;
		location = new System.Drawing.Point(819, 9);
		groupBox25.Location = location;
		this.GroupBox11.Name = "GroupBox11";
		System.Windows.Forms.GroupBox groupBox26 = this.GroupBox11;
		size = new System.Drawing.Size(181, 47);
		groupBox26.Size = size;
		this.GroupBox11.TabIndex = 58;
		this.GroupBox11.TabStop = false;
		this.GroupBox11.Text = "STR Session Managment";
		this.grpReceive.Controls.Add(this.dtpReceiveDate);
		this.grpReceive.Controls.Add(this.dtpReceiveDate1);
		this.grpReceive.Controls.Add(this.lblRecStatusShow);
		this.grpReceive.Controls.Add(this.lblReceivedBy);
		this.grpReceive.Controls.Add(this.lblRecStatus);
		this.grpReceive.Controls.Add(this.btnReceivedCopy);
		this.grpReceive.Controls.Add(this.lblScanProduct);
		this.grpReceive.Controls.Add(this.txtReceiveProducts);
		this.grpReceive.Controls.Add(this.lblReceiveBy);
		this.grpReceive.Controls.Add(this.lbldtpReecDate);
		this.grpReceive.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.GroupBox groupBox27 = this.grpReceive;
		location = new System.Drawing.Point(497, 9);
		groupBox27.Location = location;
		this.grpReceive.Name = "grpReceive";
		System.Windows.Forms.GroupBox groupBox28 = this.grpReceive;
		size = new System.Drawing.Size(316, 85);
		groupBox28.Size = size;
		this.grpReceive.TabIndex = 57;
		this.grpReceive.TabStop = false;
		this.grpReceive.Text = "Receive";
		this.dtpReceiveDate.CustomFormat = "dd-MMM-yyyy";
		this.dtpReceiveDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker9 = this.dtpReceiveDate;
		location = new System.Drawing.Point(198, 62);
		dateTimePicker9.Location = location;
		this.dtpReceiveDate.Name = "dtpReceiveDate";
		System.Windows.Forms.DateTimePicker dateTimePicker10 = this.dtpReceiveDate;
		size = new System.Drawing.Size(110, 21);
		dateTimePicker10.Size = size;
		this.dtpReceiveDate.TabIndex = 84;
		this.dtpReceiveDate1.Checked = false;
		this.dtpReceiveDate1.CustomFormat = "dd-MMM-yyyy";
		this.dtpReceiveDate1.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker11 = this.dtpReceiveDate1;
		location = new System.Drawing.Point(198, 62);
		dateTimePicker11.Location = location;
		this.dtpReceiveDate1.Name = "dtpReceiveDate1";
		System.Windows.Forms.DateTimePicker dateTimePicker12 = this.dtpReceiveDate1;
		size = new System.Drawing.Size(110, 21);
		dateTimePicker12.Size = size;
		this.dtpReceiveDate1.TabIndex = 83;
		this.lblRecStatusShow.BackColor = System.Drawing.SystemColors.InactiveBorder;
		System.Windows.Forms.TextBox textBox21 = this.lblRecStatusShow;
		location = new System.Drawing.Point(99, 63);
		textBox21.Location = location;
		this.lblRecStatusShow.MaxLength = 250;
		this.lblRecStatusShow.Name = "lblRecStatusShow";
		this.lblRecStatusShow.ReadOnly = true;
		System.Windows.Forms.TextBox textBox22 = this.lblRecStatusShow;
		size = new System.Drawing.Size(57, 21);
		textBox22.Size = size;
		this.lblRecStatusShow.TabIndex = 82;
		this.lblRecStatusShow.Tag = "";
		this.lblReceivedBy.BackColor = System.Drawing.SystemColors.InactiveBorder;
		System.Windows.Forms.TextBox textBox23 = this.lblReceivedBy;
		location = new System.Drawing.Point(100, 39);
		textBox23.Location = location;
		this.lblReceivedBy.MaxLength = 250;
		this.lblReceivedBy.Name = "lblReceivedBy";
		this.lblReceivedBy.ReadOnly = true;
		System.Windows.Forms.TextBox textBox24 = this.lblReceivedBy;
		size = new System.Drawing.Size(208, 21);
		textBox24.Size = size;
		this.lblReceivedBy.TabIndex = 78;
		this.lblReceivedBy.Tag = "";
		this.lblRecStatus.AutoSize = true;
		System.Windows.Forms.Label label35 = this.lblRecStatus;
		location = new System.Drawing.Point(6, 64);
		label35.Location = location;
		this.lblRecStatus.Name = "lblRecStatus";
		System.Windows.Forms.Label label36 = this.lblRecStatus;
		size = new System.Drawing.Size(43, 13);
		label36.Size = size;
		this.lblRecStatus.TabIndex = 62;
		this.lblRecStatus.Text = "Status";
		this.btnReceivedCopy.Image = (System.Drawing.Image)resources.GetObject("btnReceivedCopy.Image");
		System.Windows.Forms.Button button17 = this.btnReceivedCopy;
		location = new System.Drawing.Point(266, 15);
		button17.Location = location;
		this.btnReceivedCopy.Name = "btnReceivedCopy";
		System.Windows.Forms.Button button18 = this.btnReceivedCopy;
		size = new System.Drawing.Size(42, 24);
		button18.Size = size;
		this.btnReceivedCopy.TabIndex = 57;
		this.btnReceivedCopy.Tag = "HideText";
		this.btnReceivedCopy.UseVisualStyleBackColor = true;
		this.lblScanProduct.AutoSize = true;
		System.Windows.Forms.Label label37 = this.lblScanProduct;
		location = new System.Drawing.Point(6, 15);
		label37.Location = location;
		this.lblScanProduct.Name = "lblScanProduct";
		System.Windows.Forms.Label label38 = this.lblScanProduct;
		size = new System.Drawing.Size(88, 13);
		label38.Size = size;
		this.lblScanProduct.TabIndex = 50;
		this.lblScanProduct.Text = "Scan Products";
		System.Windows.Forms.Label label39 = this.lblReceiveBy;
		location = new System.Drawing.Point(6, 39);
		label39.Location = location;
		this.lblReceiveBy.Name = "lblReceiveBy";
		System.Windows.Forms.Label label40 = this.lblReceiveBy;
		size = new System.Drawing.Size(78, 16);
		label40.Size = size;
		this.lblReceiveBy.TabIndex = 47;
		this.lblReceiveBy.Text = "Receive By";
		this.lbldtpReecDate.AutoSize = true;
		System.Windows.Forms.Label label41 = this.lbldtpReecDate;
		location = new System.Drawing.Point(160, 64);
		label41.Location = location;
		this.lbldtpReecDate.Name = "lbldtpReecDate";
		System.Windows.Forms.Label label42 = this.lbldtpReecDate;
		size = new System.Drawing.Size(34, 13);
		label42.Size = size;
		this.lbldtpReecDate.TabIndex = 32;
		this.lbldtpReecDate.Text = "Date";
		this.grpDispatch.Controls.Add(this.dtpDispatchDateShow);
		this.grpDispatch.Controls.Add(this.dtpDispatchDateShow1);
		this.grpDispatch.Controls.Add(this.lblDispatchStatus);
		this.grpDispatch.Controls.Add(this.lblDispatchDeliveryMode);
		this.grpDispatch.Controls.Add(this.lblDispatchPerson);
		this.grpDispatch.Controls.Add(this.lblCarton);
		this.grpDispatch.Controls.Add(this.lblStatus);
		this.grpDispatch.Controls.Add(this.lblRefNo);
		this.grpDispatch.Controls.Add(this.txtDispatchRefNo);
		this.grpDispatch.Controls.Add(this.lblScanProducts);
		this.grpDispatch.Controls.Add(this.txtDispatchedProducts);
		this.grpDispatch.Controls.Add(this.btnDispatchCopy);
		this.grpDispatch.Controls.Add(this.lblDispatchBy);
		this.grpDispatch.Controls.Add(this.dtpDispatchDate);
		this.grpDispatch.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.GroupBox groupBox29 = this.grpDispatch;
		location = new System.Drawing.Point(5, 8);
		groupBox29.Location = location;
		this.grpDispatch.Name = "grpDispatch";
		System.Windows.Forms.GroupBox groupBox30 = this.grpDispatch;
		size = new System.Drawing.Size(486, 86);
		groupBox30.Size = size;
		this.grpDispatch.TabIndex = 31;
		this.grpDispatch.TabStop = false;
		this.grpDispatch.Text = "Dispatch";
		this.dtpDispatchDateShow.CustomFormat = "dd-MMM-yyyy";
		this.dtpDispatchDateShow.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker13 = this.dtpDispatchDateShow;
		location = new System.Drawing.Point(360, 62);
		dateTimePicker13.Location = location;
		this.dtpDispatchDateShow.Name = "dtpDispatchDateShow";
		System.Windows.Forms.DateTimePicker dateTimePicker14 = this.dtpDispatchDateShow;
		size = new System.Drawing.Size(110, 21);
		dateTimePicker14.Size = size;
		this.dtpDispatchDateShow.TabIndex = 81;
		this.dtpDispatchDateShow1.Checked = false;
		this.dtpDispatchDateShow1.CustomFormat = "dd-MMM-yyyy";
		this.dtpDispatchDateShow1.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker15 = this.dtpDispatchDateShow1;
		location = new System.Drawing.Point(360, 62);
		dateTimePicker15.Location = location;
		this.dtpDispatchDateShow1.Name = "dtpDispatchDateShow1";
		System.Windows.Forms.DateTimePicker dateTimePicker16 = this.dtpDispatchDateShow1;
		size = new System.Drawing.Size(110, 21);
		dateTimePicker16.Size = size;
		this.dtpDispatchDateShow1.TabIndex = 80;
		this.lblDispatchStatus.BackColor = System.Drawing.SystemColors.InactiveBorder;
		System.Windows.Forms.TextBox textBox25 = this.lblDispatchStatus;
		location = new System.Drawing.Point(360, 39);
		textBox25.Location = location;
		this.lblDispatchStatus.MaxLength = 250;
		this.lblDispatchStatus.Name = "lblDispatchStatus";
		this.lblDispatchStatus.ReadOnly = true;
		System.Windows.Forms.TextBox textBox26 = this.lblDispatchStatus;
		size = new System.Drawing.Size(110, 21);
		textBox26.Size = size;
		this.lblDispatchStatus.TabIndex = 79;
		this.lblDispatchStatus.Tag = "";
		this.lblDispatchDeliveryMode.BackColor = System.Drawing.SystemColors.InactiveBorder;
		System.Windows.Forms.TextBox textBox27 = this.lblDispatchDeliveryMode;
		location = new System.Drawing.Point(117, 63);
		textBox27.Location = location;
		this.lblDispatchDeliveryMode.MaxLength = 250;
		this.lblDispatchDeliveryMode.Name = "lblDispatchDeliveryMode";
		this.lblDispatchDeliveryMode.ReadOnly = true;
		System.Windows.Forms.TextBox textBox28 = this.lblDispatchDeliveryMode;
		size = new System.Drawing.Size(181, 21);
		textBox28.Size = size;
		this.lblDispatchDeliveryMode.TabIndex = 74;
		this.lblDispatchDeliveryMode.Tag = "";
		this.lblDispatchPerson.BackColor = System.Drawing.SystemColors.InactiveBorder;
		System.Windows.Forms.TextBox textBox29 = this.lblDispatchPerson;
		location = new System.Drawing.Point(117, 39);
		textBox29.Location = location;
		this.lblDispatchPerson.MaxLength = 250;
		this.lblDispatchPerson.Name = "lblDispatchPerson";
		this.lblDispatchPerson.ReadOnly = true;
		System.Windows.Forms.TextBox textBox30 = this.lblDispatchPerson;
		size = new System.Drawing.Size(181, 21);
		textBox30.Size = size;
		this.lblDispatchPerson.TabIndex = 73;
		this.lblDispatchPerson.Tag = "";
		this.lblCarton.AutoSize = true;
		System.Windows.Forms.Label label43 = this.lblCarton;
		location = new System.Drawing.Point(6, 63);
		label43.Location = location;
		this.lblCarton.Name = "lblCarton";
		System.Windows.Forms.Label label44 = this.lblCarton;
		size = new System.Drawing.Size(89, 13);
		label44.Size = size;
		this.lblCarton.TabIndex = 63;
		this.lblCarton.Text = "Delivery Mode";
		this.lblStatus.AutoSize = true;
		System.Windows.Forms.Label label45 = this.lblStatus;
		location = new System.Drawing.Point(307, 41);
		label45.Location = location;
		this.lblStatus.Name = "lblStatus";
		System.Windows.Forms.Label label46 = this.lblStatus;
		size = new System.Drawing.Size(43, 13);
		label46.Size = size;
		this.lblStatus.TabIndex = 60;
		this.lblStatus.Text = "Status";
		this.lblRefNo.AutoSize = true;
		System.Windows.Forms.Label label47 = this.lblRefNo;
		location = new System.Drawing.Point(307, 15);
		label47.Location = location;
		this.lblRefNo.Name = "lblRefNo";
		System.Windows.Forms.Label label48 = this.lblRefNo;
		size = new System.Drawing.Size(39, 13);
		label48.Size = size;
		this.lblRefNo.TabIndex = 54;
		this.lblRefNo.Text = "Ref #";
		System.Windows.Forms.TextBox textBox31 = this.txtDispatchRefNo;
		location = new System.Drawing.Point(360, 15);
		textBox31.Location = location;
		this.txtDispatchRefNo.MaxLength = 250;
		this.txtDispatchRefNo.Name = "txtDispatchRefNo";
		System.Windows.Forms.TextBox textBox32 = this.txtDispatchRefNo;
		size = new System.Drawing.Size(69, 21);
		textBox32.Size = size;
		this.txtDispatchRefNo.TabIndex = 53;
		this.txtDispatchRefNo.Tag = "";
		System.Windows.Forms.Label label49 = this.lblScanProducts;
		location = new System.Drawing.Point(6, 15);
		label49.Location = location;
		this.lblScanProducts.Name = "lblScanProducts";
		System.Windows.Forms.Label label50 = this.lblScanProducts;
		size = new System.Drawing.Size(89, 16);
		label50.Size = size;
		this.lblScanProducts.TabIndex = 50;
		this.lblScanProducts.Text = "Scan Products";
		this.btnDispatchCopy.Image = (System.Drawing.Image)resources.GetObject("btnDispatchCopy.Image");
		System.Windows.Forms.Button button19 = this.btnDispatchCopy;
		location = new System.Drawing.Point(432, 15);
		button19.Location = location;
		this.btnDispatchCopy.Name = "btnDispatchCopy";
		System.Windows.Forms.Button button20 = this.btnDispatchCopy;
		size = new System.Drawing.Size(38, 24);
		button20.Size = size;
		this.btnDispatchCopy.TabIndex = 29;
		this.btnDispatchCopy.Tag = "HideText";
		this.btnDispatchCopy.UseVisualStyleBackColor = true;
		this.lblDispatchBy.AutoSize = true;
		System.Windows.Forms.Label label51 = this.lblDispatchBy;
		location = new System.Drawing.Point(6, 39);
		label51.Location = location;
		this.lblDispatchBy.Name = "lblDispatchBy";
		System.Windows.Forms.Label label52 = this.lblDispatchBy;
		size = new System.Drawing.Size(99, 13);
		label52.Size = size;
		this.lblDispatchBy.TabIndex = 47;
		this.lblDispatchBy.Text = "Dispatch Person";
		this.dtpDispatchDate.AutoSize = true;
		System.Windows.Forms.Label label53 = this.dtpDispatchDate;
		location = new System.Drawing.Point(307, 64);
		label53.Location = location;
		this.dtpDispatchDate.Name = "dtpDispatchDate";
		System.Windows.Forms.Label label54 = this.dtpDispatchDate;
		size = new System.Drawing.Size(34, 13);
		label54.Size = size;
		this.dtpDispatchDate.TabIndex = 32;
		this.dtpDispatchDate.Text = "Date";
		this.TabPgSTRAdjustment.Controls.Add(this.GroupBox17);
		System.Windows.Forms.TabPage tabPgSTRAdjustment = this.TabPgSTRAdjustment;
		location = new System.Drawing.Point(4, 22);
		tabPgSTRAdjustment.Location = location;
		this.TabPgSTRAdjustment.Name = "TabPgSTRAdjustment";
		System.Windows.Forms.TabPage tabPgSTRAdjustment2 = this.TabPgSTRAdjustment;
		margin = new System.Windows.Forms.Padding(3);
		tabPgSTRAdjustment2.Padding = margin;
		System.Windows.Forms.TabPage tabPgSTRAdjustment3 = this.TabPgSTRAdjustment;
		size = new System.Drawing.Size(1121, 530);
		tabPgSTRAdjustment3.Size = size;
		this.TabPgSTRAdjustment.TabIndex = 3;
		this.TabPgSTRAdjustment.Text = "Adjustment/New STR";
		this.TabPgSTRAdjustment.UseVisualStyleBackColor = true;
		this.GroupBox17.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox17.Controls.Add(this.btnShiftQuantity);
		this.GroupBox17.Controls.Add(this.btnSetShop);
		this.GroupBox17.Controls.Add(this.Label1);
		this.GroupBox17.Controls.Add(this.UiCtrlGridBar5);
		this.GroupBox17.Controls.Add(this.grdNewSTR);
		this.GroupBox17.Controls.Add(this.lstReceivingShops);
		this.GroupBox17.Controls.Add(this.Label19);
		this.GroupBox17.Controls.Add(this.grdSTRAdjustment);
		this.GroupBox17.Controls.Add(this.UiCtrlGridBar4);
		this.GroupBox17.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox31 = this.GroupBox17;
		location = new System.Drawing.Point(1, 3);
		groupBox31.Location = location;
		this.GroupBox17.Name = "GroupBox17";
		System.Windows.Forms.GroupBox groupBox32 = this.GroupBox17;
		size = new System.Drawing.Size(1004, 521);
		groupBox32.Size = size;
		this.GroupBox17.TabIndex = 6;
		this.GroupBox17.TabStop = false;
		this.btnShiftQuantity.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button21 = this.btnShiftQuantity;
		location = new System.Drawing.Point(164, 141);
		button21.Location = location;
		this.btnShiftQuantity.Name = "btnShiftQuantity";
		System.Windows.Forms.Button button22 = this.btnShiftQuantity;
		size = new System.Drawing.Size(152, 23);
		button22.Size = size;
		this.btnShiftQuantity.TabIndex = 80;
		this.btnShiftQuantity.Tag = "HideText";
		this.btnShiftQuantity.Text = "Shift Quantity";
		this.btnShiftQuantity.UseVisualStyleBackColor = true;
		this.btnSetShop.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button23 = this.btnSetShop;
		location = new System.Drawing.Point(20, 141);
		button23.Location = location;
		this.btnSetShop.Name = "btnSetShop";
		System.Windows.Forms.Button button24 = this.btnSetShop;
		size = new System.Drawing.Size(138, 23);
		button24.Size = size;
		this.btnSetShop.TabIndex = 79;
		this.btnSetShop.Tag = "HideText";
		this.btnSetShop.Text = "Set Shop";
		this.btnSetShop.UseVisualStyleBackColor = true;
		this.Label1.AutoSize = true;
		this.Label1.Font = new System.Drawing.Font("Verdana", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label55 = this.Label1;
		location = new System.Drawing.Point(324, 37);
		label55.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label56 = this.Label1;
		size = new System.Drawing.Size(159, 16);
		label56.Size = size;
		this.Label1.TabIndex = 61;
		this.Label1.Text = "New STR Grid Control";
		this.grdNewSTR.AllowDelete = Janus.Windows.GridEX.InheritableBoolean.True;
		this.grdNewSTR.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdNewSTR.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grdNewSTR.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdNewSTR.EmptyRows = true;
		this.grdNewSTR.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdNewSTR.GroupByBoxVisible = false;
		this.grdNewSTR.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX7 = this.grdNewSTR;
		location = new System.Drawing.Point(322, 56);
		gridEX7.Location = location;
		this.grdNewSTR.Name = "grdNewSTR";
		this.grdNewSTR.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX8 = this.grdNewSTR;
		size = new System.Drawing.Size(665, 108);
		gridEX8.Size = size;
		this.grdNewSTR.TabIndex = 59;
		this.grdNewSTR.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdNewSTR.Tag = "NotSearchScreen";
		this.grdNewSTR.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.lstReceivingShops.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.lstReceivingShops.FormattingEnabled = true;
		System.Windows.Forms.ListBox listBox = this.lstReceivingShops;
		location = new System.Drawing.Point(19, 32);
		listBox.Location = location;
		this.lstReceivingShops.Name = "lstReceivingShops";
		System.Windows.Forms.ListBox listBox2 = this.lstReceivingShops;
		size = new System.Drawing.Size(297, 106);
		listBox2.Size = size;
		this.lstReceivingShops.TabIndex = 58;
		this.Label19.AutoSize = true;
		this.Label19.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label57 = this.Label19;
		location = new System.Drawing.Point(16, 16);
		label57.Location = location;
		this.Label19.Name = "Label19";
		System.Windows.Forms.Label label58 = this.Label19;
		size = new System.Drawing.Size(101, 13);
		label58.Size = size;
		this.Label19.TabIndex = 57;
		this.Label19.Text = "Receiving Shops";
		this.grdSTRAdjustment.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdSTRAdjustment.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grdSTRAdjustment.EmptyRows = true;
		this.grdSTRAdjustment.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdSTRAdjustment.GroupByBoxVisible = false;
		this.grdSTRAdjustment.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX9 = this.grdSTRAdjustment;
		location = new System.Drawing.Point(5, 208);
		gridEX9.Location = location;
		this.grdSTRAdjustment.Name = "grdSTRAdjustment";
		this.grdSTRAdjustment.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		this.grdSTRAdjustment.ScrollBars = Janus.Windows.GridEX.ScrollBars.Both;
		Janus.Windows.GridEX.GridEX gridEX10 = this.grdSTRAdjustment;
		size = new System.Drawing.Size(993, 307);
		gridEX10.Size = size;
		this.grdSTRAdjustment.TabIndex = 7;
		this.grdSTRAdjustment.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdSTRAdjustment.Tag = "NotSearchScreen";
		this.grdSTRAdjustment.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.TbPagAdjustmentViewer.Controls.Add(this.GroupBox3);
		System.Windows.Forms.TabPage tbPagAdjustmentViewer = this.TbPagAdjustmentViewer;
		location = new System.Drawing.Point(4, 22);
		tbPagAdjustmentViewer.Location = location;
		this.TbPagAdjustmentViewer.Name = "TbPagAdjustmentViewer";
		System.Windows.Forms.TabPage tbPagAdjustmentViewer2 = this.TbPagAdjustmentViewer;
		margin = new System.Windows.Forms.Padding(3);
		tbPagAdjustmentViewer2.Padding = margin;
		System.Windows.Forms.TabPage tbPagAdjustmentViewer3 = this.TbPagAdjustmentViewer;
		size = new System.Drawing.Size(1121, 530);
		tbPagAdjustmentViewer3.Size = size;
		this.TbPagAdjustmentViewer.TabIndex = 4;
		this.TbPagAdjustmentViewer.Text = "Adjustment Viewer";
		this.TbPagAdjustmentViewer.UseVisualStyleBackColor = true;
		this.GroupBox3.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox3.Controls.Add(this.grdAdjustmentViewer);
		this.GroupBox3.Controls.Add(this.UiCtrlGridBar3);
		this.GroupBox3.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox33 = this.GroupBox3;
		location = new System.Drawing.Point(2, -1);
		groupBox33.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox34 = this.GroupBox3;
		size = new System.Drawing.Size(1004, 531);
		groupBox34.Size = size;
		this.GroupBox3.TabIndex = 7;
		this.GroupBox3.TabStop = false;
		this.grdAdjustmentViewer.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAdjustmentViewer.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grdAdjustmentViewer.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAdjustmentViewer.EmptyRows = true;
		this.grdAdjustmentViewer.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdAdjustmentViewer.GroupByBoxVisible = false;
		this.grdAdjustmentViewer.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX11 = this.grdAdjustmentViewer;
		location = new System.Drawing.Point(5, 36);
		gridEX11.Location = location;
		this.grdAdjustmentViewer.Name = "grdAdjustmentViewer";
		this.grdAdjustmentViewer.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		this.grdAdjustmentViewer.ScrollBars = Janus.Windows.GridEX.ScrollBars.Both;
		Janus.Windows.GridEX.GridEX gridEX12 = this.grdAdjustmentViewer;
		size = new System.Drawing.Size(993, 489);
		gridEX12.Size = size;
		this.grdAdjustmentViewer.TabIndex = 7;
		this.grdAdjustmentViewer.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAdjustmentViewer.Tag = "NotSearchScreen";
		this.grdAdjustmentViewer.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.GroupBox2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox2.Controls.Add(this.cmdShowLogisticDetail);
		this.GroupBox2.Controls.Add(this.ddlLogisticPartner);
		this.GroupBox2.Controls.Add(this.lblLogistic);
		this.GroupBox2.Controls.Add(this.lblSTRStatusShow);
		this.GroupBox2.Controls.Add(this.dtpIssueDate);
		this.GroupBox2.Controls.Add(this.lblIssBy);
		this.GroupBox2.Controls.Add(this.lblDeliveryModeInput);
		this.GroupBox2.Controls.Add(this.lblReceiveShop);
		this.GroupBox2.Controls.Add(this.lblSTRNumber);
		this.GroupBox2.Controls.Add(this.lblDipatchShop);
		this.GroupBox2.Controls.Add(this.lblMasterSTRNo);
		this.GroupBox2.Controls.Add(this.btnUpdateDates);
		this.GroupBox2.Controls.Add(this.btnComments);
		this.GroupBox2.Controls.Add(this.grprptCriteria);
		this.GroupBox2.Controls.Add(this.txtComments);
		this.GroupBox2.Controls.Add(this.lblComments);
		this.GroupBox2.Controls.Add(this.lblIssueDate);
		this.GroupBox2.Controls.Add(this.lblIssuedBy);
		this.GroupBox2.Controls.Add(this.lblDeliveryMode);
		this.GroupBox2.Controls.Add(this.lblSTRStatus);
		this.GroupBox2.Controls.Add(this.lblSTRNo);
		this.GroupBox2.Controls.Add(this.lblDispatchShop);
		this.GroupBox2.Controls.Add(this.lblSTRMasterNunber);
		this.GroupBox2.Controls.Add(this.lblReceive);
		this.GroupBox2.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.GroupBox groupBox35 = this.GroupBox2;
		location = new System.Drawing.Point(5, 1);
		groupBox35.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox36 = this.GroupBox2;
		size = new System.Drawing.Size(1120, 115);
		groupBox36.Size = size;
		this.GroupBox2.TabIndex = 17;
		this.GroupBox2.TabStop = false;
		System.Windows.Forms.Button button25 = this.cmdShowLogisticDetail;
		location = new System.Drawing.Point(653, 57);
		button25.Location = location;
		this.cmdShowLogisticDetail.Name = "cmdShowLogisticDetail";
		System.Windows.Forms.Button button26 = this.cmdShowLogisticDetail;
		size = new System.Drawing.Size(40, 23);
		button26.Size = size;
		this.cmdShowLogisticDetail.TabIndex = 81;
		this.cmdShowLogisticDetail.Tag = "";
		this.cmdShowLogisticDetail.Text = "...";
		this.cmdShowLogisticDetail.UseVisualStyleBackColor = true;
		this.ddlLogisticPartner.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ddlLogisticPartner.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox7 = this.ddlLogisticPartner;
		location = new System.Drawing.Point(386, 59);
		comboBox7.Location = location;
		this.ddlLogisticPartner.Name = "ddlLogisticPartner";
		System.Windows.Forms.ComboBox comboBox8 = this.ddlLogisticPartner;
		size = new System.Drawing.Size(261, 21);
		comboBox8.Size = size;
		this.ddlLogisticPartner.TabIndex = 80;
		this.ddlLogisticPartner.Tag = "IsRequired";
		this.lblLogistic.AutoSize = true;
		System.Windows.Forms.Label label59 = this.lblLogistic;
		location = new System.Drawing.Point(291, 62);
		label59.Location = location;
		this.lblLogistic.Name = "lblLogistic";
		System.Windows.Forms.Label label60 = this.lblLogistic;
		size = new System.Drawing.Size(95, 13);
		label60.Size = size;
		this.lblLogistic.TabIndex = 79;
		this.lblLogistic.Text = "Logistic Partner";
		this.lblSTRStatusShow.BackColor = System.Drawing.SystemColors.InactiveBorder;
		System.Windows.Forms.TextBox textBox33 = this.lblSTRStatusShow;
		location = new System.Drawing.Point(386, 11);
		textBox33.Location = location;
		this.lblSTRStatusShow.MaxLength = 250;
		this.lblSTRStatusShow.Name = "lblSTRStatusShow";
		this.lblSTRStatusShow.ReadOnly = true;
		System.Windows.Forms.TextBox textBox34 = this.lblSTRStatusShow;
		size = new System.Drawing.Size(97, 21);
		textBox34.Size = size;
		this.lblSTRStatusShow.TabIndex = 78;
		this.lblSTRStatusShow.Tag = "";
		this.dtpIssueDate.BackColor = System.Drawing.SystemColors.InactiveBorder;
		System.Windows.Forms.TextBox textBox35 = this.dtpIssueDate;
		location = new System.Drawing.Point(569, 34);
		textBox35.Location = location;
		this.dtpIssueDate.MaxLength = 250;
		this.dtpIssueDate.Name = "dtpIssueDate";
		this.dtpIssueDate.ReadOnly = true;
		System.Windows.Forms.TextBox textBox36 = this.dtpIssueDate;
		size = new System.Drawing.Size(129, 21);
		textBox36.Size = size;
		this.dtpIssueDate.TabIndex = 77;
		this.dtpIssueDate.Tag = "";
		this.lblIssBy.BackColor = System.Drawing.SystemColors.InactiveBorder;
		System.Windows.Forms.TextBox textBox37 = this.lblIssBy;
		location = new System.Drawing.Point(569, 11);
		textBox37.Location = location;
		this.lblIssBy.MaxLength = 250;
		this.lblIssBy.Name = "lblIssBy";
		this.lblIssBy.ReadOnly = true;
		System.Windows.Forms.TextBox textBox38 = this.lblIssBy;
		size = new System.Drawing.Size(129, 21);
		textBox38.Size = size;
		this.lblIssBy.TabIndex = 76;
		this.lblIssBy.Tag = "";
		this.lblDeliveryModeInput.BackColor = System.Drawing.SystemColors.InactiveBorder;
		System.Windows.Forms.TextBox textBox39 = this.lblDeliveryModeInput;
		location = new System.Drawing.Point(386, 35);
		textBox39.Location = location;
		this.lblDeliveryModeInput.MaxLength = 250;
		this.lblDeliveryModeInput.Name = "lblDeliveryModeInput";
		this.lblDeliveryModeInput.ReadOnly = true;
		System.Windows.Forms.TextBox textBox40 = this.lblDeliveryModeInput;
		size = new System.Drawing.Size(97, 21);
		textBox40.Size = size;
		this.lblDeliveryModeInput.TabIndex = 75;
		this.lblDeliveryModeInput.Tag = "";
		this.lblReceiveShop.BackColor = System.Drawing.SystemColors.InactiveBorder;
		System.Windows.Forms.TextBox textBox41 = this.lblReceiveShop;
		location = new System.Drawing.Point(98, 59);
		textBox41.Location = location;
		this.lblReceiveShop.MaxLength = 250;
		this.lblReceiveShop.Name = "lblReceiveShop";
		this.lblReceiveShop.ReadOnly = true;
		System.Windows.Forms.TextBox textBox42 = this.lblReceiveShop;
		size = new System.Drawing.Size(178, 21);
		textBox42.Size = size;
		this.lblReceiveShop.TabIndex = 74;
		this.lblReceiveShop.Tag = "";
		this.lblSTRNumber.BackColor = System.Drawing.SystemColors.InactiveBorder;
		System.Windows.Forms.TextBox textBox43 = this.lblSTRNumber;
		location = new System.Drawing.Point(223, 11);
		textBox43.Location = location;
		this.lblSTRNumber.MaxLength = 250;
		this.lblSTRNumber.Name = "lblSTRNumber";
		this.lblSTRNumber.ReadOnly = true;
		System.Windows.Forms.TextBox textBox44 = this.lblSTRNumber;
		size = new System.Drawing.Size(53, 21);
		textBox44.Size = size;
		this.lblSTRNumber.TabIndex = 73;
		this.lblSTRNumber.Tag = "";
		this.lblDipatchShop.BackColor = System.Drawing.SystemColors.InactiveBorder;
		System.Windows.Forms.TextBox textBox45 = this.lblDipatchShop;
		location = new System.Drawing.Point(98, 36);
		textBox45.Location = location;
		this.lblDipatchShop.MaxLength = 250;
		this.lblDipatchShop.Name = "lblDipatchShop";
		this.lblDipatchShop.ReadOnly = true;
		System.Windows.Forms.TextBox textBox46 = this.lblDipatchShop;
		size = new System.Drawing.Size(178, 21);
		textBox46.Size = size;
		this.lblDipatchShop.TabIndex = 72;
		this.lblDipatchShop.Tag = "";
		this.lblMasterSTRNo.BackColor = System.Drawing.SystemColors.InactiveBorder;
		System.Windows.Forms.TextBox textBox47 = this.lblMasterSTRNo;
		location = new System.Drawing.Point(98, 11);
		textBox47.Location = location;
		this.lblMasterSTRNo.MaxLength = 250;
		this.lblMasterSTRNo.Name = "lblMasterSTRNo";
		this.lblMasterSTRNo.ReadOnly = true;
		System.Windows.Forms.TextBox textBox48 = this.lblMasterSTRNo;
		size = new System.Drawing.Size(65, 21);
		textBox48.Size = size;
		this.lblMasterSTRNo.TabIndex = 0;
		this.lblMasterSTRNo.Tag = "";
		System.Windows.Forms.Button button27 = this.btnUpdateDates;
		location = new System.Drawing.Point(374, 82);
		button27.Location = location;
		this.btnUpdateDates.Name = "btnUpdateDates";
		System.Windows.Forms.Button button28 = this.btnUpdateDates;
		size = new System.Drawing.Size(93, 23);
		button28.Size = size;
		this.btnUpdateDates.TabIndex = 69;
		this.btnUpdateDates.Tag = "HideText";
		this.btnUpdateDates.Text = "Update Dates";
		this.btnUpdateDates.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button29 = this.btnComments;
		location = new System.Drawing.Point(284, 82);
		button29.Location = location;
		this.btnComments.Name = "btnComments";
		System.Windows.Forms.Button button30 = this.btnComments;
		size = new System.Drawing.Size(84, 23);
		button30.Size = size;
		this.btnComments.TabIndex = 68;
		this.btnComments.Tag = "HideText";
		this.btnComments.Text = "Comments";
		this.btnComments.UseVisualStyleBackColor = true;
		this.grprptCriteria.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.grprptCriteria.Controls.Add(this.ToolStrip1);
		this.grprptCriteria.Controls.Add(this.chk_3inch);
		this.grprptCriteria.Controls.Add(this.frmReportRetailCostFrame);
		this.grprptCriteria.Controls.Add(this.optBoth);
		this.grprptCriteria.Controls.Add(this.optProductName);
		this.grprptCriteria.Controls.Add(this.optProductCode);
		System.Windows.Forms.GroupBox groupBox37 = this.grprptCriteria;
		location = new System.Drawing.Point(816, 8);
		groupBox37.Location = location;
		this.grprptCriteria.Name = "grprptCriteria";
		System.Windows.Forms.GroupBox groupBox38 = this.grprptCriteria;
		size = new System.Drawing.Size(300, 101);
		groupBox38.Size = size;
		this.grprptCriteria.TabIndex = 32;
		this.grprptCriteria.TabStop = false;
		this.grprptCriteria.Text = "Report Criteria";
		this.ToolStrip1.Dock = System.Windows.Forms.DockStyle.None;
		this.ToolStrip1.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
		this.ToolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[1] { this.btnReports });
		System.Windows.Forms.ToolStrip toolStrip = this.ToolStrip1;
		location = new System.Drawing.Point(174, 56);
		toolStrip.Location = location;
		this.ToolStrip1.Name = "ToolStrip1";
		System.Windows.Forms.ToolStrip toolStrip2 = this.ToolStrip1;
		size = new System.Drawing.Size(61, 39);
		toolStrip2.Size = size;
		this.ToolStrip1.TabIndex = 57;
		this.ToolStrip1.Text = "ToolStrip1";
		this.btnReports.AutoSize = false;
		this.btnReports.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
		this.btnReports.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[15]
		{
			this.btnSTRPrintSKU, this.btnPrintSTR, this.btnSTRPrintSS, this.btnSTRPrintPrice, this.btnSTRDiscount, this.btnSTRPharma, this.btnSTRWithLocationsPrintandscape, this.btnSTRPrintSKULandscape, this.BtnStrPharmaManufacturer, this.btnStrPharmaBatchWise,
			this.btnSTRPharmaDistBatch, this.btnSTRSignedOrderReport, this.BtnSTRDispatchReport, this.btnSTRDisc_Rack, this.btnSTRPickList
		});
		this.btnReports.Image = Candela.My.Resources.Resources.Print_Coupans;
		this.btnReports.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
		this.btnReports.ImageTransparentColor = System.Drawing.Color.Magenta;
		this.btnReports.Name = "btnReports";
		System.Windows.Forms.ToolStripSplitButton toolStripSplitButton = this.btnReports;
		size = new System.Drawing.Size(58, 36);
		toolStripSplitButton.Size = size;
		this.btnReports.Text = "ToolStripSplitButton1";
		this.btnSTRPrintSKU.Image = Candela.My.Resources.Resources.Print_Coupans;
		this.btnSTRPrintSKU.Name = "btnSTRPrintSKU";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem = this.btnSTRPrintSKU;
		size = new System.Drawing.Size(326, 22);
		toolStripMenuItem.Size = size;
		this.btnSTRPrintSKU.Text = "report1";
		this.btnPrintSTR.Image = Candela.My.Resources.Resources.Print_Coupans;
		this.btnPrintSTR.Name = "btnPrintSTR";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem2 = this.btnPrintSTR;
		size = new System.Drawing.Size(326, 22);
		toolStripMenuItem2.Size = size;
		this.btnPrintSTR.Text = "report2";
		this.btnSTRPrintSS.Image = Candela.My.Resources.Resources.Print_Coupans;
		this.btnSTRPrintSS.Name = "btnSTRPrintSS";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem3 = this.btnSTRPrintSS;
		size = new System.Drawing.Size(326, 22);
		toolStripMenuItem3.Size = size;
		this.btnSTRPrintSS.Text = "report3";
		this.btnSTRPrintPrice.Image = Candela.My.Resources.Resources.Print_Coupans;
		this.btnSTRPrintPrice.Name = "btnSTRPrintPrice";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem4 = this.btnSTRPrintPrice;
		size = new System.Drawing.Size(326, 22);
		toolStripMenuItem4.Size = size;
		this.btnSTRPrintPrice.Text = "report4";
		this.btnSTRDiscount.Image = Candela.My.Resources.Resources.Print_Coupans;
		this.btnSTRDiscount.Name = "btnSTRDiscount";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem5 = this.btnSTRDiscount;
		size = new System.Drawing.Size(326, 22);
		toolStripMenuItem5.Size = size;
		this.btnSTRDiscount.Text = "report5";
		this.btnSTRPharma.Image = Candela.My.Resources.Resources.Print_Coupans;
		this.btnSTRPharma.Name = "btnSTRPharma";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem6 = this.btnSTRPharma;
		size = new System.Drawing.Size(326, 22);
		toolStripMenuItem6.Size = size;
		this.btnSTRPharma.Text = "STR (Pharmacy)";
		this.btnSTRWithLocationsPrintandscape.Image = Candela.My.Resources.Resources.Print_Coupans;
		this.btnSTRWithLocationsPrintandscape.Name = "btnSTRWithLocationsPrintandscape";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem7 = this.btnSTRWithLocationsPrintandscape;
		size = new System.Drawing.Size(326, 22);
		toolStripMenuItem7.Size = size;
		this.btnSTRWithLocationsPrintandscape.Text = "Stock Transfer Report With Locations Landscape";
		this.btnSTRPrintSKULandscape.Image = Candela.My.Resources.Resources.Print_Coupans;
		this.btnSTRPrintSKULandscape.Name = "btnSTRPrintSKULandscape";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem8 = this.btnSTRPrintSKULandscape;
		size = new System.Drawing.Size(326, 22);
		toolStripMenuItem8.Size = size;
		this.btnSTRPrintSKULandscape.Text = "Stock Transfer Report Landscape";
		this.BtnStrPharmaManufacturer.Image = Candela.My.Resources.Resources.Print_Coupans;
		this.BtnStrPharmaManufacturer.Name = "BtnStrPharmaManufacturer";
		System.Windows.Forms.ToolStripMenuItem btnStrPharmaManufacturer = this.BtnStrPharmaManufacturer;
		size = new System.Drawing.Size(326, 22);
		btnStrPharmaManufacturer.Size = size;
		this.BtnStrPharmaManufacturer.Text = "STR (Pharma Manufacture)";
		this.btnStrPharmaBatchWise.Image = Candela.My.Resources.Resources.Print_Coupans;
		this.btnStrPharmaBatchWise.Name = "btnStrPharmaBatchWise";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem9 = this.btnStrPharmaBatchWise;
		size = new System.Drawing.Size(326, 22);
		toolStripMenuItem9.Size = size;
		this.btnStrPharmaBatchWise.Text = "STR (Pharma Manufacture Batch Wise)";
		this.btnSTRPharmaDistBatch.Image = Candela.My.Resources.Resources.Print_Coupans;
		this.btnSTRPharmaDistBatch.Name = "btnSTRPharmaDistBatch";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem10 = this.btnSTRPharmaDistBatch;
		size = new System.Drawing.Size(326, 22);
		toolStripMenuItem10.Size = size;
		this.btnSTRPharmaDistBatch.Text = "STR (Pharma Distributor Batch Wise)";
		this.btnSTRSignedOrderReport.Image = Candela.My.Resources.Resources.Print_Coupans;
		this.btnSTRSignedOrderReport.Name = "btnSTRSignedOrderReport";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem11 = this.btnSTRSignedOrderReport;
		size = new System.Drawing.Size(326, 22);
		toolStripMenuItem11.Size = size;
		this.btnSTRSignedOrderReport.Text = "STR (Signed Order Report)";
		this.BtnSTRDispatchReport.Image = Candela.My.Resources.Resources.Print_Coupans;
		this.BtnSTRDispatchReport.Name = "BtnSTRDispatchReport";
		System.Windows.Forms.ToolStripMenuItem btnSTRDispatchReport = this.BtnSTRDispatchReport;
		size = new System.Drawing.Size(326, 22);
		btnSTRDispatchReport.Size = size;
		this.BtnSTRDispatchReport.Text = "STR Dispatch Session Report";
		this.btnSTRDisc_Rack.Image = Candela.My.Resources.Resources.Print_Coupans;
		this.btnSTRDisc_Rack.Name = "btnSTRDisc_Rack";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem12 = this.btnSTRDisc_Rack;
		size = new System.Drawing.Size(326, 22);
		toolStripMenuItem12.Size = size;
		this.btnSTRDisc_Rack.Text = "STR Discount with Rack Information";
		this.btnSTRPickList.Image = Candela.My.Resources.Resources.Print_Coupans;
		this.btnSTRPickList.Name = "btnSTRPickList";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem13 = this.btnSTRPickList;
		size = new System.Drawing.Size(326, 22);
		toolStripMenuItem13.Size = size;
		this.btnSTRPickList.Text = "STR Pick List";
		this.chk_3inch.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox7 = this.chk_3inch;
		location = new System.Drawing.Point(11, 40);
		checkBox7.Location = location;
		this.chk_3inch.Name = "chk_3inch";
		System.Windows.Forms.CheckBox checkBox8 = this.chk_3inch;
		size = new System.Drawing.Size(134, 17);
		checkBox8.Size = size;
		this.chk_3inch.TabIndex = 59;
		this.chk_3inch.Text = "Print 3 Inch Report";
		this.chk_3inch.UseVisualStyleBackColor = true;
		this.frmReportRetailCostFrame.Controls.Add(this.optRetailShow);
		this.frmReportRetailCostFrame.Controls.Add(this.optCostShow);
		System.Windows.Forms.GroupBox groupBox39 = this.frmReportRetailCostFrame;
		location = new System.Drawing.Point(8, 63);
		groupBox39.Location = location;
		this.frmReportRetailCostFrame.Name = "frmReportRetailCostFrame";
		System.Windows.Forms.GroupBox groupBox40 = this.frmReportRetailCostFrame;
		size = new System.Drawing.Size(132, 32);
		groupBox40.Size = size;
		this.frmReportRetailCostFrame.TabIndex = 56;
		this.frmReportRetailCostFrame.TabStop = false;
		this.optRetailShow.AutoSize = true;
		this.optRetailShow.Checked = true;
		System.Windows.Forms.RadioButton radioButton15 = this.optRetailShow;
		location = new System.Drawing.Point(8, 11);
		radioButton15.Location = location;
		this.optRetailShow.Name = "optRetailShow";
		System.Windows.Forms.RadioButton radioButton16 = this.optRetailShow;
		size = new System.Drawing.Size(57, 17);
		radioButton16.Size = size;
		this.optRetailShow.TabIndex = 30;
		this.optRetailShow.TabStop = true;
		this.optRetailShow.Text = "Retail";
		this.optRetailShow.UseVisualStyleBackColor = true;
		this.optCostShow.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton17 = this.optCostShow;
		location = new System.Drawing.Point(77, 11);
		radioButton17.Location = location;
		this.optCostShow.Name = "optCostShow";
		System.Windows.Forms.RadioButton radioButton18 = this.optCostShow;
		size = new System.Drawing.Size(51, 17);
		radioButton18.Size = size;
		this.optCostShow.TabIndex = 31;
		this.optCostShow.Text = "Cost";
		this.optCostShow.UseVisualStyleBackColor = true;
		this.optBoth.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton19 = this.optBoth;
		location = new System.Drawing.Point(215, 14);
		radioButton19.Location = location;
		this.optBoth.Name = "optBoth";
		System.Windows.Forms.RadioButton radioButton20 = this.optBoth;
		size = new System.Drawing.Size(51, 17);
		radioButton20.Size = size;
		this.optBoth.TabIndex = 32;
		this.optBoth.Text = "Both";
		this.optBoth.UseVisualStyleBackColor = true;
		this.optProductName.AutoSize = true;
		this.optProductName.Checked = true;
		System.Windows.Forms.RadioButton radioButton21 = this.optProductName;
		location = new System.Drawing.Point(8, 14);
		radioButton21.Location = location;
		this.optProductName.Name = "optProductName";
		int num = System.Windows.Forms.Screen.PrimaryScreen.Bounds.Width;
		if (num > 1024)
		{
			this.optProductName.Width = 300;
		}
		this.optProductName.TabIndex = 31;
		this.optProductName.TabStop = true;
		this.optProductName.Text = "Prod. Name";
		this.optProductName.UseVisualStyleBackColor = true;
		this.optProductCode.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton22 = this.optProductCode;
		location = new System.Drawing.Point(113, 14);
		radioButton22.Location = location;
		this.optProductCode.Name = "optProductCode";
		System.Windows.Forms.RadioButton radioButton23 = this.optProductCode;
		size = new System.Drawing.Size(89, 17);
		radioButton23.Size = size;
		this.optProductCode.TabIndex = 30;
		this.optProductCode.Text = "Prod. Code";
		this.optProductCode.UseVisualStyleBackColor = true;
		this.txtComments.BackColor = System.Drawing.SystemColors.InactiveBorder;
		System.Windows.Forms.TextBox textBox49 = this.txtComments;
		location = new System.Drawing.Point(98, 83);
		textBox49.Location = location;
		this.txtComments.MaxLength = 250;
		this.txtComments.Multiline = true;
		this.txtComments.Name = "txtComments";
		this.txtComments.ReadOnly = true;
		System.Windows.Forms.TextBox textBox50 = this.txtComments;
		size = new System.Drawing.Size(178, 21);
		textBox50.Size = size;
		this.txtComments.TabIndex = 55;
		this.txtComments.Tag = "";
		this.lblComments.AutoSize = true;
		System.Windows.Forms.Label label61 = this.lblComments;
		location = new System.Drawing.Point(5, 84);
		label61.Location = location;
		this.lblComments.Name = "lblComments";
		System.Windows.Forms.Label label62 = this.lblComments;
		size = new System.Drawing.Size(69, 13);
		label62.Size = size;
		this.lblComments.TabIndex = 56;
		this.lblComments.Text = "Comments";
		this.lblIssueDate.AutoSize = true;
		System.Windows.Forms.Label label63 = this.lblIssueDate;
		location = new System.Drawing.Point(487, 36);
		label63.Location = location;
		this.lblIssueDate.Name = "lblIssueDate";
		System.Windows.Forms.Label label64 = this.lblIssueDate;
		size = new System.Drawing.Size(76, 13);
		label64.Size = size;
		this.lblIssueDate.TabIndex = 61;
		this.lblIssueDate.Text = "Issued Date";
		this.lblIssuedBy.AutoSize = true;
		System.Windows.Forms.Label label65 = this.lblIssuedBy;
		location = new System.Drawing.Point(500, 11);
		label65.Location = location;
		this.lblIssuedBy.Name = "lblIssuedBy";
		System.Windows.Forms.Label label66 = this.lblIssuedBy;
		size = new System.Drawing.Size(64, 13);
		label66.Size = size;
		this.lblIssuedBy.TabIndex = 59;
		this.lblIssuedBy.Text = "Issued By";
		this.lblDeliveryMode.AutoSize = true;
		System.Windows.Forms.Label label67 = this.lblDeliveryMode;
		location = new System.Drawing.Point(293, 36);
		label67.Location = location;
		this.lblDeliveryMode.Name = "lblDeliveryMode";
		System.Windows.Forms.Label label68 = this.lblDeliveryMode;
		size = new System.Drawing.Size(89, 13);
		label68.Size = size;
		this.lblDeliveryMode.TabIndex = 47;
		this.lblDeliveryMode.Text = "Delivery Mode";
		this.lblSTRStatus.AutoSize = true;
		System.Windows.Forms.Label label69 = this.lblSTRStatus;
		location = new System.Drawing.Point(310, 11);
		label69.Location = location;
		this.lblSTRStatus.Name = "lblSTRStatus";
		System.Windows.Forms.Label label70 = this.lblSTRStatus;
		size = new System.Drawing.Size(70, 13);
		label70.Size = size;
		this.lblSTRStatus.TabIndex = 45;
		this.lblSTRStatus.Text = "STR Status";
		this.lblSTRNo.AutoSize = true;
		System.Windows.Forms.Label label71 = this.lblSTRNo;
		location = new System.Drawing.Point(174, 11);
		label71.Location = location;
		this.lblSTRNo.Name = "lblSTRNo";
		System.Windows.Forms.Label label72 = this.lblSTRNo;
		size = new System.Drawing.Size(43, 13);
		label72.Size = size;
		this.lblSTRNo.TabIndex = 43;
		this.lblSTRNo.Text = "STR #";
		this.lblDispatchShop.AutoSize = true;
		System.Windows.Forms.Label label73 = this.lblDispatchShop;
		location = new System.Drawing.Point(5, 36);
		label73.Location = location;
		this.lblDispatchShop.Name = "lblDispatchShop";
		System.Windows.Forms.Label label74 = this.lblDispatchShop;
		size = new System.Drawing.Size(89, 13);
		label74.Size = size;
		this.lblDispatchShop.TabIndex = 12;
		this.lblDispatchShop.Text = "Dispatch Shop";
		this.lblSTRMasterNunber.AutoSize = true;
		System.Windows.Forms.Label label75 = this.lblSTRMasterNunber;
		location = new System.Drawing.Point(5, 11);
		label75.Location = location;
		this.lblSTRMasterNunber.Name = "lblSTRMasterNunber";
		System.Windows.Forms.Label label76 = this.lblSTRMasterNunber;
		size = new System.Drawing.Size(85, 13);
		label76.Size = size;
		this.lblSTRMasterNunber.TabIndex = 41;
		this.lblSTRMasterNunber.Text = "STR Master #";
		this.lblReceive.AutoSize = true;
		System.Windows.Forms.Label label77 = this.lblReceive;
		location = new System.Drawing.Point(5, 59);
		label77.Location = location;
		this.lblReceive.Name = "lblReceive";
		System.Windows.Forms.Label label78 = this.lblReceive;
		size = new System.Drawing.Size(85, 13);
		label78.Size = size;
		this.lblReceive.TabIndex = 38;
		this.lblReceive.Text = "Receive Shop";
		this.Panel1.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.Panel1.Controls.Add(this.btnExit);
		this.Panel1.Controls.Add(this.btnFirst);
		this.Panel1.Controls.Add(this.btnCancel);
		this.Panel1.Controls.Add(this.btnPrevious);
		this.Panel1.Controls.Add(this.btnDelete);
		this.Panel1.Controls.Add(this.btnNext);
		this.Panel1.Controls.Add(this.btnUpdate);
		this.Panel1.Controls.Add(this.btnLast);
		this.Panel1.Controls.Add(this.btnSave);
		this.Panel1.Controls.Add(this.btnNew);
		System.Windows.Forms.Panel panel3 = this.Panel1;
		location = new System.Drawing.Point(3, 680);
		panel3.Location = location;
		System.Windows.Forms.Panel panel4 = this.Panel1;
		margin = new System.Windows.Forms.Padding(0);
		panel4.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel5 = this.Panel1;
		size = new System.Drawing.Size(1130, 52);
		panel5.Size = size;
		this.Panel1.TabIndex = 20;
		this.btnExit.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button31 = this.btnExit;
		location = new System.Drawing.Point(1077, 0);
		button31.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button32 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button32.Size = size;
		this.btnExit.TabIndex = 5;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button33 = this.btnFirst;
		location = new System.Drawing.Point(12, 0);
		button33.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button34 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button34.Size = size;
		this.btnFirst.TabIndex = 8;
		this.btnFirst.TabStop = false;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		this.btnCancel.Anchor = System.Windows.Forms.AnchorStyles.Top;
		System.Windows.Forms.Button button35 = this.btnCancel;
		location = new System.Drawing.Point(621, 0);
		button35.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button36 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button36.Size = size;
		this.btnCancel.TabIndex = 3;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button37 = this.btnPrevious;
		location = new System.Drawing.Point(66, 0);
		button37.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button38 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button38.Size = size;
		this.btnPrevious.TabIndex = 7;
		this.btnPrevious.TabStop = false;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		this.btnDelete.Anchor = System.Windows.Forms.AnchorStyles.Top;
		System.Windows.Forms.Button button39 = this.btnDelete;
		location = new System.Drawing.Point(567, 0);
		button39.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button40 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button40.Size = size;
		this.btnDelete.TabIndex = 2;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button41 = this.btnNext;
		location = new System.Drawing.Point(120, 0);
		button41.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button42 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button42.Size = size;
		this.btnNext.TabIndex = 6;
		this.btnNext.TabStop = false;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		this.btnUpdate.Anchor = System.Windows.Forms.AnchorStyles.Top;
		System.Windows.Forms.Button button43 = this.btnUpdate;
		location = new System.Drawing.Point(513, 0);
		button43.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button44 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button44.Size = size;
		this.btnUpdate.TabIndex = 1;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button45 = this.btnLast;
		location = new System.Drawing.Point(174, 0);
		button45.Location = location;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button46 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button46.Size = size;
		this.btnLast.TabIndex = 5;
		this.btnLast.TabStop = false;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		this.btnSave.Anchor = System.Windows.Forms.AnchorStyles.Top;
		System.Windows.Forms.Button button47 = this.btnSave;
		location = new System.Drawing.Point(459, 0);
		button47.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button48 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button48.Size = size;
		this.btnSave.TabIndex = 0;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		this.btnNew.Anchor = System.Windows.Forms.AnchorStyles.Top;
		System.Windows.Forms.Button button49 = this.btnNew;
		location = new System.Drawing.Point(405, 0);
		button49.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button50 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button50.Size = size;
		this.btnNew.TabIndex = 4;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		this.UiCtrlGridBar1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(9, 13);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(904, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 6;
		this.UiCtrlGridBar1.TabStop = false;
		this.UiCtrlGridBar2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		Candela.uiCtrlGridBar uiCtrlGridBar4 = this.UiCtrlGridBar2;
		location = new System.Drawing.Point(4, 10);
		uiCtrlGridBar4.Location = location;
		this.UiCtrlGridBar2.MyGrid = this.grdDispatchReceipt;
		this.UiCtrlGridBar2.Name = "UiCtrlGridBar2";
		Candela.uiCtrlGridBar uiCtrlGridBar5 = this.UiCtrlGridBar2;
		size = new System.Drawing.Size(999, 25);
		uiCtrlGridBar5.Size = size;
		this.UiCtrlGridBar2.TabIndex = 6;
		this.UiCtrlGridBar2.TabStop = false;
		this.SessionControl.Action = null;
		this.SessionControl.DispatchProducts = null;
		Candela.uiCtrlSessions sessionControl = this.SessionControl;
		location = new System.Drawing.Point(2, 17);
		sessionControl.Location = location;
		this.SessionControl.Name = "SessionControl";
		this.SessionControl.PhysicalInvChecks = null;
		this.SessionControl.ResetPhysical = false;
		Candela.uiCtrlSessions sessionControl2 = this.SessionControl;
		size = new System.Drawing.Size(171, 29);
		sessionControl2.Size = size;
		this.SessionControl.STRAction = null;
		this.SessionControl.SupplierInvoice = null;
		this.SessionControl.TabIndex = 86;
		this.SessionControl.TblUpdates = null;
		this.SessionControl.UseFor = "Process STR";
		this.txtReceiveProducts.AllowHold = false;
		this.txtReceiveProducts.AllowiWeightBarCodeScanning = false;
		this.txtReceiveProducts.ApplyLineItemFilter = false;
		this.txtReceiveProducts.BarcodeType = "";
		this.txtReceiveProducts.batchNo = "";
		this.txtReceiveProducts.ClearAfterSelection = true;
		this.txtReceiveProducts.CombinitionCode = "";
		this.txtReceiveProducts.CombinitionID = 0;
		this.txtReceiveProducts.CombinitionName = "";
		this.txtReceiveProducts.CompleteLengthWhenEmpty = true;
		this.txtReceiveProducts.ConFactor = 1.0;
		this.txtReceiveProducts.CostPrice = 0.0;
		this.txtReceiveProducts.CustomerBarCodeEnabled = false;
		this.txtReceiveProducts.EditMask = null;
		this.txtReceiveProducts.EnableMissedSale = false;
		this.txtReceiveProducts.EnableProductCodeSecurity = false;
		this.txtReceiveProducts.FilterByLineItemCombo = null;
		this.txtReceiveProducts.HSCode = "";
		this.txtReceiveProducts.IsLoyaltyClubItem = false;
		this.txtReceiveProducts.IsNestedBarcode = false;
		this.txtReceiveProducts.IsNewRecord = false;
		this.txtReceiveProducts.IsOneLoadLineItem = false;
		this.txtReceiveProducts.IsWeightedBarcode = false;
		this.txtReceiveProducts.KeepFocus = true;
		this.txtReceiveProducts.LastKeyPressed = System.Windows.Forms.Keys.None;
		this.txtReceiveProducts.LastSelectedLineItem = null;
		this.txtReceiveProducts.LineItemID = 0;
		this.txtReceiveProducts.LineItemName = "";
		Candela.uiCtrlProductCode obj = this.txtReceiveProducts;
		location = new System.Drawing.Point(100, 15);
		obj.Location = location;
		this.txtReceiveProducts.Name = "txtReceiveProducts";
		this.txtReceiveProducts.NestedBarcodeID = 0L;
		this.txtReceiveProducts.NestedBarcodePackQty = 0.0;
		this.txtReceiveProducts.NewMode = false;
		this.txtReceiveProducts.NotForDiscount = false;
		this.txtReceiveProducts.Price = 0.0;
		this.txtReceiveProducts.ProdControl = null;
		this.txtReceiveProducts.ProductCode = "";
		this.txtReceiveProducts.ProductCombinitionID = 0;
		this.txtReceiveProducts.ProductHelpKey = System.Windows.Forms.Keys.None;
		this.txtReceiveProducts.ProductHelpKeyWithAllLineItems = System.Windows.Forms.Keys.None;
		this.txtReceiveProducts.ProductHelpKeyWithAttributes = System.Windows.Forms.Keys.None;
		this.txtReceiveProducts.ProductID = 0;
		this.txtReceiveProducts.ProductItemID = 0;
		this.txtReceiveProducts.ProductTemplateKey = System.Windows.Forms.Keys.None;
		this.txtReceiveProducts.Remarks = "";
		this.txtReceiveProducts.RFIDProduct = false;
		this.txtReceiveProducts.RFIDScanned = true;
		this.txtReceiveProducts.RFIDWhere = false;
		this.txtReceiveProducts.RRP = 0.0;
		this.txtReceiveProducts.ScanningMode = Candela.uiCtrlProductCode.BarCodeStyles.StandardBarCode;
		this.txtReceiveProducts.SessionQty = 0.0;
		Candela.uiCtrlProductCode obj2 = this.txtReceiveProducts;
		size = new System.Drawing.Size(164, 21);
		obj2.Size = size;
		this.txtReceiveProducts.SizeCode = "";
		this.txtReceiveProducts.SizeID = 0;
		this.txtReceiveProducts.SizeName = "";
		this.txtReceiveProducts.SKUHelpKey = System.Windows.Forms.Keys.F1;
		this.txtReceiveProducts.SKUHelpKeyWithNestedBarcodes = System.Windows.Forms.Keys.None;
		this.txtReceiveProducts.SKUHelpKeyWithPackQty = System.Windows.Forms.Keys.None;
		this.txtReceiveProducts.SKUShopWiseHelpKey = System.Windows.Forms.Keys.F5;
		this.txtReceiveProducts.SKUShopWiseHelpKeyWithQty = System.Windows.Forms.Keys.None;
		this.txtReceiveProducts.Stock = 0.0;
		this.txtReceiveProducts.SupplierID = "";
		this.txtReceiveProducts.TabIndex = 35;
		this.txtReceiveProducts.Tag = "IsRequired";
		this.txtReceiveProducts.Tax_at_Retail_Price = false;
		this.txtReceiveProducts.Unit = "";
		this.txtReceiveProducts.UsingForSessions = false;
		this.txtReceiveProducts.VAT = 0.0;
		this.txtReceiveProducts.VatType = "";
		this.txtReceiveProducts.VatValue = 0.0;
		this.txtReceiveProducts.WhichKeyPressed = System.Windows.Forms.Keys.None;
		this.txtDispatchedProducts.AllowHold = false;
		this.txtDispatchedProducts.AllowiWeightBarCodeScanning = false;
		this.txtDispatchedProducts.ApplyLineItemFilter = false;
		this.txtDispatchedProducts.BarcodeType = "";
		this.txtDispatchedProducts.batchNo = "";
		this.txtDispatchedProducts.ClearAfterSelection = true;
		this.txtDispatchedProducts.CombinitionCode = "";
		this.txtDispatchedProducts.CombinitionID = 0;
		this.txtDispatchedProducts.CombinitionName = "";
		this.txtDispatchedProducts.CompleteLengthWhenEmpty = true;
		this.txtDispatchedProducts.ConFactor = 1.0;
		this.txtDispatchedProducts.CostPrice = 0.0;
		this.txtDispatchedProducts.CustomerBarCodeEnabled = false;
		this.txtDispatchedProducts.EditMask = null;
		this.txtDispatchedProducts.EnableMissedSale = false;
		this.txtDispatchedProducts.EnableProductCodeSecurity = false;
		this.txtDispatchedProducts.FilterByLineItemCombo = null;
		this.txtDispatchedProducts.HSCode = "";
		this.txtDispatchedProducts.IsLoyaltyClubItem = false;
		this.txtDispatchedProducts.IsNestedBarcode = false;
		this.txtDispatchedProducts.IsNewRecord = false;
		this.txtDispatchedProducts.IsOneLoadLineItem = false;
		this.txtDispatchedProducts.IsWeightedBarcode = false;
		this.txtDispatchedProducts.KeepFocus = true;
		this.txtDispatchedProducts.LastKeyPressed = System.Windows.Forms.Keys.None;
		this.txtDispatchedProducts.LastSelectedLineItem = null;
		this.txtDispatchedProducts.LineItemID = 0;
		this.txtDispatchedProducts.LineItemName = "";
		Candela.uiCtrlProductCode obj3 = this.txtDispatchedProducts;
		location = new System.Drawing.Point(117, 15);
		obj3.Location = location;
		this.txtDispatchedProducts.Name = "txtDispatchedProducts";
		this.txtDispatchedProducts.NestedBarcodeID = 0L;
		this.txtDispatchedProducts.NestedBarcodePackQty = 0.0;
		this.txtDispatchedProducts.NewMode = false;
		this.txtDispatchedProducts.NotForDiscount = false;
		this.txtDispatchedProducts.Price = 0.0;
		this.txtDispatchedProducts.ProdControl = null;
		this.txtDispatchedProducts.ProductCode = "";
		this.txtDispatchedProducts.ProductCombinitionID = 0;
		this.txtDispatchedProducts.ProductHelpKey = System.Windows.Forms.Keys.None;
		this.txtDispatchedProducts.ProductHelpKeyWithAllLineItems = System.Windows.Forms.Keys.None;
		this.txtDispatchedProducts.ProductHelpKeyWithAttributes = System.Windows.Forms.Keys.None;
		this.txtDispatchedProducts.ProductID = 0;
		this.txtDispatchedProducts.ProductItemID = 0;
		this.txtDispatchedProducts.ProductTemplateKey = System.Windows.Forms.Keys.None;
		this.txtDispatchedProducts.Remarks = "";
		this.txtDispatchedProducts.RFIDProduct = false;
		this.txtDispatchedProducts.RFIDScanned = true;
		this.txtDispatchedProducts.RFIDWhere = false;
		this.txtDispatchedProducts.RRP = 0.0;
		this.txtDispatchedProducts.ScanningMode = Candela.uiCtrlProductCode.BarCodeStyles.StandardBarCode;
		this.txtDispatchedProducts.SessionQty = 0.0;
		Candela.uiCtrlProductCode obj4 = this.txtDispatchedProducts;
		size = new System.Drawing.Size(181, 21);
		obj4.Size = size;
		this.txtDispatchedProducts.SizeCode = "";
		this.txtDispatchedProducts.SizeID = 0;
		this.txtDispatchedProducts.SizeName = "";
		this.txtDispatchedProducts.SKUHelpKey = System.Windows.Forms.Keys.F1;
		this.txtDispatchedProducts.SKUHelpKeyWithNestedBarcodes = System.Windows.Forms.Keys.None;
		this.txtDispatchedProducts.SKUHelpKeyWithPackQty = System.Windows.Forms.Keys.None;
		this.txtDispatchedProducts.SKUShopWiseHelpKey = System.Windows.Forms.Keys.F5;
		this.txtDispatchedProducts.SKUShopWiseHelpKeyWithQty = System.Windows.Forms.Keys.None;
		this.txtDispatchedProducts.Stock = 0.0;
		this.txtDispatchedProducts.SupplierID = "";
		this.txtDispatchedProducts.TabIndex = 35;
		this.txtDispatchedProducts.Tag = "IsRequired";
		this.txtDispatchedProducts.Tax_at_Retail_Price = false;
		this.txtDispatchedProducts.Unit = "";
		this.txtDispatchedProducts.UsingForSessions = false;
		this.txtDispatchedProducts.VAT = 0.0;
		this.txtDispatchedProducts.VatType = "";
		this.txtDispatchedProducts.VatValue = 0.0;
		this.txtDispatchedProducts.WhichKeyPressed = System.Windows.Forms.Keys.None;
		this.UiCtrlGridBar5.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		Candela.uiCtrlGridBar uiCtrlGridBar6 = this.UiCtrlGridBar5;
		location = new System.Drawing.Point(322, 11);
		uiCtrlGridBar6.Location = location;
		this.UiCtrlGridBar5.MyGrid = this.grdNewSTR;
		this.UiCtrlGridBar5.Name = "UiCtrlGridBar5";
		Candela.uiCtrlGridBar uiCtrlGridBar7 = this.UiCtrlGridBar5;
		size = new System.Drawing.Size(665, 25);
		uiCtrlGridBar7.Size = size;
		this.UiCtrlGridBar5.TabIndex = 60;
		this.UiCtrlGridBar5.TabStop = false;
		this.UiCtrlGridBar4.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		Candela.uiCtrlGridBar uiCtrlGridBar8 = this.UiCtrlGridBar4;
		location = new System.Drawing.Point(6, 177);
		uiCtrlGridBar8.Location = location;
		this.UiCtrlGridBar4.MyGrid = this.grdSTRAdjustment;
		this.UiCtrlGridBar4.Name = "UiCtrlGridBar4";
		Candela.uiCtrlGridBar uiCtrlGridBar9 = this.UiCtrlGridBar4;
		size = new System.Drawing.Size(989, 25);
		uiCtrlGridBar9.Size = size;
		this.UiCtrlGridBar4.TabIndex = 6;
		this.UiCtrlGridBar4.TabStop = false;
		this.UiCtrlGridBar3.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		Candela.uiCtrlGridBar uiCtrlGridBar10 = this.UiCtrlGridBar3;
		location = new System.Drawing.Point(2, 9);
		uiCtrlGridBar10.Location = location;
		this.UiCtrlGridBar3.MyGrid = this.grdAdjustmentViewer;
		this.UiCtrlGridBar3.Name = "UiCtrlGridBar3";
		Candela.uiCtrlGridBar uiCtrlGridBar11 = this.UiCtrlGridBar3;
		size = new System.Drawing.Size(995, 25);
		uiCtrlGridBar11.Size = size;
		this.UiCtrlGridBar3.TabIndex = 6;
		this.UiCtrlGridBar3.TabStop = false;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1130, 733);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.Panel2);
		this.KeyPreview = true;
		this.Name = "frmSTRProcess_1";
		this.Text = " ";
		this.Panel2.ResumeLayout(false);
		this.TabSTRProcess.ResumeLayout(false);
		this.TabPgSTRViewer.ResumeLayout(false);
		this.grdResult.ResumeLayout(false);
		this.grpDates.ResumeLayout(false);
		this.grpDates.PerformLayout();
		this.grpShowValues.ResumeLayout(false);
		this.grpShowValues.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.GroupBox1.ResumeLayout(false);
		this.grpFilterGrid.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.txtTop).EndInit();
		this.grpFilterDateRange.ResumeLayout(false);
		this.grpFilterDateRange.PerformLayout();
		this.grpMasterNo.ResumeLayout(false);
		this.grpMasterNo.PerformLayout();
		this.grpActivityType.ResumeLayout(false);
		this.grpActivityType.PerformLayout();
		this.TabPgSTRReceiver.ResumeLayout(false);
		this.GroupBox7.ResumeLayout(false);
		this.grpLogisticDetail.ResumeLayout(false);
		this.grpLogisticDetail.PerformLayout();
		this.grpCartoonsDetail.ResumeLayout(false);
		this.grpCartoonsDetail.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.grdCartoons).EndInit();
		((System.ComponentModel.ISupportInitialize)this.grdDispatchReceipt).EndInit();
		this.GroupBox8.ResumeLayout(false);
		this.GroupBox8.PerformLayout();
		this.GroupBox11.ResumeLayout(false);
		this.grpReceive.ResumeLayout(false);
		this.grpReceive.PerformLayout();
		this.grpDispatch.ResumeLayout(false);
		this.grpDispatch.PerformLayout();
		this.TabPgSTRAdjustment.ResumeLayout(false);
		this.GroupBox17.ResumeLayout(false);
		this.GroupBox17.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.grdNewSTR).EndInit();
		((System.ComponentModel.ISupportInitialize)this.grdSTRAdjustment).EndInit();
		this.TbPagAdjustmentViewer.ResumeLayout(false);
		this.GroupBox3.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAdjustmentViewer).EndInit();
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox2.PerformLayout();
		this.grprptCriteria.ResumeLayout(false);
		this.grprptCriteria.PerformLayout();
		this.ToolStrip1.ResumeLayout(false);
		this.ToolStrip1.PerformLayout();
		this.frmReportRetailCostFrame.ResumeLayout(false);
		this.frmReportRetailCostFrame.PerformLayout();
		this.Panel1.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	public void SetButtonImages()
	{
	}

	void IGeneral.SetButtonImages()
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetButtonImages
		this.SetButtonImages();
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			grdAllRecords.RootTable.Columns[0].FormatString = "";
			grdAllRecords.RootTable.Columns[1].FormatString = "";
			grdAllRecords.RootTable.Columns[2].FormatString = "";
			grdAllRecords.RootTable.Columns[3].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0.", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[3].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0.", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[4].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0.", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[4].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0.", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[5].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[5].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[6].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[6].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[7].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0.", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[7].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0.", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[8].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[8].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[9].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[9].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[21].FormatString = "";
			grdAllRecords.RootTable.Columns[24].FormatString = "";
			grdAllRecords.RootTable.Columns[10].FormatString = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(global::Utility.Utility.gstrDisplayDateFormat, " hh:mm:ss tt"));
			grdAllRecords.RootTable.Columns[22].FormatString = "";
			grdAllRecords.RootTable.Columns[11].FormatString = "dd-MMM-yyy";
			grdAllRecords.RootTable.Columns[12].FormatString = "";
			grdAllRecords.RootTable.Columns[13].FormatString = "";
			grdAllRecords.RootTable.Columns[15].FormatString = "";
			grdAllRecords.RootTable.Columns[14].FormatString = "";
			grdAllRecords.RootTable.Columns[16].FormatString = "dd-MMM-yyy";
			grdAllRecords.RootTable.Columns[17].FormatString = "";
			grdAllRecords.RootTable.Columns[18].FormatString = "";
			grdAllRecords.RootTable.Columns[20].FormatString = "";
			grdAllRecords.RootTable.Columns[19].FormatString = "";
			grdAllRecords.RootTable.Columns[27].FormatString = "";
			grdAllRecords.RootTable.Columns[23].FormatString = "";
			grdAllRecords.RootTable.Columns[25].FormatString = "";
			grdAllRecords.RootTable.Columns[26].FormatString = "";
			grdAllRecords.RootTable.Columns[0].Caption = "STR ID";
			grdAllRecords.RootTable.Columns[1].Caption = "Master STR";
			grdAllRecords.RootTable.Columns[2].Caption = "STR #";
			grdAllRecords.RootTable.Columns[3].Caption = "Ord. Qty";
			grdAllRecords.RootTable.Columns[4].Caption = "Disp. Qty";
			grdAllRecords.RootTable.Columns[5].Caption = "Disp. Value";
			grdAllRecords.RootTable.Columns[6].Caption = "Disp. CostValue";
			grdAllRecords.RootTable.Columns[7].Caption = "Rcvd. Qty";
			grdAllRecords.RootTable.Columns[8].Caption = "Rcvd. Value";
			grdAllRecords.RootTable.Columns[9].Caption = "Rcvd CostValue";
			grdAllRecords.RootTable.Columns[21].Caption = "STR Status";
			grdAllRecords.RootTable.Columns[24].Caption = "User Name";
			grdAllRecords.RootTable.Columns[10].Caption = "Issue Date";
			grdAllRecords.RootTable.Columns[22].Caption = "STR Mode";
			grdAllRecords.RootTable.Columns[11].Caption = "Dispatch Date";
			grdAllRecords.RootTable.Columns[12].Caption = "Disp. ShopID";
			grdAllRecords.RootTable.Columns[13].Caption = "Dispatch Shop";
			grdAllRecords.RootTable.Columns[15].Caption = "Dispatch By";
			grdAllRecords.RootTable.Columns[14].Caption = "Dispatch Status";
			grdAllRecords.RootTable.Columns[16].Caption = "Receive Date";
			grdAllRecords.RootTable.Columns[17].Caption = "Receive ShopID";
			grdAllRecords.RootTable.Columns[18].Caption = "Receive Shop ";
			grdAllRecords.RootTable.Columns[20].Caption = "Receive By";
			grdAllRecords.RootTable.Columns[19].Caption = "Receive Status";
			grdAllRecords.RootTable.Columns[27].Caption = "Media";
			grdAllRecords.RootTable.Columns[23].Caption = "Dispatch Mode";
			grdAllRecords.RootTable.Columns[25].Caption = "Ref. #";
			grdAllRecords.RootTable.Columns[26].Caption = "Comments";
			grdAllRecords.RootTable.Columns[23].Visible = false;
			grdAllRecords.RootTable.Columns[22].Visible = false;
			grdAllRecords.RootTable.Columns[0].Visible = false;
			grdAllRecords.RootTable.Columns[12].Visible = false;
			grdAllRecords.RootTable.Columns[17].Visible = false;
			grdAllRecords.RootTable.Columns[3].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[4].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[5].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[6].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[7].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[8].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[9].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[0].CellStyle.BackColor = strSTRColumns;
			grdAllRecords.RootTable.Columns[1].CellStyle.BackColor = strSTRColumns;
			grdAllRecords.RootTable.Columns[2].CellStyle.BackColor = strSTRColumns;
			grdAllRecords.RootTable.Columns[3].CellStyle.BackColor = strSTRColumns;
			grdAllRecords.RootTable.Columns[4].CellStyle.BackColor = strColorDispatchColumns;
			grdAllRecords.RootTable.Columns[5].CellStyle.BackColor = strColorDispatchColumns;
			grdAllRecords.RootTable.Columns[6].CellStyle.BackColor = strColorDispatchColumns;
			grdAllRecords.RootTable.Columns[7].CellStyle.BackColor = strColorReceiviedColumns;
			grdAllRecords.RootTable.Columns[8].CellStyle.BackColor = strColorReceiviedColumns;
			grdAllRecords.RootTable.Columns[9].CellStyle.BackColor = strColorReceiviedColumns;
			grdAllRecords.RootTable.Columns[21].CellStyle.BackColor = strSTRColumns;
			grdAllRecords.RootTable.Columns[24].CellStyle.BackColor = strSTRColumns;
			grdAllRecords.RootTable.Columns[10].CellStyle.BackColor = strSTRColumns;
			grdAllRecords.RootTable.Columns[22].CellStyle.BackColor = strSTRColumns;
			grdAllRecords.RootTable.Columns[11].CellStyle.BackColor = strColorDispatchColumns;
			grdAllRecords.RootTable.Columns[12].CellStyle.BackColor = strColorDispatchColumns;
			grdAllRecords.RootTable.Columns[13].CellStyle.BackColor = strColorDispatchColumns;
			grdAllRecords.RootTable.Columns[15].CellStyle.BackColor = strColorDispatchColumns;
			grdAllRecords.RootTable.Columns[14].CellStyle.BackColor = strColorDispatchColumns;
			grdAllRecords.RootTable.Columns[16].CellStyle.BackColor = strColorReceiviedColumns;
			grdAllRecords.RootTable.Columns[17].CellStyle.BackColor = strColorReceiviedColumns;
			grdAllRecords.RootTable.Columns[18].CellStyle.BackColor = strColorReceiviedColumns;
			grdAllRecords.RootTable.Columns[20].CellStyle.BackColor = strColorReceiviedColumns;
			grdAllRecords.RootTable.Columns[19].CellStyle.BackColor = strColorReceiviedColumns;
			grdAllRecords.RootTable.Columns[27].CellStyle.BackColor = strColorReceiviedColumns;
			grdAllRecords.RootTable.Columns[23].CellStyle.BackColor = strColorDispatchColumns;
			grdAllRecords.RootTable.Columns[25].CellStyle.BackColor = strSTRColumns;
			grdAllRecords.RootTable.Columns[26].CellStyle.BackColor = strSTRColumns;
			grdAllRecords.GridLineColor = Color.Black;
			grdAllRecords.GridLineStyle = GridLineStyle.Solid;
			if (ModUtlVariables.gObjUserInfo.IsCostUser)
			{
				grdAllRecords.RootTable.Columns[6].Visible = true;
				grdAllRecords.RootTable.Columns[9].Visible = true;
			}
			else
			{
				grdAllRecords.RootTable.Columns[6].Visible = false;
				grdAllRecords.RootTable.Columns[9].Visible = false;
			}
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, grdAllRecords.Name, grdAllRecords);
			grdAllRecords.RootTable.Columns[28].FormatString = "hh:mm:ss tt";
			grdAllRecords.RootTable.Columns[29].FormatString = "hh:mm:ss tt";
			grdAllRecords.RootTable.Columns[30].FormatString = "hh:mm:ss tt";
			grdAllRecords.RootTable.Columns[28].Position = 11;
			grdAllRecords.RootTable.Columns[29].Position = 13;
			grdAllRecords.RootTable.Columns[30].Position = 19;
			grdAllRecords.RootTable.Columns[28].Caption = "Issued Time";
			grdAllRecords.RootTable.Columns[29].Caption = "Dispatched Time";
			grdAllRecords.RootTable.Columns[30].Caption = "Received Time";
			grdAllRecords.RootTable.Columns[28].CellStyle.BackColor = strSTRColumns;
			grdAllRecords.RootTable.Columns[29].CellStyle.BackColor = strColorDispatchColumns;
			grdAllRecords.RootTable.Columns[30].CellStyle.BackColor = strColorReceiviedColumns;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	void IGeneral.ApplyGridSettings(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ApplyGridSettings
		this.ApplyGridSettings(Condition);
	}

	public void ApplyDispatchReceiptGridSetting()
	{
		checked
		{
			try
			{
				isTalkTimeSTR = false;
				if (blnIsHOAccount)
				{
					grdDispatchReceipt.AllowEdit = InheritableBoolean.True;
					int num = grdDispatchReceipt.RootTable.Columns.Count - 1;
					int num2 = 0;
					while (true)
					{
						int num3 = num2;
						int num4 = num;
						if (num3 > num4)
						{
							break;
						}
						grdDispatchReceipt.RootTable.Columns[num2].EditType = EditType.NoEdit;
						num2++;
					}
					grdDispatchReceipt.RootTable.Columns[7].EditType = EditType.TextBox;
				}
				else if (!((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow().Cells[14].Text, "Dispatched", TextCompare: false) == 0) & optDispatchFilter.Checked))
				{
					grdDispatchReceipt.AllowEdit = InheritableBoolean.True;
					if (OptReceiveFilter.Checked)
					{
						try
						{
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Talk_Time"), "cGrate", TextCompare: false) == 0)
							{
								DataTable dataTable = (DataTable)grdDispatchReceipt.DataSource;
								DataRow dataRow = dataTable.Rows[0];
								DAL.strBeforeGeneration strBeforeGeneration2 = new DAL.strBeforeGeneration();
								if (strBeforeGeneration2.isTalkTimeLineItem(Conversions.ToInteger(dataRow[1])))
								{
									isTalkTimeSTR = true;
								}
							}
						}
						catch (Exception ex)
						{
							ProjectData.SetProjectError(ex);
							Exception ex2 = ex;
							ProjectData.ClearProjectError();
						}
						if ((Conversions.ToDouble(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f")) == 2.0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Block_Adjustment"), "True", TextCompare: false) == 0) | isTalkTimeSTR)
						{
							grdDispatchReceipt.RootTable.Columns[11].EditType = EditType.NoEdit;
							grdDispatchReceipt.RootTable.Columns[12].EditType = EditType.NoEdit;
						}
						else if (blnDisallowReceivingQty)
						{
							grdDispatchReceipt.RootTable.Columns[11].EditType = EditType.TextBox;
							grdDispatchReceipt.RootTable.Columns[12].EditType = EditType.TextBox;
						}
						else
						{
							grdDispatchReceipt.RootTable.Columns[11].EditType = EditType.NoEdit;
							grdDispatchReceipt.RootTable.Columns[12].EditType = EditType.NoEdit;
						}
						grdDispatchReceipt.RootTable.Columns[7].EditType = EditType.TextBox;
						grdDispatchReceipt.RootTable.Columns[8].EditType = EditType.NoEdit;
						grdDispatchReceipt.RootTable.Columns[9].EditType = EditType.NoEdit;
					}
					else if (optDispatchFilter.Checked)
					{
						grdDispatchReceipt.RootTable.Columns[11].EditType = EditType.NoEdit;
						grdDispatchReceipt.RootTable.Columns[12].EditType = EditType.NoEdit;
						grdDispatchReceipt.RootTable.Columns[7].EditType = EditType.TextBox;
						if (blnDisallowDispatchQty)
						{
							grdDispatchReceipt.RootTable.Columns[8].EditType = EditType.NoEdit;
							grdDispatchReceipt.RootTable.Columns[9].EditType = EditType.NoEdit;
						}
						else
						{
							grdDispatchReceipt.RootTable.Columns[8].EditType = EditType.TextBox;
							grdDispatchReceipt.RootTable.Columns[9].EditType = EditType.TextBox;
						}
					}
					grdDispatchReceipt.RootTable.Columns[0].EditType = EditType.NoEdit;
					grdDispatchReceipt.RootTable.Columns[1].EditType = EditType.NoEdit;
					grdDispatchReceipt.RootTable.Columns[2].EditType = EditType.NoEdit;
					grdDispatchReceipt.RootTable.Columns[4].EditType = EditType.NoEdit;
					grdDispatchReceipt.RootTable.Columns[5].EditType = EditType.NoEdit;
					grdDispatchReceipt.RootTable.Columns[3].EditType = EditType.NoEdit;
					grdDispatchReceipt.RootTable.Columns[6].EditType = EditType.NoEdit;
					grdDispatchReceipt.RootTable.Columns[10].EditType = EditType.NoEdit;
					grdDispatchReceipt.RootTable.Columns[13].EditType = EditType.NoEdit;
					grdDispatchReceipt.RootTable.Columns[14].EditType = EditType.NoEdit;
					grdDispatchReceipt.RootTable.Columns[15].EditType = EditType.NoEdit;
					grdDispatchReceipt.RootTable.Columns[7].EditType = EditType.TextBox;
				}
				else
				{
					grdDispatchReceipt.AllowEdit = InheritableBoolean.True;
					int num5 = grdDispatchReceipt.RootTable.Columns.Count - 1;
					int num6 = 0;
					while (true)
					{
						int num7 = num6;
						int num4 = num5;
						if (num7 > num4)
						{
							break;
						}
						grdDispatchReceipt.RootTable.Columns[num6].EditType = EditType.NoEdit;
						num6++;
					}
					grdDispatchReceipt.RootTable.Columns[7].EditType = EditType.TextBox;
				}
				grdDispatchReceipt.RootTable.Columns[0].FormatString = "#";
				grdDispatchReceipt.RootTable.Columns[1].FormatString = "#";
				grdDispatchReceipt.RootTable.Columns[4].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdDispatchReceipt.RootTable.Columns[5].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdDispatchReceipt.RootTable.Columns[6].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdDispatchReceipt.RootTable.Columns[10].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdDispatchReceipt.RootTable.Columns[11].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdDispatchReceipt.RootTable.Columns[12].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdDispatchReceipt.RootTable.Columns[13].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdDispatchReceipt.RootTable.Columns[14].FormatString = "#";
				grdDispatchReceipt.RootTable.Columns[8].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdDispatchReceipt.RootTable.Columns[9].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				int num8 = Screen.PrimaryScreen.Bounds.Width;
				if (num8 > 1024)
				{
					grdDispatchReceipt.RootTable.Columns[3].Width = 300;
				}
				grdDispatchReceipt.RootTable.Columns[0].Visible = false;
				grdDispatchReceipt.RootTable.Columns[1].Visible = false;
				grdDispatchReceipt.RootTable.Columns[14].Visible = false;
				grdDispatchReceipt.RootTable.Columns[4].Visible = false;
				grdDispatchReceipt.RootTable.Columns[15].Visible = false;
				grdDispatchReceipt.RootTable.Columns[2].AllowDrag = false;
				grdDispatchReceipt.RootTable.Columns[3].AllowDrag = false;
				grdDispatchReceipt.RootTable.Columns[5].AllowDrag = false;
				grdDispatchReceipt.RootTable.Columns[6].AllowDrag = false;
				grdDispatchReceipt.RootTable.Columns[7].AllowDrag = false;
				grdDispatchReceipt.RootTable.Columns[8].AllowDrag = false;
				grdDispatchReceipt.RootTable.Columns[9].AllowDrag = false;
				grdDispatchReceipt.RootTable.Columns[10].AllowDrag = false;
				grdDispatchReceipt.RootTable.Columns[11].AllowDrag = false;
				grdDispatchReceipt.RootTable.Columns[12].AllowDrag = false;
				grdDispatchReceipt.RootTable.Columns[13].AllowDrag = false;
				grdDispatchReceipt.RootTable.Columns[13].AllowDrag = false;
				grdDispatchReceipt.RootTable.Columns[16].AllowDrag = false;
				grdDispatchReceipt.RootTable.Columns[17].AllowDrag = false;
				grdDispatchReceipt.RootTable.Columns[18].AllowDrag = false;
				grdDispatchReceipt.RootTable.Columns[7].Caption = "Carton Number";
				grdDispatchReceipt.RootTable.Columns[15].Caption = "Description";
				grdDispatchReceipt.RootTable.Columns[10].Caption = "Dispatch Value";
				grdDispatchReceipt.RootTable.Columns[8].Caption = "Dispatch Qty";
				grdDispatchReceipt.RootTable.Columns[4].Caption = "Existing Qty";
				grdDispatchReceipt.RootTable.Columns[0].Caption = "Line Item ID";
				grdDispatchReceipt.RootTable.Columns[2].Caption = "Product";
				grdDispatchReceipt.RootTable.Columns[1].Caption = "Product Item ID";
				grdDispatchReceipt.RootTable.Columns[3].Caption = "Product Name";
				grdDispatchReceipt.RootTable.Columns[13].Caption = "Receive Value";
				grdDispatchReceipt.RootTable.Columns[11].Caption = "Receive Qty";
				grdDispatchReceipt.RootTable.Columns[14].Caption = "STR Item ID";
				grdDispatchReceipt.RootTable.Columns[5].Caption = "STR Qty";
				grdDispatchReceipt.RootTable.Columns[6].Caption = "STR Qty In Packs";
				grdDispatchReceipt.RootTable.Columns[9].Caption = "Dispatch Qty In Packs";
				grdDispatchReceipt.RootTable.Columns[12].Caption = "Receive Qty In Packs";
				grdDispatchReceipt.RootTable.Columns[10].AggregateFunction = AggregateFunction.Sum;
				grdDispatchReceipt.RootTable.Columns[8].AggregateFunction = AggregateFunction.Sum;
				grdDispatchReceipt.RootTable.Columns[9].AggregateFunction = AggregateFunction.Sum;
				grdDispatchReceipt.RootTable.Columns[4].AggregateFunction = AggregateFunction.Sum;
				grdDispatchReceipt.RootTable.Columns[13].AggregateFunction = AggregateFunction.Sum;
				grdDispatchReceipt.RootTable.Columns[11].AggregateFunction = AggregateFunction.Sum;
				grdDispatchReceipt.RootTable.Columns[12].AggregateFunction = AggregateFunction.Sum;
				grdDispatchReceipt.RootTable.Columns[5].AggregateFunction = AggregateFunction.Sum;
				grdDispatchReceipt.RootTable.Columns[6].AggregateFunction = AggregateFunction.Sum;
				grdDispatchReceipt.RootTable.Columns[10].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdDispatchReceipt.RootTable.Columns[8].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdDispatchReceipt.RootTable.Columns[9].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdDispatchReceipt.RootTable.Columns[4].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdDispatchReceipt.RootTable.Columns[13].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdDispatchReceipt.RootTable.Columns[11].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdDispatchReceipt.RootTable.Columns[12].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdDispatchReceipt.RootTable.Columns[5].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdDispatchReceipt.RootTable.Columns[6].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdDispatchReceipt.RootTable.Columns[7].CellStyle.BackColor = strColorDispatchColumns;
				grdDispatchReceipt.RootTable.Columns[15].CellStyle.BackColor = strSTRColumns;
				grdDispatchReceipt.RootTable.Columns[10].CellStyle.BackColor = strColorDispatchColumns;
				grdDispatchReceipt.RootTable.Columns[8].CellStyle.BackColor = strColorDispatchColumns;
				grdDispatchReceipt.RootTable.Columns[4].CellStyle.BackColor = strSTRColumns;
				grdDispatchReceipt.RootTable.Columns[0].CellStyle.BackColor = strSTRColumns;
				grdDispatchReceipt.RootTable.Columns[2].CellStyle.BackColor = strSTRColumns;
				grdDispatchReceipt.RootTable.Columns[1].CellStyle.BackColor = strSTRColumns;
				grdDispatchReceipt.RootTable.Columns[3].CellStyle.BackColor = strSTRColumns;
				grdDispatchReceipt.RootTable.Columns[13].CellStyle.BackColor = strColorReceiviedColumns;
				grdDispatchReceipt.RootTable.Columns[11].CellStyle.BackColor = strColorReceiviedColumns;
				grdDispatchReceipt.RootTable.Columns[14].CellStyle.BackColor = strSTRColumns;
				grdDispatchReceipt.RootTable.Columns[5].CellStyle.BackColor = strSTRColumns;
				grdDispatchReceipt.RootTable.Columns[16].FormatString = "";
				grdDispatchReceipt.RootTable.Columns[16].Visible = false;
				grdDispatchReceipt.RootTable.Columns[6].CellStyle.BackColor = Color.Aqua;
				grdDispatchReceipt.RootTable.Columns[9].CellStyle.BackColor = Color.Aqua;
				grdDispatchReceipt.RootTable.Columns[12].CellStyle.BackColor = Color.Aqua;
				grdDispatchReceipt.GridLineColor = Color.Black;
				grdDispatchReceipt.GridLineStyle = GridLineStyle.Solid;
				ModUtlGlobalFunctions.ApplyGridCaptions(Name, grdDispatchReceipt.Name, grdDispatchReceipt);
				grdDispatchReceipt.FilterMode = FilterMode.Automatic;
				grdDispatchReceipt.FilterRowUpdateMode = FilterRowUpdateMode.WhenValueChanges;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ManageBatch").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
				{
					grdDispatchReceipt.RootTable.Columns[17].Visible = true;
					grdDispatchReceipt.RootTable.Columns[17].EditType = EditType.TextBox;
					grdDispatchReceipt.RootTable.Columns[18].Visible = true;
					grdDispatchReceipt.RootTable.Columns[18].Selectable = true;
					grdDispatchReceipt.RootTable.Columns[18].ButtonStyle = ButtonStyle.ButtonCell;
					grdDispatchReceipt.RootTable.Columns[18].ButtonDisplayMode = CellButtonDisplayMode.Always;
					grdDispatchReceipt.RootTable.Columns[18].ButtonText = "Batch Detail";
				}
				else
				{
					grdDispatchReceipt.RootTable.Columns[17].Visible = false;
					grdDispatchReceipt.RootTable.Columns[18].Visible = false;
				}
				chkShowPack_CheckedChanged(null, null);
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				throw ex4;
			}
		}
	}

	public void ApplyAdjustmentGridSettings(string Condition = "")
	{
		try
		{
			if (blnIsHOAccount)
			{
				grdSTRAdjustment.AllowEdit = InheritableBoolean.True;
				grdSTRAdjustment.RootTable.Columns[0].EditType = EditType.NoEdit;
				grdSTRAdjustment.RootTable.Columns[1].EditType = EditType.NoEdit;
				grdSTRAdjustment.RootTable.Columns[2].EditType = EditType.NoEdit;
				grdSTRAdjustment.RootTable.Columns[3].EditType = EditType.NoEdit;
				grdSTRAdjustment.RootTable.Columns[4].EditType = EditType.NoEdit;
				grdSTRAdjustment.RootTable.Columns[5].EditType = EditType.NoEdit;
				grdSTRAdjustment.RootTable.Columns[6].EditType = EditType.NoEdit;
				grdSTRAdjustment.RootTable.Columns[11].EditType = EditType.NoEdit;
				grdSTRAdjustment.RootTable.Columns[12].EditType = EditType.NoEdit;
				grdSTRAdjustment.RootTable.Columns[13].EditType = EditType.NoEdit;
			}
			else
			{
				grdSTRAdjustment.AllowEdit = InheritableBoolean.False;
			}
			grdSTRAdjustment.RootTable.Columns[0].FormatString = "";
			grdSTRAdjustment.RootTable.Columns[1].FormatString = "";
			grdSTRAdjustment.RootTable.Columns[2].FormatString = "";
			grdSTRAdjustment.RootTable.Columns[3].FormatString = "";
			grdSTRAdjustment.RootTable.Columns[4].FormatString = "";
			grdSTRAdjustment.RootTable.Columns[5].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdSTRAdjustment.RootTable.Columns[6].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdSTRAdjustment.RootTable.Columns[7].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdSTRAdjustment.RootTable.Columns[8].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdSTRAdjustment.RootTable.Columns[9].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdSTRAdjustment.RootTable.Columns[10].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdSTRAdjustment.RootTable.Columns[11].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdSTRAdjustment.RootTable.Columns[12].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdSTRAdjustment.RootTable.Columns[13].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			int num = Screen.PrimaryScreen.Bounds.Width;
			if (num > 1024)
			{
				grdSTRAdjustment.RootTable.Columns[4].Width = 300;
			}
			grdSTRAdjustment.RootTable.Columns[0].Caption = "STR Adjustment Item ID";
			grdSTRAdjustment.RootTable.Columns[1].Caption = "STR Item ID";
			grdSTRAdjustment.RootTable.Columns[2].Caption = "Product Item ID";
			grdSTRAdjustment.RootTable.Columns[3].Caption = "Product Code";
			grdSTRAdjustment.RootTable.Columns[4].Caption = "Product Name";
			grdSTRAdjustment.RootTable.Columns[5].Caption = "Dispatch Qty";
			grdSTRAdjustment.RootTable.Columns[6].Caption = "Receive Qty";
			grdSTRAdjustment.RootTable.Columns[7].Caption = "STR Swapped";
			grdSTRAdjustment.RootTable.Columns[8].Caption = "STR Loss";
			grdSTRAdjustment.RootTable.Columns[9].Caption = "STR Adjustment";
			grdSTRAdjustment.RootTable.Columns[10].Caption = "New STR Qty";
			grdSTRAdjustment.RootTable.Columns[11].Caption = "Total STR Qty";
			grdSTRAdjustment.RootTable.Columns[12].Caption = "Adjusted Qty";
			grdSTRAdjustment.RootTable.Columns[13].Caption = "Shop Adjustment";
			grdSTRAdjustment.RootTable.Columns[0].Visible = false;
			grdSTRAdjustment.RootTable.Columns[1].Visible = false;
			grdSTRAdjustment.RootTable.Columns[2].Visible = false;
			grdSTRAdjustment.RootTable.Columns[5].AggregateFunction = AggregateFunction.Sum;
			grdSTRAdjustment.RootTable.Columns[5].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdSTRAdjustment.RootTable.Columns[6].AggregateFunction = AggregateFunction.Sum;
			grdSTRAdjustment.RootTable.Columns[6].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdSTRAdjustment.RootTable.Columns[7].AggregateFunction = AggregateFunction.Sum;
			grdSTRAdjustment.RootTable.Columns[7].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdSTRAdjustment.RootTable.Columns[8].AggregateFunction = AggregateFunction.Sum;
			grdSTRAdjustment.RootTable.Columns[8].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdSTRAdjustment.RootTable.Columns[9].AggregateFunction = AggregateFunction.Sum;
			grdSTRAdjustment.RootTable.Columns[9].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdSTRAdjustment.RootTable.Columns[10].AggregateFunction = AggregateFunction.Sum;
			grdSTRAdjustment.RootTable.Columns[10].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdSTRAdjustment.RootTable.Columns[11].AggregateFunction = AggregateFunction.Sum;
			grdSTRAdjustment.RootTable.Columns[11].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdSTRAdjustment.RootTable.Columns[12].AggregateFunction = AggregateFunction.Sum;
			grdSTRAdjustment.RootTable.Columns[12].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdSTRAdjustment.RootTable.Columns[12].TextAlignment = TextAlignment.Far;
			grdSTRAdjustment.RootTable.Columns[13].AggregateFunction = AggregateFunction.Sum;
			grdSTRAdjustment.RootTable.Columns[13].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdSTRAdjustment.RootTable.Columns[7].Visible = false;
			grdSTRAdjustment.RootTable.Columns["tempColumn"].Visible = false;
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, grdSTRAdjustment.Name, grdSTRAdjustment);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public void ApplyAdjustmentViewerGridSettings(string Condition = "")
	{
		try
		{
			grdAdjustmentViewer.AllowEdit = InheritableBoolean.False;
			grdAdjustmentViewer.RootTable.Columns[0].FormatString = "";
			grdAdjustmentViewer.RootTable.Columns[1].FormatString = "";
			grdAdjustmentViewer.RootTable.Columns[2].FormatString = "";
			grdAdjustmentViewer.RootTable.Columns[3].FormatString = "";
			grdAdjustmentViewer.RootTable.Columns[4].FormatString = "";
			int num = Screen.PrimaryScreen.Bounds.Width;
			if (num > 1024)
			{
				grdAdjustmentViewer.RootTable.Columns[4].Width = 300;
			}
			grdAdjustmentViewer.RootTable.Columns[5].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAdjustmentViewer.RootTable.Columns[6].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAdjustmentViewer.RootTable.Columns[7].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAdjustmentViewer.RootTable.Columns[8].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAdjustmentViewer.RootTable.Columns[9].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAdjustmentViewer.RootTable.Columns[10].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAdjustmentViewer.RootTable.Columns[11].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAdjustmentViewer.RootTable.Columns[12].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAdjustmentViewer.RootTable.Columns[13].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAdjustmentViewer.RootTable.Columns[0].Caption = "STR Adjustment Item ID";
			grdAdjustmentViewer.RootTable.Columns[1].Caption = "STR Item ID";
			grdAdjustmentViewer.RootTable.Columns[2].Caption = "Product Item ID";
			grdAdjustmentViewer.RootTable.Columns[3].Caption = "Product Code";
			grdAdjustmentViewer.RootTable.Columns[4].Caption = "Product Name";
			grdAdjustmentViewer.RootTable.Columns[5].Caption = "Dispatch Qty";
			grdAdjustmentViewer.RootTable.Columns[6].Caption = "Receive Qty";
			grdAdjustmentViewer.RootTable.Columns[7].Caption = "STR Swapped";
			grdAdjustmentViewer.RootTable.Columns[8].Caption = "STR Loss";
			grdAdjustmentViewer.RootTable.Columns[9].Caption = "STR Adjustment";
			grdAdjustmentViewer.RootTable.Columns[10].Caption = "New STR Qty";
			grdAdjustmentViewer.RootTable.Columns[11].Caption = "Total STR Qty";
			grdAdjustmentViewer.RootTable.Columns[12].Caption = "Adjusted Qty";
			grdAdjustmentViewer.RootTable.Columns[13].Caption = "Shop Adjustment";
			grdAdjustmentViewer.RootTable.Columns[0].Visible = false;
			grdAdjustmentViewer.RootTable.Columns[1].Visible = false;
			grdAdjustmentViewer.RootTable.Columns[2].Visible = false;
			grdAdjustmentViewer.RootTable.Columns[5].AggregateFunction = AggregateFunction.Sum;
			grdAdjustmentViewer.RootTable.Columns[5].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAdjustmentViewer.RootTable.Columns[6].AggregateFunction = AggregateFunction.Sum;
			grdAdjustmentViewer.RootTable.Columns[6].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAdjustmentViewer.RootTable.Columns[7].AggregateFunction = AggregateFunction.Sum;
			grdAdjustmentViewer.RootTable.Columns[7].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAdjustmentViewer.RootTable.Columns[8].AggregateFunction = AggregateFunction.Sum;
			grdAdjustmentViewer.RootTable.Columns[8].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAdjustmentViewer.RootTable.Columns[9].AggregateFunction = AggregateFunction.Sum;
			grdAdjustmentViewer.RootTable.Columns[9].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAdjustmentViewer.RootTable.Columns[10].AggregateFunction = AggregateFunction.Sum;
			grdAdjustmentViewer.RootTable.Columns[10].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAdjustmentViewer.RootTable.Columns[11].AggregateFunction = AggregateFunction.Sum;
			grdAdjustmentViewer.RootTable.Columns[11].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAdjustmentViewer.RootTable.Columns[12].AggregateFunction = AggregateFunction.Sum;
			grdAdjustmentViewer.RootTable.Columns[12].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAdjustmentViewer.RootTable.Columns[12].TextAlignment = TextAlignment.Far;
			grdAdjustmentViewer.RootTable.Columns[13].AggregateFunction = AggregateFunction.Sum;
			grdAdjustmentViewer.RootTable.Columns[13].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAdjustmentViewer.RootTable.Columns[0].CellStyle.BackColor = strSTRColumns;
			grdAdjustmentViewer.RootTable.Columns[1].CellStyle.BackColor = strSTRColumns;
			grdAdjustmentViewer.RootTable.Columns[2].CellStyle.BackColor = strSTRColumns;
			grdAdjustmentViewer.RootTable.Columns[3].CellStyle.BackColor = strSTRColumns;
			grdAdjustmentViewer.RootTable.Columns[4].CellStyle.BackColor = strSTRColumns;
			grdAdjustmentViewer.RootTable.Columns[5].CellStyle.BackColor = strColorReceiviedColumns;
			grdAdjustmentViewer.RootTable.Columns[6].CellStyle.BackColor = strSTRColumns;
			grdAdjustmentViewer.RootTable.Columns[7].CellStyle.BackColor = strSTRColumns;
			grdAdjustmentViewer.RootTable.Columns[8].CellStyle.BackColor = strSTRColumns;
			grdAdjustmentViewer.RootTable.Columns[9].CellStyle.BackColor = strSTRColumns;
			grdAdjustmentViewer.RootTable.Columns[10].CellStyle.BackColor = strSTRColumns;
			grdAdjustmentViewer.RootTable.Columns[11].CellStyle.BackColor = strSTRColumns;
			grdAdjustmentViewer.RootTable.Columns[12].CellStyle.BackColor = strSTRColumns;
			grdAdjustmentViewer.RootTable.Columns[13].CellStyle.BackColor = strSTRColumns;
			grdAdjustmentViewer.GridLineColor = Color.Black;
			grdAdjustmentViewer.GridLineStyle = GridLineStyle.Solid;
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, grdAdjustmentViewer.Name, grdAdjustmentViewer);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public void ApplyNesSTRGridSetting()
	{
		try
		{
			grdNewSTR.RootTable.Columns[0].FormatString = "";
			grdNewSTR.RootTable.Columns[1].FormatString = "";
			grdNewSTR.RootTable.Columns[2].FormatString = "";
			grdNewSTR.RootTable.Columns[4].FormatString = "";
			grdNewSTR.RootTable.Columns[3].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdNewSTR.RootTable.Columns[5].FormatString = "";
			grdNewSTR.RootTable.Columns[6].FormatString = "";
			grdNewSTR.RootTable.Columns[7].FormatString = "";
			grdNewSTR.RootTable.Columns[8].FormatString = "";
			int num = Screen.PrimaryScreen.Bounds.Width;
			if (num > 1024)
			{
				grdNewSTR.RootTable.Columns[2].Width = 300;
			}
			grdNewSTR.RootTable.Columns[0].Visible = false;
			grdNewSTR.RootTable.Columns[5].Visible = false;
			grdNewSTR.RootTable.Columns[6].Visible = false;
			grdNewSTR.RootTable.Columns[0].Caption = "Product Item ID";
			grdNewSTR.RootTable.Columns[1].Caption = "Product Code";
			grdNewSTR.RootTable.Columns[2].Caption = "Product Name";
			grdNewSTR.RootTable.Columns[4].Caption = "Dispatch Shop";
			grdNewSTR.RootTable.Columns[3].Caption = "Dispatch Qty";
			grdNewSTR.RootTable.Columns[5].Caption = "Dispatch Shop ID";
			grdNewSTR.RootTable.Columns[6].Caption = "Receive Shop ID";
			grdNewSTR.RootTable.Columns[7].Caption = "Receive Shop";
			grdNewSTR.RootTable.Columns[8].Caption = "Delivery Mode";
			grdNewSTR.RootTable.Columns[3].AggregateFunction = AggregateFunction.Sum;
			grdNewSTR.RootTable.Columns[3].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdNewSTR.RootTable.Columns[0].CellStyle.BackColor = strSTRColumns;
			grdNewSTR.RootTable.Columns[1].CellStyle.BackColor = strSTRColumns;
			grdNewSTR.RootTable.Columns[2].CellStyle.BackColor = strSTRColumns;
			grdNewSTR.RootTable.Columns[4].CellStyle.BackColor = strSTRColumns;
			grdNewSTR.RootTable.Columns[3].CellStyle.BackColor = strColorDispatchColumns;
			grdNewSTR.RootTable.Columns[5].CellStyle.BackColor = strColorDispatchColumns;
			grdNewSTR.RootTable.Columns[6].CellStyle.BackColor = strColorReceiviedColumns;
			grdNewSTR.RootTable.Columns[7].CellStyle.BackColor = strColorReceiviedColumns;
			grdNewSTR.RootTable.Columns[8].CellStyle.BackColor = strColorDispatchColumns;
			grdNewSTR.GridLineColor = Color.Black;
			grdNewSTR.GridLineStyle = GridLineStyle.Solid;
			grdCartoons.RootTable.Columns[0].FormatString = "";
			grdCartoons.RootTable.Columns[4].FormatString = "";
			grdCartoons.RootTable.Columns[0].Caption = "ProductItemID";
			grdCartoons.RootTable.Columns[1].Caption = "Count";
			grdCartoons.RootTable.Columns[2].Caption = "Quantity";
			grdCartoons.RootTable.Columns[3].Caption = "Total";
			grdCartoons.RootTable.Columns[4].Caption = "Delete";
			grdCartoons.RootTable.Columns[1].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdCartoons.RootTable.Columns[1].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdCartoons.RootTable.Columns[2].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdCartoons.RootTable.Columns[2].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdCartoons.RootTable.Columns[3].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdCartoons.RootTable.Columns[3].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdCartoons.RootTable.Columns[4].Width = 70;
			grdCartoons.RootTable.Columns[4].Selectable = true;
			grdCartoons.RootTable.Columns[4].ButtonStyle = ButtonStyle.ButtonCell;
			grdCartoons.RootTable.Columns[4].Visible = true;
			grdCartoons.RootTable.Columns[4].ButtonDisplayMode = CellButtonDisplayMode.Always;
			grdCartoons.RootTable.Columns[4].ButtonText = "Delete";
			grdCartoons.RootTable.Columns[2].AggregateFunction = AggregateFunction.Sum;
			grdCartoons.RootTable.Columns[3].AggregateFunction = AggregateFunction.Sum;
			grdCartoons.RootTable.Columns[1].AggregateFunction = AggregateFunction.Sum;
			grdCartoons.RootTable.Columns[1].TextAlignment = TextAlignment.Far;
			grdCartoons.RootTable.Columns[2].TextAlignment = TextAlignment.Far;
			grdCartoons.RootTable.Columns[3].TextAlignment = TextAlignment.Far;
			grdCartoons.RootTable.Columns[0].Visible = false;
			grdCartoons.RootTable.Columns[1].CellStyle.BackColor = strSTRColumns;
			grdCartoons.RootTable.Columns[2].CellStyle.BackColor = strSTRColumns;
			grdCartoons.RootTable.Columns[3].CellStyle.BackColor = strColorDispatchColumns;
			grdCartoons.RootTable.Columns[4].CellStyle.BackColor = strColorReceiviedColumns;
			grdCartoons.GridLineColor = Color.Black;
			grdCartoons.GridLineStyle = GridLineStyle.Solid;
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, grdNewSTR.Name, grdNewSTR);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public void ApplySecurity(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Disabled.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = false;
				btnSave.Enabled = false;
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
				btnCancel.Enabled = false;
				btnInProcess.Enabled = false;
				btnUpdateDates.Enabled = false;
				btnCancelSTR.Enabled = false;
				btnComments.Enabled = false;
				SetNavigationButtons(global::Utility.Utility.EnumDataMode.Disabled);
				grdAllRecords.Enabled = true;
				if (mobjControlList["btnExport"] == null)
				{
					UiCtrlGridBar1.btnExport.Enabled = false;
					UiCtrlGridBar1.btnCSV.Enabled = false;
					UiCtrlGridBar2.btnExport.Enabled = false;
					UiCtrlGridBar2.btnCSV.Enabled = false;
					UiCtrlGridBar3.btnExport.Enabled = false;
					UiCtrlGridBar3.btnCSV.Enabled = false;
					UiCtrlGridBar4.btnExport.Enabled = false;
					UiCtrlGridBar4.btnCSV.Enabled = false;
				}
				return;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.New.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = false;
				if (mobjControlList["btnSave"] == null)
				{
					btnSave.Enabled = false;
				}
				else
				{
					btnSave.Enabled = true;
				}
				btnUpdate.Enabled = false;
				btnInProcess.Enabled = false;
				btnDelete.Enabled = false;
				btnCancel.Enabled = true;
				SetNavigationButtons(Mode);
				grdAllRecords.Enabled = false;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Edit.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = false;
				btnSave.Enabled = false;
				if (mobjControlList["btnUpdate"] == null)
				{
					btnUpdate.Enabled = false;
					btnInProcess.Enabled = false;
				}
				else
				{
					btnUpdate.Enabled = true;
					btnInProcess.Enabled = true;
				}
				if (mobjControlList["btnDelete"] == null)
				{
					btnDelete.Enabled = false;
				}
				else
				{
					btnDelete.Enabled = false;
				}
				btnCancel.Enabled = false;
				SetNavigationButtons(Mode);
				grdAllRecords.Enabled = true;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.ReadOnly.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = true;
				btnSave.Enabled = false;
				btnUpdate.Enabled = false;
				btnInProcess.Enabled = false;
				btnDelete.Enabled = false;
				btnCancel.Enabled = false;
				SetNavigationButtons(Mode);
				grdAllRecords.Enabled = true;
			}
			if (mobjControlList["btnExport"] == null)
			{
				UiCtrlGridBar1.btnExport.Enabled = false;
				UiCtrlGridBar1.btnCSV.Enabled = false;
				UiCtrlGridBar2.btnExport.Enabled = false;
				UiCtrlGridBar2.btnCSV.Enabled = false;
				UiCtrlGridBar3.btnExport.Enabled = false;
				UiCtrlGridBar3.btnCSV.Enabled = false;
				UiCtrlGridBar4.btnExport.Enabled = false;
				UiCtrlGridBar4.btnCSV.Enabled = false;
			}
			if (mobjControlList["btnPrint"] == null)
			{
				UiCtrlGridBar1.btnPrint.Enabled = false;
			}
			if (mobjControlList["rgtDisallowDispatch"] != null)
			{
				blnDisallowDispatchQty = true;
			}
			if (mobjControlList["rgtdisallowReceiving"] != null)
			{
				blnDisallowReceivingQty = true;
			}
			if ((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1))
			{
				if (mobjControlList["btnCancelSTR"] == null)
				{
					btnCancelSTR.Enabled = false;
				}
				else
				{
					btnCancelSTR.Enabled = true;
				}
				if (mobjControlList["btnComments"] == null)
				{
					btnComments.Enabled = false;
				}
				else
				{
					btnComments.Enabled = true;
				}
				if (mobjControlList["btnUpdateDates"] == null)
				{
					btnUpdateDates.Enabled = false;
				}
				else
				{
					btnUpdateDates.Enabled = true;
				}
			}
			else
			{
				btnComments.Enabled = false;
				btnCancelSTR.Enabled = false;
				btnUpdateDates.Enabled = false;
			}
			if (!((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1)))
			{
				if (mobjControlList["btnInProcess"] == null)
				{
					btnInProcess.Enabled = false;
				}
				else
				{
					btnInProcess.Enabled = true;
				}
			}
			else
			{
				btnInProcess.Enabled = false;
			}
			if (mobjControlList["Disable Disp Date"] != null)
			{
				dtpDispatchDateShow.Enabled = false;
			}
			if (mobjControlList["Disable Rec Date"] != null)
			{
				dtpReceiveDate.Enabled = false;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	void IGeneral.ApplySecurity(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ApplySecurity
		this.ApplySecurity(Mode, Condition);
	}

	public bool Delete(string Condition = "")
	{
		bool result = default(bool);
		return result;
	}

	bool IGeneral.Delete(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Delete
		return this.Delete(Condition);
	}

	public void FillCombos(string Condition = "")
	{
		try
		{
			DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetShopList.ToString()], "");
			DataView filterDataFromDataTable2 = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetShopList.ToString()], "");
			ddlDispatchShopFilter.ValueMember = "shop ID";
			ddlDispatchShopFilter.DisplayMember = "Shop Name";
			ddlDispatchShopFilter.DataSource = filterDataFromDataTable;
			ddlReceiveShopFilter.ValueMember = "shop ID";
			ddlReceiveShopFilter.DisplayMember = "Shop Name";
			ddlReceiveShopFilter.DataSource = filterDataFromDataTable2;
			lstReceivingShops.DataSource = null;
			lstReceivingShops.DisplayMember = "Shop";
			lstReceivingShops.ValueMember = "Shop ID";
			DataTable dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetUserShopList.ToString()]).Copy();
			dataTable.Rows.RemoveAt(0);
			DataView filterDataFromDataTable3 = global::Utility.Utility.GetFilterDataFromDataTable(dataTable, " closing_date is null ");
			lstReceivingShops.DataSource = filterDataFromDataTable3;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	void IGeneral.FillCombos(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in FillCombos
		this.FillCombos(Condition);
	}

	public void FillModel(string Condition = "")
	{
	}

	void IGeneral.FillModel(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in FillModel
		this.FillModel(Condition);
	}

	public void GetAllRecords(string Condition = "")
	{
		try
		{
			DataTable all = new STRProcessDAL_1().GetAll(Condition);
			grdAllRecords.DataSource = all;
			grdAllRecords.RetrieveStructure();
			ApplyGridSettings();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	void IGeneral.GetAllRecords(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in GetAllRecords
		this.GetAllRecords(Condition);
	}

	public bool IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		bool flag = false;
		checked
		{
			try
			{
				if ((BlnIsUpdateAdjustment && blnIsHOAccount) ? true : false)
				{
					if (Conversion.Val(grdSTRAdjustment.GetTotalRow().Cells[10].Text.ToString()) > 0.0 && (!IsSetShopClicked & (grdNewSTR.RowCount == 0)))
					{
						ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("clickSetShopButton"));
						return false;
					}
					if (grdNewSTR.RowCount != 0 && Conversion.Val(grdSTRAdjustment.GetTotalRow().Cells[11].Value.ToString()) != Conversion.Val(grdNewSTR.GetTotalRow().Cells[3].Value.ToString()))
					{
						ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("clickSetShopButton"));
						return false;
					}
					if (Conversion.Val(grdSTRAdjustment.GetTotalRow().Cells[7].Text.ToString()) > 0.0)
					{
						ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSwapingResValidation"));
						return false;
					}
					double num = 0.0;
					num = ((grdNewSTR.GetTotalRow() == null) ? 0.0 : Conversion.Val(grdNewSTR.GetTotalRow().Cells[3].Text.ToString()));
					if (Conversion.Val(grdSTRAdjustment.GetTotalRow().Cells[11].Text.ToString()) != num)
					{
						ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSTRAdjQtyNotBal"));
						return false;
					}
					if ((Conversions.ToDouble(grdSTRAdjustment.GetTotalRow().Cells[10].Text.ToString()) == 0.0) & (Conversions.ToDouble(grdSTRAdjustment.GetTotalRow().Cells[12].Text.ToString()) == 0.0) & (Conversions.ToDouble(grdSTRAdjustment.GetTotalRow().Cells[8].Text.ToString()) == 0.0) & (Conversions.ToDouble(grdSTRAdjustment.GetTotalRow().Cells[9].Text.ToString()) == 0.0))
					{
						ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("PerformAnyAction"));
						return false;
					}
					int num2 = 0;
					int num3 = grdSTRAdjustment.RowCount - 1;
					num2 = 0;
					while (true)
					{
						int num4 = num2;
						int num5 = num3;
						if (num4 > num5)
						{
							break;
						}
						if (Math.Round(Conversion.Val(grdSTRAdjustment.GetRow(num2).Cells[6].Value.ToString()), global::Utility.Utility.gintQtyRound, MidpointRounding.AwayFromZero) != Math.Round(Conversion.Val(grdSTRAdjustment.GetRow(num2).Cells[12].Value.ToString()), global::Utility.Utility.gintQtyRound, MidpointRounding.AwayFromZero))
						{
							string message = ModUtlGlobalFunctions.GetMessageString("gMsgSTRCompleteAdjus") + "\tProduct Code -->> " + grdSTRAdjustment.GetRow(num2).Cells[3].Text + "\tReceived Qty -->> " + Conversion.Val(grdSTRAdjustment.GetRow(num2).Cells[6].Value.ToString()) + "\tAdjusted Qty -->> " + Conversion.Val(grdSTRAdjustment.GetRow(num2).Cells[12].Value.ToString());
							ModUtlGlobalFunctions.ShowErrorMessage(message);
							return false;
						}
						num2++;
					}
					return true;
				}
				if ((!((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(lblDispatchStatus.Text, "In Process", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(lblRecStatusShow.Text, "In Process", TextCompare: false) == 0)) && optDispatchFilter.Checked && grdDispatchReceipt.RowCount > 0 && Conversion.Val(grdDispatchReceipt.GetTotalRow().Cells[8].Text) <= 0.0 && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(grdAllRecords.GetValue(21), "Inventory Update", TextCompare: false)) ? true : false)
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSTRDispAtleaseOneQty"));
					return false;
				}
				if (optDispatchFilter.Checked)
				{
					if ((!Information.IsDate(dtpDispatchDateShow.Value) && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(grdAllRecords.GetValue(21), "Inventory Update", TextCompare: false)) ? true : false)
					{
						ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgEnterValidDispDt"));
						return false;
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(grdAllRecords.GetValue(21), "Inventory Update", TextCompare: false))
					{
						string strSql = "select Count(*) from tblstrItems where str_ID = " + mobjModel.STRID;
						DataRow dataRow = new DAL.DALReports().ReturnDataRow(strSql);
						if (((dataRow != null && grdDispatchReceipt.DataSource != null) ? true : false) && Convert.ToInt32(RuntimeHelpers.GetObjectValue(dataRow[0])) > ((DataTable)grdDispatchReceipt.DataSource).Rows.Count)
						{
							ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSTRItemsCount"));
							return false;
						}
					}
					string left = global::Utility.Utility.GetSystemConfigurationValue("STRLogisticsRequirement").ToString();
					if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "Before Dispatch", TextCompare: false) == 0) | (Mode == global::Utility.Utility.EnumDataMode.Edit))
					{
						if (ddlLogisticPartner.SelectedIndex == 0)
						{
							ModUtlGlobalFunctions.ShowValidationMessage("Please select logistic partner");
							ddlLogisticPartner.Focus();
							return false;
						}
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtConsignmentNo.Text, "", TextCompare: false) == 0)
						{
							ModUtlGlobalFunctions.ShowValidationMessage("Please enter consignment number");
							if (!grpLogisticDetail.Visible)
							{
								cmdShowLogisticDetail_Click(null, null);
							}
							txtConsignmentNo.Focus();
							return false;
						}
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtDriverName.Text, "", TextCompare: false) == 0)
						{
							ModUtlGlobalFunctions.ShowValidationMessage("Please enter driver name");
							if (!grpLogisticDetail.Visible)
							{
								cmdShowLogisticDetail_Click(null, null);
							}
							txtDriverName.Focus();
							return false;
						}
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtGatePass.Text, "", TextCompare: false) == 0)
						{
							ModUtlGlobalFunctions.ShowValidationMessage("Please enter gatepass number");
							if (!grpLogisticDetail.Visible)
							{
								cmdShowLogisticDetail_Click(null, null);
							}
							txtGatePass.Focus();
							return false;
						}
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtVehicleNo.Text, "", TextCompare: false) == 0)
						{
							ModUtlGlobalFunctions.ShowValidationMessage("Please enter vehicle number");
							if (!grpLogisticDetail.Visible)
							{
								cmdShowLogisticDetail_Click(null, null);
							}
							txtVehicleNo.Focus();
							return false;
						}
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtBoxes.Text, "", TextCompare: false) == 0)
						{
							ModUtlGlobalFunctions.ShowValidationMessage("Please enter number of boxes");
							if (!grpLogisticDetail.Visible)
							{
								cmdShowLogisticDetail_Click(null, null);
							}
							txtBoxes.Focus();
							return false;
						}
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtWeight.Text, "", TextCompare: false) == 0)
						{
							ModUtlGlobalFunctions.ShowValidationMessage("Please enter weight of shipment");
							if (!grpLogisticDetail.Visible)
							{
								cmdShowLogisticDetail_Click(null, null);
							}
							txtWeight.Focus();
							return false;
						}
						string text = "XXX-###0\r\n";
						text += "XXX-00-###0";
						text += "\r\n";
						text += "XX.XX.##0";
						text += "\r\n";
						text += "XX.##0";
						text += "\r\n";
						text += "XX.###0";
						text += "\r\n";
						text += "XX-XX-##0";
						text += "\r\n";
						text += "XX-##0";
						text += "\r\n";
						text += "XX-###0";
						text += "\r\n";
						text += "XX.##0.X";
						text += "\r\n";
						text += "XX-##0-X";
						int num6 = ((!(isAlpha(Strings.Mid(txtVehicleNo.Text, 1, 3)) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Mid(txtVehicleNo.Text, 4, 1), "-", TextCompare: false) == 0) & Versioned.IsNumeric(Strings.Mid(txtVehicleNo.Text, 5, Strings.Len(txtVehicleNo.Text) - 1)))) ? 1 : 0);
						num6 = (((num6 == 1) & !(isAlpha(Strings.Mid(txtVehicleNo.Text, 1, 3)) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Mid(txtVehicleNo.Text, 4, 1), "-", TextCompare: false) == 0) & Versioned.IsNumeric(Strings.Mid(txtVehicleNo.Text, 5, 1)) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Mid(txtVehicleNo.Text, 7, 1), "-", TextCompare: false) == 0) & Versioned.IsNumeric(Strings.Mid(txtVehicleNo.Text, 8, Strings.Len(txtVehicleNo.Text) - 1)))) ? 1 : 0);
						num6 = (((num6 == 1) & !(isAlpha(Strings.Mid(txtVehicleNo.Text, 1, 2)) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Mid(txtVehicleNo.Text, 3, 1), ".", TextCompare: false) == 0) & isAlpha(Strings.Mid(txtVehicleNo.Text, 4, 2)) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Mid(txtVehicleNo.Text, 6, 1), ".", TextCompare: false) == 0) & Versioned.IsNumeric(Strings.Mid(txtVehicleNo.Text, 7, Strings.Len(txtVehicleNo.Text) - 1)))) ? 1 : 0);
						num6 = (((num6 == 1) & !(isAlpha(Strings.Mid(txtVehicleNo.Text, 1, 2)) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Mid(txtVehicleNo.Text, 3, 1), ".", TextCompare: false) == 0) & Versioned.IsNumeric(Strings.Mid(txtVehicleNo.Text, 4, Strings.Len(txtVehicleNo.Text) - 1)))) ? 1 : 0);
						num6 = (((num6 == 1) & !(isAlpha(Strings.Mid(txtVehicleNo.Text, 1, 2)) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Mid(txtVehicleNo.Text, 3, 1), ".", TextCompare: false) == 0) & Versioned.IsNumeric(Strings.Mid(txtVehicleNo.Text, 4, Strings.Len(txtVehicleNo.Text) - 1)))) ? 1 : 0);
						num6 = (((num6 == 1) & !(isAlpha(Strings.Mid(txtVehicleNo.Text, 1, 2)) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Mid(txtVehicleNo.Text, 3, 1), "-", TextCompare: false) == 0) & isAlpha(Strings.Mid(txtVehicleNo.Text, 4, 2)) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Mid(txtVehicleNo.Text, 6, 1), "-", TextCompare: false) == 0) & Versioned.IsNumeric(Strings.Mid(txtVehicleNo.Text, 7, Strings.Len(txtVehicleNo.Text) - 1)))) ? 1 : 0);
						num6 = (((num6 == 1) & !(isAlpha(Strings.Mid(txtVehicleNo.Text, 1, 2)) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Mid(txtVehicleNo.Text, 3, 1), "-", TextCompare: false) == 0) & Versioned.IsNumeric(Strings.Mid(txtVehicleNo.Text, 4, Strings.Len(txtVehicleNo.Text) - 1)))) ? 1 : 0);
						num6 = (((num6 == 1) & !(isAlpha(Strings.Mid(txtVehicleNo.Text, 1, 2)) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Mid(txtVehicleNo.Text, 3, 1), "-", TextCompare: false) == 0) & Versioned.IsNumeric(Strings.Mid(txtVehicleNo.Text, 4, Strings.Len(txtVehicleNo.Text) - 1)))) ? 1 : 0);
						num6 = (((num6 == 1) & !(isAlpha(Strings.Mid(txtVehicleNo.Text, 1, 2)) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Mid(txtVehicleNo.Text, 3, 1), ".", TextCompare: false) == 0) & Versioned.IsNumeric(Strings.Mid(txtVehicleNo.Text, 4, Math.Abs(Strings.InStrRev(txtVehicleNo.Text, ".") - 4))) & (Strings.InStrRev(txtVehicleNo.Text, ".") == 7) & isAlpha(Strings.Right(txtVehicleNo.Text, 1)))) ? 1 : 0);
						num6 = (((num6 == 1) & !(isAlpha(Strings.Mid(txtVehicleNo.Text, 1, 2)) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Mid(txtVehicleNo.Text, 3, 1), "-", TextCompare: false) == 0) & Versioned.IsNumeric(Strings.Mid(txtVehicleNo.Text, 4, Math.Abs(Strings.InStrRev(txtVehicleNo.Text, ".") - 1))) & (Strings.InStrRev(txtVehicleNo.Text, "-") == 7) & isAlpha(Strings.Right(txtVehicleNo.Text, 1)))) ? 1 : 0);
						if (num6 == 1)
						{
							ModUtlGlobalFunctions.ShowValidationMessage("Vehicle number pattern should be: \r\n" + text);
							return false;
						}
					}
					goto IL_13b0;
				}
				if (!OptReceiveFilter.Checked)
				{
					goto IL_13b0;
				}
				if (!Information.IsDate(dtpReceiveDate.Value))
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgEnterValidRecDt"));
					return false;
				}
				string left2 = global::Utility.Utility.GetSystemConfigurationValue("STRLogisticsRequirement").ToString();
				if (((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left2, "Before Dispatch", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left2, "After Dispatch", TextCompare: false) == 0)) & (ddlLogisticPartner.SelectedIndex == 0))
				{
					ModUtlGlobalFunctions.ShowValidationMessage("Logistic partner information is missing.");
					ddlLogisticPartner.Focus();
					return false;
				}
				if (DateTime.Compare(dtpReceiveDate.Value, dtpDispatchDateShow.Value) < 0)
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgSTRRecvDispDateValidation"));
					return false;
				}
				if (!((Conversions.ToDouble(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f")) == 2.0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Block_Adjustment"), "True", TextCompare: false) == 0) | isTalkTimeSTR) || !Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(grdDispatchReceipt.GetTotalRow().Cells[11].Value, grdDispatchReceipt.GetTotalRow().Cells[8].Value, TextCompare: false))
				{
					if (((Conversions.ToDouble(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f")) == 3.0) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Block_Adjustment"), "False", TextCompare: false) == 0)) && mobjControlList["BlockReceiveLessQty"] != null && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectLess(grdDispatchReceipt.GetTotalRow().Cells[11].Value, grdDispatchReceipt.GetTotalRow().Cells[8].Value, TextCompare: false))
					{
						ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgBlockLessQty"));
						return false;
					}
					if (((Conversions.ToDouble(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f")) == 3.0) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Block_Adjustment"), "False", TextCompare: false) == 0)) && mobjControlList["BlockReceiveLessVal"] != null && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectLess(grdDispatchReceipt.GetTotalRow().Cells[13].Value, grdDispatchReceipt.GetTotalRow().Cells[10].Value, TextCompare: false))
					{
						ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgBlockLessValue"));
						return false;
					}
					string strSql2 = "select Count(*) from tblstrItems where str_ID = " + mobjModel.STRID;
					DataRow dataRow2 = new DAL.DALReports().ReturnDataRow(strSql2);
					if (dataRow2 != null && Convert.ToInt32(RuntimeHelpers.GetObjectValue(dataRow2[0])) > ((DataTable)grdDispatchReceipt.DataSource).Rows.Count)
					{
						ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSTRItemsCount"));
						return false;
					}
					goto IL_13b0;
				}
				ModUtlGlobalFunctions.ShowErrorMessage("Dispatch and Receive quantity must be equal");
				goto end_IL_0004;
				IL_13b0:
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ManageBatch").ToUpper(), "TRUE", TextCompare: false) == 0)
				{
					BatchProductDetail batchProductDetail = new BatchProductDetail();
					batchProductDetail.transactionRefId = Conversions.ToInteger(mobjModel.STRID);
					batchProductDetail.transactionType = Conversions.ToString(Interaction.IIf(grpDispatch.Enabled, "STRDisp", "STRRecv"));
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(batchProductDetail.transactionType, "STRDisp", TextCompare: false) == 0)
					{
						if (MyProject.Forms.frmPurchaseReturn.dtProductBatchDetail == null)
						{
							DataTable dataTable = default(DataTable);
							if (TabSTRProcess.SelectedTab == TabPgSTRReceiver)
							{
								dataTable = ((DataTable)grdDispatchReceipt.DataSource).Copy();
							}
							else if (TabSTRProcess.SelectedTab == TabPgSTRAdjustment)
							{
								dataTable = ((DataTable)grdSTRAdjustment.DataSource).Copy();
							}
							if (dataTable != null)
							{
								dataTable.AcceptChanges();
								DataTable batchQty = CommonDAL.GetBatchQty(null, 0, 0.0, dataTable, dataTable.Columns[8].ColumnName, dataTable.Columns[1].ColumnName.ToString());
								DataTable dtProductBatchDetail = CreateDT(batchQty);
								MyProject.Forms.frmPurchaseReturn.dtProductBatchDetail = dtProductBatchDetail;
							}
						}
					}
					else
					{
						frmBatchDetailGRR frmBatchDetailGRR2 = new frmBatchDetailGRR(batchProductDetail);
						frmBatchDetailGRR2.lblProductItemId.Text = "0";
						frmBatchDetailGRR2.LoadGrids();
					}
				}
				object obj = string.Empty;
				if (!isInprocess && (optDispatchFilter.Checked | OptReceiveFilter.Checked))
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("BussinessType").ToUpper(), "Pharmacy".ToUpper(), TextCompare: false) == 0)
					{
						string left3 = global::Utility.Utility.GetSystemConfigurationValue("Control_Drug_Message").ToString().ToUpper();
						bool flag2 = Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("EnableBatchOnSale"));
						string left4 = global::Utility.Utility.GetSystemConfigurationValue("ManageBatch").ToUpper();
						string text2 = string.Empty;
						int num7 = Screen.PrimaryScreen.Bounds.Width;
						if (num7 > 1024)
						{
							grdDispatchReceipt.RootTable.Columns[3].Width = 300;
						}
						GridEXRow[] rows = grdDispatchReceipt.GetRows();
						foreach (GridEXRow gridEXRow in rows)
						{
							if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left4, "TRUE", TextCompare: false) == 0 && MyProject.Forms.frmSaleAndReturn.IsDrugItem(Conversions.ToInteger(gridEXRow.Cells[1].Value))) ? true : false)
							{
								DataTable dtProductBatchDetail2 = MyProject.Forms.frmPurchaseReturn.dtProductBatchDetail;
								object obj2 = ((dtProductBatchDetail2 != null) ? RuntimeHelpers.GetObjectValue(MyProject.Forms.frmPurchaseReturn.dtProductBatchDetail.Compute("SUM([Quantity])", "ProductItemId = " + Conversions.ToString(Convert.ToInt32(gridEXRow.Cells[1].Value.ToString())) + " ")) : "0");
								double num8 = ((!optDispatchFilter.Checked) ? Convert.ToDouble(RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(gridEXRow.Cells[11].Value)), 0, gridEXRow.Cells[11].Value.ToString()))) : Convert.ToDouble(gridEXRow.Cells[8].Value.ToString()));
								if (!(num8 > 0.0))
								{
									continue;
								}
								if (Convert.ToDouble(RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(obj2)), 0, RuntimeHelpers.GetObjectValue(obj2)))) == 0.0)
								{
									grdDispatchReceipt.MoveTo(gridEXRow);
									grdDispatchReceipt.Focus();
									grdDispatchReceipt.Col = 7;
									if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(obj, string.Empty, TextCompare: false))
									{
										obj = RuntimeHelpers.GetObjectValue(gridEXRow.Cells[3].Value);
										continue;
									}
									object instance = obj;
									object[] array = new object[1];
									object[] array2 = array;
									GridEXCell gridEXCell = gridEXRow.Cells[3];
									array2[0] = RuntimeHelpers.GetObjectValue(gridEXCell.Value);
									object[] array3 = array;
									object[] arguments = array3;
									bool[] array4 = new bool[1] { true };
									object operand = NewLateBinding.LateGet(instance, null, "Contains", arguments, null, null, array4);
									if (array4[0])
									{
										gridEXCell.Value = RuntimeHelpers.GetObjectValue(array3[0]);
									}
									if (Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.NotObject(operand)))
									{
										obj = Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(obj, "\r\n"), gridEXRow.Cells[3].Value);
									}
								}
								else if (Convert.ToDouble(RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(obj2)), 0, RuntimeHelpers.GetObjectValue(obj2)))) != num8)
								{
									grdDispatchReceipt.MoveTo(gridEXRow);
									grdDispatchReceipt.Focus();
									grdDispatchReceipt.Col = 7;
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text2, string.Empty, TextCompare: false) == 0)
									{
										text2 = Conversions.ToString(gridEXRow.Cells[3].Value);
									}
									else if (!text2.Contains(Conversions.ToString(gridEXRow.Cells[3].Value)))
									{
										text2 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text2 + "\r\n", gridEXRow.Cells[3].Value));
									}
								}
							}
							else
							{
								if (!((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left3, "Warning".ToUpper(), TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left3, "Block".ToUpper(), TextCompare: false) == 0)) || !MyProject.Forms.frmSaleAndReturn.IsDrugItem(Conversions.ToInteger(gridEXRow.Cells[1].Value)) || !flag2 || 1 == 0 || !Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.OrObject(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(Interaction.IIf(Information.IsDBNull(gridEXRow.Cells[7].Value.ToString().Trim()), "", gridEXRow.Cells[7].Value.ToString().Trim()), string.Empty, TextCompare: false), Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(Interaction.IIf(Information.IsDBNull(gridEXRow.Cells[7].Value.ToString().Trim()), "", gridEXRow.Cells[7].Value.ToString().Trim()), "", TextCompare: false))))
								{
									continue;
								}
								grdDispatchReceipt.MoveTo(gridEXRow);
								grdDispatchReceipt.Focus();
								grdDispatchReceipt.Col = 7;
								if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(obj, string.Empty, TextCompare: false))
								{
									obj = RuntimeHelpers.GetObjectValue(gridEXRow.Cells[3].Value);
									continue;
								}
								object instance2 = obj;
								object[] array3 = new object[1];
								object[] array5 = array3;
								GridEXCell gridEXCell = gridEXRow.Cells[3];
								array5[0] = RuntimeHelpers.GetObjectValue(gridEXCell.Value);
								object[] array = array3;
								object[] arguments2 = array;
								bool[] array4 = new bool[1] { true };
								object operand2 = NewLateBinding.LateGet(instance2, null, "Contains", arguments2, null, null, array4);
								if (array4[0])
								{
									gridEXCell.Value = RuntimeHelpers.GetObjectValue(array[0]);
								}
								if (Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.NotObject(operand2)))
								{
									obj = Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(obj, "\r\n"), gridEXRow.Cells[3].Value);
								}
							}
						}
						if (Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.OrObject(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectNotEqual(obj, string.Empty, TextCompare: false), Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text2, string.Empty, TextCompare: false) != 0)))
						{
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left4, "TRUE", TextCompare: false) == 0)
							{
								if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(obj, string.Empty, TextCompare: false))
								{
									ModUtlGlobalFunctions.ShowInformationMessage(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(ModUtlGlobalFunctions.GetMessageString("gMsgBatchNoReqOnDrugItems") + "\r\n", obj)));
									return false;
								}
								if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text2, string.Empty, TextCompare: false) != 0)
								{
									ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgBatchQtyMismatch") + "\r\n" + text2);
									return false;
								}
							}
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left3, "WARNING", TextCompare: false) != 0)
							{
								ModUtlGlobalFunctions.ShowInformationMessage(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(ModUtlGlobalFunctions.GetMessageString("gMsgBatchNoReqOnDrugItems") + "\r\n", obj)));
								return false;
							}
							if (ModUtlGlobalFunctions.ShowConfirmationMessage(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(ModUtlGlobalFunctions.GetMessageString("gMsgBatchNoReqOnWarnDrugItems") + "\r\n", obj)), MessageBoxDefaultButton.Button2) == DialogResult.Yes)
							{
								grdDispatchReceipt.RootTable.Columns[7].EditType = EditType.TextBox;
								return false;
							}
						}
					}
					if (optDispatchFilter.Checked)
					{
						GridEXRow[] rows2 = grdDispatchReceipt.GetRows();
						foreach (GridEXRow gridEXRow2 in rows2)
						{
							if (mobjControlList["ExcessDispatch"] != null || string.IsNullOrEmpty(gridEXRow2.Cells[8].Value.ToString()))
							{
								continue;
							}
							if (!string.IsNullOrEmpty(gridEXRow2.Cells[5].Value.ToString()))
							{
								if (Convert.ToDouble(gridEXRow2.Cells[8].Value.ToString()) > Convert.ToDouble(gridEXRow2.Cells[5].Value.ToString()))
								{
									ModUtlGlobalFunctions.ShowValidationMessage("Dispatch quantity cannot be greater than STR Quantity");
									grdDispatchReceipt.MoveTo(gridEXRow2);
									grdDispatchReceipt.Focus();
									grdDispatchReceipt.Col = 8;
									return false;
								}
							}
							else if (Convert.ToDouble(gridEXRow2.Cells[8].Value.ToString()) > 0.0)
							{
								ModUtlGlobalFunctions.ShowValidationMessage("Dispatch quantity cannot be greater than STR Quantity");
								grdDispatchReceipt.MoveTo(gridEXRow2);
								grdDispatchReceipt.Focus();
								grdDispatchReceipt.Col = 8;
								return false;
							}
						}
					}
				}
				return true;
				end_IL_0004:;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
			bool result = default(bool);
			return result;
		}
	}

	bool IGeneral.IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in IsValidate
		return this.IsValidate(Mode, Condition);
	}

	private bool isAlpha(string letterChar)
	{
		return Regex.IsMatch(letterChar, "^[A-Za-z]+$");
	}

	public void ReSetControls(string Condition = "")
	{
		try
		{
			ModUtlVariables.STRDispatchIDs = 0;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	void IGeneral.ReSetControls(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ReSetControls
		this.ReSetControls(Condition);
	}

	public bool Save(string Condition = "")
	{
		bool result = default(bool);
		return result;
	}

	bool IGeneral.Save(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Save
		return this.Save(Condition);
	}

	public void SetNavigationButtons(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
		try
		{
			switch (Mode)
			{
			case global::Utility.Utility.EnumDataMode.New:
				btnFirst.Enabled = false;
				btnPrevious.Enabled = false;
				btnNext.Enabled = false;
				btnLast.Enabled = false;
				break;
			case global::Utility.Utility.EnumDataMode.Edit:
				btnFirst.Enabled = true;
				btnPrevious.Enabled = true;
				btnNext.Enabled = true;
				btnLast.Enabled = true;
				break;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	void IGeneral.SetNavigationButtons(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetNavigationButtons
		this.SetNavigationButtons(Mode, Condition);
	}

	public bool Update(string Condition = "")
	{
		checked
		{
			try
			{
				if ((TabSTRProcess.SelectedTab != TabPgSTRReceiver || !((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetValue(14).ToString().ToUpper(), "AWAITED", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetValue(14).ToString().ToUpper(), "IN PROCESS", TextCompare: false) == 0))) && 0 == 0)
				{
					goto IL_00d7;
				}
				object shopConfigurationValue = ShopDAL.GetShopConfigurationValue(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, "ShopBasedNegativeInventorySTR");
				if (Information.IsNothing(RuntimeHelpers.GetObjectValue(shopConfigurationValue)) || Microsoft.VisualBasic.CompilerServices.Operators.CompareString(shopConfigurationValue.ToString(), "1", TextCompare: false) == 0 || NegativeInventory(shopConfigurationValue.ToString()))
				{
					goto IL_00d7;
				}
				goto end_IL_0002;
				IL_00d7:
				SessionControl.Enabled = true;
				mobjModel = new STRProcess();
				STRProcess sTRProcess = mobjModel;
				sTRProcess.STRID = grdAllRecords.GetValue(0).ToString();
				sTRProcess.STRStatus = grdAllRecords.GetValue(21).ToString();
				sTRProcess.DispatchStatus = grdAllRecords.GetValue(14).ToString();
				sTRProcess.ReceiptStatus = grdAllRecords.GetValue(19).ToString();
				sTRProcess = null;
				STRProcessDAL_1 sTRProcessDAL_ = new STRProcessDAL_1();
				if (!sTRProcessDAL_.IsStatusChanged(mobjModel))
				{
					BlnFirstTime = !BlnFirstTime;
				}
				if (BlnFirstTime)
				{
					if (AllowProcee())
					{
						grpDispatch.Enabled = true;
						grpReceive.Enabled = true;
						if (mobjControlList["AllowDispatchAll"] == null)
						{
							btnDispatchCopy.Enabled = false;
						}
						else
						{
							btnDispatchCopy.Enabled = true;
						}
						if (mobjControlList["AllowReceiveAll"] == null)
						{
							btnReceivedCopy.Enabled = false;
						}
						else
						{
							btnReceivedCopy.Enabled = true;
						}
						FillOjects();
						if (blnIsHOAccount)
						{
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetValue(21).ToString(), "Adjustment", TextCompare: false) == 0)
							{
								BlnIsUpdateAdjustment = true;
								FillAdjustmentGrid();
								EnabelDisableAdjustmentCols();
								ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
							}
							else
							{
								BlnIsUpdateAdjustment = false;
								FillProductsGrid();
							}
						}
						else
						{
							ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
							if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetValue(21).ToString(), "Inventory Update", TextCompare: false) == 0) & optDispatchFilter.Checked)
							{
								BlnIsUpdateAdjustment = true;
								FillAdjustmentGrid();
								grdNewSTR.Enabled = false;
								btnSetShop.Enabled = false;
								btnShiftQuantity.Enabled = false;
								lstReceivingShops.Enabled = false;
							}
							else
							{
								BlnIsUpdateAdjustment = false;
								FillProductsGrid();
								if (optDispatchFilter.Checked)
								{
									if (blnDisallowDispatchQty)
									{
										btnDispatchCopy_Click(null, null);
										txtDispatchedProducts.Enabled = false;
										SessionControl.Enabled = false;
									}
									else
									{
										txtDispatchedProducts.Enabled = true;
										SessionControl.Enabled = true;
									}
									grpReceive.Enabled = false;
									dtpDispatchDateShow.Value = CBOCollectionDAL.GetServerDateTime().Date;
									lblDispatchStatus.Text = "Dispatched";
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(lblDispatchPerson.Text.Trim(), "", TextCompare: false) == 0)
									{
										lblDispatchPerson.Text = ModUtlVariables.gObjUserInfo.UserName;
									}
									SessionControl.PhysicalInvChecks = new PhysicalInventoryChecks();
									SessionControl.PhysicalInvChecks.SessionSTR = grdAllRecords.GetValue(2).ToString() + "_D";
									SessionControl.STRAction = "Dispatch";
									IsDispatch = true;
								}
								else
								{
									if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f"), "2", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Block_Adjustment"), "True", TextCompare: false) == 0) | isTalkTimeSTR)
									{
										btnReceivedCopy_Click(null, null);
										grdDispatchReceipt.AllowEdit = InheritableBoolean.False;
										if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f"), "3", TextCompare: false) == 0)
										{
											grdDispatchReceipt.AllowEdit = InheritableBoolean.True;
											int num = grdDispatchReceipt.RootTable.Columns.Count - 1;
											int num2 = 0;
											while (true)
											{
												int num3 = num2;
												int num4 = num;
												if (num3 > num4)
												{
													break;
												}
												grdDispatchReceipt.RootTable.Columns[num2].EditType = EditType.NoEdit;
												num2++;
											}
											grdDispatchReceipt.RootTable.Columns[7].EditType = EditType.TextBox;
										}
										txtReceiveProducts.Enabled = false;
										btnReceivedCopy.Enabled = false;
										lblReceivedBy.Enabled = false;
										lblRecStatusShow.Enabled = false;
									}
									else
									{
										txtReceiveProducts.Enabled = true;
										if (mobjControlList["AllowReceiveAll"] == null)
										{
											btnReceivedCopy.Enabled = false;
										}
										else
										{
											btnReceivedCopy.Enabled = true;
										}
										lblReceivedBy.Enabled = true;
										lblRecStatusShow.Enabled = true;
									}
									lblRecStatusShow.Text = "Received";
									IsDispatch = false;
									grpDispatch.Enabled = false;
									dtpReceiveDate.Value = CBOCollectionDAL.GetServerDateTime().Date;
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(lblReceivedBy.Text.Trim(), "", TextCompare: false) == 0)
									{
										lblReceivedBy.Text = ModUtlVariables.gObjUserInfo.UserName;
									}
									SessionControl.PhysicalInvChecks = new PhysicalInventoryChecks();
									SessionControl.PhysicalInvChecks.SessionSTR = grdAllRecords.GetValue(2).ToString() + "_R";
									SessionControl.STRAction = "Receive";
								}
							}
						}
					}
					else
					{
						ShowReadOnlyData();
						SetNavigationButtons(global::Utility.Utility.EnumDataMode.New);
						ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
					}
				}
				else if (IsValidate())
				{
					DialogResult dialogResult = DialogResult.Yes;
					if (TabSTRProcess.SelectedTab == TabPgSTRReceiver)
					{
						if (!optDispatchFilter.Checked)
						{
							double num5 = Conversions.ToDouble(grdDispatchReceipt.GetTotal(grdDispatchReceipt.RootTable.Columns[8], AggregateFunction.Sum));
							double num6 = Conversions.ToDouble(grdDispatchReceipt.GetTotal(grdDispatchReceipt.RootTable.Columns[11], AggregateFunction.Sum));
							dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(Conversions.ToString(Interaction.IIf((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(lblDispatchStatus.Text, "In Process", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(lblRecStatusShow.Text, "In Process", TextCompare: false) == 0), ModUtlGlobalFunctions.GetMessageString("gMsgSTRSaveInProcess"), RuntimeHelpers.GetObjectValue(Interaction.IIf(num5 != num6, ModUtlGlobalFunctions.GetMessageString("gMsgValidateRecevQty") + ModUtlGlobalFunctions.GetMessageString("gMsgSTRUpdation"), ModUtlGlobalFunctions.GetMessageString("gMsgSTRUpdation"))))), MessageBoxDefaultButton.Button1);
						}
						else
						{
							dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(Conversions.ToString(Interaction.IIf((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(lblDispatchStatus.Text, "In Process", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(lblRecStatusShow.Text, "In Process", TextCompare: false) == 0), ModUtlGlobalFunctions.GetMessageString("gMsgSTRSaveInProcess"), ModUtlGlobalFunctions.GetMessageString("gMsgSTRUpdation"))), MessageBoxDefaultButton.Button1);
						}
					}
					else
					{
						dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(Conversions.ToString(Interaction.IIf((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(lblDispatchStatus.Text, "In Process", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(lblRecStatusShow.Text, "In Process", TextCompare: false) == 0), ModUtlGlobalFunctions.GetMessageString("gMsgSTRSaveInProcess"), ModUtlGlobalFunctions.GetMessageString("gMsgSTRUpdation"))), MessageBoxDefaultButton.Button1);
					}
					if (dialogResult == DialogResult.Yes)
					{
						if (!UpdateSTRByLogedUser())
						{
							blnIsFormLoading = true;
							FillSTRGrid();
							blnIsFormLoading = false;
							if ((grdAllRecords.RecordCount > 0 && !blnIsFormLoading) ? true : false)
							{
								FillLinkedSTRsListBox();
								FillOjects();
							}
							TabSTRProcess.Selecting -= TabSTRProcess_Selecting;
							TabSTRProcess.SelectedTab = TabPgSTRViewer;
							TabSTRProcess.Selecting += TabSTRProcess_Selecting;
							ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
						}
						IsSetShopClicked = false;
					}
					else
					{
						BlnFirstTime = !BlnFirstTime;
						if (optDispatchFilter.Checked)
						{
							lblDispatchStatus.Text = "Dispatched";
						}
						else
						{
							lblRecStatusShow.Text = "Received";
						}
						if (optDispatchFilter.Checked)
						{
							if (blnDisallowDispatchQty)
							{
								SessionControl.Enabled = false;
							}
							else
							{
								SessionControl.Enabled = true;
							}
						}
					}
				}
				else
				{
					BlnFirstTime = !BlnFirstTime;
				}
				end_IL_0002:;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex2.Message, ModUtlGlobalFunctions.GetMessageString("gstrMsgDuplicateName"), TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
				}
				else
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex2.Message, ModUtlGlobalFunctions.GetMessageString("gstrMsgDuplicateCode"), TextCompare: false) != 0)
					{
						throw ex2;
					}
					ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
				}
				ProjectData.ClearProjectError();
			}
			bool result = default(bool);
			return result;
		}
	}

	bool IGeneral.Update(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Update
		return this.Update(Condition);
	}

	public static string CreateToken(string message, string secret)
	{
		string result = default(string);
		try
		{
			secret = ((secret != null) ? secret : "");
			object instance = new ASCIIEncoding();
			object[] array = new object[1] { secret };
			object[] arguments = array;
			bool[] array2 = new bool[1] { true };
			object obj = NewLateBinding.LateGet(instance, null, "GetBytes", arguments, null, null, array2);
			if (array2[0])
			{
				secret = (string)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[0]), typeof(string));
			}
			byte[] key = (byte[])obj;
			object[] array3 = new object[1] { message };
			object[] arguments2 = array3;
			array2 = new bool[1] { true };
			object obj2 = NewLateBinding.LateGet(instance, null, "GetBytes", arguments2, null, null, array2);
			if (array2[0])
			{
				message = (string)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(string));
			}
			byte[] buffer = (byte[])obj2;
			HMACSHA256 hMACSHA = new HMACSHA256(key);
			byte[] inArray = hMACSHA.ComputeHash(buffer);
			result = Convert.ToBase64String(inArray);
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	[DebuggerStepThrough]
	[AsyncStateMachine(typeof(VB_0024StateMachine_1_GeneratePO))]
	private Task GeneratePO(POAPI.str s, string strNumber)
	{
		VB_0024StateMachine_1_GeneratePO stateMachine = default(VB_0024StateMachine_1_GeneratePO);
		stateMachine._0024VB_0024Me = this;
		stateMachine._0024VB_0024Local_s = s;
		stateMachine._0024VB_0024Local_strNumber = strNumber;
		stateMachine._0024State = -1;
		stateMachine._0024Builder = AsyncTaskMethodBuilder.Create();
		stateMachine._0024Builder.Start(ref stateMachine);
		return stateMachine._0024Builder.Task;
	}

	private bool UpdateSTRByLogedUser()
	{
		checked
		{
			try
			{
				STRProcessDAL_1 sTRProcessDAL_ = new STRProcessDAL_1();
				List<STRProcess> list = new List<STRProcess>();
				string text = "";
				int num = 0;
				DateTime dtCheckDate = default(DateTime);
				if (TabSTRProcess.SelectedTab != TabPgSTRAdjustment)
				{
					DataTable dataTable = (DataTable)grdDispatchReceipt.DataSource;
					int num2 = dataTable.Rows.Count - 1;
					int num3 = 0;
					while (true)
					{
						int num4 = num3;
						int num5 = num2;
						if (num4 > num5)
						{
							break;
						}
						STRProcess sTRProcess = new STRProcess();
						STRProcess sTRProcess2 = sTRProcess;
						sTRProcess2.ProductItemId = dataTable.Rows[num3][1].ToString();
						sTRProcess2.STRID = dataTable.Rows[num3][14].ToString();
						sTRProcess2.CartoonNumber = dataTable.Rows[num3][7].ToString();
						if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable.Rows[num3][8].ToString(), "", TextCompare: false) == 0) | Information.IsDBNull(dataTable.Rows[num3][8].ToString()))
						{
							sTRProcess2.DispatchQty = 0.0;
						}
						else
						{
							sTRProcess2.DispatchQty = Conversions.ToDouble(dataTable.Rows[num3][8].ToString());
						}
						sTRProcess2.DispatchShopId = grdAllRecords.GetRow().Cells[12].Text;
						sTRProcess2.ReceiveShopId = grdAllRecords.GetRow().Cells[17].Text;
						if (sTRProcess2.DispatchQty > 0.0)
						{
							string s = dataTable.Rows[num3][10].ToString();
							STRProcess sTRProcess3 = sTRProcess2;
							double result = sTRProcess3.ProductPrice;
							double.TryParse(s, out result);
							sTRProcess3.ProductPrice = result;
							sTRProcess2.ProductPrice /= sTRProcess2.DispatchQty;
						}
						if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable.Rows[num3][11].ToString(), "", TextCompare: false) == 0) | Information.IsDBNull(dataTable.Rows[num3][11].ToString()))
						{
							sTRProcess2.ReceiveQty = 0.0;
						}
						else
						{
							sTRProcess2.ReceiveQty = Conversions.ToDouble(dataTable.Rows[num3][11].ToString());
						}
						sTRProcess2.ReceiveShopId = grdAllRecords.GetRow().Cells[17].Text;
						if (sTRProcess2.ReceiveQty > 0.0)
						{
							sTRProcess2.ProductPrice = Conversions.ToDouble(dataTable.Rows[num3][13].ToString());
							sTRProcess2.ProductPrice /= sTRProcess2.ReceiveQty;
						}
						if (num3 == 0)
						{
							sTRProcess2.CurrentUserID = Conversions.ToInteger(ModUtlVariables.gObjUserInfo.UserID.ToString());
							sTRProcess2.StrMasterID = grdAllRecords.GetRow().Cells[0].Text;
							sTRProcess2.DispatchedDate = dtpDispatchDateShow.Value.Date;
							sTRProcess2.DispatchStatus = lblDispatchStatus.Text.ToString();
							sTRProcess2.DeliveryMode = lblDeliveryModeInput.Text.ToString();
							sTRProcess2.RefNumber = txtDispatchRefNo.Text.Trim();
							sTRProcess2.LogisticPartnerID = Conversions.ToInteger(ddlLogisticPartner.SelectedValue);
							sTRProcess2.ConsignmentNo = txtConsignmentNo.Text.Trim();
							sTRProcess2.Boxes = txtBoxes.Text.Trim();
							sTRProcess2.Weight = txtWeight.Text.Trim();
							sTRProcess2.VehicleNo = txtVehicleNo.Text.Trim();
							sTRProcess2.DriverName = txtDriverName.Text.Trim();
							sTRProcess2.GatePassNo = (int)Math.Round(Conversion.Val(txtGatePass.Text.Trim()));
							sTRProcess2.ReceiveDate = dtpReceiveDate.Value.Date;
							sTRProcess2.ReceiptStatus = lblRecStatusShow.Text.ToString();
							if (grpDispatch.Enabled)
							{
								text = "Dispatch";
								num = Conversions.ToInteger(grdAllRecords.GetRow().Cells[12].Text);
								dtCheckDate = dtpDispatchDateShow.Value;
							}
							else if (grpReceive.Enabled)
							{
								text = "Receive";
								num = Conversions.ToInteger(grdAllRecords.GetRow().Cells[17].Text);
								dtCheckDate = dtpReceiveDate.Value;
							}
						}
						sTRProcess2.ActivityLog.ScreenTitle = "frmSTRProcess_1";
						sTRProcess2.ActivityLog.LogGroup = "InventoryMgmt";
						sTRProcess2.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
						sTRProcess2 = null;
						list.Add(sTRProcess);
						num3++;
					}
				}
				else if ((TabSTRProcess.SelectedTab == TabPgSTRAdjustment && blnIsHOAccount) ? true : false)
				{
					DataTable dataTable2 = (DataTable)grdSTRAdjustment.DataSource;
					int num6 = dataTable2.Rows.Count - 1;
					int num3 = 0;
					while (true)
					{
						int num7 = num3;
						int num5 = num6;
						if (num7 > num5)
						{
							break;
						}
						STRProcess sTRProcess4 = new STRProcess();
						STRProcess sTRProcess5 = sTRProcess4;
						sTRProcess5.StrMasterID = grdAllRecords.GetRow().Cells[0].Text;
						sTRProcess5.STRItemAdjustmentID = Conversions.ToDouble(dataTable2.Rows[num3][0].ToString());
						sTRProcess5.STRID = dataTable2.Rows[num3][1].ToString();
						sTRProcess5.ProductItemId = dataTable2.Rows[num3][2].ToString();
						if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable2.Rows[num3][7].ToString(), "", TextCompare: false) == 0) | Information.IsDBNull(dataTable2.Rows[num3][7].ToString()))
						{
							sTRProcess5.dblSwapped = 0.0;
						}
						else
						{
							sTRProcess5.dblSwapped = Conversions.ToDouble(dataTable2.Rows[num3][7].ToString());
						}
						if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable2.Rows[num3][8].ToString(), "", TextCompare: false) == 0) | Information.IsDBNull(dataTable2.Rows[num3][8].ToString()))
						{
							sTRProcess5.dblLoss = 0.0;
						}
						else
						{
							sTRProcess5.dblLoss = Conversions.ToDouble(dataTable2.Rows[num3][8].ToString());
						}
						if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable2.Rows[num3][9].ToString(), "", TextCompare: false) == 0) | Information.IsDBNull(dataTable2.Rows[num3][9].ToString()))
						{
							sTRProcess5.dblAdjustment = 0.0;
						}
						else
						{
							sTRProcess5.dblAdjustment = Conversions.ToDouble(dataTable2.Rows[num3][9].ToString());
						}
						if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable2.Rows[num3][10].ToString(), "", TextCompare: false) == 0) | Information.IsDBNull(dataTable2.Rows[num3][10].ToString()))
						{
							sTRProcess5.dblNewSTRQty = 0.0;
						}
						else
						{
							sTRProcess5.dblNewSTRQty = Conversions.ToDouble(dataTable2.Rows[num3][10].ToString());
						}
						if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable2.Rows[num3][11].ToString(), "", TextCompare: false) == 0) | Information.IsDBNull(dataTable2.Rows[num3][11].ToString()))
						{
							sTRProcess5.dblTotalSTRQty = 0.0;
						}
						else
						{
							sTRProcess5.dblTotalSTRQty = Conversions.ToDouble(dataTable2.Rows[num3][11].ToString());
						}
						if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable2.Rows[num3][13].ToString(), "", TextCompare: false) == 0) | Information.IsDBNull(dataTable2.Rows[num3][13].ToString()))
						{
							sTRProcess5.dblSTRShopAdjustment = 0.0;
						}
						else
						{
							sTRProcess5.dblSTRShopAdjustment = Conversions.ToDouble(dataTable2.Rows[num3][13].ToString());
						}
						sTRProcess5.DispatchShopId = grdAllRecords.GetRow().Cells[12].Text;
						sTRProcess5.ReceiveShopId = grdAllRecords.GetRow().Cells[17].Text;
						sTRProcess5.ActivityLog.ScreenTitle = "frmSTRProcess_1";
						sTRProcess5.ActivityLog.LogGroup = "InventoryMgmt";
						sTRProcess5.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
						sTRProcess5 = null;
						list.Add(sTRProcess4);
						num3++;
					}
					text = "Adjustment";
					num = 0;
					if (grdNewSTR.RowCount > 0)
					{
						DataTable dataTable3 = (DataTable)grdNewSTR.DataSource;
						DataTable dataTable4 = new DataTable();
						dataTable4.Columns.Add("StrMasterID");
						dataTable4.Columns.Add("IssueDate");
						dataTable4.Columns.Add("CurrentUserID");
						dataTable4.Columns.Add("ProductItemId");
						dataTable4.Columns.Add("DispatchQty");
						dataTable4.Columns.Add("DispatchedDate");
						dataTable4.Columns.Add("DispatchShopId");
						dataTable4.Columns.Add("DispatchUserID");
						dataTable4.Columns.Add("ReceiveShopId");
						dataTable4.Columns.Add("DeliveryMode");
						int num8 = dataTable3.Rows.Count - 1;
						num3 = 0;
						while (true)
						{
							int num9 = num3;
							int num5 = num8;
							if (num9 > num5)
							{
								break;
							}
							DataRow dataRow = dataTable4.NewRow();
							dataRow["StrMasterID"] = grdAllRecords.GetRow().Cells[1].Text;
							dataRow["IssueDate"] = RuntimeHelpers.GetObjectValue(grdAllRecords.GetRow().Cells[10].Value);
							dataRow["CurrentUserID"] = ModUtlVariables.gObjUserInfo.UserID.ToString();
							dataRow["DispatchedDate"] = RuntimeHelpers.GetObjectValue(grdAllRecords.GetRow().Cells[11].Value);
							dataRow["DispatchShopId"] = grdAllRecords.GetRow().Cells[12].Text;
							dataRow["ProductItemId"] = dataTable3.Rows[num3][0].ToString();
							dataRow["DispatchQty"] = dataTable3.Rows[num3][3].ToString();
							dataRow["DeliveryMode"] = dataTable3.Rows[num3][8].ToString();
							dataRow["ReceiveShopId"] = dataTable3.Rows[num3][6].ToString();
							dataRow["DispatchUserID"] = ModUtlVariables.gObjUserInfo.UserID.ToString();
							dataTable4.Rows.Add(dataRow);
							num3++;
						}
						ObjDataView = dataTable4.DefaultView;
						ObjDataView.Sort = "DispatchShopId";
					}
					dtCheckDate = Conversions.ToDate(grdAllRecords.GetRow().Cells[11].Value);
				}
				else if ((TabSTRProcess.SelectedTab == TabPgSTRAdjustment && !blnIsHOAccount) ? true : false)
				{
					DataTable dataTable5 = (DataTable)grdSTRAdjustment.DataSource;
					int num10 = dataTable5.Rows.Count - 1;
					int num3 = 0;
					while (true)
					{
						int num11 = num3;
						int num5 = num10;
						if (num11 > num5)
						{
							break;
						}
						STRProcess sTRProcess6 = new STRProcess();
						STRProcess sTRProcess7 = sTRProcess6;
						sTRProcess7.ProductItemId = dataTable5.Rows[num3][2].ToString();
						sTRProcess7.DispatchShopId = grdAllRecords.GetRow().Cells[12].Text;
						sTRProcess7.ReceiveShopId = grdAllRecords.GetRow().Cells[17].Text;
						sTRProcess7.STRID = dataTable5.Rows[num3][1].ToString();
						if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable5.Rows[num3][7].ToString(), "", TextCompare: false) == 0) | Information.IsDBNull(dataTable5.Rows[num3][7].ToString()))
						{
							sTRProcess7.dblSwapped = 0.0;
						}
						else
						{
							sTRProcess7.dblSwapped = Conversions.ToDouble(dataTable5.Rows[num3][7].ToString());
						}
						if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable5.Rows[num3][8].ToString(), "", TextCompare: false) == 0) | Information.IsDBNull(dataTable5.Rows[num3][8].ToString()))
						{
							sTRProcess7.dblLoss = 0.0;
						}
						else
						{
							sTRProcess7.dblLoss = Conversions.ToDouble(dataTable5.Rows[num3][8].ToString());
						}
						if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable5.Rows[num3][9].ToString(), "", TextCompare: false) == 0) | Information.IsDBNull(dataTable5.Rows[num3][9].ToString()))
						{
							sTRProcess7.dblAdjustment = 0.0;
						}
						else
						{
							sTRProcess7.dblAdjustment = Conversions.ToDouble(dataTable5.Rows[num3][9].ToString());
						}
						if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable5.Rows[num3][10].ToString(), "", TextCompare: false) == 0) | Information.IsDBNull(dataTable5.Rows[num3][10].ToString()))
						{
							sTRProcess7.dblNewSTRQty = 0.0;
						}
						else
						{
							sTRProcess7.dblNewSTRQty = Conversions.ToDouble(dataTable5.Rows[num3][10].ToString());
						}
						if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable5.Rows[num3][11].ToString(), "", TextCompare: false) == 0) | Information.IsDBNull(dataTable5.Rows[num3][11].ToString()))
						{
							sTRProcess7.dblTotalSTRQty = 0.0;
						}
						else
						{
							sTRProcess7.dblTotalSTRQty = Conversions.ToDouble(dataTable5.Rows[num3][11].ToString());
						}
						if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable5.Rows[num3][13].ToString(), "", TextCompare: false) == 0) | Information.IsDBNull(dataTable5.Rows[num3][13].ToString()))
						{
							sTRProcess7.dblSTRShopAdjustment = 0.0;
						}
						else
						{
							sTRProcess7.dblSTRShopAdjustment = Conversions.ToDouble(dataTable5.Rows[num3][13].ToString());
						}
						sTRProcess7.DispatchShopId = grdAllRecords.GetRow().Cells[12].Text;
						sTRProcess7.ReceiveShopId = grdAllRecords.GetRow().Cells[17].Text;
						string s2 = dataTable5.Rows[num3][13].ToString();
						STRProcess sTRProcess3 = sTRProcess7;
						double result = sTRProcess3.DispatchQty;
						double.TryParse(s2, out result);
						sTRProcess3.DispatchQty = result;
						sTRProcess7.StrMasterID = grdAllRecords.GetRow().Cells[0].Text;
						sTRProcess7.ActivityLog.ScreenTitle = "frmSTRProcess_1";
						sTRProcess7.ActivityLog.LogGroup = "InventoryMgmt";
						sTRProcess7.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
						sTRProcess7 = null;
						list.Add(sTRProcess6);
						num3++;
					}
					dtCheckDate = Conversions.ToDate(grdAllRecords.GetRow().Cells[11].Value);
					text = "Adjustment-Dispatch";
					num = 0;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, "Adjustment", TextCompare: false) == 0)
				{
					sTRProcessDAL_.DispatchUpdate(list, text, num, dtCheckDate, ObjDataView);
					try
					{
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("SendSMS").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
						{
							objdall.SendSMS("SMS-PSTR-003", Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("?StrNumber?=" + lblSTRNumber.Text.ToString().Trim(), ";?DispatchShop?="), lblDipatchShop.Text.ToString().Trim()), ";?ReceiveShop?="), lblReceiveShop.Text.ToString().Trim()), ";?AdjustmentDate?="), dtCheckDate.ToString("d")), ";?AdjustmentValue?="), NewLateBinding.LateGet(null, typeof(Math), "Abs", new object[1] { Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(grdSTRAdjustment.GetTotal(grdSTRAdjustment.RootTable.Columns[5], AggregateFunction.Sum), grdSTRAdjustment.GetTotal(grdSTRAdjustment.RootTable.Columns[6], AggregateFunction.Sum)) }, null, null, null)), "")));
						}
					}
					catch (Exception ex)
					{
						ProjectData.SetProjectError(ex);
						Exception ex2 = ex;
						ProjectData.ClearProjectError();
					}
				}
				else
				{
					sTRProcessDAL_.DispatchUpdate(list, text, num, dtCheckDate, null, null, isAuto: false, MyProject.Forms.frmPurchaseReturn.dtProductBatchDetail);
					if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ShopIdForEconnectCustomer"), list[0].ReceiveShopId, TextCompare: false) == 0) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("tessystemIntegration").ToUpper(), "TRUE", TextCompare: false) == 0))
					{
						string systemConfigurationValue = global::Utility.Utility.GetSystemConfigurationValue("tesSystemsecretKey");
						if (!string.IsNullOrEmpty(systemConfigurationValue))
						{
							if (!string.IsNullOrEmpty(global::Utility.Utility.GetSystemConfigurationValue("tesApiLinkForPO")))
							{
								POAPI.str str = new POAPI.str();
								List<POAPI.productsClass> list2 = new List<POAPI.productsClass>();
								POAPI.productsClass[] array = new POAPI.productsClass[list.Count - 1 + 1];
								Dictionary<string, string> dictionary = new Dictionary<string, string>();
								POAPI.productsClass productsClass = new POAPI.productsClass();
								List<POAPI.attributesClass> list3 = new List<POAPI.attributesClass>();
								POAPI.attributesClass attributesClass = new POAPI.attributesClass();
								DataRow dataRow2 = null;
								int num12 = 0;
								string strSql;
								foreach (STRProcess item in list)
								{
									strSql = "Select tblDefProducts.Product_code,item_name,Average_cost,tblDefCombinitions.field_name As color,tblDefSizes.field_name As Size,case when (isnull(config_value,'') <> '') then case when (tblDefLineItems.IsAssortmentEnabled = 1) then config_value+tblDefProducts.Product_Code+'-'+tblDefSizes.field_code+'-'+ tblDefCombinitions.field_code  else config_value+tblDefProducts.Product_Code End else '' end as image_url from tblDefProducts inner join tblProductItem on tblProductItem.Product_ID = tblDefProducts.product_id inner join tblDefLineItems on tblDefLineItems.line_item_id = tblDefProducts.line_item_id inner join tblDefCombinitions on tblDefCombinitions.combinition_id = tblProductItem.Combinition_id and tblDefProducts.line_item_id = tblDefCombinitions.line_item_id inner join tblDefSizes on tblDefSizes.size_id = tblProductItem.Size_ID and tblDefProducts.line_item_id = tblDefSizes.line_item_id left outer join tblRcmsConfiguration on tblRcmsConfiguration.config_name = 'ProductImagePath' where Product_Item_ID =  " + item.ProductItemId;
									dataRow2 = new DALReports().ReturnDataRow(strSql);
									productsClass.sku = Conversions.ToString(dataRow2["Product_code"]);
									productsClass.qty = (int)Math.Round(item.DispatchQty);
									productsClass.unit_cost = Conversions.ToDouble(dataRow2["Average_cost"]);
									productsClass.item_name = Conversions.ToString(dataRow2["item_name"]);
									productsClass.selling_price = Conversions.ToString(item.ProductPrice);
									attributesClass.name = "color";
									attributesClass.value = Conversions.ToString(dataRow2["color"]);
									list3.Add(attributesClass);
									attributesClass = new POAPI.attributesClass();
									attributesClass.name = "Size";
									attributesClass.value = Conversions.ToString(dataRow2["Size"]);
									list3.Add(attributesClass);
									productsClass.attributes = list3.ToArray();
									productsClass.serialised = 0;
									productsClass.reorder_level = 20;
									productsClass.thumbnail_url = Conversions.ToString(dataRow2["image_url"]);
									productsClass.exp_date_applicable = 0;
									list2.Add(productsClass);
									array[num12] = productsClass;
									num12++;
									list3 = new List<POAPI.attributesClass>();
									productsClass = new POAPI.productsClass();
								}
								str.products = array;
								str.supplier_id = Conversions.ToString(num);
								POAPI.supplierClass supplierClass = new POAPI.supplierClass();
								strSql = "Select shop_name,Address,phone1,phone2,shop_email,field_name As city from tblDefShops inner join tblDefCities on tblDefCities.city_id = tblDefShops.city_id where shop_id = " + Conversions.ToString(num);
								dataRow2 = new DALReports().ReturnDataRow(strSql);
								supplierClass.supplier_name = Conversions.ToString(dataRow2["shop_name"]);
								supplierClass.supplier_id = Conversions.ToString(num);
								supplierClass.street_address = Conversions.ToString(dataRow2["Address"]);
								supplierClass.city = Conversions.ToString(dataRow2["city"]);
								supplierClass.contact_no_1 = Conversions.ToString(dataRow2["phone1"]);
								supplierClass.contact_no_2 = Conversions.ToString(dataRow2["phone2"]);
								supplierClass.email = Conversions.ToString(dataRow2["shop_email"]);
								str.supplier = supplierClass;
								str.delivery_mode = "SEND";
								str.user_id = Conversions.ToString(ModUtlVariables.gObjUserInfo.UserID);
								str.po_ref = "";
								str.str_no = list[0].StrMasterID;
								string strNumber = "STR Number " + list[0].StrMasterID;
								GeneratePO(str, strNumber);
							}
							else
							{
								ModUtlGlobalFunctions.ShowValidationMessage("API link is not available.");
							}
						}
						else
						{
							ModUtlGlobalFunctions.ShowValidationMessage("Secret key is not available.");
						}
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strMSQForInProcess, "", TextCompare: false) == 0)
					{
						try
						{
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("SendSMS").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
							{
								if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, "Dispatch", TextCompare: false) == 0)
								{
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("IsEnableMobileSMS").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
									{
										objdall.SendSMS("SMS-PSTR-001", Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("?StrNumber?=" + lblSTRNumber.Text.ToString().Trim(), ";?DispatchShop?="), lblDipatchShop.Text.ToString().Trim()), ";?ReceiveShop?="), lblReceiveShop.Text.ToString().Trim()), ";?DispatchDate?="), dtCheckDate.ToString("d")), ";?DispatchValue?="), grdDispatchReceipt.GetTotal(grdDispatchReceipt.RootTable.Columns[8], AggregateFunction.Sum)), ";?Amount?="), NewLateBinding.LateGet(null, typeof(Math), "Round", new object[2]
										{
											RuntimeHelpers.GetObjectValue(grdDispatchReceipt.GetTotal(grdDispatchReceipt.RootTable.Columns[10], AggregateFunction.Sum)),
											2
										}, null, null, null)), "")));
									}
								}
								else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("IsEnableMobileSMS").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
								{
									objdall.SendSMS("SMS-PSTR-002", Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("?StrNumber?=" + lblSTRNumber.Text.ToString().Trim(), ";?DispatchShop?="), lblDipatchShop.Text.ToString().Trim()), ";?ReceiveShop?="), lblReceiveShop.Text.ToString().Trim()), ";?ReceivedDate?="), dtCheckDate.ToString("d")), ";?ReceivedValue?="), grdDispatchReceipt.GetTotal(grdDispatchReceipt.RootTable.Columns[11], AggregateFunction.Sum)), ";?Amount?="), NewLateBinding.LateGet(null, typeof(Math), "Round", new object[2]
									{
										RuntimeHelpers.GetObjectValue(grdDispatchReceipt.GetTotal(grdDispatchReceipt.RootTable.Columns[10], AggregateFunction.Sum)),
										2
									}, null, null, null)), "")));
									double num13 = Conversions.ToDouble(grdDispatchReceipt.GetTotal(grdDispatchReceipt.RootTable.Columns[8], AggregateFunction.Sum));
									double num14 = Conversions.ToDouble(grdDispatchReceipt.GetTotal(grdDispatchReceipt.RootTable.Columns[11], AggregateFunction.Sum));
									if (num13 > num14)
									{
										objdall.SendSMS("SMS-PSTR-004", "?ShopName?=" + lblReceiveShop.Text.ToString().Trim() + ";?QtyStatus?=less;?STRNo?=" + lblSTRNumber.Text.ToString().Trim() + "");
									}
									else if (num13 < num14)
									{
										objdall.SendSMS("SMS-PSTR-004", "?ShopName?=" + lblReceiveShop.Text.ToString().Trim() + ";?QtyStatus?=excess;?STRNo?=" + lblSTRNumber.Text.ToString().Trim() + "");
									}
								}
							}
						}
						catch (Exception ex3)
						{
							ProjectData.SetProjectError(ex3);
							Exception ex4 = ex3;
							ProjectData.ClearProjectError();
						}
					}
					strMSQForInProcess = "";
				}
			}
			catch (Exception ex5)
			{
				ProjectData.SetProjectError(ex5);
				Exception ex6 = ex5;
				throw ex6;
			}
			bool result2 = default(bool);
			return result2;
		}
	}

	private void ShowReadOnlyData()
	{
		try
		{
			if (blnIsHOAccount)
			{
				ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
			}
			FillProductsGrid();
			grpDispatch.Enabled = false;
			grpReceive.Enabled = false;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void FillAdjustmentGrid()
	{
		try
		{
			grdSTRAdjustment.Enabled = true;
			grdNewSTR.Enabled = true;
			btnSetShop.Enabled = true;
			btnShiftQuantity.Enabled = true;
			DataTable dataTable = new STRProcessDAL_1().FillAdjusmentGrid(mobjModel);
			dataTable.Columns.Add("tempColumn");
			grdSTRAdjustment.DataSource = dataTable;
			grdSTRAdjustment.RetrieveStructure();
			ApplyAdjustmentGridSettings();
			if (ObjNewSTRGridControl != null)
			{
				ObjNewSTRGridControl.Rows.Clear();
				grdNewSTR.Refetch();
			}
			grdNewSTR.DataSource = null;
			TabSTRProcess.Selecting -= TabSTRProcess_Selecting;
			TabSTRProcess.SelectedTab = TabPgSTRAdjustment;
			TabSTRProcess.Selecting += TabSTRProcess_Selecting;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void FillProductsGrid()
	{
		try
		{
			DataTable dispatchReceiptData = new STRProcessDAL_1().GetDispatchReceiptData(mobjModel);
			grdDispatchReceipt.DataSource = dispatchReceiptData;
			SessionControl.DispatchProducts = dispatchReceiptData;
			grdDispatchReceipt.RetrieveStructure();
			ApplyDispatchReceiptGridSetting();
			TabSTRProcess.Selecting -= TabSTRProcess_Selecting;
			TabSTRProcess.SelectedTab = TabPgSTRReceiver;
			TabSTRProcess.Selecting += TabSTRProcess_Selecting;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow().Cells[11].Text, "", TextCompare: false) != 0)
			{
				dtpDispatchDateShow.Text = Conversions.ToString(grdAllRecords.GetRow().Cells[11].Value);
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow().Cells[16].Text, "", TextCompare: false) != 0)
			{
				dtpReceiveDate.Text = Conversions.ToString(grdAllRecords.GetRow().Cells[16].Value);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void FillOjects()
	{
		if (blnIsFormLoading)
		{
			return;
		}
		try
		{
			GridEX gridEX = grdAllRecords;
			lblMasterSTRNo.Text = gridEX.GetRow().Cells[1].Value.ToString();
			lblSTRNumber.Text = gridEX.GetRow().Cells[2].Value.ToString();
			lblSTRStatusShow.Text = gridEX.GetRow().Cells[21].Value.ToString();
			lblIssBy.Text = gridEX.GetRow().Cells[24].Value.ToString();
			lblDipatchShop.Text = gridEX.GetRow().Cells[13].Value.ToString();
			lblReceiveShop.Text = gridEX.GetRow().Cells[18].Value.ToString();
			dtpIssueDate.Text = Conversions.ToString(gridEX.GetRow().Cells[10].Value);
			txtComments.Text = gridEX.GetRow().Cells[26].Value.ToString();
			lblDeliveryModeInput.Text = gridEX.GetRow().Cells[27].Value.ToString();
			lblReceivedBy.Text = gridEX.GetRow().Cells[20].Value.ToString();
			lblRecStatusShow.Text = gridEX.GetRow().Cells[19].Value.ToString();
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(gridEX.GetRow().Cells[16].Value.ToString(), "", TextCompare: false) != 0)
			{
				dtpReceiveDate.Text = Conversions.ToString(gridEX.GetRow().Cells[16].Value);
			}
			lblDispatchStatus.Text = gridEX.GetRow().Cells[14].Value.ToString();
			lblDispatchPerson.Text = gridEX.GetRow().Cells[15].Value.ToString();
			lblDispatchDeliveryMode.Text = gridEX.GetRow().Cells[27].Value.ToString();
			txtDispatchRefNo.Text = gridEX.GetRow().Cells[25].Value.ToString();
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(gridEX.GetRow().Cells[11].Value.ToString(), "", TextCompare: false) != 0)
			{
				dtpDispatchDateShow.Text = Conversions.ToString(gridEX.GetRow().Cells[11].Value);
			}
			if ((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1))
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(gridEX.GetRow().Cells[21].Value.ToString(), "Close", TextCompare: false) == 0)
				{
					if (mobjControlList["btnComments"] != null)
					{
						btnComments.Enabled = true;
					}
					if (mobjControlList["btnUpdateDates"] != null)
					{
						btnUpdateDates.Enabled = true;
					}
					btnCancelSTR.Enabled = false;
				}
				else
				{
					btnComments.Enabled = false;
					btnUpdateDates.Enabled = false;
					if (mobjControlList["btnCancelSTR"] != null)
					{
						btnCancelSTR.Enabled = true;
					}
				}
			}
			else
			{
				btnComments.Enabled = false;
				btnUpdateDates.Enabled = false;
				btnCancelSTR.Enabled = false;
			}
			gridEX = null;
			ModUtlVariables.STRDispatchIDs = Convert.ToInt32(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(0)));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void IsSessionAllowed()
	{
		try
		{
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private bool AllowProcee()
	{
		try
		{
			GridEX gridEX = grdAllRecords;
			bool result = true;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(gridEX.GetValue(21).ToString(), "Close", TextCompare: false) == 0)
			{
				result = false;
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSTRCloseConfirm"));
			}
			else if (((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(gridEX.GetValue(21).ToString(), "Open", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(gridEX.GetValue(21).ToString(), "Close", TextCompare: false) == 0)) & blnIsHOAccount)
			{
				result = false;
			}
			else if (optDispatchFilter.Checked & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ddlSTRStatusFilter.Text.Trim(), "Dispatched", TextCompare: false) == 0))
			{
				result = false;
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSTRDispConfirm"));
			}
			else if (OptReceiveFilter.Checked & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ddlSTRStatusFilter.Text.Trim(), "Received", TextCompare: false) == 0))
			{
				result = false;
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSTRRecvConfirm"));
			}
			else if (((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(gridEX.GetValue(21).ToString(), "Open", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(gridEX.GetValue(21).ToString(), "Adjustment", TextCompare: false) == 0)) & OptReceiveFilter.Checked & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(gridEX.GetValue(14).ToString(), "Dispatched", TextCompare: false) != 0))
			{
				result = false;
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSTRNotDispConfirm"));
			}
			else if (blnIsHOAccount & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ddlSTRStatusFilter.Text, "Inventory Update", TextCompare: false) == 0))
			{
				result = false;
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSTRSettedConfirm"));
			}
			gridEX = null;
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void SetNavigation()
	{
		try
		{
			if (grdAllRecords.RecordCount > 1)
			{
				SetNavigationButtons(global::Utility.Utility.EnumDataMode.Edit);
				grdAllRecords.Enabled = true;
			}
			else
			{
				SetNavigationButtons(global::Utility.Utility.EnumDataMode.Disabled);
				grdAllRecords.Enabled = false;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public void SetConfigurationBaseSetting()
	{
	}

	void IGeneral.SetConfigurationBaseSetting()
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetConfigurationBaseSetting
		this.SetConfigurationBaseSetting();
	}

	private void ApplyScreenCustomization()
	{
		try
		{
			string commandText = "SELECT    tblDefScreenCustomization.ControlName  FROM     tblDefScreenCustomization INNER JOIN tblSecurityForm ON   tblDefScreenCustomization.FormID= tblSecurityForm.Form_ID   WHERE tblSecurityForm.FORM_NAME_new='" + Name + "'  AND tblDefScreenCustomization.Hidden=1";
			string text = Conversions.ToString(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null));
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, "", TextCompare: false) == 0)
			{
				text = "btnPrintSTR";
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, "btnSTRPharma", TextCompare: false) == 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("BussinessType").ToUpper(), "Pharmacy".ToUpper(), TextCompare: false) != 0)
			{
				text = "btnPrintSTR";
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, "btnSTRPharmaManufacturer", TextCompare: false) == 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("BussinessType").ToUpper(), "Pharmacy".ToUpper(), TextCompare: false) != 0)
			{
				text = "btnPrintSTR";
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, "btnStrPharmaBatchWise", TextCompare: false) == 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("BussinessType").ToUpper(), "Pharmacy".ToUpper(), TextCompare: false) != 0)
			{
				text = "btnPrintSTR";
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, "btnSTRPharmaDistBatch", TextCompare: false) == 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("BussinessType").ToUpper(), "Pharmacy".ToUpper(), TextCompare: false) != 0)
			{
				text = "btnPrintSTR";
			}
			btnReports.Tag = text;
			btnReports.DropDownItems[text].Visible = false;
			btnReports.Text = btnReports.DropDownItems[text].Text;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private bool NegativeInventory(string msg)
	{
		bool result = default(bool);
		try
		{
			string text = string.Empty;
			GridEXRow[] rows = grdDispatchReceipt.GetRows();
			foreach (GridEXRow gridEXRow in rows)
			{
				double num = Convert.ToDouble(RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(gridEXRow.Cells[8].Value)), 0, RuntimeHelpers.GetObjectValue(gridEXRow.Cells[8].Value))));
				int num2 = checked((int)Convert.ToInt64(RuntimeHelpers.GetObjectValue(gridEXRow.Cells[1].Value)));
				double currentSKUStock = ProductItemDAL.GetCurrentSKUStock(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, num2);
				if (currentSKUStock < num)
				{
					grdDispatchReceipt.MoveTo(gridEXRow);
					grdDispatchReceipt.Focus();
					grdDispatchReceipt.Col = 3;
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, string.Empty, TextCompare: false) == 0)
					{
						text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(gridEXRow.Cells[3].Value, " [Source Qty: "), currentSKUStock), "],[Dispatch Qty: "), num), "]"));
					}
					else if (!text.Contains(Conversions.ToString(gridEXRow.Cells[3].Value)))
					{
						text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text + "\r\n", gridEXRow.Cells[3].Value), " [Source Qty: "), currentSKUStock), "],[Dispatch Qty: "), num), "]"));
					}
				}
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, string.Empty, TextCompare: false) != 0)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(msg, "2", TextCompare: false) == 0)
				{
					if (ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNegativeSourceShopWarning") + "\r\n" + text, MessageBoxDefaultButton.Button2) == DialogResult.No)
					{
						result = false;
						return result;
					}
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(msg, "3", TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNegativeSourceShopValidation") + ".\r\n" + text);
					result = false;
					return result;
				}
			}
			result = true;
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Interaction.MsgBox(ex2.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private void frmSTRProcess_1_FormClosing(object sender, FormClosingEventArgs e)
	{
		try
		{
			ModUtlVariables.gblnShowHelp = false;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmSTRProcess_Load(object sender, EventArgs e)
	{
		try
		{
			ApplyScreenCustomization();
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("WHManagement"), "f").ToString().ToUpper(), "TRUE", TextCompare: false) == 0) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f"), "3", TextCompare: false) == 0))
			{
				btnSTRWithLocationsPrintandscape.Visible = true;
			}
			else
			{
				btnSTRWithLocationsPrintandscape.Visible = false;
			}
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("WHManagement"), "f").ToString().ToUpper(), "TRUE", TextCompare: false) == 0) & (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType != 1) & (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType != 2) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f"), "3", TextCompare: false) == 0))
			{
				LocationMapping.Visible = true;
			}
			else
			{
				LocationMapping.Visible = false;
			}
			blnIsFormLoadMode = true;
			blnDisallowDispatchQty = false;
			blnDisallowReceivingQty = false;
			IsSetShopClicked = false;
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			txtDispatchedProducts.txtProductCode.Mask = ModUtlGlobalFunctions.GetProductCodeMask();
			txtReceiveProducts.txtProductCode.Mask = ModUtlGlobalFunctions.GetProductCodeMask();
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("IsCutomerOldBarcodeEnabled").ToUpper(), "TRUE", TextCompare: false) == 0)
			{
				btnSTRPrintSKU.Visible = true;
			}
			else
			{
				btnSTRPrintSKU.Visible = false;
			}
			blnIsHOAccount = false;
			FormSettingByLoggedUser();
			ApplyUserBasedSettings();
			blnIsFormLoading = true;
			FillSTRGrid();
			blnIsFormLoading = false;
			if ((grdAllRecords.RecordCount > 0 && !blnIsFormLoading) ? true : false)
			{
				FillLinkedSTRsListBox();
				FillOjects();
			}
			if (grdAllRecords.RowCount > 0)
			{
				btnFirst.Enabled = true;
				btnNext.Enabled = true;
				btnPrevious.Enabled = true;
				btnLast.Enabled = true;
			}
			else
			{
				btnFirst.Enabled = false;
				btnNext.Enabled = false;
				btnPrevious.Enabled = false;
				btnLast.Enabled = false;
			}
			blnIsComboLoading = true;
			FillCombos();
			blnIsComboLoading = false;
			ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
			SettingNewSTRGrid();
			optRetail.Checked = true;
			optRetail_CheckedChanged(null, null);
			btnSearch.Focus();
			if (!ModUtlVariables.gObjUserInfo.IsCostUser)
			{
				frmReportRetailCostFrame.Visible = false;
				grpShowValues.Visible = false;
			}
			blnIsFormLoadMode = false;
			UiCtrlGridBar1.btnGridReSize.Enabled = true;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("BussinessType").ToUpper(), "Pharmacy".ToUpper(), TextCompare: false) == 0)
			{
				btnSTRPharma.Visible = true;
				chkShowPack.Checked = true;
			}
			else
			{
				btnSTRPharma.Visible = false;
				chkShowPack.Checked = false;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("BussinessType").ToUpper(), "Pharmacy".ToUpper(), TextCompare: false) == 0)
			{
				BtnStrPharmaManufacturer.Visible = true;
				btnStrPharmaBatchWise.Visible = true;
				btnSTRPharmaDistBatch.Visible = true;
				chkShowPack.Checked = true;
			}
			else
			{
				BtnStrPharmaManufacturer.Visible = false;
				btnStrPharmaBatchWise.Visible = false;
				btnSTRPharmaDistBatch.Visible = false;
				chkShowPack.Checked = false;
			}
			int num = 0;
			try
			{
				num = Conversions.ToInteger(global::Utility.Utility.GetSystemConfigurationValue("STR_Print_Option"));
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
			switch (num)
			{
			case 2:
				optProductName.Checked = true;
				break;
			case 3:
				optBoth.Checked = true;
				break;
			default:
				optProductCode.Checked = true;
				break;
			}
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("EnablSignedOrderPrint").ToUpper(), "TRUE", TextCompare: false) == 0) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("SignedOredrWarehouse"), "0", TextCompare: false) != 0))
			{
				btnSTRSignedOrderReport.Visible = true;
			}
			else
			{
				btnSTRSignedOrderReport.Visible = false;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("IsMaxisIntegrationEnabled").ToString().ToUpper(), "TRUE", TextCompare: false) != 0)
			{
				return;
			}
			DataTable dataTable = (DataTable)grdAllRecords.DataSource;
			if ((dataTable != null && dataTable.Rows.Count > 0) ? true : false)
			{
				DataRow[] array = dataTable.Select("[Dispatch status] = 'Awaited' and comments = 'Web Generated STR, Not enough quantity to dispatch'");
				if (array.Length > 0)
				{
					ModUtlGlobalFunctions.ShowInformationMessage("There is some pending STR generated based on Click and Collect request from Online Orders. STRs couldn't proceed due to insufficient stock at dispatch shops.");
				}
			}
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnSave_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				Button button = (Button)sender;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnUpdate.Name, TextCompare: false) == 0)
				{
					isInprocess = false;
					if (OptReceiveFilter.Checked)
					{
						short num = (short)(grdDispatchReceipt.RecordCount - 1);
						short num2 = 0;
						while (true)
						{
							short num3 = num2;
							short num4 = num;
							if (num3 > num4)
							{
								break;
							}
							num2 = (short)unchecked(num2 + 1);
						}
					}
					Update();
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnInProcess.Name, TextCompare: false) == 0)
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(lblRecStatusShow.Text, "Awaited", TextCompare: false) == 0)
					{
						lblDispatchStatus.Text = "In Process";
					}
					else
					{
						if (!((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(lblRecStatusShow.Text, "Received", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(lblRecStatusShow.Text, "In Process", TextCompare: false) == 0)))
						{
							throw new Exception("STR Status is not recognized. Please close your screen, re-open and perform action again.");
						}
						lblRecStatusShow.Text = "In Process";
					}
					strMSQForInProcess = "InProcess";
					isInprocess = true;
					Update();
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnExit.Name, TextCompare: false) == 0)
				{
					Close();
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
				ProjectData.ClearProjectError();
			}
			finally
			{
				mobjModel = null;
			}
		}
	}

	private void btnFirst_Click(object sender, EventArgs e)
	{
		try
		{
			Button button = (Button)sender;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnFirst.Name, TextCompare: false) == 0)
			{
				grdAllRecords.MoveFirst();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnPrevious.Name, TextCompare: false) == 0)
			{
				grdAllRecords.MovePrevious();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnNext.Name, TextCompare: false) == 0)
			{
				grdAllRecords.MoveNext();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnLast.Name, TextCompare: false) == 0)
			{
				grdAllRecords.MoveLast();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmDiscount_KeyDown(object sender, KeyEventArgs e)
	{
		checked
		{
			try
			{
				if (e.Control & (e.KeyCode == Keys.S))
				{
					if (btnSave.Enabled)
					{
						Save();
					}
				}
				else if (e.Control & (e.KeyCode == Keys.U))
				{
					if (!btnUpdate.Enabled)
					{
						return;
					}
					if (OptReceiveFilter.Checked)
					{
						short num = (short)(grdDispatchReceipt.RecordCount - 1);
						short num2 = 0;
						while (true)
						{
							short num3 = num2;
							short num4 = num;
							if (num3 > num4)
							{
								break;
							}
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdDispatchReceipt.GetRow(num2).Cells[8].Value.ToString(), string.Empty, TextCompare: false) == 0)
							{
								ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgnullDispatch"));
								return;
							}
							num2 = (short)unchecked(num2 + 1);
						}
					}
					grdSTRAdjustment.UpdateData();
					grdDispatchReceipt.UpdateData();
					isInprocess = false;
					Update();
				}
				else if (e.Control & (e.KeyCode == Keys.D))
				{
					if (btnDelete.Enabled)
					{
						Delete();
					}
				}
				else if (e.Control & (e.KeyCode == Keys.N))
				{
					if (btnNew.Enabled)
					{
						ReSetControls();
					}
				}
				else if (e.Control & (e.KeyCode == Keys.X))
				{
					if (btnExit.Enabled)
					{
						Close();
					}
				}
				else
				{
					if (e.KeyCode != Keys.H || !e.Control || 1 == 0)
					{
						return;
					}
					try
					{
						ModUtlVariables.gblnShowHelp = false;
						if (File.Exists(Application.StartupPath + "\\Help\\CandelaHelp.chm"))
						{
							Help.ShowHelp(this, Application.StartupPath + "\\Help\\CandelaHelp.chm", HelpNavigator.KeywordIndex, "Process STR");
							ModUtlVariables.gblnShowHelp = true;
						}
						else
						{
							ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgHelpFileMissing"));
						}
						return;
					}
					catch (Exception ex)
					{
						ProjectData.SetProjectError(ex);
						Exception ex2 = ex;
						ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
						ProjectData.ClearProjectError();
						return;
					}
				}
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
				ProjectData.ClearProjectError();
			}
		}
	}

	private void grdAllRecords_DoubleClick(object sender, EventArgs e)
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ddlSTRStatusFilter.Text.Trim(), "Received", TextCompare: false) == 0)
			{
				LocationMapping.Enabled = false;
			}
			else
			{
				LocationMapping.Enabled = true;
			}
			if ((grdAllRecords.RecordCount > 0 && grdAllRecords.GetRow().RowType != RowType.TotalRow) ? true : false)
			{
				MyProject.Forms.frmPurchaseReturn.dtProductBatchDetail = null;
				Update();
				FillLogisticPartner();
			}
			IsDispatch = false;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void FormSettingByLoggedUser()
	{
		try
		{
			blnIsFormLoading = true;
			ddlDispatchShopFilter.DataSource = null;
			ddlReceiveShopFilter.DataSource = null;
			if ((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1))
			{
				blnIsHOAccount = true;
				btnComments.Enabled = true;
				grpActivityType.Enabled = false;
				chkISSTRNo.Checked = true;
				btnUpdateDates.Enabled = true;
				FillStatusList();
				grpDispatch.Enabled = false;
				blnIsDispatchFrame = false;
				blnIsReceiptFrame = false;
				ddlDispatchShopFilter.Enabled = true;
				ddlReceiveShopFilter.Enabled = true;
			}
			else
			{
				optDispatchFilter.Checked = true;
				blnIsHOAccount = false;
				ddlDispatchShopFilter.Enabled = false;
				ddlReceiveShopFilter.Enabled = false;
				btnComments.Enabled = false;
				btnCancel.Enabled = false;
				grpActivityType.Enabled = true;
				chkISSTRNo.Checked = false;
				FillStatusList();
				btnUpdateDates.Enabled = false;
				if (optDispatch.Checked)
				{
					grpDispatch.Enabled = true;
					grpReceive.Enabled = true;
					if (mobjControlList["AllowDispatchAll"] == null)
					{
						btnDispatchCopy.Enabled = false;
					}
					else
					{
						btnDispatchCopy.Enabled = true;
					}
					if (mobjControlList["AllowReceiveAll"] == null)
					{
						btnReceivedCopy.Enabled = false;
					}
					else
					{
						btnReceivedCopy.Enabled = true;
					}
					blnIsDispatchOrder = true;
					blnIsDispatchFrame = true;
					blnIsReceiptFrame = false;
				}
				else if (optReceive.Checked)
				{
					grpDispatch.Enabled = false;
					grpReceive.Enabled = true;
					if (mobjControlList["AllowReceiveAll"] == null)
					{
						btnReceivedCopy.Enabled = false;
					}
					else
					{
						btnReceivedCopy.Enabled = true;
					}
					blnIsDispatchOrder = false;
					blnIsDispatchFrame = false;
					blnIsReceiptFrame = true;
				}
			}
			blnIsFormLoading = false;
			ddlLogisticPartner.Visible = false;
			lblLogistic.Visible = false;
			grpLogisticDetail.Visible = false;
			cmdShowLogisticDetail.Visible = false;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void FillStatusList()
	{
		try
		{
			STRProcessDAL_1 sTRProcessDAL_ = new STRProcessDAL_1();
			DataTable statusList = default(DataTable);
			if ((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1))
			{
				string strWhereClause = " WHERE Group_Type = 'Admin' ORDER BY sort_order, field_name ";
				statusList = sTRProcessDAL_.GetStatusList(strWhereClause);
			}
			else if (optDispatchFilter.Checked)
			{
				string strWhereClause = " WHERE Group_Type = 'Dispatch' ORDER BY sort_order, field_name ";
				statusList = sTRProcessDAL_.GetStatusList(strWhereClause);
			}
			else if (OptReceiveFilter.Checked)
			{
				string strWhereClause = " WHERE Group_Type = 'Receive' ORDER BY sort_order, field_name ";
				statusList = sTRProcessDAL_.GetStatusList(strWhereClause);
			}
			DataRow dataRow = statusList.NewRow();
			dataRow["STRStatus_id"] = 0;
			dataRow["field_name"] = ModUtlVariables.gstrComboZeroIndexString;
			statusList.Rows.InsertAt(dataRow, 0);
			ddlSTRStatusFilter.ValueMember = "STRStatus_id";
			ddlSTRStatusFilter.DisplayMember = "field_name";
			ddlSTRStatusFilter.DataSource = statusList;
			ddlSTRStatusFilter.SelectedIndex = 1;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void btnReports_Click(object sender, EventArgs e)
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(btnReports.Tag.ToString(), btnSTRPrintSKU.Name, TextCompare: false) == 0)
			{
				btnSTRPrintSKU_Click1(btnSTRPrintSKU, null);
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(btnReports.Tag.ToString(), btnPrintSTR.Name, TextCompare: false) == 0)
			{
				btnSTRPrintSKU_Click1(btnPrintSTR, null);
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(btnReports.Tag.ToString(), btnSTRPrintSS.Name, TextCompare: false) == 0)
			{
				btnSTRPrintSKU_Click1(btnSTRPrintSS, null);
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(btnReports.Tag.ToString(), btnSTRPrintPrice.Name, TextCompare: false) == 0)
			{
				btnSTRPrintSKU_Click1(btnSTRPrintPrice, null);
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(btnReports.Tag.ToString(), btnSTRDiscount.Name, TextCompare: false) == 0)
			{
				btnSTRPrintSKU_Click1(btnSTRDiscount, null);
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(btnReports.Tag.ToString(), btnSTRPharma.Name, TextCompare: false) == 0)
			{
				ReportSTRPharma(btnSTRPharma, null);
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(btnReports.Tag.ToString(), BtnStrPharmaManufacturer.Name, TextCompare: false) == 0)
			{
				ReportSTRPharma(BtnStrPharmaManufacturer, null);
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(btnReports.Tag.ToString(), btnSTRPrintSKULandscape.Name, TextCompare: false) == 0)
			{
				btnSTRPrintSKU_Click1(btnSTRPrintSKULandscape, null);
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(btnReports.Tag.ToString(), btnStrPharmaBatchWise.Name, TextCompare: false) == 0)
			{
				ReportSTRPharma(btnStrPharmaBatchWise, null);
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(btnReports.Tag.ToString(), btnSTRPharmaDistBatch.Name, TextCompare: false) == 0)
			{
				ReportSTRPharma(btnSTRPharmaDistBatch, null);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnSTRPrintSKU_Click1(object sender, EventArgs e)
	{
		try
		{
			if (grdAllRecords.RowCount <= 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage("Record is not found");
				return;
			}
			ToolStripMenuItem toolStripMenuItem = (ToolStripMenuItem)sender;
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(toolStripMenuItem.Name, btnSTRPrintSKU.Name, TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(toolStripMenuItem.Name, btnSTRPrintSKULandscape.Name, TextCompare: false) == 0))
			{
				btnSTRPrintSKU_Click(RuntimeHelpers.GetObjectValue(sender), e);
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(toolStripMenuItem.Name, btnSTRWithLocationsPrintandscape.Name, TextCompare: false) == 0)
			{
				btnSTRLocations_Click(RuntimeHelpers.GetObjectValue(sender), e);
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(toolStripMenuItem.Name, btnSTRDiscount.Name, TextCompare: false) == 0)
			{
				btnSTRDiscount_Click(RuntimeHelpers.GetObjectValue(sender), e);
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(toolStripMenuItem.Name, btnSTRPharma.Name, TextCompare: false) == 0)
			{
				ReportSTRPharma(RuntimeHelpers.GetObjectValue(sender), e);
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(toolStripMenuItem.Name, BtnStrPharmaManufacturer.Name, TextCompare: false) == 0)
			{
				ReportStrPharmaManufacturer(RuntimeHelpers.GetObjectValue(sender), e);
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(toolStripMenuItem.Name, btnStrPharmaBatchWise.Name, TextCompare: false) == 0)
			{
				ReportStrPharmaManufacturerBatchWise(RuntimeHelpers.GetObjectValue(sender), e);
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(toolStripMenuItem.Name, btnSTRPharmaDistBatch.Name, TextCompare: false) == 0)
			{
				ReportSTRPharmaDistBatchWise(RuntimeHelpers.GetObjectValue(sender), e);
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(toolStripMenuItem.Name, BtnSTRDispatchReport.Name, TextCompare: false) == 0)
			{
				ReportSTRDispatch(RuntimeHelpers.GetObjectValue(sender), e);
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(toolStripMenuItem.Name, btnSTRDisc_Rack.Name, TextCompare: false) == 0)
			{
				btnSTRDisc_Rack_Click(RuntimeHelpers.GetObjectValue(sender), e);
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(toolStripMenuItem.Name, btnSTRPickList.Name, TextCompare: false) == 0)
			{
				btnSTRPickList_Click(RuntimeHelpers.GetObjectValue(sender), e);
			}
			else
			{
				btnSTRPrintPrice_Click(RuntimeHelpers.GetObjectValue(sender), e);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void chkISSTRNo_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (chkISSTRNo.Checked)
			{
				txtMasterSTRNoFrom.Enabled = true;
				txtMasterSTRNoTo.Enabled = true;
				txtMasterSTRNoFrom.Text = "";
				txtMasterSTRNoTo.Text = "";
			}
			else
			{
				txtMasterSTRNoFrom.Enabled = false;
				txtMasterSTRNoTo.Enabled = false;
				txtMasterSTRNoFrom.Text = "";
				txtMasterSTRNoTo.Text = "";
			}
			btnSearch_Click(null, null);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void FillSTRGrid(float StrID = 0f)
	{
		string condition = "";
		try
		{
			grdAllRecords.DataSource = null;
			if (blnIsHOAccount)
			{
				condition = " SELECT ";
				if (decimal.Compare(txtTop.Value, 0m) > 0)
				{
					condition = condition + " top " + Conversions.ToString(txtTop.Value);
				}
				condition = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(condition + " tblStrs.str_id [STR ID], tblStrs.str_master_id [Master STR ID], tblStrs.str_number [STR Number], Qty.Order_Qty [Order Qty], Qty.Dispatch_Qty AS [Dispatch Qty], ", " Qty.Dispatch_Value [Dispatch Value], Qty.Dispatch_Cost_Value [Dispatch Cost Value], Qty.Receive_Qty AS [Receive Qty], Qty.Receive_Value AS [Receive Value], Qty.Receive_Cost_Value AS [Receive CostValue], tblStrs.issue_date as [Issue Date], tblStrs.dispatch_date [Dispatch Date], tblStrs.dispatch_shop_id [Dispatch Shop ID], tblDefShops.shop_name AS [Dispatched From], tblStrs.dispatch_status [Dispatch status], TblSecurityUser1.User_name AS [Dispatched By], tblStrs.receive_date [receive date], "), " tblStrs.receive_shop_id [Receive shop ID], tblDefShops1.shop_name AS [Received on], tblStrs.receive_status [Receive Status], TblSecurityUser2.User_name AS [Received By], "), " tblStrs.str_status as [Str Status], tblStrs.str_mode [Str Mode], tblStrs.Dispatch_Delivery_Media AS [Dispatch Mode], TblSecurityUser.User_name as [User Name],  "), " case when (case when (tblStrs.Ref_No = '' or tblStrs.Ref_No = '0' or tblStrs.Ref_No is null) then Convert(nvarchar(50),tblstrs.Str_Request_ID) else tblStrs.Ref_No end) = '0' "), " then  '' else case when (tblStrs.Ref_No = '' or tblStrs.Ref_No = '0' or tblStrs.Ref_No is null) then Convert(nvarchar(50),tblstrs.Str_Request_ID) else tblStrs.Ref_No end end AS [Ref No], "), " tblStrs.Comments as [Comments], "), global::Utility.Utility.gstrInputLanguage), " [Delivery Media]  "), " ,tblStrs.issue_date as [IssueTime], tblStrs.Dispatch_Time as [DispatchTime] ,tblStrs.Receive_Time as [ReceiveTime]   "), " FROM tblStrs left outer JOIN "), " TblSecurityUser ON tblStrs.issue_user_id = TblSecurityUser.User_id INNER JOIN "), " tblDefShops ON tblStrs.dispatch_shop_id = tblDefShops.shop_id INNER JOIN "), " tblDefShops tblDefShops1 ON tblStrs.receive_shop_id = tblDefShops1.shop_id LEFT OUTER JOIN (select ENGL_US, cboid from cboTableCollection where CboTableName = N'cboDeliveryMedia') cboTableCollection ON dbo.tblStrs.delivery_media = cboTableCollection.CboID LEFT OUTER JOIN "), " (SELECT tblstrs.str_id, SUM(str_quantity) AS Order_Qty, SUM(dispatch_quantity) AS Dispatch_Qty, "), " SUM(dispatch_quantity * ISNULL(product_price, 0)) AS Dispatch_Value, SUM(dispatch_quantity * ISNULL(cost_price, 0)) AS Dispatch_Cost_Value, "), " SUM(receive_quantity) AS Receive_Qty, SUM(receive_quantity * ISNULL(product_price, 0)) AS Receive_Value, SUM(receive_quantity * ISNULL(cost_price, 0)) AS Receive_Cost_Value "), " From tblStrItems inner join tblstrs on tblstrs.str_id = tblStrItems.str_id WHERE  ("), Interaction.IIf(ddlSTRStatusFilter.SelectedIndex == 0, " tblStrs.str_status <> '' ", " tblStrs.str_status = '" + ddlSTRStatusFilter.Text + "'")), " )"));
				if (chkIsDateRangeForFilter.Checked)
				{
					if (optReceive.Checked)
					{
						condition = condition + " AND tblStrs.receive_date BETWEEN '" + dtpStartDate.Value.Date.ToString("yyyy-MM-dd 00:00:00") + "' AND '" + dtpEndDate.Value.Date.ToString("yyyy-MM-dd 23:59:59") + "' ";
					}
					else if (optDispatch.Checked)
					{
						condition = condition + " AND tblStrs.dispatch_date BETWEEN '" + dtpStartDate.Value.Date.ToString("yyyy-MM-dd 00:00:00") + "' AND '" + dtpEndDate.Value.Date.ToString("yyyy-MM-dd 23:59:59") + "'";
					}
					else if (optIssue.Checked)
					{
						condition = condition + " AND tblStrs.issue_date BETWEEN '" + dtpStartDate.Value.Date.ToString("yyyy-MM-dd 00:00:00") + "' AND '" + dtpEndDate.Value.Date.ToString("yyyy-MM-dd 23:59:59") + "'";
					}
				}
				if (StrID != 0f)
				{
					condition = condition + " AND tblStrs.Str_ID = " + Conversions.ToString(StrID);
				}
				if (chkISSTRNo.Checked && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtMasterSTRNoFrom.Text, string.Empty, TextCompare: false) != 0)
				{
					condition = condition + " AND tblStrs.str_master_id Between '" + txtMasterSTRNoFrom.Text.Trim() + "' AND '" + txtMasterSTRNoTo.Text.Trim() + "'";
				}
				condition = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(condition + "    ", " GROUP BY tblstrs.str_id) Qty ON tblStrs.str_id = Qty.str_id LEFT OUTER JOIN "), " TblSecurityUser TblSecurityUser1 ON tblStrs.dispatch_user_id = TblSecurityUser1.User_id LEFT OUTER JOIN "), " TblSecurityUser TblSecurityUser2 ON tblStrs.receive_user_id = TblSecurityUser2.User_id "), " WHERE ("), Interaction.IIf(ddlSTRStatusFilter.SelectedIndex == 0, " tblStrs.str_status <> '' ", " tblStrs.str_status = '" + ddlSTRStatusFilter.Text + "'")), " )"));
				if (ddlDispatchShopFilter.SelectedIndex > 0)
				{
					condition = condition + " AND (tblStrs.dispatch_shop_id = " + ddlDispatchShopFilter.SelectedValue.ToString() + ")";
				}
				if (ddlReceiveShopFilter.SelectedIndex > 0)
				{
					condition = condition + " AND (tblStrs.receive_shop_id = " + ddlReceiveShopFilter.SelectedValue.ToString() + ")";
				}
				if (chkIsDateRangeForFilter.Checked)
				{
					if (optReceive.Checked)
					{
						condition = condition + " AND tblStrs.receive_date BETWEEN '" + dtpStartDate.Value.Date.ToString("yyyy-MM-dd 00:00:00 ") + "' AND '" + dtpEndDate.Value.Date.ToString("yyyy-MM-dd 23:59:59 ") + "' ";
					}
					else if (optDispatch.Checked)
					{
						condition = condition + " AND tblStrs.dispatch_date BETWEEN '" + dtpStartDate.Value.Date.ToString("yyyy-MM-dd 00:00:00") + "' AND '" + dtpEndDate.Value.Date.ToString("yyyy-MM-dd 23:59:59") + "'";
					}
					else if (optIssue.Checked)
					{
						condition = condition + " AND tblStrs.issue_date BETWEEN '" + dtpStartDate.Value.Date.ToString("yyyy-MM-dd 00:00:00") + "' AND '" + dtpEndDate.Value.Date.ToString("yyyy-MM-dd 23:59:59") + "'";
					}
				}
				if (chkISSTRNo.Checked && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtMasterSTRNoFrom.Text, string.Empty, TextCompare: false) != 0)
				{
					condition = condition + " AND tblStrs.str_master_id Between '" + txtMasterSTRNoFrom.Text.Trim() + "' AND '" + txtMasterSTRNoTo.Text.Trim() + "'";
				}
				if (StrID != 0f)
				{
					condition = condition + " AND tblStrs.Str_ID = " + Conversions.ToString(StrID);
				}
				condition += "  ORDER BY tblStrs.str_master_id DESC, tblStrs.str_number DESC ";
			}
			else if (!blnIsHOAccount & optDispatchFilter.Checked)
			{
				condition = " SELECT ";
				if (decimal.Compare(txtTop.Value, 0m) > 0)
				{
					condition = condition + " top " + Conversions.ToString(txtTop.Value);
				}
				condition = condition + " tblStrs.str_id [STR ID], tblStrs.str_master_id [Master STR ID], tblStrs.str_number [STR Number], Qty.Order_Qty [Order Qty], Qty.Dispatch_Qty AS [Dispatch Qty],  Qty.Dispatch_Value [Dispatch Value], Qty.Dispatch_Cost_Value [Dispatch Cost Value], Qty.Receive_Qty AS [Receive Qty], Qty.Receive_Value AS [Receive Value], Qty.Receive_Cost_Value AS [Receive CostValue], tblStrs.issue_date as [Issue Date], tblStrs.dispatch_date [Dispatch Date], tblStrs.dispatch_shop_id [Dispatch Shop ID], tblDefShops.shop_name AS [Dispatched From], tblStrs.dispatch_status [Dispatch status], TblSecurityUser1.User_name AS [Dispatched By], tblStrs.receive_date [receive date],  tblStrs.receive_shop_id [Receive shop ID], tblDefShops1.shop_name AS [Received on], tblStrs.receive_status [Receive Status], TblSecurityUser2.User_name AS [Received By],  tblStrs.str_status as [Str Status], tblStrs.str_mode [Str Mode], tblStrs.Dispatch_Delivery_Media AS [Dispatch Mode], TblSecurityUser.User_name as [User Name],   case when (case when (tblStrs.Ref_No = '' or tblStrs.Ref_No = '0' or tblStrs.Ref_No is null) then Convert(nvarchar(50),tblstrs.Str_Request_ID) else tblStrs.Ref_No end) = '0'  then  '' else case when (tblStrs.Ref_No = '' or tblStrs.Ref_No = '0' or tblStrs.Ref_No is null) then Convert(nvarchar(50),tblstrs.Str_Request_ID) else tblStrs.Ref_No end end AS [Ref No],  tblStrs.Comments as [Comments], " + global::Utility.Utility.gstrInputLanguage + " [Delivery Media]  ,tblStrs.issue_date as [IssueTime], tblStrs.Dispatch_Time as [DispatchTime] ,tblStrs.Receive_Time as [ReceiveTime]    FROM tblStrs left outer JOIN  TblSecurityUser ON tblStrs.issue_user_id = TblSecurityUser.User_id INNER JOIN  tblDefShops ON tblStrs.dispatch_shop_id = tblDefShops.shop_id INNER JOIN  tblDefShops tblDefShops1 ON tblStrs.receive_shop_id = tblDefShops1.shop_id LEFT OUTER JOIN (select ENGL_US, cboid from cboTableCollection where CboTableName = N'cboDeliveryMedia')  cboTableCollection ON dbo.tblStrs.delivery_media = cboTableCollection.CboID LEFT OUTER JOIN  (SELECT tblstrs.str_id, SUM(str_quantity) AS Order_Qty, SUM(dispatch_quantity) AS Dispatch_Qty,  SUM(dispatch_quantity * ISNULL(product_price, 0)) AS Dispatch_Value, SUM(dispatch_quantity * ISNULL(cost_price, 0)) AS Dispatch_Cost_Value,  SUM(receive_quantity) AS Receive_Qty, SUM(receive_quantity * ISNULL(product_price, 0)) AS Receive_Value, SUM(receive_quantity * ISNULL(cost_price, 0)) AS Receive_Cost_Value  From tblStrItems inner join tblstrs on tblstrs.str_id = tblStrItems.str_id WHERE  (tblStrs.dispatch_shop_id = " + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + ") AND (tblStrs.dispatch_status = '" + ddlSTRStatusFilter.Text + "') ";
				if (chkIsDateRangeForFilter.Checked)
				{
					if (optReceive.Checked)
					{
						condition = condition + " AND tblStrs.receive_date BETWEEN '" + dtpStartDate.Value.Date.ToString("yyyy-MM-dd 00:00:00") + "' AND '" + dtpEndDate.Value.Date.ToString("yyyy-MM-dd 23:59:59") + "' ";
					}
					else if (optDispatch.Checked)
					{
						condition = condition + " AND tblStrs.dispatch_date BETWEEN '" + dtpStartDate.Value.Date.ToString("yyyy-MM-dd 00:00:00") + "' AND '" + dtpEndDate.Value.Date.ToString("yyyy-MM-dd 23:59:59") + "'";
					}
					else if (optIssue.Checked)
					{
						condition = condition + " AND tblStrs.issue_date BETWEEN '" + dtpStartDate.Value.Date.ToString("yyyy-MM-dd 00:00:00") + "' AND '" + dtpEndDate.Value.Date.ToString("yyyy-MM-dd 23:59:59") + "'";
					}
				}
				if (StrID != 0f)
				{
					condition = condition + " AND tblStrs.Str_ID = " + Conversions.ToString(StrID);
				}
				if (chkISSTRNo.Checked && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtMasterSTRNoFrom.Text, string.Empty, TextCompare: false) != 0)
				{
					condition = condition + " AND tblStrs.str_master_id Between '" + txtMasterSTRNoFrom.Text.Trim() + "' AND '" + txtMasterSTRNoTo.Text.Trim() + "'";
				}
				condition = condition + "    GROUP BY tblstrs.str_id) Qty ON tblStrs.str_id = Qty.str_id LEFT OUTER JOIN   TblSecurityUser TblSecurityUser1 ON tblStrs.dispatch_user_id = TblSecurityUser1.User_id LEFT OUTER JOIN  TblSecurityUser TblSecurityUser2 ON tblStrs.receive_user_id = TblSecurityUser2.User_id  WHERE tblStrs.dispatch_shop_id = " + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + " and (tblStrs.dispatch_status = '" + ddlSTRStatusFilter.Text + "')";
				if (chkIsDateRangeForFilter.Checked)
				{
					if (optReceive.Checked)
					{
						condition = condition + " AND tblStrs.receive_date BETWEEN '" + dtpStartDate.Value.Date.ToString("yyyy-MM-dd 00:00:00") + "' AND '" + dtpEndDate.Value.Date.ToString("yyyy-MM-dd 23:59:59") + "' ";
					}
					else if (optDispatch.Checked)
					{
						condition = condition + " AND tblStrs.dispatch_date BETWEEN '" + dtpStartDate.Value.Date.ToString("yyyy-MM-dd 00:00:00") + "' AND '" + dtpEndDate.Value.Date.ToString("yyyy-MM-dd 23:59:59") + "'";
					}
					else if (optIssue.Checked)
					{
						condition = condition + " AND tblStrs.issue_date BETWEEN '" + dtpStartDate.Value.Date.ToString("yyyy-MM-dd 00:00:00") + "' AND '" + dtpEndDate.Value.Date.ToString("yyyy-MM-dd 23:59:59") + "'";
					}
				}
				if (StrID != 0f)
				{
					condition = condition + " AND tblStrs.Str_ID = " + Conversions.ToString(StrID);
				}
				condition += "  ORDER BY tblStrs.str_master_id DESC, tblStrs.str_number DESC";
			}
			else if (!blnIsHOAccount & OptReceiveFilter.Checked)
			{
				condition = " SELECT ";
				if (decimal.Compare(txtTop.Value, 0m) > 0)
				{
					condition = condition + " top " + Conversions.ToString(txtTop.Value);
				}
				condition = condition + " tblStrs.str_id [STR ID], tblStrs.str_master_id [Master STR ID], tblStrs.str_number [STR Number], Qty.Order_Qty [Order Qty], Qty.Dispatch_Qty AS [Dispatch Qty],  Qty.Dispatch_Value [Dispatch Value], Qty.Dispatch_Cost_Value [Dispatch Cost Value], Qty.Receive_Qty AS [Receive Qty], Qty.Receive_Value AS [Receive Value], Qty.Receive_Cost_Value AS [Receive CostValue], tblStrs.issue_date as [Issue Date], tblStrs.dispatch_date [Dispatch Date], tblStrs.dispatch_shop_id [Dispatch Shop ID], tblDefShops.shop_name AS [Dispatched From], tblStrs.dispatch_status [Dispatch status], TblSecurityUser1.User_name AS [Dispatched By], tblStrs.receive_date [receive date],  tblStrs.receive_shop_id [Receive shop ID], tblDefShops1.shop_name AS [Received on], tblStrs.receive_status [Receive Status], TblSecurityUser2.User_name AS [Received By],  tblStrs.str_status as [Str Status], tblStrs.str_mode [Str Mode], tblStrs.Dispatch_Delivery_Media AS [Dispatch Mode], TblSecurityUser.User_name as [User Name],   case when (case when (tblStrs.Ref_No = '' or tblStrs.Ref_No = '0' or tblStrs.Ref_No is null) then Convert(nvarchar(50),tblstrs.Str_Request_ID) else tblStrs.Ref_No end) = '0' then  '' else case when (tblStrs.Ref_No = '' or tblStrs.Ref_No = '0' or tblStrs.Ref_No is null) then Convert(nvarchar(50),tblstrs.Str_Request_ID) else tblStrs.Ref_No end end AS [Ref No], tblStrs.Comments as [Comments], " + global::Utility.Utility.gstrInputLanguage + " [Delivery Media]   ,tblStrs.issue_date as [IssueTime], tblStrs.Dispatch_Time as [DispatchTime] ,tblStrs.Receive_Time as [ReceiveTime]    FROM tblStrs left outer JOIN  TblSecurityUser ON tblStrs.issue_user_id = TblSecurityUser.User_id INNER JOIN  tblDefShops ON tblStrs.dispatch_shop_id = tblDefShops.shop_id INNER JOIN  tblDefShops tblDefShops1 ON tblStrs.receive_shop_id = tblDefShops1.shop_id LEFT OUTER JOIN  (select ENGL_US, cboid from cboTableCollection where CboTableName = N'cboDeliveryMedia') cboTableCollection ON tblStrs.delivery_media = cboTableCollection.CboID LEFT OUTER JOIN  (SELECT tblstrs.str_id, SUM(str_quantity) AS Order_Qty, SUM(dispatch_quantity) AS Dispatch_Qty,  SUM(dispatch_quantity * ISNULL(product_price, 0)) AS Dispatch_Value, SUM(dispatch_quantity * ISNULL(cost_price, 0)) AS Dispatch_Cost_Value,  SUM(receive_quantity) AS Receive_Qty, SUM(receive_quantity * ISNULL(product_price, 0)) AS Receive_Value, SUM(receive_quantity * ISNULL(cost_price, 0)) AS Receive_Cost_Value  From tblStrItems inner join tblstrs on tblstrs.str_id = tblStrItems.str_id WHERE (tblStrs.receive_shop_id = " + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + ") AND (tblStrs.receive_status = '" + ddlSTRStatusFilter.Text + "')";
				if (chkIsDateRangeForFilter.Checked)
				{
					if (optReceive.Checked)
					{
						condition = condition + " AND tblStrs.receive_date BETWEEN '" + dtpStartDate.Value.Date.ToString("yyyy-MM-dd 00:00:00") + "' AND '" + dtpEndDate.Value.Date.ToString("yyyy-MM-dd 23:59:59") + "' ";
					}
					else if (optDispatch.Checked)
					{
						condition = condition + " AND tblStrs.dispatch_date BETWEEN '" + dtpStartDate.Value.Date.ToString("yyyy-MM-dd 00:00:00") + "' AND '" + dtpEndDate.Value.Date.ToString("yyyy-MM-dd 23:59:59") + "'";
					}
					else if (optIssue.Checked)
					{
						condition = condition + " AND tblStrs.issue_date BETWEEN '" + dtpStartDate.Value.Date.ToString("yyyy-MM-dd 00:00:00") + "' AND '" + dtpEndDate.Value.Date.ToString("yyyy-MM-dd 23:59:59") + "'";
					}
				}
				if (StrID != 0f)
				{
					condition = condition + " AND tblStrs.Str_ID = " + Conversions.ToString(StrID);
				}
				if (chkISSTRNo.Checked && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtMasterSTRNoFrom.Text, string.Empty, TextCompare: false) != 0)
				{
					condition = condition + " AND tblStrs.str_master_id Between '" + txtMasterSTRNoFrom.Text.Trim() + "' AND '" + txtMasterSTRNoTo.Text.Trim() + "'";
				}
				condition = condition + "     GROUP BY tblstrs.str_id) Qty ON tblStrs.str_id = Qty.str_id LEFT OUTER JOIN  TblSecurityUser TblSecurityUser1 ON tblStrs.dispatch_user_id = TblSecurityUser1.User_id LEFT OUTER JOIN  TblSecurityUser TblSecurityUser2 ON tblStrs.receive_user_id = TblSecurityUser2.User_id  WHERE tblStrs.receive_shop_id = " + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + " and (tblStrs.receive_status = '" + ddlSTRStatusFilter.Text + "') ";
				if (chkIsDateRangeForFilter.Checked)
				{
					if (optReceive.Checked)
					{
						condition = condition + " AND tblStrs.receive_date BETWEEN '" + dtpStartDate.Value.Date.ToString("yyyy-MM-dd 00:00:00") + "' AND '" + dtpEndDate.Value.Date.ToString("yyyy-MM-dd 23:59:59") + "' ";
					}
					else if (optDispatch.Checked)
					{
						condition = condition + " AND tblStrs.dispatch_date BETWEEN '" + dtpStartDate.Value.Date.ToString("yyyy-MM-dd 00:00:00") + "' AND '" + dtpEndDate.Value.Date.ToString("yyyy-MM-dd 23:59:59") + "'";
					}
					else if (optIssue.Checked)
					{
						condition = condition + " AND tblStrs.issue_date BETWEEN '" + dtpStartDate.Value.Date.ToString("yyyy-MM-dd 00:00:00") + "' AND '" + dtpEndDate.Value.Date.ToString("yyyy-MM-dd 23:59:59") + "'";
					}
				}
				if (StrID != 0f)
				{
					condition = condition + " AND tblStrs.Str_ID = " + Conversions.ToString(StrID);
				}
				condition += " ORDER BY tblStrs.str_master_id DESC, tblStrs.str_number DESC ";
			}
			GetAllRecords(condition);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void ApplyUserBasedSettings()
	{
		try
		{
			lstSTRChain.MultiSelect = false;
			chkISSTRNo.Checked = false;
			chkISSTRNo_CheckedChanged(null, null);
			chkIsDateRangeForFilter.Checked = true;
			chkIsDateRangeForFilter_CheckedChanged(null, null);
			dtpStartDate.Value = CBOCollectionDAL.GetServerDateTime().Date.AddDays(-7.0);
			dtpEndDate.Value = CBOCollectionDAL.GetServerDateTime().Date;
			if ((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1))
			{
				chkISSTRNo.Enabled = true;
				grpActivityType.Enabled = false;
			}
			else
			{
				chkISSTRNo.Enabled = false;
				grpActivityType.Enabled = true;
			}
			optProductName.Checked = true;
			if (ModUtlVariables.gObjUserInfo.IsCostUser)
			{
				grpShowValues.Visible = true;
			}
			else
			{
				grpShowValues.Visible = false;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnSearch_Click(object sender, EventArgs e)
	{
		try
		{
			if (blnIsFormLoadMode)
			{
				return;
			}
			if (ISValidSearch())
			{
				blnIsFormLoading = true;
				FillSTRGrid();
				blnIsFormLoading = false;
				if ((grdAllRecords.RecordCount > 0 && !blnIsFormLoading) ? true : false)
				{
					FillLinkedSTRsListBox();
					FillOjects();
					if (!ModUtlVariables.gObjUserInfo.IsCostUser)
					{
						frmReportRetailCostFrame.Visible = false;
						grpShowValues.Visible = false;
						optRetail.Checked = true;
						optRetail_CheckedChanged(null, null);
					}
					else
					{
						optRetail_CheckedChanged(null, null);
						optCost_CheckedChanged(null, null);
						optBothRC_CheckedChanged(null, null);
					}
				}
			}
			if (grdAllRecords.RowCount > 0)
			{
				btnFirst.Enabled = true;
				btnNext.Enabled = true;
				btnPrevious.Enabled = true;
				btnLast.Enabled = true;
			}
			else
			{
				btnFirst.Enabled = false;
				btnNext.Enabled = false;
				btnPrevious.Enabled = false;
				btnLast.Enabled = false;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void chkIsDateRangeForFilter_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (chkIsDateRangeForFilter.Checked)
			{
				optReceive.Enabled = true;
				optDispatch.Enabled = true;
				optIssue.Enabled = true;
				dtpStartDate.Enabled = true;
				dtpEndDate.Enabled = true;
				optIssue.Checked = true;
			}
			else
			{
				optReceive.Enabled = false;
				optDispatch.Enabled = false;
				optIssue.Enabled = false;
				dtpStartDate.Enabled = false;
				dtpEndDate.Enabled = false;
			}
			btnSearch_Click(null, null);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnShowAdjsutment_Click(object sender, EventArgs e)
	{
		try
		{
			if (grdAllRecords.RowCount > 0)
			{
				if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetValue(21).ToString(), "Adjustment", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetValue(14).ToString(), "Inventory Adjusted", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetValue(21).ToString(), "Inventory Update", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetValue(14).ToString(), "Inventory Update", TextCompare: false) == 0))
				{
					AdjusmentViewerGrid();
					if (grdAdjustmentViewer.RowCount > 0)
					{
						TabSTRProcess.Selecting -= TabSTRProcess_Selecting;
						TabSTRProcess.SelectTab(3);
						TabSTRProcess.Selecting += TabSTRProcess_Selecting;
						BlnFirstTime = !BlnFirstTime;
					}
				}
				else
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSTRNoAdjDataValidation"));
				}
			}
			else
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNoDataFoundInGrid"));
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private bool ISValidSearch()
	{
		bool result = default(bool);
		try
		{
			if (chkISSTRNo.Checked)
			{
				if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtMasterSTRNoFrom.Text, string.Empty, TextCompare: false) != 0) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtMasterSTRNoTo.Text, string.Empty, TextCompare: false) == 0))
				{
					txtMasterSTRNoTo.Text = txtMasterSTRNoFrom.Text;
				}
				if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtMasterSTRNoFrom.Text, string.Empty, TextCompare: false) != 0 && Conversion.Val(txtMasterSTRNoTo.Text) < Conversion.Val(txtMasterSTRNoFrom.Text)) ? true : false)
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSTRFromNoMustBeGrtThnToNo"));
					result = false;
					return result;
				}
			}
			result = true;
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private void AdjusmentViewerGrid()
	{
		string text = "";
		try
		{
			if (!blnProductCodeOnly)
			{
				text = "SELECT tblStrItemAdjustment.str_item_adj_id [STR Item Adj ID], tblStrItemAdjustment.str_item_id [STR Item ID], tblStrItems.Product_Item_ID [Product Item ID],case when tbldeflineitems.isassortmentenabled=1 then  tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code else  tblDefProducts.Product_number end AS [Product], tblDefProducts.item_name AS [Product Name], tblStrItems.dispatch_quantity [Dispatch Quantity], tblStrItems.receive_quantity [Receive Quantity], tblStrItemAdjustment.str_swapped [STR Swapped], tblStrItemAdjustment.str_loss [STR Loss], tblStrItemAdjustment.str_access [STR Access], tblStrItemAdjustment.str_new [STR New], tblStrItemAdjustment.str_total [STR Total], 0 AS [Adjusted Qty], tblStrItemAdjustment.str_Shop_Adj AS [Shop Adj] FROM tblStrItemAdjustment INNER JOIN tblStrItems ON tblStrItemAdjustment.str_item_id = tblStrItems.str_item_id AND tblStrItems.Dispatch_Shop_ID = tblStrItemAdjustment.Dispatch_Shop_ID AND tblStrItemAdjustment.Receive_Shop_ID = tblStrItems.Receive_Shop_ID ";
				if (global::Utility.Utility.gblnDataLogEntry)
				{
					text += " AND tblStrItems.Str_ID = tblStrItemAdjustment.Str_ID ";
				}
				text = text + " INNER JOIN tblProductItem ON tblStrItems.Product_Item_ID = tblProductItem.Product_Item_ID INNER JOIN tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id  INNER JOIN tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id inner join tbldeflineitems on tbldeflineitems.line_item_id=tbldefproducts.line_item_id  WHERE tblStrItems.str_id = " + grdAllRecords.GetValue(0).ToString() + " ORDER BY tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code";
			}
			else
			{
				text = "SELECT tblStrItemAdjustment.str_item_adj_id [STR Item Adj ID], tblStrItemAdjustment.str_item_id [STR Item ID], tblStrItems.Product_Item_ID [Product Item ID], tblDefProducts.Product_number AS [Product], tblDefProducts.item_name AS [Product Name], tblStrItems.dispatch_quantity [Dispatch Quantity], tblStrItems.receive_quantity [Receive Quantity], tblStrItemAdjustment.str_swapped [STR Swapped], tblStrItemAdjustment.str_loss [STR Loss], tblStrItemAdjustment.str_access [STR Access], tblStrItemAdjustment.str_new [STR New], tblStrItemAdjustment.str_total [STR Total], 0 AS [Adjusted Qty], tblStrItemAdjustment.str_Shop_Adj AS [Shop Adj] FROM tblStrItemAdjustment INNER JOIN tblStrItems ON tblStrItemAdjustment.str_item_id = tblStrItems.str_item_id AND tblStrItems.Dispatch_Shop_ID = tblStrItemAdjustment.Dispatch_Shop_ID AND tblStrItemAdjustment.Receive_Shop_ID = tblStrItems.Receive_Shop_ID ";
				if (global::Utility.Utility.gblnDataLogEntry)
				{
					text += " AND tblStrItems.Str_ID = tblStrItemAdjustment.Str_ID ";
				}
				text = text + " INNER JOIN tblProductItem ON tblStrItems.Product_Item_ID = tblProductItem.Product_Item_ID INNER JOIN tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id  INNER JOIN tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id  WHERE tblStrItems.str_id = " + grdAllRecords.GetValue(0).ToString() + " ORDER BY tblDefProducts.Product_number ";
			}
			DataTable allAdjustment = new STRProcessDAL_1().GetAllAdjustment(text);
			grdAdjustmentViewer.DataSource = allAdjustment;
			grdAdjustmentViewer.RetrieveStructure();
			ApplyAdjustmentViewerGridSettings();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void btnComments_Click(object sender, EventArgs e)
	{
		if (grdAllRecords.RowCount <= 0 || Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetValue(21).ToString(), "Close", TextCompare: false) != 0)
		{
			return;
		}
		try
		{
			if (grdAllRecords.RowCount <= 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNoSTRSelectedForPrinting"));
				return;
			}
			UpdateComments();
			blnIsFormLoading = true;
			FillSTRGrid();
			blnIsFormLoading = false;
			if ((grdAllRecords.RecordCount > 0 && !blnIsFormLoading) ? true : false)
			{
				FillLinkedSTRsListBox();
				FillOjects();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void UpdateComments()
	{
		try
		{
			string text = "";
			text = Interaction.InputBox("Enter Comments for STR No" + grdAllRecords.GetValue(2).ToString(), "Comments for STR", grdAllRecords.GetValue(26).ToString());
			if (!((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, "", TextCompare: false) == 0) | (text.ToString().Length > 250)))
			{
				mobjModel = new STRProcess();
				STRProcess sTRProcess = mobjModel;
				sTRProcess.STRID = grdAllRecords.GetValue(0).ToString();
				sTRProcess.DispatchShopId = grdAllRecords.GetRow().Cells[12].Text;
				sTRProcess.ReceiveShopId = grdAllRecords.GetRow().Cells[17].Text;
				sTRProcess.StrComments = funFilterReserveText(text);
				sTRProcess = null;
				if (Conversions.ToBoolean(new STRProcessDAL_1().UpdateComments(mobjModel)))
				{
				}
				txtComments.Text = text;
				text = "";
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void FillLinkedSTRsListBox()
	{
		try
		{
			mobjModel = new STRProcess();
			STRProcess sTRProcess = mobjModel;
			if (grdAllRecords.GetValue(0) != null)
			{
				sTRProcess.STRID = grdAllRecords.GetValue(1).ToString();
			}
			sTRProcess = null;
			lstSTRChain.Items.Clear();
			DataTable sTRChainList = new STRProcessDAL_1().GetSTRChainList(mobjModel);
			foreach (DataRow row in sTRChainList.Rows)
			{
				lstSTRChain.Items.Add(Conversions.ToString(row["Next Str ID"]), Conversions.ToString(row["STR Number"]), "");
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void btnDispatchCopy_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				short num = (short)(grdDispatchReceipt.RecordCount - 1);
				short num2 = 0;
				while (true)
				{
					short num3 = num2;
					short num4 = num;
					if (num3 > num4)
					{
						break;
					}
					grdDispatchReceipt.GetRow(num2).BeginEdit();
					grdDispatchReceipt.GetRow(num2).Cells[8].Value = Conversion.Val(grdDispatchReceipt.GetRow(num2).Cells[5].Value.ToString());
					grdDispatchReceipt.GetRow(num2).Cells[10].Value = Conversion.Val(grdDispatchReceipt.GetRow(num2).Cells[5].Value.ToString()) * Conversion.Val(grdDispatchReceipt.GetRow(num2).Cells[15].Value.ToString());
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(grdDispatchReceipt.GetRow(num2).Cells[16].Value, 0, TextCompare: false))
					{
						GridEXCell gridEXCell = grdDispatchReceipt.GetRow(num2).Cells[9];
						Type typeFromHandle = typeof(Math);
						object[] array = new object[2]
						{
							Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(Conversion.Val(grdDispatchReceipt.GetRow(num2).Cells[5].Value.ToString()), Interaction.IIf(Conversion.Val(grdDispatchReceipt.GetRow(num2).Cells[16].Value.ToString()) == 0.0, 1, Conversion.Val(grdDispatchReceipt.GetRow(num2).Cells[16].Value.ToString()))),
							global::Utility.Utility.gintQtyRound
						};
						bool[] array2 = new bool[2] { false, true };
						object obj = NewLateBinding.LateGet(null, typeFromHandle, "Round", array, null, null, array2);
						if (array2[1])
						{
							global::Utility.Utility.gintQtyRound = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[1]), typeof(int));
						}
						gridEXCell.Value = RuntimeHelpers.GetObjectValue(obj);
					}
					else
					{
						grdDispatchReceipt.GetRow(num2).Cells[9].Value = RuntimeHelpers.GetObjectValue(grdDispatchReceipt.GetRow(num2).Cells[8].Value);
					}
					grdDispatchReceipt.GetRow(num2).EndEdit();
					num2 = (short)unchecked(num2 + 1);
				}
				grdDispatchReceipt.Refetch();
				IsDispatch = true;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
				ProjectData.ClearProjectError();
			}
		}
	}

	private void grdDispatchReceipt_CellUpdated(object sender, ColumnActionEventArgs e)
	{
		try
		{
			if (e.Column.Index == 9)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(grdDispatchReceipt.GetValue(16), 0, TextCompare: false))
				{
					GridEX gridEX = grdDispatchReceipt;
					Type typeFromHandle = typeof(Math);
					object[] array = new object[2]
					{
						Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(grdDispatchReceipt.GetValue(9), Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdDispatchReceipt.GetValue(16), 0, TextCompare: false), 1, RuntimeHelpers.GetObjectValue(grdDispatchReceipt.GetValue(16)))),
						global::Utility.Utility.gintQtyRound
					};
					object[] arguments = array;
					bool[] array2 = new bool[2] { false, true };
					object obj = NewLateBinding.LateGet(null, typeFromHandle, "Round", arguments, null, null, array2);
					if (array2[1])
					{
						global::Utility.Utility.gintQtyRound = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[1]), typeof(int));
					}
					gridEX.SetValue(8, RuntimeHelpers.GetObjectValue(obj));
				}
				else
				{
					grdDispatchReceipt.SetValue(8, RuntimeHelpers.GetObjectValue(grdDispatchReceipt.GetValue(9)));
				}
				IsDispatch = true;
			}
			if (e.Column.Index == 8)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(grdDispatchReceipt.GetValue(16), 0, TextCompare: false))
				{
					GridEX gridEX2 = grdDispatchReceipt;
					Type typeFromHandle2 = typeof(Math);
					object[] array3 = new object[2]
					{
						Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(grdDispatchReceipt.GetValue(8), Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdDispatchReceipt.GetValue(16), 0, TextCompare: false), 1, RuntimeHelpers.GetObjectValue(grdDispatchReceipt.GetValue(16)))),
						global::Utility.Utility.gintQtyRound
					};
					object[] arguments2 = array3;
					bool[] array2 = new bool[2] { false, true };
					object obj2 = NewLateBinding.LateGet(null, typeFromHandle2, "Round", arguments2, null, null, array2);
					if (array2[1])
					{
						global::Utility.Utility.gintQtyRound = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(int));
					}
					gridEX2.SetValue(9, RuntimeHelpers.GetObjectValue(obj2));
				}
				else
				{
					grdDispatchReceipt.SetValue(9, RuntimeHelpers.GetObjectValue(grdDispatchReceipt.GetValue(8)));
				}
				IsDispatch = true;
			}
			if (e.Column.Index == 12)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(grdDispatchReceipt.GetValue(16), 0, TextCompare: false))
				{
					GridEX gridEX3 = grdDispatchReceipt;
					Type typeFromHandle3 = typeof(Math);
					object[] array3 = new object[2]
					{
						Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(grdDispatchReceipt.GetValue(12), Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdDispatchReceipt.GetValue(16), 0, TextCompare: false), 1, RuntimeHelpers.GetObjectValue(grdDispatchReceipt.GetValue(16)))),
						global::Utility.Utility.gintQtyRound
					};
					object[] arguments3 = array3;
					bool[] array2 = new bool[2] { false, true };
					object obj3 = NewLateBinding.LateGet(null, typeFromHandle3, "Round", arguments3, null, null, array2);
					if (array2[1])
					{
						global::Utility.Utility.gintQtyRound = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(int));
					}
					gridEX3.SetValue(11, RuntimeHelpers.GetObjectValue(obj3));
				}
				else
				{
					grdDispatchReceipt.SetValue(11, RuntimeHelpers.GetObjectValue(grdDispatchReceipt.GetValue(12)));
				}
			}
			if (e.Column.Index == 11)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(grdDispatchReceipt.GetValue(16), 0, TextCompare: false))
				{
					GridEX gridEX4 = grdDispatchReceipt;
					Type typeFromHandle4 = typeof(Math);
					object[] array3 = new object[2]
					{
						Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(grdDispatchReceipt.GetValue(11), Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdDispatchReceipt.GetValue(16), 0, TextCompare: false), 1, RuntimeHelpers.GetObjectValue(grdDispatchReceipt.GetValue(16)))),
						global::Utility.Utility.gintQtyRound
					};
					object[] arguments4 = array3;
					bool[] array2 = new bool[2] { false, true };
					object obj4 = NewLateBinding.LateGet(null, typeFromHandle4, "Round", arguments4, null, null, array2);
					if (array2[1])
					{
						global::Utility.Utility.gintQtyRound = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(int));
					}
					gridEX4.SetValue(12, RuntimeHelpers.GetObjectValue(obj4));
				}
				else
				{
					grdDispatchReceipt.SetValue(12, RuntimeHelpers.GetObjectValue(grdDispatchReceipt.GetValue(11)));
				}
			}
			if (e.Column.Index != 17)
			{
				return;
			}
			if (optDispatchFilter.Checked)
			{
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdDispatchReceipt.GetRow().Cells[8].Value)))
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgDispatchQtyZero"));
					grdDispatchReceipt.SetValue(17, "");
				}
				else if (Conversion.Val(RuntimeHelpers.GetObjectValue(grdDispatchReceipt.GetRow().Cells[8].Value)) <= 0.0)
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgDispatchQtyZero"));
					grdDispatchReceipt.SetValue(17, "");
				}
				if (grdDispatchReceipt.GetValue(17).ToString().Length > 0 && !isValidBatch(Conversions.ToString(grdDispatchReceipt.GetValue(17)), Convert.ToInt32(RuntimeHelpers.GetObjectValue(grdDispatchReceipt.GetValue(1))), Convert.ToDouble(RuntimeHelpers.GetObjectValue(grdDispatchReceipt.GetValue(8)))))
				{
					ModUtlGlobalFunctions.ShowValidationMessage("Please enter valid batch number.");
					grdDispatchReceipt.SetValue(17, "");
				}
			}
			else if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdDispatchReceipt.GetRow().Cells[11].Value)))
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgReceivedQtyZero"));
				grdDispatchReceipt.SetValue(17, "");
			}
			else if (Conversion.Val(RuntimeHelpers.GetObjectValue(grdDispatchReceipt.GetRow().Cells[11].Value)) <= 0.0)
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgReceivedQtyZero"));
				grdDispatchReceipt.SetValue(17, "");
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void grdDispatchReceipt_ColumnButtonClick(object sender, ColumnActionEventArgs e)
	{
		try
		{
			if (e.Column.Index != 18 || Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ManageBatch").Trim().ToUpper(), "TRUE", TextCompare: false) != 0 || 1 == 0)
			{
				return;
			}
			BatchProductDetail batchProductDetail = new BatchProductDetail();
			batchProductDetail.productCode = Conversions.ToString(grdDispatchReceipt.GetRow().Cells[2].Value);
			batchProductDetail.productName = Conversions.ToString(grdDispatchReceipt.GetRow().Cells[3].Value);
			if (optDispatchFilter.Checked)
			{
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdDispatchReceipt.GetRow().Cells[8].Value)))
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgDispatchQtyZero"));
					return;
				}
				if (Conversion.Val(RuntimeHelpers.GetObjectValue(grdDispatchReceipt.GetRow().Cells[8].Value)) <= 0.0)
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgDispatchQtyZero"));
					return;
				}
				batchProductDetail.unitQty = Conversions.ToDouble(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdDispatchReceipt.GetRow().Cells[8].Value)), 0, Convert.ToDouble(RuntimeHelpers.GetObjectValue(grdDispatchReceipt.GetRow().Cells[8].Value))));
				batchProductDetail.packQty = 0.0;
				batchProductDetail.totalQty = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(batchProductDetail.packQty, grdDispatchReceipt.GetRow().Cells[16].Value), batchProductDetail.unitQty));
				batchProductDetail.transactionType = global::Utility.Utility.EnumBatchType.STRDisp.ToString();
			}
			else if (OptReceiveFilter.Checked)
			{
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdDispatchReceipt.GetRow().Cells[11].Value)))
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgReceivedQtyZero"));
					return;
				}
				if (Conversion.Val(RuntimeHelpers.GetObjectValue(grdDispatchReceipt.GetRow().Cells[11].Value)) <= 0.0)
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgReceivedQtyZero"));
					return;
				}
				batchProductDetail.unitQty = Conversions.ToDouble(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdDispatchReceipt.GetRow().Cells[11].Value)), 0, Convert.ToDouble(RuntimeHelpers.GetObjectValue(grdDispatchReceipt.GetRow().Cells[11].Value))));
				batchProductDetail.packQty = 0.0;
				batchProductDetail.totalQty = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(batchProductDetail.packQty, grdDispatchReceipt.GetRow().Cells[16].Value), batchProductDetail.unitQty));
				batchProductDetail.transactionType = global::Utility.Utility.EnumBatchType.STRRecv.ToString();
			}
			batchProductDetail.transactionRefId = Conversions.ToInteger(grdAllRecords.GetValue(0).ToString());
			batchProductDetail.productItemId = Conversions.ToInteger(grdDispatchReceipt.GetRow().Cells[1].Value);
			batchProductDetail.factor = 1;
			batchProductDetail.batch = grdDispatchReceipt.GetRow().Cells[17].Value.ToString();
			if (MyProject.Forms.frmPurchaseReturn.dtProductBatchDetail == null && grpDispatch.Enabled)
			{
				DataTable dataTable = ((DataTable)grdDispatchReceipt.DataSource).Copy();
				dataTable.AcceptChanges();
				DataTable batchQty = CommonDAL.GetBatchQty(null, 0, 0.0, dataTable, dataTable.Columns[8].ColumnName, dataTable.Columns[1].ColumnName.ToString());
				DataTable dtProductBatchDetail = CreateDT(batchQty);
				MyProject.Forms.frmPurchaseReturn.dtProductBatchDetail = dtProductBatchDetail;
			}
			frmBatchDetailGRR frmBatchDetailGRR2 = new frmBatchDetailGRR(batchProductDetail);
			frmBatchDetailGRR2.ShowInTaskbar = false;
			ModUtlGlobalFunctions.ApplyStyleSheet(frmBatchDetailGRR2, frmBatchDetailGRR2.Name);
			frmBatchDetailGRR2.ShowDialog();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void grdDispatchReceipt_LoadingRow(object sender, RowLoadEventArgs e)
	{
		try
		{
			if (grpDispatch.Enabled)
			{
				if ((e.Row.RowType == RowType.Record && Conversion.Val(e.Row.Cells[8].Text) != Conversion.Val(e.Row.Cells[5].Text)) ? true : false)
				{
					GridEXFormatStyle gridEXFormatStyle = new GridEXFormatStyle();
					gridEXFormatStyle.ForeColor = Color.Red;
					e.Row.Cells[8].FormatStyle = gridEXFormatStyle;
					e.Row.Cells[10].FormatStyle = gridEXFormatStyle;
				}
			}
			else if ((e.Row.RowType == RowType.Record && Conversion.Val(e.Row.Cells[8].Text) != Conversion.Val(e.Row.Cells[11].Text)) ? true : false)
			{
				GridEXFormatStyle gridEXFormatStyle2 = new GridEXFormatStyle();
				gridEXFormatStyle2.ForeColor = Color.Red;
				e.Row.Cells[11].FormatStyle = gridEXFormatStyle2;
				e.Row.Cells[13].FormatStyle = gridEXFormatStyle2;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void grdAllRecords_SelectionChanged1(object sender, EventArgs e)
	{
		if (grdAllRecords.RecordCount != 0 && grdAllRecords.GetRow().RowType != RowType.FilterRow)
		{
			if (grdAllRecords.GetRow().RowType == RowType.TotalRow)
			{
				grdAllRecords.Row = checked(grdAllRecords.Row - 1);
			}
			else if ((grdAllRecords.RecordCount > 0 && !blnIsFormLoading && grdAllRecords.GetRow().RowType != RowType.TotalRow) ? true : false)
			{
				FillLinkedSTRsListBox();
				FillOjects();
			}
		}
	}

	private void grdAllRecords_MouseClick(object sender, MouseEventArgs e)
	{
		if (grdAllRecords.RowCount > 0 && grdAllRecords.GetRow().RowType != RowType.FilterRow)
		{
			grdAllRecords_SelectionChanged1(RuntimeHelpers.GetObjectValue(sender), e);
		}
	}

	public void EnabelDisableAdjustmentCols()
	{
		if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdSTRAdjustment.GetTotalRow().Cells[6].Text.Trim(), "", TextCompare: false) == 0)
		{
			grdSTRAdjustment.GetTotalRow().Cells[6].Text = "0";
		}
		if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdSTRAdjustment.GetTotalRow().Cells[5].Text.Trim(), "", TextCompare: false) == 0)
		{
			grdSTRAdjustment.GetTotalRow().Cells[5].Text = "0";
		}
		if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdSTRAdjustment.GetRow().Cells[5].Text.Trim(), "", TextCompare: false) == 0)
		{
			grdSTRAdjustment.GetRow().Cells[5].Text = "0";
		}
		if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdSTRAdjustment.GetRow().Cells[6].Text.Trim(), "", TextCompare: false) == 0)
		{
			grdSTRAdjustment.GetRow().Cells[6].Text = "0";
		}
		if (Conversions.ToDouble(grdSTRAdjustment.GetTotalRow().Cells[6].Text) == Conversions.ToDouble(grdSTRAdjustment.GetTotalRow().Cells[5].Text) && Conversions.ToDouble(grdSTRAdjustment.GetRow().Cells[6].Text) != Conversions.ToDouble(grdSTRAdjustment.GetRow().Cells[5].Text))
		{
			grdSTRAdjustment.GetRow().Cells[7].Column.EditType = EditType.TextBox;
		}
		if (Conversions.ToDouble(grdSTRAdjustment.GetRow().Cells[5].Text) > Conversions.ToDouble(grdSTRAdjustment.GetRow().Cells[6].Text))
		{
			grdSTRAdjustment.GetRow().Cells[8].Column.EditType = EditType.TextBox;
			grdSTRAdjustment.GetRow().Cells[9].Column.EditType = EditType.TextBox;
			grdSTRAdjustment.GetRow().Cells[10].Column.EditType = EditType.TextBox;
			grdSTRAdjustment.GetRow().Cells[7].Column.EditType = EditType.TextBox;
		}
		else if (Conversions.ToDouble(grdSTRAdjustment.GetRow().Cells[5].Text) < Conversions.ToDouble(grdSTRAdjustment.GetRow().Cells[6].Text))
		{
			grdSTRAdjustment.GetRow().Cells[8].Column.EditType = EditType.NoEdit;
			grdSTRAdjustment.GetRow().Cells[9].Column.EditType = EditType.TextBox;
			grdSTRAdjustment.GetRow().Cells[10].Column.EditType = EditType.NoEdit;
			grdSTRAdjustment.GetRow().Cells[7].Column.EditType = EditType.TextBox;
		}
		else
		{
			grdSTRAdjustment.GetRow().Cells[8].Column.EditType = EditType.NoEdit;
			grdSTRAdjustment.GetRow().Cells[9].Column.EditType = EditType.NoEdit;
			grdSTRAdjustment.GetRow().Cells[10].Column.EditType = EditType.NoEdit;
			grdSTRAdjustment.GetRow().Cells[7].Column.EditType = EditType.TextBox;
		}
	}

	private void grdSTRAdjustment_SelectionChanged(object sender, EventArgs e)
	{
		EnabelDisableAdjustmentCols();
	}

	private void grdSTRAdjustment_UpdatingCell(object sender, UpdatingCellEventArgs e)
	{
		if (e.Column.Index == 9)
		{
			grdSTRAdjustment.GetRow().Cells[12].Value = Conversion.Val(grdSTRAdjustment.GetRow().Cells[5].Value.ToString()) + Conversion.Val(grdSTRAdjustment.GetRow().Cells[7].Value.ToString()) - Conversion.Val(grdSTRAdjustment.GetRow().Cells[8].Value.ToString()) + Conversion.Val(e.Value.ToString()) - Conversion.Val(grdSTRAdjustment.GetRow().Cells[11].Value.ToString());
			grdSTRAdjustment.GetRow().Cells[13].Value = (Conversion.Val(grdSTRAdjustment.GetRow().Cells[7].Value.ToString()) + Conversion.Val(e.Value.ToString())) * -1.0;
		}
		else if (e.Column.Index == 8)
		{
			grdSTRAdjustment.GetRow().Cells[12].Value = Conversion.Val(grdSTRAdjustment.GetRow().Cells[5].Value.ToString()) + Conversion.Val(grdSTRAdjustment.GetRow().Cells[7].Value.ToString()) - Conversion.Val(e.Value.ToString()) + Conversion.Val(grdSTRAdjustment.GetRow().Cells[9].Value.ToString()) - Conversion.Val(grdSTRAdjustment.GetRow().Cells[11].Value.ToString());
		}
		else if (e.Column.Index == 7)
		{
			grdSTRAdjustment.GetRow().Cells[13].Value = (Conversion.Val(e.Value.ToString()) + Conversion.Val(grdSTRAdjustment.GetRow().Cells[9].Value.ToString())) * -1.0;
		}
		else if (e.Column.Index == 10 && decimal.Compare(new decimal(Conversion.Val(e.Value.ToString()) + Conversion.Val(grdSTRAdjustment.GetRow().Cells[11].Value.ToString())), Math.Round(new decimal(Conversion.Val(grdSTRAdjustment.GetRow().Cells[5].Value.ToString()) - Conversion.Val(grdSTRAdjustment.GetRow().Cells[6].Value.ToString())), global::Utility.Utility.gintQtyRound, MidpointRounding.AwayFromZero)) > 0)
		{
			e.Value = 0;
			ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNoMoreSTRQty"));
		}
	}

	private void btnReceivedCopy_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				short num = (short)(grdDispatchReceipt.RecordCount - 1);
				short num2 = 0;
				while (true)
				{
					short num3 = num2;
					short num4 = num;
					if (num3 > num4)
					{
						break;
					}
					grdDispatchReceipt.GetRow(num2).BeginEdit();
					grdDispatchReceipt.GetRow(num2).Cells[11].Value = Conversion.Val(grdDispatchReceipt.GetRow(num2).Cells[8].Value.ToString());
					grdDispatchReceipt.GetRow(num2).Cells[13].Value = Conversion.Val(grdDispatchReceipt.GetRow(num2).Cells[11].Value.ToString()) * Conversion.Val(grdDispatchReceipt.GetRow(num2).Cells[15].Value.ToString());
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(grdDispatchReceipt.GetRow(num2).Cells[16].Value, 0, TextCompare: false))
					{
						grdDispatchReceipt.GetRow(num2).Cells[12].Value = Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(Conversion.Val(grdDispatchReceipt.GetRow(num2).Cells[8].Value.ToString()), Interaction.IIf(Conversion.Val(grdDispatchReceipt.GetRow(num2).Cells[16].Value.ToString()) == 0.0, 1, Conversion.Val(grdDispatchReceipt.GetRow(num2).Cells[16].Value.ToString())));
					}
					else
					{
						grdDispatchReceipt.GetRow(num2).Cells[12].Value = grdDispatchReceipt.GetRow(num2).Cells[11].Value.ToString();
					}
					grdDispatchReceipt.GetRow(num2).EndEdit();
					num2 = (short)unchecked(num2 + 1);
				}
				grdDispatchReceipt.Refetch();
				double num5 = Conversions.ToDouble(grdDispatchReceipt.GetTotal(grdDispatchReceipt.RootTable.Columns[8], AggregateFunction.Sum));
				double num6 = Conversions.ToDouble(grdDispatchReceipt.GetTotal(grdDispatchReceipt.RootTable.Columns[11], AggregateFunction.Sum));
				if (num5 != num6)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValidateRecevQty"));
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
				ProjectData.ClearProjectError();
			}
		}
	}

	private void TabSTRProcess_Selecting(object sender, TabControlCancelEventArgs e)
	{
		if (TabSTRProcess.SelectedTab == TabPgSTRViewer)
		{
			BlnFirstTime = !BlnFirstTime;
			ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
		}
		else
		{
			e.Cancel = true;
		}
	}

	public void SettingNewSTRGrid()
	{
		ObjNewSTRGridControl.Columns.Add("ProductItemID", typeof(string));
		ObjNewSTRGridControl.Columns.Add("ProductCode", typeof(string));
		ObjNewSTRGridControl.Columns.Add("ProductName", typeof(string));
		ObjNewSTRGridControl.Columns.Add("DispatchQuantity", typeof(double));
		ObjNewSTRGridControl.Columns.Add("DispatchShop", typeof(string));
		ObjNewSTRGridControl.Columns.Add("DispatchShopID", typeof(double));
		ObjNewSTRGridControl.Columns.Add("ReceiveShopID", typeof(double));
		ObjNewSTRGridControl.Columns.Add("ReceiveShop", typeof(string));
		ObjNewSTRGridControl.Columns.Add("DeliveryMode", typeof(string));
		grdNewSTR.DataSource = ObjNewSTRGridControl;
		grdNewSTR.RetrieveStructure();
		ObjDataTableCartoons.Columns.Add("ProductItemID", typeof(string));
		ObjDataTableCartoons.Columns.Add("Count", typeof(double));
		ObjDataTableCartoons.Columns.Add("Quantity", typeof(double));
		ObjDataTableCartoons.Columns.Add("Total", typeof(double));
		ObjDataTableCartoons.Columns.Add("Delete", typeof(Button));
		grdCartoons.DataSource = ObjDataTableCartoons;
		grdCartoons.RetrieveStructure();
		ApplyNesSTRGridSetting();
	}

	private void btnSetShop_Click(object sender, EventArgs e)
	{
		DAL.strBeforeGeneration strBeforeGeneration2 = new DAL.strBeforeGeneration();
		if (strBeforeGeneration2.IsBlockedProduct(Convert.ToInt32(((DataRowView)lstReceivingShops.SelectedItem)["Shop ID"].ToString()), Conversions.ToLong(grdSTRAdjustment.GetRow().Cells[2].Value.ToString())))
		{
			Interaction.MsgBox("This product is blocked for selected shop.", MsgBoxStyle.Critical, "Block Product");
			return;
		}
		if (!new STRProcessDAL_1().CheckNewSTRsAllowedInAdjustment(Conversions.ToInteger(grdAllRecords.GetRow().Cells[0].Value)))
		{
			ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSTRFurtherNotAllowed"));
		}
		if (Conversion.Val(grdSTRAdjustment.GetRow().Cells[10].Value.ToString()) <= 0.0)
		{
			ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSTRQuantityValidation"));
			return;
		}
		if (Conversion.Val(grdSTRAdjustment.GetRow().Cells[10].Value.ToString()) + Conversion.Val(grdSTRAdjustment.GetRow().Cells[11].Value.ToString()) > Math.Round(Conversion.Val(grdSTRAdjustment.GetRow().Cells[5].Value.ToString()) - Conversion.Val(grdSTRAdjustment.GetRow().Cells[6].Value.ToString()), global::Utility.Utility.gintQtyRound, MidpointRounding.AwayFromZero))
		{
			ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNoMoreSTRQty"));
			return;
		}
		int num = 0;
		checked
		{
			int num2 = grdNewSTR.RowCount - 1;
			num = 0;
			while (true)
			{
				int num3 = num;
				int num4 = num2;
				if (num3 > num4)
				{
					break;
				}
				if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdNewSTR.GetRow(num).Cells[0].Value.ToString(), grdSTRAdjustment.GetRow().Cells[2].Value.ToString(), TextCompare: false) == 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdNewSTR.GetRow(num).Cells[6].Value.ToString(), ((DataRowView)lstReceivingShops.SelectedItem)["Shop ID"].ToString(), TextCompare: false) == 0) ? true : false)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgProdExistsValidation"));
					return;
				}
				num++;
			}
			DataRow dataRow = ObjNewSTRGridControl.NewRow();
			dataRow["ProductItemID"] = RuntimeHelpers.GetObjectValue(grdSTRAdjustment.GetRow().Cells[2].Value);
			dataRow["ProductCode"] = RuntimeHelpers.GetObjectValue(grdSTRAdjustment.GetRow().Cells[3].Value);
			dataRow["ProductName"] = RuntimeHelpers.GetObjectValue(grdSTRAdjustment.GetRow().Cells[4].Value);
			dataRow["DispatchQuantity"] = RuntimeHelpers.GetObjectValue(grdSTRAdjustment.GetRow().Cells[10].Value);
			dataRow["DispatchShop"] = RuntimeHelpers.GetObjectValue(grdAllRecords.GetRow().Cells[13].Value);
			dataRow["DispatchShopID"] = RuntimeHelpers.GetObjectValue(grdAllRecords.GetRow().Cells[12].Value);
			dataRow["ReceiveShopID"] = RuntimeHelpers.GetObjectValue(lstReceivingShops.SelectedValue);
			dataRow["ReceiveShop"] = lstReceivingShops.Text;
			dataRow["DeliveryMode"] = grdAllRecords.GetRow().Cells[27].Text;
			ObjNewSTRGridControl.Rows.Add(dataRow);
			grdNewSTR.DataSource = ObjNewSTRGridControl;
			grdNewSTR.Refetch();
			ApplyAdjustmentGridSettings();
			grdSTRAdjustment.GetRow().Cells[11].Value = Conversion.Val(grdSTRAdjustment.GetRow().Cells[11].Value.ToString()) + Conversion.Val(grdSTRAdjustment.GetRow().Cells[10].Value.ToString());
			grdSTRAdjustment.GetRow().Cells[12].Value = Conversion.Val(grdSTRAdjustment.GetRow().Cells[5].Value.ToString()) + Conversion.Val(grdSTRAdjustment.GetRow().Cells[7].Value.ToString()) - Conversion.Val(grdSTRAdjustment.GetRow().Cells[8].Value.ToString()) + Conversion.Val(grdSTRAdjustment.GetRow().Cells[9].Value.ToString()) - Conversion.Val(grdSTRAdjustment.GetRow().Cells[11].Value.ToString());
			grdSTRAdjustment.RootTable.Columns[11].AggregateFunction = AggregateFunction.Sum;
			IsSetShopClicked = true;
			grdSTRAdjustment.UpdateData();
		}
	}

	private void btnShiftQuantity_Click(object sender, EventArgs e)
	{
		if (!new STRProcessDAL_1().CheckNewSTRsAllowedInAdjustment(Conversions.ToInteger(grdAllRecords.GetRow().Cells[0].Value)))
		{
			ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSTRFurtherNotAllowed"));
			return;
		}
		DataTable dataTable = (DataTable)grdNewSTR.DataSource;
		if (dataTable != null)
		{
			dataTable.Rows.Clear();
			grdNewSTR.Refetch();
		}
		int num = 0;
		string text = string.Empty;
		DAL.strBeforeGeneration strBeforeGeneration2 = new DAL.strBeforeGeneration();
		checked
		{
			int num2 = grdSTRAdjustment.RecordCount - 1;
			num = 0;
			while (true)
			{
				int num3 = num;
				int num4 = num2;
				if (num3 > num4)
				{
					break;
				}
				if (Conversion.Val(grdSTRAdjustment.GetRow(num).Cells[5].Value.ToString()) > Conversion.Val(grdSTRAdjustment.GetRow(num).Cells[6].Value.ToString()))
				{
					grdSTRAdjustment.GetRow(num).BeginEdit();
					if (strBeforeGeneration2.IsBlockedProduct(Convert.ToInt32(((DataRowView)lstReceivingShops.SelectedItem)["Shop ID"].ToString()), Convert.ToInt32(grdSTRAdjustment.GetRow(num).Cells[2].Value.ToString())))
					{
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, string.Empty, TextCompare: false) == 0)
						{
							text = Conversions.ToString(grdSTRAdjustment.GetRow(num).Cells[4].Value);
						}
						else if (!text.Contains(Conversions.ToString(grdSTRAdjustment.GetRow(num).Cells[4].Value)))
						{
							text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text + "\r\n", grdSTRAdjustment.GetRow(num).Cells[4].Value));
						}
					}
					else
					{
						grdSTRAdjustment.GetRow(num).Cells[10].Value = Conversion.Val(grdSTRAdjustment.GetRow(num).Cells[5].Value.ToString()) - Conversion.Val(grdSTRAdjustment.GetRow(num).Cells[6].Value.ToString());
						grdSTRAdjustment.GetRow(num).Cells[11].Value = Conversion.Val(grdSTRAdjustment.GetRow(num).Cells[10].Value.ToString());
						grdSTRAdjustment.GetRow(num).Cells[12].Value = Conversion.Val(grdSTRAdjustment.GetRow(num).Cells[5].Value.ToString()) + Conversion.Val(grdSTRAdjustment.GetRow(num).Cells[7].Value.ToString()) - Conversion.Val(grdSTRAdjustment.GetRow(num).Cells[8].Value.ToString()) + Conversion.Val(grdSTRAdjustment.GetRow(num).Cells[9].Value.ToString()) - Conversion.Val(grdSTRAdjustment.GetRow(num).Cells[11].Value.ToString());
						grdSTRAdjustment.GetRow(num).EndEdit();
						DataRow dataRow = ObjNewSTRGridControl.NewRow();
						dataRow["ProductItemID"] = RuntimeHelpers.GetObjectValue(grdSTRAdjustment.GetRow(num).Cells[2].Value);
						dataRow["ProductCode"] = RuntimeHelpers.GetObjectValue(grdSTRAdjustment.GetRow(num).Cells[3].Value);
						dataRow["ProductName"] = RuntimeHelpers.GetObjectValue(grdSTRAdjustment.GetRow(num).Cells[4].Value);
						dataRow["DispatchQuantity"] = RuntimeHelpers.GetObjectValue(grdSTRAdjustment.GetRow(num).Cells[10].Value);
						dataRow["DispatchShop"] = RuntimeHelpers.GetObjectValue(grdAllRecords.GetRow().Cells[13].Value);
						dataRow["DispatchShopID"] = RuntimeHelpers.GetObjectValue(grdAllRecords.GetRow().Cells[12].Value);
						dataRow["ReceiveShopID"] = RuntimeHelpers.GetObjectValue(lstReceivingShops.SelectedValue);
						dataRow["ReceiveShop"] = lstReceivingShops.Text;
						dataRow["DeliveryMode"] = grdAllRecords.GetRow().Cells[27].Text;
						ObjNewSTRGridControl.Rows.Add(dataRow);
					}
				}
				num++;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, string.Empty, TextCompare: false) != 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgProdBlockForShopValidation") + ".\r\n" + text);
			}
			grdNewSTR.DataSource = ObjNewSTRGridControl;
			grdNewSTR.Refetch();
			ApplyNesSTRGridSetting();
		}
	}

	private void txtDispatchedProducts_GetProduct(uiCtrlProductCode sender)
	{
		blnFound = false;
		double num = 0.0;
		STRProcessDAL_1 sTRProcessDAL_ = new STRProcessDAL_1();
		DAL.strBeforeGeneration strBeforeGeneration2 = new DAL.strBeforeGeneration();
		if (strBeforeGeneration2.IsBlockedProduct(Convert.ToInt32(grdAllRecords.GetRow().Cells[17].Text), sender.ProductItemID))
		{
			Interaction.MsgBox("This product is blocked for selected shop.", MsgBoxStyle.Critical, "Block Product");
			return;
		}
		DataTable dataTable = (DataTable)grdDispatchReceipt.DataSource;
		bool flag = false;
		bool flag2 = false;
		double num2 = 0.0;
		try
		{
			flag2 = Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("ShopBasePricesOnSTR"));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			flag2 = false;
			ProjectData.ClearProjectError();
		}
		string strSql;
		if (!flag2)
		{
			num2 = sender.Price;
		}
		else
		{
			strSql = "SELECT Prod_Item.Avg_Cost_Price, case when (Isnull(ShopPrice.Price,0)=0) then PrPrice.product_price else ShopPrice.Price End  as Product_Price, Prod_Item.Product_Item_ID FROM  dbo.tblProductItem Prod_Item Inner join tblDefproductprice PrPrice on  PrPrice.Product_item_id=Prod_Item.Product_item_id Left outer join (Select  Price, item_id from tblDefProductPriceShopBased  where Shop_id=" + grdAllRecords.GetRow().Cells[17].Text + ") ShopPrice ON Prod_Item.Product_Item_ID = ShopPrice.item_id  Where (Prod_Item.product_item_id = " + Conversions.ToString(sender.ProductItemID) + ") and ( '" + Strings.Format(RuntimeHelpers.GetObjectValue(grdAllRecords.GetRow().Cells[10].Value), "dd-MMM-yy") + "' BETWEEN PrPrice.Start_date And PrPrice.end_date or PrPrice.end_date is null) ";
			DataRow dataRow = new DALReports().ReturnDataRow(strSql);
			if (dataRow != null)
			{
				num2 = Conversions.ToDouble(Interaction.IIf(Information.IsDBNull(dataRow["Product_Price"].ToString()) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataRow["Product_Price"].ToString(), "", TextCompare: false) == 0), 0, dataRow["Product_Price"].ToString()));
			}
		}
		strSql = "";
		int num3 = 0;
		checked
		{
			int num4 = dataTable.Rows.Count - 1;
			num3 = 0;
			while (true)
			{
				int num5 = num3;
				int num6 = num4;
				if (num5 > num6)
				{
					break;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataTable.Rows[num3]["Product_Item_ID"], sender.ProductItemID, TextCompare: false))
				{
					if (blnSession)
					{
						dataTable.Rows[num3]["dispatch_quantity"] = Conversion.Val(dataTable.Rows[num3]["dispatch_quantity"].ToString()) + dblSessionQty;
						dataTable.Rows[num3]["DispatchQty_inPacks"] = Math.Round(Conversion.Val(dataTable.Rows[num3]["dispatch_quantity"].ToString()) / sender.ConFactor, global::Utility.Utility.gintQtyRound);
						dataTable.Rows[num3]["Carton_No"] = dblSessionName;
					}
					else if (!txtDispatchedProducts.UsingForSessions)
					{
						dataTable.Rows[num3]["dispatch_quantity"] = Conversion.Val(dataTable.Rows[num3]["dispatch_quantity"].ToString()) + 1.0;
						dataTable.Rows[num3]["DispatchQty_inPacks"] = Math.Round(Conversions.ToDouble(dataTable.Rows[num3]["dispatch_quantity"].ToString()) / sender.ConFactor, global::Utility.Utility.gintQtyRound);
					}
					dataTable.Rows[num3]["Dispatched_Value"] = num2 * Conversion.Val(RuntimeHelpers.GetObjectValue(dataTable.Rows[num3]["dispatch_quantity"]));
					blnFound = true;
					break;
				}
				num3++;
			}
			if (!blnFound)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Talk_Time"), "cGrate", TextCompare: false) == 0)
				{
					DataTable dataTable2 = (DataTable)grdDispatchReceipt.DataSource;
					if (new DAL.strBeforeGeneration().isTalkTimeLineItem(Conversions.ToInteger(dataTable2.Rows[0]["Product_item_id"])))
					{
						ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgTalkTimeSTRNewItem"));
						return;
					}
				}
				strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Select config_value From tblShopConfiguration Where Shop_ID = ", grdAllRecords.GetRow().Cells[12].Value), " AND config_name = 'new_item_in_str_dispatch'"));
				object instance = new DALReports().ReturnDataRow(strSql);
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(NewLateBinding.LateIndexGet(instance, new object[1] { "config_value" }, null))))
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(NewLateBinding.LateIndexGet(instance, new object[1] { "config_value" }, null), false, TextCompare: false))
					{
						ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNewProductStrNotAllowed"));
						return;
					}
				}
				else
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNewProductStrNotAllowed"));
				}
			}
			if (blnFound)
			{
				if (Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("IsEnableDispatchdetails").ToString()))
				{
					grpCartoonsDetail.Visible = true;
					ObjProductInfo = sender;
					DataTable dataTable3 = (DataTable)grdCartoons.DataSource;
					ObjDataTableCartoonsFinal.Merge(dataTable3);
					dataTable3.Rows.Clear();
					DataRow[] array = ObjDataTableCartoonsFinal.Select("ProductItemID = " + Conversions.ToString(sender.ProductItemID));
					DataRow[] array2 = array;
					foreach (DataRow row in array2)
					{
						dataTable3.ImportRow(row);
						ObjDataTableCartoonsFinal.Rows.Remove(row);
					}
					grdCartoons.Refetch();
					txtCartoonsCount.Focus();
				}
				else
				{
					grdDispatchReceipt.Refetch();
				}
				return;
			}
			if (Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("IsEnableDispatchdetails").ToString()))
			{
				grpCartoonsDetail.Visible = true;
				ObjProductInfo = sender;
				DataTable dataTable3 = (DataTable)grdCartoons.DataSource;
				ObjDataTableCartoonsFinal.Merge(dataTable3);
				dataTable3.Rows.Clear();
				grdCartoons.Refetch();
				txtCartoonsCount.Focus();
				return;
			}
			DataRow dataRow2 = dataTable.NewRow();
			dataRow2["line_item_id"] = sender.LineItemID;
			dataRow2["Product_Item_ID"] = sender.ProductItemID;
			dataRow2["Product"] = sender.ProductCode;
			dataRow2["Product_Name"] = sender.ProductName;
			dataRow2["Existing_Qty"] = "0";
			dataRow2["str_quantity"] = "0";
			dataRow2["str_qty_in_packs"] = "0";
			dataRow2["carton_no"] = RuntimeHelpers.GetObjectValue(Interaction.IIf(blnSession, dblSessionName, ""));
			dataRow2["dispatch_quantity"] = RuntimeHelpers.GetObjectValue(Interaction.IIf(txtDispatchedProducts.UsingForSessions, dblSessionQty, "1"));
			dataRow2["Dispatched_Value"] = RuntimeHelpers.GetObjectValue(Interaction.IIf(txtDispatchedProducts.UsingForSessions, num2 * dblSessionQty, Conversion.Val(num2 * 1.0)));
			dataRow2["receive_quantity"] = "0";
			dataRow2["ReceiveQty_inPacks"] = "0";
			dataRow2["Received_Value"] = "0";
			dataRow2["str_item_id"] = "0";
			dataRow2["Descr"] = num2;
			dataRow2["pur_con_factor"] = sender.ConFactor;
			Type typeFromHandle = typeof(Math);
			object[] array3 = new object[2]
			{
				Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(dataRow2["dispatch_quantity"], sender.ConFactor),
				global::Utility.Utility.gintQtyRound
			};
			object[] arguments = array3;
			bool[] array4 = new bool[2] { false, true };
			object obj = NewLateBinding.LateGet(null, typeFromHandle, "Round", arguments, null, null, array4);
			if (array4[1])
			{
				global::Utility.Utility.gintQtyRound = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(int));
			}
			dataRow2["DispatchQty_inPacks"] = RuntimeHelpers.GetObjectValue(obj);
			dataTable.Rows.Add(dataRow2);
			grdDispatchReceipt.Refetch();
			IsDispatch = true;
		}
	}

	private void txtReceiveProducts_GetProduct(uiCtrlProductCode sender)
	{
		blnFound = false;
		DataTable dataTable = (DataTable)grdDispatchReceipt.DataSource;
		bool flag = false;
		double num = 0.0;
		try
		{
			flag = Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("ShopBasePricesOnSTR"));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			flag = false;
			ProjectData.ClearProjectError();
		}
		string strSql;
		if (!flag)
		{
			num = sender.Price;
		}
		else
		{
			strSql = "SELECT Prod_Item.Avg_Cost_Price, case when (Isnull(ShopPrice.Price,0)=0) then PrPrice.product_price else ShopPrice.Price End  as Product_Price, Prod_Item.Product_Item_ID FROM  dbo.tblProductItem Prod_Item Inner join tblDefproductprice PrPrice on  PrPrice.Product_item_id=Prod_Item.Product_item_id Left outer join (Select  Price, item_id from tblDefProductPriceShopBased  where Shop_id=" + grdAllRecords.GetRow().Cells[17].Text + ") ShopPrice ON Prod_Item.Product_Item_ID = ShopPrice.item_id  Where (Prod_Item.product_item_id = " + Conversions.ToString(sender.ProductItemID) + ") and ( '" + Strings.Format(RuntimeHelpers.GetObjectValue(grdAllRecords.GetRow().Cells[10].Value), "dd-MMM-yy") + "' BETWEEN PrPrice.Start_date And PrPrice.end_date or PrPrice.end_date is null) ";
			DataRow dataRow = new DALReports().ReturnDataRow(strSql);
			if (dataRow != null)
			{
				num = Conversions.ToDouble(Interaction.IIf(Information.IsDBNull(dataRow["Product_Price"].ToString()) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataRow["Product_Price"].ToString(), "", TextCompare: false) == 0), 0, dataRow["Product_Price"].ToString()));
			}
		}
		strSql = "";
		int num2 = 0;
		checked
		{
			int num3 = dataTable.Rows.Count - 1;
			num2 = 0;
			while (true)
			{
				int num4 = num2;
				int num5 = num3;
				if (num4 > num5)
				{
					break;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataTable.Rows[num2]["Product_Item_ID"], sender.ProductItemID, TextCompare: false))
				{
					if (dblSessionQty != 0.0)
					{
						dataTable.Rows[num2]["receive_quantity"] = Conversion.Val(dataTable.Rows[num2]["receive_quantity"].ToString()) + dblSessionQty;
						dataTable.Rows[num2]["Received_Value"] = num * Conversion.Val(RuntimeHelpers.GetObjectValue(dataTable.Rows[num2]["receive_quantity"]));
						dataTable.Rows[num2]["receiveQty_inPacks"] = Math.Round(Conversions.ToDouble(dataTable.Rows[num2]["receive_quantity"].ToString()) / sender.ConFactor, global::Utility.Utility.gintQtyRound);
					}
					else if (!txtReceiveProducts.UsingForSessions)
					{
						dataTable.Rows[num2]["receive_quantity"] = Conversion.Val(dataTable.Rows[num2]["receive_quantity"].ToString()) + 1.0;
						dataTable.Rows[num2]["Received_Value"] = num * Conversion.Val(RuntimeHelpers.GetObjectValue(dataTable.Rows[num2]["receive_quantity"]));
						dataTable.Rows[num2]["receiveQty_inPacks"] = Math.Round(Conversions.ToDouble(dataTable.Rows[num2]["receive_quantity"].ToString()) / sender.ConFactor, global::Utility.Utility.gintQtyRound);
					}
					blnFound = true;
					break;
				}
				num2++;
			}
			if (!blnFound)
			{
				DataRow dataRow2 = dataTable.NewRow();
				dataRow2["line_item_id"] = sender.LineItemID;
				dataRow2["Product_Item_ID"] = sender.ProductItemID;
				dataRow2["Product"] = sender.ProductCode;
				dataRow2["Product_Name"] = sender.ProductName;
				dataRow2["Existing_Qty"] = "0";
				dataRow2["str_quantity"] = "0";
				dataRow2["carton_no"] = "";
				dataRow2["dispatch_quantity"] = "0";
				dataRow2["Dispatched_Value"] = "0";
				dataRow2["receive_quantity"] = RuntimeHelpers.GetObjectValue(Interaction.IIf(txtReceiveProducts.UsingForSessions, dblSessionQty, "1"));
				dataRow2["Received_Value"] = RuntimeHelpers.GetObjectValue(Interaction.IIf(txtReceiveProducts.UsingForSessions, num * dblSessionQty, Conversion.Val(num * 1.0)));
				dataRow2["str_item_id"] = "0";
				dataRow2["Descr"] = num;
				dataRow2["str_qty_in_packs"] = "0";
				Type typeFromHandle = typeof(Math);
				object[] array = new object[2]
				{
					Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(dataRow2["receive_quantity"], sender.ConFactor),
					global::Utility.Utility.gintQtyRound
				};
				bool[] array2 = new bool[2] { false, true };
				object obj = NewLateBinding.LateGet(null, typeFromHandle, "Round", array, null, null, array2);
				if (array2[1])
				{
					global::Utility.Utility.gintQtyRound = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[1]), typeof(int));
				}
				dataRow2["ReceiveQty_inPacks"] = RuntimeHelpers.GetObjectValue(obj);
				dataRow2["pur_con_factor"] = sender.ConFactor;
				dataRow2["DispatchQty_inPacks"] = "0";
				dataTable.Rows.Add(dataRow2);
				grdDispatchReceipt.Refetch();
			}
			IsDispatch = false;
		}
	}

	private void txtCartoonsQuantity_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Asc(e.KeyChar).ToString(), "13", TextCompare: false) == 0 && ((Conversion.Val(txtCartoonsQuantity.Text) > 0.0 && Conversion.Val(txtCartoonsCount.Text) > 0.0) ? true : false))
		{
			DataTable dataTable = (DataTable)grdCartoons.DataSource;
			DataRow dataRow = dataTable.NewRow();
			dataRow["ProductItemID"] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(ObjProductInfo, null, "ProductItemID", new object[0], null, null, null));
			dataRow["Count"] = txtCartoonsCount.Text;
			dataRow["Quantity"] = txtCartoonsQuantity.Text;
			dataRow["Total"] = Conversion.Val(txtCartoonsCount.Text) * Conversion.Val(txtCartoonsQuantity.Text);
			dataTable.Rows.Add(dataRow);
			grdCartoons.Refetch();
			grdCartoons.RetrieveStructure();
			txtCartoonsCount.Text = "";
			txtCartoonsQuantity.Text = "";
			txtCartoonsCount.Focus();
			ApplyNesSTRGridSetting();
		}
	}

	private void btnCloseDialog_Click(object sender, EventArgs e)
	{
		grpCartoonsDetail.Visible = false;
		string text = "";
		double num = 0.0;
		int num2 = 0;
		int num3 = 0;
		DataTable dataTable = (DataTable)grdCartoons.DataSource;
		checked
		{
			int num4 = dataTable.Rows.Count - 1;
			num2 = 0;
			while (true)
			{
				int num5 = num2;
				int num6 = num4;
				if (num5 > num6)
				{
					break;
				}
				if (num2 > 0)
				{
					text += " + ";
				}
				num3 = (int)Math.Round((double)num3 + Conversion.Val(dataTable.Rows[num2]["Count"].ToString()));
				text = text + " " + dataTable.Rows[num2]["Count"].ToString() + " * " + dataTable.Rows[num2]["Quantity"].ToString();
				num += Conversion.Val(dataTable.Rows[num2]["Count"].ToString()) * Conversion.Val(dataTable.Rows[num2]["Quantity"].ToString());
				num2++;
			}
			if (num3 == 0)
			{
				num3 = 1;
				text = "1 * 1";
				num = 1.0;
			}
			DataTable dataTable2 = (DataTable)grdDispatchReceipt.DataSource;
			if (!blnFound)
			{
				DataRow dataRow = dataTable2.NewRow();
				dataRow["line_item_id"] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(ObjProductInfo, null, "LineItemID", new object[0], null, null, null));
				dataRow["Product_Item_ID"] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(ObjProductInfo, null, "ProductItemID", new object[0], null, null, null));
				dataRow["Product"] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(ObjProductInfo, null, "ProductCode", new object[0], null, null, null));
				dataRow["Product_Name"] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(ObjProductInfo, null, "ProductName", new object[0], null, null, null));
				dataRow["Existing_Qty"] = "0";
				dataRow["str_quantity"] = "0";
				dataRow["carton_no"] = "Total Counts Are " + Conversions.ToString(num3) + " == " + text + " == ";
				dataRow["dispatch_quantity"] = num;
				dataRow["Dispatched_Value"] = Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(NewLateBinding.LateGet(ObjProductInfo, null, "Price", new object[0], null, null, null), num));
				dataRow["receive_quantity"] = "0";
				dataRow["Received_Value"] = "0";
				dataRow["str_item_id"] = "0";
				dataRow["Descr"] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(ObjProductInfo, null, "Price", new object[0], null, null, null));
				dataRow["pur_con_factor"] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(ObjProductInfo, null, "confactor", new object[0], null, null, null));
				dataTable2.Rows.Add(dataRow);
				grdDispatchReceipt.Refetch();
				return;
			}
			int num7 = dataTable2.Rows.Count - 1;
			num2 = 0;
			while (true)
			{
				int num8 = num2;
				int num6 = num7;
				if (num8 <= num6)
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataTable2.Rows[num2]["Product_Item_ID"], NewLateBinding.LateGet(ObjProductInfo, null, "ProductItemID", new object[0], null, null, null), TextCompare: false))
					{
						dataTable2.Rows[num2]["carton_no"] = "Total Counts Are " + Conversions.ToString(num3) + " ( " + text + " ) ";
						dataTable2.Rows[num2]["dispatch_quantity"] = num;
						dataTable2.Rows[num2]["Dispatched_Value"] = Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(NewLateBinding.LateGet(ObjProductInfo, null, "Price", new object[0], null, null, null), num));
					}
					num2++;
					continue;
				}
				break;
			}
		}
	}

	private void uibtnDatesUpdates_Click(object sender, EventArgs e)
	{
		try
		{
			string text = "";
			DALReports dALReports = new DALReports();
			text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" Select Max(check_date) as MaxiPhysicalAuditDate From tblPhysicalInventoryChecks Where shop_ID = ", grdAllRecords.GetValue(12)), " AND status = 'Close'"));
			if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dALReports.ReturnDataRow(text)[0])))
			{
				DateTime t = Conversions.ToDate(dALReports.ReturnDataRow(text)[0].ToString());
				if (DateTime.Compare(Conversions.ToDate(grdAllRecords.GetValue(11)), t) < 0)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsg_Sav_Dis_Dt_Less_Phy_Audit_Dt"));
					return;
				}
				if (DateTime.Compare(uiDispatchDateToUpdate.Value.Date, t) < 0)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsg_Dis_Dt_MustBeGreater_Phy_Audit_Dt"));
					return;
				}
			}
			text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" Select Max(check_date) as MaxiPhysicalAuditDate From tblPhysicalInventoryChecks Where shop_ID = ", grdAllRecords.GetValue(17)), " AND status = 'Close'"));
			if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dALReports.ReturnDataRow(text)[0])))
			{
				DateTime t = Conversions.ToDate(dALReports.ReturnDataRow(text)[0].ToString());
				if (DateTime.Compare(Conversions.ToDate(grdAllRecords.GetValue(16)), t) < 0)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsg_Sav_Rec_Dt_Less_Phy_Audit_Dt"));
					return;
				}
				if (DateTime.Compare(uiReceiveDateToUpdate.Value.Date, t) < 0)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsg_Rec_Dt_MustBeGreater_Phy_Audit_Dt"));
					return;
				}
			}
			grpDates.Visible = false;
			UpdateDates();
			blnIsFormLoading = true;
			FillSTRGrid();
			blnIsFormLoading = false;
			if ((grdAllRecords.RecordCount > 0 && !blnIsFormLoading) ? true : false)
			{
				FillLinkedSTRsListBox();
				FillOjects();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void UpdateDates()
	{
		try
		{
			mobjModel = new STRProcess();
			STRProcess sTRProcess = mobjModel;
			sTRProcess.STRID = grdAllRecords.GetValue(0).ToString();
			sTRProcess.DispatchedDate = uiDispatchDateToUpdate.Value.Date;
			sTRProcess.ReceiveDate = uiReceiveDateToUpdate.Value.Date;
			sTRProcess.DispatchShopId = grdAllRecords.GetRow().Cells[12].Text;
			sTRProcess.ReceiveShopId = grdAllRecords.GetRow().Cells[17].Text;
			sTRProcess = null;
			if (!Conversions.ToBoolean(new STRProcessDAL_1().UpdateDates(mobjModel)))
			{
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void UpdateLogisticInfo()
	{
		try
		{
			IsValidate();
			mobjModel = new STRProcess();
			STRProcess sTRProcess = mobjModel;
			sTRProcess.STRID = grdAllRecords.GetValue(0).ToString();
			sTRProcess.LogisticPartnerID = Conversions.ToInteger(ddlLogisticPartner.SelectedValue);
			sTRProcess.ConsignmentNo = txtConsignmentNo.Text.Trim();
			sTRProcess.Boxes = txtBoxes.Text.Trim();
			sTRProcess.Weight = txtWeight.Text.Trim();
			sTRProcess.VehicleNo = txtVehicleNo.Text.Trim();
			sTRProcess.DriverName = txtDriverName.Text.Trim();
			sTRProcess.GatePassNo = checked((int)Math.Round(Conversion.Val(txtGatePass.Text.Trim())));
			sTRProcess.DispatchShopId = grdAllRecords.GetRow().Cells[12].Text;
			sTRProcess.ReceiveShopId = grdAllRecords.GetRow().Cells[17].Text;
			sTRProcess = null;
			if (!Conversions.ToBoolean(new STRProcessDAL_1().UpdateLogisticInfo(mobjModel)))
			{
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void btnUpdateDates_Click(object sender, EventArgs e)
	{
		if (grdAllRecords.RowCount <= 0)
		{
			ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNoSTRSelectedForPrinting"));
		}
		else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetValue(21).ToString(), "Close", TextCompare: false) == 0)
		{
			grpDates.Visible = true;
			grpDates.BringToFront();
			uiDispatchDateToUpdate.Value = Conversions.ToDate(grdAllRecords.GetValue(11).ToString());
			uiReceiveDateToUpdate.Value = Conversions.ToDate(grdAllRecords.GetValue(16).ToString());
		}
	}

	private void btnSTRPrintPrice_Click(object sender, EventArgs e)
	{
		strbtnControl = "";
		rptSizeCount = 8;
		ToolStripMenuItem toolStripMenuItem = (ToolStripMenuItem)sender;
		string text = "";
		string text2 = "";
		string text3 = "";
		string text4 = "";
		text = " SELECT  TOP (9223372036854775807)  tblStrs.str_master_id,tblStrItems.str_item_id, tblStrs.str_number, tblStrs.str_status, TblSecurityUser3.User_name AS IssuedBy, TblSecurityUser1.User_name AS DispatchedBy, TblSecurityUser2.User_name AS ReceivedBy, tblStrs.issue_date, tblStrs.str_mode,  tblStrs.dispatch_date, tblDefShops.shop_name AS DispatchShop,tblDefShops.address As DispShopAddress,tblDefShops.STN_no,tblDefShops.phone1 As Disp_phone1, tblDefShops.phone2 As Disp_phone2 ,tblDefShops.shop_code As DispShopCode,tblStrs.dispatch_status, tblStrs.receive_date,tblDefProducts.Pur_Con_factor ,  tblDefShops1.shop_name AS ReceiveShop,tblDefShops1.shop_code As RecvShopCode,tblDefShopEmployees.Field_Name As RecvShopPharmacist,tblDefShops1.address As RecvShopAddress,cboProductGender.field_name As  ProductGender,";
		text += " (SELECT     config_value     FROM dbo.tblRCMSConfiguration   WHERE      (config_name = 'invoice_company_name')) AS company_name,  (SELECT     config_value FROM          dbo.tblRCMSConfiguration AS tblRCMSConfiguration_1  WHERE      (config_name = 'company_address')) AS company_address, ";
		if (Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("product_code_only").ToString()))
		{
			if (optBoth.Checked)
			{
				text += " tblStrs.receive_status, tblStrs.delivery_media, tblStrs.Dispatch_Delivery_Media, case when (case when (tblStrs.Ref_No = '' or tblStrs.Ref_No = '0' or tblStrs.Ref_No is null) then Convert(nvarchar(50),tblstrs.Str_Request_ID) else tblStrs.Ref_No end) = '0' then  '' else case when (tblStrs.Ref_No = '' or tblStrs.Ref_No = '0' or tblStrs.Ref_No is null) then Convert(nvarchar(50),tblstrs.Str_Request_ID) else tblStrs.Ref_No end end AS [Ref No], tblStrs.comments, tblStrItems.carton_no, ' [ ' + tblDefProducts.Product_number  + ' ]' +  '     ' + tblDefProducts.item_name  AS Product_number, tblDefCombinitions.field_name AS CombName, tblDefSizes.field_code AS SizeCode, tblDefCombinitions.field_code AS CombCode, tblStrItems.str_quantity,  tblStrItems.dispatch_quantity,";
			}
			else if (optProductName.Checked)
			{
				text += " tblStrs.receive_status, tblStrs.delivery_media, tblStrs.Dispatch_Delivery_Media, case when (case when (tblStrs.Ref_No = '' or tblStrs.Ref_No = '0' or tblStrs.Ref_No is null) then Convert(nvarchar(50),tblstrs.Str_Request_ID) else tblStrs.Ref_No end) = '0' then  '' else case when (tblStrs.Ref_No = '' or tblStrs.Ref_No = '0' or tblStrs.Ref_No is null) then Convert(nvarchar(50),tblstrs.Str_Request_ID) else tblStrs.Ref_No end end AS [Ref No], tblStrs.comments, tblStrItems.carton_no,  tblDefProducts.item_name  AS Product_number, tblDefCombinitions.field_name AS CombName, tblDefProducts.Product_number as Code, tblDefSizes.field_code AS SizeCode, tblDefCombinitions.field_code AS CombCode, tblStrItems.str_quantity,  tblStrItems.dispatch_quantity, ";
			}
			else if (optProductCode.Checked)
			{
				text += " tblStrs.receive_status, tblStrs.delivery_media, tblStrs.Dispatch_Delivery_Media, case when (case when (tblStrs.Ref_No = '' or tblStrs.Ref_No = '0' or tblStrs.Ref_No is null) then Convert(nvarchar(50),tblstrs.Str_Request_ID) else tblStrs.Ref_No end) = '0' then  '' else case when (tblStrs.Ref_No = '' or tblStrs.Ref_No = '0' or tblStrs.Ref_No is null) then Convert(nvarchar(50),tblstrs.Str_Request_ID) else tblStrs.Ref_No end end AS [Ref No], tblStrs.comments, tblStrItems.carton_no, ' [ ' + tblDefProducts.Product_number + ' ]'  AS Product_number, tblDefCombinitions.field_name AS CombName,  tblDefSizes.field_code AS SizeCode, tblDefCombinitions.field_code AS CombCode, tblStrItems.str_quantity,  tblStrItems.dispatch_quantity, ";
			}
		}
		else if (optBoth.Checked)
		{
			text += " tblStrs.receive_status, tblStrs.delivery_media, tblStrs.Dispatch_Delivery_Media, case when (case when (tblStrs.Ref_No = '' or tblStrs.Ref_No = '0' or tblStrs.Ref_No is null) then Convert(nvarchar(50),tblstrs.Str_Request_ID) else tblStrs.Ref_No end) = '0' then  '' else case when (tblStrs.Ref_No = '' or tblStrs.Ref_No = '0' or tblStrs.Ref_No is null) then Convert(nvarchar(50),tblstrs.Str_Request_ID) else tblStrs.Ref_No end end AS [Ref No], tblStrs.comments, tblStrItems.carton_no, ' [ ' + tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code  + ' ]' + '    ' + tblDefProducts.item_name  AS Product_number, tblDefCombinitions.field_name AS CombName,  tblDefSizes.field_code AS SizeCode, tblDefCombinitions.field_code AS CombCode, tblStrItems.str_quantity,  tblStrItems.dispatch_quantity, ";
		}
		else if (optProductName.Checked)
		{
			text += " tblStrs.receive_status, tblStrs.delivery_media, tblStrs.Dispatch_Delivery_Media, case when (case when (tblStrs.Ref_No = '' or tblStrs.Ref_No = '0' or tblStrs.Ref_No is null) then Convert(nvarchar(50),tblstrs.Str_Request_ID) else tblStrs.Ref_No end) = '0' then  '' else case when (tblStrs.Ref_No = '' or tblStrs.Ref_No = '0' or tblStrs.Ref_No is null) then Convert(nvarchar(50),tblstrs.Str_Request_ID) else tblStrs.Ref_No end end AS [Ref No], tblStrs.comments, tblStrItems.carton_no, tblDefProducts.item_name +  '    ' + tblDefSizes.field_code + '      ' + tblDefCombinitions.field_name  AS Product_number, tblDefCombinitions.field_name AS CombName, tblDefProducts.Product_number as Code, tblDefSizes.field_code AS SizeCode, tblDefCombinitions.field_code AS CombCode, tblStrItems.str_quantity,  tblStrItems.dispatch_quantity, ";
		}
		else if (optProductCode.Checked)
		{
			text += " tblStrs.receive_status, tblStrs.delivery_media, tblStrs.Dispatch_Delivery_Media, case when (case when (tblStrs.Ref_No = '' or tblStrs.Ref_No = '0' or tblStrs.Ref_No is null) then Convert(nvarchar(50),tblstrs.Str_Request_ID) else tblStrs.Ref_No end) = '0' then  '' else case when (tblStrs.Ref_No = '' or tblStrs.Ref_No = '0' or tblStrs.Ref_No is null) then Convert(nvarchar(50),tblstrs.Str_Request_ID) else tblStrs.Ref_No end end AS [Ref No], tblStrs.comments, tblStrItems.carton_no, ' [ ' + tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code  + ' ]'  AS Product_number, tblDefCombinitions.field_name AS CombName,  tblDefSizes.field_code AS SizeCode, tblDefCombinitions.field_code AS CombCode, tblStrItems.str_quantity,  tblStrItems.dispatch_quantity, ";
		}
		if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("EnablSignedOrderPrint").ToUpper(), "TRUE", TextCompare: false) == 0) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("SignedOredrWarehouse"), "0", TextCompare: false) != 0))
		{
			text += " tblWarehouse.shop_name As warehouse_name,tblWarehouse.shop_code As warehouse_code,tblWarehouse.address As warehouse_address, tblWarehouse.phone1 As warehouse_phone1,tblWarehouse.phone2 As warehouse_phone2, tblWarehouse.STN_no As warehouse_STN_no,tblwarehousePharmacist.field_name As Warehouse_Pharmacist,";
		}
		DateTime dateTime = Conversions.ToDate("1900-01-01");
		string strSql = "select top 1 receive_shop_id,  issue_date from tblstrs where str_id = " + grdAllRecords.GetValue(0).ToString() + "";
		DataTable dataTable = new DAL.DALReports().GetDataTable(strSql);
		int num = default(int);
		if (dataTable != null && dataTable.Rows.Count > 0)
		{
			num = Conversions.ToInteger(dataTable.Rows[0]["receive_shop_id"].ToString());
			dateTime = Conversions.ToDate(dataTable.Rows[0]["issue_date"].ToString());
		}
		text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text + " tblStrItems.receive_quantity, ", Interaction.IIf(optCostShow.Checked, "ISNULL(tblStrItems.cost_price, 0) AS product_price", "tblStrItems.product_price")), ", tblDefSizes.sort_order, tblDefCombinitions.sort_order AS Expr1, tblDefProducts.sort_order AS Expr2, tblDefSizes.field_name AS Expr3,tblProductItem.CustomerSKUCode As SKUCode,cboProductLifeType.field_name as StyleNumber,udf.discountedprice as Discount,udf.discountType as discountType "), " FROM tblDefShops RIGHT OUTER JOIN tblDefCombinitions INNER JOIN tblProductItem INNER JOIN tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN tblStrItems ON tblProductItem.Product_Item_ID = tblStrItems.Product_Item_ID INNER JOIN tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id ON tblDefCombinitions.combinition_id = tblProductItem.Combinition_id RIGHT OUTER JOIN TblSecurityUser AS TblSecurityUser3 RIGHT OUTER JOIN tblStrs ON TblSecurityUser3.User_id = tblStrs.issue_user_id ON tblStrItems.str_id = tblStrs.str_id ON tblDefShops.shop_id = tblStrs.dispatch_shop_id LEFT OUTER JOIN tblDefShops AS tblDefShops1 ON tblStrs.receive_shop_id = tblDefShops1.shop_id LEFT OUTER JOIN TblSecurityUser AS TblSecurityUser2 ON tblStrs.receive_user_id = TblSecurityUser2.User_id LEFT OUTER JOIN TblSecurityUser AS TblSecurityUser1 ON tblStrs.dispatch_user_id = TblSecurityUser1.User_id left outer join cboProductGender ON tblDefProducts.Gender = cboProductGender.Product_Gender_ID left join cboProductLifeType on cboProductLifeType.Product_Life_Type_ID=tblDefProducts.product_life_type "), "      left outer join (select top(1) tblDefShopEmployees.Field_Name,tblDefShopEmployees.shop_id from tblDefShopEmployees "), " inner join tbldefEmployeeType  on tbldefEmployeeType.employee_Type_ID = tblDefShopEmployees.Employee_Type_ID  where tbldefEmployeeType.field_Name like 'Pharmacist' and end_date is null) tblDefShopEmployees ON tblDefShops1.Shop_ID = tblDefShopEmployees.Shop_ID "), " left outer join (Select shop_id,shop_name,shop_code,address,phone1,phone2,STN_no from tblDefShops ) As tblWarehouse ON  tblWarehouse.shop_id = "), global::Utility.Utility.GetSystemConfigurationValue("SignedOredrWarehouse")), " left outer join  dbo.[ufnGetDiscountedPrice]("), num), ",'"), Strings.Format(dateTime, "yyyy-MM-dd")), "') Udf on udf.productitemid = tblStrItems.Product_Item_ID "));
		if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("EnablSignedOrderPrint").ToUpper(), "TRUE", TextCompare: false) == 0) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("SignedOredrWarehouse"), "0", TextCompare: false) != 0))
		{
			text = text + " left outer join (SELECT Top(1)    tblDefShopEmployees.field_name, tblDefShopEmployees.shop_id   FROM          tblDefShopEmployees INNER JOIN  tblDefEmployeeType ON tblDefEmployeeType.employee_type_id = tblDefShopEmployees.employee_type_id  WHERE      (tblDefEmployeeType.field_name LIKE '%Pharmacist%') and end_date is null  and (tblDefShopEmployees.shop_id = " + global::Utility.Utility.GetSystemConfigurationValue("SignedOredrWarehouse") + " )) AS tblwarehousePharmacist ON tblwarehousePharmacist.shop_id = tblWarehouse.shop_id ";
		}
		text = text + " Where (tblStrs.str_id = " + grdAllRecords.GetValue(0).ToString() + ")  ";
		if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(toolStripMenuItem.Name, "btnSTRSinedOrderReport", TextCompare: false) == 0)
		{
			text += " And  product_life_type in (Select product_life_type_id from cboProductLifeType where field_name in ('Narcotics','Drug')) ";
		}
		text += " ORDER BY  tblDefProducts.sort_order, Product_number, tblDefCombinitions.sort_order, tblDefSizes.sort_order, tblDefSizes.field_name ";
		ObjReportDataTable = new STRProcessDAL_1().GetAll(text);
		text3 = "if exists (select * from dbo.sysobjects where id = object_id(N'[dbo].[vwStrNew]') and OBJECTPROPERTY(id, N'IsView') = 1)  drop view [dbo].[vwStrNew]";
		DALReports dALReports = new DALReports();
		dALReports.ExecuteQuery(text3);
		string strSql2 = "CREATE VIEW vwStrNew AS " + text;
		dALReports.ExecuteQuery(strSql2);
		if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(toolStripMenuItem.Name, "btnSTRPrintSS", TextCompare: false) == 0)
		{
			Print_Report(IsDiscountedPrice: false);
		}
		strbtnControl = toolStripMenuItem.Name;
		FunAddReportPramaters();
		if (!is3InchReport)
		{
			rptViewer rptViewer2 = new rptViewer();
			rptViewer2.Text = Text;
			rptViewer2.Show();
		}
	}

	public string FunAddReportCriteria()
	{
		string result = default(string);
		return result;
	}

	string IReportsInterface.FunAddReportCriteria()
	{
		//ILSpy generated this explicit interface implementation from .override directive in FunAddReportCriteria
		return this.FunAddReportCriteria();
	}

	public void FunAddReportPramaters()
	{
		checked
		{
			try
			{
				string text = "";
				Hashtable hashtable = new Hashtable();
				string strSql = " select dispatch_shop_id from tblStrs where str_id = " + grdAllRecords.GetValue(0).ToString() + " and dispatch_shop_id = " + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + " ";
				DataTable dataTable = new DALReports().GetDataTable(strSql);
				if (dataTable.Rows.Count > 0)
				{
					BlnStrStatus = true;
				}
				strSql = " select receive_shop_id from tblStrs where str_id = " + grdAllRecords.GetValue(0).ToString() + " and receive_shop_id = " + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + " ";
				DataTable dataTable2 = new DALReports().GetDataTable(strSql);
				if (dataTable2.Rows.Count != 0)
				{
					BlnStrStatus = false;
				}
				int num = ObjReportDataTable.Rows.Count - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					text += ObjReportDataTable.Rows[num2]["carton_no"].ToString();
					num2++;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strbtnControl, "btnSTRDiscount", TextCompare: false) == 0)
				{
					hashtable.Add("Cartons", text);
					hashtable.Add("PriceType", RuntimeHelpers.GetObjectValue(Interaction.IIf(optCostShow.Checked, "Cost", "Retail")));
					hashtable.Add("ProductQtyRound", Conversion.Val(global::Utility.Utility.gintQtyRound));
					hashtable.Add("blnEnablePointInQty", Conversion.Val(global::Utility.Utility.gintQtyRound));
					hashtable.Add("blnEnablePointInValue", Conversion.Val(global::Utility.Utility.gintAmountRound));
					hashtable.Add("ReportPath", "\\Inventory Reports\\crptStDiscount.rpt");
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strbtnControl, "btnSTRPrintSS", TextCompare: false) != 0)
				{
					hashtable.Add("ProductQtyRound", Conversion.Val(global::Utility.Utility.gintQtyRound));
					hashtable.Add("blnEnablePointInValue", Conversion.Val(global::Utility.Utility.gintAmountRound));
					hashtable.Add("PriceType", RuntimeHelpers.GetObjectValue(Interaction.IIf(optCostShow.Checked, "Cost", "Retail")));
					hashtable.Add("Cartons", text);
					if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strbtnControl, "btnPrintSTR", TextCompare: false) == 0 && !chk_3inch.Checked) ? true : false)
					{
						hashtable.Add("ReportPath", "\\Inventory Reports\\crptSt.rpt");
					}
					else if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strbtnControl, "btnPrintSTR", TextCompare: false) == 0 && chk_3inch.Checked) ? true : false)
					{
						hashtable.Add("StrType", BlnStrStatus);
						hashtable.Add("ReportPath", "\\Inventory Reports\\crptStr3inch.rpt");
					}
					else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strbtnControl, "btnSTRPrintSKU", TextCompare: false) == 0)
					{
						hashtable.Add("ReportPath", "\\Inventory Reports\\crptStWithSKU.rpt");
					}
					else if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strbtnControl, "btnSTRPharma", TextCompare: false) == 0 && !chk_3inch.Checked) ? true : false)
					{
						hashtable.Add("ReportPath", "\\Inventory Reports\\crptStrPharma.rpt");
					}
					else if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strbtnControl, "btnStrPharmaManufacturer", TextCompare: false) == 0 && !chk_3inch.Checked) ? true : false)
					{
						hashtable.Add("ReportPath", "\\Inventory Reports\\crptStrPharmaManufacturer.rpt");
					}
					else if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strbtnControl, "btnStrPharmaManufacturerBatchWise", TextCompare: false) == 0 && !chk_3inch.Checked) ? true : false)
					{
						hashtable.Add("ReportPath", "\\Inventory Reports\\crptStrPharmaManufacturerBatch.rpt");
					}
					else if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strbtnControl, "btnSTRPharmaDistBatch", TextCompare: false) == 0 && !chk_3inch.Checked) ? true : false)
					{
						hashtable.Add("ReportPath", "\\Inventory Reports\\crptStrPharmaDistBatch.rpt");
					}
					else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strbtnControl, "btnSTRPrintSKULandscape", TextCompare: false) == 0)
					{
						hashtable.Add("@Product_code_Only", RuntimeHelpers.GetObjectValue(Interaction.IIf(Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("product_code_only").ToString()), 1, 0)));
						hashtable.Add("@optBoth", RuntimeHelpers.GetObjectValue(Interaction.IIf(optBoth.Checked, 1, 0)));
						hashtable.Add("@optProductName", RuntimeHelpers.GetObjectValue(Interaction.IIf(optProductName.Checked, 1, 0)));
						hashtable.Add("@optProductCode", RuntimeHelpers.GetObjectValue(Interaction.IIf(optProductCode.Checked, 1, 0)));
						hashtable.Add("@optCostShow", RuntimeHelpers.GetObjectValue(Interaction.IIf(optCostShow.Checked, "Cost", "Retail")));
						hashtable.Add("@STR_id", grdAllRecords.GetValue(0).ToString());
						hashtable.Add("@PriceType", RuntimeHelpers.GetObjectValue(Interaction.IIf(optCostShow.Checked, "Cost", "Retail")));
						hashtable.Add("@Cartons", text);
						hashtable.Add("ReportPath", "\\Inventory Reports\\crptStWithSKULandscape.rpt");
					}
					else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strbtnControl, "btnSTRSignedOrderReport", TextCompare: false) == 0)
					{
						hashtable.Add("ReportPath", "\\Inventory Reports\\crptStSinedOrderReport.rpt");
					}
					else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strbtnControl, "btnSTRWithLocationsPrintandscape", TextCompare: false) == 0)
					{
						hashtable.Add("@Product_code_Only", RuntimeHelpers.GetObjectValue(Interaction.IIf(Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("product_code_only").ToString()), 1, 0)));
						hashtable.Add("@optBoth", RuntimeHelpers.GetObjectValue(Interaction.IIf(optBoth.Checked, 1, 0)));
						hashtable.Add("@optProductName", RuntimeHelpers.GetObjectValue(Interaction.IIf(optProductName.Checked, 1, 0)));
						hashtable.Add("@optProductCode", RuntimeHelpers.GetObjectValue(Interaction.IIf(optProductCode.Checked, 1, 0)));
						hashtable.Add("@optCostShow", RuntimeHelpers.GetObjectValue(Interaction.IIf(optCostShow.Checked, "Cost", "Retail")));
						hashtable.Add("@STR_id", grdAllRecords.GetValue(0).ToString());
						hashtable.Add("@PriceType", RuntimeHelpers.GetObjectValue(Interaction.IIf(optCostShow.Checked, "Cost", "Retail")));
						hashtable.Add("@Cartons", text);
						hashtable.Add("ReportPath", "\\Inventory Reports\\crptStrLocations.rpt");
					}
					else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strbtnControl, "BtnSTRDispatchReport", TextCompare: false) == 0)
					{
						hashtable.Add("ProductDetailType", RuntimeHelpers.GetObjectValue(Interaction.IIf(optBoth.Checked, "Both", RuntimeHelpers.GetObjectValue(Interaction.IIf(optProductName.Checked, "ProductName", "ProductCode")))));
						hashtable.Add("TotalCarton", TotalCarton);
						hashtable.Add("ReportPath", "\\Inventory Reports\\crptStrDispatch.rpt");
					}
					else
					{
						hashtable.Add("ReportPath", "\\Inventory Reports\\crptStrNew.rpt");
					}
					if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strbtnControl, "btnPrintSTR", TextCompare: false) == 0 && chk_3inch.Checked) ? true : false)
					{
						ReportViewerFor2005 reportViewerFor = new ReportViewerFor2005();
						reportViewerFor.Print = false;
						reportViewerFor.paramlist = hashtable;
						reportViewerFor.InvoiceType = "STR3InchNew";
						reportViewerFor.ShowDialog();
						reportViewerFor.HideDetail = false;
						reportViewerFor.Dispose();
						is3InchReport = true;
					}
					else
					{
						is3InchReport = false;
					}
				}
				else
				{
					is3InchReport = false;
					hashtable.Add("Cartons", text);
					hashtable.Add("PriceType", RuntimeHelpers.GetObjectValue(Interaction.IIf(optCostShow.Checked, "Cost", "Retail")));
					hashtable.Add("ProductQtyRound", Conversion.Val(global::Utility.Utility.gintQtyRound));
					hashtable.Add("blnEnablePointInQty", Conversion.Val(global::Utility.Utility.gintQtyRound));
					hashtable.Add("blnEnablePointInValue", Conversion.Val(global::Utility.Utility.gintAmountRound));
					if (rptSizeCount > 9)
					{
						hashtable.Add("ReportPath", "\\Inventory Reports\\crptStrSS16.rpt");
					}
					else
					{
						hashtable.Add("ReportPath", "\\Inventory Reports\\crptStrSS.rpt");
					}
				}
				if (!is3InchReport)
				{
					hashtable.Add("PrintRights", "True");
					hashtable.Add("ExportRights", "True");
					global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.SetReportParametersList, hashtable);
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
		}
	}

	void IReportsInterface.FunAddReportPramaters()
	{
		//ILSpy generated this explicit interface implementation from .override directive in FunAddReportPramaters
		this.FunAddReportPramaters();
	}

	private void txtMasterSTRNoFrom_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (!(Versioned.IsNumeric(e.KeyChar) | (Strings.Asc(e.KeyChar) == 8)))
		{
			e.Handled = true;
		}
	}

	private void txtMasterSTRNoTo_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (!(Versioned.IsNumeric(e.KeyChar) | (Strings.Asc(e.KeyChar) == 8)))
		{
			e.Handled = true;
		}
	}

	private void ddlDispatchShopFilter_SelectedIndexChanged(object sender, EventArgs e)
	{
		btnSearch_Click(null, null);
	}

	private void ddlReceiveShopFilter_SelectedIndexChanged(object sender, EventArgs e)
	{
		btnSearch_Click(null, null);
	}

	private void ddlSTRStatusFilter_SelectedIndexChanged(object sender, EventArgs e)
	{
		btnSearch_Click(null, null);
	}

	private void optDispatchFilter_CheckedChanged(object sender, EventArgs e)
	{
		btnSearch_Click(null, null);
		FillStatusList();
	}

	private void OptReceiveFilter_CheckedChanged(object sender, EventArgs e)
	{
		btnSearch_Click(null, null);
		FillStatusList();
	}

	private void dtpEndDate_ValueChanged(object sender, EventArgs e)
	{
		btnSearch_Click(null, null);
	}

	private void dtpStartDate_ValueChanged(object sender, EventArgs e)
	{
		btnSearch_Click(null, null);
	}

	private void optIssue_CheckedChanged(object sender, EventArgs e)
	{
		btnSearch_Click(null, null);
	}

	private void optDispatch_CheckedChanged(object sender, EventArgs e)
	{
		btnSearch_Click(null, null);
	}

	private void optReceive_CheckedChanged(object sender, EventArgs e)
	{
		btnSearch_Click(null, null);
	}

	private void txtMasterSTRNoTo_LostFocus(object sender, EventArgs e)
	{
		btnSearch_Click(null, null);
	}

	private void optRetail_CheckedChanged(object sender, EventArgs e)
	{
		if (optRetail.Checked)
		{
			grdAllRecords.RootTable.Columns[6].Visible = false;
			grdAllRecords.RootTable.Columns[9].Visible = false;
			grdAllRecords.RootTable.Columns[5].Visible = true;
			grdAllRecords.RootTable.Columns[8].Visible = true;
		}
	}

	private void optCost_CheckedChanged(object sender, EventArgs e)
	{
		if (optCost.Checked)
		{
			grdAllRecords.RootTable.Columns[6].Visible = true;
			grdAllRecords.RootTable.Columns[9].Visible = true;
			grdAllRecords.RootTable.Columns[5].Visible = false;
			grdAllRecords.RootTable.Columns[8].Visible = false;
		}
	}

	private void optBothRC_CheckedChanged(object sender, EventArgs e)
	{
		if (optBothRC.Checked)
		{
			grdAllRecords.RootTable.Columns[6].Visible = true;
			grdAllRecords.RootTable.Columns[9].Visible = true;
			grdAllRecords.RootTable.Columns[5].Visible = true;
			grdAllRecords.RootTable.Columns[8].Visible = true;
		}
	}

	private void btnCancelSTR_Click(object sender, EventArgs e)
	{
		try
		{
			if (grdAllRecords.RowCount <= 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSTRSelectionValidation"));
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetValue(14).ToString(), "Awaited", TextCompare: false) != 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSTRCannotCancel"));
			}
			else if (Interaction.MsgBox(ModUtlGlobalFunctions.GetMessageString("gMsgSTRCancelConfirmation") + grdAllRecords.GetValue(2).ToString(), MsgBoxStyle.Exclamation | MsgBoxStyle.YesNo | MsgBoxStyle.DefaultButton2, ModUtlGlobalFunctions.GetMessageString("gMsgSTRBeCareful")) == MsgBoxResult.Yes && Interaction.MsgBox(ModUtlGlobalFunctions.GetMessageString("gMsgSTRCancelConfirmation1") + grdAllRecords.GetValue(2).ToString(), MsgBoxStyle.Exclamation | MsgBoxStyle.YesNo | MsgBoxStyle.DefaultButton2, ModUtlGlobalFunctions.GetMessageString("gMsgSTRCanceling")) == MsgBoxResult.Yes)
			{
				mobjModel = new STRProcess();
				STRProcess sTRProcess = mobjModel;
				sTRProcess.STRID = grdAllRecords.GetValue(0).ToString();
				sTRProcess.DispatchedDate = CBOCollectionDAL.GetServerDateTime();
				sTRProcess.DispatchShopId = grdAllRecords.GetRow().Cells[12].Text;
				sTRProcess.ReceiveShopId = grdAllRecords.GetRow().Cells[17].Text;
				sTRProcess = null;
				STRProcessDAL_1 sTRProcessDAL_ = new STRProcessDAL_1();
				sTRProcessDAL_.CancelSTR(mobjModel);
				blnIsFormLoading = true;
				FillSTRGrid();
				blnIsFormLoading = false;
				if ((grdAllRecords.RecordCount > 0 && !blnIsFormLoading) ? true : false)
				{
					FillLinkedSTRsListBox();
					FillOjects();
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void grdDispatchReceipt_RecordUpdated(object sender, EventArgs e)
	{
	}

	private void grdDispatchReceipt_UpdatingCell(object sender, UpdatingCellEventArgs e)
	{
		grdDispatchReceipt.UpdateData();
		if (e.Column.Index == 8)
		{
			grdDispatchReceipt.GetRow().BeginEdit();
			grdDispatchReceipt.GetRow().Cells[10].Value = Conversion.Val(e.Value.ToString()) * Conversion.Val(grdDispatchReceipt.GetRow().Cells[15].Value.ToString());
			grdDispatchReceipt.GetRow().EndEdit();
		}
		if (e.Column.Index == 11)
		{
			grdDispatchReceipt.GetRow().BeginEdit();
			grdDispatchReceipt.GetRow().Cells[13].Value = Conversion.Val(e.Value.ToString()) * Conversion.Val(grdDispatchReceipt.GetRow().Cells[15].Value.ToString());
			grdDispatchReceipt.GetRow().EndEdit();
		}
		if (e.Column.Index == 9)
		{
			grdDispatchReceipt.GetRow().BeginEdit();
			grdDispatchReceipt.GetRow().Cells[10].Value = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(Conversion.Val(e.Value.ToString()), Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdDispatchReceipt.GetRow().Cells[16].Value, 0, TextCompare: false), 1, RuntimeHelpers.GetObjectValue(grdDispatchReceipt.GetRow().Cells[16].Value))), grdDispatchReceipt.GetRow().Cells[15].Value);
			grdDispatchReceipt.GetRow().EndEdit();
		}
		if (e.Column.Index == 12)
		{
			grdDispatchReceipt.GetRow().BeginEdit();
			grdDispatchReceipt.GetRow().Cells[13].Value = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(Conversion.Val(e.Value.ToString()), Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdDispatchReceipt.GetRow().Cells[16].Value, 0, TextCompare: false), 1, RuntimeHelpers.GetObjectValue(grdDispatchReceipt.GetRow().Cells[16].Value))), grdDispatchReceipt.GetRow().Cells[15].Value);
			grdDispatchReceipt.GetRow().EndEdit();
		}
		double.TryParse(grdDispatchReceipt.GetValue(8).ToString(), out var result);
		double.TryParse(grdDispatchReceipt.GetValue(11).ToString(), out var result2);
		if (result < 0.0)
		{
			e.Value = 0;
		}
		else if (result2 < 0.0)
		{
			e.Value = 0;
		}
	}

	private void SessionControl_GetUpdatedData(uiCtrlSessions sender)
	{
		if (grpDispatch.Enabled)
		{
			try
			{
				DataTable dataTable = new DataTable();
				dataTable = sender.TblUpdates;
				if (dataTable != null)
				{
					blnSession = true;
					foreach (DataRow row in dataTable.Rows)
					{
						dblSessionQty = Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", row["Quantity"]));
						dblSessionName = Conversions.ToString(Interaction.IIf(row.Table.Columns.Count > 5, row["SessionName"].ToString(), ""));
						txtDispatchedProducts.Text = "";
						txtDispatchedProducts.txtProductCode.Text = Conversions.ToString(row["ProductCode"]);
						txtDispatchedProducts.UsingForSessions = true;
						txtDispatchedProducts.txtProductCode_Validating(txtDispatchedProducts.txtProductCode, null);
						dblSessionQty = 0.0;
						dblSessionName = "";
						txtDispatchedProducts.txtProductCode.Text = "";
						txtDispatchedProducts.UsingForSessions = false;
					}
					dblSessionQty = 0.0;
					dblSessionName = "";
					txtDispatchedProducts.txtProductCode.Text = "";
					blnSession = false;
				}
				return;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
				ProjectData.ClearProjectError();
				return;
			}
		}
		if (!grpReceive.Enabled)
		{
			return;
		}
		try
		{
			DataTable dataTable2 = new DataTable();
			dataTable2 = sender.TblUpdates;
			if (dataTable2 == null)
			{
				return;
			}
			blnSession = true;
			foreach (DataRow row2 in dataTable2.Rows)
			{
				dblSessionQty = Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", row2["Quantity"]));
				txtReceiveProducts.Text = "";
				txtReceiveProducts.txtProductCode.Text = Conversions.ToString(row2["ProductCode"]);
				txtReceiveProducts.UsingForSessions = true;
				txtReceiveProducts.txtProductCode_Validating(txtDispatchedProducts.txtProductCode, null);
				dblSessionQty = 0.0;
				txtReceiveProducts.txtProductCode.Text = "";
				txtReceiveProducts.UsingForSessions = false;
			}
			dblSessionQty = 0.0;
			txtReceiveProducts.txtProductCode.Text = "";
			blnSession = false;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void grpFilterGrid_Enter(object sender, EventArgs e)
	{
	}

	private void ReportSTRPharma(object sender, EventArgs e)
	{
		try
		{
			strbtnControl = "";
			rptSizeCount = 8;
			string text = "";
			string text2 = "";
			text = " SELECT DISTINCT TOP 100 PERCENT tblStrs.str_master_id, tblStrs.str_number, tblStrs.str_status, TblSecurityUser3.User_name AS IssuedBy, TblSecurityUser1.User_name AS DispatchedBy, TblSecurityUser2.User_name AS ReceivedBy, tblStrs.issue_date, tblStrs.str_mode,  tblStrs.dispatch_date, tblDefShops.shop_name AS DispatchShop, tblStrs.dispatch_status, tblStrs.receive_date,  tblDefShops1.shop_name AS ReceiveShop,substring(tblDefShops1.address,1, case when (tblDefShops1.address like '%Home%') then charindex('Home',tblDefShops1.address)-1 else len(tblDefShops1.address) end) As Receive_Shop_Address, ";
			if (Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("product_code_only").ToString()))
			{
				if (optBoth.Checked)
				{
					text += " tblStrs.receive_status, tblStrs.delivery_media, tblStrs.Dispatch_Delivery_Media, case when (case when (tblStrs.Ref_No = '' or tblStrs.Ref_No = '0' or tblStrs.Ref_No is null) then Convert(nvarchar(50),tblstrs.Str_Request_ID) else tblStrs.Ref_No end) = '0' then  '' else case when (tblStrs.Ref_No = '' or tblStrs.Ref_No = '0' or tblStrs.Ref_No is null) then Convert(nvarchar(50),tblstrs.Str_Request_ID) else tblStrs.Ref_No end end AS [Ref No], tblStrs.comments, tblStrItems.carton_no, ' [ ' + tblDefProducts.Product_number  + ' ]' +  '     ' + tblDefProducts.item_name  AS Product_number, tblDefCombinitions.field_name AS CombName, tblDefSizes.field_code AS SizeCode, tblDefCombinitions.field_code AS CombCode, tblStrItems.str_quantity,  tblStrItems.dispatch_quantity, ";
				}
				else if (optProductName.Checked)
				{
					text += " tblStrs.receive_status, tblStrs.delivery_media, tblStrs.Dispatch_Delivery_Media,case when (case when (tblStrs.Ref_No = '' or tblStrs.Ref_No = '0' or tblStrs.Ref_No is null) then Convert(nvarchar(50),tblstrs.Str_Request_ID) else tblStrs.Ref_No end) = '0' then  '' else case when (tblStrs.Ref_No = '' or tblStrs.Ref_No = '0' or tblStrs.Ref_No is null) then Convert(nvarchar(50),tblstrs.Str_Request_ID) else tblStrs.Ref_No end end AS [Ref No], tblStrs.comments, tblStrItems.carton_no,  tblDefProducts.item_name  AS Product_number, tblDefCombinitions.field_name AS CombName, tblDefProducts.Product_number as Code, tblDefSizes.field_code AS SizeCode, tblDefCombinitions.field_code AS CombCode, tblStrItems.str_quantity,  tblStrItems.dispatch_quantity, ";
				}
				else if (optProductCode.Checked)
				{
					text += " tblStrs.receive_status, tblStrs.delivery_media, tblStrs.Dispatch_Delivery_Media, case when (case when (tblStrs.Ref_No = '' or tblStrs.Ref_No = '0' or tblStrs.Ref_No is null) then Convert(nvarchar(50),tblstrs.Str_Request_ID) else tblStrs.Ref_No end) = '0' then  '' else case when (tblStrs.Ref_No = '' or tblStrs.Ref_No = '0' or tblStrs.Ref_No is null) then Convert(nvarchar(50),tblstrs.Str_Request_ID) else tblStrs.Ref_No end end AS [Ref No], tblStrs.comments, tblStrItems.carton_no, ' [ ' + tblDefProducts.Product_number + ' ]'  AS Product_number, tblDefCombinitions.field_name AS CombName,  tblDefSizes.field_code AS SizeCode, tblDefCombinitions.field_code AS CombCode, tblStrItems.str_quantity,  tblStrItems.dispatch_quantity, ";
				}
			}
			else if (optBoth.Checked)
			{
				text += " tblStrs.receive_status, tblStrs.delivery_media, tblStrs.Dispatch_Delivery_Media, case when (case when (tblStrs.Ref_No = '' or tblStrs.Ref_No = '0' or tblStrs.Ref_No is null) then Convert(nvarchar(50),tblstrs.Str_Request_ID) else tblStrs.Ref_No end) = '0' then  '' else case when (tblStrs.Ref_No = '' or tblStrs.Ref_No = '0' or tblStrs.Ref_No is null) then Convert(nvarchar(50),tblstrs.Str_Request_ID) else tblStrs.Ref_No end end AS [Ref No], tblStrs.comments, tblStrItems.carton_no, ' [ ' + tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code  + ' ]' + '    ' + tblDefProducts.item_name  AS Product_number, tblDefCombinitions.field_name AS CombName,  tblDefSizes.field_code AS SizeCode, tblDefCombinitions.field_code AS CombCode, tblStrItems.str_quantity,  tblStrItems.dispatch_quantity, ";
			}
			else if (optProductName.Checked)
			{
				text += " tblStrs.receive_status, tblStrs.delivery_media, tblStrs.Dispatch_Delivery_Media, case when (case when (tblStrs.Ref_No = '' or tblStrs.Ref_No = '0' or tblStrs.Ref_No is null) then Convert(nvarchar(50),tblstrs.Str_Request_ID) else tblStrs.Ref_No end) = '0' then  '' else case when (tblStrs.Ref_No = '' or tblStrs.Ref_No = '0' or tblStrs.Ref_No is null) then Convert(nvarchar(50),tblstrs.Str_Request_ID) else tblStrs.Ref_No end end AS [Ref No], tblStrs.comments, tblStrItems.carton_no, tblDefProducts.item_name +  '    ' + tblDefSizes.field_code + '      ' + tblDefCombinitions.field_name  AS Product_number, tblDefCombinitions.field_name AS CombName, tblDefProducts.Product_number as Code, tblDefSizes.field_code AS SizeCode, tblDefCombinitions.field_code AS CombCode, tblStrItems.str_quantity,  tblStrItems.dispatch_quantity, ";
			}
			else if (optProductCode.Checked)
			{
				text += " tblStrs.receive_status, tblStrs.delivery_media, tblStrs.Dispatch_Delivery_Media, case when (case when (tblStrs.Ref_No = '' or tblStrs.Ref_No = '0' or tblStrs.Ref_No is null) then Convert(nvarchar(50),tblstrs.Str_Request_ID) else tblStrs.Ref_No end) = '0' then  '' else case when (tblStrs.Ref_No = '' or tblStrs.Ref_No = '0' or tblStrs.Ref_No is null) then Convert(nvarchar(50),tblstrs.Str_Request_ID) else tblStrs.Ref_No end end AS [Ref No], tblStrs.comments, tblStrItems.carton_no, ' [ ' + tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code  + ' ]'  AS Product_number, tblDefCombinitions.field_name AS CombName,  tblDefSizes.field_code AS SizeCode, tblDefCombinitions.field_code AS CombCode, tblStrItems.str_quantity,  tblStrItems.dispatch_quantity, ";
			}
			text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text + " tblStrItems.receive_quantity, ", Interaction.IIf(optCostShow.Checked, "ISNULL(tblStrItems.cost_price, 0) AS product_price", "tblStrItems.product_price")), ", tblDefSizes.sort_order, tblDefCombinitions.sort_order AS Expr1, tblDefProducts.sort_order AS Expr2, tblDefSizes.field_name AS Expr3,tblProductItem.CustomerSKUCode As SKUCode,isnull(tblDefSuppliers.field_name,'None') AS Supplier, tblDefProducts.Pur_Con_factor "), " FROM tblDefShops RIGHT OUTER JOIN tblDefCombinitions INNER JOIN tblProductItem INNER JOIN tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN tblStrItems ON tblProductItem.Product_Item_ID = tblStrItems.Product_Item_ID INNER JOIN tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id ON tblDefCombinitions.combinition_id = tblProductItem.Combinition_id RIGHT OUTER JOIN TblSecurityUser AS TblSecurityUser3 RIGHT OUTER JOIN tblStrs ON TblSecurityUser3.User_id = tblStrs.issue_user_id ON tblStrItems.str_id = tblStrs.str_id ON tblDefShops.shop_id = tblStrs.dispatch_shop_id LEFT OUTER JOIN tblDefShops AS tblDefShops1 ON tblStrs.receive_shop_id = tblDefShops1.shop_id LEFT OUTER JOIN TblSecurityUser AS TblSecurityUser2 ON tblStrs.receive_user_id = TblSecurityUser2.User_id LEFT OUTER JOIN TblSecurityUser AS TblSecurityUser1 ON tblStrs.dispatch_user_id = TblSecurityUser1.User_id "), " LEFT OUTER JOIN tblDefSuppliers ON tblDefProducts.supplier_id = tblDefSuppliers.supplier_id "), " Where (tblStrs.str_id = "), grdAllRecords.GetValue(0).ToString()), ") "), " ORDER BY Supplier,tblDefProducts.sort_order, Product_number, tblDefCombinitions.sort_order, tblDefSizes.sort_order, tblDefSizes.field_name "));
			ObjReportDataTable = new STRProcessDAL_1().GetAll(text);
			text2 = "if exists (select * from dbo.sysobjects where id = object_id(N'[dbo].[vwStrPharma]') and OBJECTPROPERTY(id, N'IsView') = 1)  drop view [dbo].[vwStrPharma]";
			DALReports dALReports = new DALReports();
			dALReports.ExecuteQuery(text2);
			string strSql = "CREATE VIEW vwStrPharma AS " + text;
			dALReports.ExecuteQuery(strSql);
			strbtnControl = "btnSTRPharma";
			FunAddReportPramaters();
			rptViewer rptViewer2 = new rptViewer();
			rptViewer2.Text = Text;
			rptViewer2.Show();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void ReportStrPharmaManufacturer(object sender, EventArgs e)
	{
		try
		{
			strbtnControl = "";
			rptSizeCount = 8;
			string text = "";
			string text2 = "";
			text = " SELECT DISTINCT TOP 100 PERCENT tblStrs.str_master_id, tblStrs.str_number, tblStrs.str_status, TblSecurityUser3.User_name AS IssuedBy, TblSecurityUser1.User_name AS DispatchedBy, TblSecurityUser2.User_name AS ReceivedBy, tblStrs.issue_date, tblStrs.str_mode,  tblStrs.dispatch_date, tblDefShops.shop_name AS DispatchShop, tblStrs.dispatch_status, tblStrs.receive_date,  tblDefShops1.shop_name AS ReceiveShop ,";
			if (Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("product_code_only").ToString()))
			{
				if (optBoth.Checked)
				{
					text += " tblStrs.receive_status, tblStrs.delivery_media, tblStrs.Dispatch_Delivery_Media, case when (case when (tblStrs.Ref_No = '' or tblStrs.Ref_No = '0' or tblStrs.Ref_No is null) then Convert(nvarchar(50),tblstrs.Str_Request_ID) else tblStrs.Ref_No end) = '0' then  '' else case when (tblStrs.Ref_No = '' or tblStrs.Ref_No = '0' or tblStrs.Ref_No is null) then Convert(nvarchar(50),tblstrs.Str_Request_ID) else tblStrs.Ref_No end end AS [Ref No], tblStrs.comments, tblStrItems.carton_no, ' [ ' + tblDefProducts.Product_number  + ' ]' +  '     ' + tblDefProducts.item_name  AS Product_number, tblDefCombinitions.field_name AS CombName, tblDefSizes.field_code AS SizeCode, tblDefCombinitions.field_code AS CombCode, tblStrItems.str_quantity,  tblStrItems.dispatch_quantity, ";
				}
				else if (optProductName.Checked)
				{
					text += " tblStrs.receive_status, tblStrs.delivery_media, tblStrs.Dispatch_Delivery_Media, case when (case when (tblStrs.Ref_No = '' or tblStrs.Ref_No = '0' or tblStrs.Ref_No is null) then Convert(nvarchar(50),tblstrs.Str_Request_ID) else tblStrs.Ref_No end) = '0' then  '' else case when (tblStrs.Ref_No = '' or tblStrs.Ref_No = '0' or tblStrs.Ref_No is null) then Convert(nvarchar(50),tblstrs.Str_Request_ID) else tblStrs.Ref_No end end AS [Ref No], tblStrs.comments, tblStrItems.carton_no,  tblDefProducts.item_name  AS Product_number, tblDefCombinitions.field_name AS CombName, tblDefProducts.Product_number as Code, tblDefSizes.field_code AS SizeCode, tblDefCombinitions.field_code AS CombCode, tblStrItems.str_quantity,  tblStrItems.dispatch_quantity, ";
				}
				else if (optProductCode.Checked)
				{
					text += " tblStrs.receive_status, tblStrs.delivery_media, tblStrs.Dispatch_Delivery_Media, case when (case when (tblStrs.Ref_No = '' or tblStrs.Ref_No = '0' or tblStrs.Ref_No is null) then Convert(nvarchar(50),tblstrs.Str_Request_ID) else tblStrs.Ref_No end) = '0' then  '' else case when (tblStrs.Ref_No = '' or tblStrs.Ref_No = '0' or tblStrs.Ref_No is null) then Convert(nvarchar(50),tblstrs.Str_Request_ID) else tblStrs.Ref_No end end AS [Ref No], tblStrs.comments, tblStrItems.carton_no, ' [ ' + tblDefProducts.Product_number + ' ]'  AS Product_number, tblDefCombinitions.field_name AS CombName,  tblDefSizes.field_code AS SizeCode, tblDefCombinitions.field_code AS CombCode, tblStrItems.str_quantity,  tblStrItems.dispatch_quantity, ";
				}
			}
			else if (optBoth.Checked)
			{
				text += " tblStrs.receive_status, tblStrs.delivery_media, tblStrs.Dispatch_Delivery_Media, case when (case when (tblStrs.Ref_No = '' or tblStrs.Ref_No = '0' or tblStrs.Ref_No is null) then Convert(nvarchar(50),tblstrs.Str_Request_ID) else tblStrs.Ref_No end) = '0' then  '' else case when (tblStrs.Ref_No = '' or tblStrs.Ref_No = '0' or tblStrs.Ref_No is null) then Convert(nvarchar(50),tblstrs.Str_Request_ID) else tblStrs.Ref_No end end AS [Ref No], tblStrs.comments, tblStrItems.carton_no, ' [ ' + tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code  + ' ]' + '    ' + tblDefProducts.item_name  AS Product_number, tblDefCombinitions.field_name AS CombName,  tblDefSizes.field_code AS SizeCode, tblDefCombinitions.field_code AS CombCode, tblStrItems.str_quantity,  tblStrItems.dispatch_quantity, ";
			}
			else if (optProductName.Checked)
			{
				text += " tblStrs.receive_status, tblStrs.delivery_media, tblStrs.Dispatch_Delivery_Media, case when (case when (tblStrs.Ref_No = '' or tblStrs.Ref_No = '0' or tblStrs.Ref_No is null) then Convert(nvarchar(50),tblstrs.Str_Request_ID) else tblStrs.Ref_No end) = '0' then  '' else case when (tblStrs.Ref_No = '' or tblStrs.Ref_No = '0' or tblStrs.Ref_No is null) then Convert(nvarchar(50),tblstrs.Str_Request_ID) else tblStrs.Ref_No end end AS [Ref No], tblStrs.comments, tblStrItems.carton_no, tblDefProducts.item_name +  '    ' + tblDefSizes.field_code + '      ' + tblDefCombinitions.field_name  AS Product_number, tblDefCombinitions.field_name AS CombName, tblDefProducts.Product_number as Code, tblDefSizes.field_code AS SizeCode, tblDefCombinitions.field_code AS CombCode, tblStrItems.str_quantity,  tblStrItems.dispatch_quantity, ";
			}
			else if (optProductCode.Checked)
			{
				text += " tblStrs.receive_status, tblStrs.delivery_media, tblStrs.Dispatch_Delivery_Media, case when (case when (tblStrs.Ref_No = '' or tblStrs.Ref_No = '0' or tblStrs.Ref_No is null) then Convert(nvarchar(50),tblstrs.Str_Request_ID) else tblStrs.Ref_No end) = '0' then  '' else case when (tblStrs.Ref_No = '' or tblStrs.Ref_No = '0' or tblStrs.Ref_No is null) then Convert(nvarchar(50),tblstrs.Str_Request_ID) else tblStrs.Ref_No end end AS [Ref No], tblStrs.comments, tblStrItems.carton_no, ' [ ' + tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code  + ' ]'  AS Product_number, tblDefCombinitions.field_name AS CombName,  tblDefSizes.field_code AS SizeCode, tblDefCombinitions.field_code AS CombCode, tblStrItems.str_quantity,  tblStrItems.dispatch_quantity, ";
			}
			text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text + " tblStrItems.receive_quantity, ", Interaction.IIf(optCostShow.Checked, "ISNULL(tblStrItems.cost_price, 0) AS product_price", "tblStrItems.product_price")), ", tblDefSizes.sort_order, tblDefCombinitions.sort_order AS Expr1, tblDefProducts.sort_order AS Expr2, tblDefSizes.field_name AS Expr3,tblProductItem.CustomerSKUCode As SKUCode,isnull(tblDefSuppliers.field_name,'None') AS Supplier, tblDefProducts.Pur_Con_factor, cboProductGender.field_name AS Manufacture  "), " FROM tblDefShops RIGHT OUTER JOIN tblDefCombinitions INNER JOIN tblProductItem INNER JOIN tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN tblStrItems ON tblProductItem.Product_Item_ID = tblStrItems.Product_Item_ID INNER JOIN tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id ON tblDefCombinitions.combinition_id = tblProductItem.Combinition_id "), " RIGHT OUTER JOIN TblSecurityUser AS TblSecurityUser3 RIGHT OUTER JOIN tblStrs ON TblSecurityUser3.User_id = tblStrs.issue_user_id ON tblStrItems.str_id = tblStrs.str_id ON tblDefShops.shop_id = tblStrs.dispatch_shop_id LEFT OUTER JOIN tblDefShops AS tblDefShops1 ON tblStrs.receive_shop_id = tblDefShops1.shop_id LEFT OUTER JOIN TblSecurityUser AS TblSecurityUser2 ON tblStrs.receive_user_id = TblSecurityUser2.User_id LEFT OUTER JOIN TblSecurityUser AS TblSecurityUser1 ON tblStrs.dispatch_user_id = TblSecurityUser1.User_id "), " LEFT OUTER JOIN tblDefSuppliers ON tblDefProducts.supplier_id = tblDefSuppliers.supplier_id "), " LEFT OUTER JOIN cboProductGender ON tblDefProducts.Gender = cboProductGender.Product_Gender_ID And tblStrs.str_id = tblStrItems.str_id  "), " Where (tblStrs.str_id = "), grdAllRecords.GetValue(0).ToString()), ") "), " ORDER BY Supplier,tblDefProducts.sort_order, Product_number, tblDefCombinitions.sort_order, tblDefSizes.sort_order, tblDefSizes.field_name "));
			ObjReportDataTable = new STRProcessDAL_1().GetAll(text);
			text2 = "if exists (select * from dbo.sysobjects where id = object_id(N'[dbo].[vwStrPharmaManufacturer]') and OBJECTPROPERTY(id, N'IsView') = 1)  drop view [dbo].[vwStrPharmaManufacturer]";
			DALReports dALReports = new DALReports();
			dALReports.ExecuteQuery(text2);
			string strSql = "CREATE VIEW vwStrPharmaManufacturer AS " + text;
			dALReports.ExecuteQuery(strSql);
			strbtnControl = "btnStrPharmaManufacturer";
			FunAddReportPramaters();
			rptViewer rptViewer2 = new rptViewer();
			rptViewer2.Text = Text;
			rptViewer2.Show();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void ReportStrPharmaManufacturerBatchWise(object sender, EventArgs e)
	{
		try
		{
			string text = "";
			string text2 = "";
			if (TabSTRProcess.SelectedIndex != 1)
			{
				return;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetValue(14).ToString().ToUpper(), "DISPATCHED", TextCompare: false) != 0)
			{
				STRProcessDAL_1 sTRProcessDAL_ = new STRProcessDAL_1();
				sTRProcessDAL_.InsertProductsBatch(Conversions.ToInteger(grdAllRecords.GetValue(0).ToString()), (DataTable)grdDispatchReceipt.DataSource);
			}
			strbtnControl = "";
			rptSizeCount = 8;
			text = " SELECT DISTINCT TOP 100 PERCENT tblStrs.str_master_id, tblStrs.str_number, tblStrs.str_status, TblSecurityUser3.User_name AS IssuedBy, TblSecurityUser1.User_name AS DispatchedBy, TblSecurityUser2.User_name AS ReceivedBy, tblStrs.issue_date, tblStrs.str_mode,  tblStrs.dispatch_date, tblDefShops.shop_name AS DispatchShop, tblStrs.dispatch_status, tblStrs.receive_date,  tblDefShops1.shop_name AS ReceiveShop ,";
			if (Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("product_code_only").ToString()))
			{
				if (optBoth.Checked)
				{
					text += " tblStrs.receive_status, tblStrs.delivery_media, tblStrs.Dispatch_Delivery_Media, case when (case when (tblStrs.Ref_No = '' or tblStrs.Ref_No = '0' or tblStrs.Ref_No is null) then Convert(nvarchar(50),tblstrs.Str_Request_ID) else tblStrs.Ref_No end) = '0' then  '' else case when (tblStrs.Ref_No = '' or tblStrs.Ref_No = '0' or tblStrs.Ref_No is null) then Convert(nvarchar(50),tblstrs.Str_Request_ID) else tblStrs.Ref_No end end AS [Ref No],  tblStrs.comments, tblStrItems.carton_no, ' [ ' + tblDefProducts.Product_number  + ' ]' +  '     ' + tblDefProducts.item_name  AS Product_number, tblDefCombinitions.field_name AS CombName, tblDefSizes.field_code AS SizeCode, tblDefCombinitions.field_code AS CombCode, tblStrItems.str_quantity,  tblStrItems.dispatch_quantity, ";
				}
				else if (optProductName.Checked)
				{
					text += " tblStrs.receive_status, tblStrs.delivery_media, tblStrs.Dispatch_Delivery_Media, case when (case when (tblStrs.Ref_No = '' or tblStrs.Ref_No = '0' or tblStrs.Ref_No is null) then Convert(nvarchar(50),tblstrs.Str_Request_ID) else tblStrs.Ref_No end) = '0' then  '' else case when (tblStrs.Ref_No = '' or tblStrs.Ref_No = '0' or tblStrs.Ref_No is null) then Convert(nvarchar(50),tblstrs.Str_Request_ID) else tblStrs.Ref_No end end AS [Ref No],  tblStrs.comments, tblStrItems.carton_no,  tblDefProducts.item_name  AS Product_number, tblDefCombinitions.field_name AS CombName, tblDefProducts.Product_number as Code, tblDefSizes.field_code AS SizeCode, tblDefCombinitions.field_code AS CombCode, tblStrItems.str_quantity,  tblStrItems.dispatch_quantity, ";
				}
				else if (optProductCode.Checked)
				{
					text += " tblStrs.receive_status, tblStrs.delivery_media, tblStrs.Dispatch_Delivery_Media, case when (case when (tblStrs.Ref_No = '' or tblStrs.Ref_No = '0' or tblStrs.Ref_No is null) then Convert(nvarchar(50),tblstrs.Str_Request_ID) else tblStrs.Ref_No end) = '0' then  '' else case when (tblStrs.Ref_No = '' or tblStrs.Ref_No = '0' or tblStrs.Ref_No is null) then Convert(nvarchar(50),tblstrs.Str_Request_ID) else tblStrs.Ref_No end end AS [Ref No],  tblStrs.comments, tblStrItems.carton_no, ' [ ' + tblDefProducts.Product_number + ' ]'  AS Product_number, tblDefCombinitions.field_name AS CombName,  tblDefSizes.field_code AS SizeCode, tblDefCombinitions.field_code AS CombCode, tblStrItems.str_quantity,  tblStrItems.dispatch_quantity, ";
				}
			}
			else if (optBoth.Checked)
			{
				text += " tblStrs.receive_status, tblStrs.delivery_media, tblStrs.Dispatch_Delivery_Media, case when (case when (tblStrs.Ref_No = '' or tblStrs.Ref_No = '0' or tblStrs.Ref_No is null) then Convert(nvarchar(50),tblstrs.Str_Request_ID) else tblStrs.Ref_No end) = '0' then  '' else case when (tblStrs.Ref_No = '' or tblStrs.Ref_No = '0' or tblStrs.Ref_No is null) then Convert(nvarchar(50),tblstrs.Str_Request_ID) else tblStrs.Ref_No end end AS [Ref No],  tblStrs.comments, tblStrItems.carton_no, ' [ ' + tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code  + ' ]' + '    ' + tblDefProducts.item_name  AS Product_number, tblDefCombinitions.field_name AS CombName,  tblDefSizes.field_code AS SizeCode, tblDefCombinitions.field_code AS CombCode, tblStrItems.str_quantity,  tblStrItems.dispatch_quantity, ";
			}
			else if (optProductName.Checked)
			{
				text += " tblStrs.receive_status, tblStrs.delivery_media, tblStrs.Dispatch_Delivery_Media, case when (case when (tblStrs.Ref_No = '' or tblStrs.Ref_No = '0' or tblStrs.Ref_No is null) then Convert(nvarchar(50),tblstrs.Str_Request_ID) else tblStrs.Ref_No end) = '0' then  '' else case when (tblStrs.Ref_No = '' or tblStrs.Ref_No = '0' or tblStrs.Ref_No is null) then Convert(nvarchar(50),tblstrs.Str_Request_ID) else tblStrs.Ref_No end end AS [Ref No], tblStrs.comments, tblStrItems.carton_no, tblDefProducts.item_name +  '    ' + tblDefSizes.field_code + '      ' + tblDefCombinitions.field_name  AS Product_number, tblDefCombinitions.field_name AS CombName, tblDefProducts.Product_number as Code, tblDefSizes.field_code AS SizeCode, tblDefCombinitions.field_code AS CombCode, tblStrItems.str_quantity,  tblStrItems.dispatch_quantity, ";
			}
			else if (optProductCode.Checked)
			{
				text += " tblStrs.receive_status, tblStrs.delivery_media, tblStrs.Dispatch_Delivery_Media, case when (case when (tblStrs.Ref_No = '' or tblStrs.Ref_No = '0' or tblStrs.Ref_No is null) then Convert(nvarchar(50),tblstrs.Str_Request_ID) else tblStrs.Ref_No end) = '0' then  '' else case when (tblStrs.Ref_No = '' or tblStrs.Ref_No = '0' or tblStrs.Ref_No is null) then Convert(nvarchar(50),tblstrs.Str_Request_ID) else tblStrs.Ref_No end end AS [Ref No], tblStrs.comments, tblStrItems.carton_no, ' [ ' + tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code  + ' ]'  AS Product_number, tblDefCombinitions.field_name AS CombName,  tblDefSizes.field_code AS SizeCode, tblDefCombinitions.field_code AS CombCode, tblStrItems.str_quantity,  tblStrItems.dispatch_quantity, ";
			}
			text = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetValue(14).ToString().ToUpper(), "DISPATCHED", TextCompare: false) != 0) ? Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text + " tblStrItems.receive_quantity, ", Interaction.IIf(optCostShow.Checked, "ISNULL(tblStrItems.cost_price, 0) AS product_price", "tblStrItems.product_price")), ", tblDefSizes.sort_order, tblDefCombinitions.sort_order AS Expr1, tblDefProducts.sort_order AS Expr2, tblDefSizes.field_name AS Expr3,tblProductItem.CustomerSKUCode As SKUCode,isnull(tblDefSuppliers.field_name,'None') AS Supplier, tblDefProducts.Pur_Con_factor, cboProductGender.field_name AS Manufacture  "), " , batch.batchno, batch.expirydate, abs(batch.quantity) as BatchQty "), " FROM tblDefShops RIGHT OUTER JOIN tblDefCombinitions INNER JOIN tblProductItem INNER JOIN tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN tblStrItems ON tblProductItem.Product_Item_ID = tblStrItems.Product_Item_ID INNER JOIN tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id ON tblDefCombinitions.combinition_id = tblProductItem.Combinition_id "), " RIGHT OUTER JOIN TblSecurityUser AS TblSecurityUser3 RIGHT OUTER JOIN tblStrs ON TblSecurityUser3.User_id = tblStrs.issue_user_id ON tblStrItems.str_id = tblStrs.str_id ON tblDefShops.shop_id = tblStrs.dispatch_shop_id LEFT OUTER JOIN tblDefShops AS tblDefShops1 ON tblStrs.receive_shop_id = tblDefShops1.shop_id LEFT OUTER JOIN TblSecurityUser AS TblSecurityUser2 ON tblStrs.receive_user_id = TblSecurityUser2.User_id LEFT OUTER JOIN TblSecurityUser AS TblSecurityUser1 ON tblStrs.dispatch_user_id = TblSecurityUser1.User_id "), " LEFT OUTER JOIN tblDefSuppliers ON tblDefProducts.supplier_id = tblDefSuppliers.supplier_id "), " LEFT OUTER JOIN cboProductGender ON tblDefProducts.Gender = cboProductGender.Product_Gender_ID And tblStrs.str_id = tblStrItems.str_id  "), " left outer join (select batchno, expirydate, quantity, product_item_id, STR_ID from tblTmpSTRBatch where str_id = "), grdAllRecords.GetValue(0).ToString()), ") Batch "), " on tblstrs.str_id = batch.str_id and tblstritems.product_item_id = batch.product_item_id "), " Where (tblStrs.str_id = "), grdAllRecords.GetValue(0).ToString()), ") "), " ORDER BY Supplier,tblDefProducts.sort_order, Product_number, tblDefCombinitions.sort_order, tblDefSizes.sort_order, tblDefSizes.field_name ")) : Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text + " tblStrItems.receive_quantity, ", Interaction.IIf(optCostShow.Checked, "ISNULL(tblStrItems.cost_price, 0) AS product_price", "tblStrItems.product_price")), ", tblDefSizes.sort_order, tblDefCombinitions.sort_order AS Expr1, tblDefProducts.sort_order AS Expr2, tblDefSizes.field_name AS Expr3,tblProductItem.CustomerSKUCode As SKUCode,isnull(tblDefSuppliers.field_name,'None') AS Supplier, tblDefProducts.Pur_Con_factor, cboProductGender.field_name AS Manufacture  "), " , batch.batchno, batch.expirydate, abs(batch.quantity) as BatchQty "), " FROM tblDefShops RIGHT OUTER JOIN tblDefCombinitions INNER JOIN tblProductItem INNER JOIN tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN tblStrItems ON tblProductItem.Product_Item_ID = tblStrItems.Product_Item_ID INNER JOIN tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id ON tblDefCombinitions.combinition_id = tblProductItem.Combinition_id "), " RIGHT OUTER JOIN TblSecurityUser AS TblSecurityUser3 RIGHT OUTER JOIN tblStrs ON TblSecurityUser3.User_id = tblStrs.issue_user_id ON tblStrItems.str_id = tblStrs.str_id ON tblDefShops.shop_id = tblStrs.dispatch_shop_id LEFT OUTER JOIN tblDefShops AS tblDefShops1 ON tblStrs.receive_shop_id = tblDefShops1.shop_id LEFT OUTER JOIN TblSecurityUser AS TblSecurityUser2 ON tblStrs.receive_user_id = TblSecurityUser2.User_id LEFT OUTER JOIN TblSecurityUser AS TblSecurityUser1 ON tblStrs.dispatch_user_id = TblSecurityUser1.User_id "), " LEFT OUTER JOIN tblDefSuppliers ON tblDefProducts.supplier_id = tblDefSuppliers.supplier_id "), " LEFT OUTER JOIN cboProductGender ON tblDefProducts.Gender = cboProductGender.Product_Gender_ID And tblStrs.str_id = tblStrItems.str_id  "), " left outer join (select batchno, expirydate, quantity, product_item_id, STR_ID from tblstrbatch where str_id = "), grdAllRecords.GetValue(0).ToString()), ") Batch "), " on tblstrs.str_id = batch.str_id and tblstritems.product_item_id = batch.product_item_id "), " Where (tblStrs.str_id = "), grdAllRecords.GetValue(0).ToString()), ") "), " ORDER BY Supplier,tblDefProducts.sort_order, Product_number, tblDefCombinitions.sort_order, tblDefSizes.sort_order, tblDefSizes.field_name ")));
			ObjReportDataTable = new STRProcessDAL_1().GetAll(text);
			text2 = "if exists (select * from dbo.sysobjects where id = object_id(N'[dbo].[vwStrPharmaManufacturerBatchWise]') and OBJECTPROPERTY(id, N'IsView') = 1)  drop view [dbo].[vwStrPharmaManufacturerBatchWise]";
			DALReports dALReports = new DALReports();
			dALReports.ExecuteQuery(text2);
			string strSql = "CREATE VIEW vwStrPharmaManufacturerBatchWise AS " + text;
			dALReports.ExecuteQuery(strSql);
			strbtnControl = "btnStrPharmaManufacturerBatchWise";
			FunAddReportPramaters();
			rptViewer rptViewer2 = new rptViewer();
			rptViewer2.Text = Text;
			rptViewer2.Show();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void ReportSTRPharmaDistBatchWise(object sender, EventArgs e)
	{
		try
		{
			strbtnControl = "";
			rptSizeCount = 8;
			string text = "";
			string text2 = "";
			if (TabSTRProcess.SelectedIndex != 1)
			{
				return;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetValue(14).ToString().ToUpper(), "DISPATCHED", TextCompare: false) != 0)
			{
				STRProcessDAL_1 sTRProcessDAL_ = new STRProcessDAL_1();
				sTRProcessDAL_.InsertProductsBatch(Conversions.ToInteger(grdAllRecords.GetValue(0).ToString()), (DataTable)grdDispatchReceipt.DataSource);
			}
			text = " SELECT DISTINCT TOP 100 PERCENT tblStrs.str_master_id, tblStrs.str_number, tblStrs.str_status, TblSecurityUser3.User_name AS IssuedBy, TblSecurityUser1.User_name AS DispatchedBy, TblSecurityUser2.User_name AS ReceivedBy, tblStrs.issue_date, tblStrs.str_mode,  tblStrs.dispatch_date, tblDefShops.shop_name AS DispatchShop, tblStrs.dispatch_status, tblStrs.receive_date,  tblDefShops1.shop_name AS ReceiveShop,substring(tblDefShops1.address,1, case when (tblDefShops1.address like '%Home%') then charindex('Home',tblDefShops1.address)-1 else len(tblDefShops1.address) end) As Receive_Shop_Address, ";
			if (Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("product_code_only").ToString()))
			{
				if (optBoth.Checked)
				{
					text += " tblStrs.receive_status, tblStrs.delivery_media, tblStrs.Dispatch_Delivery_Media, case when (case when (tblStrs.Ref_No = '' or tblStrs.Ref_No = '0' or tblStrs.Ref_No is null) then Convert(nvarchar(50),tblstrs.Str_Request_ID) else tblStrs.Ref_No end) = '0' then  '' else case when (tblStrs.Ref_No = '' or tblStrs.Ref_No = '0' or tblStrs.Ref_No is null) then Convert(nvarchar(50),tblstrs.Str_Request_ID) else tblStrs.Ref_No end end AS [Ref No], tblStrs.comments, tblStrItems.carton_no, ' [ ' + tblDefProducts.Product_number  + ' ]' +  '     ' + tblDefProducts.item_name  AS Product_number, tblDefCombinitions.field_name AS CombName, tblDefSizes.field_code AS SizeCode, tblDefCombinitions.field_code AS CombCode, tblStrItems.str_quantity,  tblStrItems.dispatch_quantity, ";
				}
				else if (optProductName.Checked)
				{
					text += " tblStrs.receive_status, tblStrs.delivery_media, tblStrs.Dispatch_Delivery_Media, case when (case when (tblStrs.Ref_No = '' or tblStrs.Ref_No = '0' or tblStrs.Ref_No is null) then Convert(nvarchar(50),tblstrs.Str_Request_ID) else tblStrs.Ref_No end) = '0' then  '' else case when (tblStrs.Ref_No = '' or tblStrs.Ref_No = '0' or tblStrs.Ref_No is null) then Convert(nvarchar(50),tblstrs.Str_Request_ID) else tblStrs.Ref_No end end AS [Ref No],  tblStrs.comments, tblStrItems.carton_no,  tblDefProducts.item_name  AS Product_number, tblDefCombinitions.field_name AS CombName, tblDefProducts.Product_number as Code, tblDefSizes.field_code AS SizeCode, tblDefCombinitions.field_code AS CombCode, tblStrItems.str_quantity,  tblStrItems.dispatch_quantity, ";
				}
				else if (optProductCode.Checked)
				{
					text += " tblStrs.receive_status, tblStrs.delivery_media, tblStrs.Dispatch_Delivery_Media, case when (case when (tblStrs.Ref_No = '' or tblStrs.Ref_No = '0' or tblStrs.Ref_No is null) then Convert(nvarchar(50),tblstrs.Str_Request_ID) else tblStrs.Ref_No end) = '0' then  '' else case when (tblStrs.Ref_No = '' or tblStrs.Ref_No = '0' or tblStrs.Ref_No is null) then Convert(nvarchar(50),tblstrs.Str_Request_ID) else tblStrs.Ref_No end end AS [Ref No],  tblStrs.comments, tblStrItems.carton_no, ' [ ' + tblDefProducts.Product_number + ' ]'  AS Product_number, tblDefCombinitions.field_name AS CombName,  tblDefSizes.field_code AS SizeCode, tblDefCombinitions.field_code AS CombCode, tblStrItems.str_quantity,  tblStrItems.dispatch_quantity, ";
				}
			}
			else if (optBoth.Checked)
			{
				text += " tblStrs.receive_status, tblStrs.delivery_media, tblStrs.Dispatch_Delivery_Media,case when (case when (tblStrs.Ref_No = '' or tblStrs.Ref_No = '0' or tblStrs.Ref_No is null) then Convert(nvarchar(50),tblstrs.Str_Request_ID) else tblStrs.Ref_No end) = '0' then  '' else case when (tblStrs.Ref_No = '' or tblStrs.Ref_No = '0' or tblStrs.Ref_No is null) then Convert(nvarchar(50),tblstrs.Str_Request_ID) else tblStrs.Ref_No end end AS [Ref No], tblStrs.comments, tblStrItems.carton_no, ' [ ' + tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code  + ' ]' + '    ' + tblDefProducts.item_name  AS Product_number, tblDefCombinitions.field_name AS CombName,  tblDefSizes.field_code AS SizeCode, tblDefCombinitions.field_code AS CombCode, tblStrItems.str_quantity,  tblStrItems.dispatch_quantity, ";
			}
			else if (optProductName.Checked)
			{
				text += " tblStrs.receive_status, tblStrs.delivery_media, tblStrs.Dispatch_Delivery_Media, case when (case when (tblStrs.Ref_No = '' or tblStrs.Ref_No = '0' or tblStrs.Ref_No is null) then Convert(nvarchar(50),tblstrs.Str_Request_ID) else tblStrs.Ref_No end) = '0' then  '' else case when (tblStrs.Ref_No = '' or tblStrs.Ref_No = '0' or tblStrs.Ref_No is null) then Convert(nvarchar(50),tblstrs.Str_Request_ID) else tblStrs.Ref_No end end AS [Ref No], tblStrs.comments, tblStrItems.carton_no, tblDefProducts.item_name +  '    ' + tblDefSizes.field_code + '      ' + tblDefCombinitions.field_name  AS Product_number, tblDefCombinitions.field_name AS CombName, tblDefProducts.Product_number as Code, tblDefSizes.field_code AS SizeCode, tblDefCombinitions.field_code AS CombCode, tblStrItems.str_quantity,  tblStrItems.dispatch_quantity, ";
			}
			else if (optProductCode.Checked)
			{
				text += " tblStrs.receive_status, tblStrs.delivery_media, tblStrs.Dispatch_Delivery_Media, case when (case when (tblStrs.Ref_No = '' or tblStrs.Ref_No = '0' or tblStrs.Ref_No is null) then Convert(nvarchar(50),tblstrs.Str_Request_ID) else tblStrs.Ref_No end) = '0' then  '' else case when (tblStrs.Ref_No = '' or tblStrs.Ref_No = '0' or tblStrs.Ref_No is null) then Convert(nvarchar(50),tblstrs.Str_Request_ID) else tblStrs.Ref_No end end AS [Ref No], tblStrs.comments, tblStrItems.carton_no, ' [ ' + tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code  + ' ]'  AS Product_number, tblDefCombinitions.field_name AS CombName,  tblDefSizes.field_code AS SizeCode, tblDefCombinitions.field_code AS CombCode, tblStrItems.str_quantity,  tblStrItems.dispatch_quantity, ";
			}
			text = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetValue(14).ToString().ToUpper(), "DISPATCHED", TextCompare: false) != 0) ? Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text + " tblStrItems.receive_quantity, ", Interaction.IIf(optCostShow.Checked, "ISNULL(tblStrItems.cost_price, 0) AS product_price", "tblStrItems.product_price")), ", tblDefSizes.sort_order, tblDefCombinitions.sort_order AS Expr1, tblDefProducts.sort_order AS Expr2, tblDefSizes.field_name AS Expr3,tblProductItem.CustomerSKUCode As SKUCode,isnull(tblDefSuppliers.field_name,'None') AS Supplier, tblDefProducts.Pur_Con_factor "), " ,Batch.BatchNo, Batch.ExpiryDate, ABS(Batch.Quantity) AS BatchQty "), " FROM tblDefShops RIGHT OUTER JOIN tblDefCombinitions INNER JOIN tblProductItem INNER JOIN tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN tblStrItems ON tblProductItem.Product_Item_ID = tblStrItems.Product_Item_ID INNER JOIN tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id ON tblDefCombinitions.combinition_id = tblProductItem.Combinition_id RIGHT OUTER JOIN TblSecurityUser AS TblSecurityUser3 RIGHT OUTER JOIN tblStrs ON TblSecurityUser3.User_id = tblStrs.issue_user_id ON tblStrItems.str_id = tblStrs.str_id ON tblDefShops.shop_id = tblStrs.dispatch_shop_id LEFT OUTER JOIN tblDefShops AS tblDefShops1 ON tblStrs.receive_shop_id = tblDefShops1.shop_id LEFT OUTER JOIN TblSecurityUser AS TblSecurityUser2 ON tblStrs.receive_user_id = TblSecurityUser2.User_id LEFT OUTER JOIN TblSecurityUser AS TblSecurityUser1 ON tblStrs.dispatch_user_id = TblSecurityUser1.User_id "), " LEFT OUTER JOIN tblDefSuppliers ON tblDefProducts.supplier_id = tblDefSuppliers.supplier_id "), " LEFT OUTER JOIN (SELECT     BatchNo, ExpiryDate, Quantity, Product_Item_ID, STR_Id FROM tblTmpSTRBatch "), " WHERE (STR_Id = "), grdAllRecords.GetValue(0).ToString()), ")) AS Batch ON tblStrs.str_id = Batch.STR_Id AND tblStrItems.Product_Item_ID = Batch.Product_Item_ID "), " Where (tblStrs.str_id = "), grdAllRecords.GetValue(0).ToString()), ") "), " ORDER BY Supplier,tblDefProducts.sort_order, Product_number, tblDefCombinitions.sort_order, tblDefSizes.sort_order, tblDefSizes.field_name ")) : Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text + " tblStrItems.receive_quantity, ", Interaction.IIf(optCostShow.Checked, "ISNULL(tblStrItems.cost_price, 0) AS product_price", "tblStrItems.product_price")), ", tblDefSizes.sort_order, tblDefCombinitions.sort_order AS Expr1, tblDefProducts.sort_order AS Expr2, tblDefSizes.field_name AS Expr3,tblProductItem.CustomerSKUCode As SKUCode,isnull(tblDefSuppliers.field_name,'None') AS Supplier, tblDefProducts.Pur_Con_factor "), " ,Batch.BatchNo, Batch.ExpiryDate, ABS(Batch.Quantity) AS BatchQty "), " FROM tblDefShops RIGHT OUTER JOIN tblDefCombinitions INNER JOIN tblProductItem INNER JOIN tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN tblStrItems ON tblProductItem.Product_Item_ID = tblStrItems.Product_Item_ID INNER JOIN tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id ON tblDefCombinitions.combinition_id = tblProductItem.Combinition_id RIGHT OUTER JOIN TblSecurityUser AS TblSecurityUser3 RIGHT OUTER JOIN tblStrs ON TblSecurityUser3.User_id = tblStrs.issue_user_id ON tblStrItems.str_id = tblStrs.str_id ON tblDefShops.shop_id = tblStrs.dispatch_shop_id LEFT OUTER JOIN tblDefShops AS tblDefShops1 ON tblStrs.receive_shop_id = tblDefShops1.shop_id LEFT OUTER JOIN TblSecurityUser AS TblSecurityUser2 ON tblStrs.receive_user_id = TblSecurityUser2.User_id LEFT OUTER JOIN TblSecurityUser AS TblSecurityUser1 ON tblStrs.dispatch_user_id = TblSecurityUser1.User_id "), " LEFT OUTER JOIN tblDefSuppliers ON tblDefProducts.supplier_id = tblDefSuppliers.supplier_id "), " LEFT OUTER JOIN (SELECT     BatchNo, ExpiryDate, Quantity, Product_Item_ID, STR_Id FROM tblstrbatch "), " WHERE (STR_Id = "), grdAllRecords.GetValue(0).ToString()), ")) AS Batch ON tblStrs.str_id = Batch.STR_Id AND tblStrItems.Product_Item_ID = Batch.Product_Item_ID "), " Where (tblStrs.str_id = "), grdAllRecords.GetValue(0).ToString()), ") "), " ORDER BY Supplier,tblDefProducts.sort_order, Product_number, tblDefCombinitions.sort_order, tblDefSizes.sort_order, tblDefSizes.field_name ")));
			ObjReportDataTable = new STRProcessDAL_1().GetAll(text);
			text2 = "if exists (select * from dbo.sysobjects where id = object_id(N'[dbo].[vwStrPharmaDistBatch]') and OBJECTPROPERTY(id, N'IsView') = 1)  drop view [dbo].[vwStrPharmaDistBatch]";
			DALReports dALReports = new DALReports();
			dALReports.ExecuteQuery(text2);
			string strSql = "CREATE VIEW vwStrPharmaDistBatch AS " + text;
			dALReports.ExecuteQuery(strSql);
			strbtnControl = "btnSTRPharmaDistBatch";
			FunAddReportPramaters();
			rptViewer rptViewer2 = new rptViewer();
			rptViewer2.Text = Text;
			rptViewer2.Show();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnSTRPrintSKU_Click(object sender, EventArgs e)
	{
		strbtnControl = "";
		rptSizeCount = 8;
		ToolStripMenuItem toolStripMenuItem = (ToolStripMenuItem)sender;
		string text = "";
		string text2 = "";
		string text3 = "";
		string text4 = "";
		text = " SELECT DISTINCT TOP 100 PERCENT tblStrs.str_master_id, tblStrs.str_number, tblStrs.str_status, TblSecurityUser3.User_name AS IssuedBy, TblSecurityUser1.User_name AS DispatchedBy, TblSecurityUser2.User_name AS ReceivedBy, tblStrs.issue_date, tblStrs.str_mode,  tblStrs.dispatch_date, tblDefShops.shop_name AS DispatchShop, tblStrs.dispatch_status, tblStrs.receive_date,  tblDefShops1.shop_name AS ReceiveShop, ";
		if (Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("product_code_only").ToString()))
		{
			if (optBoth.Checked)
			{
				text += " tblStrs.receive_status, tblStrs.delivery_media, tblStrs.Dispatch_Delivery_Media, case when (case when (tblStrs.Ref_No = '' or tblStrs.Ref_No = '0' or tblStrs.Ref_No is null) then Convert(nvarchar(50),tblstrs.Str_Request_ID) else tblStrs.Ref_No end) = '0' then  '' else case when (tblStrs.Ref_No = '' or tblStrs.Ref_No = '0' or tblStrs.Ref_No is null) then Convert(nvarchar(50),tblstrs.Str_Request_ID) else tblStrs.Ref_No end end AS [Ref No], tblStrs.comments, tblStrItems.carton_no, ' [ ' + tblDefProducts.Product_number  + ' ]' +  '     ' + tblDefProducts.item_name  AS Product_number, tblDefCombinitions.field_name AS CombName, tblDefSizes.field_code AS SizeCode, tblDefCombinitions.field_code AS CombCode, tblStrItems.str_quantity,  tblStrItems.dispatch_quantity,";
			}
			else if (optProductName.Checked)
			{
				text += " tblStrs.receive_status, tblStrs.delivery_media, tblStrs.Dispatch_Delivery_Media, case when (case when (tblStrs.Ref_No = '' or tblStrs.Ref_No = '0' or tblStrs.Ref_No is null) then Convert(nvarchar(50),tblstrs.Str_Request_ID) else tblStrs.Ref_No end) = '0' then  '' else case when (tblStrs.Ref_No = '' or tblStrs.Ref_No = '0' or tblStrs.Ref_No is null) then Convert(nvarchar(50),tblstrs.Str_Request_ID) else tblStrs.Ref_No end end AS [Ref No], tblStrs.comments, tblStrItems.carton_no,  tblDefProducts.item_name  AS Product_number, tblDefCombinitions.field_name AS CombName, tblDefProducts.Product_number as Code, tblDefSizes.field_code AS SizeCode, tblDefCombinitions.field_code AS CombCode, tblStrItems.str_quantity,  tblStrItems.dispatch_quantity, ";
			}
			else if (optProductCode.Checked)
			{
				text += " tblStrs.receive_status, tblStrs.delivery_media, tblStrs.Dispatch_Delivery_Media, case when (case when (tblStrs.Ref_No = '' or tblStrs.Ref_No = '0' or tblStrs.Ref_No is null) then Convert(nvarchar(50),tblstrs.Str_Request_ID) else tblStrs.Ref_No end) = '0' then  '' else case when (tblStrs.Ref_No = '' or tblStrs.Ref_No = '0' or tblStrs.Ref_No is null) then Convert(nvarchar(50),tblstrs.Str_Request_ID) else tblStrs.Ref_No end end AS [Ref No], tblStrs.comments, tblStrItems.carton_no, ' [ ' + tblDefProducts.Product_number + ' ]'  AS Product_number, tblDefCombinitions.field_name AS CombName,  tblDefSizes.field_code AS SizeCode, tblDefCombinitions.field_code AS CombCode, tblStrItems.str_quantity,  tblStrItems.dispatch_quantity, ";
			}
		}
		else if (optBoth.Checked)
		{
			text += " tblStrs.receive_status, tblStrs.delivery_media, tblStrs.Dispatch_Delivery_Media, case when (case when (tblStrs.Ref_No = '' or tblStrs.Ref_No = '0' or tblStrs.Ref_No is null) then Convert(nvarchar(50),tblstrs.Str_Request_ID) else tblStrs.Ref_No end) = '0' then  '' else case when (tblStrs.Ref_No = '' or tblStrs.Ref_No = '0' or tblStrs.Ref_No is null) then Convert(nvarchar(50),tblstrs.Str_Request_ID) else tblStrs.Ref_No end end AS [Ref No], tblStrs.comments, tblStrItems.carton_no, ' [ ' + tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code  + ' ]' + '    ' + tblDefProducts.item_name  AS Product_number, tblDefCombinitions.field_name AS CombName,  tblDefSizes.field_code AS SizeCode, tblDefCombinitions.field_code AS CombCode, tblStrItems.str_quantity,  tblStrItems.dispatch_quantity, ";
		}
		else if (optProductName.Checked)
		{
			text += " tblStrs.receive_status, tblStrs.delivery_media, tblStrs.Dispatch_Delivery_Media, case when (case when (tblStrs.Ref_No = '' or tblStrs.Ref_No = '0' or tblStrs.Ref_No is null) then Convert(nvarchar(50),tblstrs.Str_Request_ID) else tblStrs.Ref_No end) = '0' then  '' else case when (tblStrs.Ref_No = '' or tblStrs.Ref_No = '0' or tblStrs.Ref_No is null) then Convert(nvarchar(50),tblstrs.Str_Request_ID) else tblStrs.Ref_No end end AS [Ref No], tblStrs.comments, tblStrItems.carton_no, tblDefProducts.item_name +  '    ' + tblDefSizes.field_code + '      ' + tblDefCombinitions.field_name  AS Product_number, tblDefCombinitions.field_name AS CombName, tblDefProducts.Product_number as Code, tblDefSizes.field_code AS SizeCode, tblDefCombinitions.field_code AS CombCode, tblStrItems.str_quantity,  tblStrItems.dispatch_quantity, ";
		}
		else if (optProductCode.Checked)
		{
			text += " tblStrs.receive_status, tblStrs.delivery_media, tblStrs.Dispatch_Delivery_Media, case when (case when (tblStrs.Ref_No = '' or tblStrs.Ref_No = '0' or tblStrs.Ref_No is null) then Convert(nvarchar(50),tblstrs.Str_Request_ID) else tblStrs.Ref_No end) = '0' then  '' else case when (tblStrs.Ref_No = '' or tblStrs.Ref_No = '0' or tblStrs.Ref_No is null) then Convert(nvarchar(50),tblstrs.Str_Request_ID) else tblStrs.Ref_No end end AS [Ref No], tblStrs.comments, tblStrItems.carton_no, ' [ ' + tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code  + ' ]'  AS Product_number, tblDefCombinitions.field_name AS CombName,  tblDefSizes.field_code AS SizeCode, tblDefCombinitions.field_code AS CombCode, tblStrItems.str_quantity,  tblStrItems.dispatch_quantity, ";
		}
		text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text + " tblStrItems.receive_quantity, ", Interaction.IIf(optCostShow.Checked, "ISNULL(tblStrItems.cost_price, 0) AS product_price", "tblStrItems.product_price")), ", tblDefSizes.sort_order, tblDefCombinitions.sort_order AS Expr1, tblDefProducts.sort_order AS Expr2, tblDefSizes.field_name AS Expr3,tblProductItem.CustomerSKUCode As SKUCode "), " FROM tblDefShops RIGHT OUTER JOIN tblDefCombinitions INNER JOIN tblProductItem INNER JOIN tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN tblStrItems ON tblProductItem.Product_Item_ID = tblStrItems.Product_Item_ID INNER JOIN tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id ON tblDefCombinitions.combinition_id = tblProductItem.Combinition_id RIGHT OUTER JOIN TblSecurityUser AS TblSecurityUser3 RIGHT OUTER JOIN tblStrs ON TblSecurityUser3.User_id = tblStrs.issue_user_id ON tblStrItems.str_id = tblStrs.str_id ON tblDefShops.shop_id = tblStrs.dispatch_shop_id LEFT OUTER JOIN tblDefShops AS tblDefShops1 ON tblStrs.receive_shop_id = tblDefShops1.shop_id LEFT OUTER JOIN TblSecurityUser AS TblSecurityUser2 ON tblStrs.receive_user_id = TblSecurityUser2.User_id LEFT OUTER JOIN TblSecurityUser AS TblSecurityUser1 ON tblStrs.dispatch_user_id = TblSecurityUser1.User_id "), " Where (tblStrs.str_id = "), grdAllRecords.GetValue(0).ToString()), ") "), " ORDER BY  tblDefProducts.sort_order, Product_number, tblDefCombinitions.sort_order, tblDefSizes.sort_order, tblDefSizes.field_name "));
		ObjReportDataTable = new STRProcessDAL_1().GetAll(text);
		checked
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(toolStripMenuItem.Name, "btnSTRPrintSKU", TextCompare: false) == 0)
			{
				if (ObjReportDataTable.Rows.Count > 0)
				{
					int num = ObjReportDataTable.Rows.Count - 1;
					int num2 = 0;
					while (true)
					{
						int num3 = num2;
						int num4 = num;
						if (num3 > num4)
						{
							break;
						}
						if (!(Information.IsDBNull(ObjReportDataTable.Rows[num2]["carton_no"].ToString()) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(ObjReportDataTable.Rows[num2]["carton_no"].ToString()), "", TextCompare: false) == 0)) && Strings.InStr(1, text4, Conversions.ToString(ObjReportDataTable.Rows[num2]["carton_no"]), CompareMethod.Text) == 0)
						{
							text4 = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text4, "", TextCompare: false) != 0) ? Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(text4 + ",", Strings.Space(1)), ObjReportDataTable.Rows[num2]["carton_no"])) : Conversions.ToString(ObjReportDataTable.Rows[num2]["carton_no"]));
						}
						num2++;
					}
				}
				if (Strings.Len(text4) > 255)
				{
					text4 = Strings.Left(text4, 252);
					text4 += "...";
				}
				text3 = "if exists (select * from dbo.sysobjects where id = object_id(N'[dbo].[vwStrNew]') and OBJECTPROPERTY(id, N'IsView') = 1)  drop view [dbo].[vwStrNew]";
				DALReports dALReports = new DALReports();
				dALReports.ExecuteQuery(text3);
				string strSql = "CREATE VIEW vwStrNew AS " + text;
				dALReports.ExecuteQuery(strSql);
				text3 = "if exists (select * from dbo.sysobjects where id = object_id(N'[dbo].[tblTempSTRInvoice]') and OBJECTPROPERTY(id, N'IsUserTable') = 1)  drop table [dbo].[tblTempSTRInvoice]";
				dALReports.ExecuteQuery(text3);
				text3 = "  CREATE TABLE [dbo].[tblTempSTRInvoice] (";
				text3 += "  [str_Number] [decimal](18, 0) NULL ,";
				text3 += "  [Article] [varchar] (250) COLLATE SQL_Latin1_General_CP1_CI_AS NULL ,";
				text3 += "  [Color_Name] [varchar] (50) COLLATE SQL_Latin1_General_CP1_CI_AS NULL ,";
				text3 += "  [s1_Name] [varchar] (50) COLLATE SQL_Latin1_General_CP1_CI_AS NULL ,";
				text3 += "  [S1] [numeric](18, 0) NULL ,";
				text3 += "  [S2_Name] [varchar] (50) COLLATE SQL_Latin1_General_CP1_CI_AS NULL ,";
				text3 += "  [S2] [numeric](18, 0) NULL ,";
				text3 += "   [S3_Name] [varchar] (50) COLLATE SQL_Latin1_General_CP1_CI_AS NULL ,";
				text3 += "   [S3] [numeric](18, 0) NULL ,";
				text3 += "   [S4_Name] [varchar] (50) COLLATE SQL_Latin1_General_CP1_CI_AS NULL ,";
				text3 += "   [S4] [numeric](18, 0) NULL ,";
				text3 += "   [S5_Name] [varchar] (50) COLLATE SQL_Latin1_General_CP1_CI_AS NULL ,";
				text3 += "   [S5] [numeric](18, 0) NULL ,";
				text3 += "   [S6_Name] [varchar] (50) COLLATE SQL_Latin1_General_CP1_CI_AS NULL ,";
				text3 += "   [S6] [numeric](18, 0) NULL ,";
				text3 += "   [S7_Name] [varchar] (50) COLLATE SQL_Latin1_General_CP1_CI_AS NULL ,";
				text3 += "   [S7] [numeric](18, 0) NULL ,";
				text3 += "   [S8_Name] [varchar] (50) COLLATE SQL_Latin1_General_CP1_CI_AS NULL ,";
				text3 += "   [S8] [numeric](18, 0) NULL ,";
				text3 += "   [S9_Name] [varchar] (50) COLLATE SQL_Latin1_General_CP1_CI_AS NULL ,";
				text3 += "   [S9] [numeric](18, 0) NULL ,";
				text3 += "   [S10_Name] [varchar] (50) COLLATE SQL_Latin1_General_CP1_CI_AS NULL ,";
				text3 += "   [S10] [numeric](18, 0) NULL ,";
				text3 += "   [S11_Name] [varchar] (50) COLLATE SQL_Latin1_General_CP1_CI_AS NULL ,";
				text3 += "   [S11] [numeric](18, 0) NULL ,";
				text3 += "   [S12_Name] [varchar] (50) COLLATE SQL_Latin1_General_CP1_CI_AS NULL ,";
				text3 += "   [S12] [numeric](18, 0) NULL ,";
				text3 += "   [S13_Name] [varchar] (50) COLLATE SQL_Latin1_General_CP1_CI_AS NULL ,";
				text3 += "   [S13] [numeric](18, 0) NULL ,";
				text3 += "   [S14_Name] [varchar] (50) COLLATE SQL_Latin1_General_CP1_CI_AS NULL ,";
				text3 += "   [S14] [numeric](18, 0) NULL ,";
				text3 += "   [S15_Name] [varchar] (50) COLLATE SQL_Latin1_General_CP1_CI_AS NULL ,";
				text3 += "   [S15] [numeric](18, 0) NULL ,";
				text3 += "   [S16_Name] [varchar] (50) COLLATE SQL_Latin1_General_CP1_CI_AS NULL ,";
				text3 += "   [S16] [numeric](18, 0) NULL ,";
				text3 += "   [QtyTotal] [numeric](18, 0) NULL ,";
				text3 += "   [Rate] [numeric](18, 2) NULL ,";
				text3 += "   [Price] [numeric](18, 2) NULL";
				text3 += "  ) ON [PRIMARY]";
				dALReports.ExecuteQuery(text3);
				text3 = " SELECT DISTINCT tblDefSizes.field_Code, tblDefSizes.field_Name, sort_order  FROM         tblDefSizes INNER JOIN";
				text3 += "                   tblProductItem ON tblDefSizes.size_id = tblProductItem.Size_ID  INNER JOIN  tblStrItems ON tblProductItem.Product_Item_ID = tblStrItems.Product_Item_ID INNER JOIN  tblStrs ON tblStrItems.str_id = tblStrs.str_id ";
				text3 = text3 + "   Where (tblStrs.str_id = " + grdAllRecords.GetValue(0).ToString() + ")";
				text3 += " ORDER BY tblDefSizes.sort_order";
				DataTable dataTable = new DALReports().GetDataTable(text3);
				rptSizeCount = dataTable.Rows.Count;
				if (dataTable.Rows.Count > 0 && dataTable.Rows.Count > 16)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgInvalidSizesCntShdBeLess"));
					return;
				}
				UniqueConstraint constraint = new UniqueConstraint("field_Code", dataTable.Columns["field_Code"], isPrimaryKey: true);
				dataTable.Constraints.Add(constraint);
				string text5 = "SELECT  TOP 100 PERCENT  tblDefProducts.Product_number , tblStrs.str_number, ";
				if (optBoth.Checked)
				{
					text5 += "  ' [ ' + tblDefProducts.Product_number  + ' ]' +  '     ' + tblDefProducts.item_name  AS Code, tblDefCombinitions.field_name AS CombName, tblDefSizes.field_code AS SizeCode, case when (tblStrs.dispatch_status = 'Awaited') then tblStrItems.str_quantity else tblStrItems.dispatch_quantity end dispatch_quantity";
				}
				else if (optProductName.Checked)
				{
					text5 += "   tblDefProducts.item_name  AS Code, tblDefCombinitions.field_name AS CombName, tblDefSizes.field_code AS SizeCode,  case when (tblStrs.dispatch_status= 'Awaited') then tblStrItems.str_quantity else tblStrItems.dispatch_quantity end dispatch_quantity";
				}
				else if (optProductCode.Checked)
				{
					text5 += "   tblDefProducts.Product_number    AS Code, tblDefCombinitions.field_name AS CombName, tblDefSizes.field_code AS SizeCode,  case when (tblStrs.dispatch_Status  = 'Awaited') then tblStrItems.str_quantity else tblStrItems.dispatch_quantity end dispatch_quantity";
				}
				text5 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text5 + " , ", Interaction.IIf(optCostShow.Checked, "ISNULL(tblStrItems.cost_price, 0) AS product_price", "tblStrItems.product_price")), ""));
				text5 += " FROM         tblStrs LEFT OUTER JOIN     tblProductItem INNER JOIN";
				text5 += "                tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN";
				text5 += "                tblStrItems ON tblProductItem.Product_Item_ID = tblStrItems.Product_Item_ID INNER JOIN";
				text5 += "                tblDefCombinitions ON tblProductItem.Combinition_ID = tblDefCombinitions.combinition_id INNER JOIN";
				text5 += "            tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id ";
				text5 += "           ON tblStrs.str_id = tblStrItems.str_id";
				text5 = text5 + " Where (tblStrs.str_id = " + grdAllRecords.GetValue(0).ToString() + ") ";
				text5 += "  ORDER BY tblstritems.str_item_id, tblDefProducts.Product_number, tblDefCombinitions.field_name, tblDefSizes.field_name";
				DataTable dataTable2 = new DALReports().GetDataTable(text5);
				text3 = "DELETE FROM tblTempSTRInvoice";
				dALReports.ExecuteQuery(text3);
				int count = dataTable2.Columns.Count;
				int num5 = dataTable.Rows.Count - 1;
				int num6 = 0;
				int num8 = default(int);
				while (true)
				{
					int num7 = num6;
					int num4 = num5;
					if (num7 > num4)
					{
						break;
					}
					DataColumn column = new DataColumn(Conversions.ToString(dataTable.Rows[num6]["Field_Code"]), typeof(double));
					dataTable2.Columns.Add(column);
					num8 = num6 + 1;
					num6++;
				}
				DataColumn column2 = new DataColumn("QtyTotal", typeof(double));
				DataColumn column3 = new DataColumn("Rate", typeof(double));
				DataColumn column4 = new DataColumn("Total", typeof(double));
				dataTable2.Columns.Add(column2);
				dataTable2.Columns.Add(column3);
				dataTable2.Columns.Add(column4);
				string text6 = "";
				string left = "";
				string left2 = "";
				string text7 = "";
				int num9 = dataTable2.Rows.Count - 1;
				int num10 = 0;
				double num12 = default(double);
				while (true)
				{
					int num11 = num10;
					int num4 = num9;
					if (num11 > num4)
					{
						break;
					}
					if (!((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, dataTable2.Rows[num10]["Product_Number"].ToString(), TextCompare: false) == 0) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left2, dataTable2.Rows[num10]["CombName"].ToString(), TextCompare: false) == 0)))
					{
						text6 = Conversions.ToString(num10);
						left = dataTable2.Rows[num10]["Product_Number"].ToString();
						left2 = dataTable2.Rows[num10]["CombName"].ToString();
						num12 = 0.0;
					}
					int num13 = dataTable2.Columns.Count - 1;
					int num14 = 0;
					while (true)
					{
						int num15 = num14;
						num4 = num13;
						if (num15 > num4)
						{
							break;
						}
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable2.Rows[num10]["SizeCode"].ToString(), dataTable2.Columns[num14].ColumnName.ToString(), TextCompare: false) == 0)
						{
							dataTable2.Rows[Conversions.ToInteger(text6)][num14] = RuntimeHelpers.GetObjectValue(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable2.Rows[num10]["dispatch_quantity"].ToString(), "", TextCompare: false) == 0, 0, dataTable2.Rows[num10]["dispatch_quantity"].ToString()));
							num12 = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(num12, Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable2.Rows[num10]["dispatch_quantity"].ToString(), "", TextCompare: false) == 0, 0, dataTable2.Rows[num10]["dispatch_quantity"].ToString())));
						}
						num14++;
					}
					dataTable2.Rows[(int)Math.Round(Conversion.Val(text6))]["QtyTotal"] = num12;
					dataTable2.Rows[(int)Math.Round(Conversion.Val(text6))]["Rate"] = RuntimeHelpers.GetObjectValue(dataTable2.Rows[(int)Math.Round(Conversion.Val(text6))]["Product_Price"]);
					dataTable2.Rows[(int)Math.Round(Conversion.Val(text6))]["Total"] = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(num12, Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable2.Rows[(int)Math.Round(Conversion.Val(text6))]["Rate"])), 0, RuntimeHelpers.GetObjectValue(dataTable2.Rows[(int)Math.Round(Conversion.Val(text6))]["Rate"])));
					num10++;
				}
				string[] array = new string[19];
				int[] array2 = new int[19];
				count--;
				int num16 = dataTable2.Rows.Count - 1;
				int num17 = 0;
				while (true)
				{
					int num18 = num17;
					int num4 = num16;
					if (num18 > num4)
					{
						break;
					}
					int num19 = 0;
					int num20 = count + 1;
					int num21 = count + num8;
					int num22 = num20;
					while (true)
					{
						int num23 = num22;
						num4 = num21;
						if (num23 > num4)
						{
							break;
						}
						array[num19] = dataTable2.Columns[num22].Caption;
						array2[num19] = (int)Math.Round(Conversion.Val(dataTable2.Rows[num17][num22].ToString()));
						num19++;
						num22++;
					}
					int num24 = num19 + 1;
					while (true)
					{
						int num25 = num24;
						num4 = 15;
						if (num25 > num4)
						{
							break;
						}
						array[num24] = "";
						array2[num24] = 0;
						num24++;
					}
					num12 = Convert.ToDouble(array2[0]) + Convert.ToDouble(array2[1]) + Convert.ToDouble(array2[2]) + Convert.ToDouble(array2[3]) + Convert.ToDouble(array2[4]) + Convert.ToDouble(array2[5]) + Convert.ToDouble(array2[6]) + Convert.ToDouble(array2[7]) + Convert.ToDouble(array2[8]) + Convert.ToDouble(array2[9]) + Convert.ToDouble(array2[10]) + Convert.ToDouble(array2[11]) + Convert.ToDouble(array2[12]) + Convert.ToDouble(array2[13]) + Convert.ToDouble(array2[14]) + Convert.ToDouble(array2[15]) + Convert.ToDouble(array2[16]);
					text3 = " INSERT INTO tblTempSTRInvoice";
					text3 += "         (str_Number, Article, Color_Name, s1_Name, S1, S2_Name, S2, S3_Name, S3, S4_Name, S4, S5_Name, S5, S6_Name, S6, S7_Name, S7, S8_Name,";
					text3 += "         S8, S9_Name, S9, S10_Name, S10, S11_Name, S11,  S12_Name, S12, S13_Name, S13, S14_Name, S14, S15_Name, S15, S16_Name, S16, QtyTotal, Price)";
					text3 = text3 + " VALUES     ('" + dataTable2.Rows[num17]["Str_Number"].ToString() + "','" + Strings.Replace(dataTable2.Rows[num17]["code"].ToString(), "'", "''") + "' ";
					text3 = text3 + " ,'" + Strings.Replace(dataTable2.Rows[num17]["CombName"].ToString(), "'", "''") + "','" + Strings.Replace(array[0], "'", "''") + "'," + Conversions.ToString(array2[0]) + ",'" + Strings.Replace(array[1], "'", "''") + "'," + Conversions.ToString(array2[1]) + ",'" + Strings.Replace(array[2], "'", "''") + "'";
					text3 = text3 + " ," + Conversions.ToString(array2[2]) + ",'" + array[3] + "'," + Conversions.ToString(array2[3]) + ",";
					text3 = text3 + " '" + Strings.Replace(array[4], "'", "''") + "'," + Conversions.ToString(array2[4]) + ",'" + Strings.Replace(array[5], "'", "''") + "'," + Conversions.ToString(array2[5]) + ",'" + Strings.Replace(array[6], "'", "''") + "'," + Conversions.ToString(array2[6]) + ",'" + Strings.Replace(array[7], "'", "''") + "'," + Conversions.ToString(array2[7]) + ",'" + Strings.Replace(array[8], "'", "''") + "'," + Conversions.ToString(array2[8]) + ",";
					text3 = text3 + " '" + Strings.Replace(array[9], "'", "''") + "'," + Conversions.ToString(array2[9]) + ",'" + Strings.Replace(array[10], "'", "''") + "'," + Conversions.ToString(array2[10]) + ",'" + Strings.Replace(array[11], "'", "''") + "'," + Conversions.ToString(array2[11]) + ",'" + Strings.Replace(array[12], "'", "''") + "'," + Conversions.ToString(array2[12]) + ",'" + Strings.Replace(array[13], "'", "''") + "'," + Conversions.ToString(array2[13]) + ",";
					text3 = text3 + " '" + Strings.Replace(array[14], "'", "''") + "'," + Conversions.ToString(array2[14]) + ",'" + Strings.Replace(array[15], "'", "''") + "'," + Conversions.ToString(array2[15]) + ",";
					text3 = text3 + " " + Conversions.ToString(num12) + " , " + Conversions.ToString(Conversion.Val(dataTable2.Rows[num17]["product_price"].ToString())) + " )";
					dALReports.ExecuteQuery(text3);
					num17++;
				}
			}
			strbtnControl = toolStripMenuItem.Name;
			FunAddReportPramaters();
			rptViewer rptViewer2 = new rptViewer();
			rptViewer2.Text = Text;
			rptViewer2.Show();
		}
	}

	private void btnSTRLocations_Click(object sender, EventArgs e)
	{
		strbtnControl = "";
		rptSizeCount = 8;
		ToolStripMenuItem toolStripMenuItem = (ToolStripMenuItem)sender;
		string text = "";
		string text2 = "";
		string text3 = "";
		string text4 = "";
		text = " WITH sales_cte (rack_name, productitemid, shop_id) AS (SELECT rack_name, productitemid, shop_id FROM tbldefracks defr INNER JOIN tblrackallocation alloc ON defr.rack_id = alloc.rack_id And defr.shop_id = alloc.shopid";
		text = ((!((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2))) ? (text + " WHERE  alloc.shopid = " + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + ")") : (text + " WHERE  alloc.shopid = " + grdAllRecords.GetRow().Cells[12].Text + ")"));
		text += " SELECT DISTINCT TOP 100 PERCENT tblStrs.str_master_id,LocationName= Stuff((SELECT ', ' + rack_name FROM   sales_cte a WHERE tblProductItem.product_item_id = a.productitemid FOR xml path('')), 1, 2, ''), tblStrs.str_number, tblStrs.str_status, TblSecurityUser3.User_name AS IssuedBy, TblSecurityUser1.User_name AS DispatchedBy, TblSecurityUser2.User_name AS ReceivedBy, tblStrs.issue_date, tblStrs.str_mode,  tblStrs.dispatch_date, tblDefShops.shop_name AS DispatchShop, tblStrs.dispatch_status, tblStrs.receive_date,  tblDefShops1.shop_name AS ReceiveShop, ";
		if (Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("product_code_only").ToString()))
		{
			if (optBoth.Checked)
			{
				text += " tblStrs.receive_status, tblStrs.delivery_media, tblStrs.Dispatch_Delivery_Media, case when (case when (tblStrs.Ref_No = '' or tblStrs.Ref_No = '0' or tblStrs.Ref_No is null) then Convert(nvarchar(50),tblstrs.Str_Request_ID) else tblStrs.Ref_No end) = '0' then  '' else case when (tblStrs.Ref_No = '' or tblStrs.Ref_No = '0' or tblStrs.Ref_No is null) then Convert(nvarchar(50),tblstrs.Str_Request_ID) else tblStrs.Ref_No end end AS [Ref No], tblStrs.comments, tblStrItems.carton_no, ' [ ' + tblDefProducts.Product_number  + ' ]' +  '     ' + tblDefProducts.item_name  AS Product_number, tblDefCombinitions.field_name AS CombName, tblDefSizes.field_code AS SizeCode, tblDefCombinitions.field_code AS CombCode, tblStrItems.str_quantity,  tblStrItems.dispatch_quantity,";
			}
			else if (optProductName.Checked)
			{
				text += " tblStrs.receive_status, tblStrs.delivery_media, tblStrs.Dispatch_Delivery_Media, case when (case when (tblStrs.Ref_No = '' or tblStrs.Ref_No = '0' or tblStrs.Ref_No is null) then Convert(nvarchar(50),tblstrs.Str_Request_ID) else tblStrs.Ref_No end) = '0' then  '' else case when (tblStrs.Ref_No = '' or tblStrs.Ref_No = '0' or tblStrs.Ref_No is null) then Convert(nvarchar(50),tblstrs.Str_Request_ID) else tblStrs.Ref_No end end AS [Ref No], tblStrs.comments, tblStrItems.carton_no,  tblDefProducts.item_name  AS Product_number, tblDefCombinitions.field_name AS CombName, tblDefProducts.Product_number as Code, tblDefSizes.field_code AS SizeCode, tblDefCombinitions.field_code AS CombCode, tblStrItems.str_quantity,  tblStrItems.dispatch_quantity, ";
			}
			else if (optProductCode.Checked)
			{
				text += " tblStrs.receive_status, tblStrs.delivery_media, tblStrs.Dispatch_Delivery_Media, case when (case when (tblStrs.Ref_No = '' or tblStrs.Ref_No = '0' or tblStrs.Ref_No is null) then Convert(nvarchar(50),tblstrs.Str_Request_ID) else tblStrs.Ref_No end) = '0' then  '' else case when (tblStrs.Ref_No = '' or tblStrs.Ref_No = '0' or tblStrs.Ref_No is null) then Convert(nvarchar(50),tblstrs.Str_Request_ID) else tblStrs.Ref_No end end AS [Ref No], tblStrs.comments, tblStrItems.carton_no, ' [ ' + tblDefProducts.Product_number + ' ]'  AS Product_number, tblDefCombinitions.field_name AS CombName,  tblDefSizes.field_code AS SizeCode, tblDefCombinitions.field_code AS CombCode, tblStrItems.str_quantity,  tblStrItems.dispatch_quantity, ";
			}
		}
		else if (optBoth.Checked)
		{
			text += " tblStrs.receive_status, tblStrs.delivery_media, tblStrs.Dispatch_Delivery_Media, case when (case when (tblStrs.Ref_No = '' or tblStrs.Ref_No = '0' or tblStrs.Ref_No is null) then Convert(nvarchar(50),tblstrs.Str_Request_ID) else tblStrs.Ref_No end) = '0' then  '' else case when (tblStrs.Ref_No = '' or tblStrs.Ref_No = '0' or tblStrs.Ref_No is null) then Convert(nvarchar(50),tblstrs.Str_Request_ID) else tblStrs.Ref_No end end AS [Ref No], tblStrs.comments, tblStrItems.carton_no, ' [ ' + tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code  + ' ]' + '    ' + tblDefProducts.item_name  AS Product_number, tblDefCombinitions.field_name AS CombName,  tblDefSizes.field_code AS SizeCode, tblDefCombinitions.field_code AS CombCode, tblStrItems.str_quantity,  tblStrItems.dispatch_quantity, ";
		}
		else if (optProductName.Checked)
		{
			text += " tblStrs.receive_status, tblStrs.delivery_media, tblStrs.Dispatch_Delivery_Media, case when (case when (tblStrs.Ref_No = '' or tblStrs.Ref_No = '0' or tblStrs.Ref_No is null) then Convert(nvarchar(50),tblstrs.Str_Request_ID) else tblStrs.Ref_No end) = '0' then  '' else case when (tblStrs.Ref_No = '' or tblStrs.Ref_No = '0' or tblStrs.Ref_No is null) then Convert(nvarchar(50),tblstrs.Str_Request_ID) else tblStrs.Ref_No end end AS [Ref No], tblStrs.comments, tblStrItems.carton_no, tblDefProducts.item_name +  '    ' + tblDefSizes.field_code + '      ' + tblDefCombinitions.field_name  AS Product_number, tblDefCombinitions.field_name AS CombName, tblDefProducts.Product_number as Code, tblDefSizes.field_code AS SizeCode, tblDefCombinitions.field_code AS CombCode, tblStrItems.str_quantity,  tblStrItems.dispatch_quantity, ";
		}
		else if (optProductCode.Checked)
		{
			text += " tblStrs.receive_status, tblStrs.delivery_media, tblStrs.Dispatch_Delivery_Media, case when (case when (tblStrs.Ref_No = '' or tblStrs.Ref_No = '0' or tblStrs.Ref_No is null) then Convert(nvarchar(50),tblstrs.Str_Request_ID) else tblStrs.Ref_No end) = '0' then  '' else case when (tblStrs.Ref_No = '' or tblStrs.Ref_No = '0' or tblStrs.Ref_No is null) then Convert(nvarchar(50),tblstrs.Str_Request_ID) else tblStrs.Ref_No end end AS [Ref No], tblStrs.comments, tblStrItems.carton_no, ' [ ' + tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code  + ' ]'  AS Product_number, tblDefCombinitions.field_name AS CombName,  tblDefSizes.field_code AS SizeCode, tblDefCombinitions.field_code AS CombCode, tblStrItems.str_quantity,  tblStrItems.dispatch_quantity, ";
		}
		text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text + " tblStrItems.receive_quantity, ", Interaction.IIf(optCostShow.Checked, "ISNULL(tblStrItems.cost_price, 0) AS product_price", "tblStrItems.product_price")), ", tblDefSizes.sort_order, tblDefCombinitions.sort_order AS Expr1, tblDefProducts.sort_order AS Expr2, tblDefSizes.field_name AS Expr3,tblProductItem.CustomerSKUCode As SKUCode "), " FROM tblDefShops RIGHT OUTER JOIN tblDefCombinitions INNER JOIN tblProductItem INNER JOIN tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN tblStrItems ON tblProductItem.Product_Item_ID = tblStrItems.Product_Item_ID INNER JOIN tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id ON tblDefCombinitions.combinition_id = tblProductItem.Combinition_id RIGHT OUTER JOIN TblSecurityUser AS TblSecurityUser3 RIGHT OUTER JOIN tblStrs ON TblSecurityUser3.User_id = tblStrs.issue_user_id ON tblStrItems.str_id = tblStrs.str_id ON tblDefShops.shop_id = tblStrs.dispatch_shop_id LEFT OUTER JOIN tblDefShops AS tblDefShops1 ON tblStrs.receive_shop_id = tblDefShops1.shop_id LEFT OUTER JOIN TblSecurityUser AS TblSecurityUser2 ON tblStrs.receive_user_id = TblSecurityUser2.User_id LEFT OUTER JOIN TblSecurityUser AS TblSecurityUser1 ON tblStrs.dispatch_user_id = TblSecurityUser1.User_id "), " Where (tblStrs.str_id = "), grdAllRecords.GetValue(0).ToString()), ") "), " ORDER BY  tblDefProducts.sort_order, Product_number, tblDefCombinitions.sort_order, tblDefSizes.sort_order, tblDefSizes.field_name "));
		ObjReportDataTable = new STRProcessDAL_1().GetAll(text);
		text3 = "if exists (select * from dbo.sysobjects where id = object_id(N'[dbo].[vwSTRLocations]') and OBJECTPROPERTY(id, N'IsView') = 1)  drop view [dbo].[vwSTRLocations]";
		DALReports dALReports = new DALReports();
		dALReports.ExecuteQuery(text3);
		string strSql = "CREATE VIEW vwSTRLocations AS " + text;
		dALReports.ExecuteQuery(strSql);
		strbtnControl = toolStripMenuItem.Name;
		FunAddReportPramaters();
		rptViewer rptViewer2 = new rptViewer();
		rptViewer2.Text = Text;
		rptViewer2.Show();
	}

	private void Button2_Click(object sender, EventArgs e)
	{
		grpDates.Visible = false;
	}

	private void btnSTRDiscount_Click(object sender, EventArgs e)
	{
		try
		{
			ToolStripMenuItem toolStripMenuItem = (ToolStripMenuItem)sender;
			Print_Report(IsDiscountedPrice: true);
			strbtnControl = toolStripMenuItem.Name;
			FunAddReportPramaters();
			rptViewer rptViewer2 = new rptViewer();
			rptViewer2.Text = Text;
			rptViewer2.Show();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void Print_Report(bool IsDiscountedPrice)
	{
		string text = "";
		string text2 = "";
		string text3 = "";
		string text4 = "";
		text = " SELECT DISTINCT TOP 100 PERCENT tblStrs.str_master_id, tblStrs.str_number, tblStrs.str_status, TblSecurityUser3.User_name AS IssuedBy, TblSecurityUser1.User_name AS DispatchedBy, TblSecurityUser2.User_name AS ReceivedBy, tblStrs.issue_date, tblStrs.str_mode,  tblStrs.dispatch_date, tblDefShops.shop_name AS DispatchShop, tblStrs.dispatch_status, tblStrs.receive_date,  tblDefShops1.shop_name AS ReceiveShop,tblStrItems.Product_Item_ID, tblDefShops2.shop_code As RecvShopCode , tblDefShops.shop_code As DispatchShopCode , ";
		if (Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("product_code_only").ToString()))
		{
			if (optBoth.Checked)
			{
				text += " tblStrs.receive_status, tblStrs.delivery_media, tblStrs.Dispatch_Delivery_Media, case when (case when (tblStrs.Ref_No = '' or tblStrs.Ref_No = '0' or tblStrs.Ref_No is null) then Convert(nvarchar(50),tblstrs.Str_Request_ID) else tblStrs.Ref_No end) = '0' then  '' else case when (tblStrs.Ref_No = '' or tblStrs.Ref_No = '0' or tblStrs.Ref_No is null) then Convert(nvarchar(50),tblstrs.Str_Request_ID) else tblStrs.Ref_No end end AS [Ref No], tblStrs.comments, tblStrItems.carton_no, ' [ ' + tblDefProducts.Product_number  + ' ]' +  '     ' + tblDefProducts.item_name  AS Product_number, tblDefCombinitions.field_name AS CombName, tblDefSizes.field_code AS SizeCode, tblDefCombinitions.field_code AS CombCode, tblStrItems.str_quantity,  tblStrItems.dispatch_quantity,";
			}
			else if (optProductName.Checked)
			{
				text += " tblStrs.receive_status, tblStrs.delivery_media, tblStrs.Dispatch_Delivery_Media, case when (case when (tblStrs.Ref_No = '' or tblStrs.Ref_No = '0' or tblStrs.Ref_No is null) then Convert(nvarchar(50),tblstrs.Str_Request_ID) else tblStrs.Ref_No end) = '0' then  '' else case when (tblStrs.Ref_No = '' or tblStrs.Ref_No = '0' or tblStrs.Ref_No is null) then Convert(nvarchar(50),tblstrs.Str_Request_ID) else tblStrs.Ref_No end end AS [Ref No], tblStrs.comments, tblStrItems.carton_no,  tblDefProducts.item_name  AS Product_number, tblDefCombinitions.field_name AS CombName, tblDefProducts.Product_number as Code, tblDefSizes.field_code AS SizeCode, tblDefCombinitions.field_code AS CombCode, tblStrItems.str_quantity,  tblStrItems.dispatch_quantity, ";
			}
			else if (optProductCode.Checked)
			{
				text += " tblStrs.receive_status, tblStrs.delivery_media, tblStrs.Dispatch_Delivery_Media, case when (case when (tblStrs.Ref_No = '' or tblStrs.Ref_No = '0' or tblStrs.Ref_No is null) then Convert(nvarchar(50),tblstrs.Str_Request_ID) else tblStrs.Ref_No end) = '0' then  '' else case when (tblStrs.Ref_No = '' or tblStrs.Ref_No = '0' or tblStrs.Ref_No is null) then Convert(nvarchar(50),tblstrs.Str_Request_ID) else tblStrs.Ref_No end end AS [Ref No], tblStrs.comments, tblStrItems.carton_no, ' [ ' + tblDefProducts.Product_number + ' ]'  AS Product_number, tblDefCombinitions.field_name AS CombName,  tblDefSizes.field_code AS SizeCode, tblDefCombinitions.field_code AS CombCode, tblStrItems.str_quantity,  tblStrItems.dispatch_quantity, ";
			}
		}
		else if (optBoth.Checked)
		{
			text += " tblStrs.receive_status, tblStrs.delivery_media, tblStrs.Dispatch_Delivery_Media, case when (case when (tblStrs.Ref_No = '' or tblStrs.Ref_No = '0' or tblStrs.Ref_No is null) then Convert(nvarchar(50),tblstrs.Str_Request_ID) else tblStrs.Ref_No end) = '0' then  '' else case when (tblStrs.Ref_No = '' or tblStrs.Ref_No = '0' or tblStrs.Ref_No is null) then Convert(nvarchar(50),tblstrs.Str_Request_ID) else tblStrs.Ref_No end end AS [Ref No], tblStrs.comments, tblStrItems.carton_no, ' [ ' + tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code  + ' ]' + '    ' + tblDefProducts.item_name  AS Product_number, tblDefCombinitions.field_name AS CombName,  tblDefSizes.field_code AS SizeCode, tblDefCombinitions.field_code AS CombCode, tblStrItems.str_quantity,  tblStrItems.dispatch_quantity, ";
		}
		else if (optProductName.Checked)
		{
			text += " tblStrs.receive_status, tblStrs.delivery_media, tblStrs.Dispatch_Delivery_Media, case when (case when (tblStrs.Ref_No = '' or tblStrs.Ref_No = '0' or tblStrs.Ref_No is null) then Convert(nvarchar(50),tblstrs.Str_Request_ID) else tblStrs.Ref_No end) = '0' then  '' else case when (tblStrs.Ref_No = '' or tblStrs.Ref_No = '0' or tblStrs.Ref_No is null) then Convert(nvarchar(50),tblstrs.Str_Request_ID) else tblStrs.Ref_No end end AS [Ref No], tblStrs.comments, tblStrItems.carton_no, tblDefProducts.item_name +  '    ' + tblDefSizes.field_code + '      ' + tblDefCombinitions.field_name  AS Product_number, tblDefCombinitions.field_name AS CombName, tblDefProducts.Product_number as Code, tblDefSizes.field_code AS SizeCode, tblDefCombinitions.field_code AS CombCode, tblStrItems.str_quantity,  tblStrItems.dispatch_quantity, ";
		}
		else if (optProductCode.Checked)
		{
			text += " tblStrs.receive_status, tblStrs.delivery_media, tblStrs.Dispatch_Delivery_Media, case when (case when (tblStrs.Ref_No = '' or tblStrs.Ref_No = '0' or tblStrs.Ref_No is null) then Convert(nvarchar(50),tblstrs.Str_Request_ID) else tblStrs.Ref_No end) = '0' then  '' else case when (tblStrs.Ref_No = '' or tblStrs.Ref_No = '0' or tblStrs.Ref_No is null) then Convert(nvarchar(50),tblstrs.Str_Request_ID) else tblStrs.Ref_No end end AS [Ref No], tblStrs.comments, tblStrItems.carton_no, ' [ ' + tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code  + ' ]'  AS Product_number, tblDefCombinitions.field_name AS CombName,  tblDefSizes.field_code AS SizeCode, tblDefCombinitions.field_code AS CombCode, tblStrItems.str_quantity,  tblStrItems.dispatch_quantity, ";
		}
		text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text + " tblStrItems.receive_quantity, ", Interaction.IIf(optCostShow.Checked, "ISNULL(tblStrItems.cost_price, 0) AS product_price", "tblStrItems.product_price")), ", tblDefSizes.sort_order, tblDefCombinitions.sort_order AS CombSortOrder, tblDefProducts.sort_order AS ProdSortOrder, tblDefSizes.field_name AS SizeSortOrder,tblProductItem.CustomerSKUCode As SKUCode "), " FROM tblDefShops RIGHT OUTER JOIN tblDefCombinitions INNER JOIN tblProductItem INNER JOIN tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN tblStrItems ON tblProductItem.Product_Item_ID = tblStrItems.Product_Item_ID INNER JOIN tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id ON tblDefCombinitions.combinition_id = tblProductItem.Combinition_id RIGHT OUTER JOIN TblSecurityUser AS TblSecurityUser3 RIGHT OUTER JOIN tblStrs ON TblSecurityUser3.User_id = tblStrs.issue_user_id ON tblStrItems.str_id = tblStrs.str_id ON tblDefShops.shop_id = tblStrs.dispatch_shop_id LEFT OUTER JOIN tblDefShops AS tblDefShops1 ON tblStrs.receive_shop_id = tblDefShops1.shop_id LEFT OUTER JOIN tblDefShops AS tblDefShops2 ON tblStrs.receive_shop_id = tblDefShops2.shop_id  LEFT OUTER JOIN TblSecurityUser AS TblSecurityUser2 ON tblStrs.receive_user_id = TblSecurityUser2.User_id LEFT OUTER JOIN TblSecurityUser AS TblSecurityUser1 ON tblStrs.dispatch_user_id = TblSecurityUser1.User_id "), " Where (tblStrs.str_id = "), grdAllRecords.GetValue(0).ToString()), ") "), " ORDER BY ProdSortOrder, Product_number, CombSortOrder, tblDefSizes.sort_order, SizeSortOrder"));
		ObjReportDataTable = new STRProcessDAL_1().GetAll(text);
		checked
		{
			if (ObjReportDataTable.Rows.Count > 0)
			{
				int num = ObjReportDataTable.Rows.Count - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					if (!(Information.IsDBNull(ObjReportDataTable.Rows[num2]["carton_no"].ToString()) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(ObjReportDataTable.Rows[num2]["carton_no"].ToString()), "", TextCompare: false) == 0)) && Strings.InStr(1, text4, Conversions.ToString(ObjReportDataTable.Rows[num2]["carton_no"]), CompareMethod.Text) == 0)
					{
						text4 = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text4, "", TextCompare: false) != 0) ? Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(text4 + ",", Strings.Space(1)), ObjReportDataTable.Rows[num2]["carton_no"])) : Conversions.ToString(ObjReportDataTable.Rows[num2]["carton_no"]));
					}
					num2++;
				}
			}
			if (Strings.Len(text4) > 255)
			{
				text4 = Strings.Left(text4, 252);
				text4 += "...";
			}
			text3 = "if exists (select * from dbo.sysobjects where id = object_id(N'[dbo].[vwStrNew]') and OBJECTPROPERTY(id, N'IsView') = 1)  drop view [dbo].[vwStrNew]";
			DALReports dALReports = new DALReports();
			dALReports.ExecuteQuery(text3);
			string strSql = "CREATE VIEW vwStrNew AS " + text;
			dALReports.ExecuteQuery(strSql);
			text3 = "if exists (select * from dbo.sysobjects where id = object_id(N'[dbo].[tblTempSTRInvoice]') and OBJECTPROPERTY(id, N'IsUserTable') = 1)  drop table [dbo].[tblTempSTRInvoice]";
			dALReports.ExecuteQuery(text3);
			text3 = "  CREATE TABLE [dbo].[tblTempSTRInvoice] (";
			text3 += "  [str_Number] [decimal](18, 0) NULL ,";
			text3 += "  [Article] [varchar] (250) COLLATE SQL_Latin1_General_CP1_CI_AS NULL ,";
			text3 += "  [Color_Name] [varchar] (50) COLLATE SQL_Latin1_General_CP1_CI_AS NULL ,";
			text3 += "  [s1_Name] [varchar] (50) COLLATE SQL_Latin1_General_CP1_CI_AS NULL ,";
			text3 += "  [S1] [numeric](18, 2) NULL ,";
			text3 += "  [S2_Name] [varchar] (50) COLLATE SQL_Latin1_General_CP1_CI_AS NULL ,";
			text3 += "  [S2] [numeric](18, 2) NULL ,";
			text3 += "   [S3_Name] [varchar] (50) COLLATE SQL_Latin1_General_CP1_CI_AS NULL ,";
			text3 += "   [S3] [numeric](18, 2) NULL ,";
			text3 += "   [S4_Name] [varchar] (50) COLLATE SQL_Latin1_General_CP1_CI_AS NULL ,";
			text3 += "   [S4] [numeric](18, 2) NULL ,";
			text3 += "   [S5_Name] [varchar] (50) COLLATE SQL_Latin1_General_CP1_CI_AS NULL ,";
			text3 += "   [S5] [numeric](18, 2) NULL ,";
			text3 += "   [S6_Name] [varchar] (50) COLLATE SQL_Latin1_General_CP1_CI_AS NULL ,";
			text3 += "   [S6] [numeric](18, 2) NULL ,";
			text3 += "   [S7_Name] [varchar] (50) COLLATE SQL_Latin1_General_CP1_CI_AS NULL ,";
			text3 += "   [S7] [numeric](18, 2) NULL ,";
			text3 += "   [S8_Name] [varchar] (50) COLLATE SQL_Latin1_General_CP1_CI_AS NULL ,";
			text3 += "   [S8] [numeric](18, 2) NULL ,";
			text3 += "   [S9_Name] [varchar] (50) COLLATE SQL_Latin1_General_CP1_CI_AS NULL ,";
			text3 += "   [S9] [numeric](18, 2) NULL ,";
			text3 += "   [S10_Name] [varchar] (50) COLLATE SQL_Latin1_General_CP1_CI_AS NULL ,";
			text3 += "   [S10] [numeric](18, 2) NULL ,";
			text3 += "   [S11_Name] [varchar] (50) COLLATE SQL_Latin1_General_CP1_CI_AS NULL ,";
			text3 += "   [S11] [numeric](18, 2) NULL ,";
			text3 += "   [S12_Name] [varchar] (50) COLLATE SQL_Latin1_General_CP1_CI_AS NULL ,";
			text3 += "   [S12] [numeric](18, 2) NULL ,";
			text3 += "   [S13_Name] [varchar] (50) COLLATE SQL_Latin1_General_CP1_CI_AS NULL ,";
			text3 += "   [S13] [numeric](18, 2) NULL ,";
			text3 += "   [S14_Name] [varchar] (50) COLLATE SQL_Latin1_General_CP1_CI_AS NULL ,";
			text3 += "   [S14] [numeric](18, 2) NULL ,";
			text3 += "   [S15_Name] [varchar] (50) COLLATE SQL_Latin1_General_CP1_CI_AS NULL ,";
			text3 += "   [S15] [numeric](18, 2) NULL ,";
			text3 += "   [S16_Name] [varchar] (50) COLLATE SQL_Latin1_General_CP1_CI_AS NULL ,";
			text3 += "   [S16] [numeric](18, 2) NULL ,";
			text3 += "   [QtyTotal] [numeric](18, 2) NULL ,";
			text3 += "   [Rate] [numeric](18, 2) NULL ,";
			text3 += "   [Price] [numeric](18, 2) NULL,";
			text3 += "   [Discount] [numeric](18, 2) NULL";
			text3 += "  ) ON [PRIMARY]";
			dALReports.ExecuteQuery(text3);
			text3 = " SELECT DISTINCT tblDefSizes.field_Code, tblDefSizes.field_Name, sort_order  FROM         tblDefSizes INNER JOIN";
			text3 += "                   tblProductItem ON tblDefSizes.size_id = tblProductItem.Size_ID  INNER JOIN  tblStrItems ON tblProductItem.Product_Item_ID = tblStrItems.Product_Item_ID INNER JOIN  tblStrs ON tblStrItems.str_id = tblStrs.str_id ";
			text3 = text3 + "   Where (tblStrs.str_id = " + grdAllRecords.GetValue(0).ToString() + ")";
			text3 += " ORDER BY tblDefSizes.sort_order";
			DataTable dataTable = new DALReports().GetDataTable(text3);
			rptSizeCount = dataTable.Rows.Count;
			if (dataTable.Rows.Count > 0 && dataTable.Rows.Count > 16)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgInvalidSizesCntShdBeLess"));
				return;
			}
			UniqueConstraint constraint = new UniqueConstraint("field_Code", dataTable.Columns["field_Code"], isPrimaryKey: true);
			dataTable.Constraints.Add(constraint);
			DateTime dateTime = Conversions.ToDate("1900-01-01");
			int num5 = default(int);
			if (IsDiscountedPrice)
			{
				string strSql2 = "select top 1 receive_shop_id,  issue_date from tblstrs where str_id = " + grdAllRecords.GetValue(0).ToString() + "";
				DataTable dataTable2 = new DAL.DALReports().GetDataTable(strSql2);
				if (dataTable2 != null && dataTable2.Rows.Count > 0)
				{
					num5 = Conversions.ToInteger(dataTable2.Rows[0]["receive_shop_id"].ToString());
					dateTime = Conversions.ToDate(dataTable2.Rows[0]["issue_date"].ToString());
				}
			}
			string text5 = "SELECT  TOP 100 PERCENT  tblDefProducts.Product_number , tblStrs.str_number,tblStrItems.Product_Item_ID, ";
			if (optBoth.Checked)
			{
				text5 += "  ' [ ' + tblDefProducts.Product_number  + ' ]' +  '     ' + tblDefProducts.item_name  AS Code, tblDefCombinitions.field_name AS CombName, tblDefSizes.field_code AS SizeCode, case when (tblStrs.dispatch_status = 'Awaited') then tblStrItems.str_quantity else tblStrItems.dispatch_quantity end dispatch_quantity";
			}
			else if (optProductName.Checked)
			{
				text5 += "   tblDefProducts.item_name  AS Code, tblDefCombinitions.field_name AS CombName, tblDefSizes.field_code AS SizeCode,  case when (tblStrs.dispatch_status= 'Awaited') then tblStrItems.str_quantity else tblStrItems.dispatch_quantity end dispatch_quantity";
			}
			else if (optProductCode.Checked)
			{
				text5 += "   tblDefProducts.Product_number    AS Code, tblDefCombinitions.field_name AS CombName, tblDefSizes.field_code AS SizeCode,  case when (tblStrs.dispatch_Status  = 'Awaited') then tblStrItems.str_quantity else tblStrItems.dispatch_quantity end dispatch_quantity";
			}
			text5 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text5 + " , ", Interaction.IIf(optCostShow.Checked, "ISNULL(tblStrItems.cost_price, 0) AS product_price", "tblStrItems.product_price")), ""));
			text5 += " , udf.discountedprice as Discount ";
			text5 += " FROM         tblStrs LEFT OUTER JOIN     tblProductItem INNER JOIN";
			text5 += "                tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN";
			text5 += "                tblStrItems ON tblProductItem.Product_Item_ID = tblStrItems.Product_Item_ID INNER JOIN";
			text5 += "                tblDefCombinitions ON tblProductItem.Combinition_ID = tblDefCombinitions.combinition_id INNER JOIN";
			text5 += "            tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id ";
			text5 += "           ON tblStrs.str_id = tblStrItems.str_id";
			text5 = text5 + " left outer join  dbo.[ufnGetDiscountedPrice](" + Conversions.ToString(num5) + ",'" + Strings.Format(dateTime, "yyyy-MM-dd") + "') Udf on udf.productitemid = tblStrItems.Product_Item_ID ";
			text5 = text5 + " Where (tblStrs.str_id = " + grdAllRecords.GetValue(0).ToString() + ") ";
			text5 += "  ORDER BY tblDefProducts.Product_number, tblDefCombinitions.field_name, tblDefSizes.field_name";
			DataTable dataTable3 = new DALReports().GetDataTable(text5);
			dataTable3.Columns.Remove("Product_Item_ID");
			text3 = "DELETE FROM tblTempSTRInvoice";
			dALReports.ExecuteQuery(text3);
			int count = dataTable3.Columns.Count;
			int num6 = dataTable.Rows.Count - 1;
			int num7 = 0;
			int num9 = default(int);
			while (true)
			{
				int num8 = num7;
				int num4 = num6;
				if (num8 > num4)
				{
					break;
				}
				DataColumn column = new DataColumn(Conversions.ToString(dataTable.Rows[num7]["Field_Code"]), typeof(double));
				dataTable3.Columns.Add(column);
				num9 = num7 + 1;
				num7++;
			}
			DataColumn column2 = new DataColumn("QtyTotal", typeof(double));
			DataColumn column3 = new DataColumn("Rate", typeof(double));
			DataColumn column4 = new DataColumn("Total", typeof(double));
			dataTable3.Columns.Add(column2);
			dataTable3.Columns.Add(column3);
			dataTable3.Columns.Add(column4);
			string text6 = "";
			string left = "";
			string left2 = "";
			string text7 = "";
			double num10 = 0.0;
			double num11 = 0.0;
			int num12 = dataTable3.Rows.Count - 1;
			int num13 = 0;
			while (true)
			{
				int num14 = num13;
				int num4 = num12;
				if (num14 > num4)
				{
					break;
				}
				if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, dataTable3.Rows[num13]["Product_Number"].ToString(), TextCompare: false) != 0 || Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left2, dataTable3.Rows[num13]["CombName"].ToString(), TextCompare: false) != 0 || !Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(num11, dataTable3.Rows[num13]["Product_Price"], TextCompare: false)) && 0 == 0)
				{
					text6 = Conversions.ToString(num13);
					left = dataTable3.Rows[num13]["Product_Number"].ToString();
					left2 = dataTable3.Rows[num13]["CombName"].ToString();
					num11 = Conversions.ToDouble(dataTable3.Rows[num13]["Product_Price"].ToString());
					num10 = 0.0;
				}
				int num15 = dataTable3.Columns.Count - 1;
				int num16 = 0;
				while (true)
				{
					int num17 = num16;
					num4 = num15;
					if (num17 > num4)
					{
						break;
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable3.Rows[num13]["SizeCode"].ToString(), dataTable3.Columns[num16].ColumnName.ToString(), TextCompare: false) == 0)
					{
						dataTable3.Rows[Conversions.ToInteger(text6)][num16] = RuntimeHelpers.GetObjectValue(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable3.Rows[num13]["dispatch_quantity"].ToString(), "", TextCompare: false) == 0, 0, dataTable3.Rows[num13]["dispatch_quantity"].ToString()));
						num10 = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(num10, Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable3.Rows[num13]["dispatch_quantity"].ToString(), "", TextCompare: false) == 0, 0, dataTable3.Rows[num13]["dispatch_quantity"].ToString())));
					}
					num16++;
				}
				dataTable3.Rows[(int)Math.Round(Conversion.Val(text6))]["QtyTotal"] = num10;
				dataTable3.Rows[(int)Math.Round(Conversion.Val(text6))]["Rate"] = RuntimeHelpers.GetObjectValue(dataTable3.Rows[(int)Math.Round(Conversion.Val(text6))]["Product_Price"]);
				dataTable3.Rows[(int)Math.Round(Conversion.Val(text6))]["Total"] = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(num10, Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable3.Rows[(int)Math.Round(Conversion.Val(text6))]["Rate"])), 0, RuntimeHelpers.GetObjectValue(dataTable3.Rows[(int)Math.Round(Conversion.Val(text6))]["Rate"])));
				num13++;
			}
			string[] array = new string[19];
			double[] array2 = new double[19];
			count--;
			int num18 = dataTable3.Rows.Count - 1;
			int num19 = 0;
			while (true)
			{
				int num20 = num19;
				int num4 = num18;
				if (num20 > num4)
				{
					break;
				}
				int num21 = 0;
				int num22 = count + 1;
				int num23 = count + num9;
				int num24 = num22;
				while (true)
				{
					int num25 = num24;
					num4 = num23;
					if (num25 > num4)
					{
						break;
					}
					array[num21] = dataTable3.Columns[num24].Caption;
					array2[num21] = Conversion.Val(dataTable3.Rows[num19][num24].ToString());
					num21++;
					num24++;
				}
				int num26 = num21 + 1;
				while (true)
				{
					int num27 = num26;
					num4 = 15;
					if (num27 > num4)
					{
						break;
					}
					array[num26] = "";
					array2[num26] = 0.0;
					num26++;
				}
				num10 = Convert.ToDouble(array2[0]) + Convert.ToDouble(array2[1]) + Convert.ToDouble(array2[2]) + Convert.ToDouble(array2[3]) + Convert.ToDouble(array2[4]) + Convert.ToDouble(array2[5]) + Convert.ToDouble(array2[6]) + Convert.ToDouble(array2[7]) + Convert.ToDouble(array2[8]) + Convert.ToDouble(array2[9]) + Convert.ToDouble(array2[10]) + Convert.ToDouble(array2[11]) + Convert.ToDouble(array2[12]) + Convert.ToDouble(array2[13]) + Convert.ToDouble(array2[14]) + Convert.ToDouble(array2[15]) + Convert.ToDouble(array2[16]);
				text3 = " insert into tbltempstrinvoice";
				text3 += "         (str_number, article, color_name, s1_name, s1, s2_name, s2, s3_name, s3, s4_name, s4, s5_name, s5, s6_name, s6, s7_name, s7, s8_name,";
				text3 += "         s8, s9_name, s9, s10_name, s10, s11_name, s11,  s12_name, s12, s13_name, s13, s14_name, s14, s15_name, s15, s16_name, s16, qtytotal, price,discount)";
				text3 = text3 + " values     ('" + dataTable3.Rows[num19]["str_number"].ToString() + "','" + Strings.Replace(dataTable3.Rows[num19]["code"].ToString(), "'", "''") + "' ";
				text3 = text3 + " ,'" + Strings.Replace(dataTable3.Rows[num19]["combname"].ToString(), "'", "''") + "','" + Strings.Replace(array[0], "'", "''") + "'," + Conversions.ToString(array2[0]) + ",'" + Strings.Replace(array[1], "'", "''") + "'," + Conversions.ToString(array2[1]) + ",'" + Strings.Replace(array[2], "'", "''") + "'";
				text3 = text3 + " ," + Conversions.ToString(array2[2]) + ",'" + array[3] + "'," + Conversions.ToString(array2[3]) + ",";
				text3 = text3 + " '" + Strings.Replace(array[4], "'", "''") + "'," + Conversions.ToString(array2[4]) + ",'" + Strings.Replace(array[5], "'", "''") + "'," + Conversions.ToString(array2[5]) + ",'" + Strings.Replace(array[6], "'", "''") + "'," + Conversions.ToString(array2[6]) + ",'" + Strings.Replace(array[7], "'", "''") + "'," + Conversions.ToString(array2[7]) + ",'" + Strings.Replace(array[8], "'", "''") + "'," + Conversions.ToString(array2[8]) + ",";
				text3 = text3 + " '" + Strings.Replace(array[9], "'", "''") + "'," + Conversions.ToString(array2[9]) + ",'" + Strings.Replace(array[10], "'", "''") + "'," + Conversions.ToString(array2[10]) + ",'" + Strings.Replace(array[11], "'", "''") + "'," + Conversions.ToString(array2[11]) + ",'" + Strings.Replace(array[12], "'", "''") + "'," + Conversions.ToString(array2[12]) + ",'" + Strings.Replace(array[13], "'", "''") + "'," + Conversions.ToString(array2[13]) + ",";
				text3 = text3 + " '" + Strings.Replace(array[14], "'", "''") + "'," + Conversions.ToString(array2[14]) + ",'" + Strings.Replace(array[15], "'", "''") + "'," + Conversions.ToString(array2[15]) + ",";
				text3 = text3 + " " + Conversions.ToString(num10) + " , " + Conversions.ToString(Conversion.Val(dataTable3.Rows[num19]["product_price"].ToString())) + ", " + Conversions.ToString(Conversion.Val(dataTable3.Rows[num19]["discount"].ToString())) + "  )";
				dALReports.ExecuteQuery(text3);
				num19++;
			}
		}
	}

	private void grdCartoons_ColumnButtonClick(object sender, ColumnActionEventArgs e)
	{
		try
		{
			grdCartoons.AllowDelete = InheritableBoolean.True;
			grdCartoons.Delete();
			grdCartoons.Update();
			grdCartoons.Refetch();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnCartoonCancel_Click(object sender, EventArgs e)
	{
		grpCartoonsDetail.Hide();
	}

	private string funFilterReserveText(string Txt)
	{
		return Strings.Replace(Txt, "'", "''", 1, -1, CompareMethod.Text);
	}

	private void chkShowPack_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (grdDispatchReceipt.RowCount > 0)
			{
				if (chkShowPack.Checked)
				{
					grdDispatchReceipt.RootTable.Columns[6].Visible = true;
					grdDispatchReceipt.RootTable.Columns[9].Visible = true;
					grdDispatchReceipt.RootTable.Columns[12].Visible = true;
				}
				else
				{
					grdDispatchReceipt.RootTable.Columns[6].Visible = false;
					grdDispatchReceipt.RootTable.Columns[9].Visible = false;
					grdDispatchReceipt.RootTable.Columns[12].Visible = false;
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void txtReceiveProducts_Load(object sender, EventArgs e)
	{
	}

	private DataTable CreateDT(DataTable dt)
	{
		try
		{
			DataTable dataTable = dt.Copy();
			DataColumn dataColumn = new DataColumn();
			dataColumn.DataType = typeof(double);
			dataColumn.ColumnName = "Pack Qty";
			dataTable.Columns.Add(dataColumn);
			DataColumn dataColumn2 = new DataColumn();
			dataColumn2.DataType = typeof(double);
			dataColumn2.ColumnName = "Factor";
			dataTable.Columns.Add(dataColumn2);
			DataColumn dataColumn3 = new DataColumn();
			dataColumn3.DataType = typeof(double);
			dataColumn3.ColumnName = "Unit Qty";
			dataTable.Columns.Add(dataColumn3);
			DataColumn dataColumn4 = new DataColumn();
			dataColumn4.DataType = typeof(string);
			dataColumn4.ColumnName = "Delete";
			dataTable.Columns.Add(dataColumn4);
			DataColumn dataColumn5 = new DataColumn();
			dataColumn5.DataType = typeof(int);
			dataColumn5.ColumnName = "TransactionDetailID";
			dataTable.Columns.Add(dataColumn5);
			foreach (DataRow row in dataTable.Rows)
			{
				row["Unit Qty"] = RuntimeHelpers.GetObjectValue(row["Quantity"]);
				row["Pack Qty"] = 0.0;
				row["Factor"] = 1;
				row["Delete"] = "Delete";
				row["TransactionDetailID"] = 0;
			}
			dataTable.Columns["ProductItemId"].SetOrdinal(0);
			dataTable.Columns["BatchNo"].SetOrdinal(1);
			dataTable.Columns["ExpiryDate"].SetOrdinal(2);
			dataTable.Columns["Pack Qty"].SetOrdinal(3);
			dataTable.Columns["Factor"].SetOrdinal(4);
			dataTable.Columns["Unit Qty"].SetOrdinal(5);
			dataTable.Columns["Available Qty"].SetOrdinal(6);
			dataTable.Columns["Quantity"].SetOrdinal(7);
			dataTable.Columns["Delete"].SetOrdinal(8);
			dataTable.Columns["TransactionDetailID"].SetOrdinal(9);
			dataTable.AcceptChanges();
			return dataTable;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private bool isValidBatch(string batchNo, int productItemId, double dispatchQtyInUnits)
	{
		string empty = string.Empty;
		checked
		{
			try
			{
				empty = "select sum(quantity) as qty,convert(nvarchar(12),expirydate) as expirydate, batchNo from tblbatchdetail where batchNo = '" + batchNo.Trim().Replace("'", "''") + "' and productItemId = " + Conversions.ToString(productItemId) + " group by batchno, expirydate order by expirydate ";
				DataTable dataTable = new DALReports().GetDataTable(empty);
				if (dataTable == null)
				{
					return false;
				}
				if (dataTable.Rows.Count == 0)
				{
					return false;
				}
				if (MyProject.Forms.frmPurchaseReturn.dtProductBatchDetail == null)
				{
					createbatchTable();
				}
				DataRow[] array = MyProject.Forms.frmPurchaseReturn.dtProductBatchDetail.Select("ProductItemId = " + Conversions.ToString(productItemId) + " ");
				if (array.Length > 0)
				{
					int num = array.Length - 1;
					int num2 = 0;
					while (true)
					{
						int num3 = num2;
						int num4 = num;
						if (num3 > num4)
						{
							break;
						}
						array[num2].Delete();
						num2++;
					}
				}
				MyProject.Forms.frmPurchaseReturn.dtProductBatchDetail.AcceptChanges();
				DataRow dataRow = MyProject.Forms.frmPurchaseReturn.dtProductBatchDetail.NewRow();
				dataRow["ProductItemId"] = productItemId;
				dataRow["BatchNo"] = RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["batchNo"]);
				dataRow["ExpiryDate"] = RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["expirydate"]);
				dataRow["Pack Qty"] = 0;
				dataRow["Factor"] = 1;
				dataRow["Unit Qty"] = dispatchQtyInUnits;
				dataRow["Available Qty"] = RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["qty"]);
				if (Convert.ToDouble(RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["qty"])) > dispatchQtyInUnits)
				{
					dataRow["Quantity"] = dispatchQtyInUnits;
				}
				else
				{
					dataRow["Quantity"] = RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["qty"]);
				}
				dataRow["Delete"] = "Delete";
				dataRow["TransactionDetailID"] = 0;
				MyProject.Forms.frmPurchaseReturn.dtProductBatchDetail.Rows.Add(dataRow);
				MyProject.Forms.frmPurchaseReturn.dtProductBatchDetail.AcceptChanges();
				return true;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
		}
	}

	private void createbatchTable()
	{
		try
		{
			DataTable dataTable = new DataTable();
			DataColumn dataColumn = new DataColumn();
			dataColumn.DataType = typeof(int);
			dataColumn.ColumnName = "ProductItemId";
			dataTable.Columns.Add(dataColumn);
			DataColumn dataColumn2 = new DataColumn();
			dataColumn2.DataType = typeof(string);
			dataColumn2.ColumnName = "BatchNo";
			dataTable.Columns.Add(dataColumn2);
			DataColumn dataColumn3 = new DataColumn();
			dataColumn3.DataType = typeof(string);
			dataColumn3.ColumnName = "ExpiryDate";
			dataTable.Columns.Add(dataColumn3);
			DataColumn dataColumn4 = new DataColumn();
			dataColumn4.DataType = typeof(double);
			dataColumn4.ColumnName = "Pack Qty";
			dataTable.Columns.Add(dataColumn4);
			DataColumn dataColumn5 = new DataColumn();
			dataColumn5.DataType = typeof(double);
			dataColumn5.ColumnName = "Factor";
			dataTable.Columns.Add(dataColumn5);
			DataColumn dataColumn6 = new DataColumn();
			dataColumn6.DataType = typeof(double);
			dataColumn6.ColumnName = "Unit Qty";
			dataTable.Columns.Add(dataColumn6);
			DataColumn dataColumn7 = new DataColumn();
			dataColumn7.DataType = typeof(double);
			dataColumn7.ColumnName = "Available Qty";
			dataTable.Columns.Add(dataColumn7);
			DataColumn dataColumn8 = new DataColumn();
			dataColumn8.DataType = typeof(double);
			dataColumn8.ColumnName = "Quantity";
			dataTable.Columns.Add(dataColumn8);
			DataColumn dataColumn9 = new DataColumn();
			dataColumn9.DataType = typeof(string);
			dataColumn9.ColumnName = "Delete";
			dataTable.Columns.Add(dataColumn9);
			DataColumn dataColumn10 = new DataColumn();
			dataColumn10.DataType = typeof(int);
			dataColumn10.ColumnName = "TransactionDetailID";
			dataTable.Columns.Add(dataColumn10);
			MyProject.Forms.frmPurchaseReturn.dtProductBatchDetail = dataTable;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void txtDispatchedProducts_Load(object sender, EventArgs e)
	{
	}

	private void grdDispatchReceipt_FormattingRow(object sender, RowLoadEventArgs e)
	{
	}

	private void cmdShowLogisticDetail_Click(object sender, EventArgs e)
	{
		if (optDispatchFilter.Checked)
		{
			grpLogisticDetail.Enabled = true;
			string left = global::Utility.Utility.GetSystemConfigurationValue("STRLogisticsRequirement").ToString();
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "After Dispatch", TextCompare: false) == 0)
			{
				UpdateInfo.Visible = true;
			}
			else
			{
				UpdateInfo.Visible = false;
			}
		}
		else if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetValue(21).ToString(), "Close", TextCompare: false) == 0) & (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1) & (mobjControlList["LogisticsInfoEditing"] != null))
		{
			UpdateInfo.Visible = true;
			grpLogisticDetail.Enabled = true;
			ddlLogisticPartner.Enabled = true;
		}
		else
		{
			grpLogisticDetail.Enabled = false;
		}
		if (grpLogisticDetail.Visible)
		{
			grpLogisticDetail.Visible = false;
			return;
		}
		grpLogisticDetail.Visible = true;
		grpLogisticDetail.BringToFront();
	}

	private void FillLogisticPartner()
	{
		ddlLogisticPartner.Visible = false;
		lblLogistic.Visible = false;
		grpLogisticDetail.Visible = false;
		cmdShowLogisticDetail.Visible = false;
		string left = global::Utility.Utility.GetSystemConfigurationValue("STRLogisticsRequirement").ToString();
		if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "Before Dispatch", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "After Dispatch", TextCompare: false) == 0))
		{
			ddlLogisticPartner.Visible = true;
			lblLogistic.Visible = true;
			cmdShowLogisticDetail.Visible = true;
			string strSql = "Select LogisticPartnerID, CompanyName from tblLogisticPartner where EndDate is null order by CompanyName";
			DataTable dataTable = new DALReports().GetDataTable(strSql);
			ddlLogisticPartner.ValueMember = "LogisticPartnerID";
			ddlLogisticPartner.DisplayMember = "CompanyName";
			ddlLogisticPartner.DataSource = dataTable;
			DataRow dataRow = dataTable.NewRow();
			dataRow["CompanyName"] = ModUtlVariables.gstrComboZeroIndexString;
			dataRow["LogisticPartnerID"] = 0;
			dataTable.Rows.InsertAt(dataRow, 0);
			dataTable = null;
			ddlLogisticPartner.SelectedIndex = 0;
			strSql = "Select LogisticPartnerID , ConsignmentNo,DriverName,VehicleNumber,NoOfBoxes,WeightofShipment, GatePassNumber from tblSTRS where str_id  = " + grdAllRecords.GetValue(0).ToString() + "";
			DataRow dataRow2 = new DALReports().ReturnDataRow(strSql);
			if (dataRow2 != null)
			{
				txtConsignmentNo.Text = dataRow2["ConsignmentNo"].ToString();
				txtBoxes.Text = dataRow2["NoOfBoxes"].ToString();
				txtVehicleNo.Text = dataRow2["VehicleNumber"].ToString();
				txtDriverName.Text = dataRow2["DriverName"].ToString();
				txtWeight.Text = dataRow2["WeightofShipment"].ToString();
				txtGatePass.Text = dataRow2["GatePassNumber"].ToString();
				ddlLogisticPartner.SelectedValue = Conversion.Val(dataRow2["LogisticPartnerID"].ToString());
			}
			else
			{
				txtConsignmentNo.Text = "";
				txtBoxes.Text = "";
				txtVehicleNo.Text = "";
				txtDriverName.Text = "";
				txtWeight.Text = "";
				txtGatePass.Text = "";
			}
		}
		if (optDispatchFilter.Checked)
		{
			ddlLogisticPartner.Enabled = true;
		}
		else
		{
			ddlLogisticPartner.Enabled = false;
		}
		grpLogisticDetail.BackColor = Color.Aqua;
		UpdateInfo.BackColor = Color.DarkTurquoise;
		if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetValue(21).ToString(), "Close", TextCompare: false) == 0) & (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1) & (mobjControlList["LogisticsInfoEditing"] != null))
		{
			UpdateInfo.Visible = true;
			grpLogisticDetail.Enabled = true;
			ddlLogisticPartner.Enabled = true;
		}
	}

	private void ddlLogisticPartner_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(ddlLogisticPartner.SelectedValue, 0, TextCompare: false))
		{
			cmdShowLogisticDetail_Click(null, null);
		}
	}

	private void txtGatePass_KeyPress(object sender, KeyPressEventArgs e)
	{
		e.Handled = !(char.IsDigit(e.KeyChar) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Conversions.ToString(e.KeyChar), "\b", TextCompare: false) == 0));
	}

	private void txtBoxes_KeyPress(object sender, KeyPressEventArgs e)
	{
		e.Handled = !(char.IsDigit(e.KeyChar) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Conversions.ToString(e.KeyChar), "\b", TextCompare: false) == 0));
	}

	private void txtWeight_KeyPress(object sender, KeyPressEventArgs e)
	{
		e.Handled = !(char.IsDigit(e.KeyChar) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Conversions.ToString(e.KeyChar), ".", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Conversions.ToString(e.KeyChar), "\b", TextCompare: false) == 0));
	}

	private void txtWeight_TextChanged(object sender, EventArgs e)
	{
	}

	private void LocationMapping_Click(object sender, EventArgs e)
	{
		ModUtlGlobalFunctions.ApplyStyleSheet(MyProject.Forms.frmLocationMapping, MyProject.Forms.frmLocationMapping.Name);
		MyProject.Forms.frmLocationMapping.ControlBox = true;
		MyProject.Forms.frmLocationMapping.FormBorderStyle = FormBorderStyle.Sizable;
		MyProject.Forms.frmLocationMapping.MaximizeBox = true;
		MyProject.Forms.frmLocationMapping.WindowState = FormWindowState.Maximized;
		DataTable table = (DataTable)grdDispatchReceipt.DataSource;
		object instance = new DataView(table);
		DataTable dataTable = (DataTable)NewLateBinding.LateGet(instance, null, "ToTable", new object[2] { false, "Product_Item_ID" }, null, null, null);
		string text = "";
		checked
		{
			if (dataTable != null)
			{
				int num = dataTable.Rows.Count - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					if (num2 == dataTable.Rows.Count - 1)
					{
						text += dataTable.Rows[num2]["Product_Item_ID"].ToString();
					}
					else
					{
						text += dataTable.Rows[num2]["Product_Item_ID"].ToString();
						text += ",";
					}
					num2++;
				}
				text = "tblproductitem.product_item_id in (" + text + ")";
			}
			DataTable getDataTable = new LocationMappingDal().CriteriaBasedData(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID.ToString(), text);
			if (dtpDispatchDateShow.Enabled)
			{
				MyProject.Forms.frmLocationMapping.GRNDate = dtpDispatchDateShow.Value.Date.ToString("MMM/dd/yyyy");
			}
			else if (dtpReceiveDate.Enabled)
			{
				MyProject.Forms.frmLocationMapping.GRNDate = dtpReceiveDate.Value.Date.ToString("MMM/dd/yyyy");
			}
			MyProject.Forms.frmLocationMapping.GetDataTable = getDataTable;
			MyProject.Forms.frmLocationMapping.GRNFlag = 1;
			MyProject.Forms.frmLocationMapping.GRNNumber = lblSTRNumber.Text;
			MyProject.Forms.frmLocationMapping.Shop_ID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
			MyProject.Forms.frmLocationMapping.Show();
		}
	}

	private void UpdateInfo_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				if (ddlLogisticPartner.SelectedIndex == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage("Please select logistic partner");
					ddlLogisticPartner.Focus();
					return;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtConsignmentNo.Text, "", TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage("Please enter consignment number");
					if (!grpLogisticDetail.Visible)
					{
						cmdShowLogisticDetail_Click(null, null);
					}
					txtConsignmentNo.Focus();
					return;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtDriverName.Text, "", TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage("Please enter driver name");
					if (!grpLogisticDetail.Visible)
					{
						cmdShowLogisticDetail_Click(null, null);
					}
					txtDriverName.Focus();
					return;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtGatePass.Text, "", TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage("Please enter gatepass number");
					if (!grpLogisticDetail.Visible)
					{
						cmdShowLogisticDetail_Click(null, null);
					}
					txtGatePass.Focus();
					return;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtVehicleNo.Text, "", TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage("Please enter vehicle number");
					if (!grpLogisticDetail.Visible)
					{
						cmdShowLogisticDetail_Click(null, null);
					}
					txtVehicleNo.Focus();
					return;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtBoxes.Text, "", TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage("Please enter number of boxes");
					if (!grpLogisticDetail.Visible)
					{
						cmdShowLogisticDetail_Click(null, null);
					}
					txtBoxes.Focus();
					return;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtWeight.Text, "", TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage("Please enter weight of shipment");
					if (!grpLogisticDetail.Visible)
					{
						cmdShowLogisticDetail_Click(null, null);
					}
					txtWeight.Focus();
					return;
				}
				string text = "XXX-###0\r\n";
				text += "XXX-00-###0";
				text += "\r\n";
				text += "XX.XX.##0";
				text += "\r\n";
				text += "XX.##0";
				text += "\r\n";
				text += "XX.###0";
				text += "\r\n";
				text += "XX-XX-##0";
				text += "\r\n";
				text += "XX-##0";
				text += "\r\n";
				text += "XX-###0";
				text += "\r\n";
				text += "XX.##0.X";
				text += "\r\n";
				text += "XX-##0-X";
				int num = ((!(isAlpha(Strings.Mid(txtVehicleNo.Text, 1, 3)) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Mid(txtVehicleNo.Text, 4, 1), "-", TextCompare: false) == 0) & Versioned.IsNumeric(Strings.Mid(txtVehicleNo.Text, 5, Strings.Len(txtVehicleNo.Text) - 1)))) ? 1 : 0);
				num = (((num == 1) & !(isAlpha(Strings.Mid(txtVehicleNo.Text, 1, 3)) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Mid(txtVehicleNo.Text, 4, 1), "-", TextCompare: false) == 0) & Versioned.IsNumeric(Strings.Mid(txtVehicleNo.Text, 5, 1)) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Mid(txtVehicleNo.Text, 7, 1), "-", TextCompare: false) == 0) & Versioned.IsNumeric(Strings.Mid(txtVehicleNo.Text, 8, Strings.Len(txtVehicleNo.Text) - 1)))) ? 1 : 0);
				num = (((num == 1) & !(isAlpha(Strings.Mid(txtVehicleNo.Text, 1, 2)) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Mid(txtVehicleNo.Text, 3, 1), ".", TextCompare: false) == 0) & isAlpha(Strings.Mid(txtVehicleNo.Text, 4, 2)) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Mid(txtVehicleNo.Text, 6, 1), ".", TextCompare: false) == 0) & Versioned.IsNumeric(Strings.Mid(txtVehicleNo.Text, 7, Strings.Len(txtVehicleNo.Text) - 1)))) ? 1 : 0);
				num = (((num == 1) & !(isAlpha(Strings.Mid(txtVehicleNo.Text, 1, 2)) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Mid(txtVehicleNo.Text, 3, 1), ".", TextCompare: false) == 0) & Versioned.IsNumeric(Strings.Mid(txtVehicleNo.Text, 4, Strings.Len(txtVehicleNo.Text) - 1)))) ? 1 : 0);
				num = (((num == 1) & !(isAlpha(Strings.Mid(txtVehicleNo.Text, 1, 2)) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Mid(txtVehicleNo.Text, 3, 1), ".", TextCompare: false) == 0) & Versioned.IsNumeric(Strings.Mid(txtVehicleNo.Text, 4, Strings.Len(txtVehicleNo.Text) - 1)))) ? 1 : 0);
				num = (((num == 1) & !(isAlpha(Strings.Mid(txtVehicleNo.Text, 1, 2)) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Mid(txtVehicleNo.Text, 3, 1), "-", TextCompare: false) == 0) & isAlpha(Strings.Mid(txtVehicleNo.Text, 4, 2)) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Mid(txtVehicleNo.Text, 6, 1), "-", TextCompare: false) == 0) & Versioned.IsNumeric(Strings.Mid(txtVehicleNo.Text, 7, Strings.Len(txtVehicleNo.Text) - 1)))) ? 1 : 0);
				num = (((num == 1) & !(isAlpha(Strings.Mid(txtVehicleNo.Text, 1, 2)) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Mid(txtVehicleNo.Text, 3, 1), "-", TextCompare: false) == 0) & Versioned.IsNumeric(Strings.Mid(txtVehicleNo.Text, 4, Strings.Len(txtVehicleNo.Text) - 1)))) ? 1 : 0);
				num = (((num == 1) & !(isAlpha(Strings.Mid(txtVehicleNo.Text, 1, 2)) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Mid(txtVehicleNo.Text, 3, 1), "-", TextCompare: false) == 0) & Versioned.IsNumeric(Strings.Mid(txtVehicleNo.Text, 4, Strings.Len(txtVehicleNo.Text) - 1)))) ? 1 : 0);
				num = (((num == 1) & !(isAlpha(Strings.Mid(txtVehicleNo.Text, 1, 2)) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Mid(txtVehicleNo.Text, 3, 1), ".", TextCompare: false) == 0) & Versioned.IsNumeric(Strings.Mid(txtVehicleNo.Text, 4, Math.Abs(Strings.InStrRev(txtVehicleNo.Text, ".") - 4))) & (Strings.InStrRev(txtVehicleNo.Text, ".") == 7) & isAlpha(Strings.Right(txtVehicleNo.Text, 1)))) ? 1 : 0);
				num = (((num == 1) & !(isAlpha(Strings.Mid(txtVehicleNo.Text, 1, 2)) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Mid(txtVehicleNo.Text, 3, 1), "-", TextCompare: false) == 0) & Versioned.IsNumeric(Strings.Mid(txtVehicleNo.Text, 4, Math.Abs(Strings.InStrRev(txtVehicleNo.Text, ".") - 1))) & (Strings.InStrRev(txtVehicleNo.Text, "-") == 7) & isAlpha(Strings.Right(txtVehicleNo.Text, 1)))) ? 1 : 0);
				if (num == 1)
				{
					ModUtlGlobalFunctions.ShowValidationMessage("Vehicle number pattern should be: \r\n" + text);
					return;
				}
				UpdateLogisticInfo();
				ModUtlGlobalFunctions.ShowInformationMessage("Logistic information has been updated successfully.");
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
				ProjectData.ClearProjectError();
			}
		}
	}

	private void ReportSTRDispatch(object sender, EventArgs e)
	{
		strbtnControl = "";
		rptSizeCount = 8;
		ToolStripMenuItem toolStripMenuItem = (ToolStripMenuItem)sender;
		string text = "";
		string text2 = "";
		string text3 = "";
		string text4 = "";
		string text5 = "";
		text3 = "     select dispatch_status from tblStrs where str_id = " + grdAllRecords.GetValue(0).ToString() + "";
		DataTable dataTable = new DALReports().GetDataTable(text3);
		if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable.Rows[0][0].ToString().ToUpper(), "AWAITED", TextCompare: false) == 0)
		{
			MessageBox.Show("Please dispatch this STR ", "", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			return;
		}
		text = "  select sum(isnull(dispatch_quantity, 0)) from tblStrItems where str_id = " + grdAllRecords.GetValue(0).ToString() + "";
		DataTable dataTable2 = new DALReports().GetDataTable(text);
		text2 = " select sum(isnull( Quantity,0)) from tblSessionDetail where SessionID in (select SessionID from tblSessionMaster where TransactionID = " + grdAllRecords.GetValue(0).ToString() + " and SessionStatus = 'Merge' )";
		DataTable dataTable3 = new DALReports().GetDataTable(text2);
		if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable3.Rows[0][0])))
		{
			MessageBox.Show("No Value exist in Session", "", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			return;
		}
		if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(dataTable2.Rows[0][0], dataTable3.Rows[0][0], TextCompare: false))
		{
			MessageBox.Show("Quantities are mismatch in str and session, system will print the quntity from session", "", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
		text5 = " select  count(SessionName) from tblSessionMaster where TransactionID = " + grdAllRecords.GetValue(0).ToString() + " and SessionStatus = 'Merge' and strtype = 'D' and sessiontype = 'Process STR'";
		DataTable dataTable4 = new DALReports().GetDataTable(text5);
		TotalCarton = Convert.ToInt32(RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable4.Rows[0][0])), 0, RuntimeHelpers.GetObjectValue(dataTable4.Rows[0][0]))));
		if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(toolStripMenuItem.Name, "BtnSTRDispatchReport", TextCompare: false) == 0)
		{
			text4 = "if exists (select * from dbo.sysobjects where id = object_id(N'[dbo].[vwSTRDispatchRpt]') and OBJECTPROPERTY(id, N'IsView') = 1)  drop view [dbo].[vwSTRDispatchRpt]";
			DALReports dALReports = new DALReports();
			dALReports.ExecuteQuery(text4);
			text4 = "CREATE VIEW vwSTRDispatchRpt AS ";
			text4 += "  select STR.str_id,STR.str_number,STR.str_status, case when STRI.carton_no <> '' then stuff(sm.SessionName,CHARINDEX('~', sm.SessionName),len(sm.SessionName),'') else '' end as SessionName, sd.SessionID ,  ";
			text4 += " case when STRI.carton_no = '' then sum(STRI.dispatch_quantity) else sum(sd.Quantity) end as Quantity, STRI.str_quantity [Issued Qty], format(STR.issue_date, 'dd-MMM-yyyy') as Issue_date, format(STR.dispatch_date, 'dd-MMM-yyyy') AS [Required Date],isnull(format(STR.receive_date, 'dd-MMM-yyyy'), '') AS [Receive Date] ";
			text4 += " , shop.shop_name as DispatchedBy,shop1.shop_name as ReceivedBy, STRI.carton_no, STRI.Product_Item_ID,P.Product_code, P.item_name,tblDefCombinitions.field_name CombName, tblDefSizes.field_name SizeName, tblDefSizes.field_code SizeCode,STR.comments, ";
			text4 += "case when tbldeflineitems.IsAssortmentEnabled = 0 then P.Product_code else P.Product_code+'-'+tblDefSizes.field_code+'-'+tblDefCombinitions.field_code  end as SKUCode,";
			text4 = ((!optCostShow.Checked) ? (text4 + " tblDefCombinitions.field_code CombCode, STRI.product_price, case when STRI.carton_no = '' then  STRI.product_price * sum(STRI.dispatch_quantity)  else  STRI.product_price * sum(sd.Quantity) end as Value") : (text4 + " tblDefCombinitions.field_code CombCode, sd.CostPrice as product_price, case when STRI.carton_no = '' then  sd.CostPrice * sum(STRI.dispatch_quantity)  else  sd.CostPrice * sum(sd.Quantity) end as Value"));
			if (optBoth.Checked)
			{
				text4 += " ,P.item_name + '     ' + p.Product_code as Item";
			}
			else if (optProductName.Checked)
			{
				text4 += " ,P.item_name as Item";
			}
			else if (optProductCode.Checked)
			{
				text4 += " ,P.Product_code as Item";
			}
			text4 += " from tblSessionMaster sm inner join tblSessionDetail sd on sm.SessionID = sd.SessionID and sm.ShopID = sd.ShopID left outer Join tblstrs STR on  STR.str_ID = sm.transactionid  ";
			text4 += " and STR.dispatch_shop_id = sm.shopid ";
			text4 += " inner join tblStrItems STRI on STRI.str_id =  STR.str_ID and STRI.Dispatch_Shop_ID = sm.ShopID and sd.ProductItemID = STRI.Product_Item_ID inner join tblDefShops shop on shop.shop_id = STR.dispatch_shop_id ";
			text4 += " inner join tblDefShops shop1 on shop1.shop_id = STR.receive_shop_id inner join tblProductItem PI on PI.Product_Item_ID = STRI.Product_Item_ID  inner join tblDefProducts P on p.product_id = PI.Product_ID ";
			text4 += " inner join tblDefCombinitions  on tblDefCombinitions.combinition_id = PI.Combinition_id inner join tblDefSizes on tblDefSizes.size_id = PI.Size_ID inner join tbldeflineitems on tbldeflineitems.line_item_id = p.line_item_id ";
			text4 = text4 + " Where sm.sessiontype = 'Process STR' and sm.strtype = 'D' and sm.sessionstatus = 'Merge' and STR.str_id = " + grdAllRecords.GetValue(0).ToString() + "";
			text4 += " group by p.Product_code, STR.str_id, STR.str_number, STR.str_status,STRI.carton_no,sm.SessionName,sd.SessionID, STRI.str_quantity , STR.issue_date, STR.dispatch_date, STR.receive_date, shop.shop_name, shop1.shop_name, STRI.Product_Item_ID,";
			text4 += " P.item_name, tblDefCombinitions.field_name, tblDefSizes.field_name, tblDefSizes.field_code, STR.comments,tbldeflineitems.IsAssortmentEnabled, sd.Quantity,tblDefCombinitions.field_code, STRI.product_price, STRI.dispatch_quantity ";
			dALReports.ExecuteQuery(text4);
		}
		strbtnControl = toolStripMenuItem.Name;
		FunAddReportPramaters();
		rptViewer rptViewer2 = new rptViewer();
		rptViewer2.Text = Text;
		rptViewer2.Show();
	}

	private void btnSTRDisc_Rack_Click(object sender, EventArgs e)
	{
		Print_Discount_WithRack(IsDiscountedPrice: true);
		Hashtable hashtable = new Hashtable();
		hashtable.Add("Cartons", "");
		hashtable.Add("blnEnablePointInQty", Conversion.Val(global::Utility.Utility.gintQtyRound));
		hashtable.Add("blnEnablePointInValue", Conversion.Val(global::Utility.Utility.gintAmountRound));
		hashtable.Add("ReportPath", "\\Inventory Reports\\crptStDiscount_Rack.rpt");
		hashtable.Add("PrintRights", "True");
		hashtable.Add("ExportRights", "True");
		global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.SetReportParametersList, hashtable);
		rptViewer rptViewer2 = new rptViewer();
		rptViewer2.Text = Text;
		rptViewer2.Show();
	}

	private void Print_Discount_WithRack(bool IsDiscountedPrice)
	{
		try
		{
			string text = "";
			DALReports dALReports = new DALReports();
			DateTime dateTime = Conversions.ToDate("1900-01-01");
			int num = default(int);
			if (IsDiscountedPrice)
			{
				string strSql = "select top 1 receive_shop_id,  issue_date from tblstrs where str_id = " + grdAllRecords.GetValue(0).ToString() + " ";
				DataTable dataTable = new DAL.DALReports().GetDataTable(strSql);
				if (dataTable != null && dataTable.Rows.Count > 0)
				{
					num = Conversions.ToInteger(dataTable.Rows[0]["receive_shop_id"].ToString());
					dateTime = Conversions.ToDate(dataTable.Rows[0]["issue_date"].ToString());
				}
			}
			string text2 = "SELECT  TOP 100 PERCENT   tblStrs.str_number , tblStrs.str_status, TblSecurityUser3.User_name AS IssuedBy, TblSecurityUser1.User_name AS DispatchedBy, TblSecurityUser2.User_name AS ReceivedBy,";
			text2 += " tblStrs.issue_date, tblStrs.str_mode,  tblStrs.dispatch_date, tblDefShops.shop_name AS DispatchShop, tblStrs.dispatch_status,";
			text2 += "tblStrs.receive_date,  tblDefShops1.shop_name AS ReceiveShop,tblStrItems.Product_Item_ID, tblDefShops2.shop_code As RecvShopCode ,";
			text2 += "tblDefShops.shop_code As DispatchShopCode ,  tblStrs.receive_status, tblStrs.delivery_media, tblStrs.Dispatch_Delivery_Media, ";
			text2 += " case when (case when (tblStrs.Ref_No = '' or tblStrs.Ref_No = '0' or tblStrs.Ref_No is null) then   Convert(nvarchar(50),tblstrs.Str_Request_ID) else tblStrs.Ref_No end) = '0' then  '' else case when   (tblStrs.Ref_No = '' or tblStrs.Ref_No = '0' or tblStrs.Ref_No is null) then Convert(nvarchar(50),tblstrs.Str_Request_ID) else   tblStrs.Ref_No end end AS [Ref No],    tblStrs.comments,";
			text2 += "   tblDefProducts.Product_number , tblDefCombinitions.field_name as CombName , tblDefSizes.field_name as SizeName,   case when (tblStrs.dispatch_Status  = 'Awaited') then tblStrItems.str_quantity else tblStrItems.dispatch_quantity end as STR_Quantity";
			text2 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text2 + " , ", Interaction.IIf(optCostShow.Checked, "ISNULL(tblStrItems.cost_price, 0) ", "tblStrItems.product_price")), ""));
			text2 += " as Rate , udf.discountedprice as Discount ";
			text2 += " ,udf.DiscountCode   ";
			text2 += " ,isnull ( tblProductItem.customerSKUCode, '' ) as AlternateBarCode  , max (rack_name) as Rack  ,";
			text2 += "  cboProductLifeType.field_name as StyleNumber, sh.quantity as WH_Qty ";
			text2 += " FROM         tblStrs LEFT OUTER JOIN     tblProductItem INNER JOIN";
			text2 += "                tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN";
			text2 += "                tblStrItems ON tblProductItem.Product_Item_ID = tblStrItems.Product_Item_ID INNER JOIN";
			text2 += "                tblDefCombinitions ON tblProductItem.Combinition_ID = tblDefCombinitions.combinition_id INNER JOIN";
			text2 += "            tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id ";
			text2 += "           ON tblStrs.str_id = tblStrItems.str_id";
			text2 += " left outer join tbldefshops on tblDefShops.shop_id = tblStrs.dispatch_shop_id  ";
			text2 += " LEFT OUTER JOIN tblDefShops AS tblDefShops1 ON tblStrs.receive_shop_id = tblDefShops1.shop_id  LEFT OUTER JOIN tblDefShops AS tblDefShops2 ON tblStrs.receive_shop_id = tblDefShops2.shop_id  ";
			text2 += " LEFT OUTER JOIN TblSecurityUser AS TblSecurityUser2 ON tblStrs.receive_user_id = TblSecurityUser2.User_id  LEFT OUTER JOIN TblSecurityUser AS TblSecurityUser1 ON tblStrs.dispatch_user_id = TblSecurityUser1.User_id ";
			text2 += " left outer join TblSecurityUser AS TblSecurityUser3 ON TblSecurityUser3.User_id = tblStrs.issue_user_id ";
			text2 += " ";
			text2 += " ";
			text2 = text2 + " left outer join  dbo.[ufnGetDiscountedPrice](" + Conversions.ToString(num) + ",'" + Strings.Format(dateTime, "yyyy-MM-dd") + "') Udf on udf.productitemid = tblStrItems.Product_Item_ID ";
			text2 += " left JOIN tblrackallocation on tblRackAllocation.productitemid = tblProductItem.Product_Item_ID";
			text2 += " left join tbldefracks on tbldefracks.Shop_ID = tblrackallocation.ShopID and tblrackallocation.Rack_id = tbldefracks .Rack_id";
			text2 += " LEFT OUTER JOIN cboProductLifeType ON tblDefProducts.product_life_type = cboProductLifeType.Product_Life_Type_ID";
			text2 += " LEFT OUTER JOIN tblshopproductinventory sh ON sh.shop_id = tblStrItems.dispatch_shop_id and sh.product_item_id = tblStrItems.product_item_id ";
			text2 = text2 + " Where (tblStrs.str_id = " + grdAllRecords.GetValue(0).ToString() + ") ";
			text2 += " group by cboProductLifeType.field_name, tblDefProducts.Product_number, tblStrs.str_number, tblStrItems.Product_Item_ID, tblDefProducts.item_name , tblDefCombinitions.field_name , tblDefSizes.field_code , tblStrs.dispatch_status ,tblStrItems.dispatch_quantity  ";
			text2 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text2 + " , ", Interaction.IIf(optCostShow.Checked, "ISNULL(tblStrItems.cost_price, 0) ", "tblStrItems.product_price")), ""));
			text2 += ",udf.discountedprice , udf.DiscountCode ,tblProductItem.customerSKUCode, tblStrItems.str_quantity, tblDefSizes.field_name, sh.quantity ";
			text2 += " ,tblStrs.str_Status, TblSecurityUser1.User_name, TblSecurityUser2.User_name, TblSecurityUser3.User_name, tblStrs.issue_date,";
			text2 += " tblStrs.str_mode, tblStrs.dispatch_date, tbldefshops.shop_name, tblStrs.receive_date, tblDefShops1.shop_name, tblDefShops2.shop_name,";
			text2 += " tblDefShops.shop_code, tblDefShops1.shop_code, tblDefShops2.shop_code, tblStrs.receive_status, tblStrs.delivery_media,";
			text2 += " tblStrs.Dispatch_Delivery_Media, tblStrs.Ref_No, tblStrs.Str_Request_ID, tblStrs.comments";
			text2 += "  ORDER BY tblDefProducts.Product_number, tblDefCombinitions.field_name, tblDefSizes.field_name";
			text = "if exists (select * from dbo.sysobjects where id = object_id(N'[dbo].[vwStrDiscRack]') and OBJECTPROPERTY(id, N'IsView') = 1)  drop view [dbo].[vwStrDiscRack]";
			dALReports.ExecuteQuery(text);
			string strSql2 = "CREATE VIEW vwStrDiscRack AS " + text2;
			dALReports.ExecuteQuery(strSql2);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message.ToString());
			ProjectData.ClearProjectError();
		}
	}

	private void btnSTRPickList_Click(object sender, EventArgs e)
	{
		PrintPickList();
		Hashtable hashtable = new Hashtable();
		hashtable.Add("Cartons", "");
		hashtable.Add("blnEnablePointInQty", Conversion.Val(global::Utility.Utility.gintQtyRound));
		hashtable.Add("blnEnablePointInValue", Conversion.Val(global::Utility.Utility.gintAmountRound));
		hashtable.Add("ReportPath", "\\Inventory Reports\\crptStrPickList.rpt");
		hashtable.Add("PrintRights", "True");
		hashtable.Add("ExportRights", "True");
		global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.SetReportParametersList, hashtable);
		rptViewer rptViewer2 = new rptViewer();
		rptViewer2.Text = Text;
		rptViewer2.Show();
	}

	private void PrintPickList()
	{
		try
		{
			string text = "";
			DALReports dALReports = new DALReports();
			DateTime dateTime = Conversions.ToDate("1900-01-01");
			string strSql = "select top 1 receive_shop_id,  issue_date from tblstrs where str_id = " + grdAllRecords.GetValue(0).ToString() + "";
			DataTable dataTable = new DAL.DALReports().GetDataTable(strSql);
			int num = default(int);
			if (dataTable != null && dataTable.Rows.Count > 0)
			{
				num = Conversions.ToInteger(dataTable.Rows[0]["receive_shop_id"].ToString());
				dateTime = Conversions.ToDate(dataTable.Rows[0]["issue_date"].ToString());
			}
			string text2 = "SELECT  TOP 100 PERCENT   tblStrs.str_master_id,tblStrs.str_number , tblStrs.str_status, TblSecurityUser3.User_name AS IssuedBy, TblSecurityUser1.User_name AS DispatchedBy, TblSecurityUser2.User_name AS ReceivedBy,";
			text2 += " tblStrs.issue_date, tblStrs.str_mode,  tblStrs.dispatch_date, tblDefShops.shop_name AS DispatchShop, tblStrs.dispatch_status,";
			text2 += "tblStrs.receive_date,  tblDefShops1.shop_name AS ReceiveShop,tblStrItems.Product_Item_ID, tblDefShops2.shop_code As RecvShopCode ,";
			text2 += "tblDefShops.shop_code As DispatchShopCode ,  tblStrs.receive_status, tblStrs.delivery_media, tblStrs.Dispatch_Delivery_Media, ";
			text2 += " case when (case when (tblStrs.Ref_No = '' or tblStrs.Ref_No = '0' or tblStrs.Ref_No is null) then   Convert(nvarchar(50),tblstrs.Str_Request_ID) else tblStrs.Ref_No end) = '0' then  '' else case when   (tblStrs.Ref_No = '' or tblStrs.Ref_No = '0' or tblStrs.Ref_No is null) then Convert(nvarchar(50),tblstrs.Str_Request_ID) else   tblStrs.Ref_No end end AS [Ref No],    tblStrs.comments,";
			text2 += "   tblDefProducts.Product_number , CASE WHEN (tbldeflineItems.IsAssortmentEnabled = 0) THEN tblDefProducts.Product_number ELSE tblDefProducts.Product_number + '-'+tblDefSizes.field_code + '-'+ tblDefCombinitions.field_code END AS ChildName,tblDefCombinitions.field_name as CombName , tblDefSizes.field_name as SizeName, tbldeflineItems.field_name AS LineItem,tbldefsuppliers.field_name AS Supplier , case when (tblStrs.dispatch_Status  = 'Awaited') then tblStrItems.str_quantity else tblStrItems.dispatch_quantity end as STR_Quantity";
			text2 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text2 + " , ", Interaction.IIf(optCostShow.Checked, "ISNULL(tblStrItems.cost_price, 0) ", "tblStrItems.product_price")), ""));
			text2 += " as Rate , udf.discountedprice as Discount ";
			text2 += " ,udf.DiscountCode ,(1- udf.discountedprice / tblStrItems.product_price)*100 AS [DiscPerc]";
			text2 += " ,isnull ( tblProductItem.customerSKUCode, '' ) as AlternateBarCode  , max (rack_name) as Rack  ,";
			text2 += "  cboProductLifeType.field_name as StyleNumber, sh.quantity as WH_Qty ";
			text2 += " FROM         tblStrs LEFT OUTER JOIN     tblProductItem INNER JOIN";
			text2 += "                tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN";
			text2 += "                tblStrItems ON tblProductItem.Product_Item_ID = tblStrItems.Product_Item_ID INNER JOIN";
			text2 += "                tblDefCombinitions ON tblProductItem.Combinition_ID = tblDefCombinitions.combinition_id INNER JOIN";
			text2 += "            tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id ";
			text2 += "           ON tblStrs.str_id = tblStrItems.str_id INNER JOIN tbldeflineItems ON tbldefProducts.line_item_id = tbldeflineItems.line_item_id LEFT JOIN tbldefsuppliers ON tbldefProducts.supplier_id = tbldefsuppliers.supplier_id";
			text2 += " left outer join tbldefshops on tblDefShops.shop_id = tblStrs.dispatch_shop_id  ";
			text2 += " LEFT OUTER JOIN tblDefShops AS tblDefShops1 ON tblStrs.receive_shop_id = tblDefShops1.shop_id  LEFT OUTER JOIN tblDefShops AS tblDefShops2 ON tblStrs.receive_shop_id = tblDefShops2.shop_id  ";
			text2 += " LEFT OUTER JOIN TblSecurityUser AS TblSecurityUser2 ON tblStrs.receive_user_id = TblSecurityUser2.User_id  LEFT OUTER JOIN TblSecurityUser AS TblSecurityUser1 ON tblStrs.dispatch_user_id = TblSecurityUser1.User_id ";
			text2 += " left outer join TblSecurityUser AS TblSecurityUser3 ON TblSecurityUser3.User_id = tblStrs.issue_user_id ";
			text2 += " ";
			text2 += " ";
			text2 = text2 + " left outer join  dbo.[ufnGetDiscountedPrice](" + Conversions.ToString(num) + ",'" + Strings.Format(dateTime, "yyyy-MM-dd") + "') Udf on udf.productitemid = tblStrItems.Product_Item_ID ";
			text2 += " left JOIN tblrackallocation on tblRackAllocation.productitemid = tblProductItem.Product_Item_ID";
			text2 += " left join tbldefracks on tbldefracks.Shop_ID = tblrackallocation.ShopID and tblrackallocation.Rack_id = tbldefracks .Rack_id";
			text2 += " LEFT OUTER JOIN cboProductLifeType ON tblDefProducts.product_life_type = cboProductLifeType.Product_Life_Type_ID";
			text2 += " LEFT OUTER JOIN tblshopproductinventory sh ON sh.shop_id = tblStrItems.dispatch_shop_id and sh.product_item_id = tblStrItems.product_item_id ";
			text2 = text2 + " Where (tblStrs.str_id = " + grdAllRecords.GetValue(0).ToString() + ") ";
			text2 += " group by cboProductLifeType.field_name, tblDefProducts.Product_number, tblStrs.str_number, tblStrItems.Product_Item_ID, tblDefProducts.item_name , tblDefCombinitions.field_name , tblDefSizes.field_code , tblStrs.dispatch_status ,tblStrItems.dispatch_quantity ,tblStrItems.cost_price,tblStrItems.product_price, udf.discountedprice , udf.DiscountCode ,tblProductItem.customerSKUCode, tblStrItems.str_quantity, tblDefSizes.field_name, sh.quantity ";
			text2 += " ,tblStrs.str_Status, TblSecurityUser1.User_name, TblSecurityUser2.User_name, TblSecurityUser3.User_name, tblStrs.issue_date,";
			text2 += " tblStrs.str_mode, tblStrs.dispatch_date, tbldefshops.shop_name, tblStrs.receive_date, tblDefShops1.shop_name, tblDefShops2.shop_name,";
			text2 += " tblDefShops.shop_code, tblDefShops1.shop_code, tblDefShops2.shop_code, tblStrs.receive_status, tblStrs.delivery_media,";
			text2 += " tblStrs.Dispatch_Delivery_Media, tblStrs.Ref_No, tblStrs.Str_Request_ID, tblStrs.comments, tblDefProducts.line_item_id,tbldeflineItems.IsAssortmentEnabled ,tbldeflineItems.field_name,tbldefsuppliers.field_name,tblDefCombinitions.field_code,tblDefSizes.field_code,tblStrs.str_master_id";
			text2 += "  ORDER BY tblDefProducts.Product_number, tblDefCombinitions.field_name, tblDefSizes.field_name";
			text = "if exists (select * from dbo.sysobjects where id = object_id(N'[dbo].[vwStrPickList]') and OBJECTPROPERTY(id, N'IsView') = 1)  drop view [dbo].[vwStrPickList]";
			dALReports.ExecuteQuery(text);
			string strSql2 = "CREATE VIEW vwStrPickList AS " + text2;
			dALReports.ExecuteQuery(strSql2);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message.ToString());
			ProjectData.ClearProjectError();
		}
	}
}
