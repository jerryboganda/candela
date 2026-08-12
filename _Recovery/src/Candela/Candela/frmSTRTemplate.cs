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
public class frmSTRTemplate : Form, IGeneral
{
	private enum EnumGrdSTRTEmplate
	{
		ShopID,
		ShopName
	}

	private enum EnumReportToPrint
	{
		SimpleReport,
		DiscCoupansReport
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TabSTRTemplate")]
	private TabControl _TabSTRTemplate;

	[AccessedThroughProperty("TabPgSTRTemplate")]
	private TabPage _TabPgSTRTemplate;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("btnPrint")]
	private Button _btnPrint;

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

	[AccessedThroughProperty("cboExistingTemplate")]
	private ComboBox _cboExistingTemplate;

	[AccessedThroughProperty("txtComments")]
	private TextBox _txtComments;

	[AccessedThroughProperty("lblComments")]
	private Label _lblComments;

	[AccessedThroughProperty("lblTemplateName")]
	private Label _lblTemplateName;

	[AccessedThroughProperty("txtTemplateName")]
	private TextBox _txtTemplateName;

	[AccessedThroughProperty("cboLineItem")]
	private ComboBox _cboLineItem;

	[AccessedThroughProperty("lblExistingTemplate")]
	private Label _lblExistingTemplate;

	[AccessedThroughProperty("lblLineItem")]
	private Label _lblLineItem;

	private NameValueCollection mobjControlList;

	private STRTemplate mobjModel;

	private bool blnISFillOnly;

	private int PvtListIndex;

	internal virtual TabControl TabSTRTemplate
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabSTRTemplate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabSTRTemplate = value;
		}
	}

	internal virtual TabPage TabPgSTRTemplate
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgSTRTemplate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgSTRTemplate = value;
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
			UpdatingCellEventHandler value2 = grdAllRecords_UpdatingCell;
			RowLoadEventHandler value3 = grdAllRecords_LoadingRow;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.UpdatingCell -= value2;
				_grdAllRecords.LoadingRow -= value3;
			}
			_grdAllRecords = value;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.UpdatingCell += value2;
				_grdAllRecords.LoadingRow += value3;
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

	internal virtual Button btnPrint
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnPrint;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_btnPrint = value;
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

	internal virtual ComboBox cboExistingTemplate
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboExistingTemplate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cboExistingTemplate_SelectedIndexChanged;
			if (_cboExistingTemplate != null)
			{
				_cboExistingTemplate.SelectedIndexChanged -= value2;
			}
			_cboExistingTemplate = value;
			if (_cboExistingTemplate != null)
			{
				_cboExistingTemplate.SelectedIndexChanged += value2;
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

	internal virtual Label lblTemplateName
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblTemplateName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblTemplateName = value;
		}
	}

	internal virtual TextBox txtTemplateName
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtTemplateName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtTemplateName_Validated;
			if (_txtTemplateName != null)
			{
				_txtTemplateName.Validated -= value2;
			}
			_txtTemplateName = value;
			if (_txtTemplateName != null)
			{
				_txtTemplateName.Validated += value2;
			}
		}
	}

	internal virtual ComboBox cboLineItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboLineItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cboLineItem_SelectedIndexChanged;
			if (_cboLineItem != null)
			{
				_cboLineItem.SelectedIndexChanged -= value2;
			}
			_cboLineItem = value;
			if (_cboLineItem != null)
			{
				_cboLineItem.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual Label lblExistingTemplate
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblExistingTemplate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblExistingTemplate = value;
		}
	}

	internal virtual Label lblLineItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblLineItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblLineItem = value;
		}
	}

	[DebuggerNonUserCode]
	public frmSTRTemplate()
	{
		base.FormClosing += frmSTRTemplate_FormClosing;
		base.Resize += frmSTRTemplate_Resize;
		base.Load += frmSTRTemplate_Load;
		base.KeyDown += frmSTRTemplate_KeyDown;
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
		this.TabSTRTemplate = new System.Windows.Forms.TabControl();
		this.TabPgSTRTemplate = new System.Windows.Forms.TabPage();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.cboExistingTemplate = new System.Windows.Forms.ComboBox();
		this.txtComments = new System.Windows.Forms.TextBox();
		this.lblComments = new System.Windows.Forms.Label();
		this.lblTemplateName = new System.Windows.Forms.Label();
		this.txtTemplateName = new System.Windows.Forms.TextBox();
		this.cboLineItem = new System.Windows.Forms.ComboBox();
		this.lblExistingTemplate = new System.Windows.Forms.Label();
		this.lblLineItem = new System.Windows.Forms.Label();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.btnPrint = new System.Windows.Forms.Button();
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
		this.TabSTRTemplate.SuspendLayout();
		this.TabPgSTRTemplate.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.GroupBox1.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.SuspendLayout();
		this.TabSTRTemplate.Controls.Add(this.TabPgSTRTemplate);
		System.Windows.Forms.TabControl tabSTRTemplate = this.TabSTRTemplate;
		System.Drawing.Point location = new System.Drawing.Point(0, 1);
		tabSTRTemplate.Location = location;
		System.Windows.Forms.TabControl tabSTRTemplate2 = this.TabSTRTemplate;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		tabSTRTemplate2.Margin = margin;
		this.TabSTRTemplate.Name = "TabSTRTemplate";
		System.Windows.Forms.TabControl tabSTRTemplate3 = this.TabSTRTemplate;
		location = new System.Drawing.Point(0, 0);
		tabSTRTemplate3.Padding = location;
		this.TabSTRTemplate.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabSTRTemplate4 = this.TabSTRTemplate;
		System.Drawing.Size size = new System.Drawing.Size(1021, 555);
		tabSTRTemplate4.Size = size;
		this.TabSTRTemplate.TabIndex = 0;
		this.TabPgSTRTemplate.Controls.Add(this.GroupBox2);
		this.TabPgSTRTemplate.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPgSTRTemplate = this.TabPgSTRTemplate;
		location = new System.Drawing.Point(4, 22);
		tabPgSTRTemplate.Location = location;
		System.Windows.Forms.TabPage tabPgSTRTemplate2 = this.TabPgSTRTemplate;
		margin = new System.Windows.Forms.Padding(0);
		tabPgSTRTemplate2.Margin = margin;
		this.TabPgSTRTemplate.Name = "TabPgSTRTemplate";
		System.Windows.Forms.TabPage tabPgSTRTemplate3 = this.TabPgSTRTemplate;
		size = new System.Drawing.Size(1013, 529);
		tabPgSTRTemplate3.Size = size;
		this.TabPgSTRTemplate.TabIndex = 0;
		this.TabPgSTRTemplate.Text = "STR Template";
		this.TabPgSTRTemplate.UseVisualStyleBackColor = true;
		this.GroupBox2.Controls.Add(this.grdAllRecords);
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox2;
		location = new System.Drawing.Point(3, 134);
		groupBox.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox2;
		size = new System.Drawing.Size(1007, 391);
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
		location = new System.Drawing.Point(6, 41);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(997, 346);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 1;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(2, 10);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(1004, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 0;
		this.UiCtrlGridBar1.TabStop = false;
		this.GroupBox1.Controls.Add(this.cboExistingTemplate);
		this.GroupBox1.Controls.Add(this.txtComments);
		this.GroupBox1.Controls.Add(this.lblComments);
		this.GroupBox1.Controls.Add(this.lblTemplateName);
		this.GroupBox1.Controls.Add(this.txtTemplateName);
		this.GroupBox1.Controls.Add(this.cboLineItem);
		this.GroupBox1.Controls.Add(this.lblExistingTemplate);
		this.GroupBox1.Controls.Add(this.lblLineItem);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox1;
		location = new System.Drawing.Point(3, 3);
		groupBox3.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox1;
		size = new System.Drawing.Size(1006, 131);
		groupBox4.Size = size;
		this.GroupBox1.TabIndex = 0;
		this.GroupBox1.TabStop = false;
		this.cboExistingTemplate.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cboExistingTemplate.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cboExistingTemplate;
		location = new System.Drawing.Point(367, 14);
		comboBox.Location = location;
		this.cboExistingTemplate.Name = "cboExistingTemplate";
		System.Windows.Forms.ComboBox comboBox2 = this.cboExistingTemplate;
		size = new System.Drawing.Size(141, 21);
		comboBox2.Size = size;
		this.cboExistingTemplate.TabIndex = 3;
		this.cboExistingTemplate.Tag = "IsRequired";
		System.Windows.Forms.TextBox textBox = this.txtComments;
		location = new System.Drawing.Point(101, 68);
		textBox.Location = location;
		this.txtComments.MaxLength = 150;
		this.txtComments.Multiline = true;
		this.txtComments.Name = "txtComments";
		System.Windows.Forms.TextBox textBox2 = this.txtComments;
		size = new System.Drawing.Size(407, 54);
		textBox2.Size = size;
		this.txtComments.TabIndex = 7;
		this.txtComments.Tag = "";
		System.Windows.Forms.Label label = this.lblComments;
		location = new System.Drawing.Point(7, 68);
		label.Location = location;
		this.lblComments.Name = "lblComments";
		System.Windows.Forms.Label label2 = this.lblComments;
		size = new System.Drawing.Size(81, 21);
		label2.Size = size;
		this.lblComments.TabIndex = 6;
		this.lblComments.Text = "Comments";
		System.Windows.Forms.Label label3 = this.lblTemplateName;
		location = new System.Drawing.Point(7, 41);
		label3.Location = location;
		this.lblTemplateName.Name = "lblTemplateName";
		System.Windows.Forms.Label label4 = this.lblTemplateName;
		size = new System.Drawing.Size(91, 21);
		label4.Size = size;
		this.lblTemplateName.TabIndex = 4;
		this.lblTemplateName.Text = "Template Name";
		System.Windows.Forms.TextBox textBox3 = this.txtTemplateName;
		location = new System.Drawing.Point(101, 41);
		textBox3.Location = location;
		this.txtTemplateName.MaxLength = 50;
		this.txtTemplateName.Name = "txtTemplateName";
		System.Windows.Forms.TextBox textBox4 = this.txtTemplateName;
		size = new System.Drawing.Size(407, 20);
		textBox4.Size = size;
		this.txtTemplateName.TabIndex = 5;
		this.txtTemplateName.Tag = "IsRequired";
		this.cboLineItem.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cboLineItem.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox3 = this.cboLineItem;
		location = new System.Drawing.Point(101, 14);
		comboBox3.Location = location;
		this.cboLineItem.Name = "cboLineItem";
		System.Windows.Forms.ComboBox comboBox4 = this.cboLineItem;
		size = new System.Drawing.Size(141, 21);
		comboBox4.Size = size;
		this.cboLineItem.TabIndex = 1;
		this.cboLineItem.Tag = "IsRequired";
		System.Windows.Forms.Label label5 = this.lblExistingTemplate;
		location = new System.Drawing.Point(273, 16);
		label5.Location = location;
		this.lblExistingTemplate.Name = "lblExistingTemplate";
		System.Windows.Forms.Label label6 = this.lblExistingTemplate;
		size = new System.Drawing.Size(91, 15);
		label6.Size = size;
		this.lblExistingTemplate.TabIndex = 2;
		this.lblExistingTemplate.Text = "Existing Template";
		System.Windows.Forms.Label label7 = this.lblLineItem;
		location = new System.Drawing.Point(7, 16);
		label7.Location = location;
		this.lblLineItem.Name = "lblLineItem";
		System.Windows.Forms.Label label8 = this.lblLineItem;
		size = new System.Drawing.Size(81, 15);
		label8.Size = size;
		this.lblLineItem.TabIndex = 0;
		this.lblLineItem.Text = "Line Item";
		this.Panel1.Controls.Add(this.btnPrint);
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
		size = new System.Drawing.Size(1021, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 3;
		System.Windows.Forms.Button button = this.btnPrint;
		location = new System.Drawing.Point(619, 0);
		button.Location = location;
		this.btnPrint.Name = "btnPrint";
		System.Windows.Forms.Button button2 = this.btnPrint;
		size = new System.Drawing.Size(48, 48);
		button2.Size = size;
		this.btnPrint.TabIndex = 0;
		this.btnPrint.Tag = "HideText";
		this.btnPrint.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button3 = this.btnExit;
		location = new System.Drawing.Point(965, 0);
		button3.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button4 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button4.Size = size;
		this.btnExit.TabIndex = 6;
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
		this.btnFirst.TabIndex = 8;
		this.btnFirst.TabStop = false;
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
		this.btnCancel.TabIndex = 1;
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
		this.btnPrevious.TabIndex = 7;
		this.btnPrevious.TabStop = false;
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
		this.btnDelete.TabIndex = 2;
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
		this.btnNext.TabIndex = 6;
		this.btnNext.TabStop = false;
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
		this.btnUpdate.TabIndex = 3;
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
		this.btnLast.TabIndex = 5;
		this.btnLast.TabStop = false;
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
		this.btnSave.TabIndex = 4;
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
		this.btnNew.TabIndex = 5;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1024, 605);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabSTRTemplate);
		this.KeyPreview = true;
		this.Name = "frmSTRTemplate";
		this.Text = "STR Template";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.TabSTRTemplate.ResumeLayout(false);
		this.TabPgSTRTemplate.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.Panel1.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	public void SetButtonImages()
	{
		btnPrint.ImageList = ModUtlVariables.gobjMyImageListForOperationBar;
		btnPrint.ImageKey = "Print";
	}

	void IGeneral.SetButtonImages()
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetButtonImages
		this.SetButtonImages();
	}

	public void ApplyGridSettings(string Condition = "")
	{
		checked
		{
			try
			{
				grdAllRecords.RootTable.Columns[0].Visible = false;
				string text = string.Empty;
				int num = grdAllRecords.RootTable.Columns.Count - 2;
				int num2 = 2;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					grdAllRecords.RootTable.Columns[num2].Visible = false;
					if (num2 != grdAllRecords.RootTable.Columns.Count - 1)
					{
						grdAllRecords.RootTable.Columns[num2 + 1].Width = 40;
						grdAllRecords.RootTable.Columns[num2 + 1].AggregateFunction = AggregateFunction.Sum;
						grdAllRecords.RootTable.Columns[num2 + 1].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
						grdAllRecords.RootTable.Columns[num2 + 1].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
						grdAllRecords.RootTable.Columns[num2 + 1].TextAlignment = TextAlignment.Far;
						text = ((text.Length != 0) ? (text + " + isnull([" + grdAllRecords.RootTable.Columns[num2 + 1].Key + "],0)") : ("isnull([" + grdAllRecords.RootTable.Columns[num2 + 1].Key + "],0)"));
					}
					grdAllRecords.RootTable.Columns[num2 + 1].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
					num2 += 2;
				}
				grdAllRecords.RootTable.Columns[1].Width = 150;
				if (grdAllRecords.RootTable.Columns.Count != 3)
				{
					grdAllRecords.RootTable.Columns["Total"].AggregateFunction = AggregateFunction.Sum;
					grdAllRecords.RootTable.Columns["Total"].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					grdAllRecords.RootTable.Columns["Total"].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					grdAllRecords.RootTable.Columns["Total"].TextAlignment = TextAlignment.Far;
					((DataTable)grdAllRecords.DataSource).Columns["Total"].Expression = text;
				}
				grdAllRecords.AllowEdit = InheritableBoolean.True;
				grdAllRecords.RootTable.Columns[1].EditType = EditType.NoEdit;
				grdAllRecords.RootTable.Columns[grdAllRecords.RootTable.Columns.Count - 1].EditType = EditType.NoEdit;
				grdAllRecords.RootTable.SortKeys.Clear();
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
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
				SetNavigationButtons(global::Utility.Utility.EnumDataMode.Disabled);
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
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.ReadOnly.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = true;
				btnSave.Enabled = false;
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
				btnCancel.Enabled = false;
				SetNavigationButtons(Mode);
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
		try
		{
			if (cboExistingTemplate.SelectedIndex <= 0)
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSTRTemplateDelete"));
			}
			else
			{
				DialogResult dialogResult = DialogResult.Yes;
				dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgDelete"), MessageBoxDefaultButton.Button2);
				if (dialogResult == DialogResult.Yes)
				{
					FillModel();
					if (new STRTemplateDAL().Delete(mobjModel))
					{
						ResetExistingTemplate();
						ReSetControls();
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

	bool IGeneral.Delete(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Delete
		return this.Delete(Condition);
	}

	public void FillCombos(string Condition = "")
	{
		try
		{
			DataTable dataTable = (DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetLineItemList.ToString()];
			cboLineItem.ValueMember = "Line Item ID";
			cboLineItem.DisplayMember = "Line Item Name";
			cboLineItem.DataSource = dataTable;
			if (dataTable.Rows.Count > 0)
			{
				cboLineItem.SelectedIndex = PvtListIndex;
			}
			if (dataTable.Rows.Count > 0)
			{
				FillGrid();
			}
			FillExistingTemplate();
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

	private void FillExistingTemplate()
	{
		try
		{
			if (cboLineItem.SelectedIndex > 0)
			{
				cboExistingTemplate.ValueMember = "Template ID";
				cboExistingTemplate.DisplayMember = "Template Name";
				DataTable dataSource = new STRTemplateDAL().GetExistingTemplate(Conversions.ToInteger(cboLineItem.SelectedValue)).Copy();
				cboExistingTemplate.DataSource = dataSource;
				dataSource = null;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public void FillModel(string Condition = "")
	{
		checked
		{
			try
			{
				mobjModel = new STRTemplate();
				STRTemplate sTRTemplate = mobjModel;
				sTRTemplate.TemplateID = Conversions.ToInteger(cboExistingTemplate.SelectedValue);
				sTRTemplate.FieldName = funFilterReserveText(txtTemplateName.Text);
				sTRTemplate.Comments = funFilterReserveText(txtComments.Text);
				sTRTemplate.LineItemID = Conversions.ToInteger(cboLineItem.SelectedValue);
				DataTable dataTable = (DataTable)grdAllRecords.DataSource;
				int num = dataTable.Rows.Count - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					int shopID = Conversions.ToInteger(dataTable.Rows[num2][0].ToString());
					int num5 = dataTable.Columns.Count - 2;
					int num6 = 2;
					while (true)
					{
						int num7 = num6;
						num4 = num5;
						if (num7 > num4)
						{
							break;
						}
						STRTemplateDetail sTRTemplateDetail = new STRTemplateDetail();
						STRTemplateDetail sTRTemplateDetail2 = sTRTemplateDetail;
						sTRTemplateDetail2.ShopID = shopID;
						sTRTemplateDetail2.SizeID = Conversions.ToInteger(dataTable.Columns[num6].Caption);
						sTRTemplateDetail2.Qty = Conversion.Val(dataTable.Rows[num2][num6 + 1].ToString());
						sTRTemplateDetail2 = null;
						num6++;
						sTRTemplate.ListofTemplate.Add(sTRTemplateDetail);
						num6++;
					}
					num2++;
				}
				sTRTemplate = null;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
		}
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
			if (cboLineItem.SelectedIndex < 1)
			{
				cboLineItem.Focus();
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgLineItemValidation"));
				return false;
			}
			if (txtTemplateName.Text.Length <= 0)
			{
				txtTemplateName.Focus();
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgTemplateNameValidation"));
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

	public void ReSetControls(string Condition = "")
	{
		try
		{
			txtTemplateName.Text = string.Empty;
			txtComments.Text = string.Empty;
			if (cboExistingTemplate.SelectedIndex > 0)
			{
				cboExistingTemplate.SelectedIndex = 0;
			}
			cboExistingTemplate.Enabled = false;
			cboLineItem.SelectedIndex = 0;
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
				if (dialogResult == DialogResult.Yes)
				{
					FillModel();
					if (new STRTemplateDAL().Add(mobjModel))
					{
						ReSetControls();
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
			}
			else
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex2.Message, ModUtlGlobalFunctions.GetMessageString("gstrMsgDuplicateCode"), TextCompare: false) != 0)
				{
					throw ex2;
				}
				ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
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
		try
		{
			if (cboExistingTemplate.SelectedIndex <= 0)
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSTRTemplateUpdateValidation"));
			}
			else
			{
				DialogResult dialogResult = DialogResult.Yes;
				if (ModUtlVariables.gblnShowSaveConfirmationMessages)
				{
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgUpdate"), MessageBoxDefaultButton.Button1);
				}
				if (dialogResult == DialogResult.Yes)
				{
					FillModel();
					if (new STRTemplateDAL().Update(mobjModel))
					{
						ResetExistingTemplate();
						ReSetControls();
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
			throw ex2;
		}
		bool result = default(bool);
		return result;
	}

	bool IGeneral.Update(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Update
		return this.Update(Condition);
	}

	private void SetNavigation()
	{
		try
		{
			if (grdAllRecords.RecordCount > 1)
			{
				SetNavigationButtons(global::Utility.Utility.EnumDataMode.Edit);
				grdAllRecords.Enabled = true;
			}
			else
			{
				SetNavigationButtons(global::Utility.Utility.EnumDataMode.Disabled);
				grdAllRecords.Enabled = false;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void ActionNew()
	{
		try
		{
			btnNew.Enabled = false;
			btnSave.Enabled = true;
			btnUpdate.Enabled = false;
			btnCancel.Enabled = true;
			btnDelete.Enabled = false;
			ReSetControls();
			DataTable dataTable = (DataTable)cboLineItem.DataSource;
			if (dataTable.Rows.Count > 0)
			{
				blnISFillOnly = true;
				PvtListIndex = cboLineItem.SelectedIndex;
				FillCombos();
				FillGrid();
				blnISFillOnly = false;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void ActionSave()
	{
		try
		{
			Save();
			FillExistingTemplate();
			btnNew.Enabled = false;
			btnSave.Enabled = true;
			btnUpdate.Enabled = false;
			btnCancel.Enabled = true;
			btnDelete.Enabled = false;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void ActionUpdate()
	{
		try
		{
			btnNew.Enabled = false;
			btnSave.Enabled = false;
			btnUpdate.Enabled = true;
			btnCancel.Enabled = true;
			btnDelete.Enabled = true;
			Update();
			FillExistingTemplate();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void ActionDelete()
	{
		try
		{
			btnNew.Enabled = false;
			btnSave.Enabled = false;
			btnUpdate.Enabled = true;
			btnCancel.Enabled = true;
			btnDelete.Enabled = true;
			Delete();
			FillExistingTemplate();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void ActionCancel()
	{
		try
		{
			btnNew.Enabled = true;
			btnSave.Enabled = false;
			btnUpdate.Enabled = false;
			btnCancel.Enabled = false;
			btnDelete.Enabled = false;
			cboExistingTemplate.Enabled = true;
			if (cboLineItem.SelectedIndex == 0)
			{
				ResetExistingTemplate();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void FillGrid()
	{
		checked
		{
			try
			{
				DataTable dataTable = new DataTable();
				DataColumn dataColumn = new DataColumn();
				dataColumn.DataType = typeof(int);
				dataColumn.ColumnName = "Shop ID";
				dataTable.Columns.Add(dataColumn);
				DataColumn dataColumn2 = new DataColumn();
				dataColumn2.DataType = typeof(string);
				dataColumn2.ColumnName = "Shop Name";
				dataTable.Columns.Add(dataColumn2);
				DataTable lineItemSizes = new STRTemplateDAL().GetLineItemSizes(Conversions.ToInteger(cboLineItem.SelectedValue));
				int num = lineItemSizes.Rows.Count + 1;
				int num2 = 2;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					DataColumn dataColumn3 = new DataColumn();
					DataColumn dataColumn4 = new DataColumn();
					dataColumn3.DataType = typeof(int);
					dataColumn4.DataType = typeof(string);
					dataColumn4 = new DataColumn(Conversions.ToString(lineItemSizes.Rows[num2 - 2]["Field_Code"]), typeof(int));
					dataColumn3 = new DataColumn(Conversions.ToString(lineItemSizes.Rows[num2 - 2]["size_id"]), typeof(int));
					dataTable.Columns.Add(dataColumn3);
					dataTable.Columns.Add(dataColumn4);
					num2++;
				}
				DataColumn dataColumn5 = new DataColumn();
				dataColumn5.DataType = typeof(int);
				dataColumn5.ColumnName = "Total";
				dataTable.Columns.Add(dataColumn5);
				DataTable dataTable2 = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetUserShopList.ToString()]).Copy();
				dataTable2 = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2.Copy(), "[Shop id]<>0 and closing_date is null").ToTable();
				int num5 = dataTable2.Rows.Count - 1;
				num2 = 0;
				while (true)
				{
					int num6 = num2;
					int num4 = num5;
					if (num6 > num4)
					{
						break;
					}
					DataRow dataRow = dataTable.NewRow();
					dataRow["Shop ID"] = dataTable2.Rows[num2]["Shop ID"].ToString();
					dataRow["Shop Name"] = dataTable2.Rows[num2]["Shop"].ToString();
					dataTable.Rows.Add(dataRow);
					num2++;
				}
				UniqueConstraint constraint = new UniqueConstraint("ShopID", dataTable.Columns["Shop ID"], isPrimaryKey: true);
				dataTable.Constraints.Add(constraint);
				grdAllRecords.DataSource = null;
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
	}

	private void PopulateTemplateData(int TemplateID)
	{
		int num = 2;
		checked
		{
			try
			{
				DataTable dataTable = (DataTable)grdAllRecords.DataSource;
				DataTable existingTemplateDetail = new STRTemplateDAL().GetExistingTemplateDetail(TemplateID);
				txtTemplateName.Text = existingTemplateDetail.Rows[0]["Field Name"].ToString();
				txtComments.Text = existingTemplateDetail.Rows[0]["Comments"].ToString();
				int num2 = existingTemplateDetail.Rows.Count - 1;
				int num3 = 0;
				while (true)
				{
					int num4 = num3;
					int num5 = num2;
					if (num4 <= num5)
					{
						DataRow dataRow = dataTable.Rows.Find(RuntimeHelpers.GetObjectValue(existingTemplateDetail.Rows[num3]["Shop ID"]));
						if (dataRow != null && Conversion.Val(dataTable.Columns.IndexOf(existingTemplateDetail.Rows[num3]["Size Id"].ToString())) >= 0.0)
						{
							dataRow[dataTable.Columns.IndexOf(existingTemplateDetail.Rows[num3]["Size Id"].ToString()) + 1] = RuntimeHelpers.GetObjectValue(existingTemplateDetail.Rows[num3]["quantity"]);
						}
						num3++;
						continue;
					}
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
	}

	private void ResetExistingTemplate()
	{
		try
		{
			cboExistingTemplate.ValueMember = "Template ID";
			cboExistingTemplate.DisplayMember = "Template Name";
			DataTable dataSource = new STRTemplateDAL().GetExistingTemplate(0).Copy();
			cboExistingTemplate.DataSource = dataSource;
			dataSource = null;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void grdAllRecords_LoadingRow(object sender, RowLoadEventArgs e)
	{
	}

	private void frmSTRTemplate_FormClosing(object sender, FormClosingEventArgs e)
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

	private void frmSTRTemplate_Resize(object sender, EventArgs e)
	{
	}

	private void frmSTRTemplate_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			SetButtonImages();
			PvtListIndex = 0;
			blnISFillOnly = true;
			FillCombos();
			if (cboLineItem.SelectedIndex > 0)
			{
				FillGrid();
			}
			ApplySecurity(global::Utility.Utility.EnumDataMode.New);
			blnISFillOnly = false;
			ReSetControls();
			cboLineItem.Focus();
			btnPrint.Enabled = false;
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

	private void frmSTRTemplate_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.Control & (e.KeyCode == Keys.N))
			{
				ActionNew();
			}
			else if (e.Control & (e.KeyCode == Keys.S))
			{
				if (btnSave.Enabled)
				{
					ActionSave();
				}
			}
			else if (e.Control & (e.KeyCode == Keys.U))
			{
				if (btnUpdate.Enabled)
				{
					ActionUpdate();
				}
			}
			else if (e.Control & (e.KeyCode == Keys.D))
			{
				if (btnDelete.Enabled)
				{
					ActionDelete();
				}
			}
			else if (e.Control & (e.KeyCode == Keys.N))
			{
				if (btnNew.Enabled)
				{
					ActionNew();
					ReSetControls();
				}
			}
			else if (e.Control & (e.KeyCode == Keys.E))
			{
				if (btnCancel.Enabled)
				{
					ActionNew();
				}
				btnCancel.Enabled = false;
				btnSave.Enabled = false;
				btnNew.Enabled = true;
				ReSetControls();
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
				if ((e.Control & (e.KeyCode == Keys.P)) || e.KeyCode != Keys.H || !e.Control || 1 == 0)
				{
					return;
				}
				try
				{
					ModUtlVariables.gblnShowHelp = false;
					if (File.Exists(Application.StartupPath + "\\Help\\CandelaHelp.chm"))
					{
						Help.ShowHelp(this, Application.StartupPath + "\\Help\\CandelaHelp.chm", HelpNavigator.KeywordIndex, "STR Template");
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

	private void btnSave_Click(object sender, EventArgs e)
	{
		try
		{
			Button button = (Button)sender;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnNew.Name, TextCompare: false) == 0)
			{
				ActionNew();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnSave.Name, TextCompare: false) == 0)
			{
				ActionSave();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnUpdate.Name, TextCompare: false) == 0)
			{
				ActionUpdate();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnDelete.Name, TextCompare: false) == 0)
			{
				ActionDelete();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnCancel.Name, TextCompare: false) == 0)
			{
				ActionCancel();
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

	private void cboLineItem_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			FillExistingTemplate();
			if (cboExistingTemplate.SelectedIndex <= 0)
			{
				FillGrid();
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

	private void cboExistingTemplate_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (cboExistingTemplate.SelectedIndex > 0)
			{
				btnNew.Enabled = false;
				btnSave.Enabled = false;
				btnUpdate.Enabled = true;
				btnCancel.Enabled = true;
				btnDelete.Enabled = true;
			}
			if (cboExistingTemplate.SelectedIndex > 0)
			{
				FillGrid();
				PopulateTemplateData(Conversions.ToInteger(cboExistingTemplate.SelectedValue));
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

	private string funFilterReserveText(string Txt)
	{
		string result = default(string);
		try
		{
			result = Strings.Replace(Txt, "'", "''", 1, -1, CompareMethod.Text);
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

	private void txtTemplateName_Validated(object sender, EventArgs e)
	{
		try
		{
			if (((cboLineItem.SelectedIndex > 0) & (txtTemplateName.Text.Length > 0)) && new STRTemplateDAL().ISTemplateAlreadyExist(funFilterReserveText(txtTemplateName.Text), Conversions.ToInteger(cboLineItem.SelectedValue)))
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgTemplateNameExistsValidation"));
				txtTemplateName.Focus();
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

	private void grdAllRecords_UpdatingCell(object sender, UpdatingCellEventArgs e)
	{
	}
}
