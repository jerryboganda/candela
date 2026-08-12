using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Forms;
using Candela.My.Resources;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmMultiTierDiscount : Form, IGeneral
{
	private enum EnumAllRecords
	{
		TierID,
		Checked,
		ProductItemID,
		ProductCode,
		ProductName,
		FromQty,
		ToQty,
		OriginalPrice,
		Price,
		IsNegativePrice,
		IsInValid
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("cboSupplier1")]
	private ComboBox _cboSupplier1;

	[AccessedThroughProperty("UiCtrlProductCode1")]
	private uiCtrlProductCode _UiCtrlProductCode1;

	[AccessedThroughProperty("btnSearch")]
	private Button _btnSearch;

	[AccessedThroughProperty("dtpStartDate")]
	private DateTimePicker _dtpStartDate;

	[AccessedThroughProperty("GridEX1")]
	private GridEX _GridEX1;

	[AccessedThroughProperty("UiCtrlGridBar2")]
	private uiCtrlGridBar _UiCtrlGridBar2;

	[AccessedThroughProperty("TabControl1")]
	private TabControl _TabControl1;

	[AccessedThroughProperty("TabPage1")]
	private TabPage _TabPage1;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("grpSearchLoader")]
	private GroupBox _grpSearchLoader;

	[AccessedThroughProperty("btnCancelSearch")]
	private Button _btnCancelSearch;

	[AccessedThroughProperty("btnExecute")]
	private Button _btnExecute;

	[AccessedThroughProperty("UiCtrlReportCriteria1")]
	private uiCtrlReportCriteria _UiCtrlReportCriteria1;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("btnHelp")]
	private Button _btnHelp;

	[AccessedThroughProperty("btnLoadFile")]
	private Button _btnLoadFile;

	[AccessedThroughProperty("btnCriteriaLoader")]
	private Button _btnCriteriaLoader;

	[AccessedThroughProperty("LblprdCode")]
	private Label _LblprdCode;

	[AccessedThroughProperty("btnAdd")]
	private Button _btnAdd;

	[AccessedThroughProperty("txtToQty")]
	private TextBox _txtToQty;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("txtFromQty")]
	private TextBox _txtFromQty;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("btnok")]
	private Button _btnok;

	[AccessedThroughProperty("OpenFileDialog1")]
	private OpenFileDialog _OpenFileDialog1;

	[AccessedThroughProperty("chkSelectAllProdinGridY")]
	private CheckBox _chkSelectAllProdinGridY;

	[AccessedThroughProperty("uiCtrlProductCode")]
	private uiCtrlProductCode _uiCtrlProductCode;

	public DataTable dtProductHelp;

	public bool CalledFromValidation;

	public bool CalledFromValidationMissingOverlapping;

	private int _intPKDiscountId;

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

	internal virtual ComboBox cboSupplier1
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboSupplier1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cboSupplier1 = value;
		}
	}

	internal virtual uiCtrlProductCode UiCtrlProductCode1
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlProductCode1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UiCtrlProductCode1 = value;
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
			_btnSearch = value;
		}
	}

	internal virtual DateTimePicker dtpStartDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpStartDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpStartDate = value;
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

	internal virtual GroupBox grpSearchLoader
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpSearchLoader;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpSearchLoader = value;
		}
	}

	internal virtual Button btnCancelSearch
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnCancelSearch;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnCancelSearch_Click;
			if (_btnCancelSearch != null)
			{
				_btnCancelSearch.Click -= value2;
			}
			_btnCancelSearch = value;
			if (_btnCancelSearch != null)
			{
				_btnCancelSearch.Click += value2;
			}
		}
	}

	internal virtual Button btnExecute
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnExecute;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnExecute_Click;
			if (_btnExecute != null)
			{
				_btnExecute.Click -= value2;
			}
			_btnExecute = value;
			if (_btnExecute != null)
			{
				_btnExecute.Click += value2;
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
			ColumnActionEventHandler value2 = grdAllRecords_CellUpdated;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.CellUpdated -= value2;
			}
			_grdAllRecords = value;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.CellUpdated += value2;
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

	internal virtual Button btnHelp
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnHelp;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnHelp_Click;
			if (_btnHelp != null)
			{
				_btnHelp.Click -= value2;
			}
			_btnHelp = value;
			if (_btnHelp != null)
			{
				_btnHelp.Click += value2;
			}
		}
	}

	internal virtual Button btnLoadFile
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnLoadFile;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnLoadFile_Click;
			if (_btnLoadFile != null)
			{
				_btnLoadFile.Click -= value2;
			}
			_btnLoadFile = value;
			if (_btnLoadFile != null)
			{
				_btnLoadFile.Click += value2;
			}
		}
	}

	internal virtual Button btnCriteriaLoader
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnCriteriaLoader;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnCriteriaLoader_Click;
			if (_btnCriteriaLoader != null)
			{
				_btnCriteriaLoader.Click -= value2;
			}
			_btnCriteriaLoader = value;
			if (_btnCriteriaLoader != null)
			{
				_btnCriteriaLoader.Click += value2;
			}
		}
	}

	internal virtual Label LblprdCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _LblprdCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LblprdCode = value;
		}
	}

	internal virtual Button btnAdd
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnAdd;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Button1_Click;
			if (_btnAdd != null)
			{
				_btnAdd.Click -= value2;
			}
			_btnAdd = value;
			if (_btnAdd != null)
			{
				_btnAdd.Click += value2;
			}
		}
	}

	internal virtual TextBox txtToQty
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtToQty;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtToQty = value;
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

	internal virtual TextBox txtFromQty
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtFromQty;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtFromQty = value;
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

	internal virtual Button btnok
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnok;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnok_Click;
			if (_btnok != null)
			{
				_btnok.Click -= value2;
			}
			_btnok = value;
			if (_btnok != null)
			{
				_btnok.Click += value2;
			}
		}
	}

	internal virtual OpenFileDialog OpenFileDialog1
	{
		[DebuggerNonUserCode]
		get
		{
			return _OpenFileDialog1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_OpenFileDialog1 = value;
		}
	}

	internal virtual CheckBox chkSelectAllProdinGridY
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkSelectAllProdinGridY;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkSelectAllProdinGridY_CheckedChanged;
			if (_chkSelectAllProdinGridY != null)
			{
				_chkSelectAllProdinGridY.CheckedChanged -= value2;
			}
			_chkSelectAllProdinGridY = value;
			if (_chkSelectAllProdinGridY != null)
			{
				_chkSelectAllProdinGridY.CheckedChanged += value2;
			}
		}
	}

	internal virtual uiCtrlProductCode uiCtrlProductCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _uiCtrlProductCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_uiCtrlProductCode = value;
		}
	}

	public int intPKDiscountId
	{
		get
		{
			return _intPKDiscountId;
		}
		set
		{
			_intPKDiscountId = value;
		}
	}

	public frmMultiTierDiscount()
	{
		base.Load += frmMultiTierDiscount_Load;
		base.KeyDown += frmMultiTierDiscount_KeyDown;
		__ENCAddToList(this);
		dtProductHelp = new DataTable();
		CalledFromValidation = false;
		CalledFromValidationMissingOverlapping = false;
		_intPKDiscountId = 0;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.frmMultiTierDiscount));
		Model.ProductControl productControl = new Model.ProductControl();
		this.Label5 = new System.Windows.Forms.Label();
		this.Label3 = new System.Windows.Forms.Label();
		this.Label2 = new System.Windows.Forms.Label();
		this.cboSupplier1 = new System.Windows.Forms.ComboBox();
		this.btnSearch = new System.Windows.Forms.Button();
		this.dtpStartDate = new System.Windows.Forms.DateTimePicker();
		this.GridEX1 = new Janus.Windows.GridEX.GridEX();
		this.TabControl1 = new System.Windows.Forms.TabControl();
		this.TabPage1 = new System.Windows.Forms.TabPage();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.grpSearchLoader = new System.Windows.Forms.GroupBox();
		this.btnCancelSearch = new System.Windows.Forms.Button();
		this.btnExecute = new System.Windows.Forms.Button();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.chkSelectAllProdinGridY = new System.Windows.Forms.CheckBox();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.btnAdd = new System.Windows.Forms.Button();
		this.txtToQty = new System.Windows.Forms.TextBox();
		this.Label4 = new System.Windows.Forms.Label();
		this.txtFromQty = new System.Windows.Forms.TextBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.btnHelp = new System.Windows.Forms.Button();
		this.btnLoadFile = new System.Windows.Forms.Button();
		this.btnCriteriaLoader = new System.Windows.Forms.Button();
		this.LblprdCode = new System.Windows.Forms.Label();
		this.btnok = new System.Windows.Forms.Button();
		this.OpenFileDialog1 = new System.Windows.Forms.OpenFileDialog();
		this.UiCtrlReportCriteria1 = new Candela.uiCtrlReportCriteria();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.uiCtrlProductCode = new Candela.uiCtrlProductCode();
		this.UiCtrlProductCode1 = new Candela.uiCtrlProductCode();
		this.UiCtrlGridBar2 = new Candela.uiCtrlGridBar();
		((System.ComponentModel.ISupportInitialize)this.GridEX1).BeginInit();
		this.TabControl1.SuspendLayout();
		this.TabPage1.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		this.grpSearchLoader.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.GroupBox1.SuspendLayout();
		this.SuspendLayout();
		this.Label5.AutoSize = true;
		System.Windows.Forms.Label label = this.Label5;
		System.Drawing.Point location = new System.Drawing.Point(3, 57);
		label.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label2 = this.Label5;
		System.Drawing.Size size = new System.Drawing.Size(72, 13);
		label2.Size = size;
		this.Label5.TabIndex = 2;
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label3;
		location = new System.Drawing.Point(3, 25);
		label3.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label4 = this.Label3;
		size = new System.Drawing.Size(45, 13);
		label4.Size = size;
		this.Label3.TabIndex = 1;
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label2;
		location = new System.Drawing.Point(341, 25);
		label5.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label6 = this.Label2;
		size = new System.Drawing.Size(55, 13);
		label6.Size = size;
		this.Label2.TabIndex = 4;
		this.cboSupplier1.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this.cboSupplier1.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
		this.cboSupplier1.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cboSupplier1;
		location = new System.Drawing.Point(128, 19);
		comboBox.Location = location;
		this.cboSupplier1.Name = "cboSupplier1";
		System.Windows.Forms.ComboBox comboBox2 = this.cboSupplier1;
		size = new System.Drawing.Size(185, 21);
		comboBox2.Size = size;
		this.cboSupplier1.TabIndex = 21;
		System.Windows.Forms.Button button = this.btnSearch;
		location = new System.Drawing.Point(344, 47);
		button.Location = location;
		this.btnSearch.Name = "btnSearch";
		System.Windows.Forms.Button button2 = this.btnSearch;
		size = new System.Drawing.Size(75, 23);
		button2.Size = size;
		this.btnSearch.TabIndex = 28;
		this.btnSearch.Text = "Search";
		this.btnSearch.UseVisualStyleBackColor = true;
		this.dtpStartDate.CausesValidation = false;
		this.dtpStartDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpStartDate;
		location = new System.Drawing.Point(423, 20);
		dateTimePicker.Location = location;
		this.dtpStartDate.Name = "dtpStartDate";
		this.dtpStartDate.ShowCheckBox = true;
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpStartDate;
		size = new System.Drawing.Size(122, 20);
		dateTimePicker2.Size = size;
		this.dtpStartDate.TabIndex = 29;
		this.GridEX1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GridEX1.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.GridEX1.EmptyRows = true;
		this.GridEX1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.GridEX1.GroupByBoxVisible = false;
		this.GridEX1.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.GridEX1;
		location = new System.Drawing.Point(6, 56);
		gridEX.Location = location;
		this.GridEX1.Name = "GridEX1";
		this.GridEX1.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.GridEX1;
		size = new System.Drawing.Size(787, 255);
		gridEX2.Size = size;
		this.GridEX1.TabIndex = 23;
		this.GridEX1.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.GridEX1.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.TabControl1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.TabControl1.Controls.Add(this.TabPage1);
		System.Windows.Forms.TabControl tabControl = this.TabControl1;
		location = new System.Drawing.Point(3, 2);
		tabControl.Location = location;
		this.TabControl1.Name = "TabControl1";
		this.TabControl1.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabControl2 = this.TabControl1;
		size = new System.Drawing.Size(819, 573);
		tabControl2.Size = size;
		this.TabControl1.TabIndex = 7;
		this.TabPage1.Controls.Add(this.GroupBox2);
		this.TabPage1.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPage = this.TabPage1;
		location = new System.Drawing.Point(4, 22);
		tabPage.Location = location;
		this.TabPage1.Name = "TabPage1";
		System.Windows.Forms.TabPage tabPage2 = this.TabPage1;
		System.Windows.Forms.Padding padding = new System.Windows.Forms.Padding(3);
		tabPage2.Padding = padding;
		System.Windows.Forms.TabPage tabPage3 = this.TabPage1;
		size = new System.Drawing.Size(811, 547);
		tabPage3.Size = size;
		this.TabPage1.TabIndex = 0;
		this.TabPage1.Text = "Quantity Break Discount ";
		this.TabPage1.UseVisualStyleBackColor = true;
		this.GroupBox2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox2.Controls.Add(this.grpSearchLoader);
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox2.Controls.Add(this.grdAllRecords);
		this.GroupBox2.Controls.Add(this.chkSelectAllProdinGridY);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox2;
		location = new System.Drawing.Point(4, 106);
		groupBox.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox2;
		size = new System.Drawing.Size(801, 438);
		groupBox2.Size = size;
		this.GroupBox2.TabIndex = 24;
		this.GroupBox2.TabStop = false;
		this.GroupBox2.Text = "Product Detail";
		this.grpSearchLoader.Controls.Add(this.btnCancelSearch);
		this.grpSearchLoader.Controls.Add(this.btnExecute);
		this.grpSearchLoader.Controls.Add(this.UiCtrlReportCriteria1);
		System.Windows.Forms.GroupBox groupBox3 = this.grpSearchLoader;
		location = new System.Drawing.Point(6, 19);
		groupBox3.Location = location;
		this.grpSearchLoader.Name = "grpSearchLoader";
		System.Windows.Forms.GroupBox groupBox4 = this.grpSearchLoader;
		size = new System.Drawing.Size(795, 223);
		groupBox4.Size = size;
		this.grpSearchLoader.TabIndex = 31;
		this.grpSearchLoader.TabStop = false;
		this.grpSearchLoader.Visible = false;
		System.Windows.Forms.Button button3 = this.btnCancelSearch;
		location = new System.Drawing.Point(709, 15);
		button3.Location = location;
		this.btnCancelSearch.Name = "btnCancelSearch";
		System.Windows.Forms.Button button4 = this.btnCancelSearch;
		size = new System.Drawing.Size(48, 48);
		button4.Size = size;
		this.btnCancelSearch.TabIndex = 10;
		this.btnCancelSearch.Tag = "HideText";
		this.btnCancelSearch.Text = " ";
		this.btnCancelSearch.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button5 = this.btnExecute;
		location = new System.Drawing.Point(474, 15);
		button5.Location = location;
		this.btnExecute.Name = "btnExecute";
		System.Windows.Forms.Button button6 = this.btnExecute;
		size = new System.Drawing.Size(48, 48);
		button6.Size = size;
		this.btnExecute.TabIndex = 9;
		this.btnExecute.Tag = "HideText";
		this.btnExecute.Text = " ";
		this.btnExecute.UseVisualStyleBackColor = true;
		this.grdAllRecords.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.EmptyRows = true;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX3 = this.grdAllRecords;
		location = new System.Drawing.Point(6, 56);
		gridEX3.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX4 = this.grdAllRecords;
		size = new System.Drawing.Size(794, 399);
		gridEX4.Size = size;
		this.grdAllRecords.TabIndex = 23;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.chkSelectAllProdinGridY.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkSelectAllProdinGridY;
		location = new System.Drawing.Point(13, 27);
		checkBox.Location = location;
		this.chkSelectAllProdinGridY.Name = "chkSelectAllProdinGridY";
		System.Windows.Forms.CheckBox checkBox2 = this.chkSelectAllProdinGridY;
		size = new System.Drawing.Size(37, 17);
		checkBox2.Size = size;
		this.chkSelectAllProdinGridY.TabIndex = 41;
		this.chkSelectAllProdinGridY.Text = "All";
		this.chkSelectAllProdinGridY.UseVisualStyleBackColor = true;
		this.GroupBox1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox1.Controls.Add(this.uiCtrlProductCode);
		this.GroupBox1.Controls.Add(this.btnAdd);
		this.GroupBox1.Controls.Add(this.txtToQty);
		this.GroupBox1.Controls.Add(this.Label4);
		this.GroupBox1.Controls.Add(this.txtFromQty);
		this.GroupBox1.Controls.Add(this.Label1);
		this.GroupBox1.Controls.Add(this.btnHelp);
		this.GroupBox1.Controls.Add(this.btnLoadFile);
		this.GroupBox1.Controls.Add(this.btnCriteriaLoader);
		this.GroupBox1.Controls.Add(this.LblprdCode);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox1;
		location = new System.Drawing.Point(10, 6);
		groupBox5.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox1;
		size = new System.Drawing.Size(794, 94);
		groupBox6.Size = size;
		this.GroupBox1.TabIndex = 5;
		this.GroupBox1.TabStop = false;
		System.Windows.Forms.Button button7 = this.btnAdd;
		location = new System.Drawing.Point(690, 16);
		button7.Location = location;
		this.btnAdd.Name = "btnAdd";
		System.Windows.Forms.Button button8 = this.btnAdd;
		size = new System.Drawing.Size(40, 34);
		button8.Size = size;
		this.btnAdd.TabIndex = 4;
		this.btnAdd.Text = "+";
		this.btnAdd.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox = this.txtToQty;
		location = new System.Drawing.Point(538, 21);
		textBox.Location = location;
		this.txtToQty.MaxLength = 12;
		this.txtToQty.Name = "txtToQty";
		System.Windows.Forms.TextBox textBox2 = this.txtToQty;
		size = new System.Drawing.Size(127, 20);
		textBox2.Size = size;
		this.txtToQty.TabIndex = 3;
		this.txtToQty.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.Label4.AutoSize = true;
		System.Windows.Forms.Label label7 = this.Label4;
		location = new System.Drawing.Point(493, 28);
		label7.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label8 = this.Label4;
		size = new System.Drawing.Size(39, 13);
		label8.Size = size;
		this.Label4.TabIndex = 40;
		this.Label4.Text = "To Qty";
		System.Windows.Forms.TextBox textBox3 = this.txtFromQty;
		location = new System.Drawing.Point(340, 21);
		textBox3.Location = location;
		this.txtFromQty.MaxLength = 12;
		this.txtFromQty.Name = "txtFromQty";
		System.Windows.Forms.TextBox textBox4 = this.txtFromQty;
		size = new System.Drawing.Size(127, 20);
		textBox4.Size = size;
		this.txtFromQty.TabIndex = 2;
		this.txtFromQty.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label9 = this.Label1;
		location = new System.Drawing.Point(285, 28);
		label9.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label10 = this.Label1;
		size = new System.Drawing.Size(49, 13);
		label10.Size = size;
		this.Label1.TabIndex = 38;
		this.Label1.Text = "From Qty";
		this.btnHelp.BackgroundImage = Candela.My.Resources.Resources.Help;
		this.btnHelp.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
		System.Windows.Forms.Button button9 = this.btnHelp;
		location = new System.Drawing.Point(144, 60);
		button9.Location = location;
		this.btnHelp.Name = "btnHelp";
		System.Windows.Forms.Button button10 = this.btnHelp;
		size = new System.Drawing.Size(27, 23);
		button10.Size = size;
		this.btnHelp.TabIndex = 6;
		this.btnHelp.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button11 = this.btnLoadFile;
		location = new System.Drawing.Point(84, 60);
		button11.Location = location;
		this.btnLoadFile.Name = "btnLoadFile";
		System.Windows.Forms.Button button12 = this.btnLoadFile;
		size = new System.Drawing.Size(59, 23);
		button12.Size = size;
		this.btnLoadFile.TabIndex = 5;
		this.btnLoadFile.Text = "Load File";
		this.btnLoadFile.UseVisualStyleBackColor = true;
		this.btnCriteriaLoader.Image = (System.Drawing.Image)resources.GetObject("btnCriteriaLoader.Image");
		System.Windows.Forms.Button button13 = this.btnCriteriaLoader;
		location = new System.Drawing.Point(186, 53);
		button13.Location = location;
		this.btnCriteriaLoader.Name = "btnCriteriaLoader";
		System.Windows.Forms.Button button14 = this.btnCriteriaLoader;
		size = new System.Drawing.Size(48, 30);
		button14.Size = size;
		this.btnCriteriaLoader.TabIndex = 7;
		this.btnCriteriaLoader.Tag = "HideText";
		this.btnCriteriaLoader.UseVisualStyleBackColor = true;
		this.LblprdCode.AutoSize = true;
		System.Windows.Forms.Label lblprdCode = this.LblprdCode;
		location = new System.Drawing.Point(3, 28);
		lblprdCode.Location = location;
		this.LblprdCode.Name = "LblprdCode";
		System.Windows.Forms.Label lblprdCode2 = this.LblprdCode;
		size = new System.Drawing.Size(72, 13);
		lblprdCode2.Size = size;
		this.LblprdCode.TabIndex = 2;
		this.LblprdCode.Text = "Product Code";
		System.Windows.Forms.Button button15 = this.btnok;
		location = new System.Drawing.Point(742, 604);
		button15.Location = location;
		this.btnok.Name = "btnok";
		System.Windows.Forms.Button button16 = this.btnok;
		size = new System.Drawing.Size(75, 21);
		button16.Size = size;
		this.btnok.TabIndex = 32;
		this.btnok.Text = "OK";
		this.btnok.UseVisualStyleBackColor = true;
		this.OpenFileDialog1.FileName = "OpenFileDialog1";
		this.UiCtrlReportCriteria1.BackColor = System.Drawing.Color.Transparent;
		this.UiCtrlReportCriteria1.Dock = System.Windows.Forms.DockStyle.Fill;
		this.UiCtrlReportCriteria1.EnableSizeAndColor = true;
		Candela.uiCtrlReportCriteria uiCtrlReportCriteria2 = this.UiCtrlReportCriteria1;
		location = new System.Drawing.Point(3, 16);
		uiCtrlReportCriteria2.Location = location;
		this.UiCtrlReportCriteria1.Name = "UiCtrlReportCriteria1";
		Candela.uiCtrlReportCriteria uiCtrlReportCriteria3 = this.UiCtrlReportCriteria1;
		size = new System.Drawing.Size(789, 204);
		uiCtrlReportCriteria3.Size = size;
		this.UiCtrlReportCriteria1.TabIndex = 0;
		this.UiCtrlReportCriteria1.WhereString = " AND tblDefProductPrice.end_date Is Null\r\n";
		this.UiCtrlGridBar1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(51, 19);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(744, 27);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 24;
		this.UiCtrlGridBar1.TabStop = false;
		this.uiCtrlProductCode.AllowHold = false;
		this.uiCtrlProductCode.AllowiWeightBarCodeScanning = false;
		this.uiCtrlProductCode.ApplyLineItemFilter = false;
		this.uiCtrlProductCode.BarcodeType = "";
		this.uiCtrlProductCode.batchNo = "";
		this.uiCtrlProductCode.ClearAfterSelection = false;
		this.uiCtrlProductCode.CombinitionCode = "";
		this.uiCtrlProductCode.CombinitionID = 0;
		this.uiCtrlProductCode.CombinitionName = "";
		this.uiCtrlProductCode.CompleteLengthWhenEmpty = true;
		this.uiCtrlProductCode.ConFactor = 1.0;
		this.uiCtrlProductCode.CostPrice = 0.0;
		this.uiCtrlProductCode.CustomerBarCodeEnabled = false;
		this.uiCtrlProductCode.EditMask = null;
		this.uiCtrlProductCode.EnableMissedSale = false;
		this.uiCtrlProductCode.EnableProductCodeSecurity = false;
		this.uiCtrlProductCode.FilterByLineItemCombo = null;
		this.uiCtrlProductCode.IsLoyaltyClubItem = false;
		this.uiCtrlProductCode.IsNestedBarcode = false;
		this.uiCtrlProductCode.IsNewRecord = false;
		this.uiCtrlProductCode.IsOneLoadLineItem = false;
		this.uiCtrlProductCode.IsWeightedBarcode = false;
		this.uiCtrlProductCode.KeepFocus = false;
		this.uiCtrlProductCode.LastKeyPressed = System.Windows.Forms.Keys.None;
		this.uiCtrlProductCode.LastSelectedLineItem = null;
		this.uiCtrlProductCode.LineItemID = 0;
		this.uiCtrlProductCode.LineItemName = "";
		Candela.uiCtrlProductCode obj = this.uiCtrlProductCode;
		location = new System.Drawing.Point(81, 21);
		obj.Location = location;
		this.uiCtrlProductCode.Name = "uiCtrlProductCode";
		this.uiCtrlProductCode.NestedBarcodeID = 0L;
		this.uiCtrlProductCode.NestedBarcodePackQty = 0.0;
		this.uiCtrlProductCode.NewMode = false;
		this.uiCtrlProductCode.Price = 0.0;
		this.uiCtrlProductCode.ProdControl = null;
		this.uiCtrlProductCode.ProductCode = "";
		this.uiCtrlProductCode.ProductCombinitionID = 0;
		this.uiCtrlProductCode.ProductHelpKey = System.Windows.Forms.Keys.None;
		this.uiCtrlProductCode.ProductHelpKeyWithAllLineItems = System.Windows.Forms.Keys.None;
		this.uiCtrlProductCode.ProductHelpKeyWithAttributes = System.Windows.Forms.Keys.None;
		this.uiCtrlProductCode.ProductID = 0;
		this.uiCtrlProductCode.ProductItemID = 0;
		this.uiCtrlProductCode.ProductTemplateKey = System.Windows.Forms.Keys.None;
		this.uiCtrlProductCode.Remarks = "";
		this.uiCtrlProductCode.RFIDProduct = false;
		this.uiCtrlProductCode.RFIDScanned = true;
		this.uiCtrlProductCode.RFIDWhere = false;
		this.uiCtrlProductCode.ScanningMode = Candela.uiCtrlProductCode.BarCodeStyles.StandardBarCode;
		this.uiCtrlProductCode.SessionQty = 0.0;
		Candela.uiCtrlProductCode obj2 = this.uiCtrlProductCode;
		size = new System.Drawing.Size(184, 20);
		obj2.Size = size;
		this.uiCtrlProductCode.SizeCode = "";
		this.uiCtrlProductCode.SizeID = 0;
		this.uiCtrlProductCode.SizeName = "";
		this.uiCtrlProductCode.SKUHelpKey = System.Windows.Forms.Keys.F1;
		this.uiCtrlProductCode.SKUHelpKeyWithNestedBarcodes = System.Windows.Forms.Keys.None;
		this.uiCtrlProductCode.SKUHelpKeyWithPackQty = System.Windows.Forms.Keys.None;
		this.uiCtrlProductCode.SKUShopWiseHelpKey = System.Windows.Forms.Keys.None;
		this.uiCtrlProductCode.SKUShopWiseHelpKeyWithQty = System.Windows.Forms.Keys.None;
		this.uiCtrlProductCode.Stock = 0.0;
		this.uiCtrlProductCode.SupplierID = "";
		this.uiCtrlProductCode.TabIndex = 1;
		this.uiCtrlProductCode.Tag = null;
		this.uiCtrlProductCode.UsingForSessions = false;
		this.uiCtrlProductCode.VAT = 0.0;
		this.uiCtrlProductCode.VatType = "";
		this.uiCtrlProductCode.VatValue = 0.0;
		this.uiCtrlProductCode.WhichKeyPressed = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.AllowHold = false;
		this.UiCtrlProductCode1.AllowiWeightBarCodeScanning = true;
		this.UiCtrlProductCode1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.UiCtrlProductCode1.ApplyLineItemFilter = false;
		this.UiCtrlProductCode1.BarcodeType = "";
		this.UiCtrlProductCode1.batchNo = "";
		this.UiCtrlProductCode1.ClearAfterSelection = false;
		this.UiCtrlProductCode1.CombinitionCode = "";
		this.UiCtrlProductCode1.CombinitionID = 0;
		this.UiCtrlProductCode1.CombinitionName = "";
		this.UiCtrlProductCode1.CompleteLengthWhenEmpty = true;
		this.UiCtrlProductCode1.ConFactor = 1.0;
		this.UiCtrlProductCode1.CostPrice = 0.0;
		this.UiCtrlProductCode1.CustomerBarCodeEnabled = true;
		this.UiCtrlProductCode1.EditMask = null;
		this.UiCtrlProductCode1.EnableMissedSale = false;
		this.UiCtrlProductCode1.EnableProductCodeSecurity = false;
		this.UiCtrlProductCode1.FilterByLineItemCombo = null;
		this.UiCtrlProductCode1.IsLoyaltyClubItem = false;
		this.UiCtrlProductCode1.IsNestedBarcode = false;
		this.UiCtrlProductCode1.IsNewRecord = false;
		this.UiCtrlProductCode1.IsOneLoadLineItem = false;
		this.UiCtrlProductCode1.IsWeightedBarcode = false;
		this.UiCtrlProductCode1.KeepFocus = true;
		this.UiCtrlProductCode1.LastKeyPressed = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.LastSelectedLineItem = null;
		this.UiCtrlProductCode1.LineItemID = 0;
		this.UiCtrlProductCode1.LineItemName = "";
		Candela.uiCtrlProductCode uiCtrlProductCode2 = this.UiCtrlProductCode1;
		location = new System.Drawing.Point(128, 50);
		uiCtrlProductCode2.Location = location;
		this.UiCtrlProductCode1.Name = "UiCtrlProductCode1";
		this.UiCtrlProductCode1.NestedBarcodeID = 0L;
		this.UiCtrlProductCode1.NestedBarcodePackQty = 0.0;
		this.UiCtrlProductCode1.NewMode = false;
		this.UiCtrlProductCode1.Price = 0.0;
		productControl.AllowHold = false;
		productControl.AllowiWeightBarCodeScanning = false;
		productControl.ApplyLineItemFilter = false;
		productControl.BarcodeType = "";
		productControl.batchNo = "";
		productControl.ClearAfterSelection = true;
		productControl.CombinitionCode = "";
		productControl.CombinitionID = 0;
		productControl.CombinitionName = "";
		productControl.ConFactor = 1.0;
		productControl.CostPrice = 0.0;
		productControl.CustomerBarCodeEnabled = false;
		productControl.EditMask = "";
		productControl.IsLoyaltyClubItem = false;
		productControl.IsNestedBarcode = false;
		productControl.IsNewRecord = false;
		productControl.IsOneLoadLineItem = false;
		productControl.IsUserDefine = false;
		productControl.IsWeightedBarcode = false;
		productControl.KeepFocus = true;
		productControl.LastSelectedLineItem = null;
		productControl.LastSelectedSKUID = 0L;
		productControl.LineItemID = 0;
		productControl.LineItemName = "";
		productControl.NestedBarcodeID = 0L;
		productControl.NestedBarcodePackQty = 0.0;
		productControl.NewMode = false;
		productControl.OtherCode = null;
		productControl.Price = 0.0;
		productControl.ProductCode = "";
		productControl.ProductCombinitionID = 0;
		productControl.ProductID = 0;
		productControl.ProductItemID = 0;
		productControl.ProductName = "";
		productControl.Qty = 0.0;
		productControl.Remarks = "";
		productControl.RFIDProduct = false;
		productControl.ScanningMode = Model.ProductControl.BarCodeStyles.StandardBarCode;
		productControl.SessionQty = 0.0;
		productControl.SizeCode = "";
		productControl.SizeID = 0;
		productControl.SizeName = "";
		productControl.SKUHelpKeyWithNestedBarcodes = System.Windows.Forms.Keys.None;
		productControl.SKUHelpKeyWithPackQty = System.Windows.Forms.Keys.None;
		productControl.SKUShopWiseHelpKeyWithQty = System.Windows.Forms.Keys.None;
		productControl.Stock = 0.0;
		productControl.SupplierID = "";
		productControl.Tag = "";
		productControl.Text = "";
		productControl.UsingForSessions = false;
		productControl.VAT = 0.0;
		productControl.VatType = "";
		productControl.VatValue = 0.0;
		productControl.WhichKeyPressed = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.ProdControl = productControl;
		this.UiCtrlProductCode1.ProductCode = "";
		this.UiCtrlProductCode1.ProductCombinitionID = 0;
		this.UiCtrlProductCode1.ProductHelpKey = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.ProductHelpKeyWithAllLineItems = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.ProductHelpKeyWithAttributes = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.ProductID = 0;
		this.UiCtrlProductCode1.ProductItemID = 0;
		this.UiCtrlProductCode1.ProductTemplateKey = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.Remarks = "";
		this.UiCtrlProductCode1.RFIDProduct = false;
		this.UiCtrlProductCode1.RFIDScanned = true;
		this.UiCtrlProductCode1.RFIDWhere = false;
		this.UiCtrlProductCode1.ScanningMode = Candela.uiCtrlProductCode.BarCodeStyles.StandardBarCode;
		this.UiCtrlProductCode1.SessionQty = 0.0;
		Candela.uiCtrlProductCode uiCtrlProductCode3 = this.UiCtrlProductCode1;
		size = new System.Drawing.Size(185, 20);
		uiCtrlProductCode3.Size = size;
		this.UiCtrlProductCode1.SizeCode = "";
		this.UiCtrlProductCode1.SizeID = 0;
		this.UiCtrlProductCode1.SizeName = "";
		this.UiCtrlProductCode1.SKUHelpKey = System.Windows.Forms.Keys.F1;
		this.UiCtrlProductCode1.SKUHelpKeyWithNestedBarcodes = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.SKUHelpKeyWithPackQty = System.Windows.Forms.Keys.F4;
		this.UiCtrlProductCode1.SKUShopWiseHelpKey = System.Windows.Forms.Keys.F5;
		this.UiCtrlProductCode1.SKUShopWiseHelpKeyWithQty = System.Windows.Forms.Keys.F6;
		this.UiCtrlProductCode1.Stock = 0.0;
		this.UiCtrlProductCode1.SupplierID = "";
		this.UiCtrlProductCode1.TabIndex = 27;
		this.UiCtrlProductCode1.Tag = "";
		this.UiCtrlProductCode1.UsingForSessions = false;
		this.UiCtrlProductCode1.VAT = 0.0;
		this.UiCtrlProductCode1.VatType = "";
		this.UiCtrlProductCode1.VatValue = 0.0;
		this.UiCtrlProductCode1.WhichKeyPressed = System.Windows.Forms.Keys.None;
		this.UiCtrlGridBar2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		Candela.uiCtrlGridBar uiCtrlGridBar4 = this.UiCtrlGridBar2;
		location = new System.Drawing.Point(6, 19);
		uiCtrlGridBar4.Location = location;
		this.UiCtrlGridBar2.MyGrid = this.GridEX1;
		this.UiCtrlGridBar2.Name = "UiCtrlGridBar2";
		Candela.uiCtrlGridBar uiCtrlGridBar5 = this.UiCtrlGridBar2;
		size = new System.Drawing.Size(787, 27);
		uiCtrlGridBar5.Size = size;
		this.UiCtrlGridBar2.TabIndex = 24;
		this.UiCtrlGridBar2.TabStop = false;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		size = new System.Drawing.Size(823, 633);
		this.ClientSize = size;
		this.ControlBox = false;
		this.Controls.Add(this.btnok);
		this.Controls.Add(this.TabControl1);
		this.KeyPreview = true;
		this.MaximizeBox = false;
		size = new System.Drawing.Size(839, 672);
		this.MaximumSize = size;
		this.MinimizeBox = false;
		size = new System.Drawing.Size(839, 672);
		this.MinimumSize = size;
		this.Name = "frmMultiTierDiscount";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Quantity Break Discount";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		((System.ComponentModel.ISupportInitialize)this.GridEX1).EndInit();
		this.TabControl1.ResumeLayout(false);
		this.TabPage1.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox2.PerformLayout();
		this.grpSearchLoader.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.ResumeLayout(false);
	}

	private void btnCriteriaLoader_Click(object sender, EventArgs e)
	{
		try
		{
			UiCtrlReportCriteria1.ConfigureControl();
			UiCtrlReportCriteria1.lstLineItems.ListItem.SelectedIndex = 0;
			grpSearchLoader.Visible = true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmMultiTierDiscount_Load(object sender, EventArgs e)
	{
		try
		{
			bool result = false;
			try
			{
				bool.TryParse(global::Utility.Utility.GetSystemConfigurationValue("is_auto_hold_product"), out result);
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
			btnCriteriaLoader.ImageList = ModUtlVariables.gobjMyImageListForOperationBar;
			btnCriteriaLoader.ImageKey = "OpenPopUP";
			btnExecute.ImageList = ModUtlVariables.gobjMyImageListForOperationBar;
			btnExecute.ImageKey = "Eexecute";
			btnCancelSearch.ImageList = ModUtlVariables.gobjMyImageListForOperationBar;
			btnCancelSearch.ImageKey = "Exit";
			ReSetControls();
			grdAllRecords.DataSource = null;
			if (dtProductHelp == null)
			{
				dtProductHelp = new DataTable();
			}
			if (dtProductHelp.Columns.Count <= 0)
			{
				DataColumn column = new DataColumn("TierID", typeof(int));
				dtProductHelp.Columns.Add(column);
				DataColumn column2 = new DataColumn("Checked", typeof(bool));
				dtProductHelp.Columns.Add(column2);
				DataColumn column3 = new DataColumn("ProductItemID", typeof(int));
				dtProductHelp.Columns.Add(column3);
				DataColumn column4 = new DataColumn("ProductCode", typeof(string));
				dtProductHelp.Columns.Add(column4);
				DataColumn column5 = new DataColumn("ProductName", typeof(string));
				dtProductHelp.Columns.Add(column5);
				DataColumn column6 = new DataColumn("FromQty", typeof(int));
				dtProductHelp.Columns.Add(column6);
				DataColumn column7 = new DataColumn("ToQty", typeof(int));
				dtProductHelp.Columns.Add(column7);
				DataColumn column8 = new DataColumn("OriginalPrice", typeof(double));
				dtProductHelp.Columns.Add(column8);
				DataColumn column9 = new DataColumn("Price", typeof(double));
				dtProductHelp.Columns.Add(column9);
				DataColumn column10 = new DataColumn("IsNegativePrice", typeof(bool));
				dtProductHelp.Columns.Add(column10);
				DataColumn column11 = new DataColumn("IsInValid", typeof(bool));
				dtProductHelp.Columns.Add(column11);
			}
			grdAllRecords.DataSource = dtProductHelp;
			dtProductHelp.Columns[9].Expression = "Iif(isnull([OriginalPrice],0) - isnull([Price],0)<0,1,0) ";
			ApplyGridSettings();
			if (CalledFromValidation)
			{
				ApplyGridFormat("Neg");
			}
			else if (CalledFromValidationMissingOverlapping)
			{
				ApplyGridFormat();
			}
			else if (dtProductHelp.Rows.Count <= 0 && intPKDiscountId != 0)
			{
				string empty = string.Empty;
				empty = "select Tier_ID [TierID],CAST(1 AS bit) Checked, tbldefdiscountProductsTier.Product_Item_ID as [ProductItemId], CASE WHEN IsNull(IsAssortmentEnabled, 0) = 0 THEN  tblDefProducts.Product_number  ELSE  tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code END AS  [ProductCode], item_name [ProductName],From_Qty [FromQty], To_Qty [ToQty], product_price [OriginalPrice], Price, 0 as IsNegativePrice,0 as IsInValid from tbldefdiscountProductsTier inner join tblproductitem on tbldefdiscountProductsTier.product_item_id= tblproductitem.product_item_id inner join tbldefproducts on tbldefproducts.product_id= tblproductitem.product_id inner join tbldefproductprice on tbldefproductprice.product_item_id = tblproductitem.product_item_id INNER JOIN tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN tblDefCombinitions ON tblProductItem.Combinition_ID = tblDefCombinitions.combinition_id Inner join tblDefLineItems ON tblDefLineItems.Line_Item_ID = tblDefProducts.Line_Item_ID  where end_date is null and discount_id=" + Conversions.ToString(intPKDiscountId) + "";
				DataTable dataTable = new DALReports().GetDataTable(empty);
				grdAllRecords.DataSource = dataTable;
				dataTable.Columns[9].Expression = "Iif(isnull([OriginalPrice],0) - isnull([Price],0)<0,1,0) ";
				grdAllRecords.RetrieveStructure();
				ApplyGridSettings();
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

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			if (grdAllRecords.RootTable != null)
			{
				grdAllRecords.RootTable.Columns[0].Visible = false;
				grdAllRecords.RootTable.Columns[2].Visible = false;
				grdAllRecords.RootTable.Columns[1].EditType = EditType.CheckBox;
				grdAllRecords.RootTable.Columns[1].FilterEditType = FilterEditType.NoEdit;
				grdAllRecords.RootTable.Columns[1].Caption = "";
				grdAllRecords.RootTable.Columns[1].Width = 50;
				grdAllRecords.RootTable.Columns[3].EditType = EditType.NoEdit;
				grdAllRecords.RootTable.Columns[3].FilterEditType = FilterEditType.TextBox;
				grdAllRecords.RootTable.Columns[4].EditType = EditType.NoEdit;
				grdAllRecords.RootTable.Columns[4].FilterEditType = FilterEditType.TextBox;
				grdAllRecords.RootTable.Columns[7].EditType = EditType.NoEdit;
				grdAllRecords.RootTable.Columns[7].FilterEditType = FilterEditType.TextBox;
				grdAllRecords.RootTable.Columns[5].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "", "###,###,##0." + new string('0', 0)));
				grdAllRecords.RootTable.Columns[6].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "", "###,###,##0." + new string('0', 0)));
				grdAllRecords.RootTable.Columns[5].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[6].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[5].HeaderAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[6].HeaderAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[8].HeaderAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[7].HeaderAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[8].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[7].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[8].HeaderAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[7].HeaderAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[8].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[7].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[3].Width = 150;
				grdAllRecords.RootTable.Columns[4].Width = 175;
				grdAllRecords.RootTable.Columns[5].MaxLength = 12;
				grdAllRecords.RootTable.Columns[6].MaxLength = 12;
				grdAllRecords.RootTable.Columns[8].MaxLength = 12;
				grdAllRecords.RootTable.Columns[9].Visible = false;
				grdAllRecords.RootTable.Columns[10].Visible = false;
				grdAllRecords.RootTable.Columns[8].Caption = "Discounted Price";
				grdAllRecords.RootTable.Columns[8].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
				grdAllRecords.RootTable.Columns[5].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
				grdAllRecords.RootTable.Columns[6].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
				grdAllRecords.GroupByBoxVisible = true;
			}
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

	public object ApplyGridFormat(string Condition = "")
	{
		try
		{
			if (grdAllRecords.RootTable != null)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "Neg", TextCompare: false) == 0)
				{
					GridEXSortKey gridEXSortKey = new GridEXSortKey();
					gridEXSortKey.Column = grdAllRecords.RootTable.Columns[9];
					gridEXSortKey.SortOrder = Janus.Windows.GridEX.SortOrder.Descending;
					grdAllRecords.RootTable.SortKeys.Clear();
					grdAllRecords.RootTable.SortKeys.Add(gridEXSortKey);
					GridEXFormatCondition gridEXFormatCondition = new GridEXFormatCondition(grdAllRecords.RootTable.Columns[9], ConditionOperator.Equal, 1);
					gridEXFormatCondition.FormatStyle.ForeColor = Color.Red;
					grdAllRecords.RootTable.FormatConditions.Add(gridEXFormatCondition);
					grdAllRecords.Row = 0;
				}
				else
				{
					GridEXSortKey gridEXSortKey2 = new GridEXSortKey();
					gridEXSortKey2.Column = grdAllRecords.RootTable.Columns[10];
					gridEXSortKey2.SortOrder = Janus.Windows.GridEX.SortOrder.Descending;
					grdAllRecords.RootTable.SortKeys.Clear();
					grdAllRecords.RootTable.SortKeys.Add(gridEXSortKey2);
					GridEXFormatCondition gridEXFormatCondition2 = new GridEXFormatCondition(grdAllRecords.RootTable.Columns[10], ConditionOperator.Equal, 1);
					gridEXFormatCondition2.FormatStyle.ForeColor = Color.Green;
					grdAllRecords.RootTable.FormatConditions.Add(gridEXFormatCondition2);
					grdAllRecords.Row = 0;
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
		object result = default(object);
		return result;
	}

	public void ApplySecurity(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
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
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(uiCtrlProductCode.txtProductCode.Text, string.Empty, TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSelectProduct"));
				uiCtrlProductCode.txtProductCode.Focus();
				result = false;
				return result;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtFromQty.Text, string.Empty, TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgEnterFromQty"));
				txtFromQty.Focus();
				result = false;
				return result;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtToQty.Text, string.Empty, TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgEnterToQty"));
				txtToQty.Focus();
				result = false;
				return result;
			}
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
			uiCtrlProductCode.txtProductCode.Text = string.Empty;
			txtFromQty.Text = string.Empty;
			txtToQty.Text = string.Empty;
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

	private void GetProductHelp()
	{
		try
		{
			if (grdAllRecords.RowCount > 0)
			{
				grdAllRecords.UpdateData();
				dtProductHelp = (DataTable)grdAllRecords.DataSource;
			}
			DataRow dataRow = dtProductHelp.NewRow();
			dataRow["TierID"] = 0;
			dataRow["Checked"] = true;
			dataRow["ProductName"] = uiCtrlProductCode.ProductName;
			dataRow["ProductItemID"] = uiCtrlProductCode.ProductItemID;
			dataRow["ProductCode"] = uiCtrlProductCode.ProductCode;
			dataRow["OriginalPrice"] = uiCtrlProductCode.Price;
			dataRow["FromQty"] = Convert.ToInt64(Convert.ToDouble(txtFromQty.Text));
			dataRow["ToQty"] = Convert.ToInt64(Convert.ToDouble(txtToQty.Text));
			dataRow["Price"] = Convert.ToDouble(0);
			dataRow["IsInValid"] = Convert.ToBoolean(0);
			dtProductHelp.Rows.Add(dataRow);
			grdAllRecords.DataSource = null;
			grdAllRecords.DataSource = dtProductHelp;
			grdAllRecords.RetrieveStructure();
			ApplyGridSettings();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		finally
		{
			dtProductHelp = null;
		}
	}

	private void Button1_Click(object sender, EventArgs e)
	{
		try
		{
			if (IsValidate())
			{
				GetProductHelp();
				uiCtrlProductCode.txtProductCode.Text = string.Empty;
				txtFromQty.Text = string.Empty;
				txtToQty.Text = string.Empty;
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

	private void btnCancelSearch_Click(object sender, EventArgs e)
	{
		try
		{
			grpSearchLoader.Visible = false;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnok_Click(object sender, EventArgs e)
	{
		try
		{
			DataTable dataTable = (DataTable)grdAllRecords.DataSource;
			foreach (DataRow row in dataTable.Rows)
			{
				if ((((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row[5].ToString(), "", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row[5].ToString(), "0", TextCompare: false) == 0)) && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row[1], true, TextCompare: false)) ? true : false)
				{
					ModUtlGlobalFunctions.ShowValidationMessage("Please enter From Qty.");
					return;
				}
				if ((((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row[6].ToString(), "", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row[6].ToString(), "0", TextCompare: false) == 0)) && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row[1], true, TextCompare: false)) ? true : false)
				{
					ModUtlGlobalFunctions.ShowValidationMessage("Please enter To Qty.");
					return;
				}
				if ((((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row[8].ToString(), "", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row[8].ToString(), "0", TextCompare: false) == 0)) && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row[1], true, TextCompare: false)) ? true : false)
				{
					ModUtlGlobalFunctions.ShowValidationMessage("Please enter discount.");
					return;
				}
				if ((Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectLess(row[6], row[5], TextCompare: false) && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row[1], true, TextCompare: false)) ? true : false)
				{
					ModUtlGlobalFunctions.ShowValidationMessage("To Qty cannot be less than From Qty.");
					return;
				}
			}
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

	private void btnLoadFile_Click(object sender, EventArgs e)
	{
		OpenFileDialog1.FileName = "";
		OpenFileDialog1.Filter = "Excel Files|*.xls;*.xlsx|Text Files|*.txt";
		try
		{
			ModUtlGlobalFunctions.ShowProgressBar("Loading....");
			if (OpenFileDialog1.ShowDialog() != DialogResult.OK)
			{
				return;
			}
			if (OpenFileDialog1.FileName.Contains(".txt"))
			{
				if (File.Exists(Application.StartupPath + "\\MultiTierDiscount.txt"))
				{
					File.Delete(Application.StartupPath + "\\MultiTierDiscount.txt");
				}
				GetTextFileData();
			}
			else
			{
				if (File.Exists(Application.StartupPath + "\\MultiTierDiscount.txt"))
				{
					File.Delete(Application.StartupPath + "\\MultiTierDiscount.txt");
				}
				proReadExcelFile();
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
			ModUtlGlobalFunctions.EndProgressBar();
		}
	}

	public void GetTextFileData()
	{
		try
		{
			Cursor = Cursors.WaitCursor;
			DataSet dataSet = global::Utility.Utility.ReadTextFile(OpenFileDialog1.FileName);
			if (dataSet == null)
			{
				return;
			}
			DataTable dataTable = dataSet.Tables["MyDataTable"];
			StringBuilder stringBuilder = new StringBuilder();
			DataTable objDataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSKUList.ToString()]).Copy();
			dtProductHelp = (DataTable)grdAllRecords.DataSource;
			uiCtrlProductCode.IsNewRecord = true;
			foreach (DataRow row in dataTable.Rows)
			{
				DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(objDataTable, "[product code] = '" + Strings.Replace(row[0].ToString().Trim(), "'", "''") + "'  ");
				if (filterDataFromDataTable.Count > 0)
				{
					DataRow dataRow2 = dtProductHelp.NewRow();
					dataRow2["Checked"] = true;
					dataRow2["ProductItemId"] = RuntimeHelpers.GetObjectValue(filterDataFromDataTable.ToTable().Rows[0]["Product Item id"]);
					dataRow2["ProductCode"] = RuntimeHelpers.GetObjectValue(filterDataFromDataTable.ToTable().Rows[0]["Product Code"]);
					dataRow2["ProductName"] = RuntimeHelpers.GetObjectValue(filterDataFromDataTable.ToTable().Rows[0]["Product Name"]);
					dataRow2["OriginalPrice"] = RuntimeHelpers.GetObjectValue(filterDataFromDataTable.ToTable().Rows[0]["Price"]);
					dataRow2["Price"] = Convert.ToDouble(RuntimeHelpers.GetObjectValue(row[2]));
					dataRow2["FromQty"] = Convert.ToInt64(Convert.ToDouble(row[1].ToString().Split('-')[0]));
					dataRow2["ToQty"] = Convert.ToInt64(Convert.ToDouble(row[1].ToString().Split('-')[1]));
					dataRow2["IsInValid"] = Convert.ToBoolean(0);
					dtProductHelp.Rows.Add(dataRow2);
				}
				else
				{
					stringBuilder.AppendLine(row[0].ToString() + "   Invalid Product Code.");
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(stringBuilder.ToString(), "", TextCompare: false) != 0)
				{
					StreamWriter streamWriter;
					if (!File.Exists(Application.StartupPath + "\\MultiTierDiscount.txt"))
					{
						streamWriter = new StreamWriter(Application.StartupPath + "\\MultiTierDiscount.txt");
					}
					else
					{
						streamWriter = new StreamWriter(Application.StartupPath + "\\MultiTierDiscount.txt");
						streamWriter.Write("");
					}
					streamWriter.Write(stringBuilder.ToString());
					streamWriter.Flush();
					streamWriter.Close();
				}
			}
			grdAllRecords.DataSource = dtProductHelp;
			grdAllRecords.RetrieveStructure();
			ApplyGridSettings();
			if (File.Exists(Application.StartupPath + "\\MultiTierDiscount.txt"))
			{
				string left = File.ReadAllText(Application.StartupPath + "\\MultiTierDiscount.txt");
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "", TextCompare: false) != 0)
				{
					MessageBox.Show("Some products are not loaded.You can see log of products in " + Application.StartupPath + " \\MultiTierDiscount.txt");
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
	}

	private void btnHelp_Click(object sender, EventArgs e)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("Columns sequence for loader file");
		stringBuilder.AppendLine("1.  Product Code       2.   Qty Range       3.  Discount");
		stringBuilder.AppendLine("e.g. P1,1 - 4,30");
		Button button = btnHelp;
		string caption = stringBuilder.ToString();
		Point location = new Point(checked(btnHelp.Location.X + 300), 250);
		Help.ShowPopup(button, caption, location);
	}

	public void proReadExcelFile()
	{
		OleDbConnection oleDbConnection = default(OleDbConnection);
		try
		{
			string empty = string.Empty;
			string empty2 = string.Empty;
			long num = 0L;
			num = 0L;
			StringBuilder stringBuilder = new StringBuilder();
			Cursor = Cursors.WaitCursor;
			if (Strings.InStr(1, OpenFileDialog1.FileName, ".", CompareMethod.Text) != 0)
			{
				OpenFileDialog1.FileName = Strings.Mid(OpenFileDialog1.FileName, 1, checked(Strings.InStr(1, OpenFileDialog1.FileName, ".", CompareMethod.Text) - 1));
			}
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(OpenFileDialog1.FileName), "", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(OpenFileDialog1.FileName), "*", TextCompare: false) == 0))
			{
				return;
			}
			empty2 = OpenFileDialog1.FileName;
			empty = (File.Exists(empty2 + ".xlsx") ? ("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + empty2 + ";Extended Properties=\"Excel 12.0 Xml;HDR=YES;IMEX=1;\"") : ((!((IntPtr.Size == 8) & File.Exists(empty2 + ".xls"))) ? ("Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + empty2 + ";Extended Properties=\"Excel 8.0;HDR=Yes;IMEX=1;\"") : ("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + empty2 + ";Extended Properties=\"Excel 8.0;HDR=YES;IMEX=1;\"")));
			oleDbConnection = new OleDbConnection(empty);
			oleDbConnection.Open();
			DataTable oleDbSchemaTable = oleDbConnection.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, new object[4] { null, null, null, "TABLE" });
			string text = oleDbSchemaTable.Rows[0]["TABLE_NAME"].ToString();
			OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT DISTINCT *  FROM [" + text + "]", oleDbConnection);
			DataTable dataTable = new DataTable("Product");
			oleDbDataAdapter.Fill(dataTable);
			DataTable objDataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSKUList.ToString()]).Copy();
			dtProductHelp = (DataTable)grdAllRecords.DataSource;
			uiCtrlProductCode.IsNewRecord = true;
			foreach (DataRow row in dataTable.Rows)
			{
				DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(objDataTable, "[Product code] = '" + Strings.Replace(row[0].ToString(), "'", "''") + "'  ");
				if (filterDataFromDataTable.Count > 0)
				{
					DataRow dataRow2 = dtProductHelp.NewRow();
					dataRow2["Checked"] = true;
					dataRow2["ProductItemId"] = RuntimeHelpers.GetObjectValue(filterDataFromDataTable.ToTable().Rows[0]["Product Item id"]);
					dataRow2["ProductCode"] = RuntimeHelpers.GetObjectValue(filterDataFromDataTable.ToTable().Rows[0]["Product Code"]);
					dataRow2["ProductName"] = RuntimeHelpers.GetObjectValue(filterDataFromDataTable.ToTable().Rows[0]["Product Name"]);
					dataRow2["OriginalPrice"] = RuntimeHelpers.GetObjectValue(filterDataFromDataTable.ToTable().Rows[0]["Price"]);
					dataRow2["Price"] = Convert.ToDouble(RuntimeHelpers.GetObjectValue(row[2]));
					dataRow2["FromQty"] = Convert.ToInt64(Convert.ToDouble(row[1].ToString().Split('-')[0]));
					dataRow2["ToQty"] = Convert.ToInt64(Convert.ToDouble(row[1].ToString().Split('-')[1]));
					dataRow2["IsInValid"] = Convert.ToBoolean(0);
					dtProductHelp.Rows.Add(dataRow2);
				}
				else
				{
					stringBuilder.AppendLine(row[0].ToString() + "   Invalid Product Code.");
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(stringBuilder.ToString(), "", TextCompare: false) != 0)
				{
					StreamWriter streamWriter;
					if (!File.Exists(Application.StartupPath + "\\MultiTierDiscount.txt"))
					{
						streamWriter = new StreamWriter(Application.StartupPath + "\\MultiTierDiscount.txt");
					}
					else
					{
						streamWriter = new StreamWriter(Application.StartupPath + "\\MultiTierDiscount.txt");
						streamWriter.Write("");
					}
					streamWriter.Write(stringBuilder.ToString());
					streamWriter.Flush();
					streamWriter.Close();
				}
			}
			uiCtrlProductCode.IsNewRecord = false;
			uiCtrlProductCode.txtProductCode.Text = "";
			grdAllRecords.DataSource = dtProductHelp;
			grdAllRecords.RetrieveStructure();
			ApplyGridSettings();
			if (File.Exists(Application.StartupPath + "\\MultiTierDiscount.txt"))
			{
				string left = File.ReadAllText(Application.StartupPath + "\\MultiTierDiscount.txt");
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "", TextCompare: false) != 0)
				{
					MessageBox.Show("Some products are not loaded.You can see log of products in " + Application.StartupPath + " \\MultiTierDiscount.txt");
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			grdAllRecords.ClearStructure();
			ModUtlGlobalFunctions.EndProgressBar();
			throw ex2;
		}
		finally
		{
			Cursor = Cursors.Default;
			oleDbConnection.Close();
		}
	}

	private void frmMultiTierDiscount_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.Control & (e.KeyCode == Keys.X))
			{
				btnok.PerformClick();
			}
			else if (e.KeyCode == Keys.Escape)
			{
				btnok.PerformClick();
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

	private void btnExecute_Click(object sender, EventArgs e)
	{
		try
		{
			grpSearchLoader.Visible = false;
			Application.DoEvents();
			if (UiCtrlReportCriteria1.lstLineItems.ListItem.SelectedItems.Count == 0)
			{
				UiCtrlReportCriteria1.lstLineItems.ListItem.SelectedIndex = 0;
			}
			Application.DoEvents();
			ModUtlGlobalFunctions.ShowProgressBar("Loading Products......", this);
			object waitCursor = Cursors.WaitCursor;
			Application.DoEvents();
			string strSql = "SELECT     tblProductItem.product_item_id as ProductItemId,case when tbldeflineitems.isassortmentenabled=1 then dbo.tblDefProducts.Product_number + '-' + dbo.tblDefSizes.field_code + '-' + dbo.tblDefCombinitions.field_code else tblDefProducts.Product_number end as ProductCode,tblDefProducts.item_name as ProductName, tblDefProductPrice.Product_price [Price]   FROM         tblDefProducts INNER JOIN  tblProductItem ON tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN  tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id  INNER JOIN    dbo.tblDefCombinitions ON dbo.tblProductItem.Combinition_id = dbo.tblDefCombinitions.combinition_id INNER JOIN    dbo.tblDefSizes ON dbo.tblProductItem.Size_ID = dbo.tblDefSizes.size_id  inner join tbldeflineitems on tbldeflineitems.line_item_id=tbldefproducts.line_item_id  Where " + UiCtrlReportCriteria1.WhereString + " and tblDefProducts.status = 1 and end_date is null";
			Application.DoEvents();
			Application.DoEvents();
			DataTable dataTable = new DAL.DALReports().GetDataTable(strSql);
			if (dataTable.Rows.Count == 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNoDataFound"));
				return;
			}
			IsValidProduct(dataTable);
			UiCtrlGridBar1.txtGridTitle.Text = "";
			waitCursor = Cursors.Arrow;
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

	private void IsValidProduct(DataTable dt)
	{
		checked
		{
			try
			{
				dtProductHelp = (DataTable)grdAllRecords.DataSource;
				int num = dt.Rows.Count - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					DataRow dataRow = dtProductHelp.NewRow();
					dataRow["TierID"] = 0;
					dataRow["Checked"] = true;
					dataRow["ProductName"] = RuntimeHelpers.GetObjectValue(dt.Rows[num2][2]);
					dataRow["ProductItemID"] = RuntimeHelpers.GetObjectValue(dt.Rows[num2][0]);
					dataRow["ProductCode"] = RuntimeHelpers.GetObjectValue(dt.Rows[num2][1]);
					dataRow["OriginalPrice"] = RuntimeHelpers.GetObjectValue(dt.Rows[num2][3]);
					dataRow["FromQty"] = Convert.ToInt64(0);
					dataRow["ToQty"] = Convert.ToInt64(0);
					dataRow["Price"] = Convert.ToDouble(0);
					dataRow["IsInValid"] = Convert.ToBoolean(0);
					dtProductHelp.Rows.Add(dataRow);
					num2++;
				}
				grdAllRecords.DataSource = null;
				grdAllRecords.DataSource = dtProductHelp;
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
	}

	private void chkSelectAllProdinGridY_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (grdAllRecords.RowCount == 0)
			{
				return;
			}
			DataTable dataTable = new DataTable();
			dataTable = (DataTable)grdAllRecords.DataSource;
			if (!chkSelectAllProdinGridY.Checked)
			{
				foreach (DataRow row in dataTable.Rows)
				{
					row["Checked"] = false;
				}
			}
			else
			{
				foreach (DataRow row2 in dataTable.Rows)
				{
					row2["Checked"] = true;
				}
			}
			grdAllRecords.Refetch();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void grdAllRecords_CellUpdated(object sender, ColumnActionEventArgs e)
	{
		try
		{
			if (grdAllRecords.Col == grdAllRecords.RootTable.Columns[5].Position)
			{
				grdAllRecords.UpdateData();
				GridEXRow row = grdAllRecords.GetRow();
				row.BeginEdit();
				row.Cells[5].Value = Convert.ToInt64(RuntimeHelpers.GetObjectValue(row.Cells[5].Value));
				row.EndEdit();
			}
			else if (grdAllRecords.Col == grdAllRecords.RootTable.Columns[6].Position)
			{
				grdAllRecords.UpdateData();
				GridEXRow row2 = grdAllRecords.GetRow();
				row2.BeginEdit();
				row2.Cells[6].Value = Convert.ToInt64(RuntimeHelpers.GetObjectValue(row2.Cells[6].Value));
				row2.EndEdit();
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
