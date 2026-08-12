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
using Model;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmDefProductionDepts : Form, IGeneral
{
	private enum EnumGridDepartment
	{
		DeptId,
		DeptName,
		DeptCode,
		DeptType,
		SortOrder,
		MIVariance,
		Comments,
		IsReadonly,
		CompanyName,
		ContactPerson,
		MobileNo,
		OfficeNo,
		EmailId,
		Address,
		EnteredUserId,
		EnteredDate,
		EnteredUserName,
		EditedUserId,
		EditedDate,
		EditedUserName
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TabProductionDept")]
	private TabControl _TabProductionDept;

	[AccessedThroughProperty("TabPgProductionDept")]
	private TabPage _TabPgProductionDept;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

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

	[AccessedThroughProperty("btnLast")]
	private Button _btnLast;

	[AccessedThroughProperty("btnNext")]
	private Button _btnNext;

	[AccessedThroughProperty("btnPrevious")]
	private Button _btnPrevious;

	[AccessedThroughProperty("btnFirst")]
	private Button _btnFirst;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("grpDeptDetails")]
	private GroupBox _grpDeptDetails;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("txtAddress")]
	private TextBox _txtAddress;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("txtMobileNo")]
	private TextBox _txtMobileNo;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("txtContactPerson")]
	private TextBox _txtContactPerson;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("txtCompanyName")]
	private TextBox _txtCompanyName;

	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	[AccessedThroughProperty("txtEmailId")]
	private TextBox _txtEmailId;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("txtOfficeNo")]
	private TextBox _txtOfficeNo;

	[AccessedThroughProperty("FlowLayoutPanel1")]
	private FlowLayoutPanel _FlowLayoutPanel1;

	[AccessedThroughProperty("lblMiVariance")]
	private Label _lblMiVariance;

	[AccessedThroughProperty("txtMIVariance")]
	private TextBox _txtMIVariance;

	[AccessedThroughProperty("cmbDeptType")]
	private ComboBox _cmbDeptType;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("lblComments")]
	private Label _lblComments;

	[AccessedThroughProperty("lblSortOrder")]
	private Label _lblSortOrder;

	[AccessedThroughProperty("lblCode")]
	private Label _lblCode;

	[AccessedThroughProperty("txtComments")]
	private TextBox _txtComments;

	[AccessedThroughProperty("txtSortOrder")]
	private TextBox _txtSortOrder;

	[AccessedThroughProperty("txtDeptCode")]
	private TextBox _txtDeptCode;

	[AccessedThroughProperty("txtDeptName")]
	private TextBox _txtDeptName;

	[AccessedThroughProperty("lblName")]
	private Label _lblName;

	private NameValueCollection mobjControlList;

	private Department mobjModel;

	private int intPkId;

	private ProductionConfigurationDAL Configuration;

	private int intValueRound;

	internal virtual TabControl TabProductionDept
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabProductionDept;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabProductionDept = value;
		}
	}

	internal virtual TabPage TabPgProductionDept
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgProductionDept;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgProductionDept = value;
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
			EventHandler value2 = grdAllRecords_SelectionChanged;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.SelectionChanged -= value2;
			}
			_grdAllRecords = value;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.SelectionChanged += value2;
			}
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
			EventHandler value2 = btnNew_Click;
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
			EventHandler value2 = btnNew_Click;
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
			EventHandler value2 = btnNew_Click;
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
			EventHandler value2 = btnNew_Click;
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
			EventHandler value2 = btnNew_Click;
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
			EventHandler value2 = btnNew_Click;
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

	internal virtual GroupBox grpDeptDetails
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpDeptDetails;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpDeptDetails = value;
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

	internal virtual TextBox txtAddress
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtAddress;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtAddress = value;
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

	internal virtual TextBox txtMobileNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtMobileNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtMobileNo = value;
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

	internal virtual TextBox txtContactPerson
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtContactPerson;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtContactPerson = value;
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

	internal virtual TextBox txtCompanyName
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCompanyName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtCompanyName = value;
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

	internal virtual TextBox txtEmailId
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtEmailId;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtEmailId = value;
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

	internal virtual TextBox txtOfficeNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtOfficeNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtOfficeNo = value;
		}
	}

	internal virtual FlowLayoutPanel FlowLayoutPanel1
	{
		[DebuggerNonUserCode]
		get
		{
			return _FlowLayoutPanel1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_FlowLayoutPanel1 = value;
		}
	}

	internal virtual Label lblMiVariance
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblMiVariance;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblMiVariance = value;
		}
	}

	internal virtual TextBox txtMIVariance
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtMIVariance;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtMIVariance = value;
		}
	}

	internal virtual ComboBox cmbDeptType
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbDeptType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cmbDeptType_SelectedIndexChanged;
			if (_cmbDeptType != null)
			{
				_cmbDeptType.SelectedIndexChanged -= value2;
			}
			_cmbDeptType = value;
			if (_cmbDeptType != null)
			{
				_cmbDeptType.SelectedIndexChanged += value2;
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

	internal virtual TextBox txtSortOrder
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSortOrder;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtSortOrder = value;
		}
	}

	internal virtual TextBox txtDeptCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtDeptCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtDeptCode = value;
		}
	}

	internal virtual TextBox txtDeptName
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtDeptName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtDeptName = value;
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

	public frmDefProductionDepts()
	{
		base.Load += frmDefProductionDepts_Load;
		base.Activated += frmDefProductionDepts_Activated;
		base.KeyDown += frmDefProductionDepts_KeyDown;
		__ENCAddToList(this);
		Configuration = new ProductionConfigurationDAL();
		intValueRound = Conversions.ToInteger(Configuration.GetProductionConfigurationValue("DecimalPointsInValue"));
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
		this.TabProductionDept = new System.Windows.Forms.TabControl();
		this.TabPgProductionDept = new System.Windows.Forms.TabPage();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.grpDeptDetails = new System.Windows.Forms.GroupBox();
		this.Label7 = new System.Windows.Forms.Label();
		this.txtEmailId = new System.Windows.Forms.TextBox();
		this.Label6 = new System.Windows.Forms.Label();
		this.txtOfficeNo = new System.Windows.Forms.TextBox();
		this.Label5 = new System.Windows.Forms.Label();
		this.txtAddress = new System.Windows.Forms.TextBox();
		this.Label4 = new System.Windows.Forms.Label();
		this.txtMobileNo = new System.Windows.Forms.TextBox();
		this.Label3 = new System.Windows.Forms.Label();
		this.txtContactPerson = new System.Windows.Forms.TextBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.txtCompanyName = new System.Windows.Forms.TextBox();
		this.btnExit = new System.Windows.Forms.Button();
		this.btnCancel = new System.Windows.Forms.Button();
		this.btnDelete = new System.Windows.Forms.Button();
		this.btnUpdate = new System.Windows.Forms.Button();
		this.btnSave = new System.Windows.Forms.Button();
		this.btnNew = new System.Windows.Forms.Button();
		this.btnLast = new System.Windows.Forms.Button();
		this.btnNext = new System.Windows.Forms.Button();
		this.btnPrevious = new System.Windows.Forms.Button();
		this.btnFirst = new System.Windows.Forms.Button();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.lblName = new System.Windows.Forms.Label();
		this.txtDeptName = new System.Windows.Forms.TextBox();
		this.txtDeptCode = new System.Windows.Forms.TextBox();
		this.txtSortOrder = new System.Windows.Forms.TextBox();
		this.txtComments = new System.Windows.Forms.TextBox();
		this.lblCode = new System.Windows.Forms.Label();
		this.lblSortOrder = new System.Windows.Forms.Label();
		this.lblComments = new System.Windows.Forms.Label();
		this.Label1 = new System.Windows.Forms.Label();
		this.cmbDeptType = new System.Windows.Forms.ComboBox();
		this.txtMIVariance = new System.Windows.Forms.TextBox();
		this.lblMiVariance = new System.Windows.Forms.Label();
		this.FlowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.TabProductionDept.SuspendLayout();
		this.TabPgProductionDept.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.GroupBox1.SuspendLayout();
		this.grpDeptDetails.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.FlowLayoutPanel1.SuspendLayout();
		this.SuspendLayout();
		this.TabProductionDept.Controls.Add(this.TabPgProductionDept);
		System.Windows.Forms.TabControl tabProductionDept = this.TabProductionDept;
		System.Drawing.Point location = new System.Drawing.Point(0, 0);
		tabProductionDept.Location = location;
		System.Windows.Forms.TabControl tabProductionDept2 = this.TabProductionDept;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		tabProductionDept2.Margin = margin;
		this.TabProductionDept.Name = "TabProductionDept";
		System.Windows.Forms.TabControl tabProductionDept3 = this.TabProductionDept;
		location = new System.Drawing.Point(0, 0);
		tabProductionDept3.Padding = location;
		this.TabProductionDept.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabProductionDept4 = this.TabProductionDept;
		System.Drawing.Size size = new System.Drawing.Size(1028, 556);
		tabProductionDept4.Size = size;
		this.TabProductionDept.TabIndex = 0;
		this.TabPgProductionDept.Controls.Add(this.GroupBox2);
		this.TabPgProductionDept.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPgProductionDept = this.TabPgProductionDept;
		location = new System.Drawing.Point(4, 22);
		tabPgProductionDept.Location = location;
		System.Windows.Forms.TabPage tabPgProductionDept2 = this.TabPgProductionDept;
		margin = new System.Windows.Forms.Padding(0);
		tabPgProductionDept2.Margin = margin;
		this.TabPgProductionDept.Name = "TabPgProductionDept";
		System.Windows.Forms.TabPage tabPgProductionDept3 = this.TabPgProductionDept;
		size = new System.Drawing.Size(1020, 530);
		tabPgProductionDept3.Size = size;
		this.TabPgProductionDept.TabIndex = 0;
		this.TabPgProductionDept.Text = "Production Departments";
		this.TabPgProductionDept.UseVisualStyleBackColor = true;
		this.GroupBox2.Controls.Add(this.grdAllRecords);
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox2;
		location = new System.Drawing.Point(4, 236);
		groupBox.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox2;
		size = new System.Drawing.Size(1011, 289);
		groupBox2.Size = size;
		this.GroupBox2.TabIndex = 9;
		this.GroupBox2.TabStop = false;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.EmptyRows = true;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(6, 40);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(999, 243);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 4;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.GroupBox1.Controls.Add(this.lblName);
		this.GroupBox1.Controls.Add(this.FlowLayoutPanel1);
		this.GroupBox1.Controls.Add(this.grpDeptDetails);
		this.GroupBox1.Controls.Add(this.txtDeptName);
		this.GroupBox1.Controls.Add(this.lblCode);
		this.GroupBox1.Controls.Add(this.cmbDeptType);
		this.GroupBox1.Controls.Add(this.Label1);
		this.GroupBox1.Controls.Add(this.txtDeptCode);
		this.GroupBox1.Controls.Add(this.lblSortOrder);
		this.GroupBox1.Controls.Add(this.txtSortOrder);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox1;
		location = new System.Drawing.Point(4, 6);
		groupBox3.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox1;
		size = new System.Drawing.Size(1010, 224);
		groupBox4.Size = size;
		this.GroupBox1.TabIndex = 1;
		this.GroupBox1.TabStop = false;
		this.grpDeptDetails.Controls.Add(this.Label7);
		this.grpDeptDetails.Controls.Add(this.txtEmailId);
		this.grpDeptDetails.Controls.Add(this.Label6);
		this.grpDeptDetails.Controls.Add(this.txtOfficeNo);
		this.grpDeptDetails.Controls.Add(this.Label5);
		this.grpDeptDetails.Controls.Add(this.txtAddress);
		this.grpDeptDetails.Controls.Add(this.Label4);
		this.grpDeptDetails.Controls.Add(this.txtMobileNo);
		this.grpDeptDetails.Controls.Add(this.Label3);
		this.grpDeptDetails.Controls.Add(this.txtContactPerson);
		this.grpDeptDetails.Controls.Add(this.Label2);
		this.grpDeptDetails.Controls.Add(this.txtCompanyName);
		System.Windows.Forms.GroupBox groupBox5 = this.grpDeptDetails;
		location = new System.Drawing.Point(364, 18);
		groupBox5.Location = location;
		this.grpDeptDetails.Name = "grpDeptDetails";
		System.Windows.Forms.GroupBox groupBox6 = this.grpDeptDetails;
		size = new System.Drawing.Size(598, 166);
		groupBox6.Size = size;
		this.grpDeptDetails.TabIndex = 12;
		this.grpDeptDetails.TabStop = false;
		this.grpDeptDetails.Text = "Department Details";
		System.Windows.Forms.Label label = this.Label7;
		location = new System.Drawing.Point(21, 142);
		label.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label2 = this.Label7;
		size = new System.Drawing.Size(100, 15);
		label2.Size = size;
		this.Label7.TabIndex = 24;
		this.Label7.Text = "E-mail ID";
		System.Windows.Forms.TextBox textBox = this.txtEmailId;
		location = new System.Drawing.Point(132, 138);
		textBox.Location = location;
		this.txtEmailId.MaxLength = 50;
		this.txtEmailId.Name = "txtEmailId";
		System.Windows.Forms.TextBox textBox2 = this.txtEmailId;
		size = new System.Drawing.Size(120, 20);
		textBox2.Size = size;
		this.txtEmailId.TabIndex = 12;
		this.txtEmailId.Tag = "IsRequired";
		System.Windows.Forms.Label label3 = this.Label6;
		location = new System.Drawing.Point(21, 115);
		label3.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label4 = this.Label6;
		size = new System.Drawing.Size(100, 15);
		label4.Size = size;
		this.Label6.TabIndex = 22;
		this.Label6.Text = "Office #";
		System.Windows.Forms.TextBox textBox3 = this.txtOfficeNo;
		location = new System.Drawing.Point(132, 111);
		textBox3.Location = location;
		this.txtOfficeNo.MaxLength = 50;
		this.txtOfficeNo.Name = "txtOfficeNo";
		System.Windows.Forms.TextBox textBox4 = this.txtOfficeNo;
		size = new System.Drawing.Size(120, 20);
		textBox4.Size = size;
		this.txtOfficeNo.TabIndex = 11;
		this.txtOfficeNo.Tag = "IsRequired";
		System.Windows.Forms.Label label5 = this.Label5;
		location = new System.Drawing.Point(344, 32);
		label5.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label6 = this.Label5;
		size = new System.Drawing.Size(63, 15);
		label6.Size = size;
		this.Label5.TabIndex = 20;
		this.Label5.Text = "Address";
		System.Windows.Forms.TextBox textBox5 = this.txtAddress;
		location = new System.Drawing.Point(413, 25);
		textBox5.Location = location;
		this.txtAddress.MaxLength = 500;
		this.txtAddress.Multiline = true;
		this.txtAddress.Name = "txtAddress";
		System.Windows.Forms.TextBox textBox6 = this.txtAddress;
		size = new System.Drawing.Size(162, 106);
		textBox6.Size = size;
		this.txtAddress.TabIndex = 13;
		this.txtAddress.Tag = "IsRequired";
		System.Windows.Forms.Label label7 = this.Label4;
		location = new System.Drawing.Point(21, 89);
		label7.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label8 = this.Label4;
		size = new System.Drawing.Size(100, 15);
		label8.Size = size;
		this.Label4.TabIndex = 18;
		this.Label4.Text = "Mobile #";
		System.Windows.Forms.TextBox textBox7 = this.txtMobileNo;
		location = new System.Drawing.Point(132, 85);
		textBox7.Location = location;
		this.txtMobileNo.MaxLength = 50;
		this.txtMobileNo.Name = "txtMobileNo";
		System.Windows.Forms.TextBox textBox8 = this.txtMobileNo;
		size = new System.Drawing.Size(120, 20);
		textBox8.Size = size;
		this.txtMobileNo.TabIndex = 10;
		this.txtMobileNo.Tag = "IsRequired";
		System.Windows.Forms.Label label9 = this.Label3;
		location = new System.Drawing.Point(21, 60);
		label9.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label10 = this.Label3;
		size = new System.Drawing.Size(100, 15);
		label10.Size = size;
		this.Label3.TabIndex = 16;
		this.Label3.Text = "Contact Person";
		System.Windows.Forms.TextBox textBox9 = this.txtContactPerson;
		location = new System.Drawing.Point(132, 57);
		textBox9.Location = location;
		this.txtContactPerson.MaxLength = 50;
		this.txtContactPerson.Name = "txtContactPerson";
		System.Windows.Forms.TextBox textBox10 = this.txtContactPerson;
		size = new System.Drawing.Size(120, 20);
		textBox10.Size = size;
		this.txtContactPerson.TabIndex = 9;
		this.txtContactPerson.Tag = "IsRequired";
		System.Windows.Forms.Label label11 = this.Label2;
		location = new System.Drawing.Point(21, 30);
		label11.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label12 = this.Label2;
		size = new System.Drawing.Size(100, 15);
		label12.Size = size;
		this.Label2.TabIndex = 14;
		this.Label2.Text = "Company Name";
		System.Windows.Forms.TextBox textBox11 = this.txtCompanyName;
		location = new System.Drawing.Point(132, 28);
		textBox11.Location = location;
		this.txtCompanyName.MaxLength = 50;
		this.txtCompanyName.Name = "txtCompanyName";
		System.Windows.Forms.TextBox textBox12 = this.txtCompanyName;
		size = new System.Drawing.Size(120, 20);
		textBox12.Size = size;
		this.txtCompanyName.TabIndex = 8;
		this.txtCompanyName.Tag = "IsRequired";
		System.Windows.Forms.Button button = this.btnExit;
		location = new System.Drawing.Point(965, 0);
		button.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button2 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button2.Size = size;
		this.btnExit.TabIndex = 9;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button3 = this.btnCancel;
		location = new System.Drawing.Point(565, 0);
		button3.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button4 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button4.Size = size;
		this.btnCancel.TabIndex = 8;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button5 = this.btnDelete;
		location = new System.Drawing.Point(511, 0);
		button5.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button6 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button6.Size = size;
		this.btnDelete.TabIndex = 7;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button7 = this.btnUpdate;
		location = new System.Drawing.Point(457, 0);
		button7.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button8 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button8.Size = size;
		this.btnUpdate.TabIndex = 6;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button9 = this.btnSave;
		location = new System.Drawing.Point(403, 0);
		button9.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button10 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button10.Size = size;
		this.btnSave.TabIndex = 5;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button11 = this.btnNew;
		location = new System.Drawing.Point(349, 0);
		button11.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button12 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button12.Size = size;
		this.btnNew.TabIndex = 4;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button13 = this.btnLast;
		location = new System.Drawing.Point(174, 0);
		button13.Location = location;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button14 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button14.Size = size;
		this.btnLast.TabIndex = 3;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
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
		System.Windows.Forms.Button button17 = this.btnPrevious;
		location = new System.Drawing.Point(66, 0);
		button17.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button18 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button18.Size = size;
		this.btnPrevious.TabIndex = 1;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button19 = this.btnFirst;
		location = new System.Drawing.Point(12, 0);
		button19.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button20 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button20.Size = size;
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
		margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		size = new System.Drawing.Size(1030, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 4;
		System.Windows.Forms.Label label13 = this.lblName;
		location = new System.Drawing.Point(25, 23);
		label13.Location = location;
		this.lblName.Name = "lblName";
		System.Windows.Forms.Label label14 = this.lblName;
		size = new System.Drawing.Size(87, 15);
		label14.Size = size;
		this.lblName.TabIndex = 0;
		this.lblName.Text = "Dept. Name";
		System.Windows.Forms.TextBox textBox13 = this.txtDeptName;
		location = new System.Drawing.Point(125, 18);
		textBox13.Location = location;
		this.txtDeptName.MaxLength = 200;
		this.txtDeptName.Name = "txtDeptName";
		System.Windows.Forms.TextBox textBox14 = this.txtDeptName;
		size = new System.Drawing.Size(162, 20);
		textBox14.Size = size;
		this.txtDeptName.TabIndex = 2;
		this.txtDeptName.Tag = "IsRequired";
		System.Windows.Forms.TextBox textBox15 = this.txtDeptCode;
		location = new System.Drawing.Point(125, 43);
		textBox15.Location = location;
		this.txtDeptCode.MaxLength = 50;
		this.txtDeptCode.Name = "txtDeptCode";
		System.Windows.Forms.TextBox textBox16 = this.txtDeptCode;
		size = new System.Drawing.Size(162, 20);
		textBox16.Size = size;
		this.txtDeptCode.TabIndex = 3;
		this.txtDeptCode.Tag = "IsRequired";
		System.Windows.Forms.TextBox textBox17 = this.txtSortOrder;
		location = new System.Drawing.Point(125, 102);
		textBox17.Location = location;
		this.txtSortOrder.MaxLength = 5;
		this.txtSortOrder.Name = "txtSortOrder";
		System.Windows.Forms.TextBox textBox18 = this.txtSortOrder;
		size = new System.Drawing.Size(162, 20);
		textBox18.Size = size;
		this.txtSortOrder.TabIndex = 5;
		this.txtSortOrder.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.TextBox textBox19 = this.txtComments;
		location = new System.Drawing.Point(103, 29);
		textBox19.Location = location;
		this.txtComments.MaxLength = 500;
		this.txtComments.Multiline = true;
		this.txtComments.Name = "txtComments";
		System.Windows.Forms.TextBox textBox20 = this.txtComments;
		size = new System.Drawing.Size(162, 55);
		textBox20.Size = size;
		this.txtComments.TabIndex = 7;
		System.Windows.Forms.Label label15 = this.lblCode;
		location = new System.Drawing.Point(25, 47);
		label15.Location = location;
		this.lblCode.Name = "lblCode";
		System.Windows.Forms.Label label16 = this.lblCode;
		size = new System.Drawing.Size(87, 15);
		label16.Size = size;
		this.lblCode.TabIndex = 6;
		this.lblCode.Text = "Dept. Code";
		System.Windows.Forms.Label label17 = this.lblSortOrder;
		location = new System.Drawing.Point(25, 101);
		label17.Location = location;
		this.lblSortOrder.Name = "lblSortOrder";
		System.Windows.Forms.Label label18 = this.lblSortOrder;
		size = new System.Drawing.Size(87, 15);
		label18.Size = size;
		this.lblSortOrder.TabIndex = 7;
		this.lblSortOrder.Text = "Sort Order";
		System.Windows.Forms.Label label19 = this.lblComments;
		location = new System.Drawing.Point(3, 26);
		label19.Location = location;
		this.lblComments.Name = "lblComments";
		System.Windows.Forms.Label label20 = this.lblComments;
		size = new System.Drawing.Size(94, 15);
		label20.Size = size;
		this.lblComments.TabIndex = 8;
		this.lblComments.Text = "Comments";
		System.Windows.Forms.Label label21 = this.Label1;
		location = new System.Drawing.Point(25, 73);
		label21.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label22 = this.Label1;
		size = new System.Drawing.Size(87, 15);
		label22.Size = size;
		this.Label1.TabIndex = 10;
		this.Label1.Text = "Dept. Type";
		this.cmbDeptType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbDeptType.FormattingEnabled = true;
		this.cmbDeptType.Items.AddRange(new object[2] { "Internal", "External" });
		System.Windows.Forms.ComboBox comboBox = this.cmbDeptType;
		location = new System.Drawing.Point(125, 72);
		comboBox.Location = location;
		this.cmbDeptType.Name = "cmbDeptType";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbDeptType;
		size = new System.Drawing.Size(162, 21);
		comboBox2.Size = size;
		this.cmbDeptType.TabIndex = 4;
		System.Windows.Forms.TextBox textBox21 = this.txtMIVariance;
		location = new System.Drawing.Point(103, 3);
		textBox21.Location = location;
		this.txtMIVariance.MaxLength = 5;
		this.txtMIVariance.Name = "txtMIVariance";
		System.Windows.Forms.TextBox textBox22 = this.txtMIVariance;
		size = new System.Drawing.Size(162, 20);
		textBox22.Size = size;
		this.txtMIVariance.TabIndex = 6;
		this.txtMIVariance.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.Label label23 = this.lblMiVariance;
		location = new System.Drawing.Point(3, 0);
		label23.Location = location;
		this.lblMiVariance.Name = "lblMiVariance";
		System.Windows.Forms.Label label24 = this.lblMiVariance;
		size = new System.Drawing.Size(94, 15);
		label24.Size = size;
		this.lblMiVariance.TabIndex = 14;
		this.lblMiVariance.Text = "MI Variance %";
		this.FlowLayoutPanel1.Controls.Add(this.lblMiVariance);
		this.FlowLayoutPanel1.Controls.Add(this.txtMIVariance);
		this.FlowLayoutPanel1.Controls.Add(this.lblComments);
		this.FlowLayoutPanel1.Controls.Add(this.txtComments);
		System.Windows.Forms.FlowLayoutPanel flowLayoutPanel = this.FlowLayoutPanel1;
		location = new System.Drawing.Point(22, 128);
		flowLayoutPanel.Location = location;
		this.FlowLayoutPanel1.Name = "FlowLayoutPanel1";
		System.Windows.Forms.FlowLayoutPanel flowLayoutPanel2 = this.FlowLayoutPanel1;
		size = new System.Drawing.Size(284, 90);
		flowLayoutPanel2.Size = size;
		this.FlowLayoutPanel1.TabIndex = 13;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(4, 10);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(998, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 3;
		this.UiCtrlGridBar1.TabStop = false;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		size = new System.Drawing.Size(1020, 742);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabProductionDept);
		this.KeyPreview = true;
		this.Name = "frmDefProductionDepts";
		this.Text = "Production Departments";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.TabProductionDept.ResumeLayout(false);
		this.TabPgProductionDept.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.grpDeptDetails.ResumeLayout(false);
		this.grpDeptDetails.PerformLayout();
		this.Panel1.ResumeLayout(false);
		this.FlowLayoutPanel1.ResumeLayout(false);
		this.FlowLayoutPanel1.PerformLayout();
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			grdAllRecords.RootTable.Columns[0].FormatString = "";
			grdAllRecords.RootTable.Columns[0].Visible = false;
			grdAllRecords.RootTable.Columns[7].Visible = false;
			grdAllRecords.RootTable.Columns[14].Visible = false;
			grdAllRecords.RootTable.Columns[17].Visible = false;
			grdAllRecords.RootTable.Columns[5].Visible = txtMIVariance.Visible;
			grdAllRecords.RootTable.Columns[4].Width = 70;
			grdAllRecords.RootTable.Columns[4].FormatString = "";
			grdAllRecords.RootTable.Columns[5].Width = 70;
			grdAllRecords.RootTable.Columns[5].FormatString = "";
			grdAllRecords.TotalRowFormatStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
			grdAllRecords.TotalRow = InheritableBoolean.False;
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdAllRecords", grdAllRecords);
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

	public void ApplySecurity(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
		try
		{
			txtDeptName.Enabled = true;
			txtDeptCode.Enabled = true;
			cmbDeptType.Enabled = true;
			txtSortOrder.Enabled = true;
			txtMIVariance.Enabled = true;
			txtComments.Enabled = true;
			txtCompanyName.Enabled = true;
			txtContactPerson.Enabled = true;
			txtMobileNo.Enabled = true;
			txtOfficeNo.Enabled = true;
			txtEmailId.Enabled = true;
			txtAddress.Enabled = true;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Disabled.ToString(), TextCompare: false) == 0)
			{
				txtDeptName.Text = string.Empty;
				txtDeptCode.Text = string.Empty;
				cmbDeptType.SelectedIndex = 0;
				txtSortOrder.Text = Conversions.ToString(0);
				txtMIVariance.Text = Conversions.ToString(0);
				txtComments.Text = string.Empty;
				txtCompanyName.Text = string.Empty;
				txtContactPerson.Text = string.Empty;
				txtMobileNo.Text = string.Empty;
				txtOfficeNo.Text = string.Empty;
				txtEmailId.Text = string.Empty;
				txtAddress.Text = string.Empty;
				txtDeptName.Enabled = false;
				txtDeptCode.Enabled = false;
				cmbDeptType.Enabled = false;
				txtSortOrder.Enabled = false;
				txtMIVariance.Enabled = false;
				txtComments.Enabled = false;
				txtCompanyName.Enabled = false;
				txtContactPerson.Enabled = false;
				txtMobileNo.Enabled = false;
				txtOfficeNo.Enabled = false;
				txtEmailId.Enabled = false;
				txtAddress.Enabled = false;
				btnNew.Enabled = false;
				btnSave.Enabled = false;
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
				btnCancel.Enabled = false;
				SetNavigationButtons(global::Utility.Utility.EnumDataMode.Disabled);
				grdAllRecords.Enabled = true;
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
			}
			if (mobjControlList["btnExport"] == null)
			{
				UiCtrlGridBar1.btnExport.Enabled = false;
				UiCtrlGridBar1.btnCSV.Enabled = false;
			}
			UiCtrlGridBar1.btnGridReSize.Enabled = true;
			if (mobjControlList["btnPrint"] == null)
			{
				UiCtrlGridBar1.btnPrint.Enabled = false;
			}
			if (!Conversions.ToBoolean(Configuration.GetProductionConfigurationValue("MaterialIssueVariance")) | (mobjControlList["MIVariance"] == null))
			{
				txtMIVariance.Visible = false;
				lblMiVariance.Visible = false;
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
					if (dialogResult == DialogResult.Yes && new DepartmentsDAL().Deleted(mobjModel))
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
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex2.Message, global::Utility.Utility.gstrMsgDependentRecordExist, TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgDependentRecord"));
				}
				else
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
				}
				ProjectData.ClearProjectError();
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
			mobjModel = new Department();
			Department department = mobjModel;
			department.DeptId = intPkId;
			department.DeptName = txtDeptName.Text.Trim();
			department.DeptCode = txtDeptCode.Text.Trim();
			department.DeptType = cmbDeptType.Text;
			department.SortOrder = Conversions.ToInteger(txtSortOrder.Text.Trim());
			department.MIVariance = Conversions.ToDouble(txtMIVariance.Text.Trim());
			department.Comments = txtComments.Text.Trim();
			department.IsReadonly = false;
			department.CompanyName = txtCompanyName.Text.Trim();
			department.ContactPerson = txtContactPerson.Text.Trim();
			department.MobileNo = txtMobileNo.Text.Trim();
			department.OfficeNo = txtOfficeNo.Text.Trim();
			department.EmailId = txtEmailId.Text.Trim();
			department.CompanyAddress = txtAddress.Text.Trim();
			department.EnteredUserId = ModUtlVariables.gObjUserInfo.UserID;
			department.EnteredDate = CBOCollectionDAL.GetServerDateTime();
			department.EditedUserId = ModUtlVariables.gObjUserInfo.UserID;
			department.EditedDate = CBOCollectionDAL.GetServerDateTime();
			department = null;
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

	public void GetAllRecords(string Condition = "")
	{
		try
		{
			DataTable all = new DepartmentsDAL().GetAll();
			grdAllRecords.DataSource = all;
			grdAllRecords.RetrieveStructure();
			ApplyGridSettings();
			if (grdAllRecords.RecordCount == 0)
			{
				grdAllRecords_SelectionChanged(null, null);
			}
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
		try
		{
			if ((Mode == global::Utility.Utility.EnumDataMode.New) | (Mode == global::Utility.Utility.EnumDataMode.Edit))
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtDeptName.Text.Trim(), string.Empty, TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgNameRequired"));
					txtDeptName.Focus();
					return false;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtDeptCode.Text.Trim(), string.Empty, TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgCodeRequired"));
					txtDeptCode.Focus();
					return false;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtSortOrder.Text.Trim(), string.Empty, TextCompare: false) == 0)
				{
					txtSortOrder.Text = Conversions.ToString(0);
				}
				else
				{
					if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtSortOrder.Text.Trim(), string.Empty, TextCompare: false) != 0) & !Versioned.IsNumeric(txtSortOrder.Text.Trim()))
					{
						ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgWrongInput"));
						txtSortOrder.Focus();
						return false;
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtMIVariance.Text.Trim(), string.Empty, TextCompare: false) == 0)
					{
						txtMIVariance.Text = Conversions.ToString(0);
					}
					else
					{
						if ((txtMIVariance.Visible && ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtMIVariance.Text.Trim(), string.Empty, TextCompare: false) != 0) & !Versioned.IsNumeric(txtMIVariance.Text.Trim()))) ? true : false)
						{
							ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgWrongInput"));
							txtMIVariance.Focus();
							return false;
						}
						if (cmbDeptType.SelectedIndex == 1)
						{
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtCompanyName.Text.Trim(), string.Empty, TextCompare: false) == 0)
							{
								ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValueRequired"));
								txtCompanyName.Focus();
								return false;
							}
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtContactPerson.Text.Trim(), string.Empty, TextCompare: false) == 0)
							{
								ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValueRequired"));
								txtContactPerson.Focus();
								return false;
							}
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtMobileNo.Text.Trim(), string.Empty, TextCompare: false) == 0)
							{
								ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValueRequired"));
								txtMobileNo.Focus();
								return false;
							}
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtOfficeNo.Text.Trim(), string.Empty, TextCompare: false) == 0)
							{
								ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValueRequired"));
								txtOfficeNo.Focus();
								return false;
							}
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtEmailId.Text.Trim(), string.Empty, TextCompare: false) == 0)
							{
								ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValueRequired"));
								txtEmailId.Focus();
								return false;
							}
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtAddress.Text.Trim(), string.Empty, TextCompare: false) == 0)
							{
								ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValueRequired"));
								txtAddress.Focus();
								return false;
							}
						}
					}
				}
			}
			FillModel();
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

	public void ReSetControls(string Condition = "")
	{
		try
		{
			intPkId = 0;
			txtDeptName.Text = string.Empty;
			txtDeptCode.Text = string.Empty;
			cmbDeptType.SelectedIndex = 0;
			txtSortOrder.Text = Conversions.ToString(0);
			txtMIVariance.Text = Conversions.ToString(0);
			txtComments.Text = string.Empty;
			txtCompanyName.Text = string.Empty;
			txtContactPerson.Text = string.Empty;
			txtMobileNo.Text = string.Empty;
			txtOfficeNo.Text = string.Empty;
			txtEmailId.Text = string.Empty;
			txtAddress.Text = string.Empty;
			txtDeptName.Focus();
			ApplySecurity(global::Utility.Utility.EnumDataMode.New);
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
		try
		{
			if (IsValidate(global::Utility.Utility.EnumDataMode.New))
			{
				DialogResult dialogResult = DialogResult.Yes;
				if (ModUtlVariables.gblnShowSaveConfirmationMessages)
				{
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgSave"), MessageBoxDefaultButton.Button1);
				}
				if (dialogResult == DialogResult.Yes && new DepartmentsDAL().Add(mobjModel))
				{
					GetAllRecords();
					ReSetControls();
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			if (ex2.Message.Contains("IX_tblmmDefDepartmentDeptName"))
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgDuplicateName"));
				txtDeptName.Focus();
			}
			else if (ex2.Message.Contains("IX_tblmmDefDepartmentDeptCode"))
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgDuplicateCode"));
				txtDeptCode.Focus();
			}
			else
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex2.Message, ex2.Message, TextCompare: false) != 0)
				{
					throw ex2;
				}
				ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
				txtDeptName.Focus();
			}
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
			case global::Utility.Utility.EnumDataMode.Disabled:
				btnFirst.Enabled = false;
				btnPrevious.Enabled = false;
				btnNext.Enabled = false;
				btnLast.Enabled = false;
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

	public bool Update1(string Condition = "")
	{
		checked
		{
			try
			{
				if (IsValidate(global::Utility.Utility.EnumDataMode.Edit))
				{
					DialogResult dialogResult = DialogResult.Yes;
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgUpdate"), MessageBoxDefaultButton.Button1);
					if (dialogResult == DialogResult.Yes && new DepartmentsDAL().Update(mobjModel))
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
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecords.GetRow(num2).Cells[0].Value, mobjModel.DeptId, TextCompare: false))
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
				if (ex2.Message.Contains("IX_tblmmDefDepartmentDeptName"))
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgDuplicateName"));
					txtDeptName.Focus();
				}
				else if (ex2.Message.Contains("IX_tblmmDefDepartmentDeptCode"))
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgDuplicateCode"));
					txtDeptCode.Focus();
				}
				else
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex2.Message, ex2.Message, TextCompare: false) != 0)
					{
						throw ex2;
					}
					ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
					txtDeptName.Focus();
				}
				ProjectData.ClearProjectError();
			}
			bool result = default(bool);
			return result;
		}
	}

	bool IGeneral.Update(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Update1
		return this.Update1(Condition);
	}

	private void btnNew_Click(object sender, EventArgs e)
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
				Update1();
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

	private void cmbDeptType_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (cmbDeptType.SelectedIndex == 0)
			{
				grpDeptDetails.Visible = false;
				txtCompanyName.Text = string.Empty;
				txtContactPerson.Text = string.Empty;
				txtMobileNo.Text = string.Empty;
				txtOfficeNo.Text = string.Empty;
				txtEmailId.Text = string.Empty;
				txtAddress.Text = string.Empty;
			}
			else
			{
				grpDeptDetails.Visible = true;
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

	private void frmDefProductionDepts_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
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

	private void grdAllRecords_SelectionChanged(object sender, EventArgs e)
	{
		try
		{
			if (((DataTable)grdAllRecords.DataSource).Rows.Count == 0)
			{
				ReSetControls();
			}
			else
			{
				if (grdAllRecords.GetRow() == null)
				{
					return;
				}
				if (grdAllRecords.GetRow().RowType == RowType.TotalRow)
				{
					grdAllRecords.Row = checked(grdAllRecords.Row - 1);
				}
				else if (grdAllRecords.GetRow().RowType != RowType.FilterRow)
				{
					intPkId = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(0).ToString()), 0, Convert.ToInt32(grdAllRecords.GetValue(0).ToString())));
					txtDeptName.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(1).ToString()), " ", grdAllRecords.GetValue(1).ToString()));
					txtDeptCode.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(2).ToString()), " ", grdAllRecords.GetValue(2).ToString()));
					txtSortOrder.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(4).ToString()), 0, Convert.ToInt32(Conversion.Val(grdAllRecords.GetValue(4).ToString()))));
					txtMIVariance.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(5).ToString()), 0, Convert.ToDouble(Conversion.Val(grdAllRecords.GetValue(5).ToString()))));
					txtComments.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(6).ToString()), " ", grdAllRecords.GetValue(6).ToString()));
					cmbDeptType.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(3).ToString()), " ", grdAllRecords.GetValue(3).ToString()));
					txtCompanyName.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(8).ToString()), " ", grdAllRecords.GetValue(8).ToString()));
					txtContactPerson.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(9).ToString()), " ", grdAllRecords.GetValue(9).ToString()));
					txtMobileNo.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(10).ToString()), " ", grdAllRecords.GetValue(10).ToString()));
					txtOfficeNo.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(11).ToString()), " ", grdAllRecords.GetValue(11).ToString()));
					txtEmailId.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(12).ToString()), " ", grdAllRecords.GetValue(12).ToString()));
					txtAddress.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(13).ToString()), " ", grdAllRecords.GetValue(13).ToString()));
					txtMIVariance.Text = Strings.Format(Math.Round(Convert.ToDouble(txtMIVariance.Text), intValueRound), Conversions.ToString(Interaction.IIf(intValueRound == 0, "###,###,##0", "###,###,##0." + new string('0', intValueRound))));
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.UCase("" + grdAllRecords.GetValue(7).ToString()), "READONLY", TextCompare: false) == 0, true, false), true, TextCompare: false))
					{
						ApplySecurity(global::Utility.Utility.EnumDataMode.ReadOnly);
					}
					else
					{
						ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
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
	}

	private void frmDefProductionDepts_Activated(object sender, EventArgs e)
	{
		grdAllRecords.SelectionChanged += grdAllRecords_SelectionChanged;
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

	private void frmDefProductionDepts_KeyDown(object sender, KeyEventArgs e)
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
					Update1();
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

	protected virtual void Finalize()
	{
	}
}
