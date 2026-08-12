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
public class frmShopPriorityTemplate : Form, IGeneral
{
	private enum EnumGridPriorutyTemplate
	{
		ShopPriorityTemplateID,
		TemplateName,
		ShopID,
		ShopName,
		ShopPriority,
		SortOrder,
		ShopCode
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TabShopPriorityTemplate")]
	private TabControl _TabShopPriorityTemplate;

	[AccessedThroughProperty("TabPgShopPriorityTemplate")]
	private TabPage _TabPgShopPriorityTemplate;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("grpBoxPriorityTemplate")]
	private GroupBox _grpBoxPriorityTemplate;

	[AccessedThroughProperty("cboExistingTemplates")]
	private ComboBox _cboExistingTemplates;

	[AccessedThroughProperty("lblExistingTemplates")]
	private Label _lblExistingTemplates;

	[AccessedThroughProperty("txtTemplateName")]
	private TextBox _txtTemplateName;

	[AccessedThroughProperty("lblTemplateName")]
	private Label _lblTemplateName;

	[AccessedThroughProperty("grpBoxTemplateOptions")]
	private GroupBox _grpBoxTemplateOptions;

	[AccessedThroughProperty("btnAuto")]
	private Button _btnAuto;

	[AccessedThroughProperty("btnReset")]
	private Button _btnReset;

	[AccessedThroughProperty("btnUndo")]
	private Button _btnUndo;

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

	private NameValueCollection mobjControlList;

	private ShopPriorityTemplate mobjModel;

	private List<ShopPriorityTemplate> lstPriorities;

	private int intPkId;

	private bool AllowValidation;

	internal virtual TabControl TabShopPriorityTemplate
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabShopPriorityTemplate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabShopPriorityTemplate = value;
		}
	}

	internal virtual TabPage TabPgShopPriorityTemplate
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgShopPriorityTemplate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgShopPriorityTemplate = value;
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

	internal virtual GroupBox grpBoxPriorityTemplate
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpBoxPriorityTemplate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpBoxPriorityTemplate = value;
		}
	}

	internal virtual ComboBox cboExistingTemplates
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboExistingTemplates;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cboExistingTemplates_SelectedIndexChanged;
			if (_cboExistingTemplates != null)
			{
				_cboExistingTemplates.SelectedIndexChanged -= value2;
			}
			_cboExistingTemplates = value;
			if (_cboExistingTemplates != null)
			{
				_cboExistingTemplates.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual Label lblExistingTemplates
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblExistingTemplates;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblExistingTemplates = value;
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
			_txtTemplateName = value;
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

	internal virtual GroupBox grpBoxTemplateOptions
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpBoxTemplateOptions;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpBoxTemplateOptions = value;
		}
	}

	internal virtual Button btnAuto
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnAuto;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnAuto_Click;
			if (_btnAuto != null)
			{
				_btnAuto.Click -= value2;
			}
			_btnAuto = value;
			if (_btnAuto != null)
			{
				_btnAuto.Click += value2;
			}
		}
	}

	internal virtual Button btnReset
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnReset;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnAuto_Click;
			if (_btnReset != null)
			{
				_btnReset.Click -= value2;
			}
			_btnReset = value;
			if (_btnReset != null)
			{
				_btnReset.Click += value2;
			}
		}
	}

	internal virtual Button btnUndo
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnUndo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnAuto_Click;
			if (_btnUndo != null)
			{
				_btnUndo.Click -= value2;
			}
			_btnUndo = value;
			if (_btnUndo != null)
			{
				_btnUndo.Click += value2;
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

	public frmShopPriorityTemplate()
	{
		base.FormClosing += frmShopPriorityTemplate_FormClosing;
		base.Resize += frmShopPriorityTemplate_Resize;
		base.Load += frmShopPriorityTemplate_Load;
		base.KeyDown += frmShopPriorityTemplate_KeyDown;
		__ENCAddToList(this);
		AllowValidation = false;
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
		this.TabShopPriorityTemplate = new System.Windows.Forms.TabControl();
		this.TabPgShopPriorityTemplate = new System.Windows.Forms.TabPage();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.grpBoxPriorityTemplate = new System.Windows.Forms.GroupBox();
		this.grpBoxTemplateOptions = new System.Windows.Forms.GroupBox();
		this.btnAuto = new System.Windows.Forms.Button();
		this.btnReset = new System.Windows.Forms.Button();
		this.btnUndo = new System.Windows.Forms.Button();
		this.cboExistingTemplates = new System.Windows.Forms.ComboBox();
		this.lblExistingTemplates = new System.Windows.Forms.Label();
		this.txtTemplateName = new System.Windows.Forms.TextBox();
		this.lblTemplateName = new System.Windows.Forms.Label();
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
		this.TabShopPriorityTemplate.SuspendLayout();
		this.TabPgShopPriorityTemplate.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.grpBoxPriorityTemplate.SuspendLayout();
		this.grpBoxTemplateOptions.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.SuspendLayout();
		this.TabShopPriorityTemplate.Controls.Add(this.TabPgShopPriorityTemplate);
		System.Windows.Forms.TabControl tabShopPriorityTemplate = this.TabShopPriorityTemplate;
		System.Drawing.Point location = new System.Drawing.Point(0, 0);
		tabShopPriorityTemplate.Location = location;
		System.Windows.Forms.TabControl tabShopPriorityTemplate2 = this.TabShopPriorityTemplate;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		tabShopPriorityTemplate2.Margin = margin;
		this.TabShopPriorityTemplate.Name = "TabShopPriorityTemplate";
		System.Windows.Forms.TabControl tabShopPriorityTemplate3 = this.TabShopPriorityTemplate;
		location = new System.Drawing.Point(0, 0);
		tabShopPriorityTemplate3.Padding = location;
		this.TabShopPriorityTemplate.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabShopPriorityTemplate4 = this.TabShopPriorityTemplate;
		System.Drawing.Size size = new System.Drawing.Size(1028, 556);
		tabShopPriorityTemplate4.Size = size;
		this.TabShopPriorityTemplate.TabIndex = 6;
		this.TabPgShopPriorityTemplate.Controls.Add(this.GroupBox2);
		this.TabPgShopPriorityTemplate.Controls.Add(this.grpBoxPriorityTemplate);
		System.Windows.Forms.TabPage tabPgShopPriorityTemplate = this.TabPgShopPriorityTemplate;
		location = new System.Drawing.Point(4, 22);
		tabPgShopPriorityTemplate.Location = location;
		System.Windows.Forms.TabPage tabPgShopPriorityTemplate2 = this.TabPgShopPriorityTemplate;
		margin = new System.Windows.Forms.Padding(0);
		tabPgShopPriorityTemplate2.Margin = margin;
		this.TabPgShopPriorityTemplate.Name = "TabPgShopPriorityTemplate";
		System.Windows.Forms.TabPage tabPgShopPriorityTemplate3 = this.TabPgShopPriorityTemplate;
		size = new System.Drawing.Size(1020, 530);
		tabPgShopPriorityTemplate3.Size = size;
		this.TabPgShopPriorityTemplate.TabIndex = 0;
		this.TabPgShopPriorityTemplate.Text = "Shop Priority Template";
		this.TabPgShopPriorityTemplate.UseVisualStyleBackColor = true;
		this.GroupBox2.Controls.Add(this.grdAllRecords);
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox2;
		location = new System.Drawing.Point(9, 95);
		groupBox.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox2;
		size = new System.Drawing.Size(996, 432);
		groupBox2.Size = size;
		this.GroupBox2.TabIndex = 9;
		this.GroupBox2.TabStop = false;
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
		size = new System.Drawing.Size(986, 389);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 4;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(4, 10);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(987, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 6;
		this.UiCtrlGridBar1.TabStop = false;
		this.grpBoxPriorityTemplate.Controls.Add(this.grpBoxTemplateOptions);
		this.grpBoxPriorityTemplate.Controls.Add(this.cboExistingTemplates);
		this.grpBoxPriorityTemplate.Controls.Add(this.lblExistingTemplates);
		this.grpBoxPriorityTemplate.Controls.Add(this.txtTemplateName);
		this.grpBoxPriorityTemplate.Controls.Add(this.lblTemplateName);
		this.grpBoxPriorityTemplate.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox3 = this.grpBoxPriorityTemplate;
		location = new System.Drawing.Point(9, 6);
		groupBox3.Location = location;
		this.grpBoxPriorityTemplate.Name = "grpBoxPriorityTemplate";
		System.Windows.Forms.GroupBox groupBox4 = this.grpBoxPriorityTemplate;
		size = new System.Drawing.Size(996, 83);
		groupBox4.Size = size;
		this.grpBoxPriorityTemplate.TabIndex = 1;
		this.grpBoxPriorityTemplate.TabStop = false;
		this.grpBoxTemplateOptions.Controls.Add(this.btnAuto);
		this.grpBoxTemplateOptions.Controls.Add(this.btnReset);
		this.grpBoxTemplateOptions.Controls.Add(this.btnUndo);
		System.Windows.Forms.GroupBox groupBox5 = this.grpBoxTemplateOptions;
		location = new System.Drawing.Point(336, 19);
		groupBox5.Location = location;
		this.grpBoxTemplateOptions.Name = "grpBoxTemplateOptions";
		System.Windows.Forms.GroupBox groupBox6 = this.grpBoxTemplateOptions;
		size = new System.Drawing.Size(315, 44);
		groupBox6.Size = size;
		this.grpBoxTemplateOptions.TabIndex = 10;
		this.grpBoxTemplateOptions.TabStop = false;
		this.grpBoxTemplateOptions.Text = "Priority Options";
		System.Windows.Forms.Button button = this.btnAuto;
		location = new System.Drawing.Point(212, 15);
		button.Location = location;
		this.btnAuto.Name = "btnAuto";
		System.Windows.Forms.Button button2 = this.btnAuto;
		size = new System.Drawing.Size(75, 23);
		button2.Size = size;
		this.btnAuto.TabIndex = 2;
		this.btnAuto.Text = "Auto";
		this.btnAuto.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button3 = this.btnReset;
		location = new System.Drawing.Point(119, 15);
		button3.Location = location;
		this.btnReset.Name = "btnReset";
		System.Windows.Forms.Button button4 = this.btnReset;
		size = new System.Drawing.Size(75, 23);
		button4.Size = size;
		this.btnReset.TabIndex = 1;
		this.btnReset.Text = "Reset";
		this.btnReset.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button5 = this.btnUndo;
		location = new System.Drawing.Point(26, 15);
		button5.Location = location;
		this.btnUndo.Name = "btnUndo";
		System.Windows.Forms.Button button6 = this.btnUndo;
		size = new System.Drawing.Size(75, 23);
		button6.Size = size;
		this.btnUndo.TabIndex = 0;
		this.btnUndo.Text = "Undo";
		this.btnUndo.UseVisualStyleBackColor = true;
		this.cboExistingTemplates.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cboExistingTemplates.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cboExistingTemplates;
		location = new System.Drawing.Point(114, 18);
		comboBox.Location = location;
		this.cboExistingTemplates.Name = "cboExistingTemplates";
		System.Windows.Forms.ComboBox comboBox2 = this.cboExistingTemplates;
		size = new System.Drawing.Size(212, 21);
		comboBox2.Size = size;
		this.cboExistingTemplates.TabIndex = 1;
		System.Windows.Forms.Label label = this.lblExistingTemplates;
		location = new System.Drawing.Point(8, 21);
		label.Location = location;
		this.lblExistingTemplates.Name = "lblExistingTemplates";
		System.Windows.Forms.Label label2 = this.lblExistingTemplates;
		size = new System.Drawing.Size(100, 15);
		label2.Size = size;
		this.lblExistingTemplates.TabIndex = 9;
		this.lblExistingTemplates.Text = "Existing Templates";
		System.Windows.Forms.TextBox textBox = this.txtTemplateName;
		location = new System.Drawing.Point(114, 47);
		textBox.Location = location;
		this.txtTemplateName.MaxLength = 50;
		this.txtTemplateName.Name = "txtTemplateName";
		System.Windows.Forms.TextBox textBox2 = this.txtTemplateName;
		size = new System.Drawing.Size(212, 20);
		textBox2.Size = size;
		this.txtTemplateName.TabIndex = 2;
		this.txtTemplateName.Tag = "IsRequired";
		System.Windows.Forms.Label label3 = this.lblTemplateName;
		location = new System.Drawing.Point(8, 50);
		label3.Location = location;
		this.lblTemplateName.Name = "lblTemplateName";
		System.Windows.Forms.Label label4 = this.lblTemplateName;
		size = new System.Drawing.Size(100, 15);
		label4.Size = size;
		this.lblTemplateName.TabIndex = 0;
		this.lblTemplateName.Text = "Template Name";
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
		size = new System.Drawing.Size(1024, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 7;
		System.Windows.Forms.Button button7 = this.btnExit;
		location = new System.Drawing.Point(965, 0);
		button7.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button8 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button8.Size = size;
		this.btnExit.TabIndex = 9;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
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
		System.Windows.Forms.Button button11 = this.btnCancel;
		location = new System.Drawing.Point(565, 0);
		button11.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button12 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button12.Size = size;
		this.btnCancel.TabIndex = 8;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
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
		System.Windows.Forms.Button button15 = this.btnDelete;
		location = new System.Drawing.Point(511, 0);
		button15.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button16 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button16.Size = size;
		this.btnDelete.TabIndex = 7;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button17 = this.btnNext;
		location = new System.Drawing.Point(120, 0);
		button17.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button18 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button18.Size = size;
		this.btnNext.TabIndex = 2;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button19 = this.btnUpdate;
		location = new System.Drawing.Point(457, 0);
		button19.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button20 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button20.Size = size;
		this.btnUpdate.TabIndex = 6;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button21 = this.btnLast;
		location = new System.Drawing.Point(174, 0);
		button21.Location = location;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button22 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button22.Size = size;
		this.btnLast.TabIndex = 3;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button23 = this.btnSave;
		location = new System.Drawing.Point(403, 0);
		button23.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button24 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button24.Size = size;
		this.btnSave.TabIndex = 5;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button25 = this.btnNew;
		location = new System.Drawing.Point(349, 0);
		button25.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button26 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button26.Size = size;
		this.btnNew.TabIndex = 4;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1028, 744);
		this.ClientSize = size;
		this.ControlBox = false;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabShopPriorityTemplate);
		this.KeyPreview = true;
		this.Name = "frmShopPriorityTemplate";
		this.Text = "Shop Priority Template";
		this.TabShopPriorityTemplate.ResumeLayout(false);
		this.TabPgShopPriorityTemplate.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.grpBoxPriorityTemplate.ResumeLayout(false);
		this.grpBoxPriorityTemplate.PerformLayout();
		this.grpBoxTemplateOptions.ResumeLayout(false);
		this.Panel1.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			grdAllRecords.RootTable.HideColumnsWhenGrouped = InheritableBoolean.True;
			grdAllRecords.TotalRow = InheritableBoolean.False;
			GridEXTable rootTable = grdAllRecords.RootTable;
			rootTable.Columns[0].FormatString = "";
			rootTable.Columns[0].Visible = false;
			rootTable.Columns[2].FormatString = "";
			rootTable.Columns[2].Visible = false;
			rootTable.Columns[4].FormatString = "";
			rootTable.Columns[4].TextAlignment = TextAlignment.Far;
			if (grdAllRecords.RootTable.Columns.Count == 7)
			{
				rootTable.Columns[5].Visible = false;
				rootTable.Columns[6].Visible = false;
			}
			rootTable.Columns[1].EditType = EditType.NoEdit;
			rootTable.Columns[3].EditType = EditType.NoEdit;
			rootTable.Columns[4].EditType = EditType.TextBox;
			rootTable = null;
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdAllRecords", grdAllRecords);
			GridEXGroup gridEXGroup = new GridEXGroup();
			gridEXGroup.Column = grdAllRecords.RootTable.Columns[1];
			grdAllRecords.RootTable.Groups.Add(gridEXGroup);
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
			cboExistingTemplates.Enabled = true;
			txtTemplateName.Enabled = true;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Disabled.ToString(), TextCompare: false) == 0)
			{
				cboExistingTemplates.SelectedIndex = 0;
				txtTemplateName.Text = "";
				cboExistingTemplates.Enabled = false;
				txtTemplateName.Enabled = false;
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
				grdAllRecords.Enabled = true;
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
				if (IsValidate(global::Utility.Utility.EnumDataMode.Edit, "BackEndDeleteValidation"))
				{
					DialogResult dialogResult = DialogResult.Yes;
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgDelete"), MessageBoxDefaultButton.Button1);
					if (dialogResult == DialogResult.Yes && new ShopPriorityTemplateDAL().Deleted(mobjModel))
					{
						int num = grdAllRecords.Row;
						GetAllRecords();
						FillCombos();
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

	public void FillCombos(string Condition = "")
	{
		try
		{
			DataTable dataTable = new DataTable();
			dataTable = new ShopPriorityTemplateDAL().GetAll();
			DataRow dataRow = dataTable.NewRow();
			dataRow["Template Name"] = ModUtlVariables.gstrComboZeroIndexString;
			dataTable.Rows.InsertAt(dataRow, 0);
			cboExistingTemplates.DisplayMember = "Template Name";
			cboExistingTemplates.ValueMember = "Template Name";
			cboExistingTemplates.DataSource = dataTable;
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
		checked
		{
			try
			{
				lstPriorities = new List<ShopPriorityTemplate>();
				int recordCount = grdAllRecords.RecordCount;
				int num = 1;
				while (true)
				{
					int num2 = num;
					int num3 = recordCount;
					if (num2 <= num3)
					{
						mobjModel = new ShopPriorityTemplate();
						ShopPriorityTemplate shopPriorityTemplate = mobjModel;
						shopPriorityTemplate.ShopPriorityTemplateID = Conversions.ToInteger(grdAllRecords.GetRow(num).Cells[0].Value.ToString());
						shopPriorityTemplate.TemplateOldName = Conversions.ToString(Interaction.IIf(cboExistingTemplates.SelectedIndex > 0, RuntimeHelpers.GetObjectValue(cboExistingTemplates.SelectedValue), string.Empty));
						shopPriorityTemplate.TemplateName = txtTemplateName.Text;
						shopPriorityTemplate.ShopID = Conversions.ToInteger(grdAllRecords.GetRow(num).Cells[2].Value.ToString());
						shopPriorityTemplate.ShopPriority = (int)Math.Round(Conversion.Val(grdAllRecords.GetRow(num).Cells[4].Value.ToString()));
						lstPriorities.Add(mobjModel);
						shopPriorityTemplate.ActivityLog.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
						shopPriorityTemplate.ActivityLog.ScreenTitle = "Shop Priority Template";
						shopPriorityTemplate.ActivityLog.LogGroup = "Inventory Mgmt";
						shopPriorityTemplate.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
						shopPriorityTemplate = null;
						num++;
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
		bool result = default(bool);
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtTemplateName.Text.Trim(), string.Empty, TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgTemplateNameValidation"));
				txtTemplateName.Focus();
				result = false;
				return result;
			}
			bool flag = new ShopPriorityTemplateDAL().CheckTemplateName(txtTemplateName.Text);
			if (!flag & AllowValidation)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgTemplateNameExistsValidation"));
				txtTemplateName.Focus();
				result = false;
				return result;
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
		cboExistingTemplates.SelectedIndex = 0;
		txtTemplateName.Text = string.Empty;
		AllowValidation = false;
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
				string text = txtTemplateName.Text;
				DialogResult dialogResult = DialogResult.Yes;
				dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgSave"), MessageBoxDefaultButton.Button1);
				if (dialogResult == DialogResult.Yes)
				{
					if (new ShopPriorityTemplateDAL().Add(lstPriorities, Conversions.ToString(Interaction.IIf(cboExistingTemplates.SelectedIndex > 0, cboExistingTemplates.Text, string.Empty))))
					{
						GetAllRecords();
						FillCombos();
						cboExistingTemplates.Text = text.ToString();
					}
					else
					{
						ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgTemplateNameExistsValidation"));
						txtTemplateName.Focus();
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
		try
		{
			if (IsValidate(global::Utility.Utility.EnumDataMode.Edit))
			{
				DialogResult dialogResult = DialogResult.Yes;
				dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgUpdate"), MessageBoxDefaultButton.Button1);
				if (dialogResult == DialogResult.Yes && new ShopPriorityTemplateDAL().Add(lstPriorities, Conversions.ToString(Interaction.IIf(cboExistingTemplates.SelectedIndex > 0, cboExistingTemplates.Text, string.Empty))))
				{
					GetAllRecords();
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

	bool IGeneral.Update(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Update
		return this.Update(Condition);
	}

	private void frmShopPriorityTemplate_FormClosing(object sender, FormClosingEventArgs e)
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

	private void frmShopPriorityTemplate_Resize(object sender, EventArgs e)
	{
	}

	private void frmShopPriorityTemplate_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			FillCombos();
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

	private void frmShopPriorityTemplate_KeyDown(object sender, KeyEventArgs e)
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
				if (cboExistingTemplates.Items.Count > 1)
				{
					cboExistingTemplates.SelectedIndex = 1;
				}
			}
			else if (e.Control & (e.KeyCode == Keys.X))
			{
				if (btnExit.Enabled)
				{
					Close();
				}
			}
			else if (e.Control & (e.KeyCode == Keys.O))
			{
				btnAuto_Click(btnUndo, e);
			}
			else if (e.Control & (e.KeyCode == Keys.T))
			{
				btnAuto_Click(btnReset, e);
			}
			else if (e.Control & (e.KeyCode == Keys.A))
			{
				btnAuto_Click(btnAuto, e);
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
						Help.ShowHelp(this, Application.StartupPath + "\\Help\\CandelaHelp.chm", HelpNavigator.KeywordIndex, "Shop Priority Template");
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
				ReSetControls();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnSave.Name, TextCompare: false) == 0)
			{
				AllowValidation = true;
				Save();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnUpdate.Name, TextCompare: false) == 0)
			{
				AllowValidation = false;
				Save();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnDelete.Name, TextCompare: false) == 0)
			{
				AllowValidation = false;
				Delete();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnCancel.Name, TextCompare: false) == 0)
			{
				if (cboExistingTemplates.Items.Count > 1)
				{
					cboExistingTemplates.SelectedIndex = 1;
				}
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

	private void cboExistingTemplates_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			DataTable dataSource = new DataTable();
			if (cboExistingTemplates.SelectedIndex == 0)
			{
				txtTemplateName.Text = string.Empty;
				dataSource = new ShopPriorityTemplateDAL().GetExistingTemplates(ModUtlVariables.gObjUserInfo.GroupInfo.GroupType, "", ModUtlVariables.gObjUserInfo.UserID, blnIsTemplateSelected: false);
				ApplySecurity(global::Utility.Utility.EnumDataMode.New);
			}
			else if (cboExistingTemplates.SelectedIndex > 0)
			{
				dataSource = new ShopPriorityTemplateDAL().GetExistingTemplates(ModUtlVariables.gObjUserInfo.GroupInfo.GroupType, Conversions.ToString(cboExistingTemplates.SelectedValue), ModUtlVariables.gObjUserInfo.UserID, blnIsTemplateSelected: true);
				txtTemplateName.Text = Conversions.ToString(cboExistingTemplates.SelectedValue);
				ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
			}
			grdAllRecords.DataSource = dataSource;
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

	private void btnAuto_Click(object sender, EventArgs e)
	{
		try
		{
			int num = 1;
			Button button = (Button)sender;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, "btnAuto", TextCompare: false) == 0)
			{
				DataTable dataTable = (DataTable)grdAllRecords.DataSource;
				foreach (DataRow row in dataTable.Rows)
				{
					row[4] = num;
					num = checked(num + 1);
				}
				grdAllRecords.Refetch();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, "btnReset", TextCompare: false) == 0)
			{
				DataTable dataTable2 = (DataTable)grdAllRecords.DataSource;
				foreach (DataRow row2 in dataTable2.Rows)
				{
					row2[4] = 0;
				}
				grdAllRecords.Refetch();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, "btnUndo", TextCompare: false) == 0)
			{
				cboExistingTemplates_SelectedIndexChanged(this, new EventArgs());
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
