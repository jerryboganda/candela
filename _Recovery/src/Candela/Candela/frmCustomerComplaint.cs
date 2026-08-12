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
public class frmCustomerComplaint : Form, IGeneral
{
	private enum EnumCustomerComplaint
	{
		ComplaintID,
		ComplaintNum,
		ComplaintDate,
		ResolvedDate,
		ComplaintStatusID,
		ComplaintStatus,
		MemberName,
		shopName,
		CustomerNO,
		CardType,
		CardStatus,
		Remarks,
		CardStatusID,
		CustomerComments,
		memberID,
		shopID,
		CardNO
	}

	private enum EnumTab
	{
		TabCustomerComplaint,
		TabSearch
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("tabCustomerComplaint")]
	private TabControl _tabCustomerComplaint;

	[AccessedThroughProperty("TabPage1")]
	private TabPage _TabPage1;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("txtComplaintNo")]
	private TextBox _txtComplaintNo;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	[AccessedThroughProperty("cmbCardStatus")]
	private ComboBox _cmbCardStatus;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("txtRemarks")]
	private TextBox _txtRemarks;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("dtpResloveDate")]
	private DateTimePicker _dtpResloveDate;

	[AccessedThroughProperty("dtpComplaintDate")]
	private DateTimePicker _dtpComplaintDate;

	[AccessedThroughProperty("txtCustomerComments")]
	private TextBox _txtCustomerComments;

	[AccessedThroughProperty("Label10")]
	private Label _Label10;

	[AccessedThroughProperty("Label11")]
	private Label _Label11;

	[AccessedThroughProperty("Label12")]
	private Label _Label12;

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

	[AccessedThroughProperty("ImageList1")]
	private ImageList _ImageList1;

	[AccessedThroughProperty("txtCardType")]
	private TextBox _txtCardType;

	[AccessedThroughProperty("cmbCompalintStatus")]
	private ComboBox _cmbCompalintStatus;

	[AccessedThroughProperty("Label21")]
	private Label _Label21;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("GridEX1")]
	private GridEX _GridEX1;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("TextBox3")]
	private TextBox _TextBox3;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("TextBox9")]
	private TextBox _TextBox9;

	[AccessedThroughProperty("DateTimePicker3")]
	private DateTimePicker _DateTimePicker3;

	[AccessedThroughProperty("DateTimePicker4")]
	private DateTimePicker _DateTimePicker4;

	[AccessedThroughProperty("TextBox10")]
	private TextBox _TextBox10;

	[AccessedThroughProperty("Label8")]
	private Label _Label8;

	[AccessedThroughProperty("Label13")]
	private Label _Label13;

	[AccessedThroughProperty("Label14")]
	private Label _Label14;

	[AccessedThroughProperty("Label15")]
	private Label _Label15;

	[AccessedThroughProperty("GroupBox5")]
	private GroupBox _GroupBox5;

	[AccessedThroughProperty("Button2")]
	private Button _Button2;

	[AccessedThroughProperty("TextBox11")]
	private TextBox _TextBox11;

	[AccessedThroughProperty("Label16")]
	private Label _Label16;

	[AccessedThroughProperty("TextBox12")]
	private TextBox _TextBox12;

	[AccessedThroughProperty("Label17")]
	private Label _Label17;

	[AccessedThroughProperty("ComboBox2")]
	private ComboBox _ComboBox2;

	[AccessedThroughProperty("TextBox13")]
	private TextBox _TextBox13;

	[AccessedThroughProperty("Label18")]
	private Label _Label18;

	[AccessedThroughProperty("Label19")]
	private Label _Label19;

	[AccessedThroughProperty("TextBox14")]
	private TextBox _TextBox14;

	[AccessedThroughProperty("Label20")]
	private Label _Label20;

	[AccessedThroughProperty("TabPage2")]
	private TabPage _TabPage2;

	[AccessedThroughProperty("GroupBox6")]
	private GroupBox _GroupBox6;

	[AccessedThroughProperty("Label9")]
	private Label _Label9;

	[AccessedThroughProperty("Label22")]
	private Label _Label22;

	[AccessedThroughProperty("dtpSrchRslvdTo")]
	private DateTimePicker _dtpSrchRslvdTo;

	[AccessedThroughProperty("dtpsrchResolvFrom")]
	private DateTimePicker _dtpsrchResolvFrom;

	[AccessedThroughProperty("Label23")]
	private Label _Label23;

	[AccessedThroughProperty("Label24")]
	private Label _Label24;

	[AccessedThroughProperty("cmbSrchCardsts")]
	private ComboBox _cmbSrchCardsts;

	[AccessedThroughProperty("GroupBox7")]
	private GroupBox _GroupBox7;

	[AccessedThroughProperty("UiCtrlGridBar3")]
	private uiCtrlGridBar _UiCtrlGridBar3;

	[AccessedThroughProperty("btnSearch")]
	private Button _btnSearch;

	[AccessedThroughProperty("dtpSrchTo")]
	private DateTimePicker _dtpSrchTo;

	[AccessedThroughProperty("dtpSrchFrom")]
	private DateTimePicker _dtpSrchFrom;

	[AccessedThroughProperty("Label25")]
	private Label _Label25;

	[AccessedThroughProperty("Label26")]
	private Label _Label26;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("txtCustomerName")]
	private TextBox _txtCustomerName;

	[AccessedThroughProperty("UiCtrlCustomerCode1")]
	private uiCtrlCustomerCode _UiCtrlCustomerCode1;

	[AccessedThroughProperty("UiCtrlCustomerCode2")]
	private uiCtrlCustomerCode _UiCtrlCustomerCode2;

	[AccessedThroughProperty("Label27")]
	private Label _Label27;

	[AccessedThroughProperty("txtSearchCmplantNo")]
	private TextBox _txtSearchCmplantNo;

	[AccessedThroughProperty("grpdates")]
	private GroupBox _grpdates;

	[AccessedThroughProperty("chkDates")]
	private CheckBox _chkDates;

	[AccessedThroughProperty("GroupBox8")]
	private GroupBox _GroupBox8;

	[AccessedThroughProperty("chkResolved")]
	private CheckBox _chkResolved;

	[AccessedThroughProperty("chkViewAll")]
	private CheckBox _chkViewAll;

	[AccessedThroughProperty("txtCardNo")]
	private TextBox _txtCardNo;

	[AccessedThroughProperty("lblCardNo")]
	private Label _lblCardNo;

	[AccessedThroughProperty("txtShop")]
	private TextBox _txtShop;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("ToolStrip2")]
	private ToolStrip _ToolStrip2;

	[AccessedThroughProperty("ToolStripSplitButton1")]
	private ToolStripSplitButton _ToolStripSplitButton1;

	[AccessedThroughProperty("btnMemberConfiguration")]
	private ToolStripMenuItem _btnMemberConfiguration;

	private NameValueCollection mobjControlList;

	private CustomerComplaintModel mobjModel;

	private int intPkId;

	private int shopID;

	private int customerID;

	private bool Resolved;

	private global::Utility.Utility.EnumDataMode mode;

	internal virtual TabControl tabCustomerComplaint
	{
		[DebuggerNonUserCode]
		get
		{
			return _tabCustomerComplaint;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = tabCustomerComplaint_SelectedIndexChanged;
			if (_tabCustomerComplaint != null)
			{
				_tabCustomerComplaint.SelectedIndexChanged -= value2;
			}
			_tabCustomerComplaint = value;
			if (_tabCustomerComplaint != null)
			{
				_tabCustomerComplaint.SelectedIndexChanged += value2;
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

	internal virtual TextBox txtComplaintNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtComplaintNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtComplaintNo = value;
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

	internal virtual ComboBox cmbCardStatus
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbCardStatus;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbCardStatus = value;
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

	internal virtual DateTimePicker dtpResloveDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpResloveDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpResloveDate = value;
		}
	}

	internal virtual DateTimePicker dtpComplaintDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpComplaintDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpComplaintDate = value;
		}
	}

	internal virtual TextBox txtCustomerComments
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCustomerComments;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtCustomerComments = value;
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

	internal virtual TextBox txtCardType
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCardType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtCardType = value;
		}
	}

	internal virtual ComboBox cmbCompalintStatus
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbCompalintStatus;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cmbCompalintStatus_SelectedIndexChanged;
			if (_cmbCompalintStatus != null)
			{
				_cmbCompalintStatus.SelectedIndexChanged -= value2;
			}
			_cmbCompalintStatus = value;
			if (_cmbCompalintStatus != null)
			{
				_cmbCompalintStatus.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual Label Label21
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label21;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label21 = value;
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

	internal virtual TextBox TextBox3
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TextBox3 = value;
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

	internal virtual TextBox TextBox9
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TextBox9 = value;
		}
	}

	internal virtual DateTimePicker DateTimePicker3
	{
		[DebuggerNonUserCode]
		get
		{
			return _DateTimePicker3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DateTimePicker3 = value;
		}
	}

	internal virtual DateTimePicker DateTimePicker4
	{
		[DebuggerNonUserCode]
		get
		{
			return _DateTimePicker4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DateTimePicker4 = value;
		}
	}

	internal virtual TextBox TextBox10
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TextBox10 = value;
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

	internal virtual Label Label14
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label14;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label14 = value;
		}
	}

	internal virtual Label Label15
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label15;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label15 = value;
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

	internal virtual TextBox TextBox11
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox11;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TextBox11 = value;
		}
	}

	internal virtual Label Label16
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label16;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label16 = value;
		}
	}

	internal virtual TextBox TextBox12
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox12;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TextBox12 = value;
		}
	}

	internal virtual Label Label17
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label17;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label17 = value;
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

	internal virtual TextBox TextBox13
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox13;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TextBox13 = value;
		}
	}

	internal virtual Label Label18
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label18;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label18 = value;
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

	internal virtual TextBox TextBox14
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox14;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TextBox14 = value;
		}
	}

	internal virtual Label Label20
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label20;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label20 = value;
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

	internal virtual Label Label22
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label22;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label22 = value;
		}
	}

	internal virtual DateTimePicker dtpSrchRslvdTo
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpSrchRslvdTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpSrchRslvdTo = value;
		}
	}

	internal virtual DateTimePicker dtpsrchResolvFrom
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpsrchResolvFrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpsrchResolvFrom = value;
		}
	}

	internal virtual Label Label23
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label23;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label23 = value;
		}
	}

	internal virtual Label Label24
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label24;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label24 = value;
		}
	}

	internal virtual ComboBox cmbSrchCardsts
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbSrchCardsts;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbSrchCardsts = value;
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

	internal virtual DateTimePicker dtpSrchTo
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpSrchTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpSrchTo = value;
		}
	}

	internal virtual DateTimePicker dtpSrchFrom
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpSrchFrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpSrchFrom = value;
		}
	}

	internal virtual Label Label25
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label25;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label25 = value;
		}
	}

	internal virtual Label Label26
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label26;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label26 = value;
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

	internal virtual TextBox txtCustomerName
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCustomerName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtCustomerName = value;
		}
	}

	internal virtual uiCtrlCustomerCode UiCtrlCustomerCode1
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlCustomerCode1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiCtrlCustomerCode.Customer obj = UiCtrlCustomerCode1_GetCustomer;
			if (_UiCtrlCustomerCode1 != null)
			{
				_UiCtrlCustomerCode1.GetCustomer -= obj;
			}
			_UiCtrlCustomerCode1 = value;
			if (_UiCtrlCustomerCode1 != null)
			{
				_UiCtrlCustomerCode1.GetCustomer += obj;
			}
		}
	}

	internal virtual uiCtrlCustomerCode UiCtrlCustomerCode2
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlCustomerCode2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UiCtrlCustomerCode2 = value;
		}
	}

	internal virtual Label Label27
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label27;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label27 = value;
		}
	}

	internal virtual TextBox txtSearchCmplantNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSearchCmplantNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtSearchCmplantNo = value;
		}
	}

	internal virtual GroupBox grpdates
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpdates;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpdates = value;
		}
	}

	internal virtual CheckBox chkDates
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkDates;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkDates_CheckedChanged;
			if (_chkDates != null)
			{
				_chkDates.CheckedChanged -= value2;
			}
			_chkDates = value;
			if (_chkDates != null)
			{
				_chkDates.CheckedChanged += value2;
			}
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

	internal virtual CheckBox chkResolved
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkResolved;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkResolved_CheckedChanged;
			if (_chkResolved != null)
			{
				_chkResolved.CheckedChanged -= value2;
			}
			_chkResolved = value;
			if (_chkResolved != null)
			{
				_chkResolved.CheckedChanged += value2;
			}
		}
	}

	internal virtual CheckBox chkViewAll
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkViewAll;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkViewAll_CheckedChanged;
			if (_chkViewAll != null)
			{
				_chkViewAll.CheckedChanged -= value2;
			}
			_chkViewAll = value;
			if (_chkViewAll != null)
			{
				_chkViewAll.CheckedChanged += value2;
			}
		}
	}

	internal virtual TextBox txtCardNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCardNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtCardNo = value;
		}
	}

	internal virtual Label lblCardNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblCardNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblCardNo = value;
		}
	}

	internal virtual TextBox txtShop
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtShop;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtShop = value;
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
			EventHandler value2 = grdAllRecords_DoubleClick1;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.DoubleClick -= value2;
			}
			_grdAllRecords = value;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.DoubleClick += value2;
			}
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
	public frmCustomerComplaint()
	{
		base.Activated += frmCustomerComplaint_Activated;
		base.FormClosing += frmCustomerComplaint_FormClosing;
		base.KeyDown += frmCustomerComplaint_KeyDown;
		base.Load += frmCustomerComplaint_Load;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.frmCustomerComplaint));
		Janus.Windows.GridEX.GridEXLayout gridEXLayout = new Janus.Windows.GridEX.GridEXLayout();
		this.tabCustomerComplaint = new System.Windows.Forms.TabControl();
		this.TabPage1 = new System.Windows.Forms.TabPage();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.txtRemarks = new System.Windows.Forms.TextBox();
		this.Label5 = new System.Windows.Forms.Label();
		this.dtpResloveDate = new System.Windows.Forms.DateTimePicker();
		this.dtpComplaintDate = new System.Windows.Forms.DateTimePicker();
		this.txtCustomerComments = new System.Windows.Forms.TextBox();
		this.Label10 = new System.Windows.Forms.Label();
		this.Label11 = new System.Windows.Forms.Label();
		this.Label12 = new System.Windows.Forms.Label();
		this.cmbCardStatus = new System.Windows.Forms.ComboBox();
		this.Label4 = new System.Windows.Forms.Label();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.txtShop = new System.Windows.Forms.TextBox();
		this.txtCardNo = new System.Windows.Forms.TextBox();
		this.lblCardNo = new System.Windows.Forms.Label();
		this.cmbCompalintStatus = new System.Windows.Forms.ComboBox();
		this.Label21 = new System.Windows.Forms.Label();
		this.UiCtrlCustomerCode1 = new Candela.uiCtrlCustomerCode();
		this.txtCustomerName = new System.Windows.Forms.TextBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.txtCardType = new System.Windows.Forms.TextBox();
		this.Label7 = new System.Windows.Forms.Label();
		this.txtComplaintNo = new System.Windows.Forms.TextBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.TabPage2 = new System.Windows.Forms.TabPage();
		this.GroupBox7 = new System.Windows.Forms.GroupBox();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar3 = new Candela.uiCtrlGridBar();
		this.GroupBox6 = new System.Windows.Forms.GroupBox();
		this.chkViewAll = new System.Windows.Forms.CheckBox();
		this.GroupBox8 = new System.Windows.Forms.GroupBox();
		this.chkResolved = new System.Windows.Forms.CheckBox();
		this.dtpSrchRslvdTo = new System.Windows.Forms.DateTimePicker();
		this.Label24 = new System.Windows.Forms.Label();
		this.Label23 = new System.Windows.Forms.Label();
		this.dtpsrchResolvFrom = new System.Windows.Forms.DateTimePicker();
		this.grpdates = new System.Windows.Forms.GroupBox();
		this.chkDates = new System.Windows.Forms.CheckBox();
		this.dtpSrchTo = new System.Windows.Forms.DateTimePicker();
		this.Label26 = new System.Windows.Forms.Label();
		this.Label25 = new System.Windows.Forms.Label();
		this.dtpSrchFrom = new System.Windows.Forms.DateTimePicker();
		this.Label27 = new System.Windows.Forms.Label();
		this.txtSearchCmplantNo = new System.Windows.Forms.TextBox();
		this.UiCtrlCustomerCode2 = new Candela.uiCtrlCustomerCode();
		this.btnSearch = new System.Windows.Forms.Button();
		this.Label9 = new System.Windows.Forms.Label();
		this.Label22 = new System.Windows.Forms.Label();
		this.cmbSrchCardsts = new System.Windows.Forms.ComboBox();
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
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.GridEX1 = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.TextBox3 = new System.Windows.Forms.TextBox();
		this.Label3 = new System.Windows.Forms.Label();
		this.TextBox9 = new System.Windows.Forms.TextBox();
		this.DateTimePicker3 = new System.Windows.Forms.DateTimePicker();
		this.DateTimePicker4 = new System.Windows.Forms.DateTimePicker();
		this.TextBox10 = new System.Windows.Forms.TextBox();
		this.Label8 = new System.Windows.Forms.Label();
		this.Label13 = new System.Windows.Forms.Label();
		this.Label14 = new System.Windows.Forms.Label();
		this.Label15 = new System.Windows.Forms.Label();
		this.GroupBox5 = new System.Windows.Forms.GroupBox();
		this.Button2 = new System.Windows.Forms.Button();
		this.TextBox11 = new System.Windows.Forms.TextBox();
		this.Label16 = new System.Windows.Forms.Label();
		this.TextBox12 = new System.Windows.Forms.TextBox();
		this.Label17 = new System.Windows.Forms.Label();
		this.ComboBox2 = new System.Windows.Forms.ComboBox();
		this.TextBox13 = new System.Windows.Forms.TextBox();
		this.Label18 = new System.Windows.Forms.Label();
		this.Label19 = new System.Windows.Forms.Label();
		this.TextBox14 = new System.Windows.Forms.TextBox();
		this.Label20 = new System.Windows.Forms.Label();
		this.ToolStrip2 = new System.Windows.Forms.ToolStrip();
		this.ToolStripSplitButton1 = new System.Windows.Forms.ToolStripSplitButton();
		this.btnMemberConfiguration = new System.Windows.Forms.ToolStripMenuItem();
		this.tabCustomerComplaint.SuspendLayout();
		this.TabPage1.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.TabPage2.SuspendLayout();
		this.GroupBox7.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.GroupBox6.SuspendLayout();
		this.GroupBox8.SuspendLayout();
		this.grpdates.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.GridEX1).BeginInit();
		this.GroupBox4.SuspendLayout();
		this.GroupBox5.SuspendLayout();
		this.ToolStrip2.SuspendLayout();
		this.SuspendLayout();
		this.tabCustomerComplaint.Controls.Add(this.TabPage1);
		this.tabCustomerComplaint.Controls.Add(this.TabPage2);
		System.Windows.Forms.TabControl tabControl = this.tabCustomerComplaint;
		System.Drawing.Point location = new System.Drawing.Point(0, 0);
		tabControl.Location = location;
		System.Windows.Forms.TabControl tabControl2 = this.tabCustomerComplaint;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		tabControl2.Margin = margin;
		this.tabCustomerComplaint.Name = "tabCustomerComplaint";
		System.Windows.Forms.TabControl tabControl3 = this.tabCustomerComplaint;
		location = new System.Drawing.Point(0, 0);
		tabControl3.Padding = location;
		this.tabCustomerComplaint.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabControl4 = this.tabCustomerComplaint;
		System.Drawing.Size size = new System.Drawing.Size(1028, 545);
		tabControl4.Size = size;
		this.tabCustomerComplaint.TabIndex = 0;
		this.TabPage1.BackColor = System.Drawing.Color.Transparent;
		this.TabPage1.Controls.Add(this.GroupBox2);
		this.TabPage1.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPage = this.TabPage1;
		location = new System.Drawing.Point(4, 22);
		tabPage.Location = location;
		this.TabPage1.Name = "TabPage1";
		System.Windows.Forms.TabPage tabPage2 = this.TabPage1;
		margin = new System.Windows.Forms.Padding(3);
		tabPage2.Padding = margin;
		System.Windows.Forms.TabPage tabPage3 = this.TabPage1;
		size = new System.Drawing.Size(1020, 519);
		tabPage3.Size = size;
		this.TabPage1.TabIndex = 0;
		this.TabPage1.Text = "Customer Complaint";
		this.TabPage1.UseVisualStyleBackColor = true;
		this.GroupBox2.Controls.Add(this.txtRemarks);
		this.GroupBox2.Controls.Add(this.Label5);
		this.GroupBox2.Controls.Add(this.dtpResloveDate);
		this.GroupBox2.Controls.Add(this.dtpComplaintDate);
		this.GroupBox2.Controls.Add(this.txtCustomerComments);
		this.GroupBox2.Controls.Add(this.Label10);
		this.GroupBox2.Controls.Add(this.Label11);
		this.GroupBox2.Controls.Add(this.Label12);
		this.GroupBox2.Controls.Add(this.cmbCardStatus);
		this.GroupBox2.Controls.Add(this.Label4);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox2;
		location = new System.Drawing.Point(3, 172);
		groupBox.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox2;
		size = new System.Drawing.Size(1009, 204);
		groupBox2.Size = size;
		this.GroupBox2.TabIndex = 0;
		this.GroupBox2.TabStop = false;
		System.Windows.Forms.TextBox textBox = this.txtRemarks;
		location = new System.Drawing.Point(120, 149);
		textBox.Location = location;
		this.txtRemarks.MaxLength = 1500;
		this.txtRemarks.Multiline = true;
		this.txtRemarks.Name = "txtRemarks";
		System.Windows.Forms.TextBox textBox2 = this.txtRemarks;
		size = new System.Drawing.Size(402, 47);
		textBox2.Size = size;
		this.txtRemarks.TabIndex = 7;
		this.Label5.AutoSize = true;
		System.Windows.Forms.Label label = this.Label5;
		location = new System.Drawing.Point(18, 151);
		label.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label2 = this.Label5;
		size = new System.Drawing.Size(49, 13);
		label2.Size = size;
		this.Label5.TabIndex = 16;
		this.Label5.Text = "Remarks";
		this.dtpResloveDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpResloveDate;
		location = new System.Drawing.Point(120, 70);
		dateTimePicker.Location = location;
		this.dtpResloveDate.Name = "dtpResloveDate";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpResloveDate;
		size = new System.Drawing.Size(120, 20);
		dateTimePicker2.Size = size;
		this.dtpResloveDate.TabIndex = 5;
		this.dtpComplaintDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpComplaintDate;
		location = new System.Drawing.Point(120, 43);
		dateTimePicker3.Location = location;
		this.dtpComplaintDate.Name = "dtpComplaintDate";
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtpComplaintDate;
		size = new System.Drawing.Size(120, 20);
		dateTimePicker4.Size = size;
		this.dtpComplaintDate.TabIndex = 4;
		System.Windows.Forms.TextBox textBox3 = this.txtCustomerComments;
		location = new System.Drawing.Point(120, 96);
		textBox3.Location = location;
		this.txtCustomerComments.MaxLength = 1500;
		this.txtCustomerComments.Multiline = true;
		this.txtCustomerComments.Name = "txtCustomerComments";
		System.Windows.Forms.TextBox textBox4 = this.txtCustomerComments;
		size = new System.Drawing.Size(402, 47);
		textBox4.Size = size;
		this.txtCustomerComments.TabIndex = 6;
		this.Label10.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label10;
		location = new System.Drawing.Point(18, 103);
		label3.Location = location;
		this.Label10.Name = "Label10";
		System.Windows.Forms.Label label4 = this.Label10;
		size = new System.Drawing.Size(103, 13);
		label4.Size = size;
		this.Label10.TabIndex = 3;
		this.Label10.Text = "Customer Comments";
		this.Label11.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label11;
		location = new System.Drawing.Point(18, 77);
		label5.Location = location;
		this.Label11.Name = "Label11";
		System.Windows.Forms.Label label6 = this.Label11;
		size = new System.Drawing.Size(78, 13);
		label6.Size = size;
		this.Label11.TabIndex = 2;
		this.Label11.Text = "Resolved Date";
		this.Label12.AutoSize = true;
		System.Windows.Forms.Label label7 = this.Label12;
		location = new System.Drawing.Point(18, 50);
		label7.Location = location;
		this.Label12.Name = "Label12";
		System.Windows.Forms.Label label8 = this.Label12;
		size = new System.Drawing.Size(79, 13);
		label8.Size = size;
		this.Label12.TabIndex = 0;
		this.Label12.Text = "Complaint Date";
		this.cmbCardStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbCardStatus.FormattingEnabled = true;
		this.cmbCardStatus.Items.AddRange(new object[2] { "Active", "InActive" });
		System.Windows.Forms.ComboBox comboBox = this.cmbCardStatus;
		location = new System.Drawing.Point(120, 15);
		comboBox.Location = location;
		this.cmbCardStatus.Name = "cmbCardStatus";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbCardStatus;
		size = new System.Drawing.Size(120, 21);
		comboBox2.Size = size;
		this.cmbCardStatus.TabIndex = 3;
		this.Label4.AutoSize = true;
		System.Windows.Forms.Label label9 = this.Label4;
		location = new System.Drawing.Point(16, 23);
		label9.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label10 = this.Label4;
		size = new System.Drawing.Size(62, 13);
		label10.Size = size;
		this.Label4.TabIndex = 4;
		this.Label4.Text = "Card Status";
		this.GroupBox1.Controls.Add(this.txtShop);
		this.GroupBox1.Controls.Add(this.txtCardNo);
		this.GroupBox1.Controls.Add(this.lblCardNo);
		this.GroupBox1.Controls.Add(this.cmbCompalintStatus);
		this.GroupBox1.Controls.Add(this.Label21);
		this.GroupBox1.Controls.Add(this.UiCtrlCustomerCode1);
		this.GroupBox1.Controls.Add(this.txtCustomerName);
		this.GroupBox1.Controls.Add(this.Label2);
		this.GroupBox1.Controls.Add(this.txtCardType);
		this.GroupBox1.Controls.Add(this.Label7);
		this.GroupBox1.Controls.Add(this.txtComplaintNo);
		this.GroupBox1.Controls.Add(this.Label1);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox1;
		location = new System.Drawing.Point(5, 2);
		groupBox3.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox1;
		size = new System.Drawing.Size(1009, 163);
		groupBox4.Size = size;
		this.GroupBox1.TabIndex = 0;
		this.GroupBox1.TabStop = false;
		this.txtShop.BackColor = System.Drawing.SystemColors.InactiveBorder;
		this.txtShop.Enabled = false;
		System.Windows.Forms.TextBox textBox5 = this.txtShop;
		location = new System.Drawing.Point(518, 16);
		textBox5.Location = location;
		this.txtShop.Name = "txtShop";
		this.txtShop.ReadOnly = true;
		System.Windows.Forms.TextBox textBox6 = this.txtShop;
		size = new System.Drawing.Size(120, 20);
		textBox6.Size = size;
		this.txtShop.TabIndex = 0;
		this.txtCardNo.BackColor = System.Drawing.SystemColors.InactiveBorder;
		this.txtCardNo.Enabled = false;
		System.Windows.Forms.TextBox textBox7 = this.txtCardNo;
		location = new System.Drawing.Point(118, 42);
		textBox7.Location = location;
		this.txtCardNo.Name = "txtCardNo";
		this.txtCardNo.ReadOnly = true;
		System.Windows.Forms.TextBox textBox8 = this.txtCardNo;
		size = new System.Drawing.Size(120, 20);
		textBox8.Size = size;
		this.txtCardNo.TabIndex = 0;
		this.lblCardNo.AutoSize = true;
		System.Windows.Forms.Label label11 = this.lblCardNo;
		location = new System.Drawing.Point(14, 49);
		label11.Location = location;
		this.lblCardNo.Name = "lblCardNo";
		System.Windows.Forms.Label label12 = this.lblCardNo;
		size = new System.Drawing.Size(46, 13);
		label12.Size = size;
		this.lblCardNo.TabIndex = 54;
		this.lblCardNo.Text = "Card No";
		this.cmbCompalintStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbCompalintStatus.FormattingEnabled = true;
		this.cmbCompalintStatus.Items.AddRange(new object[2] { "Pending", "Resolved" });
		System.Windows.Forms.ComboBox comboBox3 = this.cmbCompalintStatus;
		location = new System.Drawing.Point(120, 125);
		comboBox3.Location = location;
		this.cmbCompalintStatus.Name = "cmbCompalintStatus";
		System.Windows.Forms.ComboBox comboBox4 = this.cmbCompalintStatus;
		size = new System.Drawing.Size(120, 21);
		comboBox4.Size = size;
		this.cmbCompalintStatus.TabIndex = 2;
		this.Label21.AutoSize = true;
		System.Windows.Forms.Label label13 = this.Label21;
		location = new System.Drawing.Point(14, 133);
		label13.Location = location;
		this.Label21.Name = "Label21";
		System.Windows.Forms.Label label14 = this.Label21;
		size = new System.Drawing.Size(86, 13);
		label14.Size = size;
		this.Label21.TabIndex = 18;
		this.Label21.Text = "Complaint Status";
		this.UiCtrlCustomerCode1.Allow_CreditSale_On_AllShops = "False";
		this.UiCtrlCustomerCode1.Alternate_Card_No = null;
		this.UiCtrlCustomerCode1.ApplyCustomerTypeSecurity = false;
		Candela.uiCtrlCustomerCode uiCtrlCustomerCode2 = this.UiCtrlCustomerCode1;
		decimal card_Cash_Discount = new decimal(new int[4] { 0, 0, 0, 0 });
		uiCtrlCustomerCode2.Card_Cash_Discount = card_Cash_Discount;
		card_Cash_Discount = (this.UiCtrlCustomerCode1.Card_Points = new decimal(new int[4] { 0, 0, 0, 0 }));
		this.UiCtrlCustomerCode1.Card_Status = false;
		this.UiCtrlCustomerCode1.CustomerAddress = null;
		this.UiCtrlCustomerCode1.CustomerCreditLimit = 0L;
		this.UiCtrlCustomerCode1.CustomerID = 0;
		this.UiCtrlCustomerCode1.CustomerName = null;
		this.UiCtrlCustomerCode1.CustomerTypeID = 0;
		this.UiCtrlCustomerCode1.DiscountPercentage = 0.0;
		this.UiCtrlCustomerCode1.EnableCustomerCardSecurity = false;
		this.UiCtrlCustomerCode1.EnableSecurity = false;
		Candela.uiCtrlCustomerCode uiCtrlCustomerCode3 = this.UiCtrlCustomerCode1;
		System.DateTime expiryDate = new System.DateTime(0L);
		uiCtrlCustomerCode3.ExpiryDate = expiryDate;
		this.UiCtrlCustomerCode1.FilterByShopID = 0;
		this.UiCtrlCustomerCode1.HaveEndDate = false;
		this.UiCtrlCustomerCode1.HelpKeyPressed = false;
		this.UiCtrlCustomerCode1.isCreditAllow = false;
		this.UiCtrlCustomerCode1.IsHomeDelivery = false;
		this.UiCtrlCustomerCode1.IsShopUser = false;
		Candela.uiCtrlCustomerCode uiCtrlCustomerCode4 = this.UiCtrlCustomerCode1;
		location = new System.Drawing.Point(120, 16);
		uiCtrlCustomerCode4.Location = location;
		this.UiCtrlCustomerCode1.MAKCustomer_discount = 0.0;
		this.UiCtrlCustomerCode1.Min_PointFor_Redemption = 0;
		this.UiCtrlCustomerCode1.Mobile_Network = 0;
		this.UiCtrlCustomerCode1.MobilePhone = null;
		this.UiCtrlCustomerCode1.Name = "UiCtrlCustomerCode1";
		this.UiCtrlCustomerCode1.NTNNO = null;
		card_Cash_Discount = (this.UiCtrlCustomerCode1.One_Point_Value = new decimal(new int[4] { 0, 0, 0, 0 }));
		this.UiCtrlCustomerCode1.Pin_Code = null;
		this.UiCtrlCustomerCode1.ScanningMode = Candela.uiCtrlCustomerCode.CardsFromat.OldCards;
		this.UiCtrlCustomerCode1.SelectedCustomerShopID = 0;
		this.UiCtrlCustomerCode1.ShowAddCustomer = false;
		this.UiCtrlCustomerCode1.ShowOnlyCreditCustomers = false;
		this.UiCtrlCustomerCode1.ShowTerminatedCustomers = true;
		Candela.uiCtrlCustomerCode uiCtrlCustomerCode5 = this.UiCtrlCustomerCode1;
		size = new System.Drawing.Size(120, 20);
		uiCtrlCustomerCode5.Size = size;
		this.UiCtrlCustomerCode1.TabIndex = 1;
		this.UiCtrlCustomerCode1.Tag = null;
		this.UiCtrlCustomerCode1.ValidateByIds = false;
		this.txtCustomerName.BackColor = System.Drawing.SystemColors.InactiveBorder;
		this.txtCustomerName.Enabled = false;
		System.Windows.Forms.TextBox textBox9 = this.txtCustomerName;
		location = new System.Drawing.Point(243, 16);
		textBox9.Location = location;
		this.txtCustomerName.Name = "txtCustomerName";
		this.txtCustomerName.ReadOnly = true;
		System.Windows.Forms.TextBox textBox10 = this.txtCustomerName;
		size = new System.Drawing.Size(269, 20);
		textBox10.Size = size;
		this.txtCustomerName.TabIndex = 0;
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label15 = this.Label2;
		location = new System.Drawing.Point(16, 22);
		label15.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label16 = this.Label2;
		size = new System.Drawing.Size(68, 13);
		label16.Size = size;
		this.Label2.TabIndex = 14;
		this.Label2.Text = "Customer No";
		this.txtCardType.BackColor = System.Drawing.SystemColors.InactiveBorder;
		this.txtCardType.Enabled = false;
		System.Windows.Forms.TextBox textBox11 = this.txtCardType;
		location = new System.Drawing.Point(120, 101);
		textBox11.Location = location;
		this.txtCardType.Name = "txtCardType";
		System.Windows.Forms.TextBox textBox12 = this.txtCardType;
		size = new System.Drawing.Size(120, 20);
		textBox12.Size = size;
		this.txtCardType.TabIndex = 0;
		this.Label7.AutoSize = true;
		System.Windows.Forms.Label label17 = this.Label7;
		location = new System.Drawing.Point(15, 100);
		label17.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label18 = this.Label7;
		size = new System.Drawing.Size(56, 13);
		label18.Size = size;
		this.Label7.TabIndex = 11;
		this.Label7.Text = "Card Type";
		this.txtComplaintNo.BackColor = System.Drawing.SystemColors.InactiveBorder;
		this.txtComplaintNo.Enabled = false;
		System.Windows.Forms.TextBox textBox13 = this.txtComplaintNo;
		location = new System.Drawing.Point(119, 69);
		textBox13.Location = location;
		this.txtComplaintNo.Name = "txtComplaintNo";
		this.txtComplaintNo.ReadOnly = true;
		System.Windows.Forms.TextBox textBox14 = this.txtComplaintNo;
		size = new System.Drawing.Size(120, 20);
		textBox14.Size = size;
		this.txtComplaintNo.TabIndex = 0;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label19 = this.Label1;
		location = new System.Drawing.Point(15, 76);
		label19.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label20 = this.Label1;
		size = new System.Drawing.Size(70, 13);
		label20.Size = size;
		this.Label1.TabIndex = 0;
		this.Label1.Text = "Complaint No";
		this.TabPage2.BackColor = System.Drawing.Color.Transparent;
		this.TabPage2.Controls.Add(this.GroupBox7);
		this.TabPage2.Controls.Add(this.GroupBox6);
		System.Windows.Forms.TabPage tabPage4 = this.TabPage2;
		location = new System.Drawing.Point(4, 22);
		tabPage4.Location = location;
		this.TabPage2.Name = "TabPage2";
		System.Windows.Forms.TabPage tabPage5 = this.TabPage2;
		size = new System.Drawing.Size(1020, 519);
		tabPage5.Size = size;
		this.TabPage2.TabIndex = 1;
		this.TabPage2.Text = "Search";
		this.TabPage2.UseVisualStyleBackColor = true;
		this.GroupBox7.Controls.Add(this.grdAllRecords);
		this.GroupBox7.Controls.Add(this.UiCtrlGridBar3);
		this.GroupBox7.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox7;
		location = new System.Drawing.Point(3, 166);
		groupBox5.Location = location;
		this.GroupBox7.Name = "GroupBox7";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox7;
		size = new System.Drawing.Size(1016, 366);
		groupBox6.Size = size;
		this.GroupBox7.TabIndex = 15;
		this.GroupBox7.TabStop = false;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.EmptyRows = true;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(0, 54);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(1008, 296);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 7;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar3;
		location = new System.Drawing.Point(6, 14);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar3.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar3.Name = "UiCtrlGridBar3";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar3;
		size = new System.Drawing.Size(996, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar3.TabIndex = 6;
		this.UiCtrlGridBar3.TabStop = false;
		this.GroupBox6.Controls.Add(this.chkViewAll);
		this.GroupBox6.Controls.Add(this.GroupBox8);
		this.GroupBox6.Controls.Add(this.grpdates);
		this.GroupBox6.Controls.Add(this.Label27);
		this.GroupBox6.Controls.Add(this.txtSearchCmplantNo);
		this.GroupBox6.Controls.Add(this.UiCtrlCustomerCode2);
		this.GroupBox6.Controls.Add(this.btnSearch);
		this.GroupBox6.Controls.Add(this.Label9);
		this.GroupBox6.Controls.Add(this.Label22);
		this.GroupBox6.Controls.Add(this.cmbSrchCardsts);
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox6;
		location = new System.Drawing.Point(3, 3);
		groupBox7.Location = location;
		this.GroupBox6.Name = "GroupBox6";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox6;
		size = new System.Drawing.Size(1011, 161);
		groupBox8.Size = size;
		this.GroupBox6.TabIndex = 0;
		this.GroupBox6.TabStop = false;
		this.GroupBox6.Text = "Search Critaria";
		this.chkViewAll.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkViewAll;
		location = new System.Drawing.Point(531, 137);
		checkBox.Location = location;
		this.chkViewAll.Name = "chkViewAll";
		System.Windows.Forms.CheckBox checkBox2 = this.chkViewAll;
		size = new System.Drawing.Size(63, 17);
		checkBox2.Size = size;
		this.chkViewAll.TabIndex = 33;
		this.chkViewAll.Text = "View All";
		this.chkViewAll.UseVisualStyleBackColor = true;
		this.GroupBox8.Controls.Add(this.chkResolved);
		this.GroupBox8.Controls.Add(this.dtpSrchRslvdTo);
		this.GroupBox8.Controls.Add(this.Label24);
		this.GroupBox8.Controls.Add(this.Label23);
		this.GroupBox8.Controls.Add(this.dtpsrchResolvFrom);
		System.Windows.Forms.GroupBox groupBox9 = this.GroupBox8;
		location = new System.Drawing.Point(5, 71);
		groupBox9.Location = location;
		this.GroupBox8.Name = "GroupBox8";
		System.Windows.Forms.GroupBox groupBox10 = this.GroupBox8;
		size = new System.Drawing.Size(250, 83);
		groupBox10.Size = size;
		this.GroupBox8.TabIndex = 32;
		this.GroupBox8.TabStop = false;
		this.chkResolved.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox checkBox3 = this.chkResolved;
		location = new System.Drawing.Point(6, -1);
		checkBox3.Location = location;
		this.chkResolved.Name = "chkResolved";
		System.Windows.Forms.CheckBox checkBox4 = this.chkResolved;
		size = new System.Drawing.Size(140, 23);
		checkBox4.Size = size;
		this.chkResolved.TabIndex = 3;
		this.chkResolved.Text = "Include Resolved Date";
		this.chkResolved.UseVisualStyleBackColor = true;
		this.dtpSrchRslvdTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker5 = this.dtpSrchRslvdTo;
		location = new System.Drawing.Point(133, 50);
		dateTimePicker5.Location = location;
		this.dtpSrchRslvdTo.Name = "dtpSrchRslvdTo";
		System.Windows.Forms.DateTimePicker dateTimePicker6 = this.dtpSrchRslvdTo;
		size = new System.Drawing.Size(104, 20);
		dateTimePicker6.Size = size;
		this.dtpSrchRslvdTo.TabIndex = 22;
		this.Label24.AutoSize = true;
		System.Windows.Forms.Label label21 = this.Label24;
		location = new System.Drawing.Point(6, 28);
		label21.Location = location;
		this.Label24.Name = "Label24";
		System.Windows.Forms.Label label22 = this.Label24;
		size = new System.Drawing.Size(104, 13);
		label22.Size = size;
		this.Label24.TabIndex = 16;
		this.Label24.Text = "Resolved Date From";
		this.Label23.AutoSize = true;
		System.Windows.Forms.Label label23 = this.Label23;
		location = new System.Drawing.Point(6, 54);
		label23.Location = location;
		this.Label23.Name = "Label23";
		System.Windows.Forms.Label label24 = this.Label23;
		size = new System.Drawing.Size(94, 13);
		label24.Size = size;
		this.Label23.TabIndex = 18;
		this.Label23.Text = "Resolved Date To";
		this.dtpsrchResolvFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker7 = this.dtpsrchResolvFrom;
		location = new System.Drawing.Point(133, 24);
		dateTimePicker7.Location = location;
		this.dtpsrchResolvFrom.Name = "dtpsrchResolvFrom";
		System.Windows.Forms.DateTimePicker dateTimePicker8 = this.dtpsrchResolvFrom;
		size = new System.Drawing.Size(104, 20);
		dateTimePicker8.Size = size;
		this.dtpsrchResolvFrom.TabIndex = 21;
		this.grpdates.Controls.Add(this.chkDates);
		this.grpdates.Controls.Add(this.dtpSrchTo);
		this.grpdates.Controls.Add(this.Label26);
		this.grpdates.Controls.Add(this.Label25);
		this.grpdates.Controls.Add(this.dtpSrchFrom);
		System.Windows.Forms.GroupBox groupBox11 = this.grpdates;
		location = new System.Drawing.Point(337, 12);
		groupBox11.Location = location;
		this.grpdates.Name = "grpdates";
		System.Windows.Forms.GroupBox groupBox12 = this.grpdates;
		size = new System.Drawing.Size(250, 83);
		groupBox12.Size = size;
		this.grpdates.TabIndex = 31;
		this.grpdates.TabStop = false;
		this.chkDates.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox checkBox5 = this.chkDates;
		location = new System.Drawing.Point(4, -1);
		checkBox5.Location = location;
		this.chkDates.Name = "chkDates";
		System.Windows.Forms.CheckBox checkBox6 = this.chkDates;
		size = new System.Drawing.Size(122, 17);
		checkBox6.Size = size;
		this.chkDates.TabIndex = 4;
		this.chkDates.Text = "Include Date Range";
		this.chkDates.UseVisualStyleBackColor = true;
		this.dtpSrchTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker9 = this.dtpSrchTo;
		location = new System.Drawing.Point(112, 47);
		dateTimePicker9.Location = location;
		this.dtpSrchTo.Name = "dtpSrchTo";
		System.Windows.Forms.DateTimePicker dateTimePicker10 = this.dtpSrchTo;
		size = new System.Drawing.Size(125, 20);
		dateTimePicker10.Size = size;
		this.dtpSrchTo.TabIndex = 26;
		this.Label26.AutoSize = true;
		System.Windows.Forms.Label label25 = this.Label26;
		location = new System.Drawing.Point(5, 25);
		label25.Location = location;
		this.Label26.Name = "Label26";
		System.Windows.Forms.Label label26 = this.Label26;
		size = new System.Drawing.Size(79, 13);
		label26.Size = size;
		this.Label26.TabIndex = 23;
		this.Label26.Text = "Complaint From";
		this.Label25.AutoSize = true;
		System.Windows.Forms.Label label27 = this.Label25;
		location = new System.Drawing.Point(5, 51);
		label27.Location = location;
		this.Label25.Name = "Label25";
		System.Windows.Forms.Label label28 = this.Label25;
		size = new System.Drawing.Size(69, 13);
		label28.Size = size;
		this.Label25.TabIndex = 24;
		this.Label25.Text = "Complaint To";
		this.dtpSrchFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker11 = this.dtpSrchFrom;
		location = new System.Drawing.Point(112, 21);
		dateTimePicker11.Location = location;
		this.dtpSrchFrom.Name = "dtpSrchFrom";
		System.Windows.Forms.DateTimePicker dateTimePicker12 = this.dtpSrchFrom;
		size = new System.Drawing.Size(125, 20);
		dateTimePicker12.Size = size;
		this.dtpSrchFrom.TabIndex = 25;
		this.Label27.AutoSize = true;
		System.Windows.Forms.Label label29 = this.Label27;
		location = new System.Drawing.Point(11, 20);
		label29.Location = location;
		this.Label27.Name = "Label27";
		System.Windows.Forms.Label label30 = this.Label27;
		size = new System.Drawing.Size(68, 13);
		label30.Size = size;
		this.Label27.TabIndex = 30;
		this.Label27.Text = "Customer No";
		System.Windows.Forms.TextBox textBox15 = this.txtSearchCmplantNo;
		location = new System.Drawing.Point(135, 41);
		textBox15.Location = location;
		this.txtSearchCmplantNo.Name = "txtSearchCmplantNo";
		System.Windows.Forms.TextBox textBox16 = this.txtSearchCmplantNo;
		size = new System.Drawing.Size(120, 20);
		textBox16.Size = size;
		this.txtSearchCmplantNo.TabIndex = 2;
		this.UiCtrlCustomerCode2.Allow_CreditSale_On_AllShops = "False";
		this.UiCtrlCustomerCode2.Alternate_Card_No = null;
		this.UiCtrlCustomerCode2.ApplyCustomerTypeSecurity = false;
		card_Cash_Discount = (this.UiCtrlCustomerCode2.Card_Cash_Discount = new decimal(new int[4] { 0, 0, 0, 0 }));
		card_Cash_Discount = (this.UiCtrlCustomerCode2.Card_Points = new decimal(new int[4] { 0, 0, 0, 0 }));
		this.UiCtrlCustomerCode2.Card_Status = false;
		this.UiCtrlCustomerCode2.CustomerAddress = null;
		this.UiCtrlCustomerCode2.CustomerCreditLimit = 0L;
		this.UiCtrlCustomerCode2.CustomerID = 0;
		this.UiCtrlCustomerCode2.CustomerName = null;
		this.UiCtrlCustomerCode2.CustomerTypeID = 0;
		this.UiCtrlCustomerCode2.DiscountPercentage = 0.0;
		this.UiCtrlCustomerCode2.EnableCustomerCardSecurity = false;
		this.UiCtrlCustomerCode2.EnableSecurity = false;
		Candela.uiCtrlCustomerCode uiCtrlCustomerCode6 = this.UiCtrlCustomerCode2;
		expiryDate = new System.DateTime(0L);
		uiCtrlCustomerCode6.ExpiryDate = expiryDate;
		this.UiCtrlCustomerCode2.FilterByShopID = 0;
		this.UiCtrlCustomerCode2.HaveEndDate = false;
		this.UiCtrlCustomerCode2.HelpKeyPressed = false;
		this.UiCtrlCustomerCode2.isCreditAllow = false;
		this.UiCtrlCustomerCode2.IsHomeDelivery = false;
		this.UiCtrlCustomerCode2.IsShopUser = false;
		Candela.uiCtrlCustomerCode uiCtrlCustomerCode7 = this.UiCtrlCustomerCode2;
		location = new System.Drawing.Point(135, 14);
		uiCtrlCustomerCode7.Location = location;
		this.UiCtrlCustomerCode2.MAKCustomer_discount = 0.0;
		this.UiCtrlCustomerCode2.Min_PointFor_Redemption = 0;
		this.UiCtrlCustomerCode2.Mobile_Network = 0;
		this.UiCtrlCustomerCode2.MobilePhone = null;
		this.UiCtrlCustomerCode2.Name = "UiCtrlCustomerCode2";
		this.UiCtrlCustomerCode2.NTNNO = null;
		card_Cash_Discount = (this.UiCtrlCustomerCode2.One_Point_Value = new decimal(new int[4] { 0, 0, 0, 0 }));
		this.UiCtrlCustomerCode2.Pin_Code = null;
		this.UiCtrlCustomerCode2.ScanningMode = Candela.uiCtrlCustomerCode.CardsFromat.OldCards;
		this.UiCtrlCustomerCode2.SelectedCustomerShopID = 0;
		this.UiCtrlCustomerCode2.ShowAddCustomer = false;
		this.UiCtrlCustomerCode2.ShowOnlyCreditCustomers = false;
		this.UiCtrlCustomerCode2.ShowTerminatedCustomers = true;
		Candela.uiCtrlCustomerCode uiCtrlCustomerCode8 = this.UiCtrlCustomerCode2;
		size = new System.Drawing.Size(120, 20);
		uiCtrlCustomerCode8.Size = size;
		this.UiCtrlCustomerCode2.TabIndex = 1;
		this.UiCtrlCustomerCode2.Tag = null;
		this.UiCtrlCustomerCode2.ValidateByIds = false;
		System.Windows.Forms.Button button = this.btnSearch;
		location = new System.Drawing.Point(450, 134);
		button.Location = location;
		this.btnSearch.Name = "btnSearch";
		System.Windows.Forms.Button button2 = this.btnSearch;
		size = new System.Drawing.Size(75, 23);
		button2.Size = size;
		this.btnSearch.TabIndex = 6;
		this.btnSearch.Text = "Search";
		this.btnSearch.UseVisualStyleBackColor = true;
		this.Label9.AutoSize = true;
		System.Windows.Forms.Label label31 = this.Label9;
		location = new System.Drawing.Point(344, 113);
		label31.Location = location;
		this.Label9.Name = "Label9";
		System.Windows.Forms.Label label32 = this.Label9;
		size = new System.Drawing.Size(62, 13);
		label32.Size = size;
		this.Label9.TabIndex = 19;
		this.Label9.Text = "Card Status";
		this.Label22.AutoSize = true;
		System.Windows.Forms.Label label33 = this.Label22;
		location = new System.Drawing.Point(11, 49);
		label33.Location = location;
		this.Label22.Name = "Label22";
		System.Windows.Forms.Label label34 = this.Label22;
		size = new System.Drawing.Size(70, 13);
		label34.Size = size;
		this.Label22.TabIndex = 15;
		this.Label22.Text = "Complaint No";
		this.cmbSrchCardsts.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbSrchCardsts.FormattingEnabled = true;
		this.cmbSrchCardsts.Items.AddRange(new object[2] { "Active", "InActive" });
		System.Windows.Forms.ComboBox comboBox5 = this.cmbSrchCardsts;
		location = new System.Drawing.Point(451, 105);
		comboBox5.Location = location;
		this.cmbSrchCardsts.Name = "cmbSrchCardsts";
		System.Windows.Forms.ComboBox comboBox6 = this.cmbSrchCardsts;
		size = new System.Drawing.Size(120, 21);
		comboBox6.Size = size;
		this.cmbSrchCardsts.TabIndex = 5;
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
		location = new System.Drawing.Point(0, 545);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		size = new System.Drawing.Size(1030, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 7;
		this.btnExit.ImageIndex = 4;
		this.btnExit.ImageList = this.ImageList1;
		System.Windows.Forms.Button button3 = this.btnExit;
		location = new System.Drawing.Point(965, 0);
		button3.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button4 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button4.Size = size;
		this.btnExit.TabIndex = 5;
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
		this.btnFirst.TabIndex = 9;
		this.btnFirst.TabStop = false;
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
		this.btnCancel.TabIndex = 3;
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
		this.btnPrevious.TabIndex = 8;
		this.btnPrevious.TabStop = false;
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
		this.btnDelete.TabIndex = 2;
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
		this.btnNext.TabIndex = 7;
		this.btnNext.TabStop = false;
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
		this.btnUpdate.TabIndex = 1;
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
		this.btnLast.TabIndex = 6;
		this.btnLast.TabStop = false;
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
		this.btnSave.TabIndex = 0;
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
		this.GroupBox3.Controls.Add(this.GridEX1);
		this.GroupBox3.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox3.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox13 = this.GroupBox3;
		location = new System.Drawing.Point(6, 336);
		groupBox13.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox14 = this.GroupBox3;
		size = new System.Drawing.Size(1016, 193);
		groupBox14.Size = size;
		this.GroupBox3.TabIndex = 14;
		this.GroupBox3.TabStop = false;
		this.GridEX1.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		gridEXLayout.LayoutString = resources.GetString("GridEX1_DesignTimeLayout.LayoutString");
		this.GridEX1.DesignTimeLayout = gridEXLayout;
		this.GridEX1.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.GridEX1.EmptyRows = true;
		this.GridEX1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.GridEX1.GroupByBoxVisible = false;
		this.GridEX1.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX3 = this.GridEX1;
		location = new System.Drawing.Point(7, 41);
		gridEX3.Location = location;
		this.GridEX1.Name = "GridEX1";
		this.GridEX1.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX4 = this.GridEX1;
		size = new System.Drawing.Size(1007, 223);
		gridEX4.Size = size;
		this.GridEX1.TabIndex = 0;
		this.GridEX1.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		Candela.uiCtrlGridBar uiCtrlGridBar4 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(4, 10);
		uiCtrlGridBar4.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.GridEX1;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar5 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(987, 25);
		uiCtrlGridBar5.Size = size;
		this.UiCtrlGridBar1.TabIndex = 6;
		this.UiCtrlGridBar1.TabStop = false;
		this.GroupBox4.Controls.Add(this.TextBox3);
		this.GroupBox4.Controls.Add(this.Label3);
		this.GroupBox4.Controls.Add(this.TextBox9);
		this.GroupBox4.Controls.Add(this.DateTimePicker3);
		this.GroupBox4.Controls.Add(this.DateTimePicker4);
		this.GroupBox4.Controls.Add(this.TextBox10);
		this.GroupBox4.Controls.Add(this.Label8);
		this.GroupBox4.Controls.Add(this.Label13);
		this.GroupBox4.Controls.Add(this.Label14);
		this.GroupBox4.Controls.Add(this.Label15);
		System.Windows.Forms.GroupBox groupBox15 = this.GroupBox4;
		location = new System.Drawing.Point(3, 155);
		groupBox15.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox16 = this.GroupBox4;
		size = new System.Drawing.Size(1009, 125);
		groupBox16.Size = size;
		this.GroupBox4.TabIndex = 13;
		this.GroupBox4.TabStop = false;
		System.Windows.Forms.TextBox textBox17 = this.TextBox3;
		location = new System.Drawing.Point(603, 69);
		textBox17.Location = location;
		this.TextBox3.Multiline = true;
		this.TextBox3.Name = "TextBox3";
		System.Windows.Forms.TextBox textBox18 = this.TextBox3;
		size = new System.Drawing.Size(400, 47);
		textBox18.Size = size;
		this.TextBox3.TabIndex = 17;
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label35 = this.Label3;
		location = new System.Drawing.Point(471, 76);
		label35.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label36 = this.Label3;
		size = new System.Drawing.Size(49, 13);
		label36.Size = size;
		this.Label3.TabIndex = 16;
		this.Label3.Text = "Remarks";
		System.Windows.Forms.TextBox textBox19 = this.TextBox9;
		location = new System.Drawing.Point(603, 16);
		textBox19.Location = location;
		this.TextBox9.Multiline = true;
		this.TextBox9.Name = "TextBox9";
		System.Windows.Forms.TextBox textBox20 = this.TextBox9;
		size = new System.Drawing.Size(400, 47);
		textBox20.Size = size;
		this.TextBox9.TabIndex = 15;
		this.DateTimePicker3.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker13 = this.DateTimePicker3;
		location = new System.Drawing.Point(120, 43);
		dateTimePicker13.Location = location;
		this.DateTimePicker3.Name = "DateTimePicker3";
		System.Windows.Forms.DateTimePicker dateTimePicker14 = this.DateTimePicker3;
		size = new System.Drawing.Size(104, 20);
		dateTimePicker14.Size = size;
		this.DateTimePicker3.TabIndex = 14;
		this.DateTimePicker4.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker15 = this.DateTimePicker4;
		location = new System.Drawing.Point(120, 16);
		dateTimePicker15.Location = location;
		this.DateTimePicker4.Name = "DateTimePicker4";
		System.Windows.Forms.DateTimePicker dateTimePicker16 = this.DateTimePicker4;
		size = new System.Drawing.Size(104, 20);
		dateTimePicker16.Size = size;
		this.DateTimePicker4.TabIndex = 13;
		System.Windows.Forms.TextBox textBox21 = this.TextBox10;
		location = new System.Drawing.Point(120, 69);
		textBox21.Location = location;
		this.TextBox10.Multiline = true;
		this.TextBox10.Name = "TextBox10";
		System.Windows.Forms.TextBox textBox22 = this.TextBox10;
		size = new System.Drawing.Size(308, 47);
		textBox22.Size = size;
		this.TextBox10.TabIndex = 6;
		this.Label8.AutoSize = true;
		System.Windows.Forms.Label label37 = this.Label8;
		location = new System.Drawing.Point(471, 23);
		label37.Location = location;
		this.Label8.Name = "Label8";
		System.Windows.Forms.Label label38 = this.Label8;
		size = new System.Drawing.Size(93, 13);
		label38.Size = size;
		this.Label8.TabIndex = 4;
		this.Label8.Text = "Complaint Reason";
		this.Label13.AutoSize = true;
		System.Windows.Forms.Label label39 = this.Label13;
		location = new System.Drawing.Point(3, 76);
		label39.Location = location;
		this.Label13.Name = "Label13";
		System.Windows.Forms.Label label40 = this.Label13;
		size = new System.Drawing.Size(103, 13);
		label40.Size = size;
		this.Label13.TabIndex = 3;
		this.Label13.Text = "Customer Comments";
		this.Label14.AutoSize = true;
		System.Windows.Forms.Label label41 = this.Label14;
		location = new System.Drawing.Point(3, 50);
		label41.Location = location;
		this.Label14.Name = "Label14";
		System.Windows.Forms.Label label42 = this.Label14;
		size = new System.Drawing.Size(78, 13);
		label42.Size = size;
		this.Label14.TabIndex = 2;
		this.Label14.Text = "Resolved Date";
		this.Label15.AutoSize = true;
		System.Windows.Forms.Label label43 = this.Label15;
		location = new System.Drawing.Point(3, 23);
		label43.Location = location;
		this.Label15.Name = "Label15";
		System.Windows.Forms.Label label44 = this.Label15;
		size = new System.Drawing.Size(79, 13);
		label44.Size = size;
		this.Label15.TabIndex = 0;
		this.Label15.Text = "Complaint Date";
		this.GroupBox5.Controls.Add(this.Button2);
		this.GroupBox5.Controls.Add(this.TextBox11);
		this.GroupBox5.Controls.Add(this.Label16);
		this.GroupBox5.Controls.Add(this.TextBox12);
		this.GroupBox5.Controls.Add(this.Label17);
		this.GroupBox5.Controls.Add(this.ComboBox2);
		this.GroupBox5.Controls.Add(this.TextBox13);
		this.GroupBox5.Controls.Add(this.Label18);
		this.GroupBox5.Controls.Add(this.Label19);
		this.GroupBox5.Controls.Add(this.TextBox14);
		this.GroupBox5.Controls.Add(this.Label20);
		System.Windows.Forms.GroupBox groupBox17 = this.GroupBox5;
		location = new System.Drawing.Point(5, 2);
		groupBox17.Location = location;
		this.GroupBox5.Name = "GroupBox5";
		System.Windows.Forms.GroupBox groupBox18 = this.GroupBox5;
		size = new System.Drawing.Size(1009, 151);
		groupBox18.Size = size;
		this.GroupBox5.TabIndex = 0;
		this.GroupBox5.TabStop = false;
		System.Windows.Forms.Button button23 = this.Button2;
		location = new System.Drawing.Point(245, 42);
		button23.Location = location;
		this.Button2.Name = "Button2";
		System.Windows.Forms.Button button24 = this.Button2;
		size = new System.Drawing.Size(75, 23);
		button24.Size = size;
		this.Button2.TabIndex = 13;
		this.Button2.Text = "Search";
		this.Button2.UseVisualStyleBackColor = true;
		this.TextBox11.BackColor = System.Drawing.SystemColors.InactiveBorder;
		this.TextBox11.Enabled = false;
		System.Windows.Forms.TextBox textBox23 = this.TextBox11;
		location = new System.Drawing.Point(120, 93);
		textBox23.Location = location;
		this.TextBox11.Name = "TextBox11";
		System.Windows.Forms.TextBox textBox24 = this.TextBox11;
		size = new System.Drawing.Size(120, 20);
		textBox24.Size = size;
		this.TextBox11.TabIndex = 12;
		this.Label16.AutoSize = true;
		System.Windows.Forms.Label label45 = this.Label16;
		location = new System.Drawing.Point(16, 100);
		label45.Location = location;
		this.Label16.Name = "Label16";
		System.Windows.Forms.Label label46 = this.Label16;
		size = new System.Drawing.Size(56, 13);
		label46.Size = size;
		this.Label16.TabIndex = 11;
		this.Label16.Text = "Card Type";
		this.TextBox12.BackColor = System.Drawing.SystemColors.InactiveBorder;
		this.TextBox12.Enabled = false;
		System.Windows.Forms.TextBox textBox25 = this.TextBox12;
		location = new System.Drawing.Point(120, 67);
		textBox25.Location = location;
		this.TextBox12.Name = "TextBox12";
		System.Windows.Forms.TextBox textBox26 = this.TextBox12;
		size = new System.Drawing.Size(120, 20);
		textBox26.Size = size;
		this.TextBox12.TabIndex = 10;
		this.Label17.AutoSize = true;
		System.Windows.Forms.Label label47 = this.Label17;
		location = new System.Drawing.Point(16, 74);
		label47.Location = location;
		this.Label17.Name = "Label17";
		System.Windows.Forms.Label label48 = this.Label17;
		size = new System.Drawing.Size(46, 13);
		label48.Size = size;
		this.Label17.TabIndex = 9;
		this.Label17.Text = "Card No";
		this.ComboBox2.FormattingEnabled = true;
		this.ComboBox2.Items.AddRange(new object[2] { "Active", "InActive" });
		System.Windows.Forms.ComboBox comboBox7 = this.ComboBox2;
		location = new System.Drawing.Point(120, 119);
		comboBox7.Location = location;
		this.ComboBox2.Name = "ComboBox2";
		System.Windows.Forms.ComboBox comboBox8 = this.ComboBox2;
		size = new System.Drawing.Size(120, 21);
		comboBox8.Size = size;
		this.ComboBox2.TabIndex = 7;
		this.TextBox13.BackColor = System.Drawing.SystemColors.InactiveBorder;
		System.Windows.Forms.TextBox textBox27 = this.TextBox13;
		location = new System.Drawing.Point(120, 42);
		textBox27.Location = location;
		this.TextBox13.Name = "TextBox13";
		System.Windows.Forms.TextBox textBox28 = this.TextBox13;
		size = new System.Drawing.Size(120, 20);
		textBox28.Size = size;
		this.TextBox13.TabIndex = 5;
		this.Label18.AutoSize = true;
		System.Windows.Forms.Label label49 = this.Label18;
		location = new System.Drawing.Point(16, 127);
		label49.Location = location;
		this.Label18.Name = "Label18";
		System.Windows.Forms.Label label50 = this.Label18;
		size = new System.Drawing.Size(62, 13);
		label50.Size = size;
		this.Label18.TabIndex = 4;
		this.Label18.Text = "Card Status";
		this.Label19.AutoSize = true;
		System.Windows.Forms.Label label51 = this.Label19;
		location = new System.Drawing.Point(16, 49);
		label51.Location = location;
		this.Label19.Name = "Label19";
		System.Windows.Forms.Label label52 = this.Label19;
		size = new System.Drawing.Size(68, 13);
		label52.Size = size;
		this.Label19.TabIndex = 2;
		this.Label19.Text = "Customer No";
		this.TextBox14.BackColor = System.Drawing.SystemColors.InactiveBorder;
		System.Windows.Forms.TextBox textBox29 = this.TextBox14;
		location = new System.Drawing.Point(120, 16);
		textBox29.Location = location;
		this.TextBox14.Name = "TextBox14";
		System.Windows.Forms.TextBox textBox30 = this.TextBox14;
		size = new System.Drawing.Size(120, 20);
		textBox30.Size = size;
		this.TextBox14.TabIndex = 1;
		this.Label20.AutoSize = true;
		System.Windows.Forms.Label label53 = this.Label20;
		location = new System.Drawing.Point(16, 23);
		label53.Location = location;
		this.Label20.Name = "Label20";
		System.Windows.Forms.Label label54 = this.Label20;
		size = new System.Drawing.Size(70, 13);
		label54.Size = size;
		this.Label20.TabIndex = 0;
		this.Label20.Text = "Complaint No";
		this.ToolStrip2.BackColor = System.Drawing.Color.FromArgb(201, 222, 250);
		this.ToolStrip2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
		this.ToolStrip2.Dock = System.Windows.Forms.DockStyle.None;
		this.ToolStrip2.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
		this.ToolStrip2.Items.AddRange(new System.Windows.Forms.ToolStripItem[1] { this.ToolStripSplitButton1 });
		System.Windows.Forms.ToolStrip toolStrip = this.ToolStrip2;
		location = new System.Drawing.Point(687, 5);
		toolStrip.Location = location;
		this.ToolStrip2.Name = "ToolStrip2";
		System.Windows.Forms.ToolStrip toolStrip2 = this.ToolStrip2;
		size = new System.Drawing.Size(92, 39);
		toolStrip2.Size = size;
		this.ToolStrip2.TabIndex = 57;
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
		this.Controls.Add(this.tabCustomerComplaint);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.Name = "frmCustomerComplaint";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.tabCustomerComplaint.ResumeLayout(false);
		this.TabPage1.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox2.PerformLayout();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.TabPage2.ResumeLayout(false);
		this.GroupBox7.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.GroupBox6.ResumeLayout(false);
		this.GroupBox6.PerformLayout();
		this.GroupBox8.ResumeLayout(false);
		this.GroupBox8.PerformLayout();
		this.grpdates.ResumeLayout(false);
		this.grpdates.PerformLayout();
		this.Panel1.ResumeLayout(false);
		this.Panel1.PerformLayout();
		this.GroupBox3.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.GridEX1).EndInit();
		this.GroupBox4.ResumeLayout(false);
		this.GroupBox4.PerformLayout();
		this.GroupBox5.ResumeLayout(false);
		this.GroupBox5.PerformLayout();
		this.ToolStrip2.ResumeLayout(false);
		this.ToolStrip2.PerformLayout();
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			if (grdAllRecords.RowCount > 0)
			{
				grdAllRecords.RootTable.Columns[0].FormatString = "";
				grdAllRecords.RootTable.Columns[0].Visible = false;
				grdAllRecords.RootTable.Columns[1].FormatString = "";
				grdAllRecords.RootTable.Columns[1].Width = 110;
				grdAllRecords.RootTable.Columns[2].Width = 90;
				grdAllRecords.RootTable.Columns[5].FormatString = "";
				grdAllRecords.RootTable.Columns[5].Visible = true;
				grdAllRecords.RootTable.Columns[6].Width = 120;
				grdAllRecords.RootTable.Columns[6].Caption = "Customer Name";
				grdAllRecords.RootTable.Columns[11].Width = 120;
				grdAllRecords.RootTable.Columns[11].Caption = "Remarks";
				grdAllRecords.RootTable.Columns[9].Width = 70;
				grdAllRecords.RootTable.Columns[9].Caption = "Card Type";
				grdAllRecords.RootTable.Columns[10].FormatString = "";
				grdAllRecords.RootTable.Columns[10].Visible = true;
				grdAllRecords.RootTable.Columns[13].Width = 120;
				grdAllRecords.RootTable.Columns[3].Width = 90;
				grdAllRecords.RootTable.Columns[14].FormatString = "";
				grdAllRecords.RootTable.Columns[14].Visible = false;
				grdAllRecords.RootTable.Columns[4].FormatString = "";
				grdAllRecords.RootTable.Columns[4].Visible = false;
				grdAllRecords.RootTable.Columns[12].FormatString = "";
				grdAllRecords.RootTable.Columns[12].Visible = false;
				grdAllRecords.RootTable.Columns[8].Visible = true;
				grdAllRecords.RootTable.Columns[15].FormatString = "";
				grdAllRecords.RootTable.Columns[15].Visible = false;
				grdAllRecords.RootTable.Columns[16].FormatString = "";
				grdAllRecords.RootTable.Columns[16].Visible = false;
				grdAllRecords.RootTable.Columns[7].Width = 70;
				grdAllRecords.RootTable.Columns[7].Caption = "Shop Name";
				ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdAllRecords", grdAllRecords);
				grdAllRecords.TotalRowFormatStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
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
				Mode = global::Utility.Utility.EnumDataMode.Disabled;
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
				Mode = global::Utility.Utility.EnumDataMode.New;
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
				Mode = global::Utility.Utility.EnumDataMode.Edit;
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
				Mode = global::Utility.Utility.EnumDataMode.ReadOnly;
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
		checked
		{
			try
			{
				if (IsValidate(global::Utility.Utility.EnumDataMode.Edit, "BackEndDeleteValidation"))
				{
					DialogResult dialogResult = DialogResult.Yes;
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgDelete"), MessageBoxDefaultButton.Button2);
					if (dialogResult == DialogResult.Yes)
					{
						Cursor = Cursors.WaitCursor;
						if (new CustomerComplaintDAL().Deleted(mobjModel))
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
				}
				if (grdAllRecords.RowCount == 0)
				{
					ReSetControls();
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
				Cursor = Cursors.Arrow;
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
			DataTable dataTable = new CustomerComplaintDAL().FillcardStatus();
			DataRow dataRow = dataTable.NewRow();
			dataRow["ID"] = 0;
			dataRow["Description"] = ModUtlVariables.gstrComboZeroIndexString;
			dataTable.Rows.InsertAt(dataRow, 0);
			cmbCardStatus.DisplayMember = "Description";
			cmbCardStatus.ValueMember = "ID";
			cmbCardStatus.DataSource = dataTable;
			DataTable dataTable2 = new DataTable();
			dataTable2 = new CustomerComplaintDAL().FillcardStatus();
			DataRow dataRow2 = dataTable2.NewRow();
			dataRow2["ID"] = 0;
			dataRow2["Description"] = ModUtlVariables.gstrComboZeroIndexString;
			dataTable2.Rows.InsertAt(dataRow2, 0);
			cmbSrchCardsts.DisplayMember = "Description";
			cmbSrchCardsts.ValueMember = "ID";
			cmbSrchCardsts.DataSource = dataTable2;
			DataTable dataTable3 = new CustomerComplaintDAL().FillcmbCustomerComplaint();
			DataRow dataRow3 = dataTable3.NewRow();
			dataRow3["ID"] = 0;
			dataRow3["Description"] = ModUtlVariables.gstrComboZeroIndexString;
			dataTable3.Rows.InsertAt(dataRow3, 0);
			cmbCompalintStatus.DisplayMember = "Description";
			cmbCompalintStatus.ValueMember = "ID";
			cmbCompalintStatus.DataSource = dataTable3;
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
		try
		{
			mobjModel = new CustomerComplaintModel();
			CustomerComplaintModel customerComplaintModel = mobjModel;
			customerComplaintModel.complaintID = intPkId;
			customerComplaintModel.complaintNO = Conversions.ToInteger(txtComplaintNo.Text);
			customerComplaintModel.cardStatus = Conversions.ToInteger(cmbCardStatus.SelectedValue);
			customerComplaintModel.complaintStatus = Conversions.ToInteger(cmbCompalintStatus.SelectedValue);
			customerComplaintModel.memberCardNo = txtCardNo.Text;
			customerComplaintModel.complaintDate = Conversions.ToDate(dtpComplaintDate.Value.ToString("yyyy/MM/dd"));
			customerComplaintModel.resolvedDate = Conversions.ToDate(dtpResloveDate.Value.ToString("yyyy/MM/dd"));
			customerComplaintModel.comments = funFilterReserveText(txtCustomerComments.Text);
			customerComplaintModel.remarks = funFilterReserveText(txtRemarks.Text);
			customerComplaintModel.cardStatus = Conversions.ToInteger(cmbCardStatus.SelectedValue);
			customerComplaintModel.customerID = UiCtrlCustomerCode1.CustomerID;
			customerComplaintModel.ActivityLog.ShopID = -1;
			customerComplaintModel.ActivityLog.ScreenTitle = tabCustomerComplaint.Text;
			customerComplaintModel.ActivityLog.LogGroup = "Configuration";
			customerComplaintModel.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
			customerComplaintModel = null;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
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
			DataTable recordCardstats = new CustomerComplaintDAL().GetRecordCardstats(Condition);
			grdAllRecords.DataSource = recordCardstats;
			grdAllRecords.RetrieveStructure();
			ApplyGridSettings();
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
			if (UiCtrlCustomerCode1.txtCustomerCode.Text.Length == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgCustomerNum"));
				UiCtrlCustomerCode1.Focus();
				txtCustomerName.Text = string.Empty;
				txtShop.Text = string.Empty;
				txtCardNo.Text = string.Empty;
				txtCardType.Text = string.Empty;
				result = false;
				return result;
			}
			btnSave.Focus();
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtCustomerName.Text, "", TextCompare: false) == 0)
			{
				UiCtrlCustomerCode1.Focus();
				result = false;
				return result;
			}
			btnSave.Focus();
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(cmbCompalintStatus.SelectedValue, 0, TextCompare: false))
			{
				btnSave.Focus();
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgCustomerComplaint"));
				cmbCompalintStatus.Enabled = true;
				cmbCardStatus.Enabled = true;
				cmbCompalintStatus.Focus();
				result = false;
				return result;
			}
			btnSave.Focus();
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(cmbCardStatus.SelectedValue, 0, TextCompare: false))
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgCardStatus"));
				cmbCompalintStatus.Enabled = true;
				cmbCardStatus.Enabled = true;
				cmbCardStatus.Focus();
				result = false;
				return result;
			}
			if (Mode == global::Utility.Utility.EnumDataMode.New)
			{
				DataTable isResolved = new CustomerComplaintDAL().GetIsResolved(Conversions.ToInteger(cmbCompalintStatus.SelectedValue));
				if (Conversions.ToBoolean(isResolved.Rows[0]["Is_Resolved"]))
				{
					ModUtlGlobalFunctions.ShowValidationMessage("Please select a valid complaint status.");
					result = false;
					return result;
				}
			}
			FillModel();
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

	bool IGeneral.IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in IsValidate
		return this.IsValidate(Mode, Condition);
	}

	public void ReSetControls(string Condition = "")
	{
		try
		{
			ActiveControl = UiCtrlCustomerCode1.txtCustomerCode;
			intPkId = 0;
			txtCustomerName.Text = "";
			txtCardType.Text = "";
			cmbCompalintStatus.SelectedValue = 0;
			cmbCardStatus.SelectedValue = 0;
			txtCustomerComments.Text = "";
			txtRemarks.Text = "";
			UiCtrlCustomerCode1.Text = string.Empty;
			chkDates.Checked = false;
			chkResolved.Checked = false;
			dtpSrchTo.Enabled = false;
			dtpSrchFrom.Enabled = false;
			dtpsrchResolvFrom.Enabled = false;
			dtpSrchRslvdTo.Enabled = false;
			txtCardNo.Text = string.Empty;
			txtShop.Text = string.Empty;
			dtpComplaintDate.Value = DateTime.Now;
			dtpResloveDate.Value = DateTime.Now;
			dtpSrchFrom.Value = DateTime.Now;
			dtpsrchResolvFrom.Value = DateTime.Now;
			dtpSrchRslvdTo.Value = DateTime.Now;
			dtpSrchTo.Value = DateTime.Now;
			txtSearchCmplantNo.Text = "";
			UiCtrlCustomerCode2.Text = string.Empty;
			cmbSrchCardsts.SelectedValue = 0;
			FillTxtBox();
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
					Cursor = Cursors.WaitCursor;
					if (new CustomerComplaintDAL().Add(mobjModel, shopID))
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
		finally
		{
			Cursor = Cursors.Arrow;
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
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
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
						Cursor = Cursors.WaitCursor;
						shopID = UiCtrlCustomerCode1.SelectedCustomerShopID;
						DataTable isResolved = new CustomerComplaintDAL().GetIsResolved(Conversions.ToInteger(cmbCompalintStatus.SelectedValue));
						Resolved = Conversions.ToBoolean(isResolved.Rows[0]["Is_Resolved"]);
						if (new CustomerComplaintDAL().Update(mobjModel, shopID, Resolved))
						{
							GetAllRecords();
							short num = (short)(grdAllRecords.RowCount - 1);
							short num2 = 0;
							while (true)
							{
								short num3 = num2;
								short num4 = num;
								if (num3 > num4)
								{
									break;
								}
								if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecords.GetRow(num2).Cells[0].Value, mobjModel.complaintID, TextCompare: false))
								{
									grdAllRecords.Row = num2;
									break;
								}
								num2 = (short)unchecked(num2 + 1);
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
			finally
			{
				Cursor = Cursors.Arrow;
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

	private void frmCustomerComplaint_Activated(object sender, EventArgs e)
	{
		grdAllRecords.SelectionChanged += grdAllRecords_SelectionChanged;
	}

	private void frmCustomerComplaint_FormClosing(object sender, FormClosingEventArgs e)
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

	private void frmCustomerComplaint_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.Control)
			{
				cmbCompalintStatus.Enabled = false;
				cmbCardStatus.Enabled = false;
			}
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
						Help.ShowHelp(this, Application.StartupPath + "\\Help\\CandelaHelp.chm", HelpNavigator.KeywordIndex, "Customer Complaints");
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
		finally
		{
			if (e.Control)
			{
				cmbCompalintStatus.Enabled = true;
				cmbCardStatus.Enabled = true;
			}
		}
	}

	private void frmCustomerComplaint_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			FillCombos();
			GetAllRecords();
			ReSetControls();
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
				if (tabCustomerComplaint.SelectedIndex == 1)
				{
					tabCustomerComplaint.SelectedIndex = 0;
				}
				ReSetControls();
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnExit.Name, TextCompare: false) == 0)
			{
				Close();
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnCancel.Name, TextCompare: false) == 0)
			{
				if (tabCustomerComplaint.SelectedIndex == 0)
				{
					grdAllRecords_SelectionChanged(null, null);
				}
				if (tabCustomerComplaint.SelectedIndex == 1)
				{
					grdAllRecords_SelectionChanged(null, null);
				}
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

	private void UiCtrlCustomerCode1_GetCustomer(uiCtrlCustomerCode sender)
	{
		try
		{
			txtCustomerName.Text = string.Empty;
			txtShop.Text = string.Empty;
			txtCardNo.Text = string.Empty;
			if (UiCtrlCustomerCode1.txtCustomerCode.Text.Length > 0)
			{
				txtCustomerName.Text = UiCtrlCustomerCode1.CustomerName.ToString();
				shopID = UiCtrlCustomerCode1.SelectedCustomerShopID;
				customerID = UiCtrlCustomerCode1.CustomerID;
				DataTable dataTable = new CustomerComplaintDAL().SelectCardType(shopID, customerID);
				if (dataTable.Rows.Count > 0)
				{
					txtCardType.Text = dataTable.Rows[0]["card_type"].ToString();
					txtShop.Text = dataTable.Rows[0]["shop_name"].ToString();
					txtCardNo.Text = dataTable.Rows[0]["Card No"].ToString();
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
		try
		{
			showRecord();
			tabCustomerComplaint.SelectedIndex = 0;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void grdAllRecords_SelectionChanged(object sender, EventArgs e)
	{
		try
		{
			if (grdAllRecords.RootTable.Columns.Count == 0 || grdAllRecords.RowCount <= 0)
			{
				return;
			}
			if (((DataTable)grdAllRecords.DataSource).Rows.Count == 0)
			{
				ReSetControls();
				return;
			}
			if (grdAllRecords.GetRow() != null && grdAllRecords.GetRow().RowType != RowType.FilterRow)
			{
				if (grdAllRecords.GetRow().RowType == RowType.TotalRow)
				{
					grdAllRecords.Row = checked(grdAllRecords.Row - 1);
					return;
				}
				intPkId = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(0).ToString()), 0, Convert.ToInt32(grdAllRecords.GetValue(0).ToString())));
				txtComplaintNo.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(1).ToString()), 0, Convert.ToInt32(grdAllRecords.GetValue(1).ToString())));
				txtCardType.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(9).ToString()), " ", grdAllRecords.GetValue(9).ToString()));
				cmbCardStatus.SelectedValue = RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(12).ToString()), " ", grdAllRecords.GetValue(12).ToString()));
				cmbCompalintStatus.SelectedValue = RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(4).ToString()), " ", grdAllRecords.GetValue(4).ToString()));
				dtpComplaintDate.Value = Conversions.ToDate(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(2).ToString()), DateTime.Now, grdAllRecords.GetValue(2).ToString()));
				dtpResloveDate.Value = Conversions.ToDate(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetValue(3).ToString(), string.Empty, TextCompare: false) == 0, DateTime.Now, grdAllRecords.GetValue(3).ToString()));
				txtCardNo.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(16).ToString()), " ", grdAllRecords.GetValue(16).ToString()));
				txtCustomerComments.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(13).ToString()), " ", grdAllRecords.GetValue(13).ToString()));
				txtRemarks.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(11).ToString()), " ", grdAllRecords.GetValue(11).ToString()));
				txtCustomerName.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(6).ToString()), " ", grdAllRecords.GetValue(6).ToString()));
				UiCtrlCustomerCode1.CustomerID = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(14).ToString()), " ", grdAllRecords.GetValue(14).ToString()));
				UiCtrlCustomerCode1.txtCustomerCode.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(8).ToString()), " ", grdAllRecords.GetValue(8).ToString()));
				UiCtrlCustomerCode1.SelectedCustomerShopID = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(15).ToString()), " ", grdAllRecords.GetValue(15).ToString()));
				txtShop.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(7).ToString()), " ", grdAllRecords.GetValue(7).ToString()));
			}
			ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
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

	private void btnSearch_Click(object sender, EventArgs e)
	{
		try
		{
			string text = string.Empty;
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(cmbSrchCardsts.SelectedValue, 0, TextCompare: false))
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(text), "", TextCompare: false) == 0)
				{
					text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text + "dbo.tblMemberComplaintDtl.Card_Status_Id='", cmbSrchCardsts.SelectedValue), "'"));
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(text), "", TextCompare: false) != 0)
				{
					text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text + "AND dbo.tblMemberComplaintDtl.Card_Status_Id='", cmbSrchCardsts.SelectedValue), "'"));
				}
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtSearchCmplantNo.Text, "", TextCompare: false) != 0)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(text), "", TextCompare: false) == 0)
				{
					text = text + "dbo.tblMemberComplaint.Complaint_Number='" + txtSearchCmplantNo.Text + "'";
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(text), "", TextCompare: false) != 0)
				{
					text = text + "AND dbo.tblMemberComplaint.Complaint_Number='" + txtSearchCmplantNo.Text + "'";
				}
			}
			if (UiCtrlCustomerCode2.txtCustomerCode.Text.Length > 0)
			{
				customerID = UiCtrlCustomerCode2.CustomerID;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(text), "", TextCompare: false) == 0)
				{
					text = text + "dbo.tblMemberComplaint.Customer_Id=" + Conversions.ToString(customerID) + " And dbo.tblMemberComplaint.shop_id=" + Conversions.ToString(UiCtrlCustomerCode2.SelectedCustomerShopID) + "";
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(text), "", TextCompare: false) != 0)
				{
					text = text + "AND dbo.tblMemberComplaint.Customer_Id=" + Conversions.ToString(customerID) + " And dbo.tblMemberComplaint.shop_id=" + Conversions.ToString(UiCtrlCustomerCode2.SelectedCustomerShopID) + "";
				}
			}
			if (chkDates.Checked)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(text), "", TextCompare: false) == 0)
				{
					text = text + "dbo.tblMemberComplaint.Complaint_Date between '" + dtpSrchFrom.Value.ToString("yyyy/MM/dd") + "' AND '" + dtpSrchTo.Value.ToString("yyyy/MM/dd") + "'";
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(text), "", TextCompare: false) != 0)
				{
					text = text + "AND dbo.tblMemberComplaint.Complaint_Date between '" + dtpSrchFrom.Value.ToString("yyyy/MM/dd") + "' AND '" + dtpSrchTo.Value.ToString("yyyy/MM/dd") + "'";
				}
			}
			if (chkResolved.Checked)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(text), "", TextCompare: false) == 0)
				{
					text = text + "dbo.tblMemberComplaintDtl.Resolved_Date between '" + dtpsrchResolvFrom.Value.ToString("yyyy/MM/dd") + "' AND '" + dtpSrchRslvdTo.Value.ToString("yyyy/MM/dd") + "'";
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(text), "", TextCompare: false) != 0)
				{
					text = text + "AND dbo.tblMemberComplaintDtl.Resolved_Date between '" + dtpsrchResolvFrom.Value.ToString("yyyy/MM/dd") + "' AND '" + dtpSrchRslvdTo.Value.ToString("yyyy/MM/dd") + "'";
				}
			}
			if (text.Trim().Length > 0)
			{
				text = " where " + text;
			}
			DataTable recordCardstats = new CustomerComplaintDAL().GetRecordCardstats(text);
			if (recordCardstats.Rows.Count > 0)
			{
				grdAllRecords.DataSource = recordCardstats;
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

	private void chkDates_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (chkDates.Checked)
			{
				dtpSrchFrom.Enabled = true;
				dtpSrchTo.Enabled = true;
			}
			else
			{
				dtpSrchFrom.Enabled = false;
				dtpSrchTo.Enabled = false;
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

	private void chkResolved_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (chkResolved.Checked)
			{
				dtpsrchResolvFrom.Enabled = true;
				dtpSrchRslvdTo.Enabled = true;
			}
			else
			{
				dtpsrchResolvFrom.Enabled = false;
				dtpSrchRslvdTo.Enabled = false;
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

	private void cmbCompalintStatus_SelectedIndexChanged(object sender, EventArgs e)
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
	}

	private void btnHelpForKeys_Click(object sender, EventArgs e)
	{
		try
		{
			frmCustomerComplaintHelpKeys frmCustomerComplaintHelpKeys2 = new frmCustomerComplaintHelpKeys();
			frmCustomerComplaintHelpKeys2.ShowDialog();
			frmCustomerComplaintHelpKeys2 = null;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void chkViewAll_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (chkViewAll.Checked)
			{
				UiCtrlCustomerCode1.txtCustomerCode.Text = string.Empty;
				UiCtrlCustomerCode2.txtCustomerCode.Text = string.Empty;
				txtSearchCmplantNo.Text = "";
				chkResolved.Checked = false;
				chkDates.Checked = false;
				cmbSrchCardsts.SelectedIndex = 0;
				UiCtrlCustomerCode2.Enabled = false;
				txtSearchCmplantNo.Enabled = false;
				chkResolved.Checked = false;
				chkDates.Checked = false;
				cmbSrchCardsts.Enabled = false;
			}
			else if (!chkViewAll.Checked)
			{
				UiCtrlCustomerCode2.Enabled = true;
				txtSearchCmplantNo.Enabled = true;
				chkResolved.Checked = false;
				chkDates.Checked = false;
				cmbSrchCardsts.Enabled = true;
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

	public void FillTxtBox()
	{
		try
		{
			DataTable dataTable = new CustomerComplaintDAL().SelectComplaintNO();
			int num = Conversions.ToInteger(dataTable.Rows[0]["MaxNO"].ToString());
			txtComplaintNo.Text = Conversions.ToString(checked(num + 1));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private string funFilterReserveText(string Txt)
	{
		return Strings.Replace(Txt, "'", "''", 1, -1, CompareMethod.Text);
	}

	public void showRecord()
	{
		try
		{
			if (grdAllRecords.RootTable.Columns.Count != 0)
			{
				if (grdAllRecords.RowCount == 0)
				{
					ReSetControls();
					return;
				}
				if (grdAllRecords.GetRow().RowType == RowType.TotalRow)
				{
					grdAllRecords.Row = checked(grdAllRecords.Row - 1);
					return;
				}
				intPkId = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(0).ToString()), 0, Convert.ToInt32(grdAllRecords.GetValue(0).ToString())));
				txtComplaintNo.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(1).ToString()), 0, Convert.ToInt32(grdAllRecords.GetValue(1).ToString())));
				txtCardType.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(9).ToString()), " ", grdAllRecords.GetValue(9).ToString()));
				cmbCardStatus.SelectedValue = RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(10).ToString()), " ", grdAllRecords.GetValue(10).ToString()));
				cmbCompalintStatus.SelectedValue = RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(5).ToString()), " ", grdAllRecords.GetValue(5).ToString()));
				dtpComplaintDate.Value = Conversions.ToDate(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(2).ToString()), " ", grdAllRecords.GetValue(2).ToString()));
				txtCustomerComments.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(13).ToString()), " ", grdAllRecords.GetValue(13).ToString()));
				txtRemarks.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(11).ToString()), " ", grdAllRecords.GetValue(11).ToString()));
				txtCustomerName.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(6).ToString()), " ", grdAllRecords.GetValue(6).ToString()));
				UiCtrlCustomerCode1.CustomerID = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(14).ToString()), " ", grdAllRecords.GetValue(14).ToString()));
				UiCtrlCustomerCode1.txtCustomerCode.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(8).ToString()), " ", grdAllRecords.GetValue(8).ToString()));
				UiCtrlCustomerCode1.SelectedCustomerShopID = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(15).ToString()), " ", grdAllRecords.GetValue(15).ToString()));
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

	private void grdAllRecords_DoubleClick1(object sender, EventArgs e)
	{
		try
		{
			tabCustomerComplaint.SelectedIndex = 0;
			grdAllRecords_SelectionChanged(null, null);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void tabCustomerComplaint_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (tabCustomerComplaint.SelectedIndex == 0)
			{
				if (grdAllRecords.RowCount == 0)
				{
					ApplySecurity(global::Utility.Utility.EnumDataMode.New);
					ReSetControls();
				}
			}
			else if (tabCustomerComplaint.SelectedIndex == 1)
			{
				ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
				grdAllRecords_SelectionChanged(null, null);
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
