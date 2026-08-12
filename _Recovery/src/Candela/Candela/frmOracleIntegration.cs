using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Data.OracleClient;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmOracleIntegration : Form, IGeneral
{
	private enum EnumTabOracleInt
	{
		pgPushDataTab,
		pgSearchTab
	}

	private enum ENEMSales
	{
		Id,
		Closing_Id,
		Branch_Id,
		Trans_Date,
		Branch_Code,
		Branch_Name,
		Closing_From_Date,
		Closing_To_Date,
		Customer_Code,
		Customer_Name,
		Sale_Type,
		Gross_Total,
		GST,
		Discount,
		Net_Amount,
		Edited
	}

	private enum enumMaster
	{
		BarnchCode,
		shop_name,
		ClosingDate,
		ClosingNO,
		PushedOn,
		PushedBy,
		Edited,
		CheckBox
	}

	private enum enumDetail
	{
		ClosingNo,
		BranchCode,
		SaleType,
		GrossTotal,
		GSt,
		Discount,
		NetAmount
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("tbpageORACLEIN")]
	private TabControl _tbpageORACLEIN;

	[AccessedThroughProperty("tbPushData")]
	private TabPage _tbPushData;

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

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("tbpageSearch")]
	private TabPage _tbpageSearch;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("GroupBox13")]
	private GroupBox _GroupBox13;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("GroupBox16")]
	private GroupBox _GroupBox16;

	[AccessedThroughProperty("lstShopInfo")]
	private uiListControl _lstShopInfo;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("dtpClosingFrom")]
	private DateTimePicker _dtpClosingFrom;

	[AccessedThroughProperty("btnGenerateVouchers")]
	private Button _btnGenerateVouchers;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("dtClosingUpto")]
	private DateTimePicker _dtClosingUpto;

	[AccessedThroughProperty("lstSearchShops")]
	private uiListControl _lstSearchShops;

	[AccessedThroughProperty("btnSearch")]
	private Button _btnSearch;

	[AccessedThroughProperty("GroupBox10")]
	private GroupBox _GroupBox10;

	[AccessedThroughProperty("optPushDate")]
	private RadioButton _optPushDate;

	[AccessedThroughProperty("optShopClosing")]
	private RadioButton _optShopClosing;

	[AccessedThroughProperty("dtpSearchFrom")]
	private DateTimePicker _dtpSearchFrom;

	[AccessedThroughProperty("GroupBox12")]
	private GroupBox _GroupBox12;

	[AccessedThroughProperty("UiCtrlGridBar3")]
	private uiCtrlGridBar _UiCtrlGridBar3;

	[AccessedThroughProperty("grdPendingSales")]
	private GridEX _grdPendingSales;

	[AccessedThroughProperty("dtpSearchTo")]
	private DateTimePicker _dtpSearchTo;

	[AccessedThroughProperty("GroupBox5")]
	private GroupBox _GroupBox5;

	[AccessedThroughProperty("optToClosingDate")]
	private RadioButton _optToClosingDate;

	[AccessedThroughProperty("optFromClosingDate")]
	private RadioButton _optFromClosingDate;

	[AccessedThroughProperty("grpTimeRange")]
	private GroupBox _grpTimeRange;

	[AccessedThroughProperty("chkTimeRange")]
	private CheckBox _chkTimeRange;

	[AccessedThroughProperty("dtpToTime")]
	private DateTimePicker _dtpToTime;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("dtpFromTime")]
	private DateTimePicker _dtpFromTime;

	[AccessedThroughProperty("GroupBox6")]
	private GroupBox _GroupBox6;

	[AccessedThroughProperty("GroupBox7")]
	private GroupBox _GroupBox7;

	[AccessedThroughProperty("chkSearchTime")]
	private CheckBox _chkSearchTime;

	[AccessedThroughProperty("dtpSearchPushedToTime")]
	private DateTimePicker _dtpSearchPushedToTime;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("dtpSearchPushedFromTime")]
	private DateTimePicker _dtpSearchPushedFromTime;

	[AccessedThroughProperty("optSearchToDate")]
	private RadioButton _optSearchToDate;

	[AccessedThroughProperty("GroupBox8")]
	private GroupBox _GroupBox8;

	[AccessedThroughProperty("dtpSearchPushedFrom")]
	private DateTimePicker _dtpSearchPushedFrom;

	[AccessedThroughProperty("optSearchFromDate")]
	private RadioButton _optSearchFromDate;

	[AccessedThroughProperty("GroupBox9")]
	private GroupBox _GroupBox9;

	[AccessedThroughProperty("dtpSearchPushedTo")]
	private DateTimePicker _dtpSearchPushedTo;

	[AccessedThroughProperty("GroupBox11")]
	private GroupBox _GroupBox11;

	private NameValueCollection mobjControlList;

	internal virtual TabControl tbpageORACLEIN
	{
		[DebuggerNonUserCode]
		get
		{
			return _tbpageORACLEIN;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			TabControlEventHandler value2 = tbpageORACLEIN_Selected;
			if (_tbpageORACLEIN != null)
			{
				_tbpageORACLEIN.Selected -= value2;
			}
			_tbpageORACLEIN = value;
			if (_tbpageORACLEIN != null)
			{
				_tbpageORACLEIN.Selected += value2;
			}
		}
	}

	internal virtual TabPage tbPushData
	{
		[DebuggerNonUserCode]
		get
		{
			return _tbPushData;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_tbPushData = value;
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
			_btnFirst = value;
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
			_btnPrevious = value;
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
			EventHandler value2 = btnDelete_Click;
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
			_btnNext = value;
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
			_btnUpdate = value;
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
			_btnLast = value;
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
			_btnNew = value;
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

	internal virtual TabPage tbpageSearch
	{
		[DebuggerNonUserCode]
		get
		{
			return _tbpageSearch;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_tbpageSearch = value;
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

	internal virtual GroupBox GroupBox13
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox13;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox13 = value;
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
			_grdAllRecords = value;
		}
	}

	internal virtual GroupBox GroupBox16
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox16;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox16 = value;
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

	internal virtual DateTimePicker dtpClosingFrom
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpClosingFrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpClosingFrom = value;
		}
	}

	internal virtual Button btnGenerateVouchers
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnGenerateVouchers;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnGenerateVouchers_Click;
			if (_btnGenerateVouchers != null)
			{
				_btnGenerateVouchers.Click -= value2;
			}
			_btnGenerateVouchers = value;
			if (_btnGenerateVouchers != null)
			{
				_btnGenerateVouchers.Click += value2;
			}
		}
	}

	internal virtual GroupBox GroupBox4
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox4 = value;
		}
	}

	internal virtual DateTimePicker dtClosingUpto
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtClosingUpto;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtClosingUpto = value;
		}
	}

	internal virtual uiListControl lstSearchShops
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstSearchShops;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lstSearchShops = value;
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

	internal virtual GroupBox GroupBox10
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox10 = value;
		}
	}

	internal virtual RadioButton optPushDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _optPushDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optPushDate = value;
		}
	}

	internal virtual RadioButton optShopClosing
	{
		[DebuggerNonUserCode]
		get
		{
			return _optShopClosing;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optShopClosing = value;
		}
	}

	internal virtual DateTimePicker dtpSearchFrom
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpSearchFrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpSearchFrom = value;
		}
	}

	internal virtual GroupBox GroupBox12
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox12;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox12 = value;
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

	internal virtual GridEX grdPendingSales
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdPendingSales;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grdPendingSales = value;
		}
	}

	internal virtual DateTimePicker dtpSearchTo
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpSearchTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpSearchTo = value;
		}
	}

	internal virtual GroupBox GroupBox5
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox5 = value;
		}
	}

	internal virtual RadioButton optToClosingDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _optToClosingDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optToClosingDate = value;
		}
	}

	internal virtual RadioButton optFromClosingDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _optFromClosingDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optFromClosingDate = value;
		}
	}

	internal virtual GroupBox grpTimeRange
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpTimeRange;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpTimeRange = value;
		}
	}

	internal virtual CheckBox chkTimeRange
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkTimeRange;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkTimeRange = value;
		}
	}

	internal virtual DateTimePicker dtpToTime
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpToTime;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpToTime = value;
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

	internal virtual DateTimePicker dtpFromTime
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpFromTime;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpFromTime = value;
		}
	}

	internal virtual GroupBox GroupBox6
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox6 = value;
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

	internal virtual CheckBox chkSearchTime
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkSearchTime;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkSearchTime = value;
		}
	}

	internal virtual DateTimePicker dtpSearchPushedToTime
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpSearchPushedToTime;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpSearchPushedToTime = value;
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

	internal virtual DateTimePicker dtpSearchPushedFromTime
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpSearchPushedFromTime;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpSearchPushedFromTime = value;
		}
	}

	internal virtual RadioButton optSearchToDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _optSearchToDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optSearchToDate = value;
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

	internal virtual DateTimePicker dtpSearchPushedFrom
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpSearchPushedFrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpSearchPushedFrom = value;
		}
	}

	internal virtual RadioButton optSearchFromDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _optSearchFromDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optSearchFromDate = value;
		}
	}

	internal virtual GroupBox GroupBox9
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox9 = value;
		}
	}

	internal virtual DateTimePicker dtpSearchPushedTo
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpSearchPushedTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpSearchPushedTo = value;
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

	[DebuggerNonUserCode]
	public frmOracleIntegration()
	{
		base.KeyDown += frmOracleIntegration_KeyDown;
		base.Load += frmOracleIntegration_Load;
		__ENCAddToList(this);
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
		this.tbpageORACLEIN = new System.Windows.Forms.TabControl();
		this.tbPushData = new System.Windows.Forms.TabPage();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.GroupBox12 = new System.Windows.Forms.GroupBox();
		this.UiCtrlGridBar3 = new Candela.uiCtrlGridBar();
		this.grdPendingSales = new Janus.Windows.GridEX.GridEX();
		this.GroupBox16 = new System.Windows.Forms.GroupBox();
		this.GroupBox5 = new System.Windows.Forms.GroupBox();
		this.grpTimeRange = new System.Windows.Forms.GroupBox();
		this.chkTimeRange = new System.Windows.Forms.CheckBox();
		this.dtpToTime = new System.Windows.Forms.DateTimePicker();
		this.Label4 = new System.Windows.Forms.Label();
		this.dtpFromTime = new System.Windows.Forms.DateTimePicker();
		this.optToClosingDate = new System.Windows.Forms.RadioButton();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.dtpClosingFrom = new System.Windows.Forms.DateTimePicker();
		this.optFromClosingDate = new System.Windows.Forms.RadioButton();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.dtClosingUpto = new System.Windows.Forms.DateTimePicker();
		this.btnGenerateVouchers = new System.Windows.Forms.Button();
		this.lstShopInfo = new Candela.uiListControl();
		this.tbpageSearch = new System.Windows.Forms.TabPage();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.GroupBox13 = new System.Windows.Forms.GroupBox();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.lstSearchShops = new Candela.uiListControl();
		this.btnSearch = new System.Windows.Forms.Button();
		this.GroupBox10 = new System.Windows.Forms.GroupBox();
		this.dtpSearchTo = new System.Windows.Forms.DateTimePicker();
		this.optPushDate = new System.Windows.Forms.RadioButton();
		this.optShopClosing = new System.Windows.Forms.RadioButton();
		this.dtpSearchFrom = new System.Windows.Forms.DateTimePicker();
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
		this.GroupBox6 = new System.Windows.Forms.GroupBox();
		this.GroupBox7 = new System.Windows.Forms.GroupBox();
		this.chkSearchTime = new System.Windows.Forms.CheckBox();
		this.dtpSearchPushedToTime = new System.Windows.Forms.DateTimePicker();
		this.Label1 = new System.Windows.Forms.Label();
		this.dtpSearchPushedFromTime = new System.Windows.Forms.DateTimePicker();
		this.optSearchToDate = new System.Windows.Forms.RadioButton();
		this.GroupBox8 = new System.Windows.Forms.GroupBox();
		this.dtpSearchPushedFrom = new System.Windows.Forms.DateTimePicker();
		this.optSearchFromDate = new System.Windows.Forms.RadioButton();
		this.GroupBox9 = new System.Windows.Forms.GroupBox();
		this.dtpSearchPushedTo = new System.Windows.Forms.DateTimePicker();
		this.GroupBox11 = new System.Windows.Forms.GroupBox();
		this.tbpageORACLEIN.SuspendLayout();
		this.tbPushData.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		this.GroupBox12.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdPendingSales).BeginInit();
		this.GroupBox16.SuspendLayout();
		this.GroupBox5.SuspendLayout();
		this.grpTimeRange.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.GroupBox4.SuspendLayout();
		this.tbpageSearch.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.GroupBox13.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.GroupBox10.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.GroupBox6.SuspendLayout();
		this.GroupBox7.SuspendLayout();
		this.GroupBox8.SuspendLayout();
		this.GroupBox9.SuspendLayout();
		this.GroupBox11.SuspendLayout();
		this.SuspendLayout();
		this.tbpageORACLEIN.Controls.Add(this.tbPushData);
		this.tbpageORACLEIN.Controls.Add(this.tbpageSearch);
		System.Windows.Forms.TabControl tabControl = this.tbpageORACLEIN;
		System.Drawing.Point location = new System.Drawing.Point(1, 2);
		tabControl.Location = location;
		this.tbpageORACLEIN.Name = "tbpageORACLEIN";
		this.tbpageORACLEIN.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabControl2 = this.tbpageORACLEIN;
		System.Drawing.Size size = new System.Drawing.Size(1029, 554);
		tabControl2.Size = size;
		this.tbpageORACLEIN.TabIndex = 31;
		this.tbPushData.Controls.Add(this.GroupBox2);
		System.Windows.Forms.TabPage tabPage = this.tbPushData;
		location = new System.Drawing.Point(4, 22);
		tabPage.Location = location;
		this.tbPushData.Name = "tbPushData";
		System.Windows.Forms.TabPage tabPage2 = this.tbPushData;
		System.Windows.Forms.Padding padding = new System.Windows.Forms.Padding(3);
		tabPage2.Padding = padding;
		System.Windows.Forms.TabPage tabPage3 = this.tbPushData;
		size = new System.Drawing.Size(1021, 528);
		tabPage3.Size = size;
		this.tbPushData.TabIndex = 0;
		this.tbPushData.Text = "Push sale's data to EBS";
		this.tbPushData.UseVisualStyleBackColor = true;
		this.GroupBox2.Controls.Add(this.GroupBox12);
		this.GroupBox2.Controls.Add(this.GroupBox16);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox2;
		location = new System.Drawing.Point(2, 2);
		groupBox.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox2;
		size = new System.Drawing.Size(1015, 522);
		groupBox2.Size = size;
		this.GroupBox2.TabIndex = 10;
		this.GroupBox2.TabStop = false;
		this.GroupBox12.Controls.Add(this.UiCtrlGridBar3);
		this.GroupBox12.Controls.Add(this.grdPendingSales);
		this.GroupBox12.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox12;
		location = new System.Drawing.Point(5, 219);
		groupBox3.Location = location;
		this.GroupBox12.Name = "GroupBox12";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox12;
		size = new System.Drawing.Size(1001, 297);
		groupBox4.Size = size;
		this.GroupBox12.TabIndex = 34;
		this.GroupBox12.TabStop = false;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar3;
		location = new System.Drawing.Point(6, 8);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar3.MyGrid = this.grdPendingSales;
		this.UiCtrlGridBar3.Name = "UiCtrlGridBar3";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar3;
		size = new System.Drawing.Size(989, 28);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar3.TabIndex = 0;
		this.UiCtrlGridBar3.TabStop = false;
		this.grdPendingSales.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdPendingSales.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdPendingSales.EmptyRows = true;
		this.grdPendingSales.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdPendingSales.GroupByBoxVisible = false;
		this.grdPendingSales.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdPendingSales;
		location = new System.Drawing.Point(6, 40);
		gridEX.Location = location;
		this.grdPendingSales.Name = "grdPendingSales";
		this.grdPendingSales.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdPendingSales;
		size = new System.Drawing.Size(989, 252);
		gridEX2.Size = size;
		this.grdPendingSales.TabIndex = 1;
		this.grdPendingSales.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdPendingSales.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.GroupBox16.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox16.Controls.Add(this.GroupBox5);
		this.GroupBox16.Controls.Add(this.lstShopInfo);
		this.GroupBox16.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox16;
		location = new System.Drawing.Point(6, 10);
		groupBox5.Location = location;
		this.GroupBox16.Name = "GroupBox16";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox16;
		size = new System.Drawing.Size(1001, 209);
		groupBox6.Size = size;
		this.GroupBox16.TabIndex = 33;
		this.GroupBox16.TabStop = false;
		this.GroupBox5.Controls.Add(this.grpTimeRange);
		this.GroupBox5.Controls.Add(this.optToClosingDate);
		this.GroupBox5.Controls.Add(this.GroupBox3);
		this.GroupBox5.Controls.Add(this.optFromClosingDate);
		this.GroupBox5.Controls.Add(this.GroupBox4);
		this.GroupBox5.Controls.Add(this.btnGenerateVouchers);
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox5;
		location = new System.Drawing.Point(6, 8);
		groupBox7.Location = location;
		this.GroupBox5.Name = "GroupBox5";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox5;
		size = new System.Drawing.Size(328, 193);
		groupBox8.Size = size;
		this.GroupBox5.TabIndex = 8;
		this.GroupBox5.TabStop = false;
		this.GroupBox5.Text = "Filter Criteria";
		this.grpTimeRange.BackColor = System.Drawing.SystemColors.Control;
		this.grpTimeRange.Controls.Add(this.chkTimeRange);
		this.grpTimeRange.Controls.Add(this.dtpToTime);
		this.grpTimeRange.Controls.Add(this.Label4);
		this.grpTimeRange.Controls.Add(this.dtpFromTime);
		System.Windows.Forms.GroupBox groupBox9 = this.grpTimeRange;
		location = new System.Drawing.Point(21, 105);
		groupBox9.Location = location;
		this.grpTimeRange.Name = "grpTimeRange";
		System.Windows.Forms.GroupBox groupBox10 = this.grpTimeRange;
		size = new System.Drawing.Size(301, 51);
		groupBox10.Size = size;
		this.grpTimeRange.TabIndex = 9;
		this.grpTimeRange.TabStop = false;
		this.grpTimeRange.Text = "Time Range";
		System.Windows.Forms.CheckBox checkBox = this.chkTimeRange;
		location = new System.Drawing.Point(83, 0);
		checkBox.Location = location;
		this.chkTimeRange.Name = "chkTimeRange";
		System.Windows.Forms.CheckBox checkBox2 = this.chkTimeRange;
		size = new System.Drawing.Size(19, 18);
		checkBox2.Size = size;
		this.chkTimeRange.TabIndex = 3;
		this.chkTimeRange.UseVisualStyleBackColor = true;
		this.dtpToTime.Format = System.Windows.Forms.DateTimePickerFormat.Time;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpToTime;
		location = new System.Drawing.Point(166, 20);
		dateTimePicker.Location = location;
		this.dtpToTime.Name = "dtpToTime";
		this.dtpToTime.ShowUpDown = true;
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpToTime;
		size = new System.Drawing.Size(124, 21);
		dateTimePicker2.Size = size;
		this.dtpToTime.TabIndex = 2;
		this.Label4.AutoSize = true;
		System.Windows.Forms.Label label = this.Label4;
		location = new System.Drawing.Point(144, 20);
		label.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label2 = this.Label4;
		size = new System.Drawing.Size(14, 13);
		label2.Size = size;
		this.Label4.TabIndex = 1;
		this.Label4.Text = "_";
		this.dtpFromTime.Format = System.Windows.Forms.DateTimePickerFormat.Time;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpFromTime;
		location = new System.Drawing.Point(15, 20);
		dateTimePicker3.Location = location;
		this.dtpFromTime.Name = "dtpFromTime";
		this.dtpFromTime.ShowUpDown = true;
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtpFromTime;
		size = new System.Drawing.Size(121, 21);
		dateTimePicker4.Size = size;
		this.dtpFromTime.TabIndex = 0;
		this.optToClosingDate.AutoSize = true;
		this.optToClosingDate.Checked = true;
		System.Windows.Forms.RadioButton radioButton = this.optToClosingDate;
		location = new System.Drawing.Point(154, 24);
		radioButton.Location = location;
		this.optToClosingDate.Name = "optToClosingDate";
		System.Windows.Forms.RadioButton radioButton2 = this.optToClosingDate;
		size = new System.Drawing.Size(116, 17);
		radioButton2.Size = size;
		this.optToClosingDate.TabIndex = 10;
		this.optToClosingDate.TabStop = true;
		this.optToClosingDate.Text = "To Closing Date";
		this.optToClosingDate.UseVisualStyleBackColor = true;
		this.GroupBox3.Controls.Add(this.dtpClosingFrom);
		System.Windows.Forms.GroupBox groupBox11 = this.GroupBox3;
		location = new System.Drawing.Point(21, 47);
		groupBox11.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox12 = this.GroupBox3;
		size = new System.Drawing.Size(147, 52);
		groupBox12.Size = size;
		this.GroupBox3.TabIndex = 4;
		this.GroupBox3.TabStop = false;
		this.GroupBox3.Text = "From";
		this.dtpClosingFrom.Checked = false;
		this.dtpClosingFrom.CustomFormat = "dd/MM/yyyy";
		this.dtpClosingFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker5 = this.dtpClosingFrom;
		location = new System.Drawing.Point(15, 20);
		dateTimePicker5.Location = location;
		this.dtpClosingFrom.Name = "dtpClosingFrom";
		this.dtpClosingFrom.ShowCheckBox = true;
		System.Windows.Forms.DateTimePicker dateTimePicker6 = this.dtpClosingFrom;
		size = new System.Drawing.Size(121, 21);
		dateTimePicker6.Size = size;
		this.dtpClosingFrom.TabIndex = 0;
		this.optFromClosingDate.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton3 = this.optFromClosingDate;
		location = new System.Drawing.Point(17, 24);
		radioButton3.Location = location;
		this.optFromClosingDate.Name = "optFromClosingDate";
		System.Windows.Forms.RadioButton radioButton4 = this.optFromClosingDate;
		size = new System.Drawing.Size(131, 17);
		radioButton4.Size = size;
		this.optFromClosingDate.TabIndex = 9;
		this.optFromClosingDate.Text = "From Closing Date";
		this.optFromClosingDate.UseVisualStyleBackColor = true;
		this.GroupBox4.Controls.Add(this.dtClosingUpto);
		System.Windows.Forms.GroupBox groupBox13 = this.GroupBox4;
		location = new System.Drawing.Point(175, 47);
		groupBox13.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox14 = this.GroupBox4;
		size = new System.Drawing.Size(147, 53);
		groupBox14.Size = size;
		this.GroupBox4.TabIndex = 5;
		this.GroupBox4.TabStop = false;
		this.GroupBox4.Text = "To";
		this.dtClosingUpto.CustomFormat = "dd-MMM-yyyy";
		this.dtClosingUpto.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker7 = this.dtClosingUpto;
		location = new System.Drawing.Point(12, 22);
		dateTimePicker7.Location = location;
		this.dtClosingUpto.Name = "dtClosingUpto";
		System.Windows.Forms.DateTimePicker dateTimePicker8 = this.dtClosingUpto;
		size = new System.Drawing.Size(124, 21);
		dateTimePicker8.Size = size;
		this.dtClosingUpto.TabIndex = 0;
		System.Windows.Forms.Button button = this.btnGenerateVouchers;
		location = new System.Drawing.Point(199, 159);
		button.Location = location;
		this.btnGenerateVouchers.Name = "btnGenerateVouchers";
		System.Windows.Forms.Button button2 = this.btnGenerateVouchers;
		size = new System.Drawing.Size(122, 30);
		button2.Size = size;
		this.btnGenerateVouchers.TabIndex = 6;
		this.btnGenerateVouchers.Text = "Generate >>>>";
		this.btnGenerateVouchers.UseVisualStyleBackColor = true;
		this.lstShopInfo.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstShopInfo.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstShopInfo.BackColor = System.Drawing.Color.Transparent;
		this.lstShopInfo.disableWhenChecked = false;
		this.lstShopInfo.HeadingLabelName = null;
		this.lstShopInfo.HeadingText = "Shop Info";
		Candela.uiListControl obj = this.lstShopInfo;
		location = new System.Drawing.Point(643, 10);
		obj.Location = location;
		this.lstShopInfo.Name = "lstShopInfo";
		this.lstShopInfo.ShopOwnerID = null;
		this.lstShopInfo.ShowAddNewButton = false;
		this.lstShopInfo.ShowFilterButton = true;
		this.lstShopInfo.ShowInverse = true;
		this.lstShopInfo.ShowMagnifierButton = false;
		this.lstShopInfo.ShowNoCheck = false;
		this.lstShopInfo.ShowResetAllButton = false;
		this.lstShopInfo.ShowSelectall = true;
		Candela.uiListControl obj2 = this.lstShopInfo;
		size = new System.Drawing.Size(352, 188);
		obj2.Size = size;
		this.lstShopInfo.TabIndex = 7;
		this.lstShopInfo.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		this.tbpageSearch.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPage4 = this.tbpageSearch;
		location = new System.Drawing.Point(4, 22);
		tabPage4.Location = location;
		this.tbpageSearch.Name = "tbpageSearch";
		System.Windows.Forms.TabPage tabPage5 = this.tbpageSearch;
		padding = new System.Windows.Forms.Padding(3);
		tabPage5.Padding = padding;
		System.Windows.Forms.TabPage tabPage6 = this.tbpageSearch;
		size = new System.Drawing.Size(1021, 528);
		tabPage6.Size = size;
		this.tbpageSearch.TabIndex = 1;
		this.tbpageSearch.Text = "Search pushed data";
		this.tbpageSearch.UseVisualStyleBackColor = true;
		this.GroupBox1.Controls.Add(this.GroupBox11);
		this.GroupBox1.Controls.Add(this.GroupBox13);
		this.GroupBox1.Controls.Add(this.lstSearchShops);
		this.GroupBox1.Controls.Add(this.btnSearch);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox15 = this.GroupBox1;
		location = new System.Drawing.Point(3, 4);
		groupBox15.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox16 = this.GroupBox1;
		size = new System.Drawing.Size(1013, 522);
		groupBox16.Size = size;
		this.GroupBox1.TabIndex = 11;
		this.GroupBox1.TabStop = false;
		this.GroupBox13.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox13.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox13.Controls.Add(this.grdAllRecords);
		System.Windows.Forms.GroupBox groupBox17 = this.GroupBox13;
		location = new System.Drawing.Point(8, 219);
		groupBox17.Location = location;
		this.GroupBox13.Name = "GroupBox13";
		System.Windows.Forms.GroupBox groupBox18 = this.GroupBox13;
		size = new System.Drawing.Size(1001, 299);
		groupBox18.Size = size;
		this.GroupBox13.TabIndex = 33;
		this.GroupBox13.TabStop = false;
		Candela.uiCtrlGridBar uiCtrlGridBar4 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(6, 13);
		uiCtrlGridBar4.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar5 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(989, 28);
		uiCtrlGridBar5.Size = size;
		this.UiCtrlGridBar1.TabIndex = 0;
		this.UiCtrlGridBar1.TabStop = false;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX3 = this.grdAllRecords;
		location = new System.Drawing.Point(6, 45);
		gridEX3.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX4 = this.grdAllRecords;
		size = new System.Drawing.Size(989, 249);
		gridEX4.Size = size;
		this.grdAllRecords.TabIndex = 1;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.lstSearchShops.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstSearchShops.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstSearchShops.BackColor = System.Drawing.Color.Transparent;
		this.lstSearchShops.disableWhenChecked = false;
		this.lstSearchShops.HeadingLabelName = null;
		this.lstSearchShops.HeadingText = "Shop Info";
		Candela.uiListControl obj3 = this.lstSearchShops;
		location = new System.Drawing.Point(8, 13);
		obj3.Location = location;
		this.lstSearchShops.Name = "lstSearchShops";
		this.lstSearchShops.ShopOwnerID = null;
		this.lstSearchShops.ShowAddNewButton = false;
		this.lstSearchShops.ShowFilterButton = true;
		this.lstSearchShops.ShowInverse = true;
		this.lstSearchShops.ShowMagnifierButton = false;
		this.lstSearchShops.ShowNoCheck = false;
		this.lstSearchShops.ShowResetAllButton = false;
		this.lstSearchShops.ShowSelectall = true;
		Candela.uiListControl obj4 = this.lstSearchShops;
		size = new System.Drawing.Size(307, 200);
		obj4.Size = size;
		this.lstSearchShops.TabIndex = 4;
		this.lstSearchShops.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ShopSearchHelp;
		System.Windows.Forms.Button button3 = this.btnSearch;
		location = new System.Drawing.Point(873, 173);
		button3.Location = location;
		this.btnSearch.Name = "btnSearch";
		System.Windows.Forms.Button button4 = this.btnSearch;
		size = new System.Drawing.Size(120, 29);
		button4.Size = size;
		this.btnSearch.TabIndex = 7;
		this.btnSearch.Text = "Search >>>>";
		this.btnSearch.UseVisualStyleBackColor = true;
		this.GroupBox10.Controls.Add(this.dtpSearchTo);
		this.GroupBox10.Controls.Add(this.dtpSearchFrom);
		System.Windows.Forms.GroupBox groupBox19 = this.GroupBox10;
		location = new System.Drawing.Point(299, 42);
		groupBox19.Location = location;
		this.GroupBox10.Name = "GroupBox10";
		System.Windows.Forms.GroupBox groupBox20 = this.GroupBox10;
		size = new System.Drawing.Size(127, 143);
		groupBox20.Size = size;
		this.GroupBox10.TabIndex = 5;
		this.GroupBox10.TabStop = false;
		this.GroupBox10.Text = "Pushed Date";
		this.dtpSearchTo.CustomFormat = "dd-MMM-yyyy";
		this.dtpSearchTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker9 = this.dtpSearchTo;
		location = new System.Drawing.Point(6, 104);
		dateTimePicker9.Location = location;
		this.dtpSearchTo.Name = "dtpSearchTo";
		System.Windows.Forms.DateTimePicker dateTimePicker10 = this.dtpSearchTo;
		size = new System.Drawing.Size(116, 20);
		dateTimePicker10.Size = size;
		this.dtpSearchTo.TabIndex = 3;
		this.optPushDate.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton5 = this.optPushDate;
		location = new System.Drawing.Point(302, 12);
		radioButton5.Location = location;
		this.optPushDate.Name = "optPushDate";
		System.Windows.Forms.RadioButton radioButton6 = this.optPushDate;
		size = new System.Drawing.Size(75, 17);
		radioButton6.Size = size;
		this.optPushDate.TabIndex = 1;
		this.optPushDate.Text = "Push Date";
		this.optPushDate.UseVisualStyleBackColor = true;
		this.optShopClosing.AutoSize = true;
		this.optShopClosing.Checked = true;
		System.Windows.Forms.RadioButton radioButton7 = this.optShopClosing;
		location = new System.Drawing.Point(12, 17);
		radioButton7.Location = location;
		this.optShopClosing.Name = "optShopClosing";
		System.Windows.Forms.RadioButton radioButton8 = this.optShopClosing;
		size = new System.Drawing.Size(87, 17);
		radioButton8.Size = size;
		this.optShopClosing.TabIndex = 0;
		this.optShopClosing.TabStop = true;
		this.optShopClosing.Text = "Shop Closing";
		this.optShopClosing.UseVisualStyleBackColor = true;
		this.dtpSearchFrom.CustomFormat = "dd-MMM-yyyy";
		this.dtpSearchFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker11 = this.dtpSearchFrom;
		location = new System.Drawing.Point(6, 74);
		dateTimePicker11.Location = location;
		this.dtpSearchFrom.Name = "dtpSearchFrom";
		System.Windows.Forms.DateTimePicker dateTimePicker12 = this.dtpSearchFrom;
		size = new System.Drawing.Size(116, 20);
		dateTimePicker12.Size = size;
		this.dtpSearchFrom.TabIndex = 2;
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
		System.Windows.Forms.Panel panel = this.Panel1;
		location = new System.Drawing.Point(4, 556);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		padding = new System.Windows.Forms.Padding(0);
		panel2.Margin = padding;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		size = new System.Drawing.Size(1022, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 30;
		System.Windows.Forms.Button button5 = this.btnExit;
		location = new System.Drawing.Point(969, 0);
		button5.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button6 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button6.Size = size;
		this.btnExit.TabIndex = 9;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		this.btnFirst.Enabled = false;
		System.Windows.Forms.Button button7 = this.btnFirst;
		location = new System.Drawing.Point(12, 0);
		button7.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button8 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button8.Size = size;
		this.btnFirst.TabIndex = 0;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		this.btnCancel.Enabled = false;
		System.Windows.Forms.Button button9 = this.btnCancel;
		location = new System.Drawing.Point(565, 0);
		button9.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button10 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button10.Size = size;
		this.btnCancel.TabIndex = 8;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		this.btnPrevious.Enabled = false;
		System.Windows.Forms.Button button11 = this.btnPrevious;
		location = new System.Drawing.Point(66, 0);
		button11.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button12 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button12.Size = size;
		this.btnPrevious.TabIndex = 1;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button13 = this.btnDelete;
		location = new System.Drawing.Point(511, 0);
		button13.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button14 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button14.Size = size;
		this.btnDelete.TabIndex = 7;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		this.btnNext.Enabled = false;
		System.Windows.Forms.Button button15 = this.btnNext;
		location = new System.Drawing.Point(120, 0);
		button15.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button16 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button16.Size = size;
		this.btnNext.TabIndex = 2;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		this.btnUpdate.Enabled = false;
		System.Windows.Forms.Button button17 = this.btnUpdate;
		location = new System.Drawing.Point(457, 0);
		button17.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button18 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button18.Size = size;
		this.btnUpdate.TabIndex = 6;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		this.btnLast.Enabled = false;
		System.Windows.Forms.Button button19 = this.btnLast;
		location = new System.Drawing.Point(174, 0);
		button19.Location = location;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button20 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button20.Size = size;
		this.btnLast.TabIndex = 3;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		this.btnSave.Enabled = false;
		System.Windows.Forms.Button button21 = this.btnSave;
		location = new System.Drawing.Point(403, 0);
		button21.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button22 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button22.Size = size;
		this.btnSave.TabIndex = 5;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		this.btnNew.Enabled = false;
		System.Windows.Forms.Button button23 = this.btnNew;
		location = new System.Drawing.Point(349, 0);
		button23.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button24 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button24.Size = size;
		this.btnNew.TabIndex = 4;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		this.GroupBox6.Controls.Add(this.GroupBox7);
		this.GroupBox6.Controls.Add(this.optSearchToDate);
		this.GroupBox6.Controls.Add(this.GroupBox8);
		this.GroupBox6.Controls.Add(this.optSearchFromDate);
		this.GroupBox6.Controls.Add(this.GroupBox9);
		System.Windows.Forms.GroupBox groupBox21 = this.GroupBox6;
		location = new System.Drawing.Point(6, 40);
		groupBox21.Location = location;
		this.GroupBox6.Name = "GroupBox6";
		System.Windows.Forms.GroupBox groupBox22 = this.GroupBox6;
		size = new System.Drawing.Size(291, 143);
		groupBox22.Size = size;
		this.GroupBox6.TabIndex = 34;
		this.GroupBox6.TabStop = false;
		this.GroupBox7.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox7.Controls.Add(this.chkSearchTime);
		this.GroupBox7.Controls.Add(this.dtpSearchPushedToTime);
		this.GroupBox7.Controls.Add(this.Label1);
		this.GroupBox7.Controls.Add(this.dtpSearchPushedFromTime);
		System.Windows.Forms.GroupBox groupBox23 = this.GroupBox7;
		location = new System.Drawing.Point(10, 92);
		groupBox23.Location = location;
		this.GroupBox7.Name = "GroupBox7";
		System.Windows.Forms.GroupBox groupBox24 = this.GroupBox7;
		size = new System.Drawing.Size(277, 46);
		groupBox24.Size = size;
		this.GroupBox7.TabIndex = 9;
		this.GroupBox7.TabStop = false;
		this.GroupBox7.Text = "Time Range";
		System.Windows.Forms.CheckBox checkBox3 = this.chkSearchTime;
		location = new System.Drawing.Point(83, 0);
		checkBox3.Location = location;
		this.chkSearchTime.Name = "chkSearchTime";
		System.Windows.Forms.CheckBox checkBox4 = this.chkSearchTime;
		size = new System.Drawing.Size(19, 18);
		checkBox4.Size = size;
		this.chkSearchTime.TabIndex = 3;
		this.chkSearchTime.UseVisualStyleBackColor = true;
		this.dtpSearchPushedToTime.Format = System.Windows.Forms.DateTimePickerFormat.Time;
		System.Windows.Forms.DateTimePicker dateTimePicker13 = this.dtpSearchPushedToTime;
		location = new System.Drawing.Point(152, 19);
		dateTimePicker13.Location = location;
		this.dtpSearchPushedToTime.Name = "dtpSearchPushedToTime";
		this.dtpSearchPushedToTime.ShowUpDown = true;
		System.Windows.Forms.DateTimePicker dateTimePicker14 = this.dtpSearchPushedToTime;
		size = new System.Drawing.Size(114, 20);
		dateTimePicker14.Size = size;
		this.dtpSearchPushedToTime.TabIndex = 2;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label1;
		location = new System.Drawing.Point(130, 20);
		label3.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label4 = this.Label1;
		size = new System.Drawing.Size(13, 13);
		label4.Size = size;
		this.Label1.TabIndex = 1;
		this.Label1.Text = "_";
		this.dtpSearchPushedFromTime.Format = System.Windows.Forms.DateTimePickerFormat.Time;
		System.Windows.Forms.DateTimePicker dateTimePicker15 = this.dtpSearchPushedFromTime;
		location = new System.Drawing.Point(8, 19);
		dateTimePicker15.Location = location;
		this.dtpSearchPushedFromTime.Name = "dtpSearchPushedFromTime";
		this.dtpSearchPushedFromTime.ShowUpDown = true;
		System.Windows.Forms.DateTimePicker dateTimePicker16 = this.dtpSearchPushedFromTime;
		size = new System.Drawing.Size(106, 20);
		dateTimePicker16.Size = size;
		this.dtpSearchPushedFromTime.TabIndex = 0;
		this.optSearchToDate.AutoSize = true;
		this.optSearchToDate.Checked = true;
		System.Windows.Forms.RadioButton radioButton9 = this.optSearchToDate;
		location = new System.Drawing.Point(143, 20);
		radioButton9.Location = location;
		this.optSearchToDate.Name = "optSearchToDate";
		System.Windows.Forms.RadioButton radioButton10 = this.optSearchToDate;
		size = new System.Drawing.Size(101, 17);
		radioButton10.Size = size;
		this.optSearchToDate.TabIndex = 10;
		this.optSearchToDate.TabStop = true;
		this.optSearchToDate.Text = "To Closing Date";
		this.optSearchToDate.UseVisualStyleBackColor = true;
		this.GroupBox8.Controls.Add(this.dtpSearchPushedFrom);
		System.Windows.Forms.GroupBox groupBox25 = this.GroupBox8;
		location = new System.Drawing.Point(10, 43);
		groupBox25.Location = location;
		this.GroupBox8.Name = "GroupBox8";
		System.Windows.Forms.GroupBox groupBox26 = this.GroupBox8;
		size = new System.Drawing.Size(136, 48);
		groupBox26.Size = size;
		this.GroupBox8.TabIndex = 4;
		this.GroupBox8.TabStop = false;
		this.GroupBox8.Text = "From";
		this.dtpSearchPushedFrom.Checked = false;
		this.dtpSearchPushedFrom.CustomFormat = "dd/MM/yyyy";
		this.dtpSearchPushedFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker17 = this.dtpSearchPushedFrom;
		location = new System.Drawing.Point(8, 17);
		dateTimePicker17.Location = location;
		this.dtpSearchPushedFrom.Name = "dtpSearchPushedFrom";
		this.dtpSearchPushedFrom.ShowCheckBox = true;
		System.Windows.Forms.DateTimePicker dateTimePicker18 = this.dtpSearchPushedFrom;
		size = new System.Drawing.Size(106, 20);
		dateTimePicker18.Size = size;
		this.dtpSearchPushedFrom.TabIndex = 0;
		this.optSearchFromDate.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton11 = this.optSearchFromDate;
		location = new System.Drawing.Point(13, 19);
		radioButton11.Location = location;
		this.optSearchFromDate.Name = "optSearchFromDate";
		System.Windows.Forms.RadioButton radioButton12 = this.optSearchFromDate;
		size = new System.Drawing.Size(111, 17);
		radioButton12.Size = size;
		this.optSearchFromDate.TabIndex = 9;
		this.optSearchFromDate.Text = "From Closing Date";
		this.optSearchFromDate.UseVisualStyleBackColor = true;
		this.GroupBox9.Controls.Add(this.dtpSearchPushedTo);
		System.Windows.Forms.GroupBox groupBox27 = this.GroupBox9;
		location = new System.Drawing.Point(150, 43);
		groupBox27.Location = location;
		this.GroupBox9.Name = "GroupBox9";
		System.Windows.Forms.GroupBox groupBox28 = this.GroupBox9;
		size = new System.Drawing.Size(137, 48);
		groupBox28.Size = size;
		this.GroupBox9.TabIndex = 5;
		this.GroupBox9.TabStop = false;
		this.GroupBox9.Text = "To";
		this.dtpSearchPushedTo.CustomFormat = "dd-MMM-yyyy";
		this.dtpSearchPushedTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker19 = this.dtpSearchPushedTo;
		location = new System.Drawing.Point(12, 19);
		dateTimePicker19.Location = location;
		this.dtpSearchPushedTo.Name = "dtpSearchPushedTo";
		System.Windows.Forms.DateTimePicker dateTimePicker20 = this.dtpSearchPushedTo;
		size = new System.Drawing.Size(114, 20);
		dateTimePicker20.Size = size;
		this.dtpSearchPushedTo.TabIndex = 0;
		this.GroupBox11.Controls.Add(this.GroupBox6);
		this.GroupBox11.Controls.Add(this.optPushDate);
		this.GroupBox11.Controls.Add(this.optShopClosing);
		this.GroupBox11.Controls.Add(this.GroupBox10);
		System.Windows.Forms.GroupBox groupBox29 = this.GroupBox11;
		location = new System.Drawing.Point(333, 19);
		groupBox29.Location = location;
		this.GroupBox11.Name = "GroupBox11";
		System.Windows.Forms.GroupBox groupBox30 = this.GroupBox11;
		size = new System.Drawing.Size(432, 194);
		groupBox30.Size = size;
		this.GroupBox11.TabIndex = 35;
		this.GroupBox11.TabStop = false;
		this.GroupBox11.Text = "Search By Date";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1030, 605);
		this.ClientSize = size;
		this.Controls.Add(this.tbpageORACLEIN);
		this.Controls.Add(this.Panel1);
		this.KeyPreview = true;
		this.Name = "frmOracleIntegration";
		this.Text = "Candela RMS Integration With ORACLE EBS";
		this.tbpageORACLEIN.ResumeLayout(false);
		this.tbPushData.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox12.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdPendingSales).EndInit();
		this.GroupBox16.ResumeLayout(false);
		this.GroupBox5.ResumeLayout(false);
		this.GroupBox5.PerformLayout();
		this.grpTimeRange.ResumeLayout(false);
		this.grpTimeRange.PerformLayout();
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox4.ResumeLayout(false);
		this.tbpageSearch.ResumeLayout(false);
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox13.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.GroupBox10.ResumeLayout(false);
		this.Panel1.ResumeLayout(false);
		this.GroupBox6.ResumeLayout(false);
		this.GroupBox6.PerformLayout();
		this.GroupBox7.ResumeLayout(false);
		this.GroupBox7.PerformLayout();
		this.GroupBox8.ResumeLayout(false);
		this.GroupBox9.ResumeLayout(false);
		this.GroupBox11.ResumeLayout(false);
		this.GroupBox11.PerformLayout();
		this.ResumeLayout(false);
	}

	private void btnExit_Click(object sender, EventArgs e)
	{
		Close();
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			grdPendingSales.RootTable.Columns[0].Visible = false;
			grdPendingSales.RootTable.Columns[2].Visible = false;
			grdPendingSales.RootTable.Columns[1].Visible = false;
			grdPendingSales.RootTable.Columns[15].Visible = true;
			grdPendingSales.RootTable.Columns[8].Width = Conversions.ToInteger("60");
			grdPendingSales.RootTable.Columns[9].Width = Conversions.ToInteger("100");
			grdPendingSales.RootTable.Columns[5].Width = Conversions.ToInteger("100");
			grdPendingSales.RootTable.Columns[14].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdPendingSales.RootTable.Columns[11].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdPendingSales.RootTable.Columns[13].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdPendingSales.RootTable.Columns[12].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdPendingSales.RootTable.Columns[13].Width = Conversions.ToInteger("60");
			grdPendingSales.RootTable.Columns[11].AggregateFunction = AggregateFunction.Sum;
			grdPendingSales.RootTable.Columns[13].AggregateFunction = AggregateFunction.Sum;
			grdPendingSales.RootTable.Columns[12].AggregateFunction = AggregateFunction.Sum;
			grdPendingSales.RootTable.Columns[14].AggregateFunction = AggregateFunction.Sum;
			grdPendingSales.RootTable.Columns[11].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdPendingSales.RootTable.Columns[13].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdPendingSales.RootTable.Columns[12].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdPendingSales.RootTable.Columns[14].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdPendingSales.RootTable.Columns[3].FormatString = Conversions.ToString(Operators.ConcatenateObject(global::Utility.Utility.gstrDisplayDateFormat, " hh:mm:ss tt"));
			grdPendingSales.RootTable.Columns[6].FormatString = Conversions.ToString(Operators.ConcatenateObject(global::Utility.Utility.gstrDisplayDateFormat, " hh:mm:ss tt"));
			grdPendingSales.RootTable.Columns[7].FormatString = Conversions.ToString(Operators.ConcatenateObject(global::Utility.Utility.gstrDisplayDateFormat, " hh:mm:ss tt"));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	void IGeneral.ApplyGridSettings(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ApplyGridSettings
		this.ApplyGridSettings(Condition);
	}

	public void ApplySecurity(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
		try
		{
			if (Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.New.ToString(), TextCompare: false) == 0)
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
				btnDelete.Enabled = false;
				btnCancel.Enabled = false;
				SetNavigationButtons(global::Utility.Utility.EnumDataMode.Disabled);
			}
			else if (Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Edit.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = false;
				btnSave.Enabled = false;
				btnUpdate.Enabled = false;
				btnCancel.Enabled = false;
				if (mobjControlList["btnDelete"] == null)
				{
					btnDelete.Enabled = false;
				}
				else
				{
					btnDelete.Enabled = true;
				}
				SetNavigationButtons(global::Utility.Utility.EnumDataMode.Edit);
			}
			if (mobjControlList["btnExport"] == null)
			{
				UiCtrlGridBar1.btnExport.Enabled = false;
				UiCtrlGridBar1.btnCSV.Enabled = false;
			}
			if (mobjControlList["btnPrint"] == null)
			{
				UiCtrlGridBar1.btnPrint.Enabled = false;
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
	}

	void IGeneral.FillCombos(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in FillCombos
		this.FillCombos(Condition);
	}

	public void FillShops()
	{
		try
		{
			lstShopInfo.WhichHelp = uiListControl.enumWhichHelpForm._ShopSearchHelp;
			lstShopInfo.ShowMagnifierButton = true;
			lstShopInfo.ShowResetAllButton = true;
			lstShopInfo.ConfigureControl();
			lstSearchShops.WhichHelp = uiListControl.enumWhichHelpForm._ShopSearchHelp;
			lstSearchShops.ShowMagnifierButton = true;
			lstSearchShops.ShowResetAllButton = true;
			lstSearchShops.ConfigureControl();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private DateTime ReadLastTransferredDate()
	{
		string text = "";
		DateTime result = default(DateTime);
		try
		{
			DateTime dateTime = CBOCollectionDAL.GetServerDateTime().AddMonths(-1);
			dtpClosingFrom.Enabled = true;
			result = dateTime;
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(ex2.Message);
			ProjectData.ClearProjectError();
		}
		finally
		{
			text = null;
		}
		return result;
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
	}

	void IGeneral.GetAllRecords(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in GetAllRecords
		this.GetAllRecords(Condition);
	}

	public bool IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		try
		{
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		bool result = default(bool);
		return result;
	}

	bool IGeneral.IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in IsValidate
		return this.IsValidate(Mode, Condition);
	}

	private void PushSalesToORACLE()
	{
		string text = "";
		Cursor = Cursors.WaitCursor;
		checked
		{
			try
			{
				if (tbpageORACLEIN.SelectedIndex != 0 || grdPendingSales.DataSource == null || grdPendingSales.RecordCount <= 0 || 1 == 0)
				{
					return;
				}
				OracleConnection oracleConnection = new OracleConnection();
				oracleConnection = new OracleConnection(ReturnORACLEConnString());
				oracleConnection.Open();
				OracleTransaction oracleTransaction = oracleConnection.BeginTransaction();
				DataTable dataTable = (DataTable)grdPendingSales.DataSource;
				frmProgressBar_Dynamic frmProgressBar_Dynamic2 = (frmProgressBar_Dynamic)global::Utility.Utility.ShowProgressBar_Dynamic(Name, dataTable.Rows.Count, "Pushing Pending Sales To ORACLE ERP, Please Wait...");
				try
				{
					frmProgressBar_Dynamic2.PB.Maximum = dataTable.Rows.Count * 2;
					frmProgressBar_Dynamic2.PB.Style = ProgressBarStyle.Blocks;
					OracleCommand oracleCommand = oracleConnection.CreateCommand();
					foreach (DataRow row in dataTable.Rows)
					{
						frmProgressBar_Dynamic2.PB.Value++;
						Application.DoEvents();
						if (Operators.CompareString(row["Id"].ToString(), "TRUE", TextCompare: false) == 0)
						{
							oracleCommand.CommandText = "INSERT INTO CUST_AR_AUTO_INVOICE (CID,CLOSING_ID,BRANCH_ID,TRANS_DATE,BRANCH_CODE,CLOSING_FROM_DATE,CLOSING_TO_DATE,  CUSTOMER_CODE,CUSTOMER_Name,SALE_TYPE,GROSS_TOTAL,GST,DISCOUNT,NET_AMOUNT,Edited)  Values(" + row["Id"].ToString() + "," + row["Closing_Id"].ToString() + ", " + row["Branch_Id"].ToString() + ", to_date('" + row["Trans_Date"].ToString() + "','dd-mon-yyyy hh:mi:ss AM'), '" + row["Branch_Code"].ToString() + "', to_date('" + row["Closing_From_Date"].ToString() + "','dd-mon-yyyy hh:mi:ss AM'), to_date('" + row["Closing_To_Date"].ToString() + "','dd-mon-yyyy hh:mi:ss AM'), '" + row["Customer_Code"].ToString() + "','" + row["Customer_Name"].ToString() + "', '" + row["Sale_Type"].ToString() + "',  " + row["Gross_Total"].ToString() + " , " + row["GST"].ToString() + "," + row["Discount"].ToString() + ", " + row["Net_Amount"].ToString() + ",'" + row["Edited"].ToString() + "')";
						}
						else
						{
							oracleCommand.CommandText = "INSERT INTO CUST_AR_AUTO_INVOICE (CID,CLOSING_ID,BRANCH_ID,TRANS_DATE,BRANCH_CODE,CLOSING_FROM_DATE,CLOSING_TO_DATE,  CUSTOMER_CODE,CUSTOMER_Name,SALE_TYPE,GROSS_TOTAL,GST,DISCOUNT,NET_AMOUNT,Edited)  Values(" + row["Id"].ToString() + "," + row["Closing_Id"].ToString() + ", " + row["Branch_Id"].ToString() + ", to_date('" + row["Trans_Date"].ToString() + "','dd-mon-yyyy hh:mi:ss AM'), '" + row["Branch_Code"].ToString() + "', to_date('" + row["Closing_From_Date"].ToString() + "','dd-mon-yyyy hh:mi:ss AM'), to_date('" + row["Closing_To_Date"].ToString() + "','dd-mon-yyyy hh:mi:ss AM'), '" + row["Customer_Code"].ToString() + "','" + row["Customer_Name"].ToString() + "', '" + row["Sale_Type"].ToString() + "',  " + row["Gross_Total"].ToString() + " , " + row["GST"].ToString() + "," + row["Discount"].ToString() + ", " + row["Net_Amount"].ToString() + ",'" + row["Edited"].ToString() + "')";
						}
						oracleCommand.Transaction = oracleTransaction;
						oracleCommand.ExecuteNonQuery();
					}
					oracleTransaction.Commit();
					frmProgressBar_Dynamic2.Text = "Updating processed records status, Please Wait...";
					foreach (DataRow row2 in dataTable.Rows)
					{
						frmProgressBar_Dynamic2.PB.Value++;
						Application.DoEvents();
						text = "update dbo.CandelaSalesClosingSnap set Push_date=getdate(),push_by=" + ModUtlVariables.gObjUserInfo.UserID + " where Id=" + row2["Id"].ToString() + " and Closing_Id=" + row2["Closing_Id"].ToString() + " and Branch_Id=" + row2["Branch_Id"].ToString() + " ";
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, text.ToString(), null);
					}
					grdPendingSales.DataSource = null;
					frmProgressBar_Dynamic2.PB.Value = frmProgressBar_Dynamic2.PB.Maximum;
				}
				catch (SqlException ex)
				{
					ProjectData.SetProjectError(ex);
					SqlException ex2 = ex;
					oracleTransaction.Rollback();
					throw ex2;
				}
				catch (Exception ex3)
				{
					ProjectData.SetProjectError(ex3);
					Exception ex4 = ex3;
					oracleTransaction.Rollback();
					throw ex4;
				}
				finally
				{
					oracleConnection.Close();
					frmProgressBar_Dynamic2.Close();
				}
			}
			catch (Exception ex5)
			{
				ProjectData.SetProjectError(ex5);
				Exception ex6 = ex5;
				ModUtlGlobalFunctions.ShowErrorMessage(ex6.Message);
				ProjectData.ClearProjectError();
			}
			finally
			{
				Cursor = Cursors.Default;
			}
		}
	}

	public void ReSetControls(string Condition = "")
	{
	}

	void IGeneral.ReSetControls(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ReSetControls
		this.ReSetControls(Condition);
	}

	public bool Save(string Condition = "")
	{
		try
		{
			PushSalesToORACLE();
			bool result = default(bool);
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	bool IGeneral.Save(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Save
		return this.Save(Condition);
	}

	public void SetButtonImages()
	{
	}

	void IGeneral.SetButtonImages()
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetButtonImages
		this.SetButtonImages();
	}

	public void SetConfigurationBaseSetting()
	{
	}

	void IGeneral.SetConfigurationBaseSetting()
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetConfigurationBaseSetting
		this.SetConfigurationBaseSetting();
	}

	public void SetNavigationButtons(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
	}

	void IGeneral.SetNavigationButtons(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetNavigationButtons
		this.SetNavigationButtons(Mode, Condition);
	}

	public bool Update1(string Condition = "")
	{
		bool result = default(bool);
		return result;
	}

	bool IGeneral.Update(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Update1
		return this.Update1(Condition);
	}

	private string ReturnORACLEConnString()
	{
		string empty = string.Empty;
		try
		{
			return "Data Source=(DESCRIPTION=(ADDRESS_LIST=(ADDRESS=(PROTOCOL=TCP)(HOST=" + global::Utility.Utility.GetSystemConfigurationValue("Host") + ")(PORT=" + global::Utility.Utility.GetSystemConfigurationValue("PORT") + ")))(CONNECT_DATA=(SERVER=DEDICATED)(SERVICE_NAME= " + global::Utility.Utility.GetSystemConfigurationValue("SERVICE_NAME") + ")));User Id=" + global::Utility.Utility.GetSystemConfigurationValue("UserId") + " ;Password=" + global::Utility.Utility.GetSystemConfigurationValue("Password") + "";
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void frmOracleIntegration_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.Control & (e.KeyCode == Keys.D))
			{
				if (btnDelete.Enabled)
				{
					btnDelete_Click(null, null);
				}
			}
			else if ((e.Control & (e.KeyCode == Keys.X)) && btnExit.Enabled)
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
	}

	private void frmOracleIntegration_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			ApplySecurity(global::Utility.Utility.EnumDataMode.New);
			FillShops();
			dtpClosingFrom.Value = ReadLastTransferredDate();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnDelete_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				int num = 0;
				int num2 = 0;
				string empty = string.Empty;
				DataTable changes = ((DataTable)grdAllRecords.DataSource).GetChanges();
				empty = string.Empty;
				if (changes != null)
				{
					int num3 = changes.Rows.Count - 1;
					int num4 = 0;
					while (true)
					{
						int num5 = num4;
						int num6 = num3;
						if (num5 > num6)
						{
							break;
						}
						if (Operators.CompareString(changes.Rows[num4]["Edit"].ToString().ToUpper(), "True", TextCompare: false) == 0)
						{
							num2++;
						}
						num4++;
					}
				}
				if (num2 > 0)
				{
					DialogResult dialogResult = DialogResult.Yes;
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgDelete"), MessageBoxDefaultButton.Button2);
					if (dialogResult != DialogResult.Yes)
					{
						return;
					}
					changes = ((DataTable)grdAllRecords.DataSource).GetChanges();
					empty = string.Empty;
					if (changes != null)
					{
						int num7 = changes.Rows.Count - 1;
						int num8 = 0;
						while (true)
						{
							int num9 = num8;
							int num6 = num7;
							if (num9 > num6)
							{
								break;
							}
							if ((Operators.CompareString(changes.Rows[num8]["Delete"].ToString().ToUpper(), "TRUE", TextCompare: false) == 0 && Operators.CompareString(changes.Rows[num8]["Edit"].ToString().ToUpper(), "TRUE", TextCompare: false) == 0) ? true : false)
							{
								empty = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("delete from CandelaSalesClosingSnap where closing_no=", changes.Rows[num8]["Closing_no"]), ""));
								SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, empty, null);
								num++;
							}
							num8++;
						}
					}
					if (num > 0)
					{
						LoadData();
						ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecordDelete"));
					}
					else
					{
						ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNoRecordToDelete"));
					}
				}
				else
				{
					ModUtlGlobalFunctions.ShowInformationMessage("Only those closing records can be deleted that are marked as edited,currently no such record exist");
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

	private void btnGenerateVouchers_Click(object sender, EventArgs e)
	{
		try
		{
			PopulatePendingDataOfSales();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private DataTable PopulatePendingDataOfSales()
	{
		string text = "";
		DAL.DALReports dALReports = new DAL.DALReports();
		string empty = string.Empty;
		try
		{
			text = ((!optToClosingDate.Checked) ? Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(string.Concat("SELECT CandelaSalesClosingSnap.Id, CandelaSalesClosingSnap.Closing_Id, CandelaSalesClosingSnap.Branch_Id ,CandelaSalesClosingSnap.Trans_Date, CandelaSalesClosingSnap.Branch_Code, tblDefShops.shop_name as [Branch Name],  CandelaSalesClosingSnap.Closing_From_Date, CandelaSalesClosingSnap.Closing_To_Date, CandelaSalesClosingSnap.Customer_Code, CandelaSalesClosingSnap.Customer_Name,   CandelaSalesClosingSnap.Sale_Type, CandelaSalesClosingSnap.Gross_Total, CandelaSalesClosingSnap.GST, CandelaSalesClosingSnap.Discount, CandelaSalesClosingSnap.Net_Amount,  CandelaSalesClosingSnap.Edited  FROM         CandelaSalesClosingSnap INNER JOIN  tblDefShops ON CandelaSalesClosingSnap.Branch_Id = tblDefShops.shop_id  where  (((push_date is null or push_date='')) Or   ((Edited =1) and (push_date is null or push_date='')))   AND  (convert(datetime, convert(varchar, left(CandelaSalesClosingSnap.Closing_From_Date,11),102),102) between  '" + dtpClosingFrom.Value.Date.ToString("yyyy-MM-dd"), " "), Interaction.IIf(chkTimeRange.Checked, dtpFromTime.Value.ToString("HH:mm:ss"), " 00:00:00")), "' and '"), dtClosingUpto.Value.Date.ToString("yyyy-MM-dd")), " "), Interaction.IIf(chkTimeRange.Checked, dtpToTime.Value.ToString("HH:mm:ss"), " 23:59:59")), "')"), " and Branch_Id in ("), lstShopInfo.SelectedIDs.ToString()), ") "), " order by Trans_Date,Sale_Type ")) : Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(string.Concat("SELECT CandelaSalesClosingSnap.Id, CandelaSalesClosingSnap.Closing_Id, CandelaSalesClosingSnap.Branch_Id ,CandelaSalesClosingSnap.Trans_Date, CandelaSalesClosingSnap.Branch_Code, tblDefShops.shop_name as [Branch Name],  CandelaSalesClosingSnap.Closing_From_Date, CandelaSalesClosingSnap.Closing_To_Date, CandelaSalesClosingSnap.Customer_Code, CandelaSalesClosingSnap.Customer_Name,   CandelaSalesClosingSnap.Sale_Type, CandelaSalesClosingSnap.Gross_Total, CandelaSalesClosingSnap.GST, CandelaSalesClosingSnap.Discount, CandelaSalesClosingSnap.Net_Amount,  CandelaSalesClosingSnap.Edited  FROM         CandelaSalesClosingSnap INNER JOIN  tblDefShops ON CandelaSalesClosingSnap.Branch_Id = tblDefShops.shop_id  where  (((push_date is null or push_date='')) Or   ((Edited =1) and (push_date is null or push_date='')))   AND  (convert(datetime, convert(varchar, left(CandelaSalesClosingSnap.Closing_To_Date,11),102),102) between  '" + dtpClosingFrom.Value.Date.ToString("yyyy-MM-dd"), " "), Interaction.IIf(chkTimeRange.Checked, dtpFromTime.Value.ToString("HH:mm:ss"), " 00:00:00")), "' and '"), dtClosingUpto.Value.Date.ToString("yyyy-MM-dd")), " "), Interaction.IIf(chkTimeRange.Checked, dtpToTime.Value.ToString("HH:mm:ss"), " 23:59:59")), "')"), " and Branch_Id in ("), lstShopInfo.SelectedIDs.ToString()), ") "), " order by Trans_Date,Sale_Type ")));
			DataTable dataTable = dALReports.GetDataTable(text);
			dataTable.AcceptChanges();
			grdPendingSales.DataSource = dataTable;
			grdPendingSales.RetrieveStructure();
			ApplyGridSettings();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(ex2.Message);
			ProjectData.ClearProjectError();
		}
		finally
		{
			DataTable dataTable = null;
			text = null;
			dALReports = null;
		}
		DataTable result = default(DataTable);
		return result;
	}

	private void btnSearch_Click(object sender, EventArgs e)
	{
		LoadData();
	}

	public void LoadData()
	{
		try
		{
			string strSql = string.Empty;
			if (optShopClosing.Checked)
			{
				if (optSearchFromDate.Checked)
				{
					strSql = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(string.Concat(" Select DISTINCT CandelaSalesClosingSnap.Branch_Code,  tblDefShops.shop_name as [Branch Name],CandelaSalesClosingSnap.Closing_To_Date,   CandelaSalesClosingSnap.Closing_No,convert(varchar,CandelaSalesClosingSnap.Push_Date,103) as [Pushed On],TblSecurityUser.user_log_id as [Pushed By], CAST(CandelaSalesClosingSnap.Edited AS bit) AS Edit, CAST(0 AS bit) AS [Delete]  FROM         CandelaSalesClosingSnap INNER JOIN tblDefShops ON CandelaSalesClosingSnap.Branch_Id = tblDefShops.shop_id  Left outer join TblSecurityUser On TblSecurityUser.User_id=CandelaSalesClosingSnap.Push_By  where Closing_From_Date between '" + Strings.Format(dtpSearchPushedFrom.Value, "yyyy-MM-dd"), " "), Interaction.IIf(chkSearchTime.Checked, dtpSearchPushedFromTime.Value.ToString("HH:mm:ss"), " 00:00:00")), "' "), " and '"), Strings.Format(dtpSearchPushedTo.Value, "yyyy-MM-dd")), " "), Interaction.IIf(chkSearchTime.Checked, dtpSearchPushedToTime.Value.ToString("HH:mm:ss"), " 23:59:59")), "' "), " and (Push_Date is not null and Push_Date <>'')"), " and Branch_Id in ("), lstSearchShops.SelectedIDs.ToString()), ") "));
				}
				else if (optSearchToDate.Checked)
				{
					strSql = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(string.Concat(" Select DISTINCT CandelaSalesClosingSnap.Branch_Code,  tblDefShops.shop_name as [Branch Name],CandelaSalesClosingSnap.Closing_To_Date,   CandelaSalesClosingSnap.Closing_No,convert(varchar,CandelaSalesClosingSnap.Push_Date,103) as [Pushed On],TblSecurityUser.user_log_id as [Pushed By], CAST(CandelaSalesClosingSnap.Edited AS bit) AS Edit, CAST(0 AS bit) AS [Delete]  FROM         CandelaSalesClosingSnap INNER JOIN tblDefShops ON CandelaSalesClosingSnap.Branch_Id = tblDefShops.shop_id  Left outer join TblSecurityUser On TblSecurityUser.User_id=CandelaSalesClosingSnap.Push_By  where Closing_To_Date between '" + Strings.Format(dtpSearchPushedFrom.Value, "yyyy-MM-dd"), " "), Interaction.IIf(chkSearchTime.Checked, dtpSearchPushedFromTime.Value.ToString("HH:mm:ss"), " 00:00:00")), "' "), " and '"), Strings.Format(dtpSearchPushedTo.Value, "yyyy-MM-dd")), " "), Interaction.IIf(chkSearchTime.Checked, dtpSearchPushedToTime.Value.ToString("HH:mm:ss"), " 23:59:59")), "' "), " and (Push_Date is not null and Push_Date <>'')"), " and Branch_Id in ("), lstSearchShops.SelectedIDs.ToString()), ") "));
				}
			}
			else
			{
				strSql = " Select DISTINCT CandelaSalesClosingSnap.Branch_Code,  tblDefShops.shop_name as [Branch Name],CandelaSalesClosingSnap.Closing_To_Date,   CandelaSalesClosingSnap.Closing_No,convert(varchar,CandelaSalesClosingSnap.Push_Date,103) as [Pushed On], TblSecurityUser.user_log_id as [Pushed By], CAST(CandelaSalesClosingSnap.Edited AS bit) AS Edit, CAST(0 AS bit) AS [Delete]  FROM   CandelaSalesClosingSnap INNER JOIN tblDefShops ON CandelaSalesClosingSnap.Branch_Id = tblDefShops.shop_id  Left outer join TblSecurityUser On TblSecurityUser.User_id=CandelaSalesClosingSnap.Push_By  where Push_date between '" + Strings.Format(dtpSearchFrom.Value, "yyyy-MM-dd") + " 00:00:01' and '" + Strings.Format(dtpSearchTo.Value, "yyyy-MM-dd") + " 23:59:59' and (Push_Date is not null and Push_Date <>'') and Branch_Id in (" + lstSearchShops.SelectedIDs.ToString() + ") ";
			}
			DataTable dataTable = new DALReports().GetDataTable(strSql);
			if (optShopClosing.Checked)
			{
				if (optSearchFromDate.Checked)
				{
					strSql = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(string.Concat(" select closing_no,Branch_Code,Sale_Type,Gross_Total,GST,Discount,Net_amount from CandelaSalesClosingSnap  where Closing_From_Date between '" + Strings.Format(dtpSearchPushedFrom.Value, "yyyy-MM-dd"), " "), Interaction.IIf(chkSearchTime.Checked, dtpSearchPushedFromTime.Value.ToString("HH:mm:ss"), " 00:00:00")), "' "), " and '"), Strings.Format(dtpSearchPushedTo.Value, "yyyy-MM-dd")), " "), Interaction.IIf(chkSearchTime.Checked, dtpSearchPushedToTime.Value.ToString("HH:mm:ss"), " 23:59:59")), "' "), " and (Push_Date is not null and Push_Date <>'')"), " and Branch_Id in ("), lstSearchShops.SelectedIDs.ToString()), ") "));
				}
				else if (optSearchToDate.Checked)
				{
					strSql = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(string.Concat(" select closing_no,Branch_Code,Sale_Type,Gross_Total,GST,Discount,Net_amount from CandelaSalesClosingSnap  where Closing_To_Date between '" + Strings.Format(dtpSearchPushedFrom.Value, "yyyy-MM-dd"), " "), Interaction.IIf(chkSearchTime.Checked, dtpSearchPushedFromTime.Value.ToString("HH:mm:ss"), " 00:00:00")), "' "), " and '"), Strings.Format(dtpSearchPushedTo.Value, "yyyy-MM-dd")), " "), Interaction.IIf(chkSearchTime.Checked, dtpSearchPushedToTime.Value.ToString("HH:mm:ss"), " 23:59:59")), "' "), " and (Push_Date is not null and Push_Date <>'')"), " and Branch_Id in ("), lstSearchShops.SelectedIDs.ToString()), ") "));
				}
			}
			else
			{
				strSql = " select closing_no,Branch_Code,Sale_Type,Gross_Total,GST,Discount,Net_amount from CandelaSalesClosingSnap  where Push_date between '" + Strings.Format(dtpSearchFrom.Value, "yyyy-MM-dd") + " 00:00:01' and '" + Strings.Format(dtpSearchTo.Value, "yyyy-MM-dd") + " 23:59:59' and (Push_Date is not null and Push_Date <>'') and Branch_Id in (" + lstSearchShops.SelectedIDs.ToString() + ") ";
			}
			DataTable dataTable2 = new DALReports().GetDataTable(strSql);
			DataSet dataSet = new DataSet();
			dataSet.Tables.Add(dataTable);
			dataSet.Tables.Add(dataTable2);
			DataColumn[] parentColumns = new DataColumn[2]
			{
				dataTable.Columns["closing_no"],
				dataTable.Columns["Branch_code"]
			};
			DataColumn[] childColumns = new DataColumn[2]
			{
				dataTable2.Columns["closing_no"],
				dataTable2.Columns["Branch_code"]
			};
			dataSet.Relations.Add("Detail", parentColumns, childColumns, createConstraints: false);
			grdAllRecords.DataSource = dataTable;
			grdAllRecords.RetrieveStructure(retrieveChildTables: true);
			ApplySearchGridSettings();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void Delete()
	{
		checked
		{
			try
			{
				int num = 0;
				DialogResult dialogResult = DialogResult.Yes;
				dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgDelete"), MessageBoxDefaultButton.Button2);
				if (dialogResult != DialogResult.Yes)
				{
					return;
				}
				DataTable changes = ((DataTable)grdAllRecords.DataSource).GetChanges();
				string empty = string.Empty;
				if (changes != null)
				{
					int num2 = changes.Rows.Count - 1;
					int num3 = 0;
					while (true)
					{
						int num4 = num3;
						int num5 = num2;
						if (num4 > num5)
						{
							break;
						}
						if ((Operators.CompareString(changes.Rows[num3]["Delete"].ToString().ToUpper(), "TRUE", TextCompare: false) == 0 && Operators.CompareString(changes.Rows[num3]["Edit"].ToString().ToUpper(), "TRUE", TextCompare: false) == 0) ? true : false)
						{
							empty = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("delete from CandelaSalesClosingSnap where closing_no=", changes.Rows[num3]["Closing_no"]), ""));
							SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, empty, null);
							num++;
						}
						num3++;
					}
				}
				if (num > 0)
				{
					LoadData();
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecordDelete"));
				}
				else
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNoRecordToDelete"));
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

	public void ApplySearchGridSettings(string Condition = "")
	{
		try
		{
			grdAllRecords.AllowEdit = InheritableBoolean.True;
			grdAllRecords.RootTable.Columns[0].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[2].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[6].FilterEditType = FilterEditType.NoEdit;
			grdAllRecords.RootTable.Columns[2].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[2].FormatString = Conversions.ToString(Operators.ConcatenateObject(global::Utility.Utility.gstrDisplayDateFormat, " hh:mm:ss tt"));
			grdAllRecords.RootTable.Columns[2].Width = 140;
			grdAllRecords.RootTable.Columns[0].FilterEditType = FilterEditType.NoEdit;
			grdAllRecords.RootTable.Columns[2].FilterEditType = FilterEditType.NoEdit;
			grdAllRecords.RootTable.Columns[7].FilterEditType = FilterEditType.NoEdit;
			grdAllRecords.RootTable.Columns[2].FormatString = Conversions.ToString(Operators.ConcatenateObject(global::Utility.Utility.gstrDisplayDateFormat, " hh:mm:ss tt"));
			grdAllRecords.RootTable.Columns[5].FormatString = Conversions.ToString(Operators.ConcatenateObject(global::Utility.Utility.gstrDisplayDateFormat, " hh:mm:ss tt"));
			grdAllRecords.RootTable.Columns[4].FormatString = Conversions.ToString(Operators.ConcatenateObject(global::Utility.Utility.gstrDisplayDateFormat, " hh:mm:ss tt"));
			grdAllRecords.RootTable.ChildTables[0].Columns[0].Visible = false;
			grdAllRecords.RootTable.ChildTables[0].Columns[3].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.ChildTables[0].Columns[4].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.ChildTables[0].Columns[5].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.ChildTables[0].Columns[6].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.ChildTables[0].Columns[3].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.ChildTables[0].Columns[4].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.ChildTables[0].Columns[5].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.ChildTables[0].Columns[6].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.ChildTables[0].Columns[2].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.ChildTables[0].Columns[3].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.ChildTables[0].Columns[4].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.ChildTables[0].Columns[5].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.ChildTables[0].Columns[6].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.ChildTables[0].Columns[3].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.ChildTables[0].Columns[3].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.ChildTables[0].Columns[4].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.ChildTables[0].Columns[4].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.ChildTables[0].Columns[5].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.ChildTables[0].Columns[5].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.ChildTables[0].Columns[6].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.ChildTables[0].Columns[6].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[3].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[5].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[4].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[6].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[3].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[5].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[4].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[6].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.TotalRow = InheritableBoolean.False;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnSave_Click(object sender, EventArgs e)
	{
		try
		{
			Save();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void grdAllRecords_CellEdited(object sender, ColumnActionEventArgs e)
	{
		int num = 0;
		checked
		{
			try
			{
				MessageBox.Show("grdAllRecords_CellEdited fired");
				DataTable changes = ((DataTable)grdAllRecords.DataSource).GetChanges();
				if (changes != null)
				{
					int num2 = changes.Rows.Count - 1;
					int num3 = 0;
					while (true)
					{
						int num4 = num3;
						int num5 = num2;
						if (num4 > num5)
						{
							break;
						}
						if (Operators.CompareString(changes.Rows[num3]["Delete"].ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
						{
							num++;
						}
						num3++;
					}
				}
				if ((mobjControlList["btnDelete"] != null && num > 0) ? true : false)
				{
					btnDelete.Enabled = true;
				}
				else if ((mobjControlList["btnDelete"] != null && num == 0) ? true : false)
				{
					MessageBox.Show("Select record for deletion");
				}
				else
				{
					btnDelete.Enabled = false;
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
		}
	}

	private void tbpageORACLEIN_Selected(object sender, TabControlEventArgs e)
	{
		try
		{
			if (e.TabPageIndex == 0)
			{
				ApplySecurity(global::Utility.Utility.EnumDataMode.New);
			}
			else
			{
				ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}
}
