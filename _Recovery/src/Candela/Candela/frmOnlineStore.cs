using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmOnlineStore : Form
{
	public enum GridColumns
	{
		ProductName,
		ProductCode,
		OnlineProductId,
		OnlineVariantId,
		ShopifyInventoryItemId
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct VB_0024StateMachine_4_do_validation : IAsyncStateMachine
	{
		internal TaskAwaiter<HttpResponseMessage> _0024awaiter_0;

		internal TaskAwaiter<string> _0024awaiter_1;

		internal AsyncVoidMethodBuilder _0024Builder;

		internal object _0024Stack;

		internal int _0024State;

		internal EventArgs _0024VB_0024Local_e;

		internal object _0024VB_0024Local_sender;

		internal frmOnlineStore _0024VB_0024Me;

		internal string _0024VB_0024ResumableLocal_BaseURL_00241;

		internal HttpClient _0024VB_0024ResumableLocal_client_00241;

		internal object _0024VB_0024ResumableLocal_content_00241;

		internal HttpClient _0024VB_0024ResumableLocal_httpClient_00241;

		internal HttpRequestMessage _0024VB_0024ResumableLocal_request_00241;

		internal HttpResponseMessage _0024VB_0024ResumableLocal_response_00241;

		internal string _0024VB_0024ResumableLocal_responseContent_00241;

		internal string _0024VB_0024ResumableLocal_StoreId_00241;

		internal string _0024VB_0024ResumableLocal_TokenKey_00241;

		internal string _0024VB_0024ResumableLocal_URL_00241;

		[CompilerGenerated]
		internal void MoveNext()
		{
			bool flag = true;
			try
			{
				switch (_0024State)
				{
				default:
					ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
					_0024VB_0024ResumableLocal_BaseURL_00241 = _0024VB_0024Me.txtOnlineStoreBaseURL.Text;
					_0024VB_0024ResumableLocal_httpClient_00241 = new HttpClient();
					_0024VB_0024ResumableLocal_URL_00241 = _0024VB_0024ResumableLocal_BaseURL_00241.TrimEnd() + "tables/product/bulk";
					_0024VB_0024ResumableLocal_TokenKey_00241 = _0024VB_0024Me.txtOnlineStoreBearerToken.Text;
					_0024VB_0024ResumableLocal_StoreId_00241 = _0024VB_0024Me.txtOnlineStoreId.Text;
					if (!(string.IsNullOrEmpty(_0024VB_0024ResumableLocal_StoreId_00241) | string.IsNullOrEmpty(_0024VB_0024ResumableLocal_TokenKey_00241)))
					{
						_0024VB_0024ResumableLocal_client_00241 = new HttpClient();
						break;
					}
					ModUtlGlobalFunctions.ShowErrorMessage("Please Enter StoreId and Bearer Token Value");
					goto end_IL_0003;
				case 0:
				case 1:
					break;
				}
				try
				{
					switch (_0024State)
					{
					default:
						_0024VB_0024ResumableLocal_request_00241 = new HttpRequestMessage(HttpMethod.Put, _0024VB_0024ResumableLocal_URL_00241);
						_0024VB_0024ResumableLocal_request_00241.Headers.Add("storeid", _0024VB_0024ResumableLocal_StoreId_00241);
						_0024VB_0024ResumableLocal_request_00241.Headers.Add("authorization", _0024VB_0024ResumableLocal_TokenKey_00241);
						_0024VB_0024ResumableLocal_content_00241 = new StringContent("", null, "application/json");
						_0024VB_0024ResumableLocal_request_00241.Content = (HttpContent)_0024VB_0024ResumableLocal_content_00241;
						break;
					case 0:
					case 1:
						break;
					}
					try
					{
						HttpResponseMessage result;
						TaskAwaiter<HttpResponseMessage> awaiter2;
						HttpResponseMessage httpResponseMessage;
						TaskAwaiter<string> awaiter;
						switch (_0024State)
						{
						default:
							awaiter2 = _0024VB_0024ResumableLocal_httpClient_00241.SendAsync(_0024VB_0024ResumableLocal_request_00241).GetAwaiter();
							if (!awaiter2.IsCompleted)
							{
								_0024State = 0;
								_0024awaiter_0 = awaiter2;
								_0024Builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
								flag = false;
								return;
							}
							goto IL_01c9;
						case 0:
							_0024State = -1;
							awaiter2 = _0024awaiter_0;
							goto IL_01c9;
						case 1:
							{
								_0024State = -1;
								awaiter = _0024awaiter_1;
								break;
							}
							IL_01c9:
							result = awaiter2.GetResult();
							awaiter2 = default(TaskAwaiter<HttpResponseMessage>);
							httpResponseMessage = result;
							_0024VB_0024ResumableLocal_response_00241 = httpResponseMessage;
							awaiter = _0024VB_0024ResumableLocal_response_00241.Content.ReadAsStringAsync().GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								_0024State = 1;
								_0024awaiter_1 = awaiter;
								_0024Builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								flag = false;
								return;
							}
							break;
						}
						string result2 = awaiter.GetResult();
						awaiter = default(TaskAwaiter<string>);
						string text = result2;
						_0024VB_0024ResumableLocal_responseContent_00241 = text;
						if (_0024VB_0024ResumableLocal_response_00241.IsSuccessStatusCode)
						{
							ModUtlGlobalFunctions.ShowInformationMessage("Connection Established");
						}
						else if ((_0024VB_0024ResumableLocal_response_00241.StatusCode == HttpStatusCode.BadRequest && _0024VB_0024ResumableLocal_responseContent_00241.Contains("must be an array")) ? true : false)
						{
							ModUtlGlobalFunctions.ShowInformationMessage("Connection Established");
						}
						else if (_0024VB_0024ResumableLocal_response_00241.StatusCode == HttpStatusCode.NotFound)
						{
							ModUtlGlobalFunctions.ShowErrorMessage("Not Found: Incorrect URL");
						}
						else if ((_0024VB_0024ResumableLocal_response_00241.StatusCode == HttpStatusCode.InternalServerError && _0024VB_0024ResumableLocal_responseContent_00241.Contains("internal server error")) ? true : false)
						{
							ModUtlGlobalFunctions.ShowErrorMessage("Incorrect Store ID");
						}
						else if ((_0024VB_0024ResumableLocal_response_00241.StatusCode == HttpStatusCode.Unauthorized && _0024VB_0024ResumableLocal_responseContent_00241.Contains("Missing authentication")) ? true : false)
						{
							ModUtlGlobalFunctions.ShowErrorMessage("Please Enter StoreId and Bearer Token key value");
						}
						else if (_0024VB_0024ResumableLocal_response_00241.StatusCode == HttpStatusCode.Unauthorized || (_0024VB_0024ResumableLocal_responseContent_00241.Contains("bad token") ? true : false))
						{
							ModUtlGlobalFunctions.ShowErrorMessage("Incorrect Bearer Token Key Value");
						}
						else
						{
							ModUtlGlobalFunctions.ShowErrorMessage("Connection failed");
						}
					}
					catch (HttpRequestException ex)
					{
						ProjectData.SetProjectError(ex);
						HttpRequestException ex2 = ex;
						ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message + ": Invalid URL");
						ProjectData.ClearProjectError();
					}
				}
				finally
				{
					if (flag && _0024VB_0024ResumableLocal_client_00241 != null)
					{
						((IDisposable)_0024VB_0024ResumableLocal_client_00241).Dispose();
					}
				}
				end_IL_0003:;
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

	[AccessedThroughProperty("txtOnlineStoreInventoryEndPoint")]
	private TextBox _txtOnlineStoreInventoryEndPoint;

	[AccessedThroughProperty("txtOnlineStorePriceEndPoint")]
	private TextBox _txtOnlineStorePriceEndPoint;

	[AccessedThroughProperty("SyncItemGroupBox")]
	private GroupBox _SyncItemGroupBox;

	[AccessedThroughProperty("lblOnlineStoreInventoryEndPoint")]
	private Label _lblOnlineStoreInventoryEndPoint;

	[AccessedThroughProperty("lblOnlineStorePriceEndPoint")]
	private Label _lblOnlineStorePriceEndPoint;

	[AccessedThroughProperty("btnThirdStep")]
	private Button _btnThirdStep;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("btnItemSyncHelp")]
	private Button _btnItemSyncHelp;

	[AccessedThroughProperty("pbProductSync")]
	private ProgressBar _pbProductSync;

	[AccessedThroughProperty("lblCount")]
	private Label _lblCount;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("lblTitle")]
	private Label _lblTitle;

	[AccessedThroughProperty("TabControl1")]
	private TabControl _TabControl1;

	[AccessedThroughProperty("SetupTab")]
	private TabPage _SetupTab;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("lblOnlineStoreBaseURL")]
	private Label _lblOnlineStoreBaseURL;

	[AccessedThroughProperty("txtOnlineStoreBaseURL")]
	private TextBox _txtOnlineStoreBaseURL;

	[AccessedThroughProperty("btnCancel")]
	private Button _btnCancel;

	[AccessedThroughProperty("btnDelete")]
	private Button _btnDelete;

	[AccessedThroughProperty("btnUpdate")]
	private Button _btnUpdate;

	[AccessedThroughProperty("btnSave")]
	private Button _btnSave;

	[AccessedThroughProperty("btnNew")]
	private Button _btnNew;

	[AccessedThroughProperty("OnlineProductInformationTab")]
	private TabPage _OnlineProductInformationTab;

	[AccessedThroughProperty("grdWebItem")]
	private GridEX _grdWebItem;

	[AccessedThroughProperty("btnGenerateGrid")]
	private Button _btnGenerateGrid;

	[AccessedThroughProperty("UiCtrlGridBar2")]
	private uiCtrlGridBar _UiCtrlGridBar2;

	[AccessedThroughProperty("GroupBoxForMultiShop")]
	private GroupBox _GroupBoxForMultiShop;

	[AccessedThroughProperty("lstShopInfo")]
	private uiListControl _lstShopInfo;

	[AccessedThroughProperty("lblLastSyncTime")]
	private Label _lblLastSyncTime;

	[AccessedThroughProperty("chkOnlineStoreIntegration")]
	private CheckBox _chkOnlineStoreIntegration;

	[AccessedThroughProperty("lblOnlineStoreProductEndPoint")]
	private Label _lblOnlineStoreProductEndPoint;

	[AccessedThroughProperty("txtOnlineStoreProductEndPoint")]
	private TextBox _txtOnlineStoreProductEndPoint;

	[AccessedThroughProperty("lblOnlineStoreBearerToken")]
	private Label _lblOnlineStoreBearerToken;

	[AccessedThroughProperty("txtOnlineStoreBearerToken")]
	private TextBox _txtOnlineStoreBearerToken;

	[AccessedThroughProperty("lblOnlineStoreId")]
	private Label _lblOnlineStoreId;

	[AccessedThroughProperty("txtOnlineStoreId")]
	private TextBox _txtOnlineStoreId;

	[AccessedThroughProperty("txtOnlineStorePaginationRows")]
	private TextBox _txtOnlineStorePaginationRows;

	[AccessedThroughProperty("lblBatchSyncForSyncing")]
	private Label _lblBatchSyncForSyncing;

	[AccessedThroughProperty("txtOnlineStoreLastSyncTime")]
	private TextBox _txtOnlineStoreLastSyncTime;

	[AccessedThroughProperty("lblOnlineStoreLastsyncTime")]
	private Label _lblOnlineStoreLastsyncTime;

	[AccessedThroughProperty("txtOnlineStoreTimerValue")]
	private TextBox _txtOnlineStoreTimerValue;

	[AccessedThroughProperty("lblOnlineStoreTimerValue")]
	private Label _lblOnlineStoreTimerValue;

	[AccessedThroughProperty("lblOnlineStoreInitialDataSyned")]
	private Button _lblOnlineStoreInitialDataSyned;

	[AccessedThroughProperty("validateAPI")]
	private Button _validateAPI;

	private NameValueCollection mobjControlList;

	private SystemConfigurationDAL ObjDal;

	private ProductDAL productDal;

	private int TotalIterations;

	private int IterationCompleted;

	private int TotalProductCount;

	private int BatchSize;

	private string BaseURL;

	private object IterationNo;

	private List<OnlineProductAttributeMapping> SavedAttributeMapping;

	private string OnlineStoreInitialDataSynced_Status;

	private ToolTip toolTip1;

	internal virtual TextBox txtOnlineStoreInventoryEndPoint
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtOnlineStoreInventoryEndPoint;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtOnlineStoreInventoryEndPoint = value;
		}
	}

	internal virtual TextBox txtOnlineStorePriceEndPoint
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtOnlineStorePriceEndPoint;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtOnlineStorePriceEndPoint = value;
		}
	}

	internal virtual GroupBox SyncItemGroupBox
	{
		[DebuggerNonUserCode]
		get
		{
			return _SyncItemGroupBox;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_SyncItemGroupBox = value;
		}
	}

	internal virtual Label lblOnlineStoreInventoryEndPoint
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblOnlineStoreInventoryEndPoint;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblOnlineStoreInventoryEndPoint = value;
		}
	}

	internal virtual Label lblOnlineStorePriceEndPoint
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblOnlineStorePriceEndPoint;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblOnlineStorePriceEndPoint = value;
		}
	}

	internal virtual Button btnThirdStep
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnThirdStep;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_btnThirdStep = value;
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

	internal virtual Button btnItemSyncHelp
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnItemSyncHelp;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_btnItemSyncHelp = value;
		}
	}

	internal virtual ProgressBar pbProductSync
	{
		[DebuggerNonUserCode]
		get
		{
			return _pbProductSync;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_pbProductSync = value;
		}
	}

	internal virtual Label lblCount
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblCount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblCount = value;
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
			EventHandler value2 = btnExit_Click;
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

	internal virtual Label lblTitle
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblTitle;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblTitle = value;
		}
	}

	internal virtual TabControl TabControl1
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabControl1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = TabControl1_Click;
			if (_TabControl1 != null)
			{
				_TabControl1.Click -= value2;
			}
			_TabControl1 = value;
			if (_TabControl1 != null)
			{
				_TabControl1.Click += value2;
			}
		}
	}

	internal virtual TabPage SetupTab
	{
		[DebuggerNonUserCode]
		get
		{
			return _SetupTab;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_SetupTab = value;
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

	internal virtual Label lblOnlineStoreBaseURL
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblOnlineStoreBaseURL;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblOnlineStoreBaseURL = value;
		}
	}

	internal virtual TextBox txtOnlineStoreBaseURL
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtOnlineStoreBaseURL;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtOnlineStoreBaseURL = value;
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
			_btnCancel = value;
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
			_btnDelete = value;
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
			EventHandler value2 = btnUpdate_Click;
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
			_btnSave = value;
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
			_btnNew = value;
		}
	}

	internal virtual TabPage OnlineProductInformationTab
	{
		[DebuggerNonUserCode]
		get
		{
			return _OnlineProductInformationTab;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_OnlineProductInformationTab = value;
		}
	}

	internal virtual GridEX grdWebItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdWebItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grdWebItem = value;
		}
	}

	internal virtual Button btnGenerateGrid
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnGenerateGrid;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_btnGenerateGrid = value;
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

	internal virtual GroupBox GroupBoxForMultiShop
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBoxForMultiShop;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBoxForMultiShop = value;
		}
	}

	internal virtual uiListControl lstShopInfo
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstShopInfo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lstShopInfo = value;
		}
	}

	internal virtual Label lblLastSyncTime
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblLastSyncTime;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblLastSyncTime = value;
		}
	}

	internal virtual CheckBox chkOnlineStoreIntegration
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkOnlineStoreIntegration;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = OnlineStoreIntegration_CheckedChanged;
			if (_chkOnlineStoreIntegration != null)
			{
				_chkOnlineStoreIntegration.CheckedChanged -= value2;
			}
			_chkOnlineStoreIntegration = value;
			if (_chkOnlineStoreIntegration != null)
			{
				_chkOnlineStoreIntegration.CheckedChanged += value2;
			}
		}
	}

	internal virtual Label lblOnlineStoreProductEndPoint
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblOnlineStoreProductEndPoint;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblOnlineStoreProductEndPoint = value;
		}
	}

	internal virtual TextBox txtOnlineStoreProductEndPoint
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtOnlineStoreProductEndPoint;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtOnlineStoreProductEndPoint = value;
		}
	}

	internal virtual Label lblOnlineStoreBearerToken
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblOnlineStoreBearerToken;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblOnlineStoreBearerToken = value;
		}
	}

	internal virtual TextBox txtOnlineStoreBearerToken
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtOnlineStoreBearerToken;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtOnlineStoreBearerToken = value;
		}
	}

	internal virtual Label lblOnlineStoreId
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblOnlineStoreId;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblOnlineStoreId = value;
		}
	}

	internal virtual TextBox txtOnlineStoreId
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtOnlineStoreId;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtOnlineStoreId = value;
		}
	}

	internal virtual TextBox txtOnlineStorePaginationRows
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtOnlineStorePaginationRows;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtOnlineStorePaginationRows_TextChanged;
			KeyPressEventHandler value3 = txtOnlineStorePaginationRows_KeyPress;
			if (_txtOnlineStorePaginationRows != null)
			{
				_txtOnlineStorePaginationRows.TextChanged -= value2;
				_txtOnlineStorePaginationRows.KeyPress -= value3;
			}
			_txtOnlineStorePaginationRows = value;
			if (_txtOnlineStorePaginationRows != null)
			{
				_txtOnlineStorePaginationRows.TextChanged += value2;
				_txtOnlineStorePaginationRows.KeyPress += value3;
			}
		}
	}

	internal virtual Label lblBatchSyncForSyncing
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblBatchSyncForSyncing;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblBatchSyncForSyncing = value;
		}
	}

	internal virtual TextBox txtOnlineStoreLastSyncTime
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtOnlineStoreLastSyncTime;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtOnlineStoreLastSyncTime = value;
		}
	}

	internal virtual Label lblOnlineStoreLastsyncTime
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblOnlineStoreLastsyncTime;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblOnlineStoreLastsyncTime = value;
		}
	}

	internal virtual TextBox txtOnlineStoreTimerValue
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtOnlineStoreTimerValue;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtOnlineStoreTimerValue_TextChanged;
			KeyPressEventHandler value3 = txtOnlineStoreTimerValue_KeyPress;
			if (_txtOnlineStoreTimerValue != null)
			{
				_txtOnlineStoreTimerValue.TextChanged -= value2;
				_txtOnlineStoreTimerValue.KeyPress -= value3;
			}
			_txtOnlineStoreTimerValue = value;
			if (_txtOnlineStoreTimerValue != null)
			{
				_txtOnlineStoreTimerValue.TextChanged += value2;
				_txtOnlineStoreTimerValue.KeyPress += value3;
			}
		}
	}

	internal virtual Label lblOnlineStoreTimerValue
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblOnlineStoreTimerValue;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblOnlineStoreTimerValue = value;
		}
	}

	internal virtual Button lblOnlineStoreInitialDataSyned
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblOnlineStoreInitialDataSyned;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = initialdatasyncprocess;
			if (_lblOnlineStoreInitialDataSyned != null)
			{
				_lblOnlineStoreInitialDataSyned.Click -= value2;
			}
			_lblOnlineStoreInitialDataSyned = value;
			if (_lblOnlineStoreInitialDataSyned != null)
			{
				_lblOnlineStoreInitialDataSyned.Click += value2;
			}
		}
	}

	internal virtual Button validateAPI
	{
		[DebuggerNonUserCode]
		get
		{
			return _validateAPI;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = do_validation;
			if (_validateAPI != null)
			{
				_validateAPI.Click -= value2;
			}
			_validateAPI = value;
			if (_validateAPI != null)
			{
				_validateAPI.Click += value2;
			}
		}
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
		try
		{
			if ((disposing && components != null) ? true : false)
			{
				components.Dispose();
			}
		}
		finally
		{
			base.Dispose(disposing);
		}
	}

	[System.Diagnostics.DebuggerStepThrough]
	private void InitializeComponent()
	{
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.frmOnlineStore));
		this.lblOnlineStoreInventoryEndPoint = new System.Windows.Forms.Label();
		this.lblOnlineStorePriceEndPoint = new System.Windows.Forms.Label();
		this.txtOnlineStoreInventoryEndPoint = new System.Windows.Forms.TextBox();
		this.txtOnlineStorePriceEndPoint = new System.Windows.Forms.TextBox();
		this.SyncItemGroupBox = new System.Windows.Forms.GroupBox();
		this.pbProductSync = new System.Windows.Forms.ProgressBar();
		this.btnItemSyncHelp = new System.Windows.Forms.Button();
		this.lblCount = new System.Windows.Forms.Label();
		this.btnThirdStep = new System.Windows.Forms.Button();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.btnCancel = new System.Windows.Forms.Button();
		this.btnDelete = new System.Windows.Forms.Button();
		this.btnUpdate = new System.Windows.Forms.Button();
		this.btnSave = new System.Windows.Forms.Button();
		this.btnNew = new System.Windows.Forms.Button();
		this.TabControl1 = new System.Windows.Forms.TabControl();
		this.SetupTab = new System.Windows.Forms.TabPage();
		this.lblLastSyncTime = new System.Windows.Forms.Label();
		this.GroupBoxForMultiShop = new System.Windows.Forms.GroupBox();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.lblOnlineStoreInitialDataSyned = new System.Windows.Forms.Button();
		this.validateAPI = new System.Windows.Forms.Button();
		this.txtOnlineStorePaginationRows = new System.Windows.Forms.TextBox();
		this.lblBatchSyncForSyncing = new System.Windows.Forms.Label();
		this.txtOnlineStoreLastSyncTime = new System.Windows.Forms.TextBox();
		this.lblOnlineStoreLastsyncTime = new System.Windows.Forms.Label();
		this.txtOnlineStoreTimerValue = new System.Windows.Forms.TextBox();
		this.lblOnlineStoreTimerValue = new System.Windows.Forms.Label();
		this.lblOnlineStoreBearerToken = new System.Windows.Forms.Label();
		this.txtOnlineStoreBearerToken = new System.Windows.Forms.TextBox();
		this.lblOnlineStoreId = new System.Windows.Forms.Label();
		this.txtOnlineStoreId = new System.Windows.Forms.TextBox();
		this.txtOnlineStoreProductEndPoint = new System.Windows.Forms.TextBox();
		this.lblOnlineStoreProductEndPoint = new System.Windows.Forms.Label();
		this.chkOnlineStoreIntegration = new System.Windows.Forms.CheckBox();
		this.lblOnlineStoreBaseURL = new System.Windows.Forms.Label();
		this.txtOnlineStoreBaseURL = new System.Windows.Forms.TextBox();
		this.OnlineProductInformationTab = new System.Windows.Forms.TabPage();
		this.grdWebItem = new Janus.Windows.GridEX.GridEX();
		this.btnGenerateGrid = new System.Windows.Forms.Button();
		this.lblTitle = new System.Windows.Forms.Label();
		this.btnExit = new System.Windows.Forms.Button();
		this.lstShopInfo = new Candela.uiListControl();
		this.UiCtrlGridBar2 = new Candela.uiCtrlGridBar();
		this.SyncItemGroupBox.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.TabControl1.SuspendLayout();
		this.SetupTab.SuspendLayout();
		this.GroupBoxForMultiShop.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.OnlineProductInformationTab.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdWebItem).BeginInit();
		this.SuspendLayout();
		this.lblOnlineStoreInventoryEndPoint.AutoSize = true;
		System.Windows.Forms.Label label = this.lblOnlineStoreInventoryEndPoint;
		System.Drawing.Point location = new System.Drawing.Point(505, 246);
		label.Location = location;
		this.lblOnlineStoreInventoryEndPoint.Name = "lblOnlineStoreInventoryEndPoint";
		System.Windows.Forms.Label label2 = this.lblOnlineStoreInventoryEndPoint;
		System.Drawing.Size size = new System.Drawing.Size(160, 13);
		label2.Size = size;
		this.lblOnlineStoreInventoryEndPoint.TabIndex = 2;
		this.lblOnlineStoreInventoryEndPoint.Text = "Product Inventory API End Point";
		this.lblOnlineStorePriceEndPoint.AutoSize = true;
		System.Windows.Forms.Label label3 = this.lblOnlineStorePriceEndPoint;
		location = new System.Drawing.Point(262, 246);
		label3.Location = location;
		this.lblOnlineStorePriceEndPoint.Name = "lblOnlineStorePriceEndPoint";
		System.Windows.Forms.Label label4 = this.lblOnlineStorePriceEndPoint;
		size = new System.Drawing.Size(140, 13);
		label4.Size = size;
		this.lblOnlineStorePriceEndPoint.TabIndex = 2;
		this.lblOnlineStorePriceEndPoint.Text = "Product Price API End Point";
		System.Windows.Forms.TextBox textBox = this.txtOnlineStoreInventoryEndPoint;
		location = new System.Drawing.Point(508, 262);
		textBox.Location = location;
		this.txtOnlineStoreInventoryEndPoint.Name = "txtOnlineStoreInventoryEndPoint";
		System.Windows.Forms.TextBox textBox2 = this.txtOnlineStoreInventoryEndPoint;
		size = new System.Drawing.Size(213, 20);
		textBox2.Size = size;
		this.txtOnlineStoreInventoryEndPoint.TabIndex = 10;
		this.txtOnlineStoreInventoryEndPoint.Tag = "OnlineStoreInventoryEndPoint";
		System.Windows.Forms.TextBox textBox3 = this.txtOnlineStorePriceEndPoint;
		location = new System.Drawing.Point(262, 262);
		textBox3.Location = location;
		this.txtOnlineStorePriceEndPoint.Name = "txtOnlineStorePriceEndPoint";
		System.Windows.Forms.TextBox textBox4 = this.txtOnlineStorePriceEndPoint;
		size = new System.Drawing.Size(213, 20);
		textBox4.Size = size;
		this.txtOnlineStorePriceEndPoint.TabIndex = 9;
		this.txtOnlineStorePriceEndPoint.Tag = "OnlineStorePriceEndPoint";
		this.SyncItemGroupBox.Controls.Add(this.pbProductSync);
		this.SyncItemGroupBox.Controls.Add(this.btnItemSyncHelp);
		this.SyncItemGroupBox.Controls.Add(this.lblCount);
		this.SyncItemGroupBox.Controls.Add(this.btnThirdStep);
		System.Windows.Forms.GroupBox syncItemGroupBox = this.SyncItemGroupBox;
		location = new System.Drawing.Point(16, 331);
		syncItemGroupBox.Location = location;
		this.SyncItemGroupBox.Name = "SyncItemGroupBox";
		System.Windows.Forms.GroupBox syncItemGroupBox2 = this.SyncItemGroupBox;
		size = new System.Drawing.Size(928, 157);
		syncItemGroupBox2.Size = size;
		this.SyncItemGroupBox.TabIndex = 0;
		this.SyncItemGroupBox.TabStop = false;
		this.SyncItemGroupBox.Text = "Sync Item and Stock";
		this.SyncItemGroupBox.Visible = false;
		System.Windows.Forms.ProgressBar progressBar = this.pbProductSync;
		location = new System.Drawing.Point(19, 59);
		progressBar.Location = location;
		this.pbProductSync.MarqueeAnimationSpeed = 30;
		this.pbProductSync.Name = "pbProductSync";
		System.Windows.Forms.ProgressBar progressBar2 = this.pbProductSync;
		size = new System.Drawing.Size(871, 23);
		progressBar2.Size = size;
		this.pbProductSync.Style = System.Windows.Forms.ProgressBarStyle.Continuous;
		this.pbProductSync.TabIndex = 58;
		this.btnItemSyncHelp.Image = (System.Drawing.Image)resources.GetObject("btnItemSyncHelp.Image");
		System.Windows.Forms.Button button = this.btnItemSyncHelp;
		location = new System.Drawing.Point(110, 0);
		button.Location = location;
		this.btnItemSyncHelp.Name = "btnItemSyncHelp";
		System.Windows.Forms.Button button2 = this.btnItemSyncHelp;
		size = new System.Drawing.Size(20, 20);
		button2.Size = size;
		this.btnItemSyncHelp.TabIndex = 57;
		this.btnItemSyncHelp.TabStop = false;
		this.btnItemSyncHelp.UseVisualStyleBackColor = true;
		this.lblCount.AutoSize = true;
		System.Windows.Forms.Label label5 = this.lblCount;
		location = new System.Drawing.Point(19, 94);
		label5.Location = location;
		this.lblCount.Name = "lblCount";
		System.Windows.Forms.Label label6 = this.lblCount;
		size = new System.Drawing.Size(59, 13);
		label6.Size = size;
		this.lblCount.TabIndex = 1;
		this.lblCount.Text = "Processing";
		this.lblCount.Visible = false;
		System.Windows.Forms.Button button3 = this.btnThirdStep;
		location = new System.Drawing.Point(792, 94);
		button3.Location = location;
		this.btnThirdStep.Name = "btnThirdStep";
		System.Windows.Forms.Button button4 = this.btnThirdStep;
		size = new System.Drawing.Size(98, 23);
		button4.Size = size;
		this.btnThirdStep.TabIndex = 3;
		this.btnThirdStep.Text = "Move Next";
		this.btnThirdStep.UseVisualStyleBackColor = true;
		this.Panel1.BackColor = System.Drawing.Color.Transparent;
		this.Panel1.Controls.Add(this.btnCancel);
		this.Panel1.Controls.Add(this.btnDelete);
		this.Panel1.Controls.Add(this.btnUpdate);
		this.Panel1.Controls.Add(this.btnSave);
		this.Panel1.Controls.Add(this.btnNew);
		this.Panel1.Controls.Add(this.TabControl1);
		this.Panel1.Controls.Add(this.lblTitle);
		this.Panel1.Controls.Add(this.btnExit);
		this.Panel1.Dock = System.Windows.Forms.DockStyle.Fill;
		System.Windows.Forms.Panel panel = this.Panel1;
		location = new System.Drawing.Point(0, 0);
		panel.Location = location;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel2 = this.Panel1;
		size = new System.Drawing.Size(1220, 588);
		panel2.Size = size;
		this.Panel1.TabIndex = 1;
		this.btnCancel.Enabled = false;
		System.Windows.Forms.Button button5 = this.btnCancel;
		location = new System.Drawing.Point(639, 535);
		button5.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button6 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button6.Size = size;
		this.btnCancel.TabIndex = 58;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		this.btnDelete.Enabled = false;
		System.Windows.Forms.Button button7 = this.btnDelete;
		location = new System.Drawing.Point(585, 535);
		button7.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button8 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button8.Size = size;
		this.btnDelete.TabIndex = 57;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button9 = this.btnUpdate;
		location = new System.Drawing.Point(531, 535);
		button9.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button10 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button10.Size = size;
		this.btnUpdate.TabIndex = 56;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		this.btnSave.Enabled = false;
		System.Windows.Forms.Button button11 = this.btnSave;
		location = new System.Drawing.Point(477, 535);
		button11.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button12 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button12.Size = size;
		this.btnSave.TabIndex = 55;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		this.btnNew.Enabled = false;
		System.Windows.Forms.Button button13 = this.btnNew;
		location = new System.Drawing.Point(423, 535);
		button13.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button14 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button14.Size = size;
		this.btnNew.TabIndex = 54;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		this.TabControl1.Controls.Add(this.SetupTab);
		this.TabControl1.Controls.Add(this.OnlineProductInformationTab);
		System.Windows.Forms.TabControl tabControl = this.TabControl1;
		location = new System.Drawing.Point(3, 3);
		tabControl.Location = location;
		this.TabControl1.Name = "TabControl1";
		this.TabControl1.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabControl2 = this.TabControl1;
		size = new System.Drawing.Size(1217, 530);
		tabControl2.Size = size;
		this.TabControl1.TabIndex = 53;
		this.SetupTab.BackColor = System.Drawing.Color.WhiteSmoke;
		this.SetupTab.Controls.Add(this.lblLastSyncTime);
		this.SetupTab.Controls.Add(this.GroupBoxForMultiShop);
		this.SetupTab.Controls.Add(this.GroupBox1);
		this.SetupTab.Controls.Add(this.SyncItemGroupBox);
		System.Windows.Forms.TabPage setupTab = this.SetupTab;
		location = new System.Drawing.Point(4, 22);
		setupTab.Location = location;
		this.SetupTab.Name = "SetupTab";
		System.Windows.Forms.TabPage setupTab2 = this.SetupTab;
		System.Windows.Forms.Padding padding = new System.Windows.Forms.Padding(3);
		setupTab2.Padding = padding;
		System.Windows.Forms.TabPage setupTab3 = this.SetupTab;
		size = new System.Drawing.Size(1209, 504);
		setupTab3.Size = size;
		this.SetupTab.TabIndex = 0;
		this.SetupTab.Text = "Setup Store";
		this.lblLastSyncTime.AutoSize = true;
		System.Windows.Forms.Label label7 = this.lblLastSyncTime;
		location = new System.Drawing.Point(712, 3);
		label7.Location = location;
		this.lblLastSyncTime.Name = "lblLastSyncTime";
		System.Windows.Forms.Label label8 = this.lblLastSyncTime;
		size = new System.Drawing.Size(86, 13);
		label8.Size = size;
		this.lblLastSyncTime.TabIndex = 58;
		this.lblLastSyncTime.Text = "Last Sync Time: ";
		this.lblLastSyncTime.Visible = false;
		this.GroupBoxForMultiShop.Controls.Add(this.lstShopInfo);
		System.Windows.Forms.GroupBox groupBoxForMultiShop = this.GroupBoxForMultiShop;
		location = new System.Drawing.Point(964, 19);
		groupBoxForMultiShop.Location = location;
		this.GroupBoxForMultiShop.Name = "GroupBoxForMultiShop";
		System.Windows.Forms.GroupBox groupBoxForMultiShop2 = this.GroupBoxForMultiShop;
		size = new System.Drawing.Size(222, 404);
		groupBoxForMultiShop2.Size = size;
		this.GroupBoxForMultiShop.TabIndex = 3;
		this.GroupBoxForMultiShop.TabStop = false;
		this.GroupBoxForMultiShop.Text = "Online Store Inventory";
		this.GroupBox1.Controls.Add(this.lblOnlineStoreInitialDataSyned);
		this.GroupBox1.Controls.Add(this.validateAPI);
		this.GroupBox1.Controls.Add(this.txtOnlineStorePaginationRows);
		this.GroupBox1.Controls.Add(this.lblBatchSyncForSyncing);
		this.GroupBox1.Controls.Add(this.txtOnlineStoreLastSyncTime);
		this.GroupBox1.Controls.Add(this.lblOnlineStoreLastsyncTime);
		this.GroupBox1.Controls.Add(this.txtOnlineStoreTimerValue);
		this.GroupBox1.Controls.Add(this.lblOnlineStoreTimerValue);
		this.GroupBox1.Controls.Add(this.lblOnlineStoreBearerToken);
		this.GroupBox1.Controls.Add(this.txtOnlineStoreBearerToken);
		this.GroupBox1.Controls.Add(this.lblOnlineStoreId);
		this.GroupBox1.Controls.Add(this.txtOnlineStoreId);
		this.GroupBox1.Controls.Add(this.txtOnlineStoreProductEndPoint);
		this.GroupBox1.Controls.Add(this.lblOnlineStoreProductEndPoint);
		this.GroupBox1.Controls.Add(this.chkOnlineStoreIntegration);
		this.GroupBox1.Controls.Add(this.lblOnlineStoreBaseURL);
		this.GroupBox1.Controls.Add(this.txtOnlineStoreBaseURL);
		this.GroupBox1.Controls.Add(this.txtOnlineStorePriceEndPoint);
		this.GroupBox1.Controls.Add(this.txtOnlineStoreInventoryEndPoint);
		this.GroupBox1.Controls.Add(this.lblOnlineStorePriceEndPoint);
		this.GroupBox1.Controls.Add(this.lblOnlineStoreInventoryEndPoint);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		location = new System.Drawing.Point(16, 19);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		size = new System.Drawing.Size(928, 306);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 1;
		this.GroupBox1.TabStop = false;
		this.GroupBox1.Text = "Configure Service";
		System.Windows.Forms.Button button15 = this.lblOnlineStoreInitialDataSyned;
		location = new System.Drawing.Point(19, 125);
		button15.Location = location;
		this.lblOnlineStoreInitialDataSyned.Name = "lblOnlineStoreInitialDataSyned";
		System.Windows.Forms.Button button16 = this.lblOnlineStoreInitialDataSyned;
		size = new System.Drawing.Size(179, 35);
		button16.Size = size;
		this.lblOnlineStoreInitialDataSyned.TabIndex = 5;
		this.lblOnlineStoreInitialDataSyned.Tag = "OnlineStoreInitialDataSynced";
		this.lblOnlineStoreInitialDataSyned.Text = "Initial Data Sync Process";
		this.lblOnlineStoreInitialDataSyned.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button17 = this.validateAPI;
		location = new System.Drawing.Point(764, 80);
		button17.Location = location;
		this.validateAPI.Name = "validateAPI";
		System.Windows.Forms.Button button18 = this.validateAPI;
		size = new System.Drawing.Size(85, 23);
		button18.Size = size;
		this.validateAPI.TabIndex = 4;
		this.validateAPI.Text = "Validate";
		this.validateAPI.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox5 = this.txtOnlineStorePaginationRows;
		location = new System.Drawing.Point(508, 197);
		textBox5.Location = location;
		this.txtOnlineStorePaginationRows.Name = "txtOnlineStorePaginationRows";
		System.Windows.Forms.TextBox textBox6 = this.txtOnlineStorePaginationRows;
		size = new System.Drawing.Size(213, 20);
		textBox6.Size = size;
		this.txtOnlineStorePaginationRows.TabIndex = 8;
		this.txtOnlineStorePaginationRows.Tag = "OnlineStorePaginationRows";
		this.lblBatchSyncForSyncing.AutoSize = true;
		System.Windows.Forms.Label label9 = this.lblBatchSyncForSyncing;
		location = new System.Drawing.Point(505, 180);
		label9.Location = location;
		this.lblBatchSyncForSyncing.Name = "lblBatchSyncForSyncing";
		System.Windows.Forms.Label label10 = this.lblBatchSyncForSyncing;
		size = new System.Drawing.Size(117, 13);
		label10.Size = size;
		this.lblBatchSyncForSyncing.TabIndex = 18;
		this.lblBatchSyncForSyncing.Text = "Batch Size For Syncing";
		this.txtOnlineStoreLastSyncTime.Enabled = false;
		System.Windows.Forms.TextBox textBox7 = this.txtOnlineStoreLastSyncTime;
		location = new System.Drawing.Point(262, 198);
		textBox7.Location = location;
		this.txtOnlineStoreLastSyncTime.Name = "txtOnlineStoreLastSyncTime";
		System.Windows.Forms.TextBox textBox8 = this.txtOnlineStoreLastSyncTime;
		size = new System.Drawing.Size(213, 20);
		textBox8.Size = size;
		this.txtOnlineStoreLastSyncTime.TabIndex = 7;
		this.txtOnlineStoreLastSyncTime.Tag = "OnlineStoreLastSyncTime";
		this.lblOnlineStoreLastsyncTime.AutoSize = true;
		System.Windows.Forms.Label label11 = this.lblOnlineStoreLastsyncTime;
		location = new System.Drawing.Point(261, 180);
		label11.Location = location;
		this.lblOnlineStoreLastsyncTime.Name = "lblOnlineStoreLastsyncTime";
		System.Windows.Forms.Label label12 = this.lblOnlineStoreLastsyncTime;
		size = new System.Drawing.Size(141, 13);
		label12.Size = size;
		this.lblOnlineStoreLastsyncTime.TabIndex = 16;
		this.lblOnlineStoreLastsyncTime.Text = "Online Store Last Sync Time";
		System.Windows.Forms.TextBox textBox9 = this.txtOnlineStoreTimerValue;
		location = new System.Drawing.Point(19, 197);
		textBox9.Location = location;
		this.txtOnlineStoreTimerValue.Name = "txtOnlineStoreTimerValue";
		System.Windows.Forms.TextBox textBox10 = this.txtOnlineStoreTimerValue;
		size = new System.Drawing.Size(213, 20);
		textBox10.Size = size;
		this.txtOnlineStoreTimerValue.TabIndex = 6;
		this.txtOnlineStoreTimerValue.Tag = "OnlineStoreTimerValue";
		this.lblOnlineStoreTimerValue.AutoSize = true;
		System.Windows.Forms.Label label13 = this.lblOnlineStoreTimerValue;
		location = new System.Drawing.Point(18, 180);
		label13.Location = location;
		this.lblOnlineStoreTimerValue.Name = "lblOnlineStoreTimerValue";
		System.Windows.Forms.Label label14 = this.lblOnlineStoreTimerValue;
		size = new System.Drawing.Size(154, 13);
		label14.Size = size;
		this.lblOnlineStoreTimerValue.TabIndex = 14;
		this.lblOnlineStoreTimerValue.Text = "Online Store Timer Value (mins)";
		this.lblOnlineStoreBearerToken.AutoSize = true;
		System.Windows.Forms.Label label15 = this.lblOnlineStoreBearerToken;
		location = new System.Drawing.Point(508, 63);
		label15.Location = location;
		this.lblOnlineStoreBearerToken.Name = "lblOnlineStoreBearerToken";
		System.Windows.Forms.Label label16 = this.lblOnlineStoreBearerToken;
		size = new System.Drawing.Size(133, 13);
		label16.Size = size;
		this.lblOnlineStoreBearerToken.TabIndex = 12;
		this.lblOnlineStoreBearerToken.Text = "Online Store Bearer Token";
		System.Windows.Forms.TextBox textBox11 = this.txtOnlineStoreBearerToken;
		location = new System.Drawing.Point(508, 83);
		textBox11.Location = location;
		this.txtOnlineStoreBearerToken.Name = "txtOnlineStoreBearerToken";
		System.Windows.Forms.TextBox textBox12 = this.txtOnlineStoreBearerToken;
		size = new System.Drawing.Size(213, 20);
		textBox12.Size = size;
		this.txtOnlineStoreBearerToken.TabIndex = 3;
		this.txtOnlineStoreBearerToken.Tag = "OnlineStoreBearerToken";
		this.lblOnlineStoreId.AutoSize = true;
		System.Windows.Forms.Label label17 = this.lblOnlineStoreId;
		location = new System.Drawing.Point(262, 63);
		label17.Location = location;
		this.lblOnlineStoreId.Name = "lblOnlineStoreId";
		System.Windows.Forms.Label label18 = this.lblOnlineStoreId;
		size = new System.Drawing.Size(79, 13);
		label18.Size = size;
		this.lblOnlineStoreId.TabIndex = 10;
		this.lblOnlineStoreId.Text = "Online Store ID";
		System.Windows.Forms.TextBox textBox13 = this.txtOnlineStoreId;
		location = new System.Drawing.Point(262, 83);
		textBox13.Location = location;
		this.txtOnlineStoreId.Name = "txtOnlineStoreId";
		System.Windows.Forms.TextBox textBox14 = this.txtOnlineStoreId;
		size = new System.Drawing.Size(213, 20);
		textBox14.Size = size;
		this.txtOnlineStoreId.TabIndex = 2;
		this.txtOnlineStoreId.Tag = "OnlineStoreId";
		System.Windows.Forms.TextBox textBox15 = this.txtOnlineStoreProductEndPoint;
		location = new System.Drawing.Point(19, 262);
		textBox15.Location = location;
		this.txtOnlineStoreProductEndPoint.Name = "txtOnlineStoreProductEndPoint";
		System.Windows.Forms.TextBox textBox16 = this.txtOnlineStoreProductEndPoint;
		size = new System.Drawing.Size(213, 20);
		textBox16.Size = size;
		this.txtOnlineStoreProductEndPoint.TabIndex = 8;
		this.txtOnlineStoreProductEndPoint.Tag = "OnlineStoreProductEndPoint";
		this.lblOnlineStoreProductEndPoint.AutoSize = true;
		System.Windows.Forms.Label label19 = this.lblOnlineStoreProductEndPoint;
		location = new System.Drawing.Point(18, 245);
		label19.Location = location;
		this.lblOnlineStoreProductEndPoint.Name = "lblOnlineStoreProductEndPoint";
		System.Windows.Forms.Label label20 = this.lblOnlineStoreProductEndPoint;
		size = new System.Drawing.Size(113, 13);
		label20.Size = size;
		this.lblOnlineStoreProductEndPoint.TabIndex = 8;
		this.lblOnlineStoreProductEndPoint.Text = "Product API End Point";
		this.chkOnlineStoreIntegration.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkOnlineStoreIntegration;
		location = new System.Drawing.Point(21, 32);
		checkBox.Location = location;
		this.chkOnlineStoreIntegration.Name = "chkOnlineStoreIntegration";
		System.Windows.Forms.CheckBox checkBox2 = this.chkOnlineStoreIntegration;
		size = new System.Drawing.Size(140, 17);
		checkBox2.Size = size;
		this.chkOnlineStoreIntegration.TabIndex = 0;
		this.chkOnlineStoreIntegration.Tag = "OnlineStoreIntegration";
		this.chkOnlineStoreIntegration.Text = "Enable Store Integration";
		this.chkOnlineStoreIntegration.UseVisualStyleBackColor = true;
		this.lblOnlineStoreBaseURL.AutoSize = true;
		System.Windows.Forms.Label label21 = this.lblOnlineStoreBaseURL;
		location = new System.Drawing.Point(19, 63);
		label21.Location = location;
		this.lblOnlineStoreBaseURL.Name = "lblOnlineStoreBaseURL";
		System.Windows.Forms.Label label22 = this.lblOnlineStoreBaseURL;
		size = new System.Drawing.Size(56, 13);
		label22.Size = size;
		this.lblOnlineStoreBaseURL.TabIndex = 2;
		this.lblOnlineStoreBaseURL.Text = "Base URL";
		System.Windows.Forms.TextBox textBox17 = this.txtOnlineStoreBaseURL;
		location = new System.Drawing.Point(19, 83);
		textBox17.Location = location;
		this.txtOnlineStoreBaseURL.Name = "txtOnlineStoreBaseURL";
		System.Windows.Forms.TextBox textBox18 = this.txtOnlineStoreBaseURL;
		size = new System.Drawing.Size(213, 20);
		textBox18.Size = size;
		this.txtOnlineStoreBaseURL.TabIndex = 1;
		this.txtOnlineStoreBaseURL.Tag = "OnlineStoreBaseURL";
		this.OnlineProductInformationTab.Controls.Add(this.UiCtrlGridBar2);
		this.OnlineProductInformationTab.Controls.Add(this.btnGenerateGrid);
		this.OnlineProductInformationTab.Controls.Add(this.grdWebItem);
		System.Windows.Forms.TabPage onlineProductInformationTab = this.OnlineProductInformationTab;
		location = new System.Drawing.Point(4, 22);
		onlineProductInformationTab.Location = location;
		this.OnlineProductInformationTab.Name = "OnlineProductInformationTab";
		System.Windows.Forms.TabPage onlineProductInformationTab2 = this.OnlineProductInformationTab;
		padding = new System.Windows.Forms.Padding(3);
		onlineProductInformationTab2.Padding = padding;
		System.Windows.Forms.TabPage onlineProductInformationTab3 = this.OnlineProductInformationTab;
		size = new System.Drawing.Size(1209, 504);
		onlineProductInformationTab3.Size = size;
		this.OnlineProductInformationTab.TabIndex = 4;
		this.OnlineProductInformationTab.Text = "Online Product Information";
		this.OnlineProductInformationTab.UseVisualStyleBackColor = true;
		this.grdWebItem.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grdWebItem.ColumnAutoResize = true;
		this.grdWebItem.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdWebItem.GroupByBoxVisible = false;
		this.grdWebItem.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdWebItem;
		location = new System.Drawing.Point(8, 95);
		gridEX.Location = location;
		this.grdWebItem.Name = "grdWebItem";
		this.grdWebItem.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdWebItem;
		size = new System.Drawing.Size(1195, 344);
		gridEX2.Size = size;
		this.grdWebItem.TabIndex = 10;
		this.grdWebItem.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdWebItem.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		System.Windows.Forms.Button button19 = this.btnGenerateGrid;
		location = new System.Drawing.Point(1077, 23);
		button19.Location = location;
		this.btnGenerateGrid.Name = "btnGenerateGrid";
		System.Windows.Forms.Button button20 = this.btnGenerateGrid;
		size = new System.Drawing.Size(96, 35);
		button20.Size = size;
		this.btnGenerateGrid.TabIndex = 11;
		this.btnGenerateGrid.Text = "Generate";
		this.btnGenerateGrid.UseVisualStyleBackColor = true;
		this.lblTitle.AccessibleDescription = "Title";
		this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblTitle.ForeColor = System.Drawing.SystemColors.Desktop;
		System.Windows.Forms.Label label23 = this.lblTitle;
		location = new System.Drawing.Point(19, 120);
		label23.Location = location;
		this.lblTitle.Name = "lblTitle";
		System.Windows.Forms.Label label24 = this.lblTitle;
		size = new System.Drawing.Size(479, 24);
		label24.Size = size;
		this.lblTitle.TabIndex = 52;
		this.lblTitle.Text = "Setup Online Store";
		System.Windows.Forms.Button button21 = this.btnExit;
		location = new System.Drawing.Point(1160, 535);
		button21.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button22 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button22.Size = size;
		this.btnExit.TabIndex = 10;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		this.lstShopInfo.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstShopInfo.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstShopInfo.BackColor = System.Drawing.Color.Transparent;
		this.lstShopInfo.disableWhenChecked = false;
		this.lstShopInfo.FBREnabled = false;
		this.lstShopInfo.HeadingLabelName = null;
		this.lstShopInfo.HeadingText = "Shop Info";
		Candela.uiListControl obj = this.lstShopInfo;
		location = new System.Drawing.Point(9, 30);
		obj.Location = location;
		this.lstShopInfo.Name = "lstShopInfo";
		this.lstShopInfo.OnlyActiveShops = false;
		this.lstShopInfo.OnlyReplicatedShops = false;
		this.lstShopInfo.ShopOwnerID = null;
		this.lstShopInfo.ShowAddNewButton = false;
		this.lstShopInfo.ShowFilterButton = true;
		this.lstShopInfo.ShowInverse = true;
		this.lstShopInfo.ShowMagnifierButton = true;
		this.lstShopInfo.ShowNoCheck = false;
		this.lstShopInfo.ShowResetAllButton = true;
		this.lstShopInfo.ShowSelectall = true;
		Candela.uiListControl obj2 = this.lstShopInfo;
		size = new System.Drawing.Size(207, 323);
		obj2.Size = size;
		this.lstShopInfo.TabIndex = 11;
		this.lstShopInfo.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ShopSearchHelp;
		this.UiCtrlGridBar2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar2;
		location = new System.Drawing.Point(16, 64);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar2.MyGrid = this.grdWebItem;
		this.UiCtrlGridBar2.Name = "UiCtrlGridBar2";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar2;
		size = new System.Drawing.Size(1182, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar2.TabIndex = 12;
		this.UiCtrlGridBar2.TabStop = false;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1220, 588);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.KeyPreview = true;
		this.Name = "frmOnlineStore";
		this.Text = "Online Store Integration";
		this.SyncItemGroupBox.ResumeLayout(false);
		this.SyncItemGroupBox.PerformLayout();
		this.Panel1.ResumeLayout(false);
		this.TabControl1.ResumeLayout(false);
		this.SetupTab.ResumeLayout(false);
		this.SetupTab.PerformLayout();
		this.GroupBoxForMultiShop.ResumeLayout(false);
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.OnlineProductInformationTab.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdWebItem).EndInit();
		this.ResumeLayout(false);
	}

	public frmOnlineStore()
	{
		base.KeyDown += frmOnlineStore_KeyDown;
		base.Load += frmOnlineStore_Load;
		__ENCAddToList(this);
		BatchSize = 25;
		BaseURL = "";
		IterationNo = "first";
		toolTip1 = new ToolTip();
		InitializeComponent();
		ObjDal = new SystemConfigurationDAL();
		productDal = new ProductDAL();
	}

	private void frmOnlineStore_Load(object sender, EventArgs e)
	{
		toolTip1.AutoPopDelay = 5000;
		toolTip1.InitialDelay = 1000;
		toolTip1.ReshowDelay = 500;
		toolTip1.ShowAlways = true;
		toolTip1.SetToolTip(btnUpdate, "Update");
		toolTip1.SetToolTip(btnExit, "Exit");
		lstShopInfo.ConfigureControl();
		lstShopInfo.SelectItemsByIDs(ObjDal.GetByKey("OnlineStoreListIDs"));
		txtOnlineStoreTimerValue.KeyPress += txtOnlineStoreTimerValue_KeyPress;
		txtOnlineStorePaginationRows.KeyPress += txtOnlineStorePaginationRows_KeyPress;
		txtOnlineStoreTimerValue.TextChanged += txtOnlineStoreTimerValue_TextChanged;
		txtOnlineStorePaginationRows.TextChanged += txtOnlineStorePaginationRows_TextChanged;
		string byKey = ObjDal.GetByKey("OnlineStoreIntegration");
		if (!string.IsNullOrEmpty(byKey))
		{
			if (Operators.CompareString(byKey.ToLower(), "true", TextCompare: false) == 0)
			{
				chkOnlineStoreIntegration.Checked = true;
				ToggleFields(isEnabled: true);
			}
			else
			{
				chkOnlineStoreIntegration.Checked = false;
				ToggleFields(isEnabled: false);
			}
		}
		else
		{
			chkOnlineStoreIntegration.Checked = false;
			ToggleFields(isEnabled: false);
		}
		txtOnlineStoreId.Text = ObjDal.GetByKey("OnlineStoreId");
		txtOnlineStoreBaseURL.Text = ObjDal.GetByKey("OnlineStoreBaseURL");
		txtOnlineStoreBearerToken.Text = ObjDal.GetByKey("OnlineStoreBearerToken");
		txtOnlineStoreTimerValue.Text = ObjDal.GetByKey("OnlineStoreTimerValue");
		txtOnlineStoreLastSyncTime.Text = ObjDal.GetByKey("OnlineStoreLastSyncTime");
		txtOnlineStorePaginationRows.Text = ObjDal.GetByKey("OnlineStorePaginationRows");
		txtOnlineStoreProductEndPoint.Text = ObjDal.GetByKey("OnlineStoreProductEndPoint");
		OnlineStoreInitialDataSynced_Status = ObjDal.GetByKey("OnlineStoreInitialDataSynced");
		txtOnlineStoreProductEndPoint.Text = ObjDal.GetByKey("OnlineStoreProductEndPoint");
		txtOnlineStorePriceEndPoint.Text = ObjDal.GetByKey("OnlineStorePriceEndPoint");
		txtOnlineStoreInventoryEndPoint.Text = ObjDal.GetByKey("OnlineStoreInventoryEndPoint");
	}

	private void txtOnlineStoreTimerValue_KeyPress(object sender, KeyPressEventArgs e)
	{
		if ((!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar)) ? true : false)
		{
			e.Handled = true;
		}
	}

	private void txtOnlineStorePaginationRows_KeyPress(object sender, KeyPressEventArgs e)
	{
		if ((!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar)) ? true : false)
		{
			e.Handled = true;
		}
	}

	private void txtOnlineStoreTimerValue_TextChanged(object sender, EventArgs e)
	{
		if (txtOnlineStoreTimerValue.Text.Length > 2)
		{
			txtOnlineStoreTimerValue.Text = txtOnlineStoreTimerValue.Text.Substring(0, 2);
			txtOnlineStoreTimerValue.SelectionStart = txtOnlineStoreTimerValue.Text.Length;
		}
	}

	private void txtOnlineStorePaginationRows_TextChanged(object sender, EventArgs e)
	{
		if (txtOnlineStorePaginationRows.Text.Length > 3)
		{
			txtOnlineStorePaginationRows.Text = txtOnlineStorePaginationRows.Text.Substring(0, 3);
			txtOnlineStorePaginationRows.SelectionStart = txtOnlineStorePaginationRows.Text.Length;
		}
	}

	private void btnExit_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void UpdateFieldIfNotEmpty(string fieldTag, string fieldValue)
	{
		if (!string.IsNullOrEmpty(fieldValue))
		{
			ObjDal.UpdateRCMSKey(fieldTag, fieldValue);
		}
	}

	private void UpdateCheckBoxValue(string fieldTag, bool isChecked)
	{
		string configValue = isChecked.ToString();
		ObjDal.UpdateRCMSKey(fieldTag, configValue);
	}

	private void btnUpdate_Click(object sender, EventArgs e)
	{
		try
		{
			txtOnlineStoreBaseURL.Text = txtOnlineStoreBaseURL.Text.Trim();
			txtOnlineStoreId.Text = txtOnlineStoreId.Text.Trim();
			txtOnlineStoreBearerToken.Text = txtOnlineStoreBearerToken.Text.Trim();
			txtOnlineStoreTimerValue.Text = txtOnlineStoreTimerValue.Text.Trim();
			txtOnlineStorePaginationRows.Text = txtOnlineStorePaginationRows.Text.Trim();
			txtOnlineStoreProductEndPoint.Text = txtOnlineStoreProductEndPoint.Text.Trim();
			txtOnlineStorePriceEndPoint.Text = txtOnlineStorePriceEndPoint.Text.Trim();
			txtOnlineStoreInventoryEndPoint.Text = txtOnlineStoreInventoryEndPoint.Text.Trim();
			if (chkOnlineStoreIntegration.Checked)
			{
				if (string.IsNullOrEmpty(txtOnlineStoreBaseURL.Text))
				{
					ModUtlGlobalFunctions.ShowErrorMessage("Please enter Base URL.");
					return;
				}
				if (string.IsNullOrEmpty(txtOnlineStoreId.Text))
				{
					ModUtlGlobalFunctions.ShowErrorMessage("Please enter Store ID.");
					return;
				}
				if (string.IsNullOrEmpty(txtOnlineStoreBearerToken.Text))
				{
					ModUtlGlobalFunctions.ShowErrorMessage("Please enter Online Store Bearer Token.");
					return;
				}
				if (string.IsNullOrEmpty(txtOnlineStoreTimerValue.Text))
				{
					ModUtlGlobalFunctions.ShowErrorMessage("Please enter Timer Value.");
					return;
				}
				if (string.IsNullOrEmpty(txtOnlineStorePaginationRows.Text))
				{
					ModUtlGlobalFunctions.ShowErrorMessage("Please enter Batch Size.");
					return;
				}
				if (lstShopInfo.SelectedIDs.Count() == 0)
				{
					ModUtlGlobalFunctions.ShowErrorMessage("Please select a shop.");
					return;
				}
			}
			if (ModUtlGlobalFunctions.ShowConfirmationMessage("Do you want to update?", MessageBoxDefaultButton.Button1) == DialogResult.Yes)
			{
				if (chkOnlineStoreIntegration.Checked)
				{
					ObjDal.UpdateRCMSKey("OnlineStoreListIDs", lstShopInfo.SelectedIDs);
					UpdateFieldAllowNull("OnlineStoreBaseURL", txtOnlineStoreBaseURL.Text.Trim());
					UpdateFieldAllowNull("OnlineStoreProductEndPoint", txtOnlineStoreProductEndPoint.Text.Trim());
					UpdateFieldAllowNull("OnlineStorePriceEndPoint", txtOnlineStorePriceEndPoint.Text.Trim());
					UpdateFieldAllowNull("OnlineStoreInventoryEndPoint", txtOnlineStoreInventoryEndPoint.Text.Trim());
					UpdateFieldAllowNull("OnlineStoreId", txtOnlineStoreId.Text.Trim());
					UpdateFieldAllowNull("OnlineStoreBearerToken", txtOnlineStoreBearerToken.Text.Trim());
					UpdateFieldAllowNull("OnlineStoreTimerValue", txtOnlineStoreTimerValue.Text.Trim());
					UpdateFieldAllowNull("OnlineStorePaginationRows", txtOnlineStorePaginationRows.Text.Trim());
				}
				else
				{
					UpdateFieldToNullIfEmpty("OnlineStoreBaseURL", txtOnlineStoreBaseURL.Text.Trim());
					UpdateFieldToNullIfEmpty("OnlineStoreProductEndPoint", txtOnlineStoreProductEndPoint.Text.Trim());
					UpdateFieldToNullIfEmpty("OnlineStorePriceEndPoint", txtOnlineStorePriceEndPoint.Text.Trim());
					UpdateFieldToNullIfEmpty("OnlineStoreInventoryEndPoint", txtOnlineStoreInventoryEndPoint.Text.Trim());
					UpdateFieldToNullIfEmpty("OnlineStoreId", txtOnlineStoreId.Text.Trim());
					UpdateFieldToNullIfEmpty("OnlineStoreBearerToken", txtOnlineStoreBearerToken.Text.Trim());
					UpdateFieldToNullIfEmpty("OnlineStoreTimerValue", txtOnlineStoreTimerValue.Text.Trim());
					UpdateFieldToNullIfEmpty("OnlineStorePaginationRows", txtOnlineStorePaginationRows.Text.Trim());
				}
				UpdateCheckBoxValue("OnlineStoreIntegration", chkOnlineStoreIntegration.Checked);
				ModUtlGlobalFunctions.ShowInformationMessage("Record has been updated successfully.");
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

	private void UpdateFieldAllowNull(string fieldName, string fieldValue)
	{
		if (string.IsNullOrEmpty(fieldValue))
		{
			ObjDal.UpdateRCMSKey(fieldName, null);
		}
		else
		{
			ObjDal.UpdateRCMSKey(fieldName, fieldValue);
		}
	}

	private void UpdateFieldToNullIfEmpty(string fieldName, string fieldValue)
	{
		if (string.IsNullOrEmpty(fieldValue))
		{
			ObjDal.UpdateRCMSKey(fieldName, null);
		}
	}

	private void TabControl1_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(TabControl1.SelectedTab.Name, "SetupTab", TextCompare: false) == 0)
		{
			btnUpdate.Enabled = true;
		}
		else if (Operators.CompareString(TabControl1.SelectedTab.Name, "OnlineProductInformationTab", TextCompare: false) == 0)
		{
			btnUpdate.Enabled = false;
		}
	}

	private void OnlineStoreIntegration_CheckedChanged(object sender, EventArgs e)
	{
		ToggleFields(chkOnlineStoreIntegration.Checked);
	}

	private void ToggleFields(bool isEnabled)
	{
		txtOnlineStoreBaseURL.Enabled = isEnabled;
		txtOnlineStoreProductEndPoint.Enabled = isEnabled;
		txtOnlineStorePriceEndPoint.Enabled = isEnabled;
		txtOnlineStoreInventoryEndPoint.Enabled = isEnabled;
		lstShopInfo.Enabled = isEnabled;
		txtOnlineStoreId.Enabled = isEnabled;
		txtOnlineStoreBearerToken.Enabled = isEnabled;
		txtOnlineStoreTimerValue.Enabled = isEnabled;
		txtOnlineStorePaginationRows.Enabled = isEnabled;
		validateAPI.Enabled = isEnabled;
		lblOnlineStoreInitialDataSyned.Enabled = isEnabled;
	}

	private void frmOnlineStore_KeyDown(object sender, KeyEventArgs e)
	{
		if (!e.Control)
		{
			return;
		}
		switch ((int)e.KeyCode)
		{
		case 85:
			if (btnUpdate.Enabled)
			{
				btnUpdate_Click(btnUpdate, new EventArgs());
			}
			break;
		case 88:
			btnExit_Click(btnExit, new EventArgs());
			break;
		case 86:
		case 87:
			break;
		}
	}

	[DebuggerStepThrough]
	[AsyncStateMachine(typeof(VB_0024StateMachine_4_do_validation))]
	private void do_validation(object sender, EventArgs e)
	{
		VB_0024StateMachine_4_do_validation stateMachine = default(VB_0024StateMachine_4_do_validation);
		stateMachine._0024VB_0024Me = this;
		stateMachine._0024VB_0024Local_sender = RuntimeHelpers.GetObjectValue(sender);
		stateMachine._0024VB_0024Local_e = e;
		stateMachine._0024State = -1;
		stateMachine._0024Builder = AsyncVoidMethodBuilder.Create();
		stateMachine._0024Builder.Start(ref stateMachine);
	}

	private void initialdatasyncprocess(object sender, EventArgs e)
	{
		string byKey = ObjDal.GetByKey("OnlineStoreInitialDataSynced");
		if (Operators.CompareString(byKey.ToLower(), "", TextCompare: false) == 0)
		{
			switch (MessageBox.Show("Do you want to Start initial data syncing?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question))
			{
			case DialogResult.No:
				return;
			case DialogResult.Yes:
				ObjDal.UpdateRCMSKey("OnlineStoreInitialDataSynced", "Start");
				ObjDal.UpdateRCMSKey("OnlineStorePaginationOffset", Conversions.ToString(0));
				return;
			}
		}
		if (Operators.CompareString(byKey.ToLower(), "start", TextCompare: false) == 0)
		{
			switch (MessageBox.Show("Data syncing is in process. Do you want to start again?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question))
			{
			case DialogResult.No:
				return;
			case DialogResult.Yes:
				ObjDal.UpdateRCMSKey("OnlineStoreInitialDataSynced", "Start");
				ObjDal.UpdateRCMSKey("OnlineStorePaginationOffset", Conversions.ToString(0));
				return;
			}
		}
		if (Operators.CompareString(byKey.ToLower(), "true", TextCompare: false) == 0)
		{
			DialogResult dialogResult = MessageBox.Show("Initial data sync has already been completed. Do you want to Sync data again?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
			if (dialogResult != DialogResult.No && dialogResult == DialogResult.Yes)
			{
				ObjDal.UpdateRCMSKey("OnlineStoreInitialDataSynced", "Start");
				ObjDal.UpdateRCMSKey("OnlineStorePaginationOffset", Conversions.ToString(0));
			}
		}
	}
}
