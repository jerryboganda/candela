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
public class frmSuppAccountClosing : Form, IGeneral
{
	public enum EnumGrid
	{
		ClosingID,
		SupplierName,
		ClosingDate,
		ClosingBalance,
		Comments,
		SupplierID
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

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

	[AccessedThroughProperty("lblClosingDate")]
	private Label _lblClosingDate;

	[AccessedThroughProperty("lblClosingBal")]
	private Label _lblClosingBal;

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

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("dtClosingDate")]
	private DateTimePicker _dtClosingDate;

	[AccessedThroughProperty("txtComments")]
	private TextBox _txtComments;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("TabPgAccountClosing")]
	private TabPage _TabPgAccountClosing;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("lblComments")]
	private Label _lblComments;

	[AccessedThroughProperty("txtClosingBalance")]
	private TextBox _txtClosingBalance;

	[AccessedThroughProperty("TabAccountClosing")]
	private TabControl _TabAccountClosing;

	[AccessedThroughProperty("cmbSupplierName")]
	private ComboBox _cmbSupplierName;

	[AccessedThroughProperty("lblName")]
	private Label _lblName;

	private SupplierAccountClosing mobjModelSuppAcctClosing;

	private NameValueCollection mobjControlList;

	private DateTime vLastClosing;

	private double vClosingBalance;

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

	internal virtual Label lblClosingDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblClosingDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblClosingDate = value;
		}
	}

	internal virtual Label lblClosingBal
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblClosingBal;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblClosingBal = value;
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

	internal virtual DateTimePicker dtClosingDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtClosingDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = dtClosingDate_Leave;
			if (_dtClosingDate != null)
			{
				_dtClosingDate.Leave -= value2;
			}
			_dtClosingDate = value;
			if (_dtClosingDate != null)
			{
				_dtClosingDate.Leave += value2;
			}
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

	internal virtual TabPage TabPgAccountClosing
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgAccountClosing;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgAccountClosing = value;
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

	internal virtual TextBox txtClosingBalance
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtClosingBalance;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtClosingBalance_Leave;
			if (_txtClosingBalance != null)
			{
				_txtClosingBalance.Leave -= value2;
			}
			_txtClosingBalance = value;
			if (_txtClosingBalance != null)
			{
				_txtClosingBalance.Leave += value2;
			}
		}
	}

	internal virtual TabControl TabAccountClosing
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabAccountClosing;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabAccountClosing = value;
		}
	}

	internal virtual ComboBox cmbSupplierName
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbSupplierName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cmbSupplierName_SelectedIndexChanged;
			if (_cmbSupplierName != null)
			{
				_cmbSupplierName.SelectedIndexChanged -= value2;
			}
			_cmbSupplierName = value;
			if (_cmbSupplierName != null)
			{
				_cmbSupplierName.SelectedIndexChanged += value2;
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

	public frmSuppAccountClosing()
	{
		base.FormClosing += frmSuppAccountClosing_FormClosing;
		base.Activated += frmShopAccountClosing_Activated;
		base.KeyDown += frmShopAccountClosing_KeyDown;
		base.Load += frmShopAccountClosing_Load;
		base.Resize += frmShopAccountClosing_Resize;
		__ENCAddToList(this);
		vClosingBalance = 0.0;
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
		this.btnExit = new System.Windows.Forms.Button();
		this.btnFirst = new System.Windows.Forms.Button();
		this.btnCancel = new System.Windows.Forms.Button();
		this.btnPrevious = new System.Windows.Forms.Button();
		this.btnDelete = new System.Windows.Forms.Button();
		this.lblClosingDate = new System.Windows.Forms.Label();
		this.lblClosingBal = new System.Windows.Forms.Label();
		this.btnNext = new System.Windows.Forms.Button();
		this.btnUpdate = new System.Windows.Forms.Button();
		this.btnLast = new System.Windows.Forms.Button();
		this.btnSave = new System.Windows.Forms.Button();
		this.btnNew = new System.Windows.Forms.Button();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.dtClosingDate = new System.Windows.Forms.DateTimePicker();
		this.txtComments = new System.Windows.Forms.TextBox();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.TabPgAccountClosing = new System.Windows.Forms.TabPage();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.cmbSupplierName = new System.Windows.Forms.ComboBox();
		this.lblName = new System.Windows.Forms.Label();
		this.lblComments = new System.Windows.Forms.Label();
		this.txtClosingBalance = new System.Windows.Forms.TextBox();
		this.TabAccountClosing = new System.Windows.Forms.TabControl();
		this.Panel1.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.TabPgAccountClosing.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.TabAccountClosing.SuspendLayout();
		this.SuspendLayout();
		System.Windows.Forms.Button button = this.btnExit;
		System.Drawing.Point location = new System.Drawing.Point(965, 0);
		button.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button2 = this.btnExit;
		System.Drawing.Size size = new System.Drawing.Size(48, 48);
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
		this.btnFirst.TabIndex = 5;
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
		this.btnCancel.TabIndex = 4;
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
		this.btnPrevious.TabIndex = 6;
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
		this.btnDelete.TabIndex = 3;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		System.Windows.Forms.Label label = this.lblClosingDate;
		location = new System.Drawing.Point(8, 50);
		label.Location = location;
		this.lblClosingDate.Name = "lblClosingDate";
		System.Windows.Forms.Label label2 = this.lblClosingDate;
		size = new System.Drawing.Size(93, 15);
		label2.Size = size;
		this.lblClosingDate.TabIndex = 2;
		this.lblClosingDate.Text = "Closing Date";
		System.Windows.Forms.Label label3 = this.lblClosingBal;
		location = new System.Drawing.Point(8, 76);
		label3.Location = location;
		this.lblClosingBal.Name = "lblClosingBal";
		System.Windows.Forms.Label label4 = this.lblClosingBal;
		size = new System.Drawing.Size(100, 15);
		label4.Size = size;
		this.lblClosingBal.TabIndex = 4;
		this.lblClosingBal.Text = "Closing Balance";
		System.Windows.Forms.Button button11 = this.btnNext;
		location = new System.Drawing.Point(120, 0);
		button11.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button12 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button12.Size = size;
		this.btnNext.TabIndex = 7;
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
		this.btnUpdate.TabIndex = 2;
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
		this.btnLast.TabIndex = 8;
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
		this.btnSave.TabIndex = 1;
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
		this.btnNew.TabIndex = 0;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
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
		this.Panel1.TabIndex = 10;
		this.dtClosingDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtClosingDate;
		location = new System.Drawing.Point(107, 47);
		dateTimePicker.Location = location;
		this.dtClosingDate.Name = "dtClosingDate";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtClosingDate;
		size = new System.Drawing.Size(168, 20);
		dateTimePicker2.Size = size;
		this.dtClosingDate.TabIndex = 3;
		System.Windows.Forms.TextBox textBox = this.txtComments;
		location = new System.Drawing.Point(107, 99);
		textBox.Location = location;
		this.txtComments.MaxLength = 50;
		this.txtComments.Multiline = true;
		this.txtComments.Name = "txtComments";
		this.txtComments.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		System.Windows.Forms.TextBox textBox2 = this.txtComments;
		size = new System.Drawing.Size(168, 71);
		textBox2.Size = size;
		this.txtComments.TabIndex = 7;
		this.GroupBox2.Controls.Add(this.grdAllRecords);
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox2;
		location = new System.Drawing.Point(9, 196);
		groupBox.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox2;
		size = new System.Drawing.Size(996, 331);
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
		location = new System.Drawing.Point(3, 44);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(986, 284);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 1;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(4, 13);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(987, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 0;
		this.UiCtrlGridBar1.TabStop = false;
		this.TabPgAccountClosing.Controls.Add(this.GroupBox2);
		this.TabPgAccountClosing.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPgAccountClosing = this.TabPgAccountClosing;
		location = new System.Drawing.Point(4, 22);
		tabPgAccountClosing.Location = location;
		System.Windows.Forms.TabPage tabPgAccountClosing2 = this.TabPgAccountClosing;
		margin = new System.Windows.Forms.Padding(0);
		tabPgAccountClosing2.Margin = margin;
		this.TabPgAccountClosing.Name = "TabPgAccountClosing";
		System.Windows.Forms.TabPage tabPgAccountClosing3 = this.TabPgAccountClosing;
		size = new System.Drawing.Size(1020, 531);
		tabPgAccountClosing3.Size = size;
		this.TabPgAccountClosing.TabIndex = 0;
		this.TabPgAccountClosing.Text = "Supplier Account Closing";
		this.TabPgAccountClosing.UseVisualStyleBackColor = true;
		this.GroupBox1.Controls.Add(this.cmbSupplierName);
		this.GroupBox1.Controls.Add(this.lblName);
		this.GroupBox1.Controls.Add(this.dtClosingDate);
		this.GroupBox1.Controls.Add(this.txtComments);
		this.GroupBox1.Controls.Add(this.lblComments);
		this.GroupBox1.Controls.Add(this.txtClosingBalance);
		this.GroupBox1.Controls.Add(this.lblClosingDate);
		this.GroupBox1.Controls.Add(this.lblClosingBal);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox1;
		location = new System.Drawing.Point(9, 6);
		groupBox3.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox1;
		size = new System.Drawing.Size(996, 184);
		groupBox4.Size = size;
		this.GroupBox1.TabIndex = 0;
		this.GroupBox1.TabStop = false;
		this.cmbSupplierName.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this.cmbSupplierName.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
		this.cmbSupplierName.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cmbSupplierName;
		location = new System.Drawing.Point(107, 19);
		comboBox.Location = location;
		this.cmbSupplierName.Name = "cmbSupplierName";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbSupplierName;
		size = new System.Drawing.Size(168, 21);
		comboBox2.Size = size;
		this.cmbSupplierName.TabIndex = 1;
		this.cmbSupplierName.Tag = "IsRequired";
		System.Windows.Forms.Label label5 = this.lblName;
		location = new System.Drawing.Point(8, 22);
		label5.Location = location;
		this.lblName.Name = "lblName";
		System.Windows.Forms.Label label6 = this.lblName;
		size = new System.Drawing.Size(100, 15);
		label6.Size = size;
		this.lblName.TabIndex = 0;
		this.lblName.Text = "Supplier Name";
		System.Windows.Forms.Label label7 = this.lblComments;
		location = new System.Drawing.Point(8, 124);
		label7.Location = location;
		this.lblComments.Name = "lblComments";
		System.Windows.Forms.Label label8 = this.lblComments;
		size = new System.Drawing.Size(90, 15);
		label8.Size = size;
		this.lblComments.TabIndex = 6;
		this.lblComments.Text = "Comments";
		System.Windows.Forms.TextBox textBox3 = this.txtClosingBalance;
		location = new System.Drawing.Point(107, 73);
		textBox3.Location = location;
		this.txtClosingBalance.MaxLength = 12;
		this.txtClosingBalance.Name = "txtClosingBalance";
		System.Windows.Forms.TextBox textBox4 = this.txtClosingBalance;
		size = new System.Drawing.Size(168, 20);
		textBox4.Size = size;
		this.txtClosingBalance.TabIndex = 4;
		this.txtClosingBalance.Tag = "";
		this.txtClosingBalance.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.TabAccountClosing.Controls.Add(this.TabPgAccountClosing);
		System.Windows.Forms.TabControl tabAccountClosing = this.TabAccountClosing;
		location = new System.Drawing.Point(0, 0);
		tabAccountClosing.Location = location;
		System.Windows.Forms.TabControl tabAccountClosing2 = this.TabAccountClosing;
		margin = new System.Windows.Forms.Padding(0);
		tabAccountClosing2.Margin = margin;
		this.TabAccountClosing.Name = "TabAccountClosing";
		System.Windows.Forms.TabControl tabAccountClosing3 = this.TabAccountClosing;
		location = new System.Drawing.Point(0, 0);
		tabAccountClosing3.Padding = location;
		this.TabAccountClosing.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabAccountClosing4 = this.TabAccountClosing;
		size = new System.Drawing.Size(1028, 557);
		tabAccountClosing4.Size = size;
		this.TabAccountClosing.TabIndex = 0;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1024, 606);
		this.ClientSize = size;
		this.ControlBox = false;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabAccountClosing);
		this.KeyPreview = true;
		this.Name = "frmSuppAccountClosing";
		this.Text = "Supplier Account Closing";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.Panel1.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.TabPgAccountClosing.ResumeLayout(false);
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.TabAccountClosing.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		grdAllRecords.RootTable.Columns[0].FormatString = "";
		grdAllRecords.RootTable.Columns[0].Visible = false;
		grdAllRecords.RootTable.Columns[3].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
		grdAllRecords.RootTable.Columns[3].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
		grdAllRecords.RootTable.Columns[4].FormatString = "";
		grdAllRecords.RootTable.Columns[2].FormatString = "dd/MMM/yyyy";
		grdAllRecords.RootTable.Columns[5].FormatString = "";
		grdAllRecords.RootTable.Columns[5].Visible = false;
		ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdAllRecords", grdAllRecords);
		grdAllRecords.RootTable.SortKeys.Clear();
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
			dtClosingDate.Enabled = true;
			txtComments.Enabled = true;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Disabled.ToString(), TextCompare: false) == 0)
			{
				dtClosingDate.Text = "";
				txtComments.Text = "";
				dtClosingDate.Enabled = false;
				txtClosingBalance.Enabled = false;
				txtComments.Enabled = false;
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
				if (grdAllRecords.RecordCount == 0)
				{
					ApplySecurity(global::Utility.Utility.EnumDataMode.New);
				}
				else
				{
					btnNew.Enabled = true;
					btnSave.Enabled = false;
					if (mobjControlList["btnUpdate"] == null)
					{
						btnUpdate.Enabled = false;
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

	public bool Delete(string Condition = "")
	{
		checked
		{
			try
			{
				if (grdAllRecords.RecordCount != 0)
				{
					DialogResult dialogResult = DialogResult.Yes;
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgDelete"), MessageBoxDefaultButton.Button2);
					if (dialogResult == DialogResult.Yes)
					{
						grdAllRecords.MoveLast();
						SupplierAccountClosing supplierAccountClosing = new SupplierAccountClosing();
						SupplierAccountClosing supplierAccountClosing2 = supplierAccountClosing;
						supplierAccountClosing2.ID = Conversions.ToInteger(grdAllRecords.GetRow().Cells[0].Text);
						supplierAccountClosing2.Supplier = new Supplier();
						supplierAccountClosing2.Supplier.SupplierID = Conversions.ToInteger(grdAllRecords.GetRow().Cells[5].Text);
						supplierAccountClosing2.ClosingDate = Conversions.ToDate(grdAllRecords.GetRow().Cells[2].Value);
						supplierAccountClosing2.ActivityLog = new ActivityLog();
						supplierAccountClosing2.User = new SecurityUser();
						supplierAccountClosing2.User = ModUtlVariables.gObjUserInfo;
						supplierAccountClosing2.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
						supplierAccountClosing2.ActivityLog.ShopID = -1;
						supplierAccountClosing2.ActivityLog.LogGroup = "Purchase";
						supplierAccountClosing2.ActivityLog.ScreenTitle = Text;
						supplierAccountClosing2 = null;
						if (new SupplierAccountClosingDAL().Delete(supplierAccountClosing))
						{
							int num = grdAllRecords.Row;
							GetAllRecords();
							ReSetControls();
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
			DataTable all = new SupplierDAL().GetAll("DeActive");
			DataRow dataRow = all.NewRow();
			dataRow["Supplier ID"] = 0;
			dataRow["Supplier Name"] = ModUtlVariables.gstrComboZeroIndexString;
			all.Rows.InsertAt(dataRow, 0);
			cmbSupplierName.ValueMember = "Supplier ID";
			cmbSupplierName.DisplayMember = "Supplier Name";
			cmbSupplierName.DataSource = all;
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
		mobjModelSuppAcctClosing = new SupplierAccountClosing();
		SupplierAccountClosing supplierAccountClosing = mobjModelSuppAcctClosing;
		supplierAccountClosing.Supplier = new Supplier();
		supplierAccountClosing.Supplier.SupplierID = Conversions.ToInteger(cmbSupplierName.SelectedValue);
		SupplierAccountClosing supplierAccountClosing2 = supplierAccountClosing;
		DateTime closingDate = new DateTime(dtClosingDate.Value.Year, dtClosingDate.Value.Month, dtClosingDate.Value.Day, 23, 59, 0);
		supplierAccountClosing2.ClosingDate = closingDate;
		supplierAccountClosing.ClosingBalance = Conversion.Val(txtClosingBalance.Text);
		supplierAccountClosing.Comments = txtComments.Text;
		supplierAccountClosing.ActivityLog = new ActivityLog();
		supplierAccountClosing.User = new SecurityUser();
		supplierAccountClosing.User = ModUtlVariables.gObjUserInfo;
		supplierAccountClosing.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
		supplierAccountClosing.ActivityLog.ShopID = -1;
		supplierAccountClosing.ActivityLog.LogGroup = "Purchase";
		supplierAccountClosing.ActivityLog.ScreenTitle = Text;
		supplierAccountClosing.ActivityLog.Source = "Supp. Account Closing";
		supplierAccountClosing = null;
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
			empty = ((cmbSupplierName.SelectedIndex > 0) ? Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("SELECT     tblSupplierClosingBalance.closing_id ,tblDefSuppliers.field_name AS [Supplier] , tblSupplierClosingBalance.closing_date as [Closing Date] , tblSupplierClosingBalance.closing_balance as [Closing Balance],  tblSupplierClosingBalance.Comments, tblSupplierClosingBalance.Supplier_ID FROM tblSupplierClosingBalance INNER JOIN tblDefSuppliers ON tblSupplierClosingBalance.supplier_id = tblDefSuppliers.supplier_id WHERE  (tblSupplierClosingBalance.supplier_id ='", cmbSupplierName.SelectedValue), "' )")) : "SELECT     tblSupplierClosingBalance.closing_id ,tblDefSuppliers.field_name AS [Supplier], tblSupplierClosingBalance.closing_date as [Closing Date], tblSupplierClosingBalance.closing_balance as [Closing Balance],  tblSupplierClosingBalance.Comments, tblSupplierClosingBalance.Supplier_ID FROM tblSupplierClosingBalance INNER JOIN tblDefSuppliers ON tblSupplierClosingBalance.supplier_id = tblDefSuppliers.supplier_id ORDER BY field_name");
			grdAllRecords.DataSource = new DALReports().GetDataTable(empty);
			grdAllRecords.RetrieveStructure();
			ApplyGridSettings();
			if (grdAllRecords.RecordCount == 0)
			{
				lblClosingBal.Text = "Opening Balance";
			}
			else
			{
				lblClosingBal.Text = "Closing Balance";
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
			dtClosingDate_Leave(null, null);
			getLastClosing();
			if (DateTime.Compare(dtClosingDate.Value.Date, vLastClosing.Date) <= 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgClosingDateGrThanLastClosing"));
				dtClosingDate.Focus();
				return true;
			}
			FillModel();
			if (((Mode == global::Utility.Utility.EnumDataMode.New) | (Mode == global::Utility.Utility.EnumDataMode.Edit)) && new SupplierDAL().CheckDeactiveSupplier(mobjModelSuppAcctClosing.Supplier.SupplierID))
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgDeactiveSupplierAccountClosing"));
				return true;
			}
			return false;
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
		txtClosingBalance.Text = "";
		txtComments.Text = "";
		dtClosingDate_Leave(null, null);
		cmbSupplierName.Focus();
		mobjModelSuppAcctClosing = null;
		dtClosingDate.Value = CBOCollectionDAL.GetServerDateTime();
		ApplySecurity(global::Utility.Utility.EnumDataMode.New);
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
			if (!IsValidate(global::Utility.Utility.EnumDataMode.New))
			{
				DialogResult dialogResult = DialogResult.Yes;
				if (ModUtlVariables.gblnShowSaveConfirmationMessages)
				{
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgSave"), MessageBoxDefaultButton.Button1);
				}
				if (dialogResult == DialogResult.Yes && new SupplierAccountClosingDAL().Add(mobjModelSuppAcctClosing))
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
			throw ex2;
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

	public bool Update(string Condition = "")
	{
		bool result = default(bool);
		return result;
	}

	bool IGeneral.Update(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Update
		return this.Update(Condition);
	}

	private void frmShopAccountClosing_Activated(object sender, EventArgs e)
	{
		try
		{
			ModUtlGlobalFunctions.SetShopComboOnMDI(ShowShopCombo: true);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmSuppAccountClosing_FormClosing(object sender, FormClosingEventArgs e)
	{
		ModUtlVariables.gblnShowHelp = false;
	}

	private void frmShopAccountClosing_KeyDown(object sender, KeyEventArgs e)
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
			else
			{
				if (e.Control & (e.KeyCode == Keys.E))
				{
					return;
				}
				if (e.Control & (e.KeyCode == Keys.X))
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
							Help.ShowHelp(this, Application.StartupPath + "\\Help\\CandelaHelp.chm", HelpNavigator.KeywordIndex, "Supplier Account Closing");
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
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmShopAccountClosing_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			FillCombos();
			GetAllRecords();
			ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
			Search_Supplier();
			if (cmbSupplierName.SelectedIndex == 0)
			{
				btnSave.Enabled = false;
			}
			else
			{
				btnSave.Enabled = true;
			}
			dtClosingDate.Value = CBOCollectionDAL.GetServerDateTime();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmShopAccountClosing_Resize(object sender, EventArgs e)
	{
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
				ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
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
			mobjModelSuppAcctClosing = null;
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
			throw ex2;
		}
	}

	private void cmbSupplierName_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (cmbSupplierName.SelectedIndex <= 0)
			{
				btnSave.Enabled = false;
				dtClosingDate.Enabled = false;
				txtClosingBalance.Enabled = true;
				txtComments.Enabled = false;
				GetAllRecords();
				ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
			}
			else
			{
				btnUpdate.Enabled = false;
				dtClosingDate.Enabled = true;
				txtComments.Enabled = true;
				getClosingBalance();
				GetAllRecords();
				ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
			}
			ModUtlVariables.gObjToolTip.SetToolTip(cmbSupplierName, cmbSupplierName.Text);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void dtClosingDate_Leave(object sender, EventArgs e)
	{
		try
		{
			getClosingBalance();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private object getClosingBalance()
	{
		try
		{
			DateTime date = dtClosingDate.Value.Date;
			double num = default(double);
			double num2 = default(double);
			double num3 = default(double);
			double num4 = default(double);
			if (getLastClosing())
			{
				txtClosingBalance.Enabled = true;
				vLastClosing = Convert.ToDateTime(global::Utility.Utility.GetSystemConfigurationValue("Business_Start_Date"));
				vClosingBalance = 0.0;
				string strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("SELECT SUM(amount) AS payment_amount, (SELECT SUM(amount) AS return_amount From tblSupplierAccounts WHERE (supplier_id = '", cmbSupplierName.SelectedValue), "') AND (transaction_type = 'Return') AND ( convert(varchar , left(tranaction_date, 11 ) , 102) between CONVERT(DATETIME, '"), Strings.Format(vLastClosing, "yyyy-MM-dd")), "', 102) and CONVERT(DATETIME, '"), Strings.Format(date, "yyyy-MM-dd")), "', 102))) AS return_amount,"), " (SELECT SUM(amount) AS return_amount From tblSupplierAccounts WHERE (supplier_id = '"), cmbSupplierName.SelectedValue), "') AND (transaction_type = 'Receipts') AND (convert(varchar , left(tranaction_date, 11 ) , 102) between CONVERT(DATETIME, '"), Strings.Format(vLastClosing, "yyyy-MM-dd")), "', 102) and CONVERT(DATETIME, '"), Strings.Format(date, "yyyy-MM-dd")), "', 102))) AS receipts_amount,"), " ( SELECT  SUM(invoice_amount+ isnull(adjustment_amount,0) + isnull(sales_tax,0)) AS purchase_amount "), " From tblSupplierInvoice"), " WHERE (supplier_id = '"), cmbSupplierName.SelectedValue), "') AND ( convert( datetime,convert(varchar , left(invoice_date, 11 ) , 102),102) BETWEEN CONVERT(DateTime, '"), Strings.Format(vLastClosing, "yyyy-MM-dd")), "', 102) AND CONVERT(DateTime,'"), Strings.Format(date, "yyyy-MM-dd")), "', 102)) AND (payment_mode = 'Credit'))  AS purchase_amount"), " From tblSupplierAccounts"), " WHERE (supplier_id = '"), cmbSupplierName.SelectedValue), "') AND (transaction_type = 'Payment') AND (convert(datetime, convert(varchar , left(tranaction_date, 11 ) , 102),102) between CONVERT(DateTime, '"), Strings.Format(vLastClosing, "yyyy-MM-dd")), "', 102) and CONVERT(DateTime, '"), Strings.Format(date, "yyyy-MM-dd")), "', 102))"));
				DataRow dataRow = new DALReports().ReturnDataRow(strSql);
				if (dataRow != null)
				{
					if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow["purchase_amount"])))
					{
						num = Conversion.Val(dataRow["purchase_amount"].ToString());
					}
					if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow["payment_amount"])))
					{
						num2 = Conversion.Val(dataRow["payment_amount"].ToString());
					}
					if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow["return_amount"])))
					{
						num3 = Conversion.Val(dataRow["return_amount"].ToString());
					}
					if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow["receipts_amount"])))
					{
						num4 = Conversion.Val(dataRow["receipts_amount"].ToString());
					}
					vClosingBalance = num - num2 - (0.0 - num3) + (0.0 - num4) + vClosingBalance;
					if (vClosingBalance != 0.0)
					{
						txtClosingBalance.Text = Conversions.ToString(vClosingBalance);
					}
					if (vClosingBalance == 0.0)
					{
						txtClosingBalance.Enabled = true;
					}
					else
					{
						txtClosingBalance.Enabled = false;
					}
				}
			}
			else
			{
				vLastClosing = vLastClosing.AddDays(1.0).Date;
				string strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("SELECT SUM(amount) AS payment_amount, (SELECT SUM(amount) AS return_amount From tblSupplierAccounts WHERE (supplier_id = '", cmbSupplierName.SelectedValue), "') AND (transaction_type = 'Return') AND ( convert(varchar , left(tranaction_date, 11 ) , 102) between CONVERT(DATETIME, '"), Strings.Format(vLastClosing, "yyyy-MM-dd")), "', 102) and CONVERT(DATETIME, '"), Strings.Format(date, "yyyy-MM-dd")), "', 102))) AS return_amount,"), " (SELECT SUM(amount) AS return_amount From tblSupplierAccounts WHERE (supplier_id = '"), cmbSupplierName.SelectedValue), "') AND (transaction_type = 'Receipts') AND (convert(varchar , left(tranaction_date, 11 ) , 102) between CONVERT(DATETIME, '"), Strings.Format(vLastClosing, "yyyy-MM-dd")), "', 102) and CONVERT(DATETIME, '"), Strings.Format(date, "yyyy-MM-dd")), "', 102))) AS receipts_amount,"), " ( SELECT  SUM(invoice_amount + isnull(adjustment_amount , 0) + isnull(LoadingExp,0) + isnull(FreightExp,0) + isnull(OtherExp,0) + IsNull(sales_tax,0)) AS purchase_amount "), " From tblSupplierInvoice"), " WHERE (supplier_id = '"), cmbSupplierName.SelectedValue), "') AND ( convert(datetime, convert(varchar , left(invoice_date, 11 ) , 102),102) BETWEEN CONVERT(DateTime, '"), Strings.Format(vLastClosing, "yyyy-MM-dd")), "', 102) AND CONVERT(DateTime,'"), Strings.Format(date, "yyyy-MM-dd")), "', 102)) AND (payment_mode = 'Credit'))  AS purchase_amount"), " From tblSupplierAccounts"), " WHERE (supplier_id = '"), cmbSupplierName.SelectedValue), "') AND (transaction_type = 'Payment') AND (convert(datetime, convert(varchar , left(tranaction_date, 11 ) , 102),102) between CONVERT(DateTime, '"), Strings.Format(vLastClosing, "yyyy-MM-dd")), "', 102) and CONVERT(DateTime, '"), Strings.Format(date, "yyyy-MM-dd")), "', 102))"));
				DataRow dataRow2 = new DALReports().ReturnDataRow(strSql);
				if (dataRow2 != null)
				{
					if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow2["purchase_amount"])))
					{
						num = Conversion.Val(dataRow2["purchase_amount"].ToString());
					}
					if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow2["payment_amount"])))
					{
						num2 = Conversion.Val(dataRow2["payment_amount"].ToString());
					}
					if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow2["return_amount"])))
					{
						num3 = Conversion.Val(dataRow2["return_amount"].ToString());
					}
					if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow2["receipts_amount"])))
					{
						num4 = Conversion.Val(dataRow2["receipts_amount"].ToString());
					}
					txtClosingBalance.Text = Conversions.ToString(num - num2 - (0.0 - num3) + (0.0 - num4) + vClosingBalance);
					txtClosingBalance.Enabled = false;
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		object result = default(object);
		return result;
	}

	private bool getLastClosing()
	{
		try
		{
			vLastClosing = DateTime.MinValue;
			string text = "SELECT  closing_date AS last_closing_date,closing_balance From tblSupplierClosingBalance";
			text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text + " WHERE (closing_id = (SELECT     MAX(closing_id) AS last_closing_id From tblSupplierClosingBalance WHERE (supplier_id = '", cmbSupplierName.SelectedValue), "')))"));
			DataRow dataRow = new DALReports().ReturnDataRow(text);
			if (dataRow == null)
			{
				return true;
			}
			vLastClosing = Conversions.ToDate(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow["last_closing_date"])), CBOCollectionDAL.GetServerDateTime(), RuntimeHelpers.GetObjectValue(dataRow["last_closing_date"])));
			vClosingBalance = Conversions.ToDouble(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow["closing_balance"])), 0, RuntimeHelpers.GetObjectValue(dataRow["closing_balance"])));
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

	private void txtClosingBalance_Leave(object sender, EventArgs e)
	{
		if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtClosingBalance.Text.Trim(), string.Empty, TextCompare: false) == 0)
		{
			txtClosingBalance.Text = Conversions.ToString(0);
		}
	}

	private void Search_Supplier()
	{
		try
		{
			DataTable all = new SupplierDAL().GetAll("DeActive");
			DataRow dataRow = all.NewRow();
			dataRow["Supplier ID"] = 0;
			dataRow["Supplier Name"] = ModUtlVariables.gstrComboZeroIndexString;
			all.Rows.InsertAt(dataRow, 0);
			cmbSupplierName.DisplayMember = "Supplier Name";
			cmbSupplierName.ValueMember = "Supplier ID";
			cmbSupplierName.DataSource = all;
			AutoCompleteStringCollection autoCompleteStringCollection = new AutoCompleteStringCollection();
			foreach (DataRow row in all.Rows)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(row["Supplier ID"], 0, TextCompare: false))
				{
					autoCompleteStringCollection.Add(Conversions.ToString(row["Supplier Name"]));
				}
			}
			cmbSupplierName.AutoCompleteCustomSource = autoCompleteStringCollection;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}
}
