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
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmEmployeeAttendence : Form, IGeneral
{
	private enum EnumGrid
	{
		ID,
		ShopID,
		EmployeeID,
		Shop,
		Employee,
		AttendenceDate,
		TimeIn,
		TimeOut,
		Status,
		Comments
	}

	private enum EnumAttendenceType
	{
		Auto,
		Manual
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("lblCode")]
	private Label _lblCode;

	[AccessedThroughProperty("txtComments")]
	private TextBox _txtComments;

	[AccessedThroughProperty("btnDelete")]
	private Button _btnDelete;

	[AccessedThroughProperty("btnUpdate")]
	private Button _btnUpdate;

	[AccessedThroughProperty("btnSave")]
	private Button _btnSave;

	[AccessedThroughProperty("lblSortOrder")]
	private Label _lblSortOrder;

	[AccessedThroughProperty("btnPrevious")]
	private Button _btnPrevious;

	[AccessedThroughProperty("btnFirst")]
	private Button _btnFirst;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("btnCancel")]
	private Button _btnCancel;

	[AccessedThroughProperty("btnNext")]
	private Button _btnNext;

	[AccessedThroughProperty("btnLast")]
	private Button _btnLast;

	[AccessedThroughProperty("btnNew")]
	private Button _btnNew;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("TabCity")]
	private TabControl _TabCity;

	[AccessedThroughProperty("TabPgCity")]
	private TabPage _TabPgCity;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("lblName")]
	private Label _lblName;

	[AccessedThroughProperty("cmbShop")]
	private ComboBox _cmbShop;

	[AccessedThroughProperty("cmbEmployee")]
	private ComboBox _cmbEmployee;

	[AccessedThroughProperty("dtpAttendenceDate")]
	private DateTimePicker _dtpAttendenceDate;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("cmbStatus")]
	private ComboBox _cmbStatus;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("dtpOut")]
	private DateTimePicker _dtpOut;

	[AccessedThroughProperty("dtpIn")]
	private DateTimePicker _dtpIn;

	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

	[AccessedThroughProperty("optOut")]
	private RadioButton _optOut;

	[AccessedThroughProperty("optIn")]
	private RadioButton _optIn;

	[AccessedThroughProperty("tabAutomaticEmployeeAttendence")]
	private TabPage _tabAutomaticEmployeeAttendence;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("rdoOutAuto")]
	private RadioButton _rdoOutAuto;

	[AccessedThroughProperty("rdoInAuto")]
	private RadioButton _rdoInAuto;

	[AccessedThroughProperty("dtpAutoAttendanceDate")]
	private DateTimePicker _dtpAutoAttendanceDate;

	[AccessedThroughProperty("cmbShopAuto")]
	private ComboBox _cmbShopAuto;

	[AccessedThroughProperty("Label9")]
	private Label _Label9;

	[AccessedThroughProperty("Label11")]
	private Label _Label11;

	[AccessedThroughProperty("txtSwapCard")]
	private TextBox _txtSwapCard;

	[AccessedThroughProperty("rdoAuto")]
	private RadioButton _rdoAuto;

	[AccessedThroughProperty("rdoManual")]
	private RadioButton _rdoManual;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("lbltime")]
	private Label _lbltime;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("Timer1")]
	private Timer _Timer1;

	private NameValueCollection mobjControlList;

	private EmployeeAttendence mobjModel;

	private int intPkId;

	private int UpdateEmployeeID;

	internal virtual Label lblCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblCode = value;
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

	internal virtual Label lblSortOrder
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblSortOrder;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblSortOrder = value;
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

	internal virtual TabControl TabCity
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabCity;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = TabCity_SelectedIndexChanged;
			if (_TabCity != null)
			{
				_TabCity.SelectedIndexChanged -= value2;
			}
			_TabCity = value;
			if (_TabCity != null)
			{
				_TabCity.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual TabPage TabPgCity
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgCity;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgCity = value;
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

	internal virtual Label lblName
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblName = value;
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
			EventHandler value2 = cmbShop_SelectedIndexChanged;
			if (_cmbShop != null)
			{
				_cmbShop.SelectedIndexChanged -= value2;
			}
			_cmbShop = value;
			if (_cmbShop != null)
			{
				_cmbShop.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual ComboBox cmbEmployee
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbEmployee;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbEmployee = value;
		}
	}

	internal virtual DateTimePicker dtpAttendenceDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpAttendenceDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpAttendenceDate = value;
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

	internal virtual ComboBox cmbStatus
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbStatus;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = ComboBox1_SelectedIndexChanged;
			if (_cmbStatus != null)
			{
				_cmbStatus.SelectedIndexChanged -= value2;
			}
			_cmbStatus = value;
			if (_cmbStatus != null)
			{
				_cmbStatus.SelectedIndexChanged += value2;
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

	internal virtual DateTimePicker dtpOut
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpOut;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpOut = value;
		}
	}

	internal virtual DateTimePicker dtpIn
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpIn;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpIn = value;
		}
	}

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

	internal virtual RadioButton optOut
	{
		[DebuggerNonUserCode]
		get
		{
			return _optOut;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = optIn_CheckedChanged;
			if (_optOut != null)
			{
				_optOut.CheckedChanged -= value2;
			}
			_optOut = value;
			if (_optOut != null)
			{
				_optOut.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton optIn
	{
		[DebuggerNonUserCode]
		get
		{
			return _optIn;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = optIn_CheckedChanged;
			if (_optIn != null)
			{
				_optIn.CheckedChanged -= value2;
			}
			_optIn = value;
			if (_optIn != null)
			{
				_optIn.CheckedChanged += value2;
			}
		}
	}

	internal virtual TabPage tabAutomaticEmployeeAttendence
	{
		[DebuggerNonUserCode]
		get
		{
			return _tabAutomaticEmployeeAttendence;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_tabAutomaticEmployeeAttendence = value;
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

	internal virtual RadioButton rdoOutAuto
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdoOutAuto;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = optIn_CheckedChanged;
			if (_rdoOutAuto != null)
			{
				_rdoOutAuto.CheckedChanged -= value2;
			}
			_rdoOutAuto = value;
			if (_rdoOutAuto != null)
			{
				_rdoOutAuto.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton rdoInAuto
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdoInAuto;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = optIn_CheckedChanged;
			if (_rdoInAuto != null)
			{
				_rdoInAuto.CheckedChanged -= value2;
			}
			_rdoInAuto = value;
			if (_rdoInAuto != null)
			{
				_rdoInAuto.CheckedChanged += value2;
			}
		}
	}

	internal virtual DateTimePicker dtpAutoAttendanceDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpAutoAttendanceDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpAutoAttendanceDate = value;
		}
	}

	internal virtual ComboBox cmbShopAuto
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbShopAuto;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cmbShopAuto_SelectedIndexChanged;
			if (_cmbShopAuto != null)
			{
				_cmbShopAuto.SelectedIndexChanged -= value2;
			}
			_cmbShopAuto = value;
			if (_cmbShopAuto != null)
			{
				_cmbShopAuto.SelectedIndexChanged += value2;
			}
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

	internal virtual TextBox txtSwapCard
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSwapCard;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtSwapCard_Click;
			if (_txtSwapCard != null)
			{
				_txtSwapCard.Click -= value2;
			}
			_txtSwapCard = value;
			if (_txtSwapCard != null)
			{
				_txtSwapCard.Click += value2;
			}
		}
	}

	internal virtual RadioButton rdoAuto
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdoAuto;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = optIn_CheckedChanged;
			if (_rdoAuto != null)
			{
				_rdoAuto.CheckedChanged -= value2;
			}
			_rdoAuto = value;
			if (_rdoAuto != null)
			{
				_rdoAuto.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton rdoManual
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdoManual;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = optIn_CheckedChanged;
			if (_rdoManual != null)
			{
				_rdoManual.CheckedChanged -= value2;
			}
			_rdoManual = value;
			if (_rdoManual != null)
			{
				_rdoManual.CheckedChanged += value2;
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

	internal virtual Label lbltime
	{
		[DebuggerNonUserCode]
		get
		{
			return _lbltime;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lbltime = value;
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

	internal virtual Timer Timer1
	{
		[DebuggerNonUserCode]
		get
		{
			return _Timer1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Timer1_Tick;
			if (_Timer1 != null)
			{
				_Timer1.Tick -= value2;
			}
			_Timer1 = value;
			if (_Timer1 != null)
			{
				_Timer1.Tick += value2;
			}
		}
	}

	[DebuggerNonUserCode]
	public frmEmployeeAttendence()
	{
		base.FormClosing += frmEmployeeAttendence_FormClosing;
		base.Resize += frmDefCity_Resize;
		base.Load += frmDefCity_Load;
		base.Activated += frmDefCity_Activated;
		base.KeyDown += frmDefCity_KeyDown;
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
		this.components = new System.ComponentModel.Container();
		this.lblCode = new System.Windows.Forms.Label();
		this.txtComments = new System.Windows.Forms.TextBox();
		this.btnDelete = new System.Windows.Forms.Button();
		this.btnUpdate = new System.Windows.Forms.Button();
		this.btnSave = new System.Windows.Forms.Button();
		this.lblSortOrder = new System.Windows.Forms.Label();
		this.btnPrevious = new System.Windows.Forms.Button();
		this.btnFirst = new System.Windows.Forms.Button();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.btnExit = new System.Windows.Forms.Button();
		this.btnCancel = new System.Windows.Forms.Button();
		this.btnNext = new System.Windows.Forms.Button();
		this.btnLast = new System.Windows.Forms.Button();
		this.btnNew = new System.Windows.Forms.Button();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.TabCity = new System.Windows.Forms.TabControl();
		this.TabPgCity = new System.Windows.Forms.TabPage();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.optOut = new System.Windows.Forms.RadioButton();
		this.optIn = new System.Windows.Forms.RadioButton();
		this.dtpOut = new System.Windows.Forms.DateTimePicker();
		this.dtpIn = new System.Windows.Forms.DateTimePicker();
		this.cmbStatus = new System.Windows.Forms.ComboBox();
		this.Label4 = new System.Windows.Forms.Label();
		this.Label3 = new System.Windows.Forms.Label();
		this.Label2 = new System.Windows.Forms.Label();
		this.Label1 = new System.Windows.Forms.Label();
		this.dtpAttendenceDate = new System.Windows.Forms.DateTimePicker();
		this.cmbEmployee = new System.Windows.Forms.ComboBox();
		this.cmbShop = new System.Windows.Forms.ComboBox();
		this.lblName = new System.Windows.Forms.Label();
		this.Panel2 = new System.Windows.Forms.Panel();
		this.tabAutomaticEmployeeAttendence = new System.Windows.Forms.TabPage();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.Label5 = new System.Windows.Forms.Label();
		this.lbltime = new System.Windows.Forms.Label();
		this.txtSwapCard = new System.Windows.Forms.TextBox();
		this.rdoOutAuto = new System.Windows.Forms.RadioButton();
		this.rdoInAuto = new System.Windows.Forms.RadioButton();
		this.dtpAutoAttendanceDate = new System.Windows.Forms.DateTimePicker();
		this.cmbShopAuto = new System.Windows.Forms.ComboBox();
		this.Label9 = new System.Windows.Forms.Label();
		this.Label11 = new System.Windows.Forms.Label();
		this.rdoAuto = new System.Windows.Forms.RadioButton();
		this.rdoManual = new System.Windows.Forms.RadioButton();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.Timer1 = new System.Windows.Forms.Timer(this.components);
		this.Panel1.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.TabCity.SuspendLayout();
		this.TabPgCity.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.tabAutomaticEmployeeAttendence.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.GroupBox4.SuspendLayout();
		this.SuspendLayout();
		System.Windows.Forms.Label label = this.lblCode;
		System.Drawing.Point location = new System.Drawing.Point(7, 69);
		label.Location = location;
		this.lblCode.Name = "lblCode";
		System.Windows.Forms.Label label2 = this.lblCode;
		System.Drawing.Size size = new System.Drawing.Size(100, 15);
		label2.Size = size;
		this.lblCode.TabIndex = 4;
		this.lblCode.Text = "Employee";
		System.Windows.Forms.TextBox textBox = this.txtComments;
		location = new System.Drawing.Point(112, 121);
		textBox.Location = location;
		this.txtComments.MaxLength = 250;
		this.txtComments.Multiline = true;
		this.txtComments.Name = "txtComments";
		System.Windows.Forms.TextBox textBox2 = this.txtComments;
		size = new System.Drawing.Size(434, 56);
		textBox2.Size = size;
		this.txtComments.TabIndex = 13;
		System.Windows.Forms.Button button = this.btnDelete;
		location = new System.Drawing.Point(511, 0);
		button.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button2 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button2.Size = size;
		this.btnDelete.TabIndex = 7;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button3 = this.btnUpdate;
		location = new System.Drawing.Point(457, 0);
		button3.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button4 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button4.Size = size;
		this.btnUpdate.TabIndex = 6;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button5 = this.btnSave;
		location = new System.Drawing.Point(403, 0);
		button5.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button6 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button6.Size = size;
		this.btnSave.TabIndex = 5;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		System.Windows.Forms.Label label3 = this.lblSortOrder;
		location = new System.Drawing.Point(7, 18);
		label3.Location = location;
		this.lblSortOrder.Name = "lblSortOrder";
		System.Windows.Forms.Label label4 = this.lblSortOrder;
		size = new System.Drawing.Size(100, 15);
		label4.Size = size;
		this.lblSortOrder.TabIndex = 0;
		this.lblSortOrder.Text = "Attendence Date";
		System.Windows.Forms.Button button7 = this.btnPrevious;
		location = new System.Drawing.Point(66, 0);
		button7.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button8 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button8.Size = size;
		this.btnPrevious.TabIndex = 1;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button9 = this.btnFirst;
		location = new System.Drawing.Point(12, 0);
		button9.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button10 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button10.Size = size;
		this.btnFirst.TabIndex = 0;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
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
		location = new System.Drawing.Point(0, 556);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		size = new System.Drawing.Size(1028, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 1;
		System.Windows.Forms.Button button11 = this.btnExit;
		location = new System.Drawing.Point(973, 0);
		button11.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button12 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button12.Size = size;
		this.btnExit.TabIndex = 9;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button13 = this.btnCancel;
		location = new System.Drawing.Point(565, 0);
		button13.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button14 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button14.Size = size;
		this.btnCancel.TabIndex = 8;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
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
		System.Windows.Forms.Button button19 = this.btnNew;
		location = new System.Drawing.Point(349, 0);
		button19.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button20 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button20.Size = size;
		this.btnNew.TabIndex = 4;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		this.GroupBox2.Controls.Add(this.grdAllRecords);
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox2;
		location = new System.Drawing.Point(0, 270);
		groupBox.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox2;
		size = new System.Drawing.Size(1022, 284);
		groupBox2.Size = size;
		this.GroupBox2.TabIndex = 1;
		this.GroupBox2.TabStop = false;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.EmptyRows = true;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(6, 40);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(1021, 243);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 1;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.Tag = "NotSearchScreen";
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(4, 10);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(1013, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 0;
		this.UiCtrlGridBar1.TabStop = false;
		this.TabCity.Controls.Add(this.TabPgCity);
		this.TabCity.Controls.Add(this.tabAutomaticEmployeeAttendence);
		System.Windows.Forms.TabControl tabCity = this.TabCity;
		location = new System.Drawing.Point(0, 47);
		tabCity.Location = location;
		System.Windows.Forms.TabControl tabCity2 = this.TabCity;
		margin = new System.Windows.Forms.Padding(0);
		tabCity2.Margin = margin;
		this.TabCity.Name = "TabCity";
		System.Windows.Forms.TabControl tabCity3 = this.TabCity;
		location = new System.Drawing.Point(0, 0);
		tabCity3.Padding = location;
		this.TabCity.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabCity4 = this.TabCity;
		size = new System.Drawing.Size(1028, 224);
		tabCity4.Size = size;
		this.TabCity.TabIndex = 0;
		this.TabPgCity.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPgCity = this.TabPgCity;
		location = new System.Drawing.Point(4, 22);
		tabPgCity.Location = location;
		System.Windows.Forms.TabPage tabPgCity2 = this.TabPgCity;
		margin = new System.Windows.Forms.Padding(0);
		tabPgCity2.Margin = margin;
		this.TabPgCity.Name = "TabPgCity";
		System.Windows.Forms.TabPage tabPgCity3 = this.TabPgCity;
		size = new System.Drawing.Size(1020, 198);
		tabPgCity3.Size = size;
		this.TabPgCity.TabIndex = 0;
		this.TabPgCity.Text = "Manual Employee Attendance";
		this.TabPgCity.UseVisualStyleBackColor = true;
		this.GroupBox1.Controls.Add(this.optOut);
		this.GroupBox1.Controls.Add(this.optIn);
		this.GroupBox1.Controls.Add(this.dtpOut);
		this.GroupBox1.Controls.Add(this.dtpIn);
		this.GroupBox1.Controls.Add(this.cmbStatus);
		this.GroupBox1.Controls.Add(this.Label4);
		this.GroupBox1.Controls.Add(this.Label3);
		this.GroupBox1.Controls.Add(this.Label2);
		this.GroupBox1.Controls.Add(this.Label1);
		this.GroupBox1.Controls.Add(this.dtpAttendenceDate);
		this.GroupBox1.Controls.Add(this.cmbEmployee);
		this.GroupBox1.Controls.Add(this.cmbShop);
		this.GroupBox1.Controls.Add(this.lblSortOrder);
		this.GroupBox1.Controls.Add(this.lblCode);
		this.GroupBox1.Controls.Add(this.txtComments);
		this.GroupBox1.Controls.Add(this.lblName);
		this.GroupBox1.Controls.Add(this.Panel2);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox1;
		location = new System.Drawing.Point(4, 6);
		groupBox3.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox1;
		size = new System.Drawing.Size(1020, 189);
		groupBox4.Size = size;
		this.GroupBox1.TabIndex = 0;
		this.GroupBox1.TabStop = false;
		this.optOut.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton = this.optOut;
		location = new System.Drawing.Point(504, 45);
		radioButton.Location = location;
		this.optOut.Name = "optOut";
		System.Windows.Forms.RadioButton radioButton2 = this.optOut;
		size = new System.Drawing.Size(42, 17);
		radioButton2.Size = size;
		this.optOut.TabIndex = 22;
		this.optOut.Text = "Out";
		this.optOut.UseVisualStyleBackColor = true;
		this.optIn.AutoSize = true;
		this.optIn.Checked = true;
		System.Windows.Forms.RadioButton radioButton3 = this.optIn;
		location = new System.Drawing.Point(456, 44);
		radioButton3.Location = location;
		this.optIn.Name = "optIn";
		System.Windows.Forms.RadioButton radioButton4 = this.optIn;
		size = new System.Drawing.Size(34, 17);
		radioButton4.Size = size;
		this.optIn.TabIndex = 22;
		this.optIn.TabStop = true;
		this.optIn.Text = "In";
		this.optIn.UseVisualStyleBackColor = true;
		this.dtpOut.CustomFormat = "hh:mm tt";
		this.dtpOut.Enabled = false;
		this.dtpOut.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpOut;
		location = new System.Drawing.Point(456, 95);
		dateTimePicker.Location = location;
		this.dtpOut.Name = "dtpOut";
		this.dtpOut.ShowCheckBox = true;
		this.dtpOut.ShowUpDown = true;
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpOut;
		size = new System.Drawing.Size(90, 20);
		dateTimePicker2.Size = size;
		this.dtpOut.TabIndex = 11;
		this.dtpIn.CustomFormat = "hh:mm tt";
		this.dtpIn.Enabled = false;
		this.dtpIn.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpIn;
		location = new System.Drawing.Point(456, 69);
		dateTimePicker3.Location = location;
		this.dtpIn.Name = "dtpIn";
		this.dtpIn.ShowCheckBox = true;
		this.dtpIn.ShowUpDown = true;
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtpIn;
		size = new System.Drawing.Size(90, 20);
		dateTimePicker4.Size = size;
		this.dtpIn.TabIndex = 9;
		this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbStatus.FormattingEnabled = true;
		this.cmbStatus.Items.AddRange(new object[4] { "---Select Any Value---", "Present", "Absent", "Leave" });
		System.Windows.Forms.ComboBox comboBox = this.cmbStatus;
		location = new System.Drawing.Point(112, 94);
		comboBox.Location = location;
		this.cmbStatus.Name = "cmbStatus";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbStatus;
		size = new System.Drawing.Size(204, 21);
		comboBox2.Size = size;
		this.cmbStatus.TabIndex = 7;
		this.cmbStatus.Tag = "IsRequired";
		System.Windows.Forms.Label label5 = this.Label4;
		location = new System.Drawing.Point(6, 96);
		label5.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label6 = this.Label4;
		size = new System.Drawing.Size(100, 15);
		label6.Size = size;
		this.Label4.TabIndex = 6;
		this.Label4.Text = "Status";
		System.Windows.Forms.Label label7 = this.Label3;
		location = new System.Drawing.Point(7, 132);
		label7.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label8 = this.Label3;
		size = new System.Drawing.Size(100, 15);
		label8.Size = size;
		this.Label3.TabIndex = 12;
		this.Label3.Text = "Comments";
		System.Windows.Forms.Label label9 = this.Label2;
		location = new System.Drawing.Point(341, 72);
		label9.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label10 = this.Label2;
		size = new System.Drawing.Size(100, 15);
		label10.Size = size;
		this.Label2.TabIndex = 8;
		this.Label2.Text = "In Time";
		System.Windows.Forms.Label label11 = this.Label1;
		location = new System.Drawing.Point(341, 98);
		label11.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label12 = this.Label1;
		size = new System.Drawing.Size(100, 15);
		label12.Size = size;
		this.Label1.TabIndex = 10;
		this.Label1.Text = "Out Time";
		this.dtpAttendenceDate.CustomFormat = "";
		this.dtpAttendenceDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker5 = this.dtpAttendenceDate;
		location = new System.Drawing.Point(112, 16);
		dateTimePicker5.Location = location;
		this.dtpAttendenceDate.Name = "dtpAttendenceDate";
		System.Windows.Forms.DateTimePicker dateTimePicker6 = this.dtpAttendenceDate;
		size = new System.Drawing.Size(102, 20);
		dateTimePicker6.Size = size;
		this.dtpAttendenceDate.TabIndex = 1;
		this.cmbEmployee.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbEmployee.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox3 = this.cmbEmployee;
		location = new System.Drawing.Point(112, 67);
		comboBox3.Location = location;
		this.cmbEmployee.Name = "cmbEmployee";
		System.Windows.Forms.ComboBox comboBox4 = this.cmbEmployee;
		size = new System.Drawing.Size(204, 21);
		comboBox4.Size = size;
		this.cmbEmployee.TabIndex = 5;
		this.cmbEmployee.Tag = "IsRequired";
		this.cmbShop.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbShop.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox5 = this.cmbShop;
		location = new System.Drawing.Point(112, 41);
		comboBox5.Location = location;
		this.cmbShop.Name = "cmbShop";
		System.Windows.Forms.ComboBox comboBox6 = this.cmbShop;
		size = new System.Drawing.Size(204, 21);
		comboBox6.Size = size;
		this.cmbShop.TabIndex = 3;
		this.cmbShop.Tag = "IsRequired";
		System.Windows.Forms.Label label13 = this.lblName;
		location = new System.Drawing.Point(6, 44);
		label13.Location = location;
		this.lblName.Name = "lblName";
		System.Windows.Forms.Label label14 = this.lblName;
		size = new System.Drawing.Size(100, 15);
		label14.Size = size;
		this.lblName.TabIndex = 2;
		this.lblName.Text = "Shop";
		System.Windows.Forms.Panel panel4 = this.Panel2;
		location = new System.Drawing.Point(449, 64);
		panel4.Location = location;
		this.Panel2.Name = "Panel2";
		System.Windows.Forms.Panel panel5 = this.Panel2;
		size = new System.Drawing.Size(102, 54);
		panel5.Size = size;
		this.Panel2.TabIndex = 21;
		this.tabAutomaticEmployeeAttendence.Controls.Add(this.GroupBox3);
		System.Windows.Forms.TabPage tabPage = this.tabAutomaticEmployeeAttendence;
		location = new System.Drawing.Point(4, 22);
		tabPage.Location = location;
		this.tabAutomaticEmployeeAttendence.Name = "tabAutomaticEmployeeAttendence";
		System.Windows.Forms.TabPage tabPage2 = this.tabAutomaticEmployeeAttendence;
		margin = new System.Windows.Forms.Padding(3);
		tabPage2.Padding = margin;
		System.Windows.Forms.TabPage tabPage3 = this.tabAutomaticEmployeeAttendence;
		size = new System.Drawing.Size(1020, 198);
		tabPage3.Size = size;
		this.tabAutomaticEmployeeAttendence.TabIndex = 1;
		this.tabAutomaticEmployeeAttendence.Text = "Auto Employee Attendance";
		this.tabAutomaticEmployeeAttendence.UseVisualStyleBackColor = true;
		this.GroupBox3.Controls.Add(this.Label5);
		this.GroupBox3.Controls.Add(this.lbltime);
		this.GroupBox3.Controls.Add(this.txtSwapCard);
		this.GroupBox3.Controls.Add(this.rdoOutAuto);
		this.GroupBox3.Controls.Add(this.rdoInAuto);
		this.GroupBox3.Controls.Add(this.dtpAutoAttendanceDate);
		this.GroupBox3.Controls.Add(this.cmbShopAuto);
		this.GroupBox3.Controls.Add(this.Label9);
		this.GroupBox3.Controls.Add(this.Label11);
		this.GroupBox3.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox3;
		location = new System.Drawing.Point(5, 3);
		groupBox5.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox3;
		size = new System.Drawing.Size(1010, 208);
		groupBox6.Size = size;
		this.GroupBox3.TabIndex = 1;
		this.GroupBox3.TabStop = false;
		System.Windows.Forms.Label label15 = this.Label5;
		location = new System.Drawing.Point(6, 161);
		label15.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label16 = this.Label5;
		size = new System.Drawing.Size(111, 15);
		label16.Size = size;
		this.Label5.TabIndex = 26;
		this.Label5.Text = "Swipe Employee Card";
		this.lbltime.AutoSize = true;
		this.lbltime.Font = new System.Drawing.Font("Microsoft Sans Serif", 27.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lbltime.ForeColor = System.Drawing.Color.Blue;
		System.Windows.Forms.Label label17 = this.lbltime;
		location = new System.Drawing.Point(144, 101);
		label17.Location = location;
		this.lbltime.Name = "lbltime";
		System.Windows.Forms.Label label18 = this.lbltime;
		size = new System.Drawing.Size(186, 42);
		label18.Size = size;
		this.lbltime.TabIndex = 25;
		this.lbltime.Text = "00:00 PM";
		System.Windows.Forms.TextBox textBox3 = this.txtSwapCard;
		location = new System.Drawing.Point(126, 156);
		textBox3.Location = location;
		this.txtSwapCard.Name = "txtSwapCard";
		this.txtSwapCard.PasswordChar = '|';
		System.Windows.Forms.TextBox textBox4 = this.txtSwapCard;
		size = new System.Drawing.Size(205, 20);
		textBox4.Size = size;
		this.txtSwapCard.TabIndex = 23;
		this.rdoOutAuto.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton5 = this.rdoOutAuto;
		location = new System.Drawing.Point(288, 70);
		radioButton5.Location = location;
		this.rdoOutAuto.Name = "rdoOutAuto";
		System.Windows.Forms.RadioButton radioButton6 = this.rdoOutAuto;
		size = new System.Drawing.Size(42, 17);
		radioButton6.Size = size;
		this.rdoOutAuto.TabIndex = 22;
		this.rdoOutAuto.Text = "Out";
		this.rdoOutAuto.UseVisualStyleBackColor = true;
		this.rdoInAuto.AutoSize = true;
		this.rdoInAuto.Checked = true;
		System.Windows.Forms.RadioButton radioButton7 = this.rdoInAuto;
		location = new System.Drawing.Point(240, 69);
		radioButton7.Location = location;
		this.rdoInAuto.Name = "rdoInAuto";
		System.Windows.Forms.RadioButton radioButton8 = this.rdoInAuto;
		size = new System.Drawing.Size(34, 17);
		radioButton8.Size = size;
		this.rdoInAuto.TabIndex = 22;
		this.rdoInAuto.TabStop = true;
		this.rdoInAuto.Text = "In";
		this.rdoInAuto.UseVisualStyleBackColor = true;
		this.dtpAutoAttendanceDate.CustomFormat = "";
		this.dtpAutoAttendanceDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker7 = this.dtpAutoAttendanceDate;
		location = new System.Drawing.Point(126, 16);
		dateTimePicker7.Location = location;
		this.dtpAutoAttendanceDate.Name = "dtpAutoAttendanceDate";
		System.Windows.Forms.DateTimePicker dateTimePicker8 = this.dtpAutoAttendanceDate;
		size = new System.Drawing.Size(102, 20);
		dateTimePicker8.Size = size;
		this.dtpAutoAttendanceDate.TabIndex = 1;
		this.cmbShopAuto.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbShopAuto.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox7 = this.cmbShopAuto;
		location = new System.Drawing.Point(126, 41);
		comboBox7.Location = location;
		this.cmbShopAuto.Name = "cmbShopAuto";
		System.Windows.Forms.ComboBox comboBox8 = this.cmbShopAuto;
		size = new System.Drawing.Size(204, 21);
		comboBox8.Size = size;
		this.cmbShopAuto.TabIndex = 3;
		this.cmbShopAuto.Tag = "IsRequired";
		System.Windows.Forms.Label label19 = this.Label9;
		location = new System.Drawing.Point(7, 18);
		label19.Location = location;
		this.Label9.Name = "Label9";
		System.Windows.Forms.Label label20 = this.Label9;
		size = new System.Drawing.Size(100, 15);
		label20.Size = size;
		this.Label9.TabIndex = 0;
		this.Label9.Text = "Attendence Date";
		System.Windows.Forms.Label label21 = this.Label11;
		location = new System.Drawing.Point(6, 44);
		label21.Location = location;
		this.Label11.Name = "Label11";
		System.Windows.Forms.Label label22 = this.Label11;
		size = new System.Drawing.Size(100, 15);
		label22.Size = size;
		this.Label11.TabIndex = 2;
		this.Label11.Text = "Shop";
		this.rdoAuto.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton9 = this.rdoAuto;
		location = new System.Drawing.Point(183, 14);
		radioButton9.Location = location;
		this.rdoAuto.Name = "rdoAuto";
		System.Windows.Forms.RadioButton radioButton10 = this.rdoAuto;
		size = new System.Drawing.Size(47, 17);
		radioButton10.Size = size;
		this.rdoAuto.TabIndex = 24;
		this.rdoAuto.Text = "Auto";
		this.rdoAuto.UseVisualStyleBackColor = true;
		this.rdoManual.AutoSize = true;
		this.rdoManual.Checked = true;
		System.Windows.Forms.RadioButton radioButton11 = this.rdoManual;
		location = new System.Drawing.Point(106, 14);
		radioButton11.Location = location;
		this.rdoManual.Name = "rdoManual";
		System.Windows.Forms.RadioButton radioButton12 = this.rdoManual;
		size = new System.Drawing.Size(60, 17);
		radioButton12.Size = size;
		this.rdoManual.TabIndex = 23;
		this.rdoManual.TabStop = true;
		this.rdoManual.Text = "Manual";
		this.rdoManual.UseVisualStyleBackColor = true;
		this.GroupBox4.Controls.Add(this.rdoManual);
		this.GroupBox4.Controls.Add(this.rdoAuto);
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox4;
		location = new System.Drawing.Point(7, 7);
		groupBox7.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox4;
		size = new System.Drawing.Size(293, 37);
		groupBox8.Size = size;
		this.GroupBox4.TabIndex = 25;
		this.GroupBox4.TabStop = false;
		this.GroupBox4.Text = "Attendance Type";
		this.Timer1.Enabled = true;
		this.Timer1.Interval = 1000;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		size = new System.Drawing.Size(1028, 605);
		this.ClientSize = size;
		this.Controls.Add(this.GroupBox4);
		this.Controls.Add(this.GroupBox2);
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabCity);
		this.KeyPreview = true;
		this.Name = "frmEmployeeAttendence";
		this.Text = "Employee Attendance";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.Panel1.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.TabCity.ResumeLayout(false);
		this.TabPgCity.ResumeLayout(false);
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.tabAutomaticEmployeeAttendence.ResumeLayout(false);
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox3.PerformLayout();
		this.GroupBox4.ResumeLayout(false);
		this.GroupBox4.PerformLayout();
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

	public void FillCombos(string Condition = "")
	{
		try
		{
			cmbShop.DisplayMember = "Shop";
			cmbShop.ValueMember = "Shop ID";
			cmbShopAuto.DisplayMember = "Shop";
			cmbShopAuto.ValueMember = "Shop ID";
			if ((double)ModUtlVariables.gObjUserInfo.GroupInfo.GroupType != Conversions.ToDouble("3"))
			{
				DataTable dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetUserShopList.ToString()]).Copy();
				DataRow dataRow = dataTable.NewRow();
				dataRow["Shop ID"] = 0;
				dataRow["Shop"] = ModUtlVariables.gstrComboZeroIndexString;
				dataRow["IsReplecatedShop"] = "False";
				dataTable.Rows.InsertAt(dataRow, 0);
				DataView defaultView = dataTable.DefaultView;
				defaultView.RowFilter = "IsReplecatedShop=False";
				cmbShop.DataSource = defaultView.ToTable();
				cmbShopAuto.DataSource = defaultView.ToTable();
			}
			else
			{
				cmbShop.DataSource = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetUserShopList.ToString()]).Copy();
				cmbShopAuto.DataSource = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetUserShopList.ToString()]).Copy();
			}
			if (cmbShop.Items.Count == 2)
			{
				cmbShop.SelectedIndex = 1;
			}
			if (cmbShopAuto.Items.Count == 2)
			{
				cmbShopAuto.SelectedIndex = 1;
			}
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

	public void GetAllRecords(string Condition = "")
	{
		try
		{
			DataTable all = default(DataTable);
			if (rdoManual.Checked & rdoManual.Enabled)
			{
				all = new EmployeeAttendenceDAL().GetAll(Conversions.ToString(Interaction.IIf(cmbShop.SelectedIndex > 0, RuntimeHelpers.GetObjectValue(cmbShop.SelectedValue), string.Empty)));
			}
			else if (rdoAuto.Checked & rdoAuto.Enabled)
			{
				all = new EmployeeAttendenceDAL().GetAll(Conversions.ToString(Interaction.IIf(cmbShopAuto.SelectedIndex > 0, RuntimeHelpers.GetObjectValue(cmbShopAuto.SelectedValue), string.Empty)));
			}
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

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdAllRecords", grdAllRecords);
			grdAllRecords.RootTable.Columns[0].FormatString = "";
			grdAllRecords.RootTable.Columns[0].Visible = false;
			grdAllRecords.RootTable.Columns[1].FormatString = "";
			grdAllRecords.RootTable.Columns[1].Visible = false;
			grdAllRecords.RootTable.Columns[2].FormatString = "";
			grdAllRecords.RootTable.Columns[2].Visible = false;
			grdAllRecords.RootTable.Columns[6].FormatString = "hh:mm tt";
			grdAllRecords.RootTable.Columns[7].FormatString = "hh:mm tt";
			grdAllRecords.TotalRow = InheritableBoolean.False;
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

	public void SetConfigurationBaseSetting()
	{
	}

	void IGeneral.SetConfigurationBaseSetting()
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetConfigurationBaseSetting
		this.SetConfigurationBaseSetting();
	}

	public void SetNavigationButtons(global::Utility.Utility.EnumDataMode mode, string Condition = "")
	{
		try
		{
			switch (mode)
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

	void IGeneral.SetNavigationButtons(global::Utility.Utility.EnumDataMode mode, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetNavigationButtons
		this.SetNavigationButtons(mode, Condition);
	}

	public void ReSetControls(string Condition = "")
	{
		try
		{
			intPkId = 0;
			dtpAttendenceDate.Value = CBOCollectionDAL.GetServerDateTime();
			dtpAutoAttendanceDate.Value = CBOCollectionDAL.GetServerDateTime();
			lbltime.Text = CBOCollectionDAL.GetServerDateTime().ToString("hh:mm tt");
			dtpIn.Value = CBOCollectionDAL.GetServerDateTime();
			dtpOut.Value = CBOCollectionDAL.GetServerDateTime();
			if (rdoManual.Checked)
			{
				if (cmbEmployee.Items.Count > 0)
				{
					cmbEmployee.SelectedIndex = 0;
				}
				if (cmbStatus.Items.Count > 0)
				{
					cmbStatus.SelectedIndex = 0;
				}
				txtComments.Text = string.Empty;
				dtpOut.Checked = false;
				cmbEmployee.Focus();
				ApplySecurity(global::Utility.Utility.EnumDataMode.New);
			}
			else
			{
				txtSwapCard.Text = string.Empty;
				txtSwapCard.Focus();
				ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
			}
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
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.New.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = false;
				dtpAttendenceDate.Enabled = true;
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
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Edit.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = true;
				btnSave.Enabled = false;
				dtpAttendenceDate.Enabled = false;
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
			if (mobjControlList["Time"] == null)
			{
				dtpOut.Enabled = false;
				dtpIn.Enabled = false;
				dtpAttendenceDate.Enabled = false;
				dtpAutoAttendanceDate.Enabled = false;
			}
			else
			{
				dtpOut.Enabled = true;
				dtpIn.Enabled = true;
				dtpAttendenceDate.Enabled = true;
				dtpAutoAttendanceDate.Enabled = true;
			}
			if (((double)ModUtlVariables.gObjUserInfo.GroupInfo.GroupType != Conversions.ToDouble("1")) | ((double)ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == Conversions.ToDouble("2")))
			{
				cmbShop.Visible = false;
				lblName.Visible = false;
				cmbShopAuto.Visible = false;
				Label11.Visible = false;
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

	public bool IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		try
		{
			if ((Mode == global::Utility.Utility.EnumDataMode.New) | (Mode == global::Utility.Utility.EnumDataMode.Edit))
			{
				if (cmbShop.SelectedIndex <= 0)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgShopSelectionValidation"));
					cmbShop.Focus();
					return false;
				}
				if (cmbEmployee.SelectedIndex <= 0)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgEmployeeSelection"));
					cmbEmployee.Focus();
					return false;
				}
				if (cmbStatus.SelectedIndex <= 0)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgStatusSelectionValidation"));
					cmbStatus.Focus();
					return false;
				}
			}
			FillModel();
			if (Mode == global::Utility.Utility.EnumDataMode.New)
			{
				new EmployeeAttendenceDAL().IsValidateForSave(mobjModel);
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "BackEndDeleteValidation", TextCompare: false) == 0 && mobjModel.Shop.ShopID == 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgShopSelectionValidation"));
				return false;
			}
			if (((dtpIn != null && dtpOut != null && dtpOut.Checked) ? true : false) && dtpIn.Value.TimeOfDay > dtpOut.Value.TimeOfDay)
			{
				ModUtlGlobalFunctions.ShowInformationMessage("\"Out Time\"Should be greater than \"In Time\"");
				return false;
			}
			return true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	bool IGeneral.IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in IsValidate
		return this.IsValidate(Mode, Condition);
	}

	public void FillModel(string Condition = "")
	{
		try
		{
			mobjModel = new EmployeeAttendence();
			EmployeeAttendence employeeAttendence = mobjModel;
			DateTime? dateTime = default(DateTime?);
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "", TextCompare: false) != 0)
			{
				employeeAttendence.ID = intPkId;
				employeeAttendence.Shop = new Shop();
				employeeAttendence.Shop.ShopID = Conversions.ToInteger(cmbShopAuto.SelectedValue);
				employeeAttendence.Employee = new ShopEmployee();
				employeeAttendence.Employee.ShopEmployeeID = checked((int)Math.Round(Conversion.Val(Condition)));
				employeeAttendence.AttendenceDate = dtpAutoAttendanceDate.Value;
				employeeAttendence.Status = "Present";
				EmployeeAttendence employeeAttendence2 = employeeAttendence;
				object obj = Interaction.IIf(rdoInAuto.Checked, Conversions.ToDate(lbltime.Text), null);
				employeeAttendence2.TimeIn = ((obj != null) ? ((DateTime?)obj) : dateTime);
				EmployeeAttendence employeeAttendence3 = employeeAttendence;
				object obj2 = Interaction.IIf(rdoOutAuto.Checked, Conversions.ToDate(lbltime.Text), null);
				employeeAttendence3.TimeOut = ((obj2 != null) ? ((DateTime?)obj2) : dateTime);
				employeeAttendence.Comments = " ";
				employeeAttendence.ActivityLog = new ActivityLog();
				employeeAttendence.ActivityLog.ShopID = Conversions.ToInteger(cmbShopAuto.SelectedValue);
				employeeAttendence.ActivityLog.ScreenTitle = TabPgCity.Text;
				employeeAttendence.ActivityLog.LogGroup = "Shop Activities";
				employeeAttendence.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
				if (rdoInAuto.Checked)
				{
					employeeAttendence.Type = "In";
				}
				if (rdoOutAuto.Checked)
				{
					employeeAttendence.Type = "Out";
				}
			}
			else
			{
				employeeAttendence.ID = intPkId;
				employeeAttendence.Shop = new Shop();
				employeeAttendence.Shop.ShopID = Conversions.ToInteger(cmbShop.SelectedValue);
				employeeAttendence.Employee = new ShopEmployee();
				employeeAttendence.Employee.ShopEmployeeID = Conversions.ToInteger(cmbEmployee.SelectedValue);
				employeeAttendence.AttendenceDate = dtpAttendenceDate.Value;
				employeeAttendence.Status = cmbStatus.Text;
				EmployeeAttendence employeeAttendence4 = employeeAttendence;
				object obj3 = Interaction.IIf(dtpIn.Checked, dtpIn.Value, null);
				employeeAttendence4.TimeIn = ((obj3 != null) ? ((DateTime?)obj3) : dateTime);
				EmployeeAttendence employeeAttendence5 = employeeAttendence;
				object obj4 = Interaction.IIf(dtpOut.Checked, dtpOut.Value, null);
				employeeAttendence5.TimeOut = ((obj4 != null) ? ((DateTime?)obj4) : dateTime);
				employeeAttendence.Comments = txtComments.Text.Trim();
				employeeAttendence.ActivityLog = new ActivityLog();
				employeeAttendence.ActivityLog.ShopID = Conversions.ToInteger(cmbShop.SelectedValue);
				employeeAttendence.ActivityLog.ScreenTitle = TabPgCity.Text;
				employeeAttendence.ActivityLog.LogGroup = "Shop Activities";
				employeeAttendence.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
				if (dtpIn.Checked)
				{
					employeeAttendence.Type = "In";
				}
				if (dtpOut.Checked)
				{
					employeeAttendence.Type = "Out";
				}
				if ((dtpOut.Checked && dtpIn.Checked) ? true : false)
				{
					employeeAttendence.Type = "Both";
				}
			}
			employeeAttendence = null;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	void IGeneral.FillModel(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in FillModel
		this.FillModel(Condition);
	}

	public bool Save(string Condition = "")
	{
		checked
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
					if (dialogResult == DialogResult.Yes && new EmployeeAttendenceDAL().Add(mobjModel))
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
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecords.GetRow(num2).Cells[0].Value, mobjModel.ID, TextCompare: false))
							{
								grdAllRecords.Row = num2;
								break;
							}
							num2 = (short)unchecked(num2 + 1);
						}
						grdAllRecords_SelectionChanged(null, null);
						ReSetControls();
					}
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

	bool IGeneral.Save(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Save
		return this.Save(Condition);
	}

	public bool Update(string Condition = "")
	{
		checked
		{
			try
			{
				if (IsValidate(global::Utility.Utility.EnumDataMode.Edit))
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(UpdateEmployeeID, cmbEmployee.SelectedValue, TextCompare: false))
					{
						new EmployeeAttendenceDAL().IsValidateForSave(mobjModel);
					}
					DialogResult dialogResult = DialogResult.Yes;
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgUpdate"), MessageBoxDefaultButton.Button1);
					if (dialogResult == DialogResult.Yes && new EmployeeAttendenceDAL().Update(mobjModel))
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
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecords.GetRow(num2).Cells[0].Value, mobjModel.ID, TextCompare: false))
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

	bool IGeneral.Update(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Update
		return this.Update(Condition);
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
					if (dialogResult == DialogResult.Yes && new EmployeeAttendenceDAL().Deleted(mobjModel))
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

	private void frmEmployeeAttendence_FormClosing(object sender, FormClosingEventArgs e)
	{
		ModUtlVariables.gblnShowHelp = false;
	}

	private void frmDefCity_Resize(object sender, EventArgs e)
	{
	}

	private void frmDefCity_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			FillCombos();
			GetAllRecords();
			ReSetControls();
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ShopDAL.GetShopConfigurationValue(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, "Emp_Attendance"), "Manual", TextCompare: false) == 0)
			{
				rdoManual.Enabled = true;
				rdoManual.Checked = true;
				rdoAuto.Enabled = false;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ShopDAL.GetShopConfigurationValue(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, "Emp_Attendance"), "Automatic", TextCompare: false) == 0)
			{
				rdoAuto.Enabled = true;
				rdoAuto.Checked = true;
				rdoManual.Enabled = false;
			}
			lbltime.Font = new Font("Microsoft Sans Serif", 27f, FontStyle.Bold, GraphicsUnit.Point);
			if (((double)ModUtlVariables.gObjUserInfo.GroupInfo.GroupType != Conversions.ToDouble("1")) | ((double)ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == Conversions.ToDouble("2")))
			{
				cmbShop.Visible = false;
				lblName.Visible = false;
				cmbShopAuto.Visible = false;
				Label11.Visible = false;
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

	private void frmDefCity_Activated(object sender, EventArgs e)
	{
		grdAllRecords.SelectionChanged += grdAllRecords_SelectionChanged;
	}

	private void btnSave_Click(object sender, EventArgs e)
	{
		try
		{
			Button button = (Button)sender;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnNew.Name, TextCompare: false) == 0)
			{
				ReSetControls();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnSave.Name, TextCompare: false) == 0)
			{
				Save();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnUpdate.Name, TextCompare: false) == 0)
			{
				Update();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnDelete.Name, TextCompare: false) == 0)
			{
				Delete();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnCancel.Name, TextCompare: false) == 0)
			{
				grdAllRecords_SelectionChanged(null, null);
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
				ProjectData.ClearProjectError();
			}
		}
	}

	private void grdAllRecords_SelectionChanged(object sender, EventArgs e)
	{
		try
		{
			if (rdoAuto.Checked)
			{
				return;
			}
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
			intPkId = Conversions.ToInteger(grdAllRecords.GetValue(0));
			dtpAttendenceDate.Value = Conversions.ToDate(grdAllRecords.GetValue(5));
			cmbShop.SelectedValue = RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(1));
			cmbEmployee.SelectedValue = RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(2));
			UpdateEmployeeID = Conversions.ToInteger(grdAllRecords.GetValue(2));
			cmbStatus.Text = Conversions.ToString(grdAllRecords.GetValue(8));
			if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(6))))
			{
				dtpIn.Value = Conversions.ToDate(grdAllRecords.GetValue(6));
				dtpOut.Value = CBOCollectionDAL.GetServerDateTime();
				if (!optOut.Checked)
				{
					dtpOut.Checked = true;
				}
			}
			else
			{
				dtpIn.Checked = false;
			}
			if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(7))))
			{
				dtpOut.Value = Conversions.ToDate(grdAllRecords.GetValue(7));
			}
			else
			{
				dtpOut.Checked = false;
			}
			txtComments.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(9).ToString()), " ", grdAllRecords.GetValue(9).ToString()));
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

	private void frmDefCity_KeyDown(object sender, KeyEventArgs e)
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
			else if (e.KeyCode == Keys.Return)
			{
				txtSwapCard_Click(RuntimeHelpers.GetObjectValue(sender), e);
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
						Help.ShowHelp(this, Application.StartupPath + "\\Help\\CandelaHelp.chm", HelpNavigator.KeywordIndex, "Employee Attendance");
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

	private void cmbShop_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (cmbShop.SelectedIndex > 0)
			{
				cmbEmployee.DisplayMember = "Shop Employee Name";
				cmbEmployee.ValueMember = "Shop Employee ID";
				DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetShopEmployeeList.ToString()]).Copy(), $"[Shop ID] = {RuntimeHelpers.GetObjectValue(cmbShop.SelectedValue)} or [Shop Employee ID] = 0 ");
				cmbEmployee.DataSource = filterDataFromDataTable;
				GetAllRecords(Conversions.ToString(cmbShop.SelectedValue));
			}
			else
			{
				cmbEmployee.DataSource = null;
				GetAllRecords(string.Empty);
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

	private void ComboBox1_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (cmbStatus.SelectedIndex > 1)
		{
			dtpIn.Checked = false;
			dtpOut.Checked = false;
		}
		else if (!dtpIn.Enabled)
		{
			dtpIn.Checked = true;
		}
	}

	private void optIn_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			RadioButton radioButton = (RadioButton)sender;
			string name = radioButton.Name;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(name, optIn.Name, TextCompare: false) == 0)
			{
				dtpIn.Checked = radioButton.Checked;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(name, optOut.Name, TextCompare: false) == 0)
			{
				dtpOut.Checked = radioButton.Checked;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(name, rdoAuto.Name, TextCompare: false) == 0)
			{
				if (rdoAuto.Checked)
				{
					TabCity.SelectedTab = tabAutomaticEmployeeAttendence;
				}
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(name, rdoManual.Name, TextCompare: false) == 0 && rdoManual.Checked)
			{
				TabCity.SelectedTab = TabPgCity;
			}
			if (((double)ModUtlVariables.gObjUserInfo.GroupInfo.GroupType != Conversions.ToDouble("1")) | ((double)ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == Conversions.ToDouble("2")))
			{
				cmbShop.Visible = false;
				lblName.Visible = false;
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

	private void TabCity_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (rdoAuto.Checked)
			{
				TabCity.SelectedTab = tabAutomaticEmployeeAttendence;
				ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
			}
			else if (rdoManual.Checked)
			{
				TabCity.SelectedTab = TabPgCity;
				ApplySecurity(global::Utility.Utility.EnumDataMode.New);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void txtSwapCard_Click(object sender, EventArgs e)
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtSwapCard.Text, "", TextCompare: false) == 0)
			{
				return;
			}
			string text = default(string);
			string employeeCode = default(string);
			try
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtSwapCard.Text, string.Empty, TextCompare: false) != 0)
				{
					text = txtSwapCard.Text.Trim().Split('=')[0];
					employeeCode = txtSwapCard.Text.Trim().Split('=')[1];
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				employeeCode = "";
				ProjectData.ClearProjectError();
			}
			try
			{
				string text2 = "";
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(text, cmbShopAuto.SelectedValue, TextCompare: false))
				{
					text2 = new EmployeeAttendenceDAL().ValidateEmployee(text, employeeCode);
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text2, "", TextCompare: false) != 0)
				{
					FillModel(text2);
					if (new EmployeeAttendenceDAL().AutomaticAttendance(mobjModel))
					{
						ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgConformAutomaticAttendance"));
						GetAllRecords();
					}
				}
				else
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgAutomaticAttendance"));
				}
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				throw ex4;
			}
			finally
			{
				ReSetControls();
				txtSwapCard.Text = "";
			}
		}
		catch (Exception ex5)
		{
			ProjectData.SetProjectError(ex5);
			Exception ex6 = ex5;
			ProjectData.ClearProjectError();
		}
	}

	private void cmbShopAuto_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (cmbShopAuto.SelectedIndex > 0)
			{
				GetAllRecords(Conversions.ToString(cmbShop.SelectedValue));
			}
			else
			{
				GetAllRecords(string.Empty);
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

	private void Timer1_Tick(object sender, EventArgs e)
	{
		try
		{
			lbltime.Text = CBOCollectionDAL.GetServerDateTime().ToString("hh:mm tt");
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}
}
