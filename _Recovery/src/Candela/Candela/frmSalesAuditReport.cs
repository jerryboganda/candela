using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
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
public class frmSalesAuditReport : Form, IGeneral, IReportsInterface
{
	private enum EnumAllGrid
	{
		SaleID,
		SaleDate,
		SaleTime,
		InvNo,
		Amount,
		MOP,
		UserName,
		NxtInvNo,
		Difference
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

	[AccessedThroughProperty("lblTitle")]
	private Label _lblTitle;

	[AccessedThroughProperty("TabSalesAudit")]
	private TabControl _TabSalesAudit;

	[AccessedThroughProperty("TabPgCriteria")]
	private TabPage _TabPgCriteria;

	[AccessedThroughProperty("btnGenerateReport")]
	private Button _btnGenerateReport;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("TabPgResult")]
	private TabPage _TabPgResult;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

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

	[AccessedThroughProperty("UiCtrlReportTemplate1")]
	private uiCtrlReportTemplate _UiCtrlReportTemplate1;

	[AccessedThroughProperty("UiCtrlReportCriteria1")]
	private uiCtrlReportCriteria _UiCtrlReportCriteria1;

	[AccessedThroughProperty("UiListControl1")]
	private uiListControl _UiListControl1;

	[AccessedThroughProperty("UiCtrlGridBar2")]
	private uiCtrlGridBar _UiCtrlGridBar2;

	[AccessedThroughProperty("GridEX1")]
	private GridEX _GridEX1;

	[AccessedThroughProperty("CheckBox1")]
	private CheckBox _CheckBox1;

	[AccessedThroughProperty("ComboBox1")]
	private ComboBox _ComboBox1;

	[AccessedThroughProperty("TabPage1")]
	private TabPage _TabPage1;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("CheckBox2")]
	private CheckBox _CheckBox2;

	[AccessedThroughProperty("Panel3")]
	private Panel _Panel3;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("Button1")]
	private Button _Button1;

	[AccessedThroughProperty("Button2")]
	private Button _Button2;

	[AccessedThroughProperty("Button3")]
	private Button _Button3;

	[AccessedThroughProperty("Button4")]
	private Button _Button4;

	[AccessedThroughProperty("Button5")]
	private Button _Button5;

	[AccessedThroughProperty("TextBox1")]
	private TextBox _TextBox1;

	[AccessedThroughProperty("Button6")]
	private Button _Button6;

	[AccessedThroughProperty("TabPage2")]
	private TabPage _TabPage2;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	[AccessedThroughProperty("ComboBox2")]
	private ComboBox _ComboBox2;

	[AccessedThroughProperty("Button7")]
	private Button _Button7;

	[AccessedThroughProperty("GroupBox5")]
	private GroupBox _GroupBox5;

	[AccessedThroughProperty("Button8")]
	private Button _Button8;

	[AccessedThroughProperty("Panel4")]
	private Panel _Panel4;

	[AccessedThroughProperty("Button9")]
	private Button _Button9;

	[AccessedThroughProperty("Button10")]
	private Button _Button10;

	[AccessedThroughProperty("Button11")]
	private Button _Button11;

	[AccessedThroughProperty("TabControl1")]
	private TabControl _TabControl1;

	[AccessedThroughProperty("GroupBox6")]
	private GroupBox _GroupBox6;

	[AccessedThroughProperty("dtpToDate")]
	private DateTimePicker _dtpToDate;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("dtpFromDate")]
	private DateTimePicker _dtpFromDate;

	[AccessedThroughProperty("GroupBox13")]
	private GroupBox _GroupBox13;

	[AccessedThroughProperty("rdoMissing")]
	private RadioButton _rdoMissing;

	[AccessedThroughProperty("rdoException")]
	private RadioButton _rdoException;

	[AccessedThroughProperty("lstShopInfo")]
	private uiListControl _lstShopInfo;

	[AccessedThroughProperty("rdoBoth")]
	private RadioButton _rdoBoth;

	private NameValueCollection mobjControlList;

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

	internal virtual TabControl TabSalesAudit
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabSalesAudit;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			TabControlCancelEventHandler value2 = TabSalesAudit_Selecting;
			if (_TabSalesAudit != null)
			{
				_TabSalesAudit.Selecting -= value2;
			}
			_TabSalesAudit = value;
			if (_TabSalesAudit != null)
			{
				_TabSalesAudit.Selecting += value2;
			}
		}
	}

	internal virtual TabPage TabPgCriteria
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgCriteria;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgCriteria = value;
		}
	}

	internal virtual Button btnGenerateReport
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnGenerateReport;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnGenerateReport_Click;
			if (_btnGenerateReport != null)
			{
				_btnGenerateReport.Click -= value2;
			}
			_btnGenerateReport = value;
			if (_btnGenerateReport != null)
			{
				_btnGenerateReport.Click += value2;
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

	internal virtual TabPage TabPgResult
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgResult;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgResult = value;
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
			_grdAllRecords = value;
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
			_btnDelete = value;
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

	internal virtual uiCtrlReportTemplate UiCtrlReportTemplate1
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlReportTemplate1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiCtrlReportTemplate.SelectIndexChangeEventHandler obj = UiCtrlReportTemplate1_SelectIndexChange;
			if (_UiCtrlReportTemplate1 != null)
			{
				_UiCtrlReportTemplate1.SelectIndexChange -= obj;
			}
			_UiCtrlReportTemplate1 = value;
			if (_UiCtrlReportTemplate1 != null)
			{
				_UiCtrlReportTemplate1.SelectIndexChange += obj;
			}
		}
	}

	internal virtual uiCtrlReportCriteria UiCtrlReportCriteria1
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlReportCriteria1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UiCtrlReportCriteria1 = value;
		}
	}

	internal virtual uiListControl UiListControl1
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiListControl1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UiListControl1 = value;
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

	internal virtual GridEX GridEX1
	{
		[DebuggerNonUserCode]
		get
		{
			return _GridEX1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GridEX1 = value;
		}
	}

	internal virtual CheckBox CheckBox1
	{
		[DebuggerNonUserCode]
		get
		{
			return _CheckBox1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CheckBox1 = value;
		}
	}

	internal virtual ComboBox ComboBox1
	{
		[DebuggerNonUserCode]
		get
		{
			return _ComboBox1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ComboBox1 = value;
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

	internal virtual CheckBox CheckBox2
	{
		[DebuggerNonUserCode]
		get
		{
			return _CheckBox2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkProductDetail_CheckedChanged;
			if (_CheckBox2 != null)
			{
				_CheckBox2.CheckedChanged -= value2;
			}
			_CheckBox2 = value;
			if (_CheckBox2 != null)
			{
				_CheckBox2.CheckedChanged += value2;
			}
		}
	}

	internal virtual Panel Panel3
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel3 = value;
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

	internal virtual Button Button1
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Button1 = value;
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
			_Button2 = value;
		}
	}

	internal virtual Button Button3
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Button3 = value;
		}
	}

	internal virtual Button Button4
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Button4 = value;
		}
	}

	internal virtual Button Button5
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Button5 = value;
		}
	}

	internal virtual TextBox TextBox1
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TextBox1 = value;
		}
	}

	internal virtual Button Button6
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Button6 = value;
		}
	}

	internal virtual TabPage TabPage2
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPage2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPage2 = value;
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

	internal virtual ComboBox ComboBox2
	{
		[DebuggerNonUserCode]
		get
		{
			return _ComboBox2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ComboBox2 = value;
		}
	}

	internal virtual Button Button7
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnGenerateReport_Click;
			if (_Button7 != null)
			{
				_Button7.Click -= value2;
			}
			_Button7 = value;
			if (_Button7 != null)
			{
				_Button7.Click += value2;
			}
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

	internal virtual Button Button8
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Button8 = value;
		}
	}

	internal virtual Panel Panel4
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel4 = value;
		}
	}

	internal virtual Button Button9
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Button9 = value;
		}
	}

	internal virtual Button Button10
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Button10 = value;
		}
	}

	internal virtual Button Button11
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button11;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Button11 = value;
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
			_TabControl1 = value;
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

	internal virtual DateTimePicker dtpToDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpToDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpToDate = value;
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

	internal virtual DateTimePicker dtpFromDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpFromDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpFromDate = value;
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

	internal virtual RadioButton rdoMissing
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdoMissing;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = optSummaryReport_CheckedChanged;
			if (_rdoMissing != null)
			{
				_rdoMissing.CheckedChanged -= value2;
			}
			_rdoMissing = value;
			if (_rdoMissing != null)
			{
				_rdoMissing.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton rdoException
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdoException;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = optDetailReport_CheckedChanged;
			if (_rdoException != null)
			{
				_rdoException.CheckedChanged -= value2;
			}
			_rdoException = value;
			if (_rdoException != null)
			{
				_rdoException.CheckedChanged += value2;
			}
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
			uiListControl.SelectionChange obj = lstShopInfo_SelectedIndexChaned;
			if (_lstShopInfo != null)
			{
				_lstShopInfo.SelectedIndexChaned -= obj;
			}
			_lstShopInfo = value;
			if (_lstShopInfo != null)
			{
				_lstShopInfo.SelectedIndexChaned += obj;
			}
		}
	}

	internal virtual RadioButton rdoBoth
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdoBoth;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_rdoBoth = value;
		}
	}

	[DebuggerNonUserCode]
	public frmSalesAuditReport()
	{
		base.KeyDown += frmSalesAuditReport_KeyDown;
		base.Load += frmSalesAuditReport_Load;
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
		Janus.Windows.GridEX.GridEXLayout gridEXLayout = new Janus.Windows.GridEX.GridEXLayout();
		Janus.Windows.GridEX.GridEXLayout gridEXLayout2 = new Janus.Windows.GridEX.GridEXLayout();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.frmSalesAuditReport));
		this.Panel2 = new System.Windows.Forms.Panel();
		this.lblTitle = new System.Windows.Forms.Label();
		this.TabSalesAudit = new System.Windows.Forms.TabControl();
		this.TabPgCriteria = new System.Windows.Forms.TabPage();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.lstShopInfo = new Candela.uiListControl();
		this.GroupBox13 = new System.Windows.Forms.GroupBox();
		this.rdoBoth = new System.Windows.Forms.RadioButton();
		this.rdoMissing = new System.Windows.Forms.RadioButton();
		this.rdoException = new System.Windows.Forms.RadioButton();
		this.GroupBox6 = new System.Windows.Forms.GroupBox();
		this.dtpToDate = new System.Windows.Forms.DateTimePicker();
		this.Label1 = new System.Windows.Forms.Label();
		this.dtpFromDate = new System.Windows.Forms.DateTimePicker();
		this.btnGenerateReport = new System.Windows.Forms.Button();
		this.TabPgResult = new System.Windows.Forms.TabPage();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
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
		this.UiCtrlReportTemplate1 = new Candela.uiCtrlReportTemplate();
		this.UiCtrlReportCriteria1 = new Candela.uiCtrlReportCriteria();
		this.UiListControl1 = new Candela.uiListControl();
		this.UiCtrlGridBar2 = new Candela.uiCtrlGridBar();
		this.GridEX1 = new Janus.Windows.GridEX.GridEX();
		this.CheckBox1 = new System.Windows.Forms.CheckBox();
		this.ComboBox1 = new System.Windows.Forms.ComboBox();
		this.TabPage1 = new System.Windows.Forms.TabPage();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.CheckBox2 = new System.Windows.Forms.CheckBox();
		this.Panel3 = new System.Windows.Forms.Panel();
		this.Label2 = new System.Windows.Forms.Label();
		this.Label5 = new System.Windows.Forms.Label();
		this.Button1 = new System.Windows.Forms.Button();
		this.Button2 = new System.Windows.Forms.Button();
		this.Button3 = new System.Windows.Forms.Button();
		this.Button4 = new System.Windows.Forms.Button();
		this.Button5 = new System.Windows.Forms.Button();
		this.TextBox1 = new System.Windows.Forms.TextBox();
		this.Button6 = new System.Windows.Forms.Button();
		this.TabPage2 = new System.Windows.Forms.TabPage();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.Label6 = new System.Windows.Forms.Label();
		this.Label7 = new System.Windows.Forms.Label();
		this.ComboBox2 = new System.Windows.Forms.ComboBox();
		this.Button7 = new System.Windows.Forms.Button();
		this.GroupBox5 = new System.Windows.Forms.GroupBox();
		this.Button8 = new System.Windows.Forms.Button();
		this.Panel4 = new System.Windows.Forms.Panel();
		this.Button9 = new System.Windows.Forms.Button();
		this.Button10 = new System.Windows.Forms.Button();
		this.Button11 = new System.Windows.Forms.Button();
		this.TabControl1 = new System.Windows.Forms.TabControl();
		this.Panel2.SuspendLayout();
		this.TabSalesAudit.SuspendLayout();
		this.TabPgCriteria.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.GroupBox13.SuspendLayout();
		this.GroupBox6.SuspendLayout();
		this.TabPgResult.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.Panel1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.GridEX1).BeginInit();
		this.TabPage1.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.Panel3.SuspendLayout();
		this.TabPage2.SuspendLayout();
		this.GroupBox4.SuspendLayout();
		this.GroupBox5.SuspendLayout();
		this.Panel4.SuspendLayout();
		this.TabControl1.SuspendLayout();
		this.SuspendLayout();
		this.Panel2.Controls.Add(this.lblTitle);
		System.Windows.Forms.Panel panel = this.Panel2;
		System.Drawing.Point location = new System.Drawing.Point(0, 1);
		panel.Location = location;
		this.Panel2.Name = "Panel2";
		System.Windows.Forms.Panel panel2 = this.Panel2;
		System.Drawing.Size size = new System.Drawing.Size(1028, 37);
		panel2.Size = size;
		this.Panel2.TabIndex = 17;
		this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblTitle.ForeColor = System.Drawing.SystemColors.Desktop;
		System.Windows.Forms.Label label = this.lblTitle;
		location = new System.Drawing.Point(6, 6);
		label.Location = location;
		this.lblTitle.Name = "lblTitle";
		System.Windows.Forms.Label label2 = this.lblTitle;
		size = new System.Drawing.Size(499, 24);
		label2.Size = size;
		this.lblTitle.TabIndex = 16;
		this.lblTitle.Text = "B-12 Sales Audit Report";
		this.TabSalesAudit.Controls.Add(this.TabPgCriteria);
		this.TabSalesAudit.Controls.Add(this.TabPgResult);
		System.Windows.Forms.TabControl tabSalesAudit = this.TabSalesAudit;
		location = new System.Drawing.Point(0, 41);
		tabSalesAudit.Location = location;
		System.Windows.Forms.TabControl tabSalesAudit2 = this.TabSalesAudit;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		tabSalesAudit2.Margin = margin;
		this.TabSalesAudit.Name = "TabSalesAudit";
		System.Windows.Forms.TabControl tabSalesAudit3 = this.TabSalesAudit;
		location = new System.Drawing.Point(0, 0);
		tabSalesAudit3.Padding = location;
		this.TabSalesAudit.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabSalesAudit4 = this.TabSalesAudit;
		size = new System.Drawing.Size(1028, 518);
		tabSalesAudit4.Size = size;
		this.TabSalesAudit.TabIndex = 0;
		this.TabPgCriteria.Controls.Add(this.GroupBox1);
		this.TabPgCriteria.Controls.Add(this.btnGenerateReport);
		System.Windows.Forms.TabPage tabPgCriteria = this.TabPgCriteria;
		location = new System.Drawing.Point(4, 22);
		tabPgCriteria.Location = location;
		System.Windows.Forms.TabPage tabPgCriteria2 = this.TabPgCriteria;
		margin = new System.Windows.Forms.Padding(0);
		tabPgCriteria2.Margin = margin;
		this.TabPgCriteria.Name = "TabPgCriteria";
		System.Windows.Forms.TabPage tabPgCriteria3 = this.TabPgCriteria;
		size = new System.Drawing.Size(1020, 492);
		tabPgCriteria3.Size = size;
		this.TabPgCriteria.TabIndex = 0;
		this.TabPgCriteria.Text = "Criteria";
		this.TabPgCriteria.UseVisualStyleBackColor = true;
		this.GroupBox1.Controls.Add(this.lstShopInfo);
		this.GroupBox1.Controls.Add(this.GroupBox13);
		this.GroupBox1.Controls.Add(this.GroupBox6);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		location = new System.Drawing.Point(5, 3);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		size = new System.Drawing.Size(1004, 429);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 2;
		this.GroupBox1.TabStop = false;
		this.lstShopInfo.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstShopInfo.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstShopInfo.BackColor = System.Drawing.Color.Transparent;
		this.lstShopInfo.disableWhenChecked = false;
		this.lstShopInfo.HeadingLabelName = null;
		this.lstShopInfo.HeadingText = "Shop Info";
		Candela.uiListControl obj = this.lstShopInfo;
		location = new System.Drawing.Point(771, 19);
		obj.Location = location;
		this.lstShopInfo.Name = "lstShopInfo";
		this.lstShopInfo.ShopOwnerID = null;
		this.lstShopInfo.ShowAddNewButton = false;
		this.lstShopInfo.ShowFilterButton = true;
		this.lstShopInfo.ShowInverse = false;
		this.lstShopInfo.ShowMagnifierButton = false;
		this.lstShopInfo.ShowNoCheck = false;
		this.lstShopInfo.ShowResetAllButton = false;
		this.lstShopInfo.ShowSelectall = false;
		Candela.uiListControl obj2 = this.lstShopInfo;
		size = new System.Drawing.Size(225, 369);
		obj2.Size = size;
		this.lstShopInfo.TabIndex = 6;
		this.lstShopInfo.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		this.GroupBox13.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox13.Controls.Add(this.rdoBoth);
		this.GroupBox13.Controls.Add(this.rdoMissing);
		this.GroupBox13.Controls.Add(this.rdoException);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox13;
		location = new System.Drawing.Point(6, 84);
		groupBox3.Location = location;
		this.GroupBox13.Name = "GroupBox13";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox13;
		size = new System.Drawing.Size(314, 38);
		groupBox4.Size = size;
		this.GroupBox13.TabIndex = 3;
		this.GroupBox13.TabStop = false;
		this.GroupBox13.Text = "Sales View Option";
		this.rdoBoth.Checked = true;
		System.Windows.Forms.RadioButton radioButton = this.rdoBoth;
		location = new System.Drawing.Point(11, 14);
		radioButton.Location = location;
		this.rdoBoth.Name = "rdoBoth";
		System.Windows.Forms.RadioButton radioButton2 = this.rdoBoth;
		size = new System.Drawing.Size(86, 18);
		radioButton2.Size = size;
		this.rdoBoth.TabIndex = 3;
		this.rdoBoth.TabStop = true;
		this.rdoBoth.Text = "All";
		this.rdoBoth.UseVisualStyleBackColor = true;
		System.Windows.Forms.RadioButton radioButton3 = this.rdoMissing;
		location = new System.Drawing.Point(213, 11);
		radioButton3.Location = location;
		this.rdoMissing.Name = "rdoMissing";
		System.Windows.Forms.RadioButton radioButton4 = this.rdoMissing;
		size = new System.Drawing.Size(93, 21);
		radioButton4.Size = size;
		this.rdoMissing.TabIndex = 5;
		this.rdoMissing.Text = "Show Missing";
		this.rdoMissing.UseVisualStyleBackColor = true;
		System.Windows.Forms.RadioButton radioButton5 = this.rdoException;
		location = new System.Drawing.Point(103, 14);
		radioButton5.Location = location;
		this.rdoException.Name = "rdoException";
		System.Windows.Forms.RadioButton radioButton6 = this.rdoException;
		size = new System.Drawing.Size(104, 18);
		radioButton6.Size = size;
		this.rdoException.TabIndex = 4;
		this.rdoException.Text = "Show Exception";
		this.rdoException.UseVisualStyleBackColor = true;
		this.GroupBox6.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox6.Controls.Add(this.dtpToDate);
		this.GroupBox6.Controls.Add(this.Label1);
		this.GroupBox6.Controls.Add(this.dtpFromDate);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox6;
		location = new System.Drawing.Point(6, 19);
		groupBox5.Location = location;
		this.GroupBox6.Name = "GroupBox6";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox6;
		size = new System.Drawing.Size(215, 43);
		groupBox6.Size = size;
		this.GroupBox6.TabIndex = 0;
		this.GroupBox6.TabStop = false;
		this.GroupBox6.Text = "Date Range";
		this.dtpToDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpToDate;
		location = new System.Drawing.Point(116, 17);
		dateTimePicker.Location = location;
		this.dtpToDate.Name = "dtpToDate";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpToDate;
		size = new System.Drawing.Size(91, 20);
		dateTimePicker2.Size = size;
		this.dtpToDate.TabIndex = 2;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label1;
		location = new System.Drawing.Point(100, 16);
		label3.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label4 = this.Label1;
		size = new System.Drawing.Size(13, 13);
		label4.Size = size;
		this.Label1.TabIndex = 1;
		this.Label1.Text = "_";
		this.dtpFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpFromDate;
		location = new System.Drawing.Point(6, 17);
		dateTimePicker3.Location = location;
		this.dtpFromDate.Name = "dtpFromDate";
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtpFromDate;
		size = new System.Drawing.Size(91, 20);
		dateTimePicker4.Size = size;
		this.dtpFromDate.TabIndex = 1;
		System.Windows.Forms.Button button = this.btnGenerateReport;
		location = new System.Drawing.Point(770, 438);
		button.Location = location;
		this.btnGenerateReport.Name = "btnGenerateReport";
		System.Windows.Forms.Button button2 = this.btnGenerateReport;
		size = new System.Drawing.Size(233, 39);
		button2.Size = size;
		this.btnGenerateReport.TabIndex = 7;
		this.btnGenerateReport.Text = "Generate Report >>>>>>";
		this.btnGenerateReport.UseVisualStyleBackColor = true;
		this.TabPgResult.Controls.Add(this.GroupBox2);
		System.Windows.Forms.TabPage tabPgResult = this.TabPgResult;
		location = new System.Drawing.Point(4, 22);
		tabPgResult.Location = location;
		this.TabPgResult.Name = "TabPgResult";
		System.Windows.Forms.TabPage tabPgResult2 = this.TabPgResult;
		size = new System.Drawing.Size(1020, 492);
		tabPgResult2.Size = size;
		this.TabPgResult.TabIndex = 1;
		this.TabPgResult.Text = "Result";
		this.TabPgResult.UseVisualStyleBackColor = true;
		this.GroupBox2.Controls.Add(this.grdAllRecords);
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox2;
		location = new System.Drawing.Point(3, 3);
		groupBox7.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox2;
		size = new System.Drawing.Size(1011, 529);
		groupBox8.Size = size;
		this.GroupBox2.TabIndex = 0;
		this.GroupBox2.TabStop = false;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		gridEXLayout.LayoutString = "<GridEXLayoutData><RootTable><GroupCondition /></RootTable></GridEXLayoutData>";
		this.grdAllRecords.DesignTimeLayout = gridEXLayout;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.EmptyRows = true;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(6, 53);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(999, 430);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 3;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(89, 19);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(845, 28);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 1;
		this.UiCtrlGridBar1.TabStop = false;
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
		location = new System.Drawing.Point(0, 562);
		panel3.Location = location;
		System.Windows.Forms.Panel panel4 = this.Panel1;
		margin = new System.Windows.Forms.Padding(0);
		panel4.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel5 = this.Panel1;
		size = new System.Drawing.Size(1026, 50);
		panel5.Size = size;
		this.Panel1.TabIndex = 8;
		System.Windows.Forms.Button button3 = this.btnExit;
		location = new System.Drawing.Point(965, 0);
		button3.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button4 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button4.Size = size;
		this.btnExit.TabIndex = 9;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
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
		System.Windows.Forms.Button button7 = this.btnCancel;
		location = new System.Drawing.Point(565, 0);
		button7.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button8 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button8.Size = size;
		this.btnCancel.TabIndex = 8;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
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
		this.UiCtrlReportTemplate1.AdvanceComments = "";
		this.UiCtrlReportTemplate1.AdvanceQuery = "";
		this.UiCtrlReportTemplate1.CategoryIDs = "";
		this.UiCtrlReportTemplate1.Control = null;
		this.UiCtrlReportTemplate1.EndDateTimePicker = this.dtpToDate;
		this.UiCtrlReportTemplate1.Form = this;
		System.DateTime? dateTime = default(System.DateTime?);
		this.UiCtrlReportTemplate1.FromDate = dateTime;
		this.UiCtrlReportTemplate1.GroupIDs = "";
		this.UiCtrlReportTemplate1.HashTable = null;
		this.UiCtrlReportTemplate1.IsBasicReport = false;
		this.UiCtrlReportTemplate1.LineItemIDs = "";
		Candela.uiCtrlReportTemplate uiCtrlReportTemplate2 = this.UiCtrlReportTemplate1;
		location = new System.Drawing.Point(774, 38);
		uiCtrlReportTemplate2.Location = location;
		this.UiCtrlReportTemplate1.Name = "UiCtrlReportTemplate1";
		this.UiCtrlReportTemplate1.ProductBaseAttribute1 = "";
		this.UiCtrlReportTemplate1.ProductBaseAttribute2 = "";
		this.UiCtrlReportTemplate1.ReportHeader = "";
		this.UiCtrlReportTemplate1.ReportReference = "";
		this.UiCtrlReportTemplate1.SalePersonIDs = "";
		this.UiCtrlReportTemplate1.SalePersonList = null;
		this.UiCtrlReportTemplate1.ShopIDs = "";
		this.UiCtrlReportTemplate1.ShopList = this.lstShopInfo;
		Candela.uiCtrlReportTemplate uiCtrlReportTemplate3 = this.UiCtrlReportTemplate1;
		size = new System.Drawing.Size(228, 22);
		uiCtrlReportTemplate3.Size = size;
		this.UiCtrlReportTemplate1.StartDateTimePicker = this.dtpFromDate;
		this.UiCtrlReportTemplate1.TabIndex = 10;
		this.UiCtrlReportTemplate1.TemplateID = 0;
		this.UiCtrlReportTemplate1.TemplateName = "";
		this.UiCtrlReportTemplate1.ToDate = dateTime;
		this.UiCtrlReportCriteria1.BackColor = System.Drawing.Color.Transparent;
		this.UiCtrlReportCriteria1.EnableSizeAndColor = true;
		Candela.uiCtrlReportCriteria uiCtrlReportCriteria2 = this.UiCtrlReportCriteria1;
		location = new System.Drawing.Point(6, 19);
		uiCtrlReportCriteria2.Location = location;
		this.UiCtrlReportCriteria1.Name = "UiCtrlReportCriteria1";
		Candela.uiCtrlReportCriteria uiCtrlReportCriteria3 = this.UiCtrlReportCriteria1;
		size = new System.Drawing.Size(768, 404);
		uiCtrlReportCriteria3.Size = size;
		this.UiCtrlReportCriteria1.TabIndex = 0;
		this.UiCtrlReportCriteria1.WhereString = " AND tblDefProductPrice.end_date Is Null\r\n";
		this.UiListControl1.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.UiListControl1.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.UiListControl1.BackColor = System.Drawing.Color.Transparent;
		this.UiListControl1.disableWhenChecked = false;
		this.UiListControl1.HeadingLabelName = null;
		this.UiListControl1.HeadingText = "Shop Info";
		Candela.uiListControl uiListControl2 = this.UiListControl1;
		location = new System.Drawing.Point(780, 69);
		uiListControl2.Location = location;
		this.UiListControl1.Name = "UiListControl1";
		this.UiListControl1.ShopOwnerID = null;
		this.UiListControl1.ShowAddNewButton = false;
		this.UiListControl1.ShowFilterButton = true;
		this.UiListControl1.ShowInverse = true;
		this.UiListControl1.ShowMagnifierButton = false;
		this.UiListControl1.ShowNoCheck = false;
		this.UiListControl1.ShowResetAllButton = false;
		this.UiListControl1.ShowSelectall = true;
		Candela.uiListControl uiListControl3 = this.UiListControl1;
		size = new System.Drawing.Size(214, 350);
		uiListControl3.Size = size;
		this.UiListControl1.TabIndex = 1;
		this.UiListControl1.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		Candela.uiCtrlGridBar uiCtrlGridBar4 = this.UiCtrlGridBar2;
		location = new System.Drawing.Point(233, 19);
		uiCtrlGridBar4.Location = location;
		this.UiCtrlGridBar2.MyGrid = this.GridEX1;
		this.UiCtrlGridBar2.Name = "UiCtrlGridBar2";
		Candela.uiCtrlGridBar uiCtrlGridBar5 = this.UiCtrlGridBar2;
		size = new System.Drawing.Size(772, 28);
		uiCtrlGridBar5.Size = size;
		this.UiCtrlGridBar2.TabIndex = 1;
		this.UiCtrlGridBar2.TabStop = false;
		this.GridEX1.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		gridEXLayout2.LayoutString = resources.GetString("GridEX1_DesignTimeLayout.LayoutString");
		this.GridEX1.DesignTimeLayout = gridEXLayout2;
		this.GridEX1.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.GridEX1.EmptyRows = true;
		this.GridEX1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.GridEX1.GroupByBoxVisible = false;
		this.GridEX1.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX3 = this.GridEX1;
		location = new System.Drawing.Point(6, 53);
		gridEX3.Location = location;
		this.GridEX1.Name = "GridEX1";
		this.GridEX1.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX4 = this.GridEX1;
		size = new System.Drawing.Size(999, 430);
		gridEX4.Size = size;
		this.GridEX1.TabIndex = 3;
		this.GridEX1.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.GridEX1.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.CheckBox1.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.CheckBox1;
		location = new System.Drawing.Point(638, 26);
		checkBox.Location = location;
		this.CheckBox1.Name = "CheckBox1";
		System.Windows.Forms.CheckBox checkBox2 = this.CheckBox1;
		size = new System.Drawing.Size(111, 17);
		checkBox2.Size = size;
		this.CheckBox1.TabIndex = 15;
		this.CheckBox1.Text = "Attribute Grouping";
		this.CheckBox1.UseVisualStyleBackColor = true;
		this.ComboBox1.AccessibleDescription = "Text";
		this.ComboBox1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ComboBox1.FormattingEnabled = true;
		this.ComboBox1.Items.AddRange(new object[5] { "Complete Data", "Delete Empty Rows", "Show Empty Rows", "Show -ve Qty", "Show +ve Qty" });
		System.Windows.Forms.ComboBox comboBox = this.ComboBox1;
		location = new System.Drawing.Point(441, 24);
		comboBox.Location = location;
		this.ComboBox1.Name = "ComboBox1";
		System.Windows.Forms.ComboBox comboBox2 = this.ComboBox1;
		size = new System.Drawing.Size(184, 21);
		comboBox2.Size = size;
		this.ComboBox1.TabIndex = 1;
		this.TabPage1.Controls.Add(this.GroupBox3);
		System.Windows.Forms.TabPage tabPage = this.TabPage1;
		location = new System.Drawing.Point(4, 22);
		tabPage.Location = location;
		this.TabPage1.Name = "TabPage1";
		System.Windows.Forms.TabPage tabPage2 = this.TabPage1;
		size = new System.Drawing.Size(1020, 492);
		tabPage2.Size = size;
		this.TabPage1.TabIndex = 1;
		this.TabPage1.Text = "Result";
		this.TabPage1.UseVisualStyleBackColor = true;
		this.GroupBox3.Controls.Add(this.CheckBox2);
		this.GroupBox3.Controls.Add(this.GridEX1);
		this.GroupBox3.Controls.Add(this.UiCtrlGridBar2);
		this.GroupBox3.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox9 = this.GroupBox3;
		location = new System.Drawing.Point(3, 3);
		groupBox9.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox10 = this.GroupBox3;
		size = new System.Drawing.Size(1011, 529);
		groupBox10.Size = size;
		this.GroupBox3.TabIndex = 0;
		this.GroupBox3.TabStop = false;
		this.CheckBox2.Checked = true;
		this.CheckBox2.CheckState = System.Windows.Forms.CheckState.Checked;
		System.Windows.Forms.CheckBox checkBox3 = this.CheckBox2;
		location = new System.Drawing.Point(14, 19);
		checkBox3.Location = location;
		this.CheckBox2.Name = "CheckBox2";
		System.Windows.Forms.CheckBox checkBox4 = this.CheckBox2;
		size = new System.Drawing.Size(170, 17);
		checkBox4.Size = size;
		this.CheckBox2.TabIndex = 4;
		this.CheckBox2.Text = "Product Detail";
		this.CheckBox2.UseVisualStyleBackColor = true;
		this.Panel3.Controls.Add(this.Label2);
		System.Windows.Forms.Panel panel6 = this.Panel3;
		location = new System.Drawing.Point(0, 0);
		panel6.Location = location;
		this.Panel3.Name = "Panel3";
		System.Windows.Forms.Panel panel7 = this.Panel3;
		size = new System.Drawing.Size(1028, 37);
		panel7.Size = size;
		this.Panel3.TabIndex = 17;
		this.Label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label2.ForeColor = System.Drawing.SystemColors.Desktop;
		System.Windows.Forms.Label label5 = this.Label2;
		location = new System.Drawing.Point(6, 6);
		label5.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label6 = this.Label2;
		size = new System.Drawing.Size(499, 24);
		label6.Size = size;
		this.Label2.TabIndex = 16;
		this.Label2.Text = "D-07 Shop Inventory Report";
		this.Label5.AutoSize = true;
		System.Windows.Forms.Label label7 = this.Label5;
		location = new System.Drawing.Point(404, 27);
		label7.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label8 = this.Label5;
		size = new System.Drawing.Size(30, 13);
		label8.Size = size;
		this.Label5.TabIndex = 0;
		this.Label5.Text = "View";
		System.Windows.Forms.Button button23 = this.Button1;
		location = new System.Drawing.Point(965, 0);
		button23.Location = location;
		this.Button1.Name = "Button1";
		System.Windows.Forms.Button button24 = this.Button1;
		size = new System.Drawing.Size(48, 48);
		button24.Size = size;
		this.Button1.TabIndex = 9;
		this.Button1.Tag = "HideText";
		this.Button1.Text = " ";
		this.Button1.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button25 = this.Button2;
		location = new System.Drawing.Point(12, 0);
		button25.Location = location;
		this.Button2.Name = "Button2";
		System.Windows.Forms.Button button26 = this.Button2;
		size = new System.Drawing.Size(48, 48);
		button26.Size = size;
		this.Button2.TabIndex = 0;
		this.Button2.Tag = "HideText";
		this.Button2.Text = " ";
		this.Button2.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button27 = this.Button3;
		location = new System.Drawing.Point(511, 0);
		button27.Location = location;
		this.Button3.Name = "Button3";
		System.Windows.Forms.Button button28 = this.Button3;
		size = new System.Drawing.Size(48, 48);
		button28.Size = size;
		this.Button3.TabIndex = 7;
		this.Button3.Tag = "HideText";
		this.Button3.Text = " ";
		this.Button3.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button29 = this.Button4;
		location = new System.Drawing.Point(565, 0);
		button29.Location = location;
		this.Button4.Name = "Button4";
		System.Windows.Forms.Button button30 = this.Button4;
		size = new System.Drawing.Size(48, 48);
		button30.Size = size;
		this.Button4.TabIndex = 8;
		this.Button4.Tag = "HideText";
		this.Button4.Text = " ";
		this.Button4.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button31 = this.Button5;
		location = new System.Drawing.Point(120, 0);
		button31.Location = location;
		this.Button5.Name = "Button5";
		System.Windows.Forms.Button button32 = this.Button5;
		size = new System.Drawing.Size(48, 48);
		button32.Size = size;
		this.Button5.TabIndex = 2;
		this.Button5.Tag = "HideText";
		this.Button5.Text = " ";
		this.Button5.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox = this.TextBox1;
		location = new System.Drawing.Point(271, 24);
		textBox.Location = location;
		this.TextBox1.Name = "TextBox1";
		System.Windows.Forms.TextBox textBox2 = this.TextBox1;
		size = new System.Drawing.Size(100, 20);
		textBox2.Size = size;
		this.TextBox1.TabIndex = 18;
		System.Windows.Forms.Button button33 = this.Button6;
		location = new System.Drawing.Point(457, 0);
		button33.Location = location;
		this.Button6.Name = "Button6";
		System.Windows.Forms.Button button34 = this.Button6;
		size = new System.Drawing.Size(48, 48);
		button34.Size = size;
		this.Button6.TabIndex = 6;
		this.Button6.Tag = "HideText";
		this.Button6.Text = " ";
		this.Button6.UseVisualStyleBackColor = true;
		this.TabPage2.Controls.Add(this.GroupBox4);
		this.TabPage2.Controls.Add(this.GroupBox5);
		System.Windows.Forms.TabPage tabPage3 = this.TabPage2;
		location = new System.Drawing.Point(4, 22);
		tabPage3.Location = location;
		System.Windows.Forms.TabPage tabPage4 = this.TabPage2;
		margin = new System.Windows.Forms.Padding(0);
		tabPage4.Margin = margin;
		this.TabPage2.Name = "TabPage2";
		System.Windows.Forms.TabPage tabPage5 = this.TabPage2;
		size = new System.Drawing.Size(1020, 492);
		tabPage5.Size = size;
		this.TabPage2.TabIndex = 0;
		this.TabPage2.Text = "Criteria";
		this.TabPage2.UseVisualStyleBackColor = true;
		this.GroupBox4.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox4.Controls.Add(this.Label6);
		this.GroupBox4.Controls.Add(this.TextBox1);
		this.GroupBox4.Controls.Add(this.Label7);
		this.GroupBox4.Controls.Add(this.ComboBox2);
		this.GroupBox4.Controls.Add(this.CheckBox1);
		this.GroupBox4.Controls.Add(this.Button7);
		this.GroupBox4.Controls.Add(this.ComboBox1);
		this.GroupBox4.Controls.Add(this.Label5);
		System.Windows.Forms.GroupBox groupBox11 = this.GroupBox4;
		location = new System.Drawing.Point(5, 432);
		groupBox11.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox12 = this.GroupBox4;
		size = new System.Drawing.Size(1004, 57);
		groupBox12.Size = size;
		this.GroupBox4.TabIndex = 3;
		this.GroupBox4.TabStop = false;
		this.GroupBox4.Text = "Data Filtering";
		this.Label6.AutoSize = true;
		System.Windows.Forms.Label label9 = this.Label6;
		location = new System.Drawing.Point(205, 27);
		label9.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label10 = this.Label6;
		size = new System.Drawing.Size(46, 13);
		label10.Size = size;
		this.Label6.TabIndex = 19;
		this.Label6.Text = "Quantity";
		this.Label7.AutoSize = true;
		System.Windows.Forms.Label label11 = this.Label7;
		location = new System.Drawing.Point(23, 30);
		label11.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label12 = this.Label7;
		size = new System.Drawing.Size(53, 13);
		label12.Size = size;
		this.Label7.TabIndex = 17;
		this.Label7.Text = "Shop Inv.";
		this.ComboBox2.AccessibleDescription = "Text";
		this.ComboBox2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ComboBox2.FormattingEnabled = true;
		this.ComboBox2.Items.AddRange(new object[7] { "--- Select ---", "=", "<", ">", "<=", ">=", "<>" });
		System.Windows.Forms.ComboBox comboBox3 = this.ComboBox2;
		location = new System.Drawing.Point(82, 24);
		comboBox3.Location = location;
		this.ComboBox2.Name = "ComboBox2";
		System.Windows.Forms.ComboBox comboBox4 = this.ComboBox2;
		size = new System.Drawing.Size(103, 21);
		comboBox4.Size = size;
		this.ComboBox2.TabIndex = 16;
		System.Windows.Forms.Button button35 = this.Button7;
		location = new System.Drawing.Point(765, 11);
		button35.Location = location;
		this.Button7.Name = "Button7";
		System.Windows.Forms.Button button36 = this.Button7;
		size = new System.Drawing.Size(233, 39);
		button36.Size = size;
		this.Button7.TabIndex = 5;
		this.Button7.Text = "Generate Report >>>>>>";
		this.Button7.UseVisualStyleBackColor = true;
		this.GroupBox5.Controls.Add(this.UiListControl1);
		this.GroupBox5.Controls.Add(this.UiCtrlReportCriteria1);
		this.GroupBox5.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox13 = this.GroupBox5;
		location = new System.Drawing.Point(5, 3);
		groupBox13.Location = location;
		this.GroupBox5.Name = "GroupBox5";
		System.Windows.Forms.GroupBox groupBox14 = this.GroupBox5;
		size = new System.Drawing.Size(1004, 429);
		groupBox14.Size = size;
		this.GroupBox5.TabIndex = 2;
		this.GroupBox5.TabStop = false;
		System.Windows.Forms.Button button37 = this.Button8;
		location = new System.Drawing.Point(66, 0);
		button37.Location = location;
		this.Button8.Name = "Button8";
		System.Windows.Forms.Button button38 = this.Button8;
		size = new System.Drawing.Size(48, 48);
		button38.Size = size;
		this.Button8.TabIndex = 1;
		this.Button8.Tag = "HideText";
		this.Button8.Text = " ";
		this.Button8.UseVisualStyleBackColor = true;
		this.Panel4.Controls.Add(this.Button1);
		this.Panel4.Controls.Add(this.Button2);
		this.Panel4.Controls.Add(this.Button4);
		this.Panel4.Controls.Add(this.Button8);
		this.Panel4.Controls.Add(this.Button3);
		this.Panel4.Controls.Add(this.Button5);
		this.Panel4.Controls.Add(this.Button6);
		this.Panel4.Controls.Add(this.Button9);
		this.Panel4.Controls.Add(this.Button10);
		this.Panel4.Controls.Add(this.Button11);
		System.Windows.Forms.Panel panel8 = this.Panel4;
		location = new System.Drawing.Point(0, 556);
		panel8.Location = location;
		System.Windows.Forms.Panel panel9 = this.Panel4;
		margin = new System.Windows.Forms.Padding(0);
		panel9.Margin = margin;
		this.Panel4.Name = "Panel4";
		System.Windows.Forms.Panel panel10 = this.Panel4;
		size = new System.Drawing.Size(1030, 50);
		panel10.Size = size;
		this.Panel4.TabIndex = 12;
		System.Windows.Forms.Button button39 = this.Button9;
		location = new System.Drawing.Point(174, 0);
		button39.Location = location;
		this.Button9.Name = "Button9";
		System.Windows.Forms.Button button40 = this.Button9;
		size = new System.Drawing.Size(48, 48);
		button40.Size = size;
		this.Button9.TabIndex = 3;
		this.Button9.Tag = "HideText";
		this.Button9.Text = " ";
		this.Button9.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button41 = this.Button10;
		location = new System.Drawing.Point(403, 0);
		button41.Location = location;
		this.Button10.Name = "Button10";
		System.Windows.Forms.Button button42 = this.Button10;
		size = new System.Drawing.Size(48, 48);
		button42.Size = size;
		this.Button10.TabIndex = 5;
		this.Button10.Tag = "HideText";
		this.Button10.Text = " ";
		this.Button10.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button43 = this.Button11;
		location = new System.Drawing.Point(349, 0);
		button43.Location = location;
		this.Button11.Name = "Button11";
		System.Windows.Forms.Button button44 = this.Button11;
		size = new System.Drawing.Size(48, 48);
		button44.Size = size;
		this.Button11.TabIndex = 4;
		this.Button11.Tag = "HideText";
		this.Button11.Text = " ";
		this.Button11.UseVisualStyleBackColor = true;
		this.TabControl1.Controls.Add(this.TabPage2);
		this.TabControl1.Controls.Add(this.TabPage1);
		System.Windows.Forms.TabControl tabControl = this.TabControl1;
		location = new System.Drawing.Point(0, 40);
		tabControl.Location = location;
		System.Windows.Forms.TabControl tabControl2 = this.TabControl1;
		margin = new System.Windows.Forms.Padding(0);
		tabControl2.Margin = margin;
		this.TabControl1.Name = "TabControl1";
		System.Windows.Forms.TabControl tabControl3 = this.TabControl1;
		location = new System.Drawing.Point(0, 0);
		tabControl3.Padding = location;
		this.TabControl1.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabControl4 = this.TabControl1;
		size = new System.Drawing.Size(1028, 518);
		tabControl4.Size = size;
		this.TabControl1.TabIndex = 11;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1026, 615);
		this.ClientSize = size;
		this.Controls.Add(this.Panel2);
		this.Controls.Add(this.UiCtrlReportTemplate1);
		this.Controls.Add(this.TabSalesAudit);
		this.Controls.Add(this.Panel1);
		this.KeyPreview = true;
		this.Name = "frmSalesAuditReport";
		this.Text = "B-12 Sales Audit Report";
		this.Panel2.ResumeLayout(false);
		this.TabSalesAudit.ResumeLayout(false);
		this.TabPgCriteria.ResumeLayout(false);
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox13.ResumeLayout(false);
		this.GroupBox6.ResumeLayout(false);
		this.GroupBox6.PerformLayout();
		this.TabPgResult.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.Panel1.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.GridEX1).EndInit();
		this.TabPage1.ResumeLayout(false);
		this.GroupBox3.ResumeLayout(false);
		this.Panel3.ResumeLayout(false);
		this.TabPage2.ResumeLayout(false);
		this.GroupBox4.ResumeLayout(false);
		this.GroupBox4.PerformLayout();
		this.GroupBox5.ResumeLayout(false);
		this.Panel4.ResumeLayout(false);
		this.TabControl1.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	private void chkProductDetail_CheckedChanged(object sender, EventArgs e)
	{
	}

	private void btnGenerateReport_Click(object sender, EventArgs e)
	{
		try
		{
			if (DateTime.Compare(dtpFromDate.Value, dtpToDate.Value) > 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgFrmDtMustLesThnToDt"));
				dtpFromDate.Focus();
			}
			else
			{
				GetAllRecords();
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

	private void UiCtrlReportTemplate1_SelectIndexChange(DataTable tbl)
	{
	}

	private void optDetailReport_CheckedChanged(object sender, EventArgs e)
	{
	}

	private void optSummaryReport_CheckedChanged(object sender, EventArgs e)
	{
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			UiCtrlGridBar1.txtGridTitle.Text = "Sales Audit Report for Dated ( " + Strings.Format(dtpFromDate.Value.Date, Conversions.ToString(global::Utility.Utility.gstrDisplayDateFormat)) + " to " + Strings.Format(dtpToDate.Value.Date, Conversions.ToString(global::Utility.Utility.gstrDisplayDateFormat)) + " )";
			grdAllRecords.RootTable.Columns[0].Visible = false;
			grdAllRecords.RootTable.Columns[7].Visible = false;
			grdAllRecords.RootTable.Columns[8].Visible = false;
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, grdAllRecords.Name, grdAllRecords);
			grdAllRecords.RootTable.Columns[4].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[4].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[3].FormatString = "";
			grdAllRecords.RootTable.Columns[5].FormatString = "";
			grdAllRecords.RootTable.Columns[6].FormatString = "";
			grdAllRecords.RootTable.Columns[2].FormatString = "hh:mm:ss tt";
			if (rdoBoth.Checked)
			{
				GridEXFormatCondition gridEXFormatCondition = new GridEXFormatCondition(grdAllRecords.RootTable.Columns[8], ConditionOperator.NotEqual, 1);
				gridEXFormatCondition.FormatStyle.FontStrikeout = Janus.Windows.GridEX.TriState.False;
				gridEXFormatCondition.FormatStyle.ForeColor = Color.Red;
				grdAllRecords.RootTable.FormatConditions.Add(gridEXFormatCondition);
			}
			if (rdoMissing.Checked)
			{
				GridEXFormatCondition gridEXFormatCondition2 = new GridEXFormatCondition(grdAllRecords.RootTable.Columns[6], ConditionOperator.Equal, "N.A");
				gridEXFormatCondition2.FormatStyle.FontStrikeout = Janus.Windows.GridEX.TriState.False;
				gridEXFormatCondition2.FormatStyle.ForeColor = Color.Red;
				grdAllRecords.RootTable.FormatConditions.Add(gridEXFormatCondition2);
			}
			grdAllRecords.RootTable.TotalRow = InheritableBoolean.True;
			grdAllRecords.RootTable.Columns[4].AggregateFunction = AggregateFunction.Sum;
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
			btnNew.Enabled = false;
			btnSave.Enabled = false;
			btnUpdate.Enabled = false;
			btnDelete.Enabled = false;
			btnCancel.Enabled = false;
			SetNavigationButtons(global::Utility.Utility.EnumDataMode.Disabled);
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
		try
		{
			lstShopInfo.ListItem.SelectionMode = System.Windows.Forms.SelectionMode.One;
			lstShopInfo.WhichHelp = uiListControl.enumWhichHelpForm._ShopSearchHelp;
			lstShopInfo.ShowMagnifierButton = true;
			lstShopInfo.ShowResetAllButton = true;
			lstShopInfo.ConfigureControl();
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
			ModUtlGlobalFunctions.ShowProgressBar("", this);
			string text = "";
			DataTable dataTable = new DataTable();
			text = "SELECT     sale_id AS [Sale ID], CONVERT(datetime, LEFT(sale_date, 11)) AS [Date], sale_date AS [Time], sale_id AS [Invoice No], NT_amount AS Amount, MOP, [User Name],  CASE WHEN (NxtInv = 0) THEN sale_id + 1 ELSE NxtInv END AS [Next Invoice], CASE WHEN (NxtInv = 0) THEN sale_id + 1 ELSE NxtInv END - sale_id AS Difference  FROM         (SELECT     s.sale_id, s.sale_date, s.sale_id AS invoice_no, s.NT_amount, su.User_name AS [User Name],  (CASE WHEN s.isMixSale = 'True' THEN 'Cash and CC' WHEN isnull(s.credit_card_id, 0) > 0 THEN 'Credit Card' WHEN isnull(s.isCreditSale,  0) > 0 THEN 'Credit Sales' ELSE 'Cash Sales' END) AS MOP, COALESCE((SELECT     TOP (1) sale_id FROM         tblSales AS si  WHERE     (sale_date > s.sale_date) AND (shop_id=s.shop_id) ORDER BY sale_date), 0) AS NxtInv FROM          tblSales AS s INNER JOIN  TblSecurityUser AS su ON s.user_id = su.User_id  WHERE      (s.sale_date >= CONVERT(DATETIME, '" + Strings.Format(dtpFromDate.Value.Date, "yyyy-MM-dd") + " 00:00:00', 102)) AND (s.sale_date <= CONVERT(DATETIME, '" + Strings.Format(dtpToDate.Value.Date, "yyyy-MM-dd") + " 23:59:59', 102))  AND (s.shop_id = " + lstShopInfo.SelectedIDs + ")) AS RS ";
			if (rdoException.Checked)
			{
				text += " WHERE     (CASE WHEN (NxtInv = 0) THEN invoice_no + 1 ELSE NxtInv END - invoice_no <> 1) ";
			}
			text += " ORDER BY [Date], [Time]";
			dataTable = new DAL.DALReports().GetDataTable(text);
			if ((rdoMissing.Checked && dataTable.Rows.Count > 0) ? true : false)
			{
				string text2 = "";
				foreach (DataRow row in dataTable.Rows)
				{
					if (!Operators.ConditionalCompareObjectNotEqual(Operators.AddObject(row["Invoice No"], 1), row["Next invoice"], TextCompare: false))
					{
						continue;
					}
					int num = Conversions.ToInteger(Operators.SubtractObject(row["Difference"], 1));
					int num2 = 1;
					while (true)
					{
						int num3 = num2;
						int num4 = num;
						if (num3 > num4)
						{
							break;
						}
						DataRow[] array = dataTable.Select(Conversions.ToString(Operators.ConcatenateObject("[Invoice No] = ", Operators.AddObject(row["Invoice No"], num2))));
						if ((array.Length == 0) | (array == null))
						{
							text2 = ((Operators.CompareString(text2, "", TextCompare: false) != 0) ? Conversions.ToString(Operators.ConcatenateObject(text2 + ",", Operators.AddObject(row["Invoice No"], num2))) : Conversions.ToString(Operators.AddObject(row["Invoice No"], num2)));
						}
						num2 = checked(num2 + 1);
					}
				}
				text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("SELECT     m.sale_id AS [Sale ID], CONVERT(datetime, LEFT(m.sale_date, 11)) AS Date, m.sale_date AS Time, m.invoice_no AS [Invoice No], m.NT_amount AS Amount,   (CASE WHEN m.isMixSale = 'True' THEN 'Cash and CC' WHEN isnull(m.credit_card_id, 0) > 0 THEN 'Credit Card' WHEN isnull(m.isCreditSale, 0)  > 0 THEN 'Credit Sales' ELSE 'Cash Sales' END) AS MOP, su.User_name AS [User Name], '0' AS [Next Invoice], '0' AS Difference FROM         tblSales AS m INNER JOIN  TblSecurityUser AS su ON m.user_id = su.User_id WHERE     (m.invoice_no IN (", Interaction.IIf(Operators.CompareString(text2, "", TextCompare: false) == 0, 0, text2)), ")) AND (m.shop_id = "), lstShopInfo.SelectedIDs), ") "), " ORDER BY Date, Time "));
				dataTable = new DAL.DALReports().GetDataTable(text);
				if (Operators.CompareString(text2, "", TextCompare: false) != 0)
				{
					string[] array2 = text2.Split(',');
					string[] array3 = array2;
					foreach (string text3 in array3)
					{
						DataRow[] array4 = dataTable.Select("[Invoice No] = " + text3);
						if ((array4.Length == 0) | (array4 == null))
						{
							string[] values = new string[9]
							{
								Conversions.ToString(0),
								"01-01-01",
								"00:00:00",
								text3,
								Conversions.ToString(0),
								"N.A",
								"N.A",
								Conversions.ToString(0),
								Conversions.ToString(0)
							};
							dataTable.Rows.Add(values);
							dataTable.AcceptChanges();
						}
					}
				}
			}
			if (dataTable.Rows.Count != 0)
			{
				grdAllRecords.DataSource = dataTable;
				grdAllRecords.RetrieveStructure();
				ApplyGridSettings();
				TabSalesAudit.SelectedIndex = 1;
			}
			else
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecordNoFoundValidatin"));
				dtpFromDate.Focus();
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
			ModUtlGlobalFunctions.EndProgressBar(this);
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
		return result;
	}

	bool IGeneral.IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in IsValidate
		return this.IsValidate(Mode, Condition);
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
			btnFirst.Enabled = false;
			btnPrevious.Enabled = false;
			btnNext.Enabled = false;
			btnLast.Enabled = false;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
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
	}

	void IReportsInterface.FunAddReportPramaters()
	{
		//ILSpy generated this explicit interface implementation from .override directive in FunAddReportPramaters
		this.FunAddReportPramaters();
	}

	private void lstShopInfo_SelectedIndexChaned(object sender, IndexEventArgs e)
	{
	}

	private void frmSalesAuditReport_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if ((e.Control & (e.KeyCode == Keys.X)) && btnExit.Enabled)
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

	private void frmSalesAuditReport_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			FillCombos();
			SetConfigurationBaseSetting();
			ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
			SetButtonImages();
			dtpToDate.Value = CBOCollectionDAL.GetServerDateTime().Date;
			if (!ModUtlGlobalFunctions.ApplyDataViewLimitation(dtpFromDate, 30))
			{
				dtpFromDate.Value = CBOCollectionDAL.GetServerDateTime().AddMonths(-1);
			}
			UiCtrlReportTemplate1.ConfigureControl();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnExit_Click(object sender, EventArgs e)
	{
		try
		{
			Close();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void TabSalesAudit_Selecting(object sender, TabControlCancelEventArgs e)
	{
	}
}
