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
public class frmDefDoctors : Form, IGeneral
{
	private enum EnumGridAllRecords
	{
		DoctorID,
		Salutation,
		FirstName,
		LastName,
		Specialization,
		Education,
		Mobile1,
		Mobile2,
		Landline,
		Description,
		EnteredDate,
		EnteredBy,
		EnteredUser,
		EditedDate,
		EditedBy,
		EditedUser
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("btnDelete")]
	private Button _btnDelete;

	[AccessedThroughProperty("btnUpdate")]
	private Button _btnUpdate;

	[AccessedThroughProperty("btnSave")]
	private Button _btnSave;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("lblSalutation")]
	private Label _lblSalutation;

	[AccessedThroughProperty("btnCancel")]
	private Button _btnCancel;

	[AccessedThroughProperty("btnFirst")]
	private Button _btnFirst;

	[AccessedThroughProperty("btnPrevious")]
	private Button _btnPrevious;

	[AccessedThroughProperty("btnNext")]
	private Button _btnNext;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("btnLast")]
	private Button _btnLast;

	[AccessedThroughProperty("btnNew")]
	private Button _btnNew;

	[AccessedThroughProperty("txtSalutation")]
	private TextBox _txtSalutation;

	[AccessedThroughProperty("TabpgDoctors")]
	private TabPage _TabpgDoctors;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("lblFirstName")]
	private Label _lblFirstName;

	[AccessedThroughProperty("txtFirstName")]
	private TextBox _txtFirstName;

	[AccessedThroughProperty("TabDoctors")]
	private TabControl _TabDoctors;

	[AccessedThroughProperty("UiCtrlGridBar2")]
	private uiCtrlGridBar _UiCtrlGridBar2;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("lblDescription")]
	private Label _lblDescription;

	[AccessedThroughProperty("txtDescription")]
	private TextBox _txtDescription;

	[AccessedThroughProperty("lblLandline")]
	private Label _lblLandline;

	[AccessedThroughProperty("txtLandline")]
	private TextBox _txtLandline;

	[AccessedThroughProperty("txtMobile2")]
	private TextBox _txtMobile2;

	[AccessedThroughProperty("lblMobile2")]
	private Label _lblMobile2;

	[AccessedThroughProperty("lblMobile1")]
	private Label _lblMobile1;

	[AccessedThroughProperty("txtMobile1")]
	private TextBox _txtMobile1;

	[AccessedThroughProperty("txtEducation")]
	private TextBox _txtEducation;

	[AccessedThroughProperty("lblEducation")]
	private Label _lblEducation;

	[AccessedThroughProperty("lblSpecialization")]
	private Label _lblSpecialization;

	[AccessedThroughProperty("txtSpecialization")]
	private TextBox _txtSpecialization;

	[AccessedThroughProperty("txtLastName")]
	private TextBox _txtLastName;

	[AccessedThroughProperty("lblLastName")]
	private Label _lblLastName;

	private NameValueCollection mobjControlList;

	private Doctors mobjModel;

	private int intPkId;

	private string ds;

	public DataTable dt;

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

	internal virtual Label lblSalutation
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblSalutation;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblSalutation = value;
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

	internal virtual TextBox txtSalutation
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSalutation;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtSalutation = value;
		}
	}

	internal virtual TabPage TabpgDoctors
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabpgDoctors;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabpgDoctors = value;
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

	internal virtual Label lblFirstName
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblFirstName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblFirstName = value;
		}
	}

	internal virtual TextBox txtFirstName
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtFirstName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtFirstName = value;
		}
	}

	internal virtual TabControl TabDoctors
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabDoctors;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabDoctors = value;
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

	internal virtual Label lblDescription
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblDescription;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblDescription = value;
		}
	}

	internal virtual TextBox txtDescription
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtDescription;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtDescription = value;
		}
	}

	internal virtual Label lblLandline
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblLandline;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblLandline = value;
		}
	}

	internal virtual TextBox txtLandline
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtLandline;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyPressEventHandler value2 = txtMobile1_KeyPress;
			if (_txtLandline != null)
			{
				_txtLandline.KeyPress -= value2;
			}
			_txtLandline = value;
			if (_txtLandline != null)
			{
				_txtLandline.KeyPress += value2;
			}
		}
	}

	internal virtual TextBox txtMobile2
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtMobile2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyPressEventHandler value2 = txtMobile1_KeyPress;
			if (_txtMobile2 != null)
			{
				_txtMobile2.KeyPress -= value2;
			}
			_txtMobile2 = value;
			if (_txtMobile2 != null)
			{
				_txtMobile2.KeyPress += value2;
			}
		}
	}

	internal virtual Label lblMobile2
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblMobile2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblMobile2 = value;
		}
	}

	internal virtual Label lblMobile1
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblMobile1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblMobile1 = value;
		}
	}

	internal virtual TextBox txtMobile1
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtMobile1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyPressEventHandler value2 = txtMobile1_KeyPress;
			if (_txtMobile1 != null)
			{
				_txtMobile1.KeyPress -= value2;
			}
			_txtMobile1 = value;
			if (_txtMobile1 != null)
			{
				_txtMobile1.KeyPress += value2;
			}
		}
	}

	internal virtual TextBox txtEducation
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtEducation;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtEducation = value;
		}
	}

	internal virtual Label lblEducation
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblEducation;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblEducation = value;
		}
	}

	internal virtual Label lblSpecialization
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblSpecialization;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblSpecialization = value;
		}
	}

	internal virtual TextBox txtSpecialization
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSpecialization;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtSpecialization = value;
		}
	}

	internal virtual TextBox txtLastName
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtLastName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtLastName = value;
		}
	}

	internal virtual Label lblLastName
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblLastName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblLastName = value;
		}
	}

	[DebuggerNonUserCode]
	public frmDefDoctors()
	{
		base.KeyDown += frmDefDoctors_KeyDown;
		base.Leave += frmDefDoctors_Leave;
		base.Load += frmDefDoctors_Load;
		base.InputLanguageChanging += frmDefDoctors_InputLanguageChanging;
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
		this.btnDelete = new System.Windows.Forms.Button();
		this.btnUpdate = new System.Windows.Forms.Button();
		this.btnSave = new System.Windows.Forms.Button();
		this.btnExit = new System.Windows.Forms.Button();
		this.lblSalutation = new System.Windows.Forms.Label();
		this.btnCancel = new System.Windows.Forms.Button();
		this.btnFirst = new System.Windows.Forms.Button();
		this.btnPrevious = new System.Windows.Forms.Button();
		this.btnNext = new System.Windows.Forms.Button();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.btnLast = new System.Windows.Forms.Button();
		this.btnNew = new System.Windows.Forms.Button();
		this.txtSalutation = new System.Windows.Forms.TextBox();
		this.TabpgDoctors = new System.Windows.Forms.TabPage();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.UiCtrlGridBar2 = new Candela.uiCtrlGridBar();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.lblLandline = new System.Windows.Forms.Label();
		this.txtLandline = new System.Windows.Forms.TextBox();
		this.txtMobile2 = new System.Windows.Forms.TextBox();
		this.lblMobile2 = new System.Windows.Forms.Label();
		this.lblMobile1 = new System.Windows.Forms.Label();
		this.txtMobile1 = new System.Windows.Forms.TextBox();
		this.txtEducation = new System.Windows.Forms.TextBox();
		this.lblEducation = new System.Windows.Forms.Label();
		this.lblSpecialization = new System.Windows.Forms.Label();
		this.txtSpecialization = new System.Windows.Forms.TextBox();
		this.txtLastName = new System.Windows.Forms.TextBox();
		this.lblLastName = new System.Windows.Forms.Label();
		this.lblFirstName = new System.Windows.Forms.Label();
		this.lblDescription = new System.Windows.Forms.Label();
		this.txtFirstName = new System.Windows.Forms.TextBox();
		this.txtDescription = new System.Windows.Forms.TextBox();
		this.TabDoctors = new System.Windows.Forms.TabControl();
		this.Panel1.SuspendLayout();
		this.TabpgDoctors.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.GroupBox1.SuspendLayout();
		this.TabDoctors.SuspendLayout();
		this.SuspendLayout();
		System.Windows.Forms.Button button = this.btnDelete;
		System.Drawing.Point location = new System.Drawing.Point(511, 0);
		button.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button2 = this.btnDelete;
		System.Drawing.Size size = new System.Drawing.Size(48, 48);
		button2.Size = size;
		this.btnDelete.TabIndex = 14;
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
		this.btnUpdate.TabIndex = 13;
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
		this.btnSave.TabIndex = 12;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button7 = this.btnExit;
		location = new System.Drawing.Point(965, 0);
		button7.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button8 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button8.Size = size;
		this.btnExit.TabIndex = 16;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		System.Windows.Forms.Label label = this.lblSalutation;
		location = new System.Drawing.Point(26, 19);
		label.Location = location;
		this.lblSalutation.Name = "lblSalutation";
		System.Windows.Forms.Label label2 = this.lblSalutation;
		size = new System.Drawing.Size(95, 15);
		label2.Size = size;
		this.lblSalutation.TabIndex = 0;
		this.lblSalutation.Text = "Salutation";
		System.Windows.Forms.Button button9 = this.btnCancel;
		location = new System.Drawing.Point(565, 0);
		button9.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button10 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button10.Size = size;
		this.btnCancel.TabIndex = 15;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button11 = this.btnFirst;
		location = new System.Drawing.Point(12, 0);
		button11.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button12 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button12.Size = size;
		this.btnFirst.TabIndex = 0;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button13 = this.btnPrevious;
		location = new System.Drawing.Point(66, 0);
		button13.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button14 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button14.Size = size;
		this.btnPrevious.TabIndex = 1;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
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
		size = new System.Drawing.Size(1024, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 6;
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
		this.btnNew.TabIndex = 10;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox = this.txtSalutation;
		location = new System.Drawing.Point(125, 17);
		textBox.Location = location;
		this.txtSalutation.MaxLength = 15;
		this.txtSalutation.Name = "txtSalutation";
		System.Windows.Forms.TextBox textBox2 = this.txtSalutation;
		size = new System.Drawing.Size(231, 20);
		textBox2.Size = size;
		this.txtSalutation.TabIndex = 0;
		this.txtSalutation.Tag = "";
		this.TabpgDoctors.Controls.Add(this.GroupBox2);
		this.TabpgDoctors.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabpgDoctors = this.TabpgDoctors;
		location = new System.Drawing.Point(4, 22);
		tabpgDoctors.Location = location;
		System.Windows.Forms.TabPage tabpgDoctors2 = this.TabpgDoctors;
		margin = new System.Windows.Forms.Padding(0);
		tabpgDoctors2.Margin = margin;
		this.TabpgDoctors.Name = "TabpgDoctors";
		System.Windows.Forms.TabPage tabpgDoctors3 = this.TabpgDoctors;
		size = new System.Drawing.Size(1020, 535);
		tabpgDoctors3.Size = size;
		this.TabpgDoctors.TabIndex = 0;
		this.TabpgDoctors.Text = "Doctors";
		this.TabpgDoctors.UseVisualStyleBackColor = true;
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar2);
		this.GroupBox2.Controls.Add(this.grdAllRecords);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox2;
		location = new System.Drawing.Point(9, 243);
		groupBox.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox2;
		size = new System.Drawing.Size(996, 287);
		groupBox2.Size = size;
		this.GroupBox2.TabIndex = 9;
		this.GroupBox2.TabStop = false;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar2;
		location = new System.Drawing.Point(6, 9);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar2.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar2.Name = "UiCtrlGridBar2";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar2;
		size = new System.Drawing.Size(983, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar2.TabIndex = 0;
		this.UiCtrlGridBar2.TabStop = false;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.EmptyRows = true;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(3, 40);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(986, 242);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 0;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TabStop = false;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.GroupBox1.Controls.Add(this.lblLandline);
		this.GroupBox1.Controls.Add(this.txtLandline);
		this.GroupBox1.Controls.Add(this.txtMobile2);
		this.GroupBox1.Controls.Add(this.lblMobile2);
		this.GroupBox1.Controls.Add(this.lblMobile1);
		this.GroupBox1.Controls.Add(this.txtMobile1);
		this.GroupBox1.Controls.Add(this.txtEducation);
		this.GroupBox1.Controls.Add(this.lblEducation);
		this.GroupBox1.Controls.Add(this.lblSpecialization);
		this.GroupBox1.Controls.Add(this.txtSpecialization);
		this.GroupBox1.Controls.Add(this.txtLastName);
		this.GroupBox1.Controls.Add(this.lblLastName);
		this.GroupBox1.Controls.Add(this.lblFirstName);
		this.GroupBox1.Controls.Add(this.lblDescription);
		this.GroupBox1.Controls.Add(this.txtFirstName);
		this.GroupBox1.Controls.Add(this.txtDescription);
		this.GroupBox1.Controls.Add(this.txtSalutation);
		this.GroupBox1.Controls.Add(this.lblSalutation);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox1;
		location = new System.Drawing.Point(9, 6);
		groupBox3.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox1;
		size = new System.Drawing.Size(996, 234);
		groupBox4.Size = size;
		this.GroupBox1.TabIndex = 0;
		this.GroupBox1.TabStop = false;
		System.Windows.Forms.Label label3 = this.lblLandline;
		location = new System.Drawing.Point(26, 201);
		label3.Location = location;
		this.lblLandline.Name = "lblLandline";
		System.Windows.Forms.Label label4 = this.lblLandline;
		size = new System.Drawing.Size(95, 18);
		label4.Size = size;
		this.lblLandline.TabIndex = 14;
		this.lblLandline.Text = "Landline";
		System.Windows.Forms.TextBox textBox3 = this.txtLandline;
		location = new System.Drawing.Point(125, 199);
		textBox3.Location = location;
		this.txtLandline.MaxLength = 50;
		this.txtLandline.Name = "txtLandline";
		System.Windows.Forms.TextBox textBox4 = this.txtLandline;
		size = new System.Drawing.Size(231, 20);
		textBox4.Size = size;
		this.txtLandline.TabIndex = 8;
		this.txtLandline.Tag = "";
		System.Windows.Forms.TextBox textBox5 = this.txtMobile2;
		location = new System.Drawing.Point(125, 173);
		textBox5.Location = location;
		this.txtMobile2.MaxLength = 50;
		this.txtMobile2.Name = "txtMobile2";
		System.Windows.Forms.TextBox textBox6 = this.txtMobile2;
		size = new System.Drawing.Size(231, 20);
		textBox6.Size = size;
		this.txtMobile2.TabIndex = 7;
		this.txtMobile2.Tag = "";
		System.Windows.Forms.Label label5 = this.lblMobile2;
		location = new System.Drawing.Point(26, 175);
		label5.Location = location;
		this.lblMobile2.Name = "lblMobile2";
		System.Windows.Forms.Label label6 = this.lblMobile2;
		size = new System.Drawing.Size(95, 15);
		label6.Size = size;
		this.lblMobile2.TabIndex = 12;
		this.lblMobile2.Text = "Mobile 2";
		System.Windows.Forms.Label label7 = this.lblMobile1;
		location = new System.Drawing.Point(26, 149);
		label7.Location = location;
		this.lblMobile1.Name = "lblMobile1";
		System.Windows.Forms.Label label8 = this.lblMobile1;
		size = new System.Drawing.Size(95, 18);
		label8.Size = size;
		this.lblMobile1.TabIndex = 10;
		this.lblMobile1.Text = "Mobile 1";
		System.Windows.Forms.TextBox textBox7 = this.txtMobile1;
		location = new System.Drawing.Point(125, 147);
		textBox7.Location = location;
		this.txtMobile1.MaxLength = 50;
		this.txtMobile1.Name = "txtMobile1";
		System.Windows.Forms.TextBox textBox8 = this.txtMobile1;
		size = new System.Drawing.Size(231, 20);
		textBox8.Size = size;
		this.txtMobile1.TabIndex = 6;
		this.txtMobile1.Tag = "";
		System.Windows.Forms.TextBox textBox9 = this.txtEducation;
		location = new System.Drawing.Point(125, 121);
		textBox9.Location = location;
		this.txtEducation.MaxLength = 100;
		this.txtEducation.Name = "txtEducation";
		System.Windows.Forms.TextBox textBox10 = this.txtEducation;
		size = new System.Drawing.Size(231, 20);
		textBox10.Size = size;
		this.txtEducation.TabIndex = 5;
		this.txtEducation.Tag = "";
		System.Windows.Forms.Label label9 = this.lblEducation;
		location = new System.Drawing.Point(26, 123);
		label9.Location = location;
		this.lblEducation.Name = "lblEducation";
		System.Windows.Forms.Label label10 = this.lblEducation;
		size = new System.Drawing.Size(95, 15);
		label10.Size = size;
		this.lblEducation.TabIndex = 8;
		this.lblEducation.Text = "Education";
		System.Windows.Forms.Label label11 = this.lblSpecialization;
		location = new System.Drawing.Point(26, 97);
		label11.Location = location;
		this.lblSpecialization.Name = "lblSpecialization";
		System.Windows.Forms.Label label12 = this.lblSpecialization;
		size = new System.Drawing.Size(95, 18);
		label12.Size = size;
		this.lblSpecialization.TabIndex = 6;
		this.lblSpecialization.Text = "Specialization";
		System.Windows.Forms.TextBox textBox11 = this.txtSpecialization;
		location = new System.Drawing.Point(125, 95);
		textBox11.Location = location;
		this.txtSpecialization.MaxLength = 50;
		this.txtSpecialization.Name = "txtSpecialization";
		System.Windows.Forms.TextBox textBox12 = this.txtSpecialization;
		size = new System.Drawing.Size(231, 20);
		textBox12.Size = size;
		this.txtSpecialization.TabIndex = 3;
		this.txtSpecialization.Tag = "";
		System.Windows.Forms.TextBox textBox13 = this.txtLastName;
		location = new System.Drawing.Point(125, 69);
		textBox13.Location = location;
		this.txtLastName.MaxLength = 50;
		this.txtLastName.Name = "txtLastName";
		System.Windows.Forms.TextBox textBox14 = this.txtLastName;
		size = new System.Drawing.Size(231, 20);
		textBox14.Size = size;
		this.txtLastName.TabIndex = 2;
		this.txtLastName.Tag = "";
		System.Windows.Forms.Label label13 = this.lblLastName;
		location = new System.Drawing.Point(26, 71);
		label13.Location = location;
		this.lblLastName.Name = "lblLastName";
		System.Windows.Forms.Label label14 = this.lblLastName;
		size = new System.Drawing.Size(95, 15);
		label14.Size = size;
		this.lblLastName.TabIndex = 4;
		this.lblLastName.Text = "Last Name";
		System.Windows.Forms.Label label15 = this.lblFirstName;
		location = new System.Drawing.Point(26, 45);
		label15.Location = location;
		this.lblFirstName.Name = "lblFirstName";
		System.Windows.Forms.Label label16 = this.lblFirstName;
		size = new System.Drawing.Size(95, 18);
		label16.Size = size;
		this.lblFirstName.TabIndex = 2;
		this.lblFirstName.Text = "First Name";
		System.Windows.Forms.Label label17 = this.lblDescription;
		location = new System.Drawing.Point(387, 21);
		label17.Location = location;
		this.lblDescription.Name = "lblDescription";
		System.Windows.Forms.Label label18 = this.lblDescription;
		size = new System.Drawing.Size(76, 15);
		label18.Size = size;
		this.lblDescription.TabIndex = 2;
		this.lblDescription.Text = "Description";
		System.Windows.Forms.TextBox textBox15 = this.txtFirstName;
		location = new System.Drawing.Point(125, 43);
		textBox15.Location = location;
		this.txtFirstName.MaxLength = 50;
		this.txtFirstName.Name = "txtFirstName";
		System.Windows.Forms.TextBox textBox16 = this.txtFirstName;
		size = new System.Drawing.Size(231, 20);
		textBox16.Size = size;
		this.txtFirstName.TabIndex = 1;
		this.txtFirstName.Tag = "IsRequired";
		System.Windows.Forms.TextBox textBox17 = this.txtDescription;
		location = new System.Drawing.Point(466, 19);
		textBox17.Location = location;
		this.txtDescription.MaxLength = 250;
		this.txtDescription.Multiline = true;
		this.txtDescription.Name = "txtDescription";
		System.Windows.Forms.TextBox textBox18 = this.txtDescription;
		size = new System.Drawing.Size(231, 122);
		textBox18.Size = size;
		this.txtDescription.TabIndex = 9;
		this.TabDoctors.Controls.Add(this.TabpgDoctors);
		System.Windows.Forms.TabControl tabDoctors = this.TabDoctors;
		location = new System.Drawing.Point(0, -1);
		tabDoctors.Location = location;
		System.Windows.Forms.TabControl tabDoctors2 = this.TabDoctors;
		margin = new System.Windows.Forms.Padding(0);
		tabDoctors2.Margin = margin;
		this.TabDoctors.Name = "TabDoctors";
		System.Windows.Forms.TabControl tabDoctors3 = this.TabDoctors;
		location = new System.Drawing.Point(0, 0);
		tabDoctors3.Padding = location;
		this.TabDoctors.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabDoctors4 = this.TabDoctors;
		size = new System.Drawing.Size(1028, 561);
		tabDoctors4.Size = size;
		this.TabDoctors.TabIndex = 0;
		this.TabDoctors.TabStop = false;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		size = new System.Drawing.Size(1020, 741);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabDoctors);
		this.KeyPreview = true;
		this.Name = "frmDefDoctors";
		this.Text = "Doctors";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.Panel1.ResumeLayout(false);
		this.TabpgDoctors.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.TabDoctors.ResumeLayout(false);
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
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(ex2.Message);
			ProjectData.ClearProjectError();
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
			try
			{
				DataTable all = new DoctorsDAL().GetAll();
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
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw ex4;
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
			grdAllRecords.RootTable.Columns[0].Visible = false;
			grdAllRecords.RootTable.Columns[11].Visible = false;
			grdAllRecords.RootTable.Columns[14].Visible = false;
			grdAllRecords.RootTable.Columns[9].Width = 200;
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
			GetAllRecords();
			intPkId = 0;
			txtSalutation.Text = string.Empty;
			txtFirstName.Text = string.Empty;
			txtLastName.Text = string.Empty;
			txtSpecialization.Text = string.Empty;
			txtEducation.Text = string.Empty;
			txtMobile1.Text = string.Empty;
			txtMobile2.Text = string.Empty;
			txtLandline.Text = string.Empty;
			txtDescription.Text = string.Empty;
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

	public bool IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		try
		{
			if (((Mode == global::Utility.Utility.EnumDataMode.New) | (Mode == global::Utility.Utility.EnumDataMode.Edit)) && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtFirstName.Text.Trim(), string.Empty, TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgNameRequired"));
				txtFirstName.Focus();
				return false;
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

	public void FillModel(string Condition = "")
	{
		try
		{
			mobjModel = new Doctors();
			Doctors doctors = mobjModel;
			doctors.DoctorID = intPkId;
			doctors.Salutation = txtSalutation.Text.Trim();
			doctors.FirstName = txtFirstName.Text.Trim();
			doctors.LastName = txtLastName.Text.Trim();
			doctors.Specialization = txtSpecialization.Text.Trim();
			doctors.Education = txtEducation.Text.Trim();
			doctors.Mobile1 = txtMobile1.Text.Trim();
			doctors.Mobile2 = txtMobile2.Text.Trim();
			doctors.Landline = txtLandline.Text.Trim();
			doctors.Description = txtDescription.Text.Trim();
			doctors.EnteredBy = ModUtlVariables.gObjUserInfo.UserID;
			doctors.EditedBy = ModUtlVariables.gObjUserInfo.UserID;
			doctors.ActivityLog.ShopID = -1;
			doctors.ActivityLog.ScreenTitle = TabpgDoctors.Text;
			doctors.ActivityLog.LogGroup = "Configuration -> Misc";
			doctors.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
			doctors = null;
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
					if (dialogResult == DialogResult.Yes && new DoctorsDAL().Add(mobjModel) != 0)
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
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecords.GetRow(num2).Cells[0].Value, mobjModel.DoctorID, TextCompare: false))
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
				ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
				ProjectData.ClearProjectError();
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
					DialogResult dialogResult = DialogResult.Yes;
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgUpdate"), MessageBoxDefaultButton.Button1);
					if (dialogResult == DialogResult.Yes && new DoctorsDAL().Update(mobjModel))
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
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecords.GetRow(num2).Cells[0].Value, mobjModel.DoctorID, TextCompare: false))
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
					if (dialogResult == DialogResult.Yes && new DoctorsDAL().Deleted(mobjModel))
					{
						int num = grdAllRecords.Row;
						grdAllRecords.SelectionChanged -= grdAllRecords_SelectionChanged;
						GetAllRecords();
						grdAllRecords.SelectionChanged += grdAllRecords_SelectionChanged;
						if (num > grdAllRecords.RowCount - 1)
						{
							num = grdAllRecords.RowCount - 1;
						}
						if (num >= 0)
						{
							grdAllRecords.Row = num;
						}
						grdAllRecords_SelectionChanged(null, null);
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

	private void frmDefDoctors_InputLanguageChanging(object sender, InputLanguageChangingEventArgs e)
	{
		grdAllRecords.SelectionChanged += grdAllRecords_SelectionChanged;
	}

	private void frmDefDoctors_KeyDown(object sender, KeyEventArgs e)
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
			else if ((e.KeyCode == Keys.H && e.Control) ? true : false)
			{
				try
				{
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

	private void frmDefDoctors_Leave(object sender, EventArgs e)
	{
	}

	private void frmDefDoctors_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			FillCombos();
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
			else if (grdAllRecords.GetRow() != null)
			{
				if (grdAllRecords.GetRow().RowType == RowType.TotalRow)
				{
					grdAllRecords.Row = checked(grdAllRecords.Row - 1);
				}
				else if (grdAllRecords.GetRow().RowType != RowType.FilterRow)
				{
					intPkId = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(0).ToString()), 0, Convert.ToInt32(grdAllRecords.GetValue(0).ToString())));
					txtSalutation.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(1).ToString()), "", grdAllRecords.GetValue(1).ToString()));
					txtFirstName.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(2).ToString()), "", grdAllRecords.GetValue(2).ToString()));
					txtLastName.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(3).ToString()), "", grdAllRecords.GetValue(3).ToString()));
					txtSpecialization.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(4).ToString()), "", grdAllRecords.GetValue(4).ToString()));
					txtEducation.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(5).ToString()), "", grdAllRecords.GetValue(5).ToString()));
					txtMobile1.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(6).ToString()), "", grdAllRecords.GetValue(6).ToString()));
					txtMobile2.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(7).ToString()), "", grdAllRecords.GetValue(7).ToString()));
					txtLandline.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(8).ToString()), "", grdAllRecords.GetValue(8).ToString()));
					txtDescription.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(9).ToString()), "", grdAllRecords.GetValue(9).ToString()));
					ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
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

	private void txtMobile1_KeyPress(object sender, KeyPressEventArgs e)
	{
		try
		{
			if (LikeOperator.LikeString(Conversions.ToString(e.KeyChar), "-", CompareMethod.Binary) | Versioned.IsNumeric(e.KeyChar) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Conversions.ToString(e.KeyChar), "\b", TextCompare: false) == 0) | char.IsControl(e.KeyChar))
			{
				e.Handled = false;
			}
			else
			{
				e.Handled = true;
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
