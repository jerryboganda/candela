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
public class frmCustomerAccountClosing : Form, IGeneral
{
	private enum EnumGrid
	{
		MemberName,
		ClosingDate,
		ClosingBalance,
		Comments,
		MemberID
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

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

	[AccessedThroughProperty("TabCAC")]
	private TabControl _TabCAC;

	[AccessedThroughProperty("TabPgCAC")]
	private TabPage _TabPgCAC;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("dtpClosingDate")]
	private DateTimePicker _dtpClosingDate;

	[AccessedThroughProperty("lblComments")]
	private Label _lblComments;

	[AccessedThroughProperty("lblClosingBalance")]
	private Label _lblClosingBalance;

	[AccessedThroughProperty("lblClosingDate")]
	private Label _lblClosingDate;

	[AccessedThroughProperty("txtComments")]
	private TextBox _txtComments;

	[AccessedThroughProperty("lblCustomerNo")]
	private Label _lblCustomerNo;

	[AccessedThroughProperty("txtClosingBalance")]
	private TextBox _txtClosingBalance;

	[AccessedThroughProperty("cmbMember")]
	private ComboBox _cmbMember;

	[AccessedThroughProperty("ToolStrip2")]
	private ToolStrip _ToolStrip2;

	[AccessedThroughProperty("ToolStripSplitButton1")]
	private ToolStripSplitButton _ToolStripSplitButton1;

	[AccessedThroughProperty("btnCustomerDefinition")]
	private ToolStripMenuItem _btnCustomerDefinition;

	private NameValueCollection mobjControlList;

	private CustomerAccountClosing mobjModel;

	private int intPkId;

	private DateTime vLastClosing;

	private double vClosingAmount;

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

	internal virtual TabControl TabCAC
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabCAC;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabCAC = value;
		}
	}

	internal virtual TabPage TabPgCAC
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgCAC;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgCAC = value;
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

	internal virtual DateTimePicker dtpClosingDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpClosingDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = dtpClosingDate_ValueChanged;
			if (_dtpClosingDate != null)
			{
				_dtpClosingDate.Leave -= value2;
			}
			_dtpClosingDate = value;
			if (_dtpClosingDate != null)
			{
				_dtpClosingDate.Leave += value2;
			}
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

	internal virtual Label lblClosingBalance
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblClosingBalance;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblClosingBalance = value;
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

	internal virtual Label lblCustomerNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblCustomerNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblCustomerNo = value;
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
			_txtClosingBalance = value;
		}
	}

	internal virtual ComboBox cmbMember
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbMember;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cmbMember_SelectedIndexChanged;
			if (_cmbMember != null)
			{
				_cmbMember.SelectedIndexChanged -= value2;
			}
			_cmbMember = value;
			if (_cmbMember != null)
			{
				_cmbMember.SelectedIndexChanged += value2;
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

	internal virtual ToolStripMenuItem btnCustomerDefinition
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnCustomerDefinition;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnCustomerDefinition_Click;
			if (_btnCustomerDefinition != null)
			{
				_btnCustomerDefinition.Click -= value2;
			}
			_btnCustomerDefinition = value;
			if (_btnCustomerDefinition != null)
			{
				_btnCustomerDefinition.Click += value2;
			}
		}
	}

	public frmCustomerAccountClosing()
	{
		base.FormClosing += frmCustomerAccountClosing_FormClosing;
		base.KeyDown += frmCustomerAccountClosing_KeyDown;
		base.Load += frmCustomerAccountClosing_Load;
		base.Resize += frmCustomerAccountClosing_Resize;
		base.Activated += frmCustomerAccountClosing_Activated;
		__ENCAddToList(this);
		intPkId = 0;
		vClosingAmount = 0.0;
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
		this.TabCAC = new System.Windows.Forms.TabControl();
		this.TabPgCAC = new System.Windows.Forms.TabPage();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.cmbMember = new System.Windows.Forms.ComboBox();
		this.txtClosingBalance = new System.Windows.Forms.TextBox();
		this.dtpClosingDate = new System.Windows.Forms.DateTimePicker();
		this.lblComments = new System.Windows.Forms.Label();
		this.lblClosingBalance = new System.Windows.Forms.Label();
		this.lblClosingDate = new System.Windows.Forms.Label();
		this.txtComments = new System.Windows.Forms.TextBox();
		this.lblCustomerNo = new System.Windows.Forms.Label();
		this.ToolStrip2 = new System.Windows.Forms.ToolStrip();
		this.ToolStripSplitButton1 = new System.Windows.Forms.ToolStripSplitButton();
		this.btnCustomerDefinition = new System.Windows.Forms.ToolStripMenuItem();
		this.Panel1.SuspendLayout();
		this.TabCAC.SuspendLayout();
		this.TabPgCAC.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.GroupBox1.SuspendLayout();
		this.ToolStrip2.SuspendLayout();
		this.SuspendLayout();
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
		System.Drawing.Point location = new System.Drawing.Point(2, 556);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		System.Drawing.Size size = new System.Drawing.Size(1024, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 0;
		System.Windows.Forms.Button button = this.btnExit;
		location = new System.Drawing.Point(965, 0);
		button.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button2 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button2.Size = size;
		this.btnExit.TabIndex = 5;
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
		this.btnFirst.TabStop = false;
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
		this.btnPrevious.TabIndex = 0;
		this.btnPrevious.TabStop = false;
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
		System.Windows.Forms.Button button11 = this.btnNext;
		location = new System.Drawing.Point(120, 0);
		button11.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button12 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button12.Size = size;
		this.btnNext.TabIndex = 0;
		this.btnNext.TabStop = false;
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
		this.btnLast.TabIndex = 0;
		this.btnLast.TabStop = false;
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
		this.TabCAC.Controls.Add(this.TabPgCAC);
		System.Windows.Forms.TabControl tabCAC = this.TabCAC;
		location = new System.Drawing.Point(0, 0);
		tabCAC.Location = location;
		System.Windows.Forms.TabControl tabCAC2 = this.TabCAC;
		margin = new System.Windows.Forms.Padding(0);
		tabCAC2.Margin = margin;
		this.TabCAC.Name = "TabCAC";
		System.Windows.Forms.TabControl tabCAC3 = this.TabCAC;
		location = new System.Drawing.Point(0, 0);
		tabCAC3.Padding = location;
		this.TabCAC.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabCAC4 = this.TabCAC;
		size = new System.Drawing.Size(1028, 555);
		tabCAC4.Size = size;
		this.TabCAC.TabIndex = 1;
		this.TabPgCAC.Controls.Add(this.GroupBox2);
		this.TabPgCAC.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPgCAC = this.TabPgCAC;
		location = new System.Drawing.Point(4, 22);
		tabPgCAC.Location = location;
		System.Windows.Forms.TabPage tabPgCAC2 = this.TabPgCAC;
		margin = new System.Windows.Forms.Padding(0);
		tabPgCAC2.Margin = margin;
		this.TabPgCAC.Name = "TabPgCAC";
		System.Windows.Forms.TabPage tabPgCAC3 = this.TabPgCAC;
		size = new System.Drawing.Size(1020, 529);
		tabPgCAC3.Size = size;
		this.TabPgCAC.TabIndex = 0;
		this.TabPgCAC.Text = "Customer Account Closing";
		this.TabPgCAC.UseVisualStyleBackColor = true;
		this.GroupBox2.Controls.Add(this.grdAllRecords);
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox2;
		location = new System.Drawing.Point(9, 211);
		groupBox.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox2;
		size = new System.Drawing.Size(996, 311);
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
		location = new System.Drawing.Point(3, 40);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(986, 265);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 0;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.Tag = "NotSearchScreen";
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
		this.GroupBox1.Controls.Add(this.cmbMember);
		this.GroupBox1.Controls.Add(this.txtClosingBalance);
		this.GroupBox1.Controls.Add(this.dtpClosingDate);
		this.GroupBox1.Controls.Add(this.lblComments);
		this.GroupBox1.Controls.Add(this.lblClosingBalance);
		this.GroupBox1.Controls.Add(this.lblClosingDate);
		this.GroupBox1.Controls.Add(this.txtComments);
		this.GroupBox1.Controls.Add(this.lblCustomerNo);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox1;
		location = new System.Drawing.Point(9, 6);
		groupBox3.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox1;
		size = new System.Drawing.Size(996, 199);
		groupBox4.Size = size;
		this.GroupBox1.TabIndex = 0;
		this.GroupBox1.TabStop = false;
		this.cmbMember.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbMember.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cmbMember;
		location = new System.Drawing.Point(113, 19);
		comboBox.Location = location;
		this.cmbMember.Name = "cmbMember";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbMember;
		size = new System.Drawing.Size(187, 21);
		comboBox2.Size = size;
		this.cmbMember.TabIndex = 11;
		this.cmbMember.Tag = "IsRequired";
		System.Windows.Forms.TextBox textBox = this.txtClosingBalance;
		location = new System.Drawing.Point(114, 73);
		textBox.Location = location;
		this.txtClosingBalance.MaxLength = 9;
		this.txtClosingBalance.Name = "txtClosingBalance";
		System.Windows.Forms.TextBox textBox2 = this.txtClosingBalance;
		size = new System.Drawing.Size(186, 20);
		textBox2.Size = size;
		this.txtClosingBalance.TabIndex = 13;
		this.txtClosingBalance.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.dtpClosingDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpClosingDate;
		location = new System.Drawing.Point(114, 47);
		dateTimePicker.Location = location;
		this.dtpClosingDate.Name = "dtpClosingDate";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpClosingDate;
		size = new System.Drawing.Size(186, 20);
		dateTimePicker2.Size = size;
		this.dtpClosingDate.TabIndex = 12;
		this.dtpClosingDate.Tag = "IsRequired";
		System.Windows.Forms.Label label = this.lblComments;
		location = new System.Drawing.Point(8, 102);
		label.Location = location;
		this.lblComments.Name = "lblComments";
		System.Windows.Forms.Label label2 = this.lblComments;
		size = new System.Drawing.Size(100, 15);
		label2.Size = size;
		this.lblComments.TabIndex = 8;
		this.lblComments.Text = "Comments";
		System.Windows.Forms.Label label3 = this.lblClosingBalance;
		location = new System.Drawing.Point(8, 76);
		label3.Location = location;
		this.lblClosingBalance.Name = "lblClosingBalance";
		System.Windows.Forms.Label label4 = this.lblClosingBalance;
		size = new System.Drawing.Size(100, 15);
		label4.Size = size;
		this.lblClosingBalance.TabIndex = 7;
		this.lblClosingBalance.Text = "Closing Balance";
		System.Windows.Forms.Label label5 = this.lblClosingDate;
		location = new System.Drawing.Point(8, 47);
		label5.Location = location;
		this.lblClosingDate.Name = "lblClosingDate";
		System.Windows.Forms.Label label6 = this.lblClosingDate;
		size = new System.Drawing.Size(100, 15);
		label6.Size = size;
		this.lblClosingDate.TabIndex = 6;
		this.lblClosingDate.Text = "Closing Date";
		System.Windows.Forms.TextBox textBox3 = this.txtComments;
		location = new System.Drawing.Point(114, 99);
		textBox3.Location = location;
		this.txtComments.MaxLength = 250;
		this.txtComments.Multiline = true;
		this.txtComments.Name = "txtComments";
		System.Windows.Forms.TextBox textBox4 = this.txtComments;
		size = new System.Drawing.Size(186, 93);
		textBox4.Size = size;
		this.txtComments.TabIndex = 14;
		System.Windows.Forms.Label label7 = this.lblCustomerNo;
		location = new System.Drawing.Point(8, 20);
		label7.Location = location;
		this.lblCustomerNo.Name = "lblCustomerNo";
		System.Windows.Forms.Label label8 = this.lblCustomerNo;
		size = new System.Drawing.Size(100, 15);
		label8.Size = size;
		this.lblCustomerNo.TabIndex = 0;
		this.lblCustomerNo.Text = "Customer No";
		this.ToolStrip2.BackColor = System.Drawing.Color.FromArgb(201, 222, 250);
		this.ToolStrip2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
		this.ToolStrip2.Dock = System.Windows.Forms.DockStyle.None;
		this.ToolStrip2.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
		this.ToolStrip2.Items.AddRange(new System.Windows.Forms.ToolStripItem[1] { this.ToolStripSplitButton1 });
		System.Windows.Forms.ToolStrip toolStrip = this.ToolStrip2;
		location = new System.Drawing.Point(689, 0);
		toolStrip.Location = location;
		this.ToolStrip2.Name = "ToolStrip2";
		System.Windows.Forms.ToolStrip toolStrip2 = this.ToolStrip2;
		size = new System.Drawing.Size(92, 39);
		toolStrip2.Size = size;
		this.ToolStrip2.TabIndex = 59;
		this.ToolStrip2.Text = "ToolStrip2";
		this.ToolStripSplitButton1.AutoSize = false;
		this.ToolStripSplitButton1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
		this.ToolStripSplitButton1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
		this.ToolStripSplitButton1.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[1] { this.btnCustomerDefinition });
		this.ToolStripSplitButton1.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.ToolStripSplitButton1.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
		this.ToolStripSplitButton1.ImageTransparentColor = System.Drawing.Color.Red;
		this.ToolStripSplitButton1.Name = "ToolStripSplitButton1";
		System.Windows.Forms.ToolStripSplitButton toolStripSplitButton = this.ToolStripSplitButton1;
		size = new System.Drawing.Size(58, 36);
		toolStripSplitButton.Size = size;
		this.ToolStripSplitButton1.Text = "ToolStripSplitButton1";
		this.ToolStripSplitButton1.ToolTipText = "Related Operations";
		this.btnCustomerDefinition.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.btnCustomerDefinition.Name = "btnCustomerDefinition";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem = this.btnCustomerDefinition;
		size = new System.Drawing.Size(223, 22);
		toolStripMenuItem.Size = size;
		this.btnCustomerDefinition.Text = "Customer Definition";
		this.AccessibleDescription = "True";
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		size = new System.Drawing.Size(1028, 744);
		this.ClientSize = size;
		this.Controls.Add(this.TabCAC);
		this.Controls.Add(this.Panel1);
		this.KeyPreview = true;
		this.Name = "frmCustomerAccountClosing";
		this.Text = "Customer Account Closing";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.Panel1.ResumeLayout(false);
		this.Panel1.PerformLayout();
		this.TabCAC.ResumeLayout(false);
		this.TabPgCAC.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.ToolStrip2.ResumeLayout(false);
		this.ToolStrip2.PerformLayout();
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdAllRecords", grdAllRecords);
			grdAllRecords.RootTable.Columns[4].FormatString = string.Empty;
			grdAllRecords.RootTable.Columns[4].Visible = false;
			grdAllRecords.RootTable.Columns[2].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[2].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[1].FormatString = Conversions.ToString(global::Utility.Utility.gstrDisplayDateFormat);
			grdAllRecords.RootTable.Columns[0].Width = 200;
			grdAllRecords.RootTable.Columns[1].Width = 90;
			grdAllRecords.RootTable.Columns[2].Width = 90;
			grdAllRecords.RootTable.Columns[3].Width = 560;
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
			cmbMember.Enabled = true;
			dtpClosingDate.Enabled = true;
			txtComments.Enabled = true;
			if (((((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2)) && Conversions.ToDouble(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f")) != 1.0) ? true : false) && Mode != global::Utility.Utility.EnumDataMode.Disabled)
			{
				ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
				btnNew.Enabled = false;
				return;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Disabled.ToString(), TextCompare: false) == 0)
			{
				dtpClosingDate.Checked = false;
				txtClosingBalance.Text = "";
				txtComments.Text = "";
				dtpClosingDate.Enabled = false;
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
					else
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
					txtClosingBalance.Enabled = false;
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
			string left = global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f");
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "1", TextCompare: false) != 0 && ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2) ? true : false)
			{
				cmbMember.SelectedIndex = 0;
				dtpClosingDate.Checked = false;
				txtClosingBalance.Text = "";
				txtComments.Text = "";
				dtpClosingDate.Enabled = false;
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
				if (IsValidate())
				{
					DialogResult dialogResult = DialogResult.Yes;
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgDelete"), MessageBoxDefaultButton.Button2);
					if (dialogResult == DialogResult.Yes && new CustomerAccountClosingDAL().Deleted(mobjModel))
					{
						int num = grdAllRecords.Row;
						GetAllRecords();
						ApplySecurity(global::Utility.Utility.EnumDataMode.New);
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
				getClosingBalance();
				if ((grdAllRecords.RecordCount == 0 && Conversion.Val(txtClosingBalance.Text) == 0.0) ? true : false)
				{
					txtClosingBalance.Enabled = true;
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
			string strSql = "SELECT member_name, member_id, member_type_id From tblMemberInfo WHERE     (allow_credit= '1') and (shop_id =" + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + ") ORDER BY tblMemberInfo.member_name ";
			cmbMember.DisplayMember = "member_name";
			cmbMember.ValueMember = "member_id";
			DataTable dataTable = new DALReports().GetDataTable(strSql);
			DataRow dataRow = dataTable.NewRow();
			dataRow["member_name"] = ModUtlGlobalFunctions.GetMessageString("gstrComboZeroIndexString");
			dataRow["member_id"] = 0;
			dataTable.Rows.InsertAt(dataRow, 0);
			cmbMember.DataSource = dataTable;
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
		try
		{
			if (mobjModel == null)
			{
				mobjModel = new CustomerAccountClosing();
			}
			CustomerAccountClosing customerAccountClosing = mobjModel;
			customerAccountClosing.MemberClosingID = intPkId;
			customerAccountClosing.Customer = new Customer();
			customerAccountClosing.Customer.MemberID = Conversions.ToInteger(cmbMember.SelectedValue);
			CustomerAccountClosing customerAccountClosing2 = customerAccountClosing;
			DateTime closingDate = new DateTime(dtpClosingDate.Value.Year, dtpClosingDate.Value.Month, dtpClosingDate.Value.Day, 23, 59, 59);
			customerAccountClosing2.ClosingDate = closingDate;
			customerAccountClosing.Shop = new Shop();
			customerAccountClosing.Shop.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
			customerAccountClosing.ClosingBalance = Conversions.ToDouble(txtClosingBalance.Text.Trim());
			customerAccountClosing.Comments = txtComments.Text.Trim();
			if (global::Utility.Utility.gblnMultiCurrencyON)
			{
				customerAccountClosing.ExchanageRate = ModUtlVariables.ExchangeRate;
			}
			customerAccountClosing.ActivityLog = new ActivityLog();
			customerAccountClosing.ActivityLog.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
			customerAccountClosing.ActivityLog.ScreenTitle = Text;
			customerAccountClosing.ActivityLog.LogGroup = "Shop Activities";
			customerAccountClosing.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
			customerAccountClosing.ActivityLog.Source = "Customer Acount Closing";
			customerAccountClosing = null;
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
			string empty = string.Empty;
			empty = ((!Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(cmbMember.SelectedValue, 0, TextCompare: false)) ? Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" SELECT     tblMemberInfo.member_name [Customer Name], tblMemberClosing.closing_date [Closing Date], tblMemberClosing.closing_balance [Closing Balance] , tblMemberClosing.comments as Comments, tblMemberClosing.member_id FROM tblMemberClosing INNER JOIN tblMemberInfo ON tblMemberClosing.member_id = tblMemberInfo.member_id  and tblMemberClosing.shop_id = tblMemberInfo.shop_id  Where (tblMemberClosing.member_id = '", cmbMember.SelectedValue), "') and tblMemberClosing.shop_id= "), ModUtlVariables.gObjUserInfo.ShopInfo.ShopID), "")) : (" SELECT     tblMemberInfo.member_name [Customer Name], tblMemberClosing.closing_date [Closing Date] ,  tblMemberClosing.closing_balance [Closing Balance], tblMemberClosing.comments as Comments, tblMemberClosing.member_id FROM tblMemberClosing INNER JOIN tblMemberInfo ON tblMemberClosing.member_id = tblMemberInfo.member_id  and tblMemberClosing.shop_id = tblMemberInfo.shop_id Where (tblMemberClosing.shop_id = '" + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + "') "));
			DataTable dataTable = new DALReports().GetDataTable(empty);
			if (dataTable.Rows.Count == 0)
			{
				txtClosingBalance.Enabled = true;
			}
			grdAllRecords.DataSource = dataTable;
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

	public bool IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		try
		{
			getLastClosing();
			if ((Mode == global::Utility.Utility.EnumDataMode.New) | (Mode == global::Utility.Utility.EnumDataMode.Edit))
			{
				if (cmbMember.SelectedIndex == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrValueRequired"));
					cmbMember.Focus();
					return false;
				}
				if (!dtpClosingDate.Checked)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrValueRequired"));
					dtpClosingDate.Checked = true;
					dtpClosingDate.Focus();
					return false;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtClosingBalance.Text.Trim(), string.Empty, TextCompare: false) == 0)
				{
					txtClosingBalance.Text = Conversions.ToString(0);
				}
				else
				{
					if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtClosingBalance.Text.Trim(), string.Empty, TextCompare: false) != 0) & !Versioned.IsNumeric(txtClosingBalance.Text.Trim()))
					{
						ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgWrongInput"));
						txtClosingBalance.Focus();
						return false;
					}
					if (DateTime.Compare(dtpClosingDate.Value.Date, vLastClosing.Date) <= 0)
					{
						ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgClosingDateGrThanLastClosing_Cust"));
						dtpClosingDate.Focus();
						return false;
					}
					if (!global::Utility.Utility.IsNonReplicatedShop(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) & ((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2)))
					{
						ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgadmincantclosecustomeraccount"));
						cmbMember.Focus();
						return false;
					}
					if (DateTime.Compare(vLastClosing, Convert.ToDateTime(global::Utility.Utility.GetSystemConfigurationValue("Business_Start_Date"))) == 0)
					{
						DateTime minReceiptDate = GetMinReceiptDate();
						DateTime minSaleDate = GetMinSaleDate();
						if (DateTime.Compare(minSaleDate, Conversions.ToDate("1900-01-01")) != 0 && DateTime.Compare(dtpClosingDate.Value.Date, minSaleDate.Date) >= 0)
						{
							ModUtlGlobalFunctions.ShowValidationMessage("Customer account opening date must be less than his/her very first sale date '" + Conversions.ToString(minSaleDate.Date) + "'");
							dtpClosingDate.Focus();
							return false;
						}
						if (DateTime.Compare(minReceiptDate, Conversions.ToDate("1900-01-01")) != 0 && DateTime.Compare(dtpClosingDate.Value.Date, minReceiptDate.Date) >= 0)
						{
							ModUtlGlobalFunctions.ShowValidationMessage("Customer account opening date must be less than his/her very first customer receipt date '" + Conversions.ToString(minReceiptDate.Date) + "'");
							dtpClosingDate.Focus();
							return false;
						}
					}
				}
			}
			else if (Mode == global::Utility.Utility.EnumDataMode.Disabled && cmbMember.SelectedIndex == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgInvalidCustomer"));
				cmbMember.Focus();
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

	private DateTime GetMinSaleDate()
	{
		DateTime result = default(DateTime);
		try
		{
			string strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat("Select min(sale_date) from tblsales where shop_id = " + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID), " and member_id = "), cmbMember.SelectedValue));
			DataRow dataRow = new DALReports().ReturnDataRow(strSql);
			if (dataRow != null && Strings.Len(dataRow[0].ToString()) > 0)
			{
				result = Conversions.ToDate(dataRow[0].ToString());
				return result;
			}
			result = Convert.ToDateTime("1900-01-01");
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private DateTime GetMinReceiptDate()
	{
		DateTime result = default(DateTime);
		try
		{
			string strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat("Select min(transaction_date) from tblmemberreceipts where shop_id = " + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID), " and member_id = "), cmbMember.SelectedValue));
			DataRow dataRow = new DALReports().ReturnDataRow(strSql);
			if (dataRow != null && Strings.Len(dataRow[0].ToString()) > 0)
			{
				result = Conversions.ToDate(dataRow[0].ToString());
				return result;
			}
			result = Convert.ToDateTime("1900-01-01");
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public void ReSetControls(string Condition = "")
	{
		try
		{
			intPkId = 0;
			dtpClosingDate.Checked = true;
			dtpClosingDate.Value = CBOCollectionDAL.GetServerDateTime();
			txtClosingBalance.Text = Conversions.ToString(0);
			dtpClosingDate_ValueChanged(null, null);
			txtComments.Text = string.Empty;
			cmbMember.Focus();
			vLastClosing = DateTime.MinValue;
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
				if (dialogResult == DialogResult.Yes && new CustomerAccountClosingDAL().Add(mobjModel))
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

	private void frmCustomerAccountClosing_Activated(object sender, EventArgs e)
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

	private void frmCustomerAccountClosing_FormClosing(object sender, FormClosingEventArgs e)
	{
		ModUtlVariables.gblnShowHelp = false;
	}

	private void frmCustomerAccountClosing_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.Control & (e.KeyCode == Keys.S))
			{
				if (btnSave.Enabled)
				{
					Save();
				}
				return;
			}
			if (e.Control & (e.KeyCode == Keys.D))
			{
				if (btnDelete.Enabled)
				{
					Delete();
				}
				return;
			}
			if (e.Control & (e.KeyCode == Keys.N))
			{
				if (btnNew.Enabled)
				{
					ReSetControls("Save");
					ApplySecurity(global::Utility.Utility.EnumDataMode.New);
					if ((grdAllRecords.RecordCount == 0 && Conversion.Val(txtClosingBalance.Text) == 0.0) ? true : false)
					{
						txtClosingBalance.Enabled = true;
					}
				}
				return;
			}
			if (e.Control & (e.KeyCode == Keys.E))
			{
				btnSave.Enabled = false;
				btnNew.Enabled = true;
				if (mobjControlList["btnDelete"] == null)
				{
					btnDelete.Enabled = false;
				}
				else
				{
					btnDelete.Enabled = true;
				}
				btnCancel.Enabled = false;
				grdAllRecords.Enabled = true;
				return;
			}
			if ((e.KeyCode == Keys.H && e.Control) ? true : false)
			{
				try
				{
					ModUtlVariables.gblnShowHelp = false;
					if (File.Exists(Application.StartupPath + "\\Help\\CandelaHelp.chm"))
					{
						Help.ShowHelp(this, Application.StartupPath + "\\Help\\CandelaHelp.chm", HelpNavigator.KeywordIndex, "Customer Account Opening");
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
			if ((e.Control & (e.KeyCode == Keys.X)) && btnExit.Enabled)
			{
				Close();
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

	private void frmCustomerAccountClosing_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			FillCombos();
			GetAllRecords();
			ReSetControls();
			ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmCustomerAccountClosing_Resize(object sender, EventArgs e)
	{
	}

	private void btnSave_Click(object sender, EventArgs e)
	{
		try
		{
			Button button = (Button)sender;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnNew.Name, TextCompare: false) == 0)
			{
				ReSetControls("Save");
				ApplySecurity(global::Utility.Utility.EnumDataMode.New);
				if ((grdAllRecords.RecordCount == 0 && Conversion.Val(txtClosingBalance.Text) == 0.0) ? true : false)
				{
					txtClosingBalance.Enabled = true;
				}
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnSave.Name, TextCompare: false) == 0)
			{
				Save();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnDelete.Name, TextCompare: false) == 0)
			{
				Delete();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnCancel.Name, TextCompare: false) == 0)
			{
				btnSave.Enabled = false;
				btnNew.Enabled = true;
				if (mobjControlList["btnDelete"] == null)
				{
					btnDelete.Enabled = false;
				}
				else
				{
					btnDelete.Enabled = true;
				}
				btnCancel.Enabled = false;
				grdAllRecords.Enabled = true;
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

	private void dtpClosingDate_ValueChanged(object sender, EventArgs e)
	{
		try
		{
			getClosingBalance();
			if ((grdAllRecords.RecordCount == 0 && Conversion.Val(txtClosingBalance.Text) == 0.0) ? true : false)
			{
				txtClosingBalance.Enabled = true;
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

	private object getClosingBalance()
	{
		try
		{
			string empty = string.Empty;
			DateTime date = dtpClosingDate.Value.Date;
			if (getLastClosing())
			{
				txtClosingBalance.Enabled = true;
				txtClosingBalance.Text = Conversions.ToString(0);
				vLastClosing = Convert.ToDateTime(global::Utility.Utility.GetSystemConfigurationValue("Business_Start_Date"));
				empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(" SELECT SUM(NT_amount) AS totalSales, (SELECT     SUM(amount) AS total_receipts From tblMemberReceipts WHERE (transaction_type = '" + global::Utility.Utility.EnumTransactionType.CustReceipt, "') AND (member_id = "), cmbMember.SelectedValue), ") and (MemberShop_Id = "), ModUtlVariables.gObjUserInfo.ShopInfo.ShopID), ") AND "), " (convert(Datetime,Replace(CONVERT(varchar(11), transaction_date, 106),' ','-')) BETWEEN '"), Strings.Format(vLastClosing.AddDays(1.0), "dd-MMM-yyyy")), "' AND  '"), Strings.Format(date, "dd-MMM-yyyy")), "'))  "), " AS total_receipts,"), " (SELECT     SUM(amount) AS total_payments"), " From tblMemberReceipts"), " WHERE  (transaction_type = '"), global::Utility.Utility.EnumTransactionType.CustPayment.ToString()), "') AND (member_id = "), cmbMember.SelectedValue), ") and (MemberShop_Id = "), ModUtlVariables.gObjUserInfo.ShopInfo.ShopID), ") AND "), " (convert(Datetime,Replace(CONVERT(varchar(11), transaction_date, 106),' ','-')) BETWEEN '"), Strings.Format(vLastClosing.AddDays(1.0), "dd-MMM-yyyy")), "' AND  '"), Strings.Format(date, "dd-MMM-yyyy")), "'))  "), " AS total_payments"), " From tblSales"), " WHERE      (LEFT(CONVERT(varchar, tblSales.sale_date, 120), 10) >= '"), vLastClosing.AddDays(1.0).ToString("yyyy-MM-dd")), "') and (LEFT(CONVERT(varchar, tblSales.sale_date, 120), 10) <= '"), date.ToString("yyyy-MM-dd")), "' ) AND (member_id = '"), cmbMember.SelectedValue), "') and (memberShopid = "), ModUtlVariables.gObjUserInfo.ShopInfo.ShopID), ") AND (isCreditSale = 1)"));
				DataTable dataTable = new DALReports().GetDataTable(empty);
				if (dataTable.Rows.Count != 0)
				{
					double num = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["totalSales"])) ? 0.0 : Conversions.ToDouble(dataTable.Rows[0]["totalSales"]));
					double num2 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["total_receipts"])) ? 0.0 : Conversions.ToDouble(dataTable.Rows[0]["total_receipts"]));
					double num3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["total_payments"])) ? 0.0 : Conversions.ToDouble(dataTable.Rows[0]["total_payments"]));
					txtClosingBalance.Text = Conversions.ToString(Math.Round(Conversion.Val(vClosingAmount + num + num3 - num2), global::Utility.Utility.gintAmountRound));
					txtClosingBalance.Enabled = false;
				}
			}
			else
			{
				empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(" SELECT SUM(isnull(CreditAmount,0)) AS totalSales, (SELECT     SUM(amount) AS total_receipts From tblMemberReceipts WHERE (transaction_type = '" + global::Utility.Utility.EnumTransactionType.CustReceipt, "') AND (member_id = "), cmbMember.SelectedValue), ") and (MemberShop_Id = "), ModUtlVariables.gObjUserInfo.ShopInfo.ShopID), ") AND "), " (convert(Datetime,Replace(CONVERT(varchar(11), transaction_date, 106),' ','-')) BETWEEN '"), Strings.Format(vLastClosing.AddDays(1.0), "dd-MMM-yyyy")), "' AND  '"), Strings.Format(date, "dd-MMM-yyyy")), "'))  "), " AS total_receipts,"), " (SELECT     SUM(amount) AS total_payments"), " From tblMemberReceipts"), " WHERE  (transaction_type = '"), global::Utility.Utility.EnumTransactionType.CustPayment.ToString()), "') AND (member_id = "), cmbMember.SelectedValue), ") and (MemberShop_Id = "), ModUtlVariables.gObjUserInfo.ShopInfo.ShopID), ") AND "), " (convert(Datetime,Replace(CONVERT(varchar(11), transaction_date, 106),' ','-')) BETWEEN '"), Strings.Format(vLastClosing.AddDays(1.0), "dd-MMM-yyyy")), "' AND  '"), Strings.Format(date, "dd-MMM-yyyy")), "'))  "), " AS total_payments"), " From tblSales"), " WHERE      (LEFT(CONVERT(varchar, tblSales.sale_date, 120), 10) >= '"), vLastClosing.AddDays(1.0).ToString("yyyy-MM-dd")), "') and (LEFT(CONVERT(varchar, tblSales.sale_date, 120), 10) <= '"), date.ToString("yyyy-MM-dd")), "' ) AND (member_id = '"), cmbMember.SelectedValue), "') and (memberShopid = "), ModUtlVariables.gObjUserInfo.ShopInfo.ShopID), ") AND (isCreditSale = 1)"));
				DataTable dataTable2 = new DALReports().GetDataTable(empty);
				if (dataTable2.Rows.Count != 0)
				{
					double num = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable2.Rows[0]["totalSales"])) ? 0.0 : Conversions.ToDouble(dataTable2.Rows[0]["totalSales"]));
					double num2 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable2.Rows[0]["total_receipts"])) ? 0.0 : Conversions.ToDouble(dataTable2.Rows[0]["total_receipts"]));
					double num3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable2.Rows[0]["total_payments"])) ? 0.0 : Conversions.ToDouble(dataTable2.Rows[0]["total_payments"]));
					txtClosingBalance.Text = Conversions.ToString(Math.Round(Conversion.Val(vClosingAmount + num + num3 - num2), global::Utility.Utility.gintAmountRound));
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
			string empty = string.Empty;
			vClosingAmount = 0.0;
			empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("SELECT  closing_date AS last_closing_date, closing_balance From tblMemberClosing WHERE (member_closing_id = (SELECT MAX(member_closing_id) AS last_closing_id From tblMemberClosing WHERE (member_id = '", cmbMember.SelectedValue), "') and shop_id="), ModUtlVariables.gObjUserInfo.ShopInfo.ShopID), ") and shop_id="), ModUtlVariables.gObjUserInfo.ShopInfo.ShopID), ")"));
			DataTable dataTable = new DALReports().GetDataTable(empty);
			if (dataTable.Rows.Count == 0)
			{
				return true;
			}
			vLastClosing = Conversions.ToDate(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["last_closing_date"])), CBOCollectionDAL.GetServerDateTime(), RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["last_closing_date"])));
			vClosingAmount = Conversions.ToDouble(dataTable.Rows[0]["closing_balance"]);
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

	private void cmbMember_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			vLastClosing = DateTime.MinValue;
			if (cmbMember.SelectedIndex == 0)
			{
				ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
				GetAllRecords();
			}
			else
			{
				GetAllRecords();
				dtpClosingDate.Checked = true;
				txtComments.Enabled = true;
				getClosingBalance();
				ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
			}
			ModUtlVariables.gObjToolTip.SetToolTip(cmbMember, cmbMember.Text);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnCustomerDefinition_Click(object sender, EventArgs e)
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
			mDIParent.ShowForm(MyProject.Forms.frmCustomerInfo);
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
