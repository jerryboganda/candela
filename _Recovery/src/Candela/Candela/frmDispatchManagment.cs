using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Candela.My;
using Candela.My.Resources;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmDispatchManagment : Form, IGeneral
{
	private enum EnumGridDispatchManagement
	{
		DispatchID,
		BatchNO,
		GatePassNO,
		TransType,
		Quantity,
		DisDate,
		Remarks,
		transTypeId
	}

	private enum EnumGridCustomerInfo
	{
		CardNO,
		MemberCNIC,
		Remarks
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TabDispatchManagment")]
	private TabControl _TabDispatchManagment;

	[AccessedThroughProperty("TabPage1")]
	private TabPage _TabPage1;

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

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("txtRemarks")]
	private TextBox _txtRemarks;

	[AccessedThroughProperty("txtQuantity")]
	private TextBox _txtQuantity;

	[AccessedThroughProperty("txtGatePassNO")]
	private TextBox _txtGatePassNO;

	[AccessedThroughProperty("DateTimePicker1")]
	private DateTimePicker _DateTimePicker1;

	[AccessedThroughProperty("ddlTransType")]
	private ComboBox _ddlTransType;

	[AccessedThroughProperty("txtBatchNO")]
	private TextBox _txtBatchNO;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("ImageList1")]
	private ImageList _ImageList1;

	[AccessedThroughProperty("grpDispatch")]
	private GroupBox _grpDispatch;

	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	[AccessedThroughProperty("dtpDate")]
	private DateTimePicker _dtpDate;

	[AccessedThroughProperty("txtWeight")]
	private TextBox _txtWeight;

	[AccessedThroughProperty("txtRcvdBy")]
	private TextBox _txtRcvdBy;

	[AccessedThroughProperty("cmbShop")]
	private ComboBox _cmbShop;

	[AccessedThroughProperty("txtCNno")]
	private TextBox _txtCNno;

	[AccessedThroughProperty("Label8")]
	private Label _Label8;

	[AccessedThroughProperty("Label9")]
	private Label _Label9;

	[AccessedThroughProperty("Label10")]
	private Label _Label10;

	[AccessedThroughProperty("Label11")]
	private Label _Label11;

	[AccessedThroughProperty("grpCustomerInfo")]
	private GroupBox _grpCustomerInfo;

	[AccessedThroughProperty("grdCustomerInfo")]
	private GridEX _grdCustomerInfo;

	[AccessedThroughProperty("TabpgSeach")]
	private TabPage _TabpgSeach;

	[AccessedThroughProperty("GroupBox6")]
	private GroupBox _GroupBox6;

	[AccessedThroughProperty("btnSearch")]
	private Button _btnSearch;

	[AccessedThroughProperty("txtGatePassNoSrch")]
	private TextBox _txtGatePassNoSrch;

	[AccessedThroughProperty("lblGatePassNo")]
	private Label _lblGatePassNo;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("txtBatchFrom")]
	private TextBox _txtBatchFrom;

	[AccessedThroughProperty("txtBatchTo")]
	private TextBox _txtBatchTo;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("dtpTo")]
	private DateTimePicker _dtpTo;

	[AccessedThroughProperty("dtpFrom")]
	private DateTimePicker _dtpFrom;

	[AccessedThroughProperty("lblSupplierRecords")]
	private Label _lblSupplierRecords;

	[AccessedThroughProperty("cboTransType")]
	private ComboBox _cboTransType;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("UiCtrlGridBar2")]
	private uiCtrlGridBar _UiCtrlGridBar2;

	[AccessedThroughProperty("GroupBox5")]
	private GroupBox _GroupBox5;

	[AccessedThroughProperty("GroupBox8")]
	private GroupBox _GroupBox8;

	[AccessedThroughProperty("ToolStrip2")]
	private ToolStrip _ToolStrip2;

	[AccessedThroughProperty("ToolStripSplitButton1")]
	private ToolStripSplitButton _ToolStripSplitButton1;

	[AccessedThroughProperty("btnMemberConfiguration")]
	private ToolStripMenuItem _btnMemberConfiguration;

	private NameValueCollection mobjControlList;

	private DispatchManagmentModel mobjModel;

	private int intPkId;

	private int BatchID;

	private global::Utility.Utility.EnumDataMode SecurityMode;

	internal virtual TabControl TabDispatchManagment
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabDispatchManagment;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = TabDispatchManagment_SelectedIndexChanged;
			if (_TabDispatchManagment != null)
			{
				_TabDispatchManagment.SelectedIndexChanged -= value2;
			}
			_TabDispatchManagment = value;
			if (_TabDispatchManagment != null)
			{
				_TabDispatchManagment.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual TabPage TabPage1
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPage1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPage1 = value;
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

	internal virtual TextBox txtRemarks
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRemarks;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRemarks = value;
		}
	}

	internal virtual TextBox txtQuantity
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtQuantity;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyPressEventHandler value2 = txtBatchNO_KeyPress;
			if (_txtQuantity != null)
			{
				_txtQuantity.KeyPress -= value2;
			}
			_txtQuantity = value;
			if (_txtQuantity != null)
			{
				_txtQuantity.KeyPress += value2;
			}
		}
	}

	internal virtual TextBox txtGatePassNO
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtGatePassNO;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtGatePassNO = value;
		}
	}

	internal virtual DateTimePicker DateTimePicker1
	{
		[DebuggerNonUserCode]
		get
		{
			return _DateTimePicker1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DateTimePicker1 = value;
		}
	}

	internal virtual ComboBox ddlTransType
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlTransType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = ddlTransType_SelectedIndexChanged;
			if (_ddlTransType != null)
			{
				_ddlTransType.SelectedIndexChanged -= value2;
			}
			_ddlTransType = value;
			if (_ddlTransType != null)
			{
				_ddlTransType.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual TextBox txtBatchNO
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtBatchNO;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyPressEventHandler value2 = txtBatchNO_KeyPress;
			if (_txtBatchNO != null)
			{
				_txtBatchNO.KeyPress -= value2;
			}
			_txtBatchNO = value;
			if (_txtBatchNO != null)
			{
				_txtBatchNO.KeyPress += value2;
			}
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

	internal virtual ImageList ImageList1
	{
		[DebuggerNonUserCode]
		get
		{
			return _ImageList1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ImageList1 = value;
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

	internal virtual DateTimePicker dtpDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpDate = value;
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
			EventHandler value2 = txtCNno_TextChanged1;
			if (_txtWeight != null)
			{
				_txtWeight.TextChanged -= value2;
			}
			_txtWeight = value;
			if (_txtWeight != null)
			{
				_txtWeight.TextChanged += value2;
			}
		}
	}

	internal virtual TextBox txtRcvdBy
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRcvdBy;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRcvdBy = value;
		}
	}

	internal virtual ComboBox cmbShop
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbShop;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbShop = value;
		}
	}

	internal virtual TextBox txtCNno
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCNno;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtCNno_TextChanged1;
			if (_txtCNno != null)
			{
				_txtCNno.TextChanged -= value2;
			}
			_txtCNno = value;
			if (_txtCNno != null)
			{
				_txtCNno.TextChanged += value2;
			}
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

	internal virtual GroupBox grpCustomerInfo
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpCustomerInfo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpCustomerInfo = value;
		}
	}

	internal virtual GridEX grdCustomerInfo
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdCustomerInfo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grdCustomerInfo = value;
		}
	}

	internal virtual TabPage TabpgSeach
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabpgSeach;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabpgSeach = value;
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

	internal virtual TextBox txtGatePassNoSrch
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtGatePassNoSrch;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtGatePassNoSrch = value;
		}
	}

	internal virtual Label lblGatePassNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblGatePassNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblGatePassNo = value;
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

	internal virtual TextBox txtBatchFrom
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtBatchFrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyPressEventHandler value2 = txtBatchNO_KeyPress;
			if (_txtBatchFrom != null)
			{
				_txtBatchFrom.KeyPress -= value2;
			}
			_txtBatchFrom = value;
			if (_txtBatchFrom != null)
			{
				_txtBatchFrom.KeyPress += value2;
			}
		}
	}

	internal virtual TextBox txtBatchTo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtBatchTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyPressEventHandler value2 = txtBatchNO_KeyPress;
			if (_txtBatchTo != null)
			{
				_txtBatchTo.KeyPress -= value2;
			}
			_txtBatchTo = value;
			if (_txtBatchTo != null)
			{
				_txtBatchTo.KeyPress += value2;
			}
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

	internal virtual DateTimePicker dtpTo
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpTo = value;
		}
	}

	internal virtual DateTimePicker dtpFrom
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpFrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpFrom = value;
		}
	}

	internal virtual Label lblSupplierRecords
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblSupplierRecords;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblSupplierRecords = value;
		}
	}

	internal virtual ComboBox cboTransType
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboTransType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cboTransType = value;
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
			EventHandler value2 = grdAllRecords_DoubleClick;
			EventHandler value3 = grdAllRecords_SelectionChanged;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.DoubleClick -= value2;
				_grdAllRecords.SelectionChanged -= value3;
			}
			_grdAllRecords = value;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.DoubleClick += value2;
				_grdAllRecords.SelectionChanged += value3;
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

	internal virtual ToolStrip ToolStrip2
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolStrip2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ToolStrip2 = value;
		}
	}

	internal virtual ToolStripSplitButton ToolStripSplitButton1
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolStripSplitButton1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ToolStripSplitButton1 = value;
		}
	}

	internal virtual ToolStripMenuItem btnMemberConfiguration
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnMemberConfiguration;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnMemberConfiguration_Click;
			if (_btnMemberConfiguration != null)
			{
				_btnMemberConfiguration.Click -= value2;
			}
			_btnMemberConfiguration = value;
			if (_btnMemberConfiguration != null)
			{
				_btnMemberConfiguration.Click += value2;
			}
		}
	}

	[DebuggerNonUserCode]
	public frmDispatchManagment()
	{
		base.FormClosing += frmDispatchManagment_FormClosing;
		base.KeyDown += frmDispatchManagment_KeyDown;
		base.Load += frmDispatchManagment_Load;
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
		Janus.Windows.GridEX.GridEXLayout gridEXLayout = new Janus.Windows.GridEX.GridEXLayout();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.frmDispatchManagment));
		this.TabDispatchManagment = new System.Windows.Forms.TabControl();
		this.TabPage1 = new System.Windows.Forms.TabPage();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.grpCustomerInfo = new System.Windows.Forms.GroupBox();
		this.grdCustomerInfo = new Janus.Windows.GridEX.GridEX();
		this.grpDispatch = new System.Windows.Forms.GroupBox();
		this.Label7 = new System.Windows.Forms.Label();
		this.dtpDate = new System.Windows.Forms.DateTimePicker();
		this.txtWeight = new System.Windows.Forms.TextBox();
		this.txtRcvdBy = new System.Windows.Forms.TextBox();
		this.cmbShop = new System.Windows.Forms.ComboBox();
		this.txtCNno = new System.Windows.Forms.TextBox();
		this.Label8 = new System.Windows.Forms.Label();
		this.Label9 = new System.Windows.Forms.Label();
		this.Label10 = new System.Windows.Forms.Label();
		this.Label11 = new System.Windows.Forms.Label();
		this.txtRemarks = new System.Windows.Forms.TextBox();
		this.txtQuantity = new System.Windows.Forms.TextBox();
		this.txtGatePassNO = new System.Windows.Forms.TextBox();
		this.DateTimePicker1 = new System.Windows.Forms.DateTimePicker();
		this.ddlTransType = new System.Windows.Forms.ComboBox();
		this.txtBatchNO = new System.Windows.Forms.TextBox();
		this.Label6 = new System.Windows.Forms.Label();
		this.Label5 = new System.Windows.Forms.Label();
		this.Label4 = new System.Windows.Forms.Label();
		this.Label3 = new System.Windows.Forms.Label();
		this.Label2 = new System.Windows.Forms.Label();
		this.Label1 = new System.Windows.Forms.Label();
		this.TabpgSeach = new System.Windows.Forms.TabPage();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar2 = new Candela.uiCtrlGridBar();
		this.GroupBox6 = new System.Windows.Forms.GroupBox();
		this.GroupBox8 = new System.Windows.Forms.GroupBox();
		this.txtGatePassNoSrch = new System.Windows.Forms.TextBox();
		this.lblGatePassNo = new System.Windows.Forms.Label();
		this.GroupBox5 = new System.Windows.Forms.GroupBox();
		this.cboTransType = new System.Windows.Forms.ComboBox();
		this.lblSupplierRecords = new System.Windows.Forms.Label();
		this.btnSearch = new System.Windows.Forms.Button();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.txtBatchFrom = new System.Windows.Forms.TextBox();
		this.txtBatchTo = new System.Windows.Forms.TextBox();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.dtpTo = new System.Windows.Forms.DateTimePicker();
		this.dtpFrom = new System.Windows.Forms.DateTimePicker();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.btnExit = new System.Windows.Forms.Button();
		this.ImageList1 = new System.Windows.Forms.ImageList(this.components);
		this.btnFirst = new System.Windows.Forms.Button();
		this.btnCancel = new System.Windows.Forms.Button();
		this.btnPrevious = new System.Windows.Forms.Button();
		this.btnDelete = new System.Windows.Forms.Button();
		this.btnNext = new System.Windows.Forms.Button();
		this.btnUpdate = new System.Windows.Forms.Button();
		this.btnLast = new System.Windows.Forms.Button();
		this.btnSave = new System.Windows.Forms.Button();
		this.btnNew = new System.Windows.Forms.Button();
		this.ToolStrip2 = new System.Windows.Forms.ToolStrip();
		this.ToolStripSplitButton1 = new System.Windows.Forms.ToolStripSplitButton();
		this.btnMemberConfiguration = new System.Windows.Forms.ToolStripMenuItem();
		this.TabDispatchManagment.SuspendLayout();
		this.TabPage1.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.grpCustomerInfo.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdCustomerInfo).BeginInit();
		this.grpDispatch.SuspendLayout();
		this.TabpgSeach.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.GroupBox6.SuspendLayout();
		this.GroupBox8.SuspendLayout();
		this.GroupBox5.SuspendLayout();
		this.GroupBox4.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.ToolStrip2.SuspendLayout();
		this.SuspendLayout();
		this.TabDispatchManagment.Controls.Add(this.TabPage1);
		this.TabDispatchManagment.Controls.Add(this.TabpgSeach);
		System.Windows.Forms.TabControl tabDispatchManagment = this.TabDispatchManagment;
		System.Drawing.Point location = new System.Drawing.Point(0, 1);
		tabDispatchManagment.Location = location;
		System.Windows.Forms.TabControl tabDispatchManagment2 = this.TabDispatchManagment;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		tabDispatchManagment2.Margin = margin;
		this.TabDispatchManagment.Name = "TabDispatchManagment";
		System.Windows.Forms.TabControl tabDispatchManagment3 = this.TabDispatchManagment;
		location = new System.Drawing.Point(0, 0);
		tabDispatchManagment3.Padding = location;
		this.TabDispatchManagment.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabDispatchManagment4 = this.TabDispatchManagment;
		System.Drawing.Size size = new System.Drawing.Size(1028, 535);
		tabDispatchManagment4.Size = size;
		this.TabDispatchManagment.TabIndex = 0;
		this.TabPage1.BackColor = System.Drawing.Color.Transparent;
		this.TabPage1.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPage = this.TabPage1;
		location = new System.Drawing.Point(4, 22);
		tabPage.Location = location;
		this.TabPage1.Name = "TabPage1";
		System.Windows.Forms.TabPage tabPage2 = this.TabPage1;
		margin = new System.Windows.Forms.Padding(3);
		tabPage2.Padding = margin;
		System.Windows.Forms.TabPage tabPage3 = this.TabPage1;
		size = new System.Drawing.Size(1020, 509);
		tabPage3.Size = size;
		this.TabPage1.TabIndex = 0;
		this.TabPage1.Text = "Dispatch Managment";
		this.TabPage1.UseVisualStyleBackColor = true;
		this.GroupBox1.Controls.Add(this.grpCustomerInfo);
		this.GroupBox1.Controls.Add(this.grpDispatch);
		this.GroupBox1.Controls.Add(this.txtRemarks);
		this.GroupBox1.Controls.Add(this.txtQuantity);
		this.GroupBox1.Controls.Add(this.txtGatePassNO);
		this.GroupBox1.Controls.Add(this.DateTimePicker1);
		this.GroupBox1.Controls.Add(this.ddlTransType);
		this.GroupBox1.Controls.Add(this.txtBatchNO);
		this.GroupBox1.Controls.Add(this.Label6);
		this.GroupBox1.Controls.Add(this.Label5);
		this.GroupBox1.Controls.Add(this.Label4);
		this.GroupBox1.Controls.Add(this.Label3);
		this.GroupBox1.Controls.Add(this.Label2);
		this.GroupBox1.Controls.Add(this.Label1);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		location = new System.Drawing.Point(3, 6);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		size = new System.Drawing.Size(1011, 497);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 15;
		this.GroupBox1.TabStop = false;
		this.grpCustomerInfo.Controls.Add(this.grdCustomerInfo);
		System.Windows.Forms.GroupBox groupBox3 = this.grpCustomerInfo;
		location = new System.Drawing.Point(473, 373);
		groupBox3.Location = location;
		this.grpCustomerInfo.Name = "grpCustomerInfo";
		System.Windows.Forms.GroupBox groupBox4 = this.grpCustomerInfo;
		size = new System.Drawing.Size(347, 110);
		groupBox4.Size = size;
		this.grpCustomerInfo.TabIndex = 8;
		this.grpCustomerInfo.TabStop = false;
		this.grpCustomerInfo.Text = "Enter Customer Info";
		gridEXLayout.LayoutString = resources.GetString("grdCustomerInfo_DesignTimeLayout.LayoutString");
		this.grdCustomerInfo.DesignTimeLayout = gridEXLayout;
		this.grdCustomerInfo.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdCustomerInfo.EmptyRows = true;
		this.grdCustomerInfo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdCustomerInfo.GroupByBoxVisible = false;
		this.grdCustomerInfo.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdCustomerInfo;
		location = new System.Drawing.Point(6, 19);
		gridEX.Location = location;
		this.grdCustomerInfo.Name = "grdCustomerInfo";
		this.grdCustomerInfo.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdCustomerInfo;
		size = new System.Drawing.Size(335, 153);
		gridEX2.Size = size;
		this.grdCustomerInfo.TabIndex = 1;
		this.grdCustomerInfo.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grpDispatch.Controls.Add(this.Label7);
		this.grpDispatch.Controls.Add(this.dtpDate);
		this.grpDispatch.Controls.Add(this.txtWeight);
		this.grpDispatch.Controls.Add(this.txtRcvdBy);
		this.grpDispatch.Controls.Add(this.cmbShop);
		this.grpDispatch.Controls.Add(this.txtCNno);
		this.grpDispatch.Controls.Add(this.Label8);
		this.grpDispatch.Controls.Add(this.Label9);
		this.grpDispatch.Controls.Add(this.Label10);
		this.grpDispatch.Controls.Add(this.Label11);
		System.Windows.Forms.GroupBox groupBox5 = this.grpDispatch;
		location = new System.Drawing.Point(330, 13);
		groupBox5.Location = location;
		this.grpDispatch.Name = "grpDispatch";
		System.Windows.Forms.GroupBox groupBox6 = this.grpDispatch;
		size = new System.Drawing.Size(348, 125);
		groupBox6.Size = size;
		this.grpDispatch.TabIndex = 7;
		this.grpDispatch.TabStop = false;
		this.grpDispatch.Text = "Dispatch/Out";
		this.Label7.AutoSize = true;
		System.Windows.Forms.Label label = this.Label7;
		location = new System.Drawing.Point(38, 104);
		label.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label2 = this.Label7;
		size = new System.Drawing.Size(30, 13);
		label2.Size = size;
		this.Label7.TabIndex = 20;
		this.Label7.Text = "Date";
		this.dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpDate;
		location = new System.Drawing.Point(115, 98);
		dateTimePicker.Location = location;
		this.dtpDate.Name = "dtpDate";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpDate;
		size = new System.Drawing.Size(219, 20);
		dateTimePicker2.Size = size;
		this.dtpDate.TabIndex = 19;
		System.Windows.Forms.TextBox textBox = this.txtWeight;
		location = new System.Drawing.Point(271, 46);
		textBox.Location = location;
		this.txtWeight.MaxLength = 10;
		this.txtWeight.Name = "txtWeight";
		System.Windows.Forms.TextBox textBox2 = this.txtWeight;
		size = new System.Drawing.Size(63, 20);
		textBox2.Size = size;
		this.txtWeight.TabIndex = 18;
		this.txtWeight.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.TextBox textBox3 = this.txtRcvdBy;
		location = new System.Drawing.Point(115, 72);
		textBox3.Location = location;
		this.txtRcvdBy.MaxLength = 100;
		this.txtRcvdBy.Name = "txtRcvdBy";
		System.Windows.Forms.TextBox textBox4 = this.txtRcvdBy;
		size = new System.Drawing.Size(219, 20);
		textBox4.Size = size;
		this.txtRcvdBy.TabIndex = 17;
		this.cmbShop.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cmbShop;
		location = new System.Drawing.Point(115, 19);
		comboBox.Location = location;
		this.cmbShop.Name = "cmbShop";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbShop;
		size = new System.Drawing.Size(218, 21);
		comboBox2.Size = size;
		this.cmbShop.TabIndex = 16;
		System.Windows.Forms.TextBox textBox5 = this.txtCNno;
		location = new System.Drawing.Point(115, 46);
		textBox5.Location = location;
		this.txtCNno.MaxLength = 100;
		this.txtCNno.Name = "txtCNno";
		System.Windows.Forms.TextBox textBox6 = this.txtCNno;
		size = new System.Drawing.Size(68, 20);
		textBox6.Size = size;
		this.txtCNno.TabIndex = 15;
		this.txtCNno.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.Label8.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label8;
		location = new System.Drawing.Point(212, 49);
		label3.Location = location;
		this.Label8.Name = "Label8";
		System.Windows.Forms.Label label4 = this.Label8;
		size = new System.Drawing.Size(41, 13);
		label4.Size = size;
		this.Label8.TabIndex = 14;
		this.Label8.Text = "Weight";
		this.Label9.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label9;
		location = new System.Drawing.Point(38, 79);
		label5.Location = location;
		this.Label9.Name = "Label9";
		System.Windows.Forms.Label label6 = this.Label9;
		size = new System.Drawing.Size(68, 13);
		label6.Size = size;
		this.Label9.TabIndex = 13;
		this.Label9.Text = "Received By";
		this.Label10.AutoSize = true;
		System.Windows.Forms.Label label7 = this.Label10;
		location = new System.Drawing.Point(38, 27);
		label7.Location = location;
		this.Label10.Name = "Label10";
		System.Windows.Forms.Label label8 = this.Label10;
		size = new System.Drawing.Size(32, 13);
		label8.Size = size;
		this.Label10.TabIndex = 12;
		this.Label10.Text = "Shop";
		this.Label11.AutoSize = true;
		System.Windows.Forms.Label label9 = this.Label11;
		location = new System.Drawing.Point(38, 53);
		label9.Location = location;
		this.Label11.Name = "Label11";
		System.Windows.Forms.Label label10 = this.Label11;
		size = new System.Drawing.Size(42, 13);
		label10.Size = size;
		this.Label11.TabIndex = 11;
		this.Label11.Text = "CN No.";
		System.Windows.Forms.TextBox textBox7 = this.txtRemarks;
		location = new System.Drawing.Point(123, 144);
		textBox7.Location = location;
		this.txtRemarks.MaxLength = 500;
		this.txtRemarks.Multiline = true;
		this.txtRemarks.Name = "txtRemarks";
		System.Windows.Forms.TextBox textBox8 = this.txtRemarks;
		size = new System.Drawing.Size(375, 129);
		textBox8.Size = size;
		this.txtRemarks.TabIndex = 6;
		System.Windows.Forms.TextBox textBox9 = this.txtQuantity;
		location = new System.Drawing.Point(123, 65);
		textBox9.Location = location;
		this.txtQuantity.MaxLength = 10;
		this.txtQuantity.Name = "txtQuantity";
		System.Windows.Forms.TextBox textBox10 = this.txtQuantity;
		size = new System.Drawing.Size(148, 20);
		textBox10.Size = size;
		this.txtQuantity.TabIndex = 3;
		this.txtQuantity.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.TextBox textBox11 = this.txtGatePassNO;
		location = new System.Drawing.Point(123, 39);
		textBox11.Location = location;
		this.txtGatePassNO.MaxLength = 100;
		this.txtGatePassNO.Name = "txtGatePassNO";
		System.Windows.Forms.TextBox textBox12 = this.txtGatePassNO;
		size = new System.Drawing.Size(148, 20);
		textBox12.Size = size;
		this.txtGatePassNO.TabIndex = 2;
		this.DateTimePicker1.CustomFormat = "dd/MM/yyyy";
		this.DateTimePicker1.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.DateTimePicker1;
		location = new System.Drawing.Point(123, 91);
		dateTimePicker3.Location = location;
		this.DateTimePicker1.Name = "DateTimePicker1";
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.DateTimePicker1;
		size = new System.Drawing.Size(148, 20);
		dateTimePicker4.Size = size;
		this.DateTimePicker1.TabIndex = 4;
		this.ddlTransType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ddlTransType.FormattingEnabled = true;
		this.ddlTransType.Items.AddRange(new object[5] { "--Select--", "In", "Out/Dispatch", "Send to Print", "Printed" });
		System.Windows.Forms.ComboBox comboBox3 = this.ddlTransType;
		location = new System.Drawing.Point(123, 117);
		comboBox3.Location = location;
		this.ddlTransType.Name = "ddlTransType";
		System.Windows.Forms.ComboBox comboBox4 = this.ddlTransType;
		size = new System.Drawing.Size(148, 21);
		comboBox4.Size = size;
		this.ddlTransType.TabIndex = 5;
		System.Windows.Forms.TextBox textBox13 = this.txtBatchNO;
		location = new System.Drawing.Point(123, 13);
		textBox13.Location = location;
		this.txtBatchNO.MaxLength = 10;
		this.txtBatchNO.Name = "txtBatchNO";
		System.Windows.Forms.TextBox textBox14 = this.txtBatchNO;
		size = new System.Drawing.Size(148, 20);
		textBox14.Size = size;
		this.txtBatchNO.TabIndex = 1;
		this.txtBatchNO.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.Label6.AutoSize = true;
		System.Windows.Forms.Label label11 = this.Label6;
		location = new System.Drawing.Point(14, 151);
		label11.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label12 = this.Label6;
		size = new System.Drawing.Size(49, 13);
		label12.Size = size;
		this.Label6.TabIndex = 5;
		this.Label6.Text = "Remarks";
		this.Label5.AutoSize = true;
		System.Windows.Forms.Label label13 = this.Label5;
		location = new System.Drawing.Point(14, 121);
		label13.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label14 = this.Label5;
		size = new System.Drawing.Size(90, 13);
		label14.Size = size;
		this.Label5.TabIndex = 4;
		this.Label5.Text = "Transaction Type";
		this.Label4.AutoSize = true;
		System.Windows.Forms.Label label15 = this.Label4;
		location = new System.Drawing.Point(14, 95);
		label15.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label16 = this.Label4;
		size = new System.Drawing.Size(30, 13);
		label16.Size = size;
		this.Label4.TabIndex = 3;
		this.Label4.Text = "Date";
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label17 = this.Label3;
		location = new System.Drawing.Point(14, 69);
		label17.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label18 = this.Label3;
		size = new System.Drawing.Size(46, 13);
		label18.Size = size;
		this.Label3.TabIndex = 2;
		this.Label3.Text = "Quantity";
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label19 = this.Label2;
		location = new System.Drawing.Point(14, 43);
		label19.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label20 = this.Label2;
		size = new System.Drawing.Size(76, 13);
		label20.Size = size;
		this.Label2.TabIndex = 1;
		this.Label2.Text = "Gate Pass No.";
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label21 = this.Label1;
		location = new System.Drawing.Point(14, 17);
		label21.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label22 = this.Label1;
		size = new System.Drawing.Size(55, 13);
		label22.Size = size;
		this.Label1.TabIndex = 0;
		this.Label1.Text = "Batch No.";
		this.TabpgSeach.Controls.Add(this.GroupBox2);
		this.TabpgSeach.Controls.Add(this.GroupBox6);
		System.Windows.Forms.TabPage tabpgSeach = this.TabpgSeach;
		location = new System.Drawing.Point(4, 22);
		tabpgSeach.Location = location;
		this.TabpgSeach.Name = "TabpgSeach";
		System.Windows.Forms.TabPage tabpgSeach2 = this.TabpgSeach;
		size = new System.Drawing.Size(1020, 509);
		tabpgSeach2.Size = size;
		this.TabpgSeach.TabIndex = 1;
		this.TabpgSeach.Text = "Search";
		this.TabpgSeach.UseVisualStyleBackColor = true;
		this.GroupBox2.Controls.Add(this.grdAllRecords);
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar2);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox2;
		location = new System.Drawing.Point(0, 88);
		groupBox7.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox2;
		size = new System.Drawing.Size(1006, 418);
		groupBox8.Size = size;
		this.GroupBox2.TabIndex = 12;
		this.GroupBox2.TabStop = false;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX3 = this.grdAllRecords;
		location = new System.Drawing.Point(3, 40);
		gridEX3.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX4 = this.grdAllRecords;
		size = new System.Drawing.Size(997, 372);
		gridEX4.Size = size;
		this.grdAllRecords.TabIndex = 4;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar2;
		location = new System.Drawing.Point(4, 10);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar2.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar2.Name = "UiCtrlGridBar2";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar2;
		size = new System.Drawing.Size(996, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar2.TabIndex = 6;
		this.UiCtrlGridBar2.TabStop = false;
		this.GroupBox6.Controls.Add(this.GroupBox8);
		this.GroupBox6.Controls.Add(this.GroupBox5);
		this.GroupBox6.Controls.Add(this.btnSearch);
		this.GroupBox6.Controls.Add(this.GroupBox4);
		this.GroupBox6.Controls.Add(this.GroupBox3);
		this.GroupBox6.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox9 = this.GroupBox6;
		location = new System.Drawing.Point(3, 3);
		groupBox9.Location = location;
		this.GroupBox6.Name = "GroupBox6";
		System.Windows.Forms.GroupBox groupBox10 = this.GroupBox6;
		size = new System.Drawing.Size(1006, 79);
		groupBox10.Size = size;
		this.GroupBox6.TabIndex = 3;
		this.GroupBox6.TabStop = false;
		this.GroupBox8.Controls.Add(this.txtGatePassNoSrch);
		this.GroupBox8.Controls.Add(this.lblGatePassNo);
		System.Windows.Forms.GroupBox groupBox11 = this.GroupBox8;
		location = new System.Drawing.Point(670, 13);
		groupBox11.Location = location;
		this.GroupBox8.Name = "GroupBox8";
		System.Windows.Forms.GroupBox groupBox12 = this.GroupBox8;
		size = new System.Drawing.Size(228, 50);
		groupBox12.Size = size;
		this.GroupBox8.TabIndex = 38;
		this.GroupBox8.TabStop = false;
		this.GroupBox8.Text = "Gate Pass No";
		System.Windows.Forms.TextBox textBox15 = this.txtGatePassNoSrch;
		location = new System.Drawing.Point(88, 21);
		textBox15.Location = location;
		this.txtGatePassNoSrch.Name = "txtGatePassNoSrch";
		System.Windows.Forms.TextBox textBox16 = this.txtGatePassNoSrch;
		size = new System.Drawing.Size(134, 20);
		textBox16.Size = size;
		this.txtGatePassNoSrch.TabIndex = 2;
		this.lblGatePassNo.AutoSize = true;
		System.Windows.Forms.Label label23 = this.lblGatePassNo;
		location = new System.Drawing.Point(9, 24);
		label23.Location = location;
		this.lblGatePassNo.Name = "lblGatePassNo";
		System.Windows.Forms.Label label24 = this.lblGatePassNo;
		size = new System.Drawing.Size(73, 13);
		label24.Size = size;
		this.lblGatePassNo.TabIndex = 36;
		this.lblGatePassNo.Text = "Gate Pass No";
		this.GroupBox5.Controls.Add(this.cboTransType);
		this.GroupBox5.Controls.Add(this.lblSupplierRecords);
		System.Windows.Forms.GroupBox groupBox13 = this.GroupBox5;
		location = new System.Drawing.Point(5, 15);
		groupBox13.Location = location;
		this.GroupBox5.Name = "GroupBox5";
		System.Windows.Forms.GroupBox groupBox14 = this.GroupBox5;
		size = new System.Drawing.Size(237, 48);
		groupBox14.Size = size;
		this.GroupBox5.TabIndex = 37;
		this.GroupBox5.TabStop = false;
		this.GroupBox5.Text = "Transaction Type";
		this.cboTransType.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this.cboTransType.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
		this.cboTransType.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox5 = this.cboTransType;
		location = new System.Drawing.Point(93, 18);
		comboBox5.Location = location;
		this.cboTransType.Name = "cboTransType";
		System.Windows.Forms.ComboBox comboBox6 = this.cboTransType;
		size = new System.Drawing.Size(138, 21);
		comboBox6.Size = size;
		this.cboTransType.TabIndex = 0;
		this.lblSupplierRecords.AutoSize = true;
		System.Windows.Forms.Label label25 = this.lblSupplierRecords;
		location = new System.Drawing.Point(2, 22);
		label25.Location = location;
		this.lblSupplierRecords.Name = "lblSupplierRecords";
		System.Windows.Forms.Label label26 = this.lblSupplierRecords;
		size = new System.Drawing.Size(86, 13);
		label26.Size = size;
		this.lblSupplierRecords.TabIndex = 32;
		this.lblSupplierRecords.Text = "Transaction type";
		System.Windows.Forms.Button button = this.btnSearch;
		location = new System.Drawing.Point(914, 17);
		button.Location = location;
		this.btnSearch.Name = "btnSearch";
		System.Windows.Forms.Button button2 = this.btnSearch;
		size = new System.Drawing.Size(67, 46);
		button2.Size = size;
		this.btnSearch.TabIndex = 9;
		this.btnSearch.Text = "Search";
		this.btnSearch.UseVisualStyleBackColor = true;
		this.GroupBox4.Controls.Add(this.txtBatchFrom);
		this.GroupBox4.Controls.Add(this.txtBatchTo);
		System.Windows.Forms.GroupBox groupBox15 = this.GroupBox4;
		location = new System.Drawing.Point(486, 13);
		groupBox15.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox16 = this.GroupBox4;
		size = new System.Drawing.Size(179, 48);
		groupBox16.Size = size;
		this.GroupBox4.TabIndex = 35;
		this.GroupBox4.TabStop = false;
		this.GroupBox4.Text = "Batch Range";
		System.Windows.Forms.TextBox textBox17 = this.txtBatchFrom;
		location = new System.Drawing.Point(8, 22);
		textBox17.Location = location;
		this.txtBatchFrom.MaxLength = 0;
		this.txtBatchFrom.Name = "txtBatchFrom";
		System.Windows.Forms.TextBox textBox18 = this.txtBatchFrom;
		size = new System.Drawing.Size(78, 20);
		textBox18.Size = size;
		this.txtBatchFrom.TabIndex = 37;
		this.txtBatchFrom.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.TextBox textBox19 = this.txtBatchTo;
		location = new System.Drawing.Point(92, 22);
		textBox19.Location = location;
		this.txtBatchTo.MaxLength = 0;
		this.txtBatchTo.Name = "txtBatchTo";
		System.Windows.Forms.TextBox textBox20 = this.txtBatchTo;
		size = new System.Drawing.Size(78, 20);
		textBox20.Size = size;
		this.txtBatchTo.TabIndex = 38;
		this.txtBatchTo.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.GroupBox3.Controls.Add(this.dtpTo);
		this.GroupBox3.Controls.Add(this.dtpFrom);
		System.Windows.Forms.GroupBox groupBox17 = this.GroupBox3;
		location = new System.Drawing.Point(248, 13);
		groupBox17.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox18 = this.GroupBox3;
		size = new System.Drawing.Size(228, 48);
		groupBox18.Size = size;
		this.GroupBox3.TabIndex = 34;
		this.GroupBox3.TabStop = false;
		this.GroupBox3.Text = "Date Range";
		this.dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker5 = this.dtpTo;
		location = new System.Drawing.Point(118, 19);
		dateTimePicker5.Location = location;
		this.dtpTo.Name = "dtpTo";
		System.Windows.Forms.DateTimePicker dateTimePicker6 = this.dtpTo;
		size = new System.Drawing.Size(102, 20);
		dateTimePicker6.Size = size;
		this.dtpTo.TabIndex = 34;
		this.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker7 = this.dtpFrom;
		location = new System.Drawing.Point(6, 19);
		dateTimePicker7.Location = location;
		this.dtpFrom.Name = "dtpFrom";
		System.Windows.Forms.DateTimePicker dateTimePicker8 = this.dtpFrom;
		size = new System.Drawing.Size(106, 20);
		dateTimePicker8.Size = size;
		this.dtpFrom.TabIndex = 33;
		this.Panel1.Controls.Add(this.ToolStrip2);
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
		location = new System.Drawing.Point(0, 540);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		size = new System.Drawing.Size(1030, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 14;
		this.btnExit.ImageIndex = 4;
		this.btnExit.ImageList = this.ImageList1;
		System.Windows.Forms.Button button3 = this.btnExit;
		location = new System.Drawing.Point(965, 0);
		button3.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button4 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button4.Size = size;
		this.btnExit.TabIndex = 1;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		this.ImageList1.ImageStream = (System.Windows.Forms.ImageListStreamer)resources.GetObject("ImageList1.ImageStream");
		this.ImageList1.TransparentColor = System.Drawing.Color.Transparent;
		this.ImageList1.Images.SetKeyName(0, "Update.ico");
		this.ImageList1.Images.SetKeyName(1, "cancel_up.ico");
		this.ImageList1.Images.SetKeyName(2, "delete_up.ico");
		this.ImageList1.Images.SetKeyName(3, "edit_up.ico");
		this.ImageList1.Images.SetKeyName(4, "exit_up.ico");
		this.ImageList1.Images.SetKeyName(5, "first_up.ico");
		this.ImageList1.Images.SetKeyName(6, "last_up.ico");
		this.ImageList1.Images.SetKeyName(7, "new_up.ico");
		this.ImageList1.Images.SetKeyName(8, "next_up.ico");
		this.ImageList1.Images.SetKeyName(9, "previous_up.ico");
		this.ImageList1.Images.SetKeyName(10, "save_up.ico");
		this.btnFirst.ImageIndex = 5;
		this.btnFirst.ImageList = this.ImageList1;
		System.Windows.Forms.Button button5 = this.btnFirst;
		location = new System.Drawing.Point(12, 0);
		button5.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button6 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button6.Size = size;
		this.btnFirst.TabIndex = 0;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		this.btnCancel.ImageIndex = 1;
		this.btnCancel.ImageList = this.ImageList1;
		System.Windows.Forms.Button button7 = this.btnCancel;
		location = new System.Drawing.Point(565, 0);
		button7.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button8 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button8.Size = size;
		this.btnCancel.TabIndex = 0;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		this.btnPrevious.ImageIndex = 9;
		this.btnPrevious.ImageList = this.ImageList1;
		System.Windows.Forms.Button button9 = this.btnPrevious;
		location = new System.Drawing.Point(66, 0);
		button9.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button10 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button10.Size = size;
		this.btnPrevious.TabIndex = 1;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		this.btnDelete.ImageIndex = 2;
		this.btnDelete.ImageList = this.ImageList1;
		System.Windows.Forms.Button button11 = this.btnDelete;
		location = new System.Drawing.Point(511, 0);
		button11.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button12 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button12.Size = size;
		this.btnDelete.TabIndex = 7;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		this.btnNext.ImageIndex = 8;
		this.btnNext.ImageList = this.ImageList1;
		System.Windows.Forms.Button button13 = this.btnNext;
		location = new System.Drawing.Point(120, 0);
		button13.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button14 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button14.Size = size;
		this.btnNext.TabIndex = 2;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		this.btnUpdate.ImageIndex = 3;
		this.btnUpdate.ImageList = this.ImageList1;
		System.Windows.Forms.Button button15 = this.btnUpdate;
		location = new System.Drawing.Point(457, 0);
		button15.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button16 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button16.Size = size;
		this.btnUpdate.TabIndex = 6;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		this.btnLast.ImageIndex = 6;
		this.btnLast.ImageList = this.ImageList1;
		System.Windows.Forms.Button button17 = this.btnLast;
		location = new System.Drawing.Point(174, 0);
		button17.Location = location;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button18 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button18.Size = size;
		this.btnLast.TabIndex = 3;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		this.btnSave.ImageIndex = 10;
		this.btnSave.ImageList = this.ImageList1;
		System.Windows.Forms.Button button19 = this.btnSave;
		location = new System.Drawing.Point(403, 0);
		button19.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button20 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button20.Size = size;
		this.btnSave.TabIndex = 5;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		this.btnNew.ImageIndex = 7;
		this.btnNew.ImageList = this.ImageList1;
		System.Windows.Forms.Button button21 = this.btnNew;
		location = new System.Drawing.Point(349, 0);
		button21.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button22 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button22.Size = size;
		this.btnNew.TabIndex = 4;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		this.ToolStrip2.BackColor = System.Drawing.Color.FromArgb(201, 222, 250);
		this.ToolStrip2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
		this.ToolStrip2.Dock = System.Windows.Forms.DockStyle.None;
		this.ToolStrip2.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
		this.ToolStrip2.Items.AddRange(new System.Windows.Forms.ToolStripItem[1] { this.ToolStripSplitButton1 });
		System.Windows.Forms.ToolStrip toolStrip = this.ToolStrip2;
		location = new System.Drawing.Point(688, 5);
		toolStrip.Location = location;
		this.ToolStrip2.Name = "ToolStrip2";
		System.Windows.Forms.ToolStrip toolStrip2 = this.ToolStrip2;
		size = new System.Drawing.Size(92, 39);
		toolStrip2.Size = size;
		this.ToolStrip2.TabIndex = 58;
		this.ToolStrip2.Text = "ToolStrip2";
		this.ToolStripSplitButton1.AutoSize = false;
		this.ToolStripSplitButton1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
		this.ToolStripSplitButton1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
		this.ToolStripSplitButton1.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[1] { this.btnMemberConfiguration });
		this.ToolStripSplitButton1.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.ToolStripSplitButton1.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
		this.ToolStripSplitButton1.ImageTransparentColor = System.Drawing.Color.Red;
		this.ToolStripSplitButton1.Name = "ToolStripSplitButton1";
		System.Windows.Forms.ToolStripSplitButton toolStripSplitButton = this.ToolStripSplitButton1;
		size = new System.Drawing.Size(58, 36);
		toolStripSplitButton.Size = size;
		this.ToolStripSplitButton1.Text = "ToolStripSplitButton1";
		this.ToolStripSplitButton1.ToolTipText = "Related Operations";
		this.btnMemberConfiguration.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.btnMemberConfiguration.Name = "btnMemberConfiguration";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem = this.btnMemberConfiguration;
		size = new System.Drawing.Size(196, 22);
		toolStripMenuItem.Size = size;
		this.btnMemberConfiguration.Text = "Member Configuration";
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		size = new System.Drawing.Size(1030, 746);
		this.ClientSize = size;
		this.ControlBox = false;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabDispatchManagment);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.KeyPreview = true;
		this.Name = "frmDispatchManagment";
		this.Text = "Dispatch Managment";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.TabDispatchManagment.ResumeLayout(false);
		this.TabPage1.ResumeLayout(false);
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.grpCustomerInfo.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdCustomerInfo).EndInit();
		this.grpDispatch.ResumeLayout(false);
		this.grpDispatch.PerformLayout();
		this.TabpgSeach.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.GroupBox6.ResumeLayout(false);
		this.GroupBox8.ResumeLayout(false);
		this.GroupBox8.PerformLayout();
		this.GroupBox5.ResumeLayout(false);
		this.GroupBox5.PerformLayout();
		this.GroupBox4.ResumeLayout(false);
		this.GroupBox4.PerformLayout();
		this.GroupBox3.ResumeLayout(false);
		this.Panel1.ResumeLayout(false);
		this.Panel1.PerformLayout();
		this.ToolStrip2.ResumeLayout(false);
		this.ToolStrip2.PerformLayout();
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			grdAllRecords.RootTable.Columns[0].FormatString = "";
			grdAllRecords.RootTable.Columns[0].Visible = false;
			grdAllRecords.RootTable.Columns[1].FormatString = "";
			grdAllRecords.RootTable.Columns[1].Width = 70;
			grdAllRecords.RootTable.Columns[1].Caption = "Batch NO";
			grdAllRecords.RootTable.Columns[1].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[2].FormatString = "";
			grdAllRecords.RootTable.Columns[2].Width = 100;
			grdAllRecords.RootTable.Columns[2].Caption = "Gate Pass NO";
			grdAllRecords.RootTable.Columns[4].FormatString = "";
			grdAllRecords.RootTable.Columns[4].Width = 70;
			grdAllRecords.RootTable.Columns[4].Caption = "Quantity";
			grdAllRecords.RootTable.Columns[4].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[5].FormatString = "";
			grdAllRecords.RootTable.Columns[5].Width = 85;
			grdAllRecords.RootTable.Columns[5].Caption = "Date";
			grdAllRecords.RootTable.Columns[5].FormatString = "dd/MM/yyyy";
			grdAllRecords.RootTable.Columns[3].FormatString = "";
			grdAllRecords.RootTable.Columns[3].Caption = "Transaction Type";
			grdAllRecords.RootTable.Columns[6].Width = 200;
			grdAllRecords.RootTable.Columns[6].Caption = "Remarks";
			grdAllRecords.RootTable.Columns[7].Width = 150;
			grdAllRecords.RootTable.Columns[7].Visible = false;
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
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Disabled.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = false;
				btnSave.Enabled = false;
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
				btnCancel.Enabled = false;
				SetNavigationButtons(global::Utility.Utility.EnumDataMode.Edit);
				grdAllRecords.Enabled = true;
				SecurityMode = global::Utility.Utility.EnumDataMode.Disabled;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.New.ToString(), TextCompare: false) == 0)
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
				btnCancel.Enabled = true;
				SetNavigationButtons(Mode);
				grdAllRecords.Enabled = false;
				SecurityMode = global::Utility.Utility.EnumDataMode.New;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Edit.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = true;
				btnSave.Enabled = false;
				if (mobjControlList["btnUpdate"] == null)
				{
					btnUpdate.Enabled = false;
				}
				else
				{
					btnUpdate.Enabled = true;
				}
				if (mobjControlList["btnDelete"] == null)
				{
					btnDelete.Enabled = false;
				}
				else
				{
					btnDelete.Enabled = true;
				}
				btnCancel.Enabled = false;
				SetNavigationButtons(Mode);
				grdAllRecords.Enabled = true;
				grdAllRecords.Focus();
				SecurityMode = global::Utility.Utility.EnumDataMode.Edit;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.ReadOnly.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = true;
				btnSave.Enabled = false;
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
				btnCancel.Enabled = false;
				SetNavigationButtons(Mode);
				grdAllRecords.Enabled = true;
				grdAllRecords.Focus();
				SecurityMode = global::Utility.Utility.EnumDataMode.ReadOnly;
			}
			if (mobjControlList["btnExport"] == null)
			{
				UiCtrlGridBar2.btnExport.Enabled = false;
				UiCtrlGridBar2.btnCSV.Enabled = false;
			}
			if (mobjControlList["btnPrint"] == null)
			{
				UiCtrlGridBar2.btnPrint.Enabled = false;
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
		checked
		{
			try
			{
				if (IsValidate(global::Utility.Utility.EnumDataMode.Disabled, "BackEndDeleteValidation"))
				{
					DialogResult dialogResult = DialogResult.Yes;
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgDelete"), MessageBoxDefaultButton.Button2);
					if (dialogResult == DialogResult.Yes && new DispatchManagmentDAL().Deleted(mobjModel))
					{
						int num = grdAllRecords.Row;
						GetAllRecords();
						grdAllRecords_SelectionChanged(null, null);
						if (num > grdAllRecords.RowCount - 1)
						{
							num = grdAllRecords.RowCount - 1;
						}
						if (num >= 0)
						{
							grdAllRecords.Row = num;
						}
					}
				}
				GetAllRecords();
				if (grdAllRecords.RowCount == 0)
				{
					ReSetControls();
				}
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

	bool IGeneral.Delete(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Delete
		return this.Delete(Condition);
	}

	public void FillCombos(string Condition = "")
	{
		try
		{
			DataTable dataTable = new DispatchManagmentDAL().FillTransType();
			DataRow dataRow = dataTable.NewRow();
			dataRow["Id"] = 0;
			dataRow["Description"] = ModUtlVariables.gstrComboZeroIndexString;
			dataTable.Rows.InsertAt(dataRow, 0);
			ddlTransType.DisplayMember = "Description";
			ddlTransType.ValueMember = "Id";
			ddlTransType.DataSource = dataTable;
			DataTable dataTable2 = new DispatchManagmentDAL().FillTransType();
			DataRow dataRow2 = dataTable2.NewRow();
			dataRow2["Id"] = 0;
			dataRow2["Description"] = ModUtlVariables.gstrComboZeroIndexString;
			dataTable2.Rows.InsertAt(dataRow2, 0);
			cboTransType.DisplayMember = "Description";
			cboTransType.ValueMember = "Id";
			cboTransType.DataSource = dataTable2;
			DataTable dataSource = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetUserShopList.ToString()]).Copy();
			cmbShop.DisplayMember = "Shop";
			cmbShop.ValueMember = "Shop ID";
			cmbShop.DataSource = dataSource;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	void IGeneral.FillCombos(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in FillCombos
		this.FillCombos(Condition);
	}

	public void FillModel(string Condition = "")
	{
		mobjModel = new DispatchManagmentModel();
		try
		{
			DispatchManagmentModel dispatchManagmentModel = mobjModel;
			if (grpDispatch.Enabled)
			{
				dispatchManagmentModel.CNno = txtCNno.Text;
				dispatchManagmentModel.receiveBy = funFilterReserveText(txtRcvdBy.Text);
				dispatchManagmentModel.Shop = Conversions.ToInteger(cmbShop.SelectedValue);
				dispatchManagmentModel.Weight = Conversions.ToDecimal(txtWeight.Text);
				dispatchManagmentModel.DateDispatch = dtpDate.Value;
			}
			dispatchManagmentModel.DispatchID = intPkId;
			dispatchManagmentModel.BatchNO = txtBatchNO.Text;
			dispatchManagmentModel.GatePassNO = funFilterReserveText(txtGatePassNO.Text);
			dispatchManagmentModel.Quantity = txtQuantity.Text;
			dispatchManagmentModel.DispatchDate = DateTimePicker1.Value;
			dispatchManagmentModel.TransType = Conversions.ToInteger(ddlTransType.SelectedValue);
			dispatchManagmentModel.Remarks = funFilterReserveText(txtRemarks.Text);
			dispatchManagmentModel.ActivityLog.ShopID = -1;
			dispatchManagmentModel.ActivityLog.ScreenTitle = TabDispatchManagment.Text;
			dispatchManagmentModel.ActivityLog.LogGroup = "HOActivities";
			dispatchManagmentModel.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
			dispatchManagmentModel = null;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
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
			string empty = string.Empty;
			empty = "convert(datetime, convert(varchar , left(tblDispatchManagment.date,11),102),102) between '" + dtpFrom.Value.ToString("yyyy-MM-dd") + "' AND '" + dtpTo.Value.ToString("yyyy-MM-dd") + "'";
			if (cboTransType.SelectedIndex > 0)
			{
				empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(empty + " AND tblDispatchManagment.trans_type_id=", cboTransType.SelectedValue), ""));
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtBatchFrom.Text, string.Empty, TextCompare: false) != 0)
			{
				empty = empty + "  AND tblDispatchManagment.batch_id >= " + txtBatchFrom.Text + " ";
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtBatchTo.Text, string.Empty, TextCompare: false) != 0)
			{
				empty = empty + "  AND tblDispatchManagment.batch_id <= " + txtBatchTo.Text + " ";
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtGatePassNoSrch.Text, string.Empty, TextCompare: false) != 0)
			{
				empty = empty + "  AND tblDispatchManagment.gate_pass_no = '" + txtGatePassNoSrch.Text + "'";
			}
			empty = "Where " + empty;
			DataTable all = new DispatchManagmentDAL().GetAll(empty);
			if (all.Rows.Count > 0)
			{
				grdAllRecords.DataSource = all;
				grdAllRecords.RetrieveStructure();
				ApplyGridSettings();
			}
			else
			{
				grdAllRecords.DataSource = null;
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

	void IGeneral.GetAllRecords(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in GetAllRecords
		this.GetAllRecords(Condition);
	}

	public bool IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		bool result = default(bool);
		try
		{
			if (grpDispatch.Enabled)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(cmbShop.SelectedValue, 0, TextCompare: false))
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgShop"));
					cmbShop.Focus();
					result = false;
					return result;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtCNno.Text.Trim(), string.Empty, TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgCNno"));
					txtCNno.Focus();
					result = false;
					return result;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtWeight.Text.Trim(), string.Empty, TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgWeight"));
					txtWeight.Focus();
					result = false;
					return result;
				}
				if (!Versioned.IsNumeric(txtWeight.Text.Trim()))
				{
					txtWeight.Text = "";
					ModUtlGlobalFunctions.ShowValidationMessage("Weight should be numeric");
					txtWeight.Focus();
					result = false;
					return result;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtRcvdBy.Text.Trim(), string.Empty, TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRcevBy"));
					txtRcvdBy.Focus();
					result = false;
					return result;
				}
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtBatchNO.Text.Trim(), string.Empty, TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgBatchNo"));
				txtBatchNO.Focus();
				result = false;
				return result;
			}
			if (!Versioned.IsNumeric(txtBatchNO.Text.Trim()))
			{
				txtBatchNO.Text = string.Empty;
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgBatchNOText"));
				txtBatchNO.Focus();
				result = false;
				return result;
			}
			if (Mode == global::Utility.Utility.EnumDataMode.New)
			{
				string val = txtBatchNO.Text;
				if (new DispatchManagmentDAL().SelectBatchNO1(val))
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgBatchNoExist"));
					txtBatchNO.Text = "";
					txtBatchNO.Focus();
					result = false;
					return result;
				}
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtGatePassNO.Text.Trim(), string.Empty, TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgGatePassNo"));
				txtGatePassNO.Focus();
				result = false;
				return result;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtQuantity.Text.Trim(), string.Empty, TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgQuantity"));
				txtQuantity.Focus();
				result = false;
				return result;
			}
			if (!Versioned.IsNumeric(txtQuantity.Text.Trim()))
			{
				txtQuantity.Text = "";
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgQuantityText"));
				txtQuantity.Focus();
				result = false;
				return result;
			}
			if (Mode != global::Utility.Utility.EnumDataMode.New || !IsDispatch(Conversions.ToInteger(ddlTransType.SelectedValue)) || SecurityMode != global::Utility.Utility.EnumDataMode.New || !Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(ddlTransType.SelectedValue, 0, TextCompare: false))
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(ddlTransType.SelectedValue, 0, TextCompare: false))
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgTransType"));
					ddlTransType.Focus();
					result = false;
					return result;
				}
				FillModel();
				result = true;
				return result;
			}
			ModUtlGlobalFunctions.ShowValidationMessage("Please select valid transaction type");
			ddlTransType.SelectedValue = 0;
			ddlTransType.Focus();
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

	bool IGeneral.IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in IsValidate
		return this.IsValidate(Mode, Condition);
	}

	public void ReSetControls(string Condition = "")
	{
		try
		{
			int batchNo = new DispatchManagmentDAL().GetBatchNo();
			txtBatchNO.Text = Conversions.ToString(checked(batchNo + 1));
			ActiveControl = txtBatchNO;
			intPkId = 0;
			txtGatePassNO.Text = "";
			txtQuantity.Text = "";
			ddlTransType.SelectedValue = 0;
			txtRemarks.Text = "";
			grpCustomerInfo.Visible = false;
			txtCNno.Text = string.Empty;
			txtWeight.Text = string.Empty;
			cmbShop.SelectedValue = 0;
			txtRcvdBy.Text = string.Empty;
			dtpDate.Value = DateTime.Now;
			dtpFrom.Value = DateTime.Now;
			dtpTo.Value = DateTime.Now;
			DateTimePicker1.Value = DateTime.Now;
			cboTransType.SelectedValue = 0;
			txtGatePassNoSrch.Text = string.Empty;
			txtBatchTo.Text = string.Empty;
			txtBatchFrom.Text = string.Empty;
			ApplySecurity(global::Utility.Utility.EnumDataMode.New);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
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
			if (IsValidate(global::Utility.Utility.EnumDataMode.New))
			{
				DialogResult dialogResult = DialogResult.Yes;
				if (ModUtlVariables.gblnShowSaveConfirmationMessages)
				{
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgSave"), MessageBoxDefaultButton.Button1);
				}
				if (dialogResult == DialogResult.Yes)
				{
					if (new DispatchManagmentDAL().Add(mobjModel))
					{
						GetAllRecords();
					}
					ReSetControls();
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
		bool result = default(bool);
		return result;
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
				if (IsValidate(global::Utility.Utility.EnumDataMode.Edit))
				{
					DialogResult dialogResult = DialogResult.Yes;
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgUpdate"), MessageBoxDefaultButton.Button1);
					if (dialogResult == DialogResult.Yes)
					{
						if (grpCustomerInfo.Visible)
						{
							DataTable dataTable = new DataTable();
							dataTable = ((DataTable)grdCustomerInfo.DataSource).GetChanges(DataRowState.Modified);
							List<CustomerInfoModel> list = new List<CustomerInfoModel>();
							int num = 0;
							if (dataTable != null)
							{
								foreach (DataRow row in dataTable.Rows)
								{
									CustomerInfoModel customerInfoModel = new CustomerInfoModel();
									CustomerInfoModel customerInfoModel2 = customerInfoModel;
									customerInfoModel2.BatchID = Conversions.ToInteger(txtBatchNO.Text);
									customerInfoModel2.CardNO = Conversions.ToInteger(dataTable.Rows[num][0].ToString());
									customerInfoModel2.CustomerCNIC = Conversions.ToInteger(dataTable.Rows[num][1].ToString());
									customerInfoModel2.Remarks = dataTable.Rows[num][2].ToString();
									customerInfoModel2 = null;
									list.Add(customerInfoModel);
									num++;
								}
								if (!new DispatchManagmentDAL().AddCustomerInfo(list))
								{
								}
							}
						}
						bool isdispatch = false;
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtCNno.Text, string.Empty, TextCompare: false) != 0)
						{
							isdispatch = true;
						}
						if (new DispatchManagmentDAL().Update(mobjModel, isdispatch))
						{
							GetAllRecords();
							short num2 = (short)(grdAllRecords.RowCount - 1);
							short num3 = 0;
							while (true)
							{
								short num4 = num3;
								short num5 = num2;
								if (num4 > num5)
								{
									break;
								}
								if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecords.GetRow(num3).Cells[0].Value, mobjModel.DispatchID, TextCompare: false))
								{
									grdAllRecords.Row = num3;
									break;
								}
								num3 = (short)unchecked(num3 + 1);
							}
							grdAllRecords_SelectionChanged(null, null);
							if (ModUtlVariables.gblnShowAfterUpdateMessages)
							{
								ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgAfterUpdate"));
							}
						}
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
			bool result = default(bool);
			return result;
		}
	}

	bool IGeneral.Update(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Update
		return this.Update(Condition);
	}

	private void frmDispatchManagment_FormClosing(object sender, FormClosingEventArgs e)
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

	private void frmDispatchManagment_KeyDown(object sender, KeyEventArgs e)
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
				if (btnUpdate.Enabled)
				{
					Update();
				}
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
			else if (e.Control & (e.KeyCode == Keys.E))
			{
				if (btnCancel.Enabled)
				{
					SecurityMode = global::Utility.Utility.EnumDataMode.Edit;
					grdAllRecords_SelectionChanged(null, null);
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
						Help.ShowHelp(this, Application.StartupPath + "\\Help\\CandelaHelp.chm", HelpNavigator.KeywordIndex, "Dispatch Managment");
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

	private void frmDispatchManagment_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			SetButtonImages();
			FillCombos();
			GetAllRecords();
			ReSetControls();
			ApplySecurity(global::Utility.Utility.EnumDataMode.New);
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
			Button button = (Button)sender;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnNew.Name, TextCompare: false) == 0)
			{
				if (TabDispatchManagment.SelectedIndex == 1)
				{
					TabDispatchManagment.SelectedIndex = 0;
				}
				ApplySecurity(global::Utility.Utility.EnumDataMode.New);
				ReSetControls();
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnExit.Name, TextCompare: false) == 0)
			{
				Close();
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnCancel.Name, TextCompare: false) == 0 && grdAllRecords.RowCount > 0)
			{
				ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
				grdAllRecords_SelectionChanged(null, null);
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnSave.Name, TextCompare: false) == 0)
			{
				Save();
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnUpdate.Name, TextCompare: false) == 0)
			{
				Update();
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnDelete.Name, TextCompare: false) == 0)
			{
				Delete();
				if (grdAllRecords.RowCount == 0)
				{
					ApplySecurity(global::Utility.Utility.EnumDataMode.New);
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

	private void grdAllRecords_DoubleClick(object sender, EventArgs e)
	{
		TabDispatchManagment.SelectedIndex = 0;
		grdAllRecords_SelectionChanged(null, null);
		GetDispatchDetail();
	}

	private void grdAllRecords_SelectionChanged(object sender, EventArgs e)
	{
		try
		{
			if (SecurityMode != global::Utility.Utility.EnumDataMode.Edit)
			{
				return;
			}
			if (grdAllRecords.RowCount > 0)
			{
				if (grdAllRecords.RootTable.Columns.Count == 0)
				{
					return;
				}
				if (grdAllRecords.GetRow() != null)
				{
					if (grdAllRecords.GetRow().RowType == RowType.TotalRow)
					{
						grdAllRecords.Row = checked(grdAllRecords.Row - 1);
						return;
					}
					if (grdAllRecords.GetRow().RowType != RowType.FilterRow)
					{
						BatchID = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(1).ToString()), " ", grdAllRecords.GetValue(1).ToString()));
						intPkId = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(0).ToString()), 0, Convert.ToInt32(grdAllRecords.GetValue(0).ToString())));
						txtBatchNO.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(1).ToString()), " ", grdAllRecords.GetValue(1).ToString()));
						txtGatePassNO.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(2).ToString()), " ", grdAllRecords.GetValue(2).ToString()));
						txtQuantity.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(4).ToString()), " ", grdAllRecords.GetValue(4).ToString()));
						DateTimePicker1.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(5).ToString()), " ", grdAllRecords.GetValue(5).ToString()));
						ddlTransType.SelectedValue = RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(7).ToString()), " ", grdAllRecords.GetValue(7).ToString()));
						txtRemarks.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(6).ToString()), " ", grdAllRecords.GetValue(6).ToString()));
					}
				}
			}
			if (grdAllRecords.RowCount > 0)
			{
				ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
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

	private void btnFirst_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				Button button = (Button)sender;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnFirst.Name, TextCompare: false) == 0)
				{
					grdAllRecords.Row = 0;
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnPrevious.Name, TextCompare: false) == 0)
				{
					if (grdAllRecords.Row > 0)
					{
						grdAllRecords.Row -= 1;
					}
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnNext.Name, TextCompare: false) == 0)
				{
					if (grdAllRecords.Row >= 0)
					{
						grdAllRecords.Row += 1;
					}
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnLast.Name, TextCompare: false) == 0)
				{
					grdAllRecords.Row = grdAllRecords.RowCount - 1;
				}
				GetDispatchDetail();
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

	private void OK_Button_Click(object sender, EventArgs e)
	{
		try
		{
			grpDispatch.Visible = false;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void txtCNno_TextChanged1(object sender, EventArgs e)
	{
		try
		{
			if (!Versioned.IsNumeric(txtCNno.Text.Trim()))
			{
				txtCNno.Text = "";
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

	private bool IsDispatch(int Dispatch)
	{
		bool result = default(bool);
		try
		{
			if (new DispatchManagmentDAL().GetDispatchVal(Dispatch))
			{
				if (SecurityMode != global::Utility.Utility.EnumDataMode.New)
				{
					grpDispatch.Enabled = true;
				}
				result = true;
				return result;
			}
			grpDispatch.Enabled = false;
			result = false;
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

	private string funFilterReserveText(string Txt)
	{
		return Strings.Replace(Txt, "'", "''", 1, -1, CompareMethod.Text);
	}

	public bool isDispatchCheck(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled)
	{
		checked
		{
			if (IsDispatch(Conversions.ToInteger(ddlTransType.SelectedValue)))
			{
				if (SecurityMode == global::Utility.Utility.EnumDataMode.New)
				{
					ModUtlGlobalFunctions.ShowValidationMessage("Please select valid transaction type");
					ddlTransType.SelectedValue = 0;
					bool result = default(bool);
					return result;
				}
				GetDispatchDetail();
				if (grpCustomerInfo.Visible)
				{
					DataTable dataTable = new DataTable();
					DataColumn column = new DataColumn("CardNO", Type.GetType("System.Int64"));
					DataColumn column2 = new DataColumn("CustomerCNIC", Type.GetType("System.String"));
					DataColumn column3 = new DataColumn("Remarks", Type.GetType("System.String"));
					dataTable.Columns.Add(column);
					dataTable.Columns.Add(column2);
					dataTable.Columns.Add(column3);
					int num2 = default(int);
					short num = (short)num2;
					short num3 = 0;
					while (true)
					{
						short num4 = num3;
						short num5 = num;
						if (num4 > num5)
						{
							break;
						}
						DataRow row = dataTable.NewRow();
						dataTable.Rows.Add(row);
						num3 = (short)unchecked(num3 + 1);
					}
					dataTable.AcceptChanges();
					grdCustomerInfo.DataSource = dataTable;
					grdCustomerInfo.AllowEdit = InheritableBoolean.True;
					return true;
				}
			}
			else
			{
				GetDispatchDetail();
			}
			return false;
		}
	}

	private void GetDispatchDetail()
	{
		try
		{
			if (SecurityMode == global::Utility.Utility.EnumDataMode.Edit)
			{
				DataTable dispatchDetail = new DispatchManagmentDAL().GetDispatchDetail(BatchID);
				if (dispatchDetail.Rows.Count > 0)
				{
					txtCNno.Text = Conversions.ToString(dispatchDetail.Rows[0]["CN_no"]);
					txtWeight.Text = Conversions.ToString(dispatchDetail.Rows[0]["weight"]);
					txtRcvdBy.Text = Conversions.ToString(dispatchDetail.Rows[0]["Received_by"]);
					dtpDate.Value = Conversions.ToDate(dispatchDetail.Rows[0]["Date"]);
					cmbShop.SelectedValue = RuntimeHelpers.GetObjectValue(dispatchDetail.Rows[0]["shop_id"]);
				}
				else
				{
					txtCNno.Text = string.Empty;
					txtWeight.Text = string.Empty;
					txtRcvdBy.Text = string.Empty;
					dtpDate.Value = DateTime.Now;
					cmbShop.SelectedValue = 0;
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

	private void ddlTransType_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			isDispatchCheck();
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
		GetAllRecords();
	}

	private void EnableGroupDispatch()
	{
		if (IsDispatch(Conversions.ToInteger(ddlTransType.SelectedValue)))
		{
			grpDispatch.Enabled = true;
		}
		else
		{
			grpDispatch.Enabled = false;
		}
	}

	private void TabDispatchManagment_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (TabDispatchManagment.SelectedIndex == 1)
		{
			DataTable dataTable = (DataTable)grdAllRecords.DataSource;
			if (dataTable != null)
			{
				ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
				grdAllRecords_SelectionChanged(null, null);
			}
			else
			{
				ApplySecurity(global::Utility.Utility.EnumDataMode.New);
			}
		}
	}

	private void txtBatchNO_KeyPress(object sender, KeyPressEventArgs e)
	{
		try
		{
			if (Strings.Asc(e.KeyChar) != 8)
			{
				if (!Versioned.IsNumeric(e.KeyChar))
				{
					e.Handled = true;
				}
				else
				{
					e.Handled = false;
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void btnMemberConfiguration_Click(object sender, EventArgs e)
	{
		try
		{
			MDIParent1 mDIParent = default(MDIParent1);
			foreach (Form openForm in Application.OpenForms)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(openForm.Name, MyProject.Forms.MDIParent1.Name, TextCompare: false) == 0)
				{
					mDIParent = (MDIParent1)openForm;
				}
			}
			mDIParent.ShowForm(MyProject.Forms.frmMemberConfiguration);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowInformationMessage(ex2.Message.ToString());
			ProjectData.ClearProjectError();
		}
	}
}
