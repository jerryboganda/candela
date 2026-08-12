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
public class frmUpdateProductAttributes : Form, IGeneral
{
	private enum EnumGridProduct
	{
		ProductID,
		LineItemID,
		ProductCode,
		ProductName,
		CategoryID,
		SubCategoryID,
		Gender,
		CalendarSeasonID,
		ProductGroupID,
		AgeGroupsID,
		NoOfPieces,
		CreationDate,
		BasicDesignedID,
		Status,
		AverageCost,
		RetialPrice,
		WholesalePrice,
		ProductLifeTypeID,
		ProductLifeType,
		ManufactureTypeID,
		ManufacturerType,
		PurchaseTypeID,
		AcquireTypeID,
		SupplierID,
		PackagingCodeID,
		ValueAdditionByID,
		TechnicalDetails,
		Sort,
		CostType,
		IsUserDefined,
		OtherCode,
		PurchaseConversionUnitID,
		PurchaseConversionFactor,
		TaxAtRetailPrice,
		SalesTax,
		BarcodePrint,
		SalesTaxCodeID,
		VAT,
		VATType,
		ProductitemId,
		FloatingPrice,
		Currency,
		AllowBelowCost,
		AllowPriceChange,
		EnteredUser,
		EnterDate,
		EditedUser,
		EditedDate,
		ImagePic,
		ImageThumbail,
		ImagePath,
		RFIDProduct,
		Image,
		HSCode,
		ItemNotForDiscount,
		Attribute1Value,
		Attribute2Value,
		Attribute3Value,
		Attribute4Value,
		Attribute5Value,
		Attribute6Value,
		Attribute7Value,
		Attribute8Value,
		Attribute9Value,
		Attribute10Value,
		Attribute11Value,
		Attribute12Value,
		Attribute13Value,
		Attribute14Value,
		Attribute15Value,
		Attribute16Value,
		Attribute17Value,
		Attribute18Value,
		Attribute19Value,
		Attribute20Value,
		Attribute21Value,
		Attribute22Value,
		Attribute23Value,
		Attribute24Value,
		Attribute25Value,
		Attribute26Value,
		Attribute27Value,
		Attribute28Value,
		Attribute29Value,
		Attribute30Value,
		RemoveImage
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("TabControl1")]
	private TabControl _TabControl1;

	[AccessedThroughProperty("TabPage1")]
	private TabPage _TabPage1;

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

	[AccessedThroughProperty("OpenFileDialog1")]
	private OpenFileDialog _OpenFileDialog1;

	[AccessedThroughProperty("btnGenerate")]
	private Button _btnGenerate;

	[AccessedThroughProperty("TabPage2")]
	private TabPage _TabPage2;

	[AccessedThroughProperty("GrdAllRecords")]
	private GridEX _GrdAllRecords;

	[AccessedThroughProperty("UiCtrlGridBar2")]
	private uiCtrlGridBar _UiCtrlGridBar2;

	[AccessedThroughProperty("GroupBox6")]
	private GroupBox _GroupBox6;

	[AccessedThroughProperty("ctrlProductSelection")]
	private uiCtrlReportCriteria _ctrlProductSelection;

	[AccessedThroughProperty("btncopy")]
	private Button _btncopy;

	[AccessedThroughProperty("chkHSCode")]
	private CheckBox _chkHSCode;

	[AccessedThroughProperty("ToolStrip2")]
	private ToolStrip _ToolStrip2;

	[AccessedThroughProperty("ToolStripSplitButton1")]
	private ToolStripSplitButton _ToolStripSplitButton1;

	[AccessedThroughProperty("btnAttributeValues")]
	private ToolStripMenuItem _btnAttributeValues;

	[AccessedThroughProperty("btnProductDefinition")]
	private ToolStripMenuItem _btnProductDefinition;

	[AccessedThroughProperty("btnDefineCaptionforAttributes")]
	private ToolStripMenuItem _btnDefineCaptionforAttributes;

	private NameValueCollection mobjControlList;

	private NameValueCollection mobjControlList2;

	private bool blnManualSelectionFromLineItem;

	private bool blnAssortmentEnabled;

	private Product objProduct;

	private List<Product> objProductlist;

	private decimal dblPuchConFact;

	private int DiscRound;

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
			EventHandler value2 = TabControl1_SelectedIndexChanged;
			if (_TabControl1 != null)
			{
				_TabControl1.SelectedIndexChanged -= value2;
			}
			_TabControl1 = value;
			if (_TabControl1 != null)
			{
				_TabControl1.SelectedIndexChanged += value2;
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
			_btnFirst = value;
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
			_btnPrevious = value;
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
			_btnNext = value;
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
			_btnLast = value;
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

	internal virtual Button btnGenerate
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnGenerate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Button1_Click;
			if (_btnGenerate != null)
			{
				_btnGenerate.Click -= value2;
			}
			_btnGenerate = value;
			if (_btnGenerate != null)
			{
				_btnGenerate.Click += value2;
			}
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

	internal virtual GridEX GrdAllRecords
	{
		[DebuggerNonUserCode]
		get
		{
			return _GrdAllRecords;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			ColumnActionEventHandler value2 = GrdAllRecords_ColumnButtonClick;
			ColumnActionEventHandler value3 = GrdAllRecords_DropDown;
			UpdatingCellEventHandler value4 = GrdAllRecords_UpdatingCell;
			if (_GrdAllRecords != null)
			{
				_GrdAllRecords.ColumnButtonClick -= value2;
				_GrdAllRecords.DropDown -= value3;
				_GrdAllRecords.UpdatingCell -= value4;
			}
			_GrdAllRecords = value;
			if (_GrdAllRecords != null)
			{
				_GrdAllRecords.ColumnButtonClick += value2;
				_GrdAllRecords.DropDown += value3;
				_GrdAllRecords.UpdatingCell += value4;
			}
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

	internal virtual uiCtrlReportCriteria ctrlProductSelection
	{
		[DebuggerNonUserCode]
		get
		{
			return _ctrlProductSelection;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ctrlProductSelection = value;
		}
	}

	internal virtual Button btncopy
	{
		[DebuggerNonUserCode]
		get
		{
			return _btncopy;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnCopy_Click;
			if (_btncopy != null)
			{
				_btncopy.Click -= value2;
			}
			_btncopy = value;
			if (_btncopy != null)
			{
				_btncopy.Click += value2;
			}
		}
	}

	internal virtual CheckBox chkHSCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkHSCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkHSCode = value;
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

	internal virtual ToolStripMenuItem btnAttributeValues
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnAttributeValues;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnAttributeValues_Click;
			if (_btnAttributeValues != null)
			{
				_btnAttributeValues.Click -= value2;
			}
			_btnAttributeValues = value;
			if (_btnAttributeValues != null)
			{
				_btnAttributeValues.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem btnProductDefinition
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnProductDefinition;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnProductDefinition_Click;
			if (_btnProductDefinition != null)
			{
				_btnProductDefinition.Click -= value2;
			}
			_btnProductDefinition = value;
			if (_btnProductDefinition != null)
			{
				_btnProductDefinition.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem btnDefineCaptionforAttributes
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnDefineCaptionforAttributes;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnDefineCaptionforAttributes_Click;
			if (_btnDefineCaptionforAttributes != null)
			{
				_btnDefineCaptionforAttributes.Click -= value2;
			}
			_btnDefineCaptionforAttributes = value;
			if (_btnDefineCaptionforAttributes != null)
			{
				_btnDefineCaptionforAttributes.Click += value2;
			}
		}
	}

	public frmUpdateProductAttributes()
	{
		base.Load += frmUpdateProductAttributes_Load;
		base.KeyDown += frmUpdateProductAttributes_KeyDown;
		base.FormClosing += frmUpdateProductAttributes_FormClosing;
		__ENCAddToList(this);
		blnManualSelectionFromLineItem = true;
		dblPuchConFact = 0m;
		DiscRound = 2;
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
		Janus.Windows.GridEX.GridEXLayout gridEXLayout = new Janus.Windows.GridEX.GridEXLayout();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.frmUpdateProductAttributes));
		this.TabControl1 = new System.Windows.Forms.TabControl();
		this.TabPage1 = new System.Windows.Forms.TabPage();
		this.GroupBox6 = new System.Windows.Forms.GroupBox();
		this.chkHSCode = new System.Windows.Forms.CheckBox();
		this.btnGenerate = new System.Windows.Forms.Button();
		this.ctrlProductSelection = new Candela.uiCtrlReportCriteria();
		this.TabPage2 = new System.Windows.Forms.TabPage();
		this.GrdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar2 = new Candela.uiCtrlGridBar();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.ToolStrip2 = new System.Windows.Forms.ToolStrip();
		this.ToolStripSplitButton1 = new System.Windows.Forms.ToolStripSplitButton();
		this.btnAttributeValues = new System.Windows.Forms.ToolStripMenuItem();
		this.btnProductDefinition = new System.Windows.Forms.ToolStripMenuItem();
		this.btnDefineCaptionforAttributes = new System.Windows.Forms.ToolStripMenuItem();
		this.btncopy = new System.Windows.Forms.Button();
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
		this.OpenFileDialog1 = new System.Windows.Forms.OpenFileDialog();
		this.TabControl1.SuspendLayout();
		this.TabPage1.SuspendLayout();
		this.GroupBox6.SuspendLayout();
		this.TabPage2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.GrdAllRecords).BeginInit();
		this.Panel1.SuspendLayout();
		this.ToolStrip2.SuspendLayout();
		this.SuspendLayout();
		this.TabControl1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.TabControl1.Controls.Add(this.TabPage1);
		this.TabControl1.Controls.Add(this.TabPage2);
		System.Windows.Forms.TabControl tabControl = this.TabControl1;
		System.Drawing.Point location = new System.Drawing.Point(1, 0);
		tabControl.Location = location;
		this.TabControl1.Name = "TabControl1";
		this.TabControl1.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabControl2 = this.TabControl1;
		System.Drawing.Size size = new System.Drawing.Size(1018, 545);
		tabControl2.Size = size;
		this.TabControl1.TabIndex = 0;
		this.TabPage1.Controls.Add(this.GroupBox6);
		System.Windows.Forms.TabPage tabPage = this.TabPage1;
		location = new System.Drawing.Point(4, 22);
		tabPage.Location = location;
		this.TabPage1.Name = "TabPage1";
		System.Windows.Forms.TabPage tabPage2 = this.TabPage1;
		System.Windows.Forms.Padding padding = new System.Windows.Forms.Padding(3);
		tabPage2.Padding = padding;
		System.Windows.Forms.TabPage tabPage3 = this.TabPage1;
		size = new System.Drawing.Size(1010, 519);
		tabPage3.Size = size;
		this.TabPage1.TabIndex = 0;
		this.TabPage1.Text = "Criteria";
		this.TabPage1.UseVisualStyleBackColor = true;
		this.GroupBox6.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox6.Controls.Add(this.chkHSCode);
		this.GroupBox6.Controls.Add(this.btnGenerate);
		this.GroupBox6.Controls.Add(this.ctrlProductSelection);
		this.GroupBox6.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox6;
		location = new System.Drawing.Point(5, 6);
		groupBox.Location = location;
		this.GroupBox6.Name = "GroupBox6";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox6;
		size = new System.Drawing.Size(1006, 507);
		groupBox2.Size = size;
		this.GroupBox6.TabIndex = 3;
		this.GroupBox6.TabStop = false;
		this.chkHSCode.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkHSCode;
		location = new System.Drawing.Point(472, 6);
		checkBox.Location = location;
		this.chkHSCode.Name = "chkHSCode";
		System.Windows.Forms.CheckBox checkBox2 = this.chkHSCode;
		size = new System.Drawing.Size(124, 17);
		checkBox2.Size = size;
		this.chkHSCode.TabIndex = 11;
		this.chkHSCode.Text = "Unmapped HS Code";
		this.chkHSCode.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button = this.btnGenerate;
		location = new System.Drawing.Point(813, 461);
		button.Location = location;
		this.btnGenerate.Name = "btnGenerate";
		System.Windows.Forms.Button button2 = this.btnGenerate;
		size = new System.Drawing.Size(109, 40);
		button2.Size = size;
		this.btnGenerate.TabIndex = 10;
		this.btnGenerate.Text = "Generate";
		this.btnGenerate.UseVisualStyleBackColor = true;
		this.ctrlProductSelection.BackColor = System.Drawing.Color.Transparent;
		this.ctrlProductSelection.EnableSizeAndColor = true;
		this.ctrlProductSelection.IsServiceLineItem = true;
		Candela.uiCtrlReportCriteria obj = this.ctrlProductSelection;
		location = new System.Drawing.Point(-2, 0);
		obj.Location = location;
		this.ctrlProductSelection.Name = "ctrlProductSelection";
		this.ctrlProductSelection.SelectedProduct = "";
		Candela.uiCtrlReportCriteria obj2 = this.ctrlProductSelection;
		size = new System.Drawing.Size(752, 501);
		obj2.Size = size;
		this.ctrlProductSelection.TabIndex = 1;
		this.ctrlProductSelection.WhereString = " AND tblDefProductPrice.end_date Is Null\r\n";
		this.TabPage2.Controls.Add(this.GrdAllRecords);
		this.TabPage2.Controls.Add(this.UiCtrlGridBar2);
		System.Windows.Forms.TabPage tabPage4 = this.TabPage2;
		location = new System.Drawing.Point(4, 22);
		tabPage4.Location = location;
		this.TabPage2.Name = "TabPage2";
		System.Windows.Forms.TabPage tabPage5 = this.TabPage2;
		size = new System.Drawing.Size(1010, 519);
		tabPage5.Size = size;
		this.TabPage2.TabIndex = 1;
		this.TabPage2.Text = "Result";
		this.TabPage2.UseVisualStyleBackColor = true;
		this.GrdAllRecords.AllowColumnDrag = false;
		this.GrdAllRecords.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		gridEXLayout.LayoutString = resources.GetString("GrdAllRecords_DesignTimeLayout.LayoutString");
		this.GrdAllRecords.DesignTimeLayout = gridEXLayout;
		this.GrdAllRecords.EmptyRows = true;
		this.GrdAllRecords.FilterMode = Janus.Windows.GridEX.FilterMode.Automatic;
		this.GrdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.GrdAllRecords.FrozenColumns = 4;
		this.GrdAllRecords.GroupByBoxVisible = false;
		this.GrdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX grdAllRecords = this.GrdAllRecords;
		location = new System.Drawing.Point(7, 37);
		grdAllRecords.Location = location;
		this.GrdAllRecords.Name = "GrdAllRecords";
		this.GrdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.Default;
		Janus.Windows.GridEX.GridEX grdAllRecords2 = this.GrdAllRecords;
		size = new System.Drawing.Size(992, 462);
		grdAllRecords2.Size = size;
		this.GrdAllRecords.TabIndex = 28;
		this.GrdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar2;
		location = new System.Drawing.Point(1, 6);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar2.MyGrid = this.GrdAllRecords;
		this.UiCtrlGridBar2.Name = "UiCtrlGridBar2";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar2;
		size = new System.Drawing.Size(1006, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar2.TabIndex = 29;
		this.Panel1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.Panel1.Controls.Add(this.ToolStrip2);
		this.Panel1.Controls.Add(this.btncopy);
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
		location = new System.Drawing.Point(-1, 548);
		panel.Location = location;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel2 = this.Panel1;
		size = new System.Drawing.Size(1020, 50);
		panel2.Size = size;
		this.Panel1.TabIndex = 23;
		this.ToolStrip2.BackColor = System.Drawing.Color.FromArgb(201, 222, 250);
		this.ToolStrip2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
		this.ToolStrip2.Dock = System.Windows.Forms.DockStyle.None;
		this.ToolStrip2.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
		this.ToolStrip2.Items.AddRange(new System.Windows.Forms.ToolStripItem[1] { this.ToolStripSplitButton1 });
		System.Windows.Forms.ToolStrip toolStrip = this.ToolStrip2;
		location = new System.Drawing.Point(728, 6);
		toolStrip.Location = location;
		this.ToolStrip2.Name = "ToolStrip2";
		System.Windows.Forms.ToolStrip toolStrip2 = this.ToolStrip2;
		size = new System.Drawing.Size(61, 39);
		toolStrip2.Size = size;
		this.ToolStrip2.TabIndex = 57;
		this.ToolStrip2.Text = "ToolStrip2";
		this.ToolStripSplitButton1.AutoSize = false;
		this.ToolStripSplitButton1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
		this.ToolStripSplitButton1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
		this.ToolStripSplitButton1.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[3] { this.btnAttributeValues, this.btnProductDefinition, this.btnDefineCaptionforAttributes });
		this.ToolStripSplitButton1.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.ToolStripSplitButton1.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
		this.ToolStripSplitButton1.ImageTransparentColor = System.Drawing.Color.Red;
		this.ToolStripSplitButton1.Name = "ToolStripSplitButton1";
		System.Windows.Forms.ToolStripSplitButton toolStripSplitButton = this.ToolStripSplitButton1;
		size = new System.Drawing.Size(58, 36);
		toolStripSplitButton.Size = size;
		this.ToolStripSplitButton1.Text = "ToolStripSplitButton1";
		this.ToolStripSplitButton1.ToolTipText = "Related Operations";
		this.btnAttributeValues.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.btnAttributeValues.Name = "btnAttributeValues";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem = this.btnAttributeValues;
		size = new System.Drawing.Size(226, 22);
		toolStripMenuItem.Size = size;
		this.btnAttributeValues.Text = "Attribute Values";
		this.btnProductDefinition.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.btnProductDefinition.Name = "btnProductDefinition";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem2 = this.btnProductDefinition;
		size = new System.Drawing.Size(226, 22);
		toolStripMenuItem2.Size = size;
		this.btnProductDefinition.Text = "Product Definition";
		this.btnDefineCaptionforAttributes.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.btnDefineCaptionforAttributes.Name = "btnDefineCaptionforAttributes";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem3 = this.btnDefineCaptionforAttributes;
		size = new System.Drawing.Size(226, 22);
		toolStripMenuItem3.Size = size;
		this.btnDefineCaptionforAttributes.Text = "Define Caption for Attributes";
		this.btncopy.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button3 = this.btncopy;
		location = new System.Drawing.Point(825, 3);
		button3.Location = location;
		this.btncopy.Name = "btncopy";
		System.Windows.Forms.Button button4 = this.btncopy;
		size = new System.Drawing.Size(134, 44);
		button4.Size = size;
		this.btncopy.TabIndex = 10;
		this.btncopy.Text = "Copy Values To Column";
		this.btncopy.UseVisualStyleBackColor = true;
		this.btnExit.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button5 = this.btnExit;
		location = new System.Drawing.Point(965, 1);
		button5.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button6 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button6.Size = size;
		this.btnExit.TabIndex = 9;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button7 = this.btnFirst;
		location = new System.Drawing.Point(12, 1);
		button7.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button8 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button8.Size = size;
		this.btnFirst.TabIndex = 0;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		this.btnCancel.Enabled = false;
		System.Windows.Forms.Button button9 = this.btnCancel;
		location = new System.Drawing.Point(565, 1);
		button9.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button10 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button10.Size = size;
		this.btnCancel.TabIndex = 8;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button11 = this.btnPrevious;
		location = new System.Drawing.Point(66, 1);
		button11.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button12 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button12.Size = size;
		this.btnPrevious.TabIndex = 1;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		this.btnDelete.Enabled = false;
		System.Windows.Forms.Button button13 = this.btnDelete;
		location = new System.Drawing.Point(511, 1);
		button13.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button14 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button14.Size = size;
		this.btnDelete.TabIndex = 7;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button15 = this.btnNext;
		location = new System.Drawing.Point(120, 1);
		button15.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button16 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button16.Size = size;
		this.btnNext.TabIndex = 2;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		this.btnUpdate.Enabled = false;
		System.Windows.Forms.Button button17 = this.btnUpdate;
		location = new System.Drawing.Point(457, 1);
		button17.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button18 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button18.Size = size;
		this.btnUpdate.TabIndex = 6;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button19 = this.btnLast;
		location = new System.Drawing.Point(174, 1);
		button19.Location = location;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button20 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button20.Size = size;
		this.btnLast.TabIndex = 3;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		this.btnSave.Enabled = false;
		System.Windows.Forms.Button button21 = this.btnSave;
		location = new System.Drawing.Point(403, 1);
		button21.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button22 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button22.Size = size;
		this.btnSave.TabIndex = 5;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		this.btnNew.Enabled = false;
		System.Windows.Forms.Button button23 = this.btnNew;
		location = new System.Drawing.Point(349, 1);
		button23.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button24 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button24.Size = size;
		this.btnNew.TabIndex = 4;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		this.OpenFileDialog1.FileName = "OpenFileDialog1";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1028, 733);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabControl1);
		this.KeyPreview = true;
		this.Name = "frmUpdateProductAttributes";
		this.Text = "Update Product Attributes";
		this.TabControl1.ResumeLayout(false);
		this.TabPage1.ResumeLayout(false);
		this.GroupBox6.ResumeLayout(false);
		this.GroupBox6.PerformLayout();
		this.TabPage2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.GrdAllRecords).EndInit();
		this.Panel1.ResumeLayout(false);
		this.Panel1.PerformLayout();
		this.ToolStrip2.ResumeLayout(false);
		this.ToolStrip2.PerformLayout();
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		checked
		{
			try
			{
				GrdAllRecords.RootTable.Columns[40].Visible = true;
				GrdAllRecords.RootTable.Columns[41].FormatString = "";
				GrdAllRecords.RootTable.Columns[41].Visible = true;
				GrdAllRecords.RootTable.Columns[41].EditType = EditType.DropDownList;
				GrdAllRecords.RootTable.Columns[41].FilterEditType = FilterEditType.TextBox;
				GrdAllRecords.RootTable.Columns[41].EditType = EditType.DropDownList;
				string strSql = "Select * from tblDefAttributes";
				DataTable dataTable = new DALReports().GetDataTable(strSql);
				int count = dataTable.Rows.Count;
				int num = 1;
				while (true)
				{
					int num2 = num;
					int num3 = count;
					if (num2 > num3)
					{
						break;
					}
					string value = "Attribute" + Conversions.ToString(num) + "Value";
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(GrdAllRecords.RootTable.Columns, null, "Item", new object[1] { RuntimeHelpers.GetObjectValue(Enum.Parse(typeof(EnumGridProduct), value)) }, null, null, null), null, "FormatString", new object[1] { "" }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(GrdAllRecords.RootTable.Columns, null, "Item", new object[1] { RuntimeHelpers.GetObjectValue(Enum.Parse(typeof(EnumGridProduct), value)) }, null, null, null), null, "Visible", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(GrdAllRecords.RootTable.Columns, null, "Item", new object[1] { RuntimeHelpers.GetObjectValue(Enum.Parse(typeof(EnumGridProduct), value)) }, null, null, null), null, "EditType", new object[1] { EditType.DropDownList }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(GrdAllRecords.RootTable.Columns, null, "Item", new object[1] { RuntimeHelpers.GetObjectValue(Enum.Parse(typeof(EnumGridProduct), value)) }, null, null, null), null, "FilterEditType", new object[1] { FilterEditType.TextBox }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(GrdAllRecords.RootTable.Columns, null, "Item", new object[1] { RuntimeHelpers.GetObjectValue(Enum.Parse(typeof(EnumGridProduct), value)) }, null, null, null), null, "Caption", new object[1] { dataTable.Rows[num - 1]["AttributeCaption"].ToString() }, null, null, OptimisticSet: false, RValueBase: true);
					num++;
				}
				GrdAllRecords.RootTable.Columns[18].Visible = false;
				GrdAllRecords.RootTable.Columns[20].Visible = false;
				GrdAllRecords.RootTable.Columns[39].FormatString = "";
				GrdAllRecords.RootTable.Columns[39].Visible = false;
				GrdAllRecords.RootTable.Columns[0].FormatString = "";
				GrdAllRecords.RootTable.Columns[0].Visible = false;
				GrdAllRecords.RootTable.Columns[2].EditType = EditType.NoEdit;
				GrdAllRecords.RootTable.Columns[2].FilterEditType = FilterEditType.TextBox;
				GrdAllRecords.RootTable.Columns[3].FilterEditType = FilterEditType.TextBox;
				GrdAllRecords.RootTable.Columns[1].FormatString = "";
				GrdAllRecords.RootTable.Columns[1].Visible = false;
				GrdAllRecords.RootTable.Columns[4].FormatString = "";
				GrdAllRecords.RootTable.Columns[4].EditType = EditType.DropDownList;
				GrdAllRecords.RootTable.Columns[4].FilterEditType = FilterEditType.TextBox;
				GrdAllRecords.RootTable.Columns[5].FilterEditType = FilterEditType.TextBox;
				GrdAllRecords.RootTable.Columns[12].FormatString = "";
				GrdAllRecords.RootTable.Columns[12].EditType = EditType.NoEdit;
				GrdAllRecords.RootTable.Columns[12].FilterEditType = FilterEditType.TextBox;
				GrdAllRecords.RootTable.Columns[12].HasValueList = true;
				GrdAllRecords.RootTable.Columns[12].ValueList.Add(new GridEXValueListItem("1", "Basic"));
				GrdAllRecords.RootTable.Columns[12].ValueList.Add(new GridEXValueListItem("2", "Assembly"));
				GrdAllRecords.RootTable.Columns[31].FormatString = "";
				GrdAllRecords.RootTable.Columns[31].FilterEditType = FilterEditType.TextBox;
				GrdAllRecords.RootTable.Columns[31].EditType = EditType.DropDownList;
				GrdAllRecords.RootTable.Columns[7].FormatString = "";
				GrdAllRecords.RootTable.Columns[7].FilterEditType = FilterEditType.TextBox;
				GrdAllRecords.RootTable.Columns[7].EditType = EditType.DropDownList;
				GrdAllRecords.RootTable.Columns[23].FormatString = "";
				GrdAllRecords.RootTable.Columns[23].FilterEditType = FilterEditType.TextBox;
				GrdAllRecords.RootTable.Columns[23].EditType = EditType.DropDownList;
				GrdAllRecords.RootTable.Columns[25].FormatString = "";
				GrdAllRecords.RootTable.Columns[25].FilterEditType = FilterEditType.TextBox;
				GrdAllRecords.RootTable.Columns[25].EditType = EditType.DropDownList;
				GrdAllRecords.RootTable.Columns[8].FormatString = "";
				GrdAllRecords.RootTable.Columns[8].FilterEditType = FilterEditType.TextBox;
				GrdAllRecords.RootTable.Columns[8].EditType = EditType.DropDownList;
				GrdAllRecords.RootTable.Columns[23].FormatString = "";
				GrdAllRecords.RootTable.Columns[9].FormatString = "";
				GrdAllRecords.RootTable.Columns[9].FilterEditType = FilterEditType.TextBox;
				GrdAllRecords.RootTable.Columns[9].EditType = EditType.DropDownList;
				GrdAllRecords.RootTable.Columns[11].FilterEditType = FilterEditType.TextBox;
				GrdAllRecords.RootTable.Columns[11].EditType = EditType.NoEdit;
				GrdAllRecords.RootTable.Columns[5].FormatString = "";
				GrdAllRecords.RootTable.Columns[6].FormatString = "";
				GrdAllRecords.RootTable.Columns[6].FilterEditType = FilterEditType.TextBox;
				GrdAllRecords.RootTable.Columns[6].EditType = EditType.DropDownList;
				GrdAllRecords.RootTable.Columns[24].FormatString = "";
				GrdAllRecords.RootTable.Columns[22].FormatString = "";
				GrdAllRecords.RootTable.Columns[22].FilterEditType = FilterEditType.TextBox;
				GrdAllRecords.RootTable.Columns[22].EditType = EditType.DropDownList;
				GrdAllRecords.RootTable.Columns[19].FormatString = "";
				GrdAllRecords.RootTable.Columns[19].FilterEditType = FilterEditType.TextBox;
				GrdAllRecords.RootTable.Columns[19].EditType = EditType.DropDownList;
				GrdAllRecords.RootTable.Columns[21].FormatString = "";
				GrdAllRecords.RootTable.Columns[21].FilterEditType = FilterEditType.TextBox;
				GrdAllRecords.RootTable.Columns[21].EditType = EditType.DropDownList;
				GrdAllRecords.RootTable.Columns[17].FormatString = "";
				GrdAllRecords.RootTable.Columns[17].FilterEditType = FilterEditType.TextBox;
				GrdAllRecords.RootTable.Columns[17].EditType = EditType.DropDownList;
				GrdAllRecords.RootTable.Columns[24].FilterEditType = FilterEditType.TextBox;
				GrdAllRecords.RootTable.Columns[24].EditType = EditType.DropDownList;
				GrdAllRecords.RootTable.Columns[27].FormatString = "";
				GrdAllRecords.RootTable.Columns[27].Visible = true;
				GrdAllRecords.RootTable.Columns[28].FormatString = "";
				GrdAllRecords.RootTable.Columns[28].Visible = false;
				GrdAllRecords.RootTable.Columns[10].FormatString = "";
				GrdAllRecords.RootTable.Columns[10].Visible = false;
				GrdAllRecords.RootTable.Columns[12].FormatString = "";
				GrdAllRecords.RootTable.Columns[13].FormatString = "";
				GrdAllRecords.RootTable.Columns[13].EditType = EditType.NoEdit;
				GrdAllRecords.RootTable.Columns[13].HasValueList = true;
				GrdAllRecords.RootTable.Columns[13].ValueList.Add(new GridEXValueListItem("0", "DeActive"));
				GrdAllRecords.RootTable.Columns[13].ValueList.Add(new GridEXValueListItem("1", "Active"));
				GrdAllRecords.RootTable.Columns[13].FilterEditType = FilterEditType.TextBox;
				GrdAllRecords.RootTable.Columns[14].FormatString = "";
				GrdAllRecords.RootTable.Columns[15].FormatString = "";
				GrdAllRecords.RootTable.Columns[16].FormatString = "";
				GrdAllRecords.RootTable.Columns[15].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
				GrdAllRecords.RootTable.Columns[16].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
				GrdAllRecords.RootTable.Columns[3].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
				GrdAllRecords.RootTable.Columns[26].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
				GrdAllRecords.RootTable.Columns[27].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
				GrdAllRecords.RootTable.Columns[30].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
				GrdAllRecords.RootTable.Columns[32].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
				GrdAllRecords.RootTable.Columns[34].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
				GrdAllRecords.RootTable.Columns[53].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
				GrdAllRecords.RootTable.Columns[37].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
				if (blnAssortmentEnabled)
				{
					GrdAllRecords.RootTable.Columns[14].Visible = false;
					GrdAllRecords.RootTable.Columns[15].Visible = false;
					GrdAllRecords.RootTable.Columns[16].Visible = false;
				}
				else
				{
					GrdAllRecords.RootTable.Columns[14].Visible = true;
					GrdAllRecords.RootTable.Columns[15].Visible = true;
					GrdAllRecords.RootTable.Columns[16].Visible = true;
				}
				GrdAllRecords.RootTable.Columns[36].FormatString = "";
				GrdAllRecords.RootTable.Columns[36].EditType = EditType.DropDownList;
				GrdAllRecords.RootTable.Columns[36].FilterEditType = FilterEditType.TextBox;
				GrdAllRecords.RootTable.Columns[14].FormatString = Strings.Format(Math.Round(0m, global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
				GrdAllRecords.RootTable.Columns[15].FormatString = Strings.Format(Math.Round(0m, global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
				GrdAllRecords.RootTable.Columns[16].FormatString = Strings.Format(Math.Round(0m, global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
				GrdAllRecords.RootTable.Columns[14].MaxLength = 8 + global::Utility.Utility.gintAmountRound;
				GrdAllRecords.RootTable.Columns[15].MaxLength = 8 + global::Utility.Utility.gintAmountRound;
				GrdAllRecords.RootTable.Columns[16].MaxLength = 8 + global::Utility.Utility.gintAmountRound;
				GrdAllRecords.RootTable.Columns[32].FormatString = "";
				GrdAllRecords.RootTable.Columns[32].TextAlignment = TextAlignment.Far;
				GrdAllRecords.RootTable.Columns[31].FormatString = "";
				GrdAllRecords.RootTable.Columns[38].FormatString = "";
				GrdAllRecords.RootTable.Columns[38].EditType = EditType.DropDownList;
				GrdAllRecords.RootTable.Columns[38].FilterEditType = FilterEditType.TextBox;
				GrdAllRecords.RootTable.Columns[34].FormatString = Strings.Format(Math.Round(0m, global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
				GrdAllRecords.RootTable.Columns[34].TextAlignment = TextAlignment.Far;
				GrdAllRecords.RootTable.Columns[37].FormatString = Strings.Format(Math.Round(0m, global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
				GrdAllRecords.RootTable.Columns[34].MaxLength = 8 + global::Utility.Utility.gintAmountRound;
				GrdAllRecords.RootTable.Columns[37].MaxLength = 8 + global::Utility.Utility.gintAmountRound;
				GrdAllRecords.RootTable.Columns[37].TextAlignment = TextAlignment.Far;
				GrdAllRecords.TotalRow = InheritableBoolean.False;
				if (GrdAllRecords.RootTable.Columns.Contains("Remove Image"))
				{
					GrdAllRecords.RootTable.Columns.Remove("Remove Image");
				}
				GrdAllRecords.RootTable.Columns.Add("Remove Image", ColumnType.Text);
				GrdAllRecords.RootTable.Columns[85].ButtonStyle = ButtonStyle.ButtonCell;
				GrdAllRecords.RootTable.Columns[85].ButtonText = "Remove Image";
				GrdAllRecords.RootTable.Columns[85].ButtonDisplayMode = CellButtonDisplayMode.Always;
				if (ctrlProductSelection.lstLineItems.SelectedIDs.Length > 1)
				{
					GrdAllRecords.RootTable.Columns[4].EditType = EditType.NoEdit;
					GrdAllRecords.RootTable.Columns[5].EditType = EditType.NoEdit;
					GrdAllRecords.RootTable.Columns[9].EditType = EditType.NoEdit;
					GrdAllRecords.RootTable.Columns[24].EditType = EditType.NoEdit;
					GrdAllRecords.RootTable.Columns[8].EditType = EditType.NoEdit;
				}
				else
				{
					GrdAllRecords.RootTable.Columns[4].EditType = EditType.DropDownList;
					GrdAllRecords.RootTable.Columns[5].EditType = EditType.DropDownList;
					GrdAllRecords.RootTable.Columns[9].EditType = EditType.DropDownList;
					GrdAllRecords.RootTable.Columns[24].EditType = EditType.DropDownList;
					GrdAllRecords.RootTable.Columns[8].EditType = EditType.DropDownList;
				}
				ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdAllRecords", GrdAllRecords);
				GrdAllRecords.RootTable.Columns[9].Caption = global::Utility.Utility.GetSystemConfigurationValue("Age Group");
				GrdAllRecords.RootTable.Columns[24].Caption = global::Utility.Utility.GetSystemConfigurationValue("Packaging Type");
				GrdAllRecords.RootTable.Columns[17].Caption = global::Utility.Utility.GetSystemConfigurationValue("Life Type");
				GrdAllRecords.RootTable.Columns[6].Caption = global::Utility.Utility.GetSystemConfigurationValue("Product Gender");
				GrdAllRecords.RootTable.Columns[25].Caption = global::Utility.Utility.GetSystemConfigurationValue("Value Addition");
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(GrdAllRecords.RootTable.Columns[9].Caption, "Not in Use", TextCompare: false) == 0)
				{
					GrdAllRecords.RootTable.Columns[9].Visible = false;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(GrdAllRecords.RootTable.Columns[24].Caption, "Not in Use", TextCompare: false) == 0)
				{
					GrdAllRecords.RootTable.Columns[24].Visible = false;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(GrdAllRecords.RootTable.Columns[17].Caption, "Not in Use", TextCompare: false) == 0)
				{
					GrdAllRecords.RootTable.Columns[17].Visible = false;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(GrdAllRecords.RootTable.Columns[6].Caption, "Not in Use", TextCompare: false) == 0)
				{
					GrdAllRecords.RootTable.Columns[6].Visible = false;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(GrdAllRecords.RootTable.Columns[25].Caption, "Not in Use", TextCompare: false) == 0)
				{
					GrdAllRecords.RootTable.Columns[25].Visible = false;
				}
				GrdAllRecords.RootTable.Columns[4].TextAlignment = TextAlignment.Near;
				GrdAllRecords.RootTable.Columns[5].TextAlignment = TextAlignment.Near;
				GrdAllRecords.RootTable.Columns[7].TextAlignment = TextAlignment.Near;
				GrdAllRecords.RootTable.Columns[8].TextAlignment = TextAlignment.Near;
				GrdAllRecords.RootTable.Columns[13].TextAlignment = TextAlignment.Near;
				GrdAllRecords.RootTable.Columns[24].TextAlignment = TextAlignment.Near;
				GrdAllRecords.RootTable.Columns[23].TextAlignment = TextAlignment.Near;
				GrdAllRecords.RootTable.Columns[9].TextAlignment = TextAlignment.Near;
				GrdAllRecords.RootTable.Columns[9].HeaderAlignment = TextAlignment.Near;
				GrdAllRecords.RootTable.Columns[4].HeaderAlignment = TextAlignment.Near;
				GrdAllRecords.RootTable.Columns[5].HeaderAlignment = TextAlignment.Near;
				GrdAllRecords.RootTable.Columns[7].HeaderAlignment = TextAlignment.Near;
				GrdAllRecords.RootTable.Columns[8].HeaderAlignment = TextAlignment.Near;
				GrdAllRecords.RootTable.Columns[13].HeaderAlignment = TextAlignment.Near;
				GrdAllRecords.RootTable.Columns[24].HeaderAlignment = TextAlignment.Near;
				GrdAllRecords.RootTable.Columns[23].HeaderAlignment = TextAlignment.Near;
				GrdAllRecords.RootTable.Columns[21].HeaderAlignment = TextAlignment.Near;
				GrdAllRecords.RootTable.Columns[21].TextAlignment = TextAlignment.Near;
				GrdAllRecords.RootTable.Columns[17].HeaderAlignment = TextAlignment.Near;
				GrdAllRecords.RootTable.Columns[17].TextAlignment = TextAlignment.Near;
				GrdAllRecords.RootTable.Columns[31].HeaderAlignment = TextAlignment.Near;
				GrdAllRecords.RootTable.Columns[31].TextAlignment = TextAlignment.Near;
				GrdAllRecords.RootTable.Columns[25].HeaderAlignment = TextAlignment.Near;
				GrdAllRecords.RootTable.Columns[25].TextAlignment = TextAlignment.Near;
				GrdAllRecords.RootTable.Columns[36].HeaderAlignment = TextAlignment.Near;
				GrdAllRecords.RootTable.Columns[36].TextAlignment = TextAlignment.Near;
				GrdAllRecords.RootTable.Columns[53].Caption = "HS Code";
				GrdAllRecords.RootTable.Columns[53].Visible = true;
				GrdAllRecords.RootTable.Columns[53].HeaderAlignment = TextAlignment.Near;
				GrdAllRecords.RootTable.Columns[53].TextAlignment = TextAlignment.Near;
				GrdAllRecords.RootTable.Columns[53].MaxLength = 8;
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

	void IGeneral.ApplyGridSettings(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ApplyGridSettings
		this.ApplyGridSettings(Condition);
	}

	public void ApplySecurity(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Edit.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = false;
				btnSave.Enabled = false;
				if (mobjControlList["btnUpdate"] == null)
				{
					btnUpdate.Enabled = false;
				}
				else
				{
					btnUpdate.Enabled = true;
				}
				btnDelete.Enabled = false;
				btnCancel.Enabled = false;
				SetNavigationButtons(global::Utility.Utility.EnumDataMode.Edit);
				GrdAllRecords.Enabled = true;
				if (mobjControlList2["UpdateRetailPrice"] != null)
				{
					GrdAllRecords.RootTable.Columns[15].EditType = EditType.NoEdit;
				}
				if (ModUtlVariables.gObjUserInfo.IsCostUser)
				{
					GrdAllRecords.RootTable.Columns[14].Visible = true;
					GrdAllRecords.RootTable.Columns[14].EditType = EditType.NoEdit;
				}
				else
				{
					GrdAllRecords.RootTable.Columns[14].Visible = false;
				}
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
		try
		{
			GrdAllRecords.RootTable.Columns[31].HasValueList = true;
			GrdAllRecords.RootTable.Columns[31].ValueList.PopulateValueList(((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetUnitList.ToString()]).Copy().DefaultView, "Unit ID", "Unit Name");
			GrdAllRecords.RootTable.Columns[7].HasValueList = true;
			GrdAllRecords.RootTable.Columns[7].ValueList.PopulateValueList(((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetCalendarSeasonList.ToString()]).Copy().DefaultView, "Calendar Season ID", "Calendar Season Name");
			GrdAllRecords.RootTable.Columns[23].HasValueList = true;
			GrdAllRecords.RootTable.Columns[23].ValueList.PopulateValueList(((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSupplierList.ToString()]).Copy().DefaultView, "Supplier ID", "Supplier Name");
			GrdAllRecords.RootTable.Columns[25].HasValueList = true;
			GrdAllRecords.RootTable.Columns[25].ValueList.PopulateValueList(((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetProductVariable5List.ToString()]).Copy().DefaultView, "ProductVariable5 ID", global::Utility.Utility.GetSystemConfigurationValue("Value Addition") + " Name");
			GrdAllRecords.RootTable.Columns[6].HasValueList = true;
			GrdAllRecords.RootTable.Columns[6].ValueList.PopulateValueList(((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetProductVariable4List.ToString()]).Copy().DefaultView, "ProductVariable4 ID", global::Utility.Utility.GetSystemConfigurationValue("Product Gender") + " Name");
			GrdAllRecords.RootTable.Columns[22].HasValueList = true;
			GrdAllRecords.RootTable.Columns[22].ValueList.PopulateValueList(((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetProductAcquireTypeList.ToString()]).Copy().DefaultView, "Code", "Acquire Type Name");
			GrdAllRecords.RootTable.Columns[19].HasValueList = true;
			GrdAllRecords.RootTable.Columns[19].ValueList.PopulateValueList(((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetProductManufecturedByList.ToString()]).Copy().DefaultView, "Code", "Manufacturer Name");
			GrdAllRecords.RootTable.Columns[21].HasValueList = true;
			GrdAllRecords.RootTable.Columns[21].ValueList.PopulateValueList(((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetProductPurchaseTypeList.ToString()]).Copy().DefaultView, "Code", "Purchase Type Name");
			GrdAllRecords.RootTable.Columns[17].HasValueList = true;
			GrdAllRecords.RootTable.Columns[17].ValueList.PopulateValueList(((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetProductVariable3List.ToString()]).Copy().DefaultView, "ProductVariable3 ID", global::Utility.Utility.GetSystemConfigurationValue("Life Type") + " Name");
			GrdAllRecords.RootTable.Columns[38].HasValueList = true;
			GrdAllRecords.RootTable.Columns[38].ValueList.Add(new GridEXValueListItem("1", "Value"));
			GrdAllRecords.RootTable.Columns[38].ValueList.Add(new GridEXValueListItem("0", "Percentage"));
			GrdAllRecords.RootTable.Columns[41].HasValueList = true;
			GrdAllRecords.RootTable.Columns[41].ValueList.PopulateValueList(((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetMultiCurrency.ToString()]).Copy().DefaultView, "Currency ID", "Currency Name");
			TaxCodesDAL taxCodesDAL = new TaxCodesDAL();
			DataTable allSaleTaxCode = taxCodesDAL.GetAllSaleTaxCode("'Both', 'Sale', 'Purchase'");
			DataRow dataRow = allSaleTaxCode.NewRow();
			dataRow["Code"] = "--Select--";
			dataRow["ID"] = 0;
			allSaleTaxCode.Rows.InsertAt(dataRow, 0);
			GrdAllRecords.RootTable.Columns[36].HasValueList = true;
			GrdAllRecords.RootTable.Columns[36].ValueList.PopulateValueList(allSaleTaxCode.Copy().DefaultView, "ID", "CODE");
			string strSql = "Select * from tblProductAttributeValue";
			DataTable dataTable = new DALReports().GetDataTable(strSql);
			DataRow dataRow2 = dataTable.NewRow();
			dataRow2["AttributeValue"] = "--Select--";
			dataRow2["AttributeValueID"] = 0;
			dataRow2["AttributeID"] = 0;
			dataTable.Rows.InsertAt(dataRow2, 0);
			int num = 1;
			int num2;
			int num3;
			do
			{
				DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable, "AttributeId in (0, " + Conversions.ToString(num) + ")");
				string value = "Attribute" + Conversions.ToString(num) + "Value";
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(GrdAllRecords.RootTable.Columns, null, "Item", new object[1] { RuntimeHelpers.GetObjectValue(Enum.Parse(typeof(EnumGridProduct), value)) }, null, null, null), null, "HasValueList", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
				object instance = NewLateBinding.LateGet(NewLateBinding.LateGet(GrdAllRecords.RootTable.Columns, null, "Item", new object[1] { RuntimeHelpers.GetObjectValue(Enum.Parse(typeof(EnumGridProduct), value)) }, null, null, null), null, "ValueList", new object[0], null, null, null);
				object[] array = new object[3] { filterDataFromDataTable, "AttributeValueID", "AttributeValue" };
				bool[] array2 = new bool[3] { true, false, false };
				NewLateBinding.LateCall(instance, null, "PopulateValueList", array, null, null, array2, IgnoreReturn: true);
				if (array2[0])
				{
					filterDataFromDataTable = (DataView)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[0]), typeof(DataView));
				}
				num = checked(num + 1);
				num2 = num;
				num3 = 30;
			}
			while (num2 <= num3);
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
		checked
		{
			try
			{
				DataTable changes = ((DataTable)GrdAllRecords.DataSource).GetChanges();
				if (changes == null)
				{
					return;
				}
				if (!Directory.Exists(Application.StartupPath + "\\Images\\Products"))
				{
					Directory.CreateDirectory(Application.StartupPath + "\\Images\\Products");
				}
				if (changes.Rows.Count <= 0)
				{
					return;
				}
				frmDefProduct frmDefProduct2 = new frmDefProduct();
				string empty = string.Empty;
				int num = 0;
				int num2 = 0;
				objProductlist = new List<Product>();
				int num3 = changes.Rows.Count - 1;
				int num4 = 0;
				while (true)
				{
					int num5 = num4;
					int num6 = num3;
					if (num5 > num6)
					{
						break;
					}
					objProduct = new Product();
					Product product = objProduct;
					if (product.ProductID == 0)
					{
						product.ProductID = Conversions.ToInteger(changes.Rows[num4]["product_id"].ToString());
					}
					product.ItemName = changes.Rows[num4]["Product Name"].ToString();
					product.ProductCode = changes.Rows[num4]["Product Code"].ToString();
					product.ProductNumber = changes.Rows[num4]["Product Code"].ToString();
					product.OtherCode = changes.Rows[num4]["Other Code"].ToString();
					product.SortOrder = (int)Math.Round(Conversion.Val(changes.Rows[num4]["Sort"].ToString()));
					product.CalendarSeasonID = (int)Math.Round(Conversion.Val(changes.Rows[num4]["Calendar_Season_id"].ToString()));
					product.CategoryID = (int)Math.Round(Conversion.Val(changes.Rows[num4]["category_id"].ToString()));
					product.SubCategoryID = (int)Math.Round(Conversion.Val(changes.Rows[num4]["subcategory_id"].ToString()));
					product.ProductGroupID = (int)Math.Round(Conversion.Val(changes.Rows[num4]["Product_group_id"].ToString()));
					product.AgeGroupsID = (int)Math.Round(Conversion.Val(changes.Rows[num4]["Age_groups_id"].ToString()));
					product.PackagingCodeId = (int)Math.Round(Conversion.Val(changes.Rows[num4]["Packaging_code_id"].ToString()));
					product.ProductLifeType = (int)Math.Round(Conversion.Val(changes.Rows[num4]["Product_life_type"].ToString()));
					product.Gender = (int)Math.Round(Conversion.Val(changes.Rows[num4]["Gender"].ToString()));
					product.ValueAdditionByID = (int)Math.Round(Conversion.Val(changes.Rows[num4]["value_addition_by_Id"].ToString()));
					product.SupplierID = (int)Math.Round(Conversion.Val(changes.Rows[num4]["supplier_id"].ToString()));
					product.AcquireType = (int)Math.Round(Conversion.Val(changes.Rows[num4]["acquiretypeID"].ToString()));
					product.PurchaseType = (int)Math.Round(Conversion.Val(changes.Rows[num4]["PurchasetypeID"].ToString()));
					product.ManufactureType = (int)Math.Round(Conversion.Val(changes.Rows[num4]["ManufactureTypeID"].ToString()));
					product.PurConUnit = (int)Math.Round(Conversion.Val(changes.Rows[num4]["Purchase Unit ID"].ToString()));
					dblPuchConFact = Conversions.ToDecimal(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(changes.Rows[num4]["Purchase Con."].ToString(), string.Empty, TextCompare: false) == 0, 0.0, Math.Round(Conversion.Val(changes.Rows[num4]["Purchase Con."].ToString()), DiscRound)));
					product.PurConFactor = Convert.ToDouble(dblPuchConFact);
					product.SaleTax = Conversion.Val(changes.Rows[num4]["Sales Tax"].ToString());
					product.SaleTaxCodeID = (int)Math.Round(Conversion.Val(changes.Rows[num4]["SalesTaxCodeID"].ToString()));
					if ((product.SaleTaxCodeID == 2) | (product.SaleTaxCodeID == 3))
					{
						product.VAT = 0.0;
					}
					else if (product.SaleTaxCodeID == 1)
					{
						product.VAT = GetTaxValue();
					}
					else
					{
						product.VAT = Conversion.Val(changes.Rows[num4]["VAT"].ToString());
					}
					product.TaxAtRetailPrice = Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(changes.Rows[num4]["Tax At Retail Price"].ToString(), "True", TextCompare: false) == 0, 1, 0));
					product.VATType = Conversions.ToString(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(changes.Rows[num4]["VAT Type"].ToString(), "1", TextCompare: false) == 0, "1", "0"));
					string s = changes.Rows[num4]["Average Cost"].ToString();
					Product product2 = product;
					double result = product2.AverageCost;
					double.TryParse(s, out result);
					product2.AverageCost = result;
					string s2 = changes.Rows[num4]["Retial Price"].ToString();
					product2 = product;
					result = product2.Price;
					double.TryParse(s2, out result);
					product2.Price = result;
					string s3 = changes.Rows[num4]["Wholesale Price"].ToString();
					product2 = product;
					result = product2.WholeSalePrice;
					double.TryParse(s3, out result);
					product2.WholeSalePrice = result;
					product.CostType = 1;
					product.TechnicalDetails = changes.Rows[num4]["Technical Details"].ToString();
					product.IsUserDefine = Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(changes.Rows[num4]["User Defined"].ToString(), "True", TextCompare: false) == 0, 1, 0));
					product.BarcodePrint = Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(changes.Rows[num4]["No Barcode"].ToString(), "True", TextCompare: false) == 0, 1, 0));
					product.ProductItemId = (int)Math.Round(Conversion.Val(changes.Rows[num4]["Product_Item_ID"].ToString()));
					product.FloatingPrice = Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(changes.Rows[num4]["Floating Price"].ToString().ToUpper(), "TRUE", TextCompare: false) == 0, true, false));
					product.CurrencyID = Conversions.ToInteger(Interaction.IIf(product.FloatingPrice, Conversion.Val(changes.Rows[num4]["Currency ID"].ToString()), 0));
					if (!product.FloatingPrice | (product.CurrencyID == 0))
					{
						product.FloatingPrice = false;
						product.CurrencyID = 0;
					}
					if ((changes.Rows[num4]["Image"].ToString().Length < 1 && changes.Rows[num4]["ImagePath"].ToString().Length > 0) ? true : false)
					{
						num = changes.Rows[num4]["ImagePath"].ToString().IndexOf(".");
						num2 = changes.Rows[num4]["ImagePath"].ToString().Length - num;
						product.ProductPic = changes.Rows[num4]["Product Code"].ToString() + changes.Rows[num4]["ImagePath"].ToString().Substring(num, num2);
						product.ProductThumbnail = changes.Rows[num4]["Product Code"].ToString() + changes.Rows[num4]["ImagePath"].ToString().Substring(num, num2);
						if (!File.Exists(Application.StartupPath + "\\Images\\Products\\" + product.ProductPic))
						{
							frmDefProduct2.CreateImageThumbnail(changes.Rows[num4]["ImagePath"].ToString(), Application.StartupPath + "\\Images\\Products\\" + product.ProductPic);
						}
					}
					else if ((changes.Rows[num4]["Image"].ToString().Length == 0 && changes.Rows[num4]["ImagePath"].ToString().Length == 0) ? true : false)
					{
						if (File.Exists(Application.StartupPath + "\\Images\\Products\\" + changes.Rows[num4]["ImageThumbnail"].ToString()))
						{
							File.Delete(Application.StartupPath + "\\Images\\Products\\" + changes.Rows[num4]["ImageThumbnail"].ToString());
							product.ProductPic = "";
							product.ProductThumbnail = "";
						}
					}
					else if ((changes.Rows[num4]["Image"].ToString().Length > 0 && changes.Rows[num4]["ImagePath"].ToString().Length > 0) ? true : false)
					{
						if (File.Exists(Application.StartupPath + "\\Images\\Products\\" + changes.Rows[num4]["ImageThumbnail"].ToString()))
						{
							File.Delete(Application.StartupPath + "\\Images\\Products\\" + changes.Rows[num4]["ImageThumbnail"].ToString());
						}
						num = changes.Rows[num4]["ImagePath"].ToString().IndexOf(".");
						num2 = changes.Rows[num4]["ImagePath"].ToString().Length - num;
						product.ProductPic = changes.Rows[num4]["Product Code"].ToString() + changes.Rows[num4]["ImagePath"].ToString().Substring(num, num2);
						product.ProductThumbnail = changes.Rows[num4]["Product Code"].ToString() + changes.Rows[num4]["ImagePath"].ToString().Substring(num, num2);
						if (!File.Exists(Application.StartupPath + "\\Images\\Products\\" + product.ProductPic))
						{
							frmDefProduct2.CreateImageThumbnail(changes.Rows[num4]["ImagePath"].ToString(), Application.StartupPath + "\\Images\\Products\\" + product.ProductPic);
						}
					}
					else
					{
						product.ProductPic = changes.Rows[num4]["Image"].ToString();
						product.ProductThumbnail = changes.Rows[num4]["Image"].ToString();
					}
					product.RFIDEnabled = Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(changes.Rows[num4]["RFID Product"].ToString(), "True", TextCompare: false) == 0, 1, 0));
					product.EditedBy = ModUtlVariables.gObjUserInfo.UserID;
					product.EditedDate = CBOCollectionDAL.GetServerDateTime();
					product.AllowBelowCost = Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(changes.Rows[num4]["Below Cost Sale"].ToString(), "True", TextCompare: false) == 0, 1, 0));
					product.AllowPriceChange = Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(changes.Rows[num4]["Allow Price Change"].ToString(), "True", TextCompare: false) == 0, 1, 0));
					product.isWebItem = Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(changes.Rows[num4]["Web Item"].ToString(), "True", TextCompare: false) == 0, 1, 0));
					product.ActivityLog.ShopID = -1;
					product.ActivityLog.ScreenTitle = "Product Definition";
					product.ActivityLog.LogGroup = "Configuration";
					product.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
					product.HSCode = changes.Rows[num4]["HSCode"].ToString();
					product.ItemNotForDiscount = Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(changes.Rows[num4]["Not For Discount"].ToString(), "True", TextCompare: false) == 0, 1, 0));
					product.Attribute1ID = Conversions.ToInteger(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(changes.Rows[num4]["Attribute1Value"].ToString(), "", TextCompare: false) == 0, 0, RuntimeHelpers.GetObjectValue(changes.Rows[num4]["Attribute1Value"])));
					product.Attribute2ID = Conversions.ToInteger(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(changes.Rows[num4]["Attribute2Value"].ToString(), "", TextCompare: false) == 0, 0, RuntimeHelpers.GetObjectValue(changes.Rows[num4]["Attribute2Value"])));
					product.Attribute3ID = Conversions.ToInteger(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(changes.Rows[num4]["Attribute3Value"].ToString(), "", TextCompare: false) == 0, 0, RuntimeHelpers.GetObjectValue(changes.Rows[num4]["Attribute3Value"])));
					product.Attribute4ID = Conversions.ToInteger(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(changes.Rows[num4]["Attribute4Value"].ToString(), "", TextCompare: false) == 0, 0, RuntimeHelpers.GetObjectValue(changes.Rows[num4]["Attribute4Value"])));
					product.Attribute5ID = Conversions.ToInteger(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(changes.Rows[num4]["Attribute5Value"].ToString(), "", TextCompare: false) == 0, 0, RuntimeHelpers.GetObjectValue(changes.Rows[num4]["Attribute5Value"])));
					product.Attribute6ID = Conversions.ToInteger(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(changes.Rows[num4]["Attribute6Value"].ToString(), "", TextCompare: false) == 0, 0, RuntimeHelpers.GetObjectValue(changes.Rows[num4]["Attribute6Value"])));
					product.Attribute7ID = Conversions.ToInteger(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(changes.Rows[num4]["Attribute7Value"].ToString(), "", TextCompare: false) == 0, 0, RuntimeHelpers.GetObjectValue(changes.Rows[num4]["Attribute7Value"])));
					product.Attribute8ID = Conversions.ToInteger(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(changes.Rows[num4]["Attribute8Value"].ToString(), "", TextCompare: false) == 0, 0, RuntimeHelpers.GetObjectValue(changes.Rows[num4]["Attribute8Value"])));
					product.Attribute9ID = Conversions.ToInteger(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(changes.Rows[num4]["Attribute9Value"].ToString(), "", TextCompare: false) == 0, 0, RuntimeHelpers.GetObjectValue(changes.Rows[num4]["Attribute9Value"])));
					product.Attribute10ID = Conversions.ToInteger(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(changes.Rows[num4]["Attribute10Value"].ToString(), "", TextCompare: false) == 0, 0, RuntimeHelpers.GetObjectValue(changes.Rows[num4]["Attribute10Value"])));
					product.Attribute11ID = Conversions.ToInteger(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(changes.Rows[num4]["Attribute11Value"].ToString(), "", TextCompare: false) == 0, 0, RuntimeHelpers.GetObjectValue(changes.Rows[num4]["Attribute11Value"])));
					product.Attribute12ID = Conversions.ToInteger(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(changes.Rows[num4]["Attribute12Value"].ToString(), "", TextCompare: false) == 0, 0, RuntimeHelpers.GetObjectValue(changes.Rows[num4]["Attribute12Value"])));
					product.Attribute13ID = Conversions.ToInteger(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(changes.Rows[num4]["Attribute13Value"].ToString(), "", TextCompare: false) == 0, 0, RuntimeHelpers.GetObjectValue(changes.Rows[num4]["Attribute13Value"])));
					product.Attribute14ID = Conversions.ToInteger(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(changes.Rows[num4]["Attribute14Value"].ToString(), "", TextCompare: false) == 0, 0, RuntimeHelpers.GetObjectValue(changes.Rows[num4]["Attribute14Value"])));
					product.Attribute15ID = Conversions.ToInteger(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(changes.Rows[num4]["Attribute15Value"].ToString(), "", TextCompare: false) == 0, 0, RuntimeHelpers.GetObjectValue(changes.Rows[num4]["Attribute15Value"])));
					product.Attribute16ID = Conversions.ToInteger(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(changes.Rows[num4]["Attribute16Value"].ToString(), "", TextCompare: false) == 0, 0, RuntimeHelpers.GetObjectValue(changes.Rows[num4]["Attribute16Value"])));
					product.Attribute17ID = Conversions.ToInteger(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(changes.Rows[num4]["Attribute17Value"].ToString(), "", TextCompare: false) == 0, 0, RuntimeHelpers.GetObjectValue(changes.Rows[num4]["Attribute17Value"])));
					product.Attribute18ID = Conversions.ToInteger(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(changes.Rows[num4]["Attribute18Value"].ToString(), "", TextCompare: false) == 0, 0, RuntimeHelpers.GetObjectValue(changes.Rows[num4]["Attribute18Value"])));
					product.Attribute19ID = Conversions.ToInteger(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(changes.Rows[num4]["Attribute19Value"].ToString(), "", TextCompare: false) == 0, 0, RuntimeHelpers.GetObjectValue(changes.Rows[num4]["Attribute19Value"])));
					product.Attribute20ID = Conversions.ToInteger(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(changes.Rows[num4]["Attribute20Value"].ToString(), "", TextCompare: false) == 0, 0, RuntimeHelpers.GetObjectValue(changes.Rows[num4]["Attribute20Value"])));
					product.Attribute21ID = Conversions.ToInteger(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(changes.Rows[num4]["Attribute21Value"].ToString(), "", TextCompare: false) == 0, 0, RuntimeHelpers.GetObjectValue(changes.Rows[num4]["Attribute21Value"])));
					product.Attribute22ID = Conversions.ToInteger(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(changes.Rows[num4]["Attribute22Value"].ToString(), "", TextCompare: false) == 0, 0, RuntimeHelpers.GetObjectValue(changes.Rows[num4]["Attribute22Value"])));
					product.Attribute23ID = Conversions.ToInteger(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(changes.Rows[num4]["Attribute23Value"].ToString(), "", TextCompare: false) == 0, 0, RuntimeHelpers.GetObjectValue(changes.Rows[num4]["Attribute23Value"])));
					product.Attribute24ID = Conversions.ToInteger(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(changes.Rows[num4]["Attribute24Value"].ToString(), "", TextCompare: false) == 0, 0, RuntimeHelpers.GetObjectValue(changes.Rows[num4]["Attribute24Value"])));
					product.Attribute25ID = Conversions.ToInteger(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(changes.Rows[num4]["Attribute25Value"].ToString(), "", TextCompare: false) == 0, 0, RuntimeHelpers.GetObjectValue(changes.Rows[num4]["Attribute25Value"])));
					product.Attribute26ID = Conversions.ToInteger(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(changes.Rows[num4]["Attribute26Value"].ToString(), "", TextCompare: false) == 0, 0, RuntimeHelpers.GetObjectValue(changes.Rows[num4]["Attribute26Value"])));
					product.Attribute27ID = Conversions.ToInteger(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(changes.Rows[num4]["Attribute27Value"].ToString(), "", TextCompare: false) == 0, 0, RuntimeHelpers.GetObjectValue(changes.Rows[num4]["Attribute27Value"])));
					product.Attribute28ID = Conversions.ToInteger(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(changes.Rows[num4]["Attribute28Value"].ToString(), "", TextCompare: false) == 0, 0, RuntimeHelpers.GetObjectValue(changes.Rows[num4]["Attribute28Value"])));
					product.Attribute29ID = Conversions.ToInteger(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(changes.Rows[num4]["Attribute29Value"].ToString(), "", TextCompare: false) == 0, 0, RuntimeHelpers.GetObjectValue(changes.Rows[num4]["Attribute29Value"])));
					product.Attribute30ID = Conversions.ToInteger(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(changes.Rows[num4]["Attribute30Value"].ToString(), "", TextCompare: false) == 0, 0, RuntimeHelpers.GetObjectValue(changes.Rows[num4]["Attribute30Value"])));
					product = null;
					objProductlist.Add(objProduct);
					num4++;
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

	void IGeneral.FillModel(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in FillModel
		this.FillModel(Condition);
	}

	private double GetTaxValue()
	{
		TaxCodesDAL taxCodesDAL = new TaxCodesDAL();
		return Conversions.ToDouble(taxCodesDAL.GetDefaultValue(1));
	}

	public void GetAllRecords(string Condition = "")
	{
		try
		{
			ProductDAL productDAL = new ProductDAL();
			DataTable dataTable = new DataTable();
			DataRowView dataRowView = (DataRowView)ctrlProductSelection.lstLineItems.ListItem.SelectedItem;
			blnAssortmentEnabled = Conversions.ToBoolean(dataRowView["With size color"]);
			string text = default(string);
			if (chkHSCode.Checked)
			{
				text = "and (tbldefproducts.hscode is null or tbldefproducts.hscode = '')";
			}
			dataTable = productDAL.GetAllAdditionalAttributes(ctrlProductSelection.WhereString.ToString() + text + " and tblDefProducts.Status = 1", blnAssortmentEnabled);
			dataTable.Columns.Add(new DataColumn("ImagePic", typeof(Image)));
			IntPtr callbackData = default(IntPtr);
			foreach (DataRow row in dataTable.Rows)
			{
				Application.DoEvents();
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["Image"].ToString(), string.Empty, TextCompare: false) != 0)
				{
					try
					{
						row["ImagePic"] = Image.FromFile(Application.StartupPath + "\\Images\\Products\\" + row["Image"].ToString()).GetThumbnailImage(81, 81, null, callbackData);
					}
					catch (Exception ex)
					{
						ProjectData.SetProjectError(ex);
						Exception ex2 = ex;
						ProjectData.ClearProjectError();
					}
				}
			}
			GrdAllRecords.DataSource = dataTable;
			ApplyGridSettings();
			ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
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
		checked
		{
			try
			{
				if (true)
				{
					string systemConfigurationValue = global::Utility.Utility.GetSystemConfigurationValue("UniqueProductName");
					DataTable changes = ((DataTable)GrdAllRecords.DataSource).GetChanges();
					if (GrdAllRecords.RowCount == 0)
					{
						ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecordNoFoundValidatin"));
						return false;
					}
					if (checkProductName())
					{
						DataTable dataTable = (DataTable)GrdAllRecords.DataSource;
						if (changes != null)
						{
							DataRow[] array = changes.Select("[Product Name] = '' OR [Product Name] is null");
							if (array.Length != 0)
							{
								ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgPrdNameReqValidation"));
								DataRow[] array2 = dataTable.Select(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Product_Item_ID = ", array[0]["Product_Item_ID"])));
								GrdAllRecords.Row = GrdAllRecords.GetRow(array2[0]).Position;
								return false;
							}
						}
					}
					else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(systemConfigurationValue, string.Empty, TextCompare: false) != 0 && Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("UniqueProductName")))
					{
						DataTable dataTable2 = (DataTable)GrdAllRecords.DataSource;
						int row = GrdAllRecords.Row;
						if (changes != null)
						{
							int num = changes.Rows.Count - 1;
							int num2 = 0;
							while (true)
							{
								int num3 = num2;
								int num4 = num;
								if (num3 > num4)
								{
									break;
								}
								DataRow[] array3 = dataTable2.Select("[Product Name] = '" + changes.Rows[num2]["Product Name"].ToString().Replace("'", "''") + "'");
								if (array3.Length > 1)
								{
									ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgDuplicatePrdNameValidation"));
									GrdAllRecords.Row = GrdAllRecords.GetRow(array3[0]).Position;
									return false;
								}
								num2++;
							}
						}
					}
					FillModel();
					return true;
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
			bool result;
			return result;
		}
	}

	bool IGeneral.IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in IsValidate
		return this.IsValidate(Mode, Condition);
	}

	public void ReSetControls(string Condition = "")
	{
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
		try
		{
			if (IsValidate(global::Utility.Utility.EnumDataMode.Edit))
			{
				if (objProductlist == null)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecordChanged"));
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
						ModUtlGlobalFunctions.ShowProgressBar("Updating Product Attributes.....");
						if (new ProductDAL().UpdateProductAttributes(objProductlist, Conversions.ToString(mobjControlList2["UpdateRetailPrice"] != null), blnAssortmentEnabled))
						{
							ModUtlGlobalFunctions.EndProgressBar();
							GetAllRecords();
						}
						ModUtlGlobalFunctions.EndProgressBar();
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
		//ILSpy generated this explicit interface implementation from .override directive in Update1
		return this.Update1(Condition);
	}

	private void frmUpdateProductAttributes_FormClosing(object sender, FormClosingEventArgs e)
	{
		ModUtlVariables.gblnShowHelp = false;
	}

	private void frmUpdateProductAttributes_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			mobjControlList2 = ModUtlGlobalFunctions.GetFormSecurityControls(MyProject.Forms.frmDefProduct.Name);
			SetButtonImages();
			ctrlProductSelection.ConfigureControl();
			ctrlProductSelection.lstLineItems.btnSelectAll.Visible = true;
			btncopy.Visible = false;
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

	private void ddlLineItem_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			Application.DoEvents();
			DataTable objDataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetCategoryList.ToString()]).Copy();
			DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(objDataTable, "[Category ID] = 0 OR [Line Item ID] IN (" + string.Join(",", ctrlProductSelection.lstLineItems.SelectedIDs) + ")");
			GrdAllRecords.RootTable.Columns[4].HasValueList = true;
			GrdAllRecords.RootTable.Columns[4].ValueList.PopulateValueList(filterDataFromDataTable, "Category ID", "Category Name");
			objDataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetProductGroupList.ToString()]).Copy();
			filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(objDataTable, "[Product Group ID] = 0 OR [Line Item ID] IN (" + string.Join(",", ctrlProductSelection.lstLineItems.SelectedIDs) + ")");
			GrdAllRecords.RootTable.Columns[8].HasValueList = true;
			GrdAllRecords.RootTable.Columns[8].ValueList.PopulateValueList(filterDataFromDataTable, "Product Group ID", "Product Group Name");
			objDataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetProductVariable2List.ToString()]).Copy();
			filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(objDataTable, "[ProductVariable2 ID] = 0 OR [Line Item ID] IN (" + string.Join(",", ctrlProductSelection.lstLineItems.SelectedIDs) + ")");
			GrdAllRecords.RootTable.Columns[24].HasValueList = true;
			GrdAllRecords.RootTable.Columns[24].ValueList.PopulateValueList(filterDataFromDataTable, "ProductVariable2 ID", global::Utility.Utility.GetSystemConfigurationValue("Packaging Type") + " Name");
			objDataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetProductVariable1List.ToString()]).Copy();
			filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(objDataTable, "[ProductVariable1 ID] = 0 OR [Line Item ID] IN (" + string.Join(",", ctrlProductSelection.lstLineItems.SelectedIDs) + ")");
			GrdAllRecords.RootTable.Columns[9].HasValueList = true;
			GrdAllRecords.RootTable.Columns[9].ValueList.PopulateValueList(filterDataFromDataTable, "ProductVariable1 ID", global::Utility.Utility.GetSystemConfigurationValue("Age Group") + " Name");
			GrdAllRecords.RootTable.Columns[5].HasValueList = true;
			GrdAllRecords.RootTable.Columns[5].ValueList.PopulateValueList(((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSubCategoryList.ToString()]).DefaultView, "SubCategory ID", "SubCategory Name");
			GetAllRecords();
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

	private void GrdAllRecords_ColumnButtonClick(object sender, ColumnActionEventArgs e)
	{
		try
		{
			if (e.Column.Index == 49)
			{
				OpenFileDialog1.Filter = "JPEG (*.jpg;*.jpeg)|*.jpg;*jpeg|PNG (*.Png)|*.Png|Bitmap (*.bmp)|*.bmp|Gif (*.gif)|*.gif".ToUpper();
				OpenFileDialog1.FileName = "";
				if (OpenFileDialog1.ShowDialog() == DialogResult.OK)
				{
					if (OpenFileDialog1.FileName.Trim().ToString().Length < 1)
					{
						ModUtlGlobalFunctions.ShowInformationMessage("No image selected");
					}
					try
					{
						e.Column.GridEX.SetValue(51, OpenFileDialog1.FileName);
						IntPtr callbackData = default(IntPtr);
						e.Column.GridEX.SetValue(49, Image.FromFile(OpenFileDialog1.FileName).GetThumbnailImage(81, 81, null, callbackData));
						DataRowView dataRowView = (DataRowView)GrdAllRecords.GetRow().DataRow;
						dataRowView[51] = OpenFileDialog1.FileName;
						return;
					}
					catch (Exception ex)
					{
						ProjectData.SetProjectError(ex);
						Exception ex2 = ex;
						ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgInvalidFile"));
						ProjectData.ClearProjectError();
						return;
					}
				}
			}
			else if (e.Column.Index == 85 && GrdAllRecords.GetRow() != null)
			{
				DataRowView dataRowView = (DataRowView)GrdAllRecords.GetRow().DataRow;
				dataRowView[50] = "";
				dataRowView[49] = "";
				e.Column.GridEX.SetValue(49, null);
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

	private void GrdAllRecords_DropDown(object sender, ColumnActionEventArgs e)
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(e.Column.Key, "subcategory_id", TextCompare: false) == 0 && Information.IsDBNull(RuntimeHelpers.GetObjectValue(GrdAllRecords.GetRow().Cells[4].Value)) != Conversions.ToBoolean("True"))
			{
				DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSubCategoryList.ToString()], "[Category ID] = " + GrdAllRecords.GetValue(4).ToString() + " Or [SubCategory ID] =  0");
				GrdAllRecords.RootTable.Columns[5].HasValueList = true;
				GrdAllRecords.RootTable.Columns[5].ValueList.PopulateValueList(filterDataFromDataTable, "SubCategory ID", "SubCategory Name");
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
				Update1();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnDelete.Name, TextCompare: false) == 0)
			{
				Delete();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnCancel.Name, TextCompare: false) != 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnExit.Name, TextCompare: false) == 0)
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
			objProduct = null;
			objProductlist = null;
		}
	}

	private void GrdAllRecords_UpdatingCell(object sender, UpdatingCellEventArgs e)
	{
		checked
		{
			try
			{
				if ((e.Column.Index == 14) | (e.Column.Index == 15) | (e.Column.Index == 16) | (e.Column.Index == 34) | (e.Column.Index == 37))
				{
					ModUtlGlobalFunctions.Input_ForGridCell(e, IsNumeric: true, 7);
					if (!Versioned.IsNumeric(RuntimeHelpers.GetObjectValue(e.Value)))
					{
						e.Value = RuntimeHelpers.GetObjectValue(e.InitialValue);
						return;
					}
				}
				string text = e.Value.ToString();
				short num = 0;
				short num2 = (short)text.Length;
				short num3 = 1;
				while (true)
				{
					short num4 = num3;
					short num5 = num2;
					if (num4 > num5)
					{
						break;
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Mid(text, num3, 1).ToString(), ".", TextCompare: false) == 0)
					{
						num++;
					}
					num3 = (short)unchecked(num3 + 1);
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(e.Value.ToString(), ".", TextCompare: false) == 0)
				{
					e.Value = RuntimeHelpers.GetObjectValue(e.InitialValue);
				}
				if (num > 1)
				{
					e.Value = RuntimeHelpers.GetObjectValue(e.InitialValue);
					return;
				}
				switch (e.Column.Index)
				{
				case 14:
					ModUtlGlobalFunctions.Input_ForGridCell(e, IsNumeric: true, 15);
					e.Value = Math.Round(Conversions.ToDouble(e.Value), global::Utility.Utility.gintAmountRound);
					break;
				case 15:
					ModUtlGlobalFunctions.Input_ForGridCell(e, IsNumeric: true, 15);
					e.Value = Math.Round(Conversions.ToDouble(e.Value), global::Utility.Utility.gintAmountRound);
					break;
				case 16:
					ModUtlGlobalFunctions.Input_ForGridCell(e, IsNumeric: true, 15);
					e.Value = Math.Round(Conversions.ToDouble(e.Value), global::Utility.Utility.gintAmountRound);
					break;
				case 34:
					ModUtlGlobalFunctions.Input_ForGridCell(e, IsNumeric: true, 15);
					e.Value = Math.Round(Conversions.ToDouble(e.Value), global::Utility.Utility.gintAmountRound);
					break;
				case 37:
					ModUtlGlobalFunctions.Input_ForGridCell(e, IsNumeric: true, 15);
					e.Value = Math.Round(Conversions.ToDouble(e.Value), global::Utility.Utility.gintAmountRound);
					break;
				case 17:
				case 18:
				case 19:
				case 20:
				case 21:
				case 22:
				case 23:
				case 24:
				case 25:
				case 26:
				case 27:
				case 28:
				case 29:
				case 30:
				case 31:
				case 32:
				case 33:
				case 35:
				case 36:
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
	}

	private void btnCopy_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				if (GrdAllRecords.RowCount == 0 || ((DataTable)GrdAllRecords.DataSource).Rows.Count <= 0)
				{
					return;
				}
				if (GrdAllRecords.Col > 0)
				{
					if ((GrdAllRecords.GetRow().RowType == RowType.FilterRow) | (GrdAllRecords.Col == 3) | (GrdAllRecords.Col == 48) | (GrdAllRecords.Col == 85))
					{
						return;
					}
					int col = GrdAllRecords.Col;
					int num = Conversions.ToInteger(Interaction.IIf(GrdAllRecords.Row == -1, 0, GrdAllRecords.Row));
					object objectValue = RuntimeHelpers.GetObjectValue(GrdAllRecords.GetRow().Cells[col].Value);
					object objectValue2 = RuntimeHelpers.GetObjectValue(GrdAllRecords.GetRow().Cells[4].Value);
					if (GrdAllRecords.RecordCount != ((DataTable)GrdAllRecords.DataSource).Rows.Count)
					{
						frmProgressBar_Dynamic frmProgressBar_Dynamic2 = (frmProgressBar_Dynamic)global::Utility.Utility.ShowProgressBar_Dynamic(Name, GrdAllRecords.RecordCount, "Copying Values....");
						int num2 = num;
						int num3 = GrdAllRecords.RecordCount - 1;
						num = num2;
						while (true)
						{
							int num4 = num;
							int num5 = num3;
							if (num4 > num5)
							{
								break;
							}
							GrdAllRecords.Row = num;
							if (col != 5)
							{
								if (col == 4)
								{
									GrdAllRecords.SetValue(col, RuntimeHelpers.GetObjectValue(objectValue));
									if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(GrdAllRecords.GetRow().Cells[5].Value)))
									{
										int num6 = Conversions.ToInteger(GrdAllRecords.GetRow().Cells[5].Value);
										DataTable subCategory = GetSubCategory(Conversions.ToInteger(objectValue));
										DataRow[] array = subCategory.Select("defect_id=" + Conversions.ToString(num6) + "");
										if (array.Length == 0)
										{
											GrdAllRecords.GetRow().Cells[5].Value = 0;
											GrdAllRecords.GetRow().Cells[5].Text = string.Empty;
											DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSubCategoryList.ToString()], "[Category ID] = " + GrdAllRecords.GetValue(4).ToString() + " Or [SubCategory ID] =  0");
											GrdAllRecords.RootTable.Columns[5].HasValueList = true;
											GrdAllRecords.RootTable.Columns[5].ValueList.PopulateValueList(filterDataFromDataTable, "SubCategory ID", "SubCategory Name");
										}
									}
								}
								GrdAllRecords.SetValue(col, RuntimeHelpers.GetObjectValue(objectValue));
								Application.DoEvents();
							}
							else if (((!Information.IsDBNull(RuntimeHelpers.GetObjectValue(GrdAllRecords.GetRow().Cells[4].Value)) && !Information.IsDBNull(RuntimeHelpers.GetObjectValue(objectValue2))) ? true : false) && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(GrdAllRecords.GetRow().Cells[4].Value, objectValue2, TextCompare: false))
							{
								GrdAllRecords.SetValue(col, RuntimeHelpers.GetObjectValue(objectValue));
								Application.DoEvents();
								Application.DoEvents();
							}
							frmProgressBar_Dynamic2.PB.Increment(1);
							frmProgressBar_Dynamic2.lblStatus.Text = "Processing  " + Conversions.ToString(frmProgressBar_Dynamic2.PB.Value + 1) + " Records of " + Conversions.ToString(GrdAllRecords.RecordCount);
							Application.DoEvents();
							num++;
						}
						frmProgressBar_Dynamic2.Close();
					}
					else
					{
						DataTable dataTable = (DataTable)GrdAllRecords.DataSource;
						if (((dataTable == null) | (dataTable.Rows.Count < 1)) || (((col == 9) | (col == 4) | (col == 5) | (col == 24) | (col == 8)) & (ctrlProductSelection.lstLineItems.SelectedIDs.Length > 1)))
						{
							return;
						}
						frmProgressBar_Dynamic frmProgressBar_Dynamic3 = (frmProgressBar_Dynamic)global::Utility.Utility.ShowProgressBar_Dynamic(Name, dataTable.Rows.Count, "Copying Values....");
						foreach (DataRow row in dataTable.Rows)
						{
							row.BeginEdit();
							if ((col == 5) & (ctrlProductSelection.lstLineItems.SelectedIDs.Length == 1))
							{
								if (((!Information.IsDBNull(RuntimeHelpers.GetObjectValue(row[4])) && !Information.IsDBNull(RuntimeHelpers.GetObjectValue(objectValue2))) ? true : false) && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row[4], objectValue2, TextCompare: false))
								{
									row[col] = RuntimeHelpers.GetObjectValue(objectValue);
									row.EndEdit();
									Application.DoEvents();
									Application.DoEvents();
								}
							}
							else if ((col == 4) & (ctrlProductSelection.lstLineItems.SelectedIDs.Length == 1))
							{
								row[col] = RuntimeHelpers.GetObjectValue(objectValue);
								if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(row[5])))
								{
									int num7 = Conversions.ToInteger(row[5]);
									DataTable subCategory2 = GetSubCategory(Conversions.ToInteger(objectValue));
									DataRow[] array2 = subCategory2.Select("defect_id=" + Conversions.ToString(num7) + "");
									if (array2.Length == 0)
									{
										row[5] = 0;
										DataView filterDataFromDataTable2 = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSubCategoryList.ToString()], "[Category ID] = " + GrdAllRecords.GetValue(4).ToString() + " Or [SubCategory ID] =  0");
										GrdAllRecords.RootTable.Columns[5].HasValueList = true;
										GrdAllRecords.RootTable.Columns[5].ValueList.PopulateValueList(filterDataFromDataTable2, "SubCategory ID", "SubCategory Name");
									}
								}
								row[col] = RuntimeHelpers.GetObjectValue(objectValue);
								row.EndEdit();
								Application.DoEvents();
							}
							else if (!(((col == 9) | (col == 4) | (col == 5) | (col == 24) | (col == 8)) & (ctrlProductSelection.lstLineItems.SelectedIDs.Length > 1)))
							{
								row[col] = RuntimeHelpers.GetObjectValue(objectValue);
								row.EndEdit();
								Application.DoEvents();
							}
							frmProgressBar_Dynamic3.PB.Increment(1);
							frmProgressBar_Dynamic3.lblStatus.Text = "Processing  " + Conversions.ToString(frmProgressBar_Dynamic3.PB.Value + 1) + " Records of " + Conversions.ToString(dataTable.Rows.Count);
							Application.DoEvents();
						}
						GrdAllRecords.DataSource = dataTable;
						frmProgressBar_Dynamic3.Close();
					}
				}
				GrdAllRecords.RootTable.Columns[5].HasValueList = true;
				GrdAllRecords.RootTable.Columns[5].ValueList.PopulateValueList(((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSubCategoryList.ToString()]).DefaultView, "SubCategory ID", "SubCategory Name");
				GrdAllRecords.UpdateData();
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
	}

	private bool checkProductName()
	{
		checked
		{
			bool result = default(bool);
			try
			{
				if (GrdAllRecords.RecordCount > 0)
				{
					GrdAllRecords.MoveFirst();
				}
				DataTable changes = ((DataTable)GrdAllRecords.DataSource).GetChanges();
				if (changes != null)
				{
					int num = changes.Rows.Count - 1;
					int num2 = 0;
					while (true)
					{
						int num3 = num2;
						int num4 = num;
						if (num3 <= num4)
						{
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(changes.Rows[num2]["Product Name"].ToString(), "", TextCompare: false) == 0)
							{
								result = true;
								return result;
							}
							num2++;
							continue;
						}
						break;
					}
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
			return result;
		}
	}

	private void frmUpdateProductAttributes_KeyDown(object sender, KeyEventArgs e)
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
						Help.ShowHelp(this, Application.StartupPath + "\\Help\\CandelaHelp.chm", HelpNavigator.KeywordIndex, "Update Product Information");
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

	public DataTable GetSubCategory(int CategoryID)
	{
		try
		{
			string strSql = "Select * from tbldefdefects where line_item_id=" + Conversions.ToString(CategoryID) + "";
			return new DALReports().GetDataTable(strSql);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void Button1_Click(object sender, EventArgs e)
	{
		try
		{
			if (ctrlProductSelection.lstLineItems.SelectedIDs.Length == 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gstrSelectLineItem "));
				return;
			}
			ModUtlGlobalFunctions.ShowProgressBar("Getting products.....");
			ddlLineItem_SelectedIndexChanged(null, null);
			if (GrdAllRecords.RowCount > 0)
			{
				TabControl1.SelectedIndex = 1;
			}
			else
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecord"));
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

	private void TabControl1_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (TabControl1.SelectedIndex == 0)
			{
				btncopy.Visible = false;
			}
			else
			{
				btncopy.Visible = true;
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

	private void btnProductDefinition_Click(object sender, EventArgs e)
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
			mDIParent.ShowForm(MyProject.Forms.frmDefProduct);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowInformationMessage(ex2.Message.ToString());
			ProjectData.ClearProjectError();
		}
	}

	private void btnDefineCaptionforAttributes_Click(object sender, EventArgs e)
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
			mDIParent.ShowForm(MyProject.Forms.frmDefAdditionalAttributes);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowInformationMessage(ex2.Message.ToString());
			ProjectData.ClearProjectError();
		}
	}

	private void btnAttributeValues_Click(object sender, EventArgs e)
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
			mDIParent.ShowForm(MyProject.Forms.frmDefAttrValues);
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
