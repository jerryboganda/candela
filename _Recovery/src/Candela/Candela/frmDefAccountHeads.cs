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
public class frmDefAccountHeads : Form, IGeneral
{
	private enum EnumGrid
	{
		AccountID,
		AccountName,
		AccountCode,
		AccountType,
		SortOrder,
		Comments,
		ISReadOnly,
		GL_Account_no,
		DetailAccount,
		DetailTitle,
		EnteredUser,
		EnterDate,
		EditedUser,
		EditedDate
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TabAccountHead")]
	private TabControl _TabAccountHead;

	[AccessedThroughProperty("TabPgAccountHead")]
	private TabPage _TabPgAccountHead;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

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

	[AccessedThroughProperty("txtCode")]
	private TextBox _txtCode;

	[AccessedThroughProperty("txtName")]
	private TextBox _txtName;

	[AccessedThroughProperty("lblName")]
	private Label _lblName;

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

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("cmbIncome")]
	private RadioButton _cmbIncome;

	[AccessedThroughProperty("cmbGeneral")]
	private RadioButton _cmbGeneral;

	[AccessedThroughProperty("cmbExpense")]
	private RadioButton _cmbExpense;

	[AccessedThroughProperty("txtGLAccount")]
	private Label _txtGLAccount;

	[AccessedThroughProperty("UiCtrlGLAccount1")]
	private uiCtrlGLAccount _UiCtrlGLAccount1;

	[AccessedThroughProperty("txtGL")]
	private Label _txtGL;

	private NameValueCollection mobjControlList;

	private AccountHead mobjModel;

	private int intPkId;

	internal virtual TabControl TabAccountHead
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabAccountHead;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabAccountHead = value;
		}
	}

	internal virtual TabPage TabPgAccountHead
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgAccountHead;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgAccountHead = value;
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
			EventHandler value2 = txtSortOrder_LostFocus;
			if (_txtSortOrder != null)
			{
				_txtSortOrder.LostFocus -= value2;
			}
			_txtSortOrder = value;
			if (_txtSortOrder != null)
			{
				_txtSortOrder.LostFocus += value2;
			}
		}
	}

	internal virtual TextBox txtCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtCode = value;
		}
	}

	internal virtual TextBox txtName
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			CancelEventHandler value2 = txtName_Validating;
			if (_txtName != null)
			{
				_txtName.Validating -= value2;
			}
			_txtName = value;
			if (_txtName != null)
			{
				_txtName.Validating += value2;
			}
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

	internal virtual RadioButton cmbIncome
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbIncome;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbIncome = value;
		}
	}

	internal virtual RadioButton cmbGeneral
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbGeneral;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbGeneral = value;
		}
	}

	internal virtual RadioButton cmbExpense
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbExpense;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cmbExpense_CheckedChanged;
			if (_cmbExpense != null)
			{
				_cmbExpense.CheckedChanged -= value2;
			}
			_cmbExpense = value;
			if (_cmbExpense != null)
			{
				_cmbExpense.CheckedChanged += value2;
			}
		}
	}

	internal virtual Label txtGLAccount
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtGLAccount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtGLAccount = value;
		}
	}

	internal virtual uiCtrlGLAccount UiCtrlGLAccount1
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlGLAccount1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiCtrlGLAccount.GLAccount obj = UiCtrlGLAccount1_GetGLAccount;
			if (_UiCtrlGLAccount1 != null)
			{
				_UiCtrlGLAccount1.GetGLAccount -= obj;
			}
			_UiCtrlGLAccount1 = value;
			if (_UiCtrlGLAccount1 != null)
			{
				_UiCtrlGLAccount1.GetGLAccount += obj;
			}
		}
	}

	internal virtual Label txtGL
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtGL;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtGL = value;
		}
	}

	[DebuggerNonUserCode]
	public frmDefAccountHeads()
	{
		base.Resize += frmDefCity_Resize;
		base.Load += frmDefCity_Load;
		base.Activated += frmDefCity_Activated;
		base.KeyDown += frmDefCity_KeyDown;
		base.FormClosing += frmDefAccountHeads_FormClosing;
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
		this.TabAccountHead = new System.Windows.Forms.TabControl();
		this.TabPgAccountHead = new System.Windows.Forms.TabPage();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.txtGL = new System.Windows.Forms.Label();
		this.txtGLAccount = new System.Windows.Forms.Label();
		this.cmbIncome = new System.Windows.Forms.RadioButton();
		this.cmbGeneral = new System.Windows.Forms.RadioButton();
		this.cmbExpense = new System.Windows.Forms.RadioButton();
		this.Label1 = new System.Windows.Forms.Label();
		this.lblComments = new System.Windows.Forms.Label();
		this.lblSortOrder = new System.Windows.Forms.Label();
		this.lblCode = new System.Windows.Forms.Label();
		this.txtComments = new System.Windows.Forms.TextBox();
		this.txtSortOrder = new System.Windows.Forms.TextBox();
		this.txtCode = new System.Windows.Forms.TextBox();
		this.txtName = new System.Windows.Forms.TextBox();
		this.lblName = new System.Windows.Forms.Label();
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
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.UiCtrlGLAccount1 = new Candela.uiCtrlGLAccount();
		this.TabAccountHead.SuspendLayout();
		this.TabPgAccountHead.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.GroupBox1.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.SuspendLayout();
		this.TabAccountHead.Controls.Add(this.TabPgAccountHead);
		System.Windows.Forms.TabControl tabAccountHead = this.TabAccountHead;
		System.Drawing.Point location = new System.Drawing.Point(4, 0);
		tabAccountHead.Location = location;
		System.Windows.Forms.TabControl tabAccountHead2 = this.TabAccountHead;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		tabAccountHead2.Margin = margin;
		this.TabAccountHead.Name = "TabAccountHead";
		System.Windows.Forms.TabControl tabAccountHead3 = this.TabAccountHead;
		location = new System.Drawing.Point(0, 0);
		tabAccountHead3.Padding = location;
		this.TabAccountHead.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabAccountHead4 = this.TabAccountHead;
		System.Drawing.Size size = new System.Drawing.Size(1028, 561);
		tabAccountHead4.Size = size;
		this.TabAccountHead.TabIndex = 1;
		this.TabPgAccountHead.Controls.Add(this.GroupBox2);
		this.TabPgAccountHead.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPgAccountHead = this.TabPgAccountHead;
		location = new System.Drawing.Point(4, 22);
		tabPgAccountHead.Location = location;
		System.Windows.Forms.TabPage tabPgAccountHead2 = this.TabPgAccountHead;
		margin = new System.Windows.Forms.Padding(0);
		tabPgAccountHead2.Margin = margin;
		this.TabPgAccountHead.Name = "TabPgAccountHead";
		System.Windows.Forms.TabPage tabPgAccountHead3 = this.TabPgAccountHead;
		size = new System.Drawing.Size(1020, 535);
		tabPgAccountHead3.Size = size;
		this.TabPgAccountHead.TabIndex = 0;
		this.TabPgAccountHead.Text = "Accounts Head";
		this.TabPgAccountHead.UseVisualStyleBackColor = true;
		this.GroupBox2.Controls.Add(this.grdAllRecords);
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar1);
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
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.EmptyRows = true;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(3, 41);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(986, 241);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 4;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.GroupBox1.Controls.Add(this.txtGL);
		this.GroupBox1.Controls.Add(this.UiCtrlGLAccount1);
		this.GroupBox1.Controls.Add(this.txtGLAccount);
		this.GroupBox1.Controls.Add(this.cmbIncome);
		this.GroupBox1.Controls.Add(this.cmbGeneral);
		this.GroupBox1.Controls.Add(this.cmbExpense);
		this.GroupBox1.Controls.Add(this.Label1);
		this.GroupBox1.Controls.Add(this.lblComments);
		this.GroupBox1.Controls.Add(this.lblSortOrder);
		this.GroupBox1.Controls.Add(this.lblCode);
		this.GroupBox1.Controls.Add(this.txtComments);
		this.GroupBox1.Controls.Add(this.txtSortOrder);
		this.GroupBox1.Controls.Add(this.txtCode);
		this.GroupBox1.Controls.Add(this.txtName);
		this.GroupBox1.Controls.Add(this.lblName);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox1;
		location = new System.Drawing.Point(9, 6);
		groupBox3.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox1;
		size = new System.Drawing.Size(996, 234);
		groupBox4.Size = size;
		this.GroupBox1.TabIndex = 1;
		this.GroupBox1.TabStop = false;
		this.txtGL.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label = this.txtGL;
		location = new System.Drawing.Point(259, 206);
		label.Location = location;
		this.txtGL.Name = "txtGL";
		System.Windows.Forms.Label label2 = this.txtGL;
		size = new System.Drawing.Size(175, 19);
		label2.Size = size;
		this.txtGL.TabIndex = 15;
		System.Windows.Forms.Label label3 = this.txtGLAccount;
		location = new System.Drawing.Point(8, 205);
		label3.Location = location;
		this.txtGLAccount.Name = "txtGLAccount";
		System.Windows.Forms.Label label4 = this.txtGLAccount;
		size = new System.Drawing.Size(89, 15);
		label4.Size = size;
		this.txtGLAccount.TabIndex = 13;
		this.txtGLAccount.Text = "GL Account";
		this.txtGLAccount.Visible = false;
		this.cmbIncome.AutoSize = true;
		this.cmbIncome.Enabled = false;
		System.Windows.Forms.RadioButton radioButton = this.cmbIncome;
		location = new System.Drawing.Point(187, 72);
		radioButton.Location = location;
		this.cmbIncome.Name = "cmbIncome";
		System.Windows.Forms.RadioButton radioButton2 = this.cmbIncome;
		size = new System.Drawing.Size(60, 17);
		radioButton2.Size = size;
		this.cmbIncome.TabIndex = 12;
		this.cmbIncome.Text = "Income";
		this.cmbIncome.UseVisualStyleBackColor = true;
		this.cmbGeneral.AutoSize = true;
		this.cmbGeneral.Enabled = false;
		System.Windows.Forms.RadioButton radioButton3 = this.cmbGeneral;
		location = new System.Drawing.Point(253, 72);
		radioButton3.Location = location;
		this.cmbGeneral.Name = "cmbGeneral";
		System.Windows.Forms.RadioButton radioButton4 = this.cmbGeneral;
		size = new System.Drawing.Size(62, 17);
		radioButton4.Size = size;
		this.cmbGeneral.TabIndex = 11;
		this.cmbGeneral.Text = "General";
		this.cmbGeneral.UseVisualStyleBackColor = true;
		this.cmbExpense.AutoSize = true;
		this.cmbExpense.Checked = true;
		System.Windows.Forms.RadioButton radioButton5 = this.cmbExpense;
		location = new System.Drawing.Point(115, 72);
		radioButton5.Location = location;
		this.cmbExpense.Name = "cmbExpense";
		System.Windows.Forms.RadioButton radioButton6 = this.cmbExpense;
		size = new System.Drawing.Size(66, 17);
		radioButton6.Size = size;
		this.cmbExpense.TabIndex = 10;
		this.cmbExpense.TabStop = true;
		this.cmbExpense.Text = "Expense";
		this.cmbExpense.UseVisualStyleBackColor = true;
		System.Windows.Forms.Label label5 = this.Label1;
		location = new System.Drawing.Point(8, 72);
		label5.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label6 = this.Label1;
		size = new System.Drawing.Size(100, 15);
		label6.Size = size;
		this.Label1.TabIndex = 9;
		this.Label1.Text = "Type";
		System.Windows.Forms.Label label7 = this.lblComments;
		location = new System.Drawing.Point(8, 128);
		label7.Location = location;
		this.lblComments.Name = "lblComments";
		System.Windows.Forms.Label label8 = this.lblComments;
		size = new System.Drawing.Size(100, 15);
		label8.Size = size;
		this.lblComments.TabIndex = 8;
		this.lblComments.Text = "Comments";
		System.Windows.Forms.Label label9 = this.lblSortOrder;
		location = new System.Drawing.Point(8, 98);
		label9.Location = location;
		this.lblSortOrder.Name = "lblSortOrder";
		System.Windows.Forms.Label label10 = this.lblSortOrder;
		size = new System.Drawing.Size(100, 15);
		label10.Size = size;
		this.lblSortOrder.TabIndex = 7;
		this.lblSortOrder.Text = "Sort Order";
		System.Windows.Forms.Label label11 = this.lblCode;
		location = new System.Drawing.Point(8, 45);
		label11.Location = location;
		this.lblCode.Name = "lblCode";
		System.Windows.Forms.Label label12 = this.lblCode;
		size = new System.Drawing.Size(100, 15);
		label12.Size = size;
		this.lblCode.TabIndex = 6;
		this.lblCode.Text = "Code";
		System.Windows.Forms.TextBox textBox = this.txtComments;
		location = new System.Drawing.Point(114, 121);
		textBox.Location = location;
		this.txtComments.MaxLength = 250;
		this.txtComments.Multiline = true;
		this.txtComments.Name = "txtComments";
		System.Windows.Forms.TextBox textBox2 = this.txtComments;
		size = new System.Drawing.Size(212, 75);
		textBox2.Size = size;
		this.txtComments.TabIndex = 5;
		System.Windows.Forms.TextBox textBox3 = this.txtSortOrder;
		location = new System.Drawing.Point(114, 95);
		textBox3.Location = location;
		this.txtSortOrder.MaxLength = 5;
		this.txtSortOrder.Name = "txtSortOrder";
		System.Windows.Forms.TextBox textBox4 = this.txtSortOrder;
		size = new System.Drawing.Size(103, 20);
		textBox4.Size = size;
		this.txtSortOrder.TabIndex = 4;
		this.txtSortOrder.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.TextBox textBox5 = this.txtCode;
		location = new System.Drawing.Point(114, 45);
		textBox5.Location = location;
		this.txtCode.MaxLength = 50;
		this.txtCode.Name = "txtCode";
		System.Windows.Forms.TextBox textBox6 = this.txtCode;
		size = new System.Drawing.Size(212, 20);
		textBox6.Size = size;
		this.txtCode.TabIndex = 3;
		this.txtCode.Tag = "IsRequired";
		System.Windows.Forms.TextBox textBox7 = this.txtName;
		location = new System.Drawing.Point(114, 19);
		textBox7.Location = location;
		this.txtName.MaxLength = 50;
		this.txtName.Name = "txtName";
		System.Windows.Forms.TextBox textBox8 = this.txtName;
		size = new System.Drawing.Size(212, 20);
		textBox8.Size = size;
		this.txtName.TabIndex = 2;
		this.txtName.Tag = "IsRequired";
		System.Windows.Forms.Label label13 = this.lblName;
		location = new System.Drawing.Point(7, 20);
		label13.Location = location;
		this.lblName.Name = "lblName";
		System.Windows.Forms.Label label14 = this.lblName;
		size = new System.Drawing.Size(100, 15);
		label14.Size = size;
		this.lblName.TabIndex = 0;
		this.lblName.Text = "Name";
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
		this.Panel1.TabIndex = 5;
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
		System.Windows.Forms.Button button3 = this.btnFirst;
		location = new System.Drawing.Point(12, 0);
		button3.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button4 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button4.Size = size;
		this.btnFirst.TabIndex = 0;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button5 = this.btnCancel;
		location = new System.Drawing.Point(565, 0);
		button5.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button6 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button6.Size = size;
		this.btnCancel.TabIndex = 8;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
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
		System.Windows.Forms.Button button9 = this.btnDelete;
		location = new System.Drawing.Point(511, 0);
		button9.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button10 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button10.Size = size;
		this.btnDelete.TabIndex = 7;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button11 = this.btnNext;
		location = new System.Drawing.Point(120, 0);
		button11.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button12 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button12.Size = size;
		this.btnNext.TabIndex = 2;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button13 = this.btnUpdate;
		location = new System.Drawing.Point(457, 0);
		button13.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button14 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button14.Size = size;
		this.btnUpdate.TabIndex = 6;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button15 = this.btnLast;
		location = new System.Drawing.Point(174, 0);
		button15.Location = location;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button16 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button16.Size = size;
		this.btnLast.TabIndex = 3;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button17 = this.btnSave;
		location = new System.Drawing.Point(403, 0);
		button17.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button18 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button18.Size = size;
		this.btnSave.TabIndex = 5;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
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
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(4, 10);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(987, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 3;
		this.UiCtrlGridBar1.TabStop = false;
		this.UiCtrlGLAccount1.AccountNameLabel = null;
		this.UiCtrlGLAccount1.GLAccountID = 0;
		Candela.uiCtrlGLAccount uiCtrlGLAccount2 = this.UiCtrlGLAccount1;
		location = new System.Drawing.Point(114, 204);
		uiCtrlGLAccount2.Location = location;
		this.UiCtrlGLAccount1.Name = "UiCtrlGLAccount1";
		this.UiCtrlGLAccount1.ShowAccountLevel = Candela.uiCtrlGLAccount.GLAccountLevels.DetailLevel;
		Candela.uiCtrlGLAccount uiCtrlGLAccount3 = this.UiCtrlGLAccount1;
		size = new System.Drawing.Size(128, 20);
		uiCtrlGLAccount3.Size = size;
		this.UiCtrlGLAccount1.TabIndex = 14;
		this.UiCtrlGLAccount1.Tag = "IsRequired";
		this.UiCtrlGLAccount1.Visible = false;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		size = new System.Drawing.Size(1028, 744);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabAccountHead);
		this.KeyPreview = true;
		this.Name = "frmDefAccountHeads";
		this.Text = "Accounts Head";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.TabAccountHead.ResumeLayout(false);
		this.TabPgAccountHead.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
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

	public void FillCombos(string Condition = "")
	{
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
			DataTable all = new AccountHeadDAL().GetAll();
			grdAllRecords.DataSource = all;
			grdAllRecords.RetrieveStructure();
			ApplyGridSettings();
			ModUtlGlobalFunctions.AddAccountHeadListToHashTable();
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
			grdAllRecords.RootTable.Columns[0].FormatString = "";
			grdAllRecords.RootTable.Columns[0].Visible = false;
			grdAllRecords.RootTable.Columns[6].Visible = false;
			grdAllRecords.RootTable.Columns[1].Caption = "Account Head";
			grdAllRecords.RootTable.Columns[2].Caption = "Code";
			grdAllRecords.RootTable.Columns[1].Width = 200;
			grdAllRecords.RootTable.Columns[5].Width = 300;
			grdAllRecords.RootTable.Columns[4].Width = 70;
			grdAllRecords.RootTable.Columns[4].FormatString = "";
			grdAllRecords.RootTable.Columns[7].FormatString = "";
			grdAllRecords.RootTable.Columns[7].Visible = false;
			grdAllRecords.TotalRowFormatStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
			if (Conversions.ToBoolean(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("integrated_with_gl"), "f")))
			{
				grdAllRecords.RootTable.Columns[8].Caption = "GL Account";
				grdAllRecords.RootTable.Columns[8].Visible = true;
				grdAllRecords.RootTable.Columns[9].Caption = "Detail Title";
				grdAllRecords.RootTable.Columns[9].Visible = true;
			}
			else
			{
				grdAllRecords.RootTable.Columns[8].Visible = false;
				grdAllRecords.RootTable.Columns[9].Visible = false;
			}
			grdAllRecords.RootTable.Columns[10].FormatString = "";
			grdAllRecords.RootTable.Columns[12].FormatString = "";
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
			intPkId = 0;
			txtName.Text = string.Empty;
			txtName.Tag = null;
			txtCode.Text = string.Empty;
			txtSortOrder.Text = Conversions.ToString(0);
			txtComments.Text = string.Empty;
			cmbExpense.Checked = true;
			ActiveControl = txtName;
			if ((Conversions.ToBoolean(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("integrated_with_gl"), "f")) && cmbExpense.Checked) ? true : false)
			{
				UiCtrlGLAccount1.Visible = true;
				txtGL.Visible = true;
				txtGLAccount.Visible = true;
				txtGL.Text = string.Empty;
				UiCtrlGLAccount1.txtACCode.Text = string.Empty;
				txtGL.Enabled = false;
			}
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
				txtName.Enabled = true;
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
				txtName.Enabled = true;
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
				txtName.Enabled = false;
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
			HandleSortOrderLostFocus();
			if ((Mode == global::Utility.Utility.EnumDataMode.New) | (Mode == global::Utility.Utility.EnumDataMode.Edit))
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtName.Text.Trim(), string.Empty, TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgNameRequired"));
					txtName.Focus();
					return false;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtCode.Text.Trim(), string.Empty, TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgCodeRequired"));
					txtCode.Focus();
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
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtSortOrder.Text.Trim(), "5", TextCompare: false) == 0)
					{
						ModUtlGlobalFunctions.ShowValidationMessage("Sort order cannot be \"5\" for \"Expense\" account heads.");
						txtSortOrder.Focus();
						return false;
					}
				}
			}
			FillModel();
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "BackEndDeleteValidation", TextCompare: false) == 0)
			{
				return new AccountHeadDAL().IsValidateForDelete(mobjModel);
			}
			new AccountHeadDAL().IsValidateForSave(mobjModel);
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
			mobjModel = new AccountHead();
			AccountHead accountHead = mobjModel;
			accountHead.AccountID = intPkId;
			accountHead.AccountName = txtName.Text.Trim();
			accountHead.AccountCode = txtCode.Text.Trim();
			accountHead.AccountType = Conversions.ToString(Interaction.IIf(cmbExpense.Checked, cmbExpense.Text, RuntimeHelpers.GetObjectValue(Interaction.IIf(cmbIncome.Checked, cmbIncome.Text, cmbGeneral.Text))));
			accountHead.SortOrder = Conversions.ToInteger(txtSortOrder.Text.Trim());
			accountHead.Comments = txtComments.Text.Trim();
			accountHead.ActivityLog.ShopID = -1;
			accountHead.ActivityLog.ScreenTitle = TabPgAccountHead.Text;
			accountHead.ActivityLog.LogGroup = "Configuration -> Misc";
			accountHead.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f"), "1", TextCompare: false) == 0)
			{
				accountHead.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
			}
			if (Conversions.ToBoolean(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("integrated_with_gl"), "f")))
			{
				accountHead.GL_Account_no = UiCtrlGLAccount1.GLAccountID;
			}
			else
			{
				accountHead.GL_Account_no = 0;
			}
			accountHead.EnteredBy = ModUtlVariables.gObjUserInfo.UserID;
			accountHead.EnteredDate = CBOCollectionDAL.GetServerDateTime();
			accountHead.EditedBy = ModUtlVariables.gObjUserInfo.UserID;
			accountHead.EditedDate = CBOCollectionDAL.GetServerDateTime();
			accountHead = null;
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
					if (dialogResult == DialogResult.Yes && new AccountHeadDAL().Add(mobjModel))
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
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecords.GetRow(num2).Cells[0].Value, mobjModel.AccountID, TextCompare: false))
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
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex2.Message, ModUtlGlobalFunctions.GetMessageString("gstrMsgDuplicateName"), TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
					txtName.Focus();
				}
				else
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex2.Message, ModUtlGlobalFunctions.GetMessageString("gstrMsgDuplicateCode"), TextCompare: false) != 0)
					{
						txtName.Focus();
						throw ex2;
					}
					ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
					txtCode.Focus();
				}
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
					if (dialogResult == DialogResult.Yes && new AccountHeadDAL().Update(mobjModel))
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
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecords.GetRow(num2).Cells[0].Value, mobjModel.AccountID, TextCompare: false))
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
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex2.Message, ModUtlGlobalFunctions.GetMessageString("gstrMsgDuplicateName"), TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
					txtName.Focus();
				}
				else
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex2.Message, ModUtlGlobalFunctions.GetMessageString("gstrMsgDuplicateCode"), TextCompare: false) != 0)
					{
						txtName.Focus();
						throw ex2;
					}
					ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
					txtCode.Focus();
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
					if (dialogResult == DialogResult.Yes && new AccountHeadDAL().Deleted(mobjModel))
					{
						int num = grdAllRecords.Row;
						grdAllRecords.SelectionChanged -= grdAllRecords_SelectionChanged;
						GetAllRecords();
						grdAllRecords.SelectionChanged += grdAllRecords_SelectionChanged;
						Application.DoEvents();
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
				txtName.Focus();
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

	private void frmDefAccountHeads_FormClosing(object sender, FormClosingEventArgs e)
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

	private void frmDefCity_Activated(object sender, EventArgs e)
	{
		grdAllRecords.SelectionChanged += grdAllRecords_SelectionChanged;
		try
		{
			ModUtlGlobalFunctions.SetShopComboOnMDI();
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
				grdAllRecords.RemoveFilters();
				if (grdAllRecords.Row < 0)
				{
					if (grdAllRecords.RecordCount > 0)
					{
						grdAllRecords.Row = 0;
					}
				}
				else
				{
					grdAllRecords.Row = grdAllRecords.Row;
				}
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
				else
				{
					if (grdAllRecords.GetRow().RowType == RowType.FilterRow)
					{
						return;
					}
					intPkId = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(0).ToString()), 0, Convert.ToInt32(grdAllRecords.GetValue(0).ToString())));
					txtName.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(1).ToString()), " ", grdAllRecords.GetValue(1).ToString()));
					txtCode.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(2).ToString()), " ", grdAllRecords.GetValue(2).ToString()));
					txtSortOrder.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(4).ToString()), 0, Convert.ToInt32(Conversion.Val(grdAllRecords.GetValue(4).ToString()))));
					txtComments.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(5).ToString()), " ", grdAllRecords.GetValue(5).ToString()));
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetValue(3).ToString(), cmbExpense.Text, TextCompare: false) == 0)
					{
						cmbExpense.Checked = true;
					}
					else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetValue(3).ToString(), cmbIncome.Text, TextCompare: false) == 0)
					{
						cmbIncome.Checked = true;
					}
					else
					{
						cmbGeneral.Checked = true;
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.UCase("" + grdAllRecords.GetValue(6).ToString()), "READONLY", TextCompare: false) == 0, true, false), true, TextCompare: false))
					{
						ApplySecurity(global::Utility.Utility.EnumDataMode.ReadOnly);
					}
					else
					{
						ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
					}
					if (Conversions.ToBoolean(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("integrated_with_gl"), "f")))
					{
						UiCtrlGLAccount1.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(7))), "", grdAllRecords.GetValue(7).ToString()));
					}
					if ((UiCtrlGLAccount1.Visible && UiCtrlGLAccount1.Text.Trim().Length > 0) ? true : false)
					{
						DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetGLAccountList.ToString()], "[GL Account ID] = " + UiCtrlGLAccount1.Text.Trim());
						if (filterDataFromDataTable != null && filterDataFromDataTable.Count != 0)
						{
							UiCtrlGLAccount1.txtACCode.Text = filterDataFromDataTable[0]["Account Code"].ToString();
							txtGL.Text = filterDataFromDataTable[0]["Detail Title"].ToString();
						}
					}
					else
					{
						UiCtrlGLAccount1.txtACCode.Text = string.Empty;
						txtGL.Text = string.Empty;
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
						Help.ShowHelp(this, Application.StartupPath + "\\Help\\CandelaHelp.chm", HelpNavigator.KeywordIndex, "Account Heads");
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

	private void txtName_Validating(object sender, CancelEventArgs e)
	{
		if (txtCode.Text.Trim().Length == 0)
		{
			txtCode.Text = txtName.Text.Trim();
		}
	}

	private void cmbExpense_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if ((Conversions.ToBoolean(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("integrated_with_gl"), "f")) && cmbExpense.Checked) ? true : false)
			{
				UiCtrlGLAccount1.Visible = true;
				txtGL.Visible = true;
				txtGLAccount.Visible = true;
			}
			else
			{
				UiCtrlGLAccount1.Visible = false;
				txtGL.Visible = false;
				txtGLAccount.Visible = false;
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

	private void UiCtrlGLAccount1_GetGLAccount(uiCtrlGLAccount sender)
	{
		try
		{
			if (UiCtrlGLAccount1.txtACCode.Text.Length > 0)
			{
				DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetGLAccountList.ToString()], "[GL Account ID] = " + Conversions.ToString(UiCtrlGLAccount1.GLAccountID));
				if (filterDataFromDataTable != null && filterDataFromDataTable.Count != 0)
				{
					UiCtrlGLAccount1.txtACCode.Text = filterDataFromDataTable[0]["Account Code"].ToString();
					txtGL.Text = filterDataFromDataTable[0]["Detail Title"].ToString();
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

	private void txtSortOrder_LostFocus(object sender, EventArgs e)
	{
		HandleSortOrderLostFocus();
	}

	private void HandleSortOrderLostFocus()
	{
		string text = txtSortOrder.Text;
		if (text.Contains("."))
		{
			string text2 = text.Split('.')[0];
			txtSortOrder.Text = text2;
		}
	}
}
