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
public class frmPhysicalAuditSearch : Form, IGeneral
{
	public enum EnumGridFillCriteria
	{
		PCheckID,
		CheckDate,
		Status
	}

	public enum EnumGridSearchResults
	{
		Product_item_id,
		CheckDate,
		Product,
		ProductName,
		Size,
		Color,
		SystemQuantity,
		Price,
		SystemRetailValue,
		SystemCValue,
		PhysicalQuantity,
		PhysicalRetailValue,
		PhysicalCValue,
		Difference,
		DifferenceRetailValue,
		DifferenceCValue,
		ChargeTo,
		Comments,
		Display,
		Status,
		IsDiscounted
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TabCity")]
	private TabControl _TabCity;

	[AccessedThroughProperty("TabPgCity")]
	private TabPage _TabPgCity;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("lblProductCode")]
	private Label _lblProductCode;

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

	[AccessedThroughProperty("grpBoxSearchCriteria")]
	private GroupBox _grpBoxSearchCriteria;

	[AccessedThroughProperty("grdSearchCriteria")]
	private GridEX _grdSearchCriteria;

	[AccessedThroughProperty("grpBoxViewOptions")]
	private GroupBox _grpBoxViewOptions;

	[AccessedThroughProperty("grpBoxOtherOptions")]
	private GroupBox _grpBoxOtherOptions;

	[AccessedThroughProperty("UiCtrlProductCode1")]
	private uiCtrlProductCode _UiCtrlProductCode1;

	[AccessedThroughProperty("optNone")]
	private RadioButton _optNone;

	[AccessedThroughProperty("optBoth")]
	private RadioButton _optBoth;

	[AccessedThroughProperty("optCost")]
	private RadioButton _optCost;

	[AccessedThroughProperty("optRetail")]
	private RadioButton _optRetail;

	[AccessedThroughProperty("optAll")]
	private RadioButton _optAll;

	[AccessedThroughProperty("optOther")]
	private RadioButton _optOther;

	[AccessedThroughProperty("optPhysicalAuditItems")]
	private RadioButton _optPhysicalAuditItems;

	[AccessedThroughProperty("cboFilter")]
	private ComboBox _cboFilter;

	[AccessedThroughProperty("chkShowDetail")]
	private CheckBox _chkShowDetail;

	[AccessedThroughProperty("chkProductGroup")]
	private CheckBox _chkProductGroup;

	[AccessedThroughProperty("chkShowDiscountedPrice")]
	private CheckBox _chkShowDiscountedPrice;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	private NameValueCollection mobjControlList;

	private PhysicalInventoryChecks mobjModel;

	private bool blnImplementPhysicalAudit;

	private DataTable dtMain;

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
			_TabCity = value;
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

	internal virtual Label lblProductCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblProductCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblProductCode = value;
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

	internal virtual GroupBox grpBoxSearchCriteria
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpBoxSearchCriteria;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpBoxSearchCriteria = value;
		}
	}

	internal virtual GridEX grdSearchCriteria
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdSearchCriteria;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grdSearchCriteria = value;
		}
	}

	internal virtual GroupBox grpBoxViewOptions
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpBoxViewOptions;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpBoxViewOptions = value;
		}
	}

	internal virtual GroupBox grpBoxOtherOptions
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpBoxOtherOptions;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpBoxOtherOptions = value;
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
			uiCtrlProductCode.Product obj = UiCtrlProductCode1_GetProduct;
			if (_UiCtrlProductCode1 != null)
			{
				_UiCtrlProductCode1.GetProduct -= obj;
			}
			_UiCtrlProductCode1 = value;
			if (_UiCtrlProductCode1 != null)
			{
				_UiCtrlProductCode1.GetProduct += obj;
			}
		}
	}

	internal virtual RadioButton optNone
	{
		[DebuggerNonUserCode]
		get
		{
			return _optNone;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = optNone_Click;
			if (_optNone != null)
			{
				_optNone.Click -= value2;
			}
			_optNone = value;
			if (_optNone != null)
			{
				_optNone.Click += value2;
			}
		}
	}

	internal virtual RadioButton optBoth
	{
		[DebuggerNonUserCode]
		get
		{
			return _optBoth;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = optNone_Click;
			if (_optBoth != null)
			{
				_optBoth.Click -= value2;
			}
			_optBoth = value;
			if (_optBoth != null)
			{
				_optBoth.Click += value2;
			}
		}
	}

	internal virtual RadioButton optCost
	{
		[DebuggerNonUserCode]
		get
		{
			return _optCost;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = optNone_Click;
			if (_optCost != null)
			{
				_optCost.Click -= value2;
			}
			_optCost = value;
			if (_optCost != null)
			{
				_optCost.Click += value2;
			}
		}
	}

	internal virtual RadioButton optRetail
	{
		[DebuggerNonUserCode]
		get
		{
			return _optRetail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = optNone_Click;
			if (_optRetail != null)
			{
				_optRetail.Click -= value2;
			}
			_optRetail = value;
			if (_optRetail != null)
			{
				_optRetail.Click += value2;
			}
		}
	}

	internal virtual RadioButton optAll
	{
		[DebuggerNonUserCode]
		get
		{
			return _optAll;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = optNone_Click;
			if (_optAll != null)
			{
				_optAll.Click -= value2;
			}
			_optAll = value;
			if (_optAll != null)
			{
				_optAll.Click += value2;
			}
		}
	}

	internal virtual RadioButton optOther
	{
		[DebuggerNonUserCode]
		get
		{
			return _optOther;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = optNone_Click;
			if (_optOther != null)
			{
				_optOther.Click -= value2;
			}
			_optOther = value;
			if (_optOther != null)
			{
				_optOther.Click += value2;
			}
		}
	}

	internal virtual RadioButton optPhysicalAuditItems
	{
		[DebuggerNonUserCode]
		get
		{
			return _optPhysicalAuditItems;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = optNone_Click;
			if (_optPhysicalAuditItems != null)
			{
				_optPhysicalAuditItems.Click -= value2;
			}
			_optPhysicalAuditItems = value;
			if (_optPhysicalAuditItems != null)
			{
				_optPhysicalAuditItems.Click += value2;
			}
		}
	}

	internal virtual ComboBox cboFilter
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboFilter;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cboFilter_SelectedIndexChanged;
			if (_cboFilter != null)
			{
				_cboFilter.SelectedIndexChanged -= value2;
			}
			_cboFilter = value;
			if (_cboFilter != null)
			{
				_cboFilter.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual CheckBox chkShowDetail
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkShowDetail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkShowDetail_CheckedChanged;
			if (_chkShowDetail != null)
			{
				_chkShowDetail.CheckedChanged -= value2;
			}
			_chkShowDetail = value;
			if (_chkShowDetail != null)
			{
				_chkShowDetail.CheckedChanged += value2;
			}
		}
	}

	internal virtual CheckBox chkProductGroup
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkProductGroup;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkProductGroup_Click;
			if (_chkProductGroup != null)
			{
				_chkProductGroup.Click -= value2;
			}
			_chkProductGroup = value;
			if (_chkProductGroup != null)
			{
				_chkProductGroup.Click += value2;
			}
		}
	}

	internal virtual CheckBox chkShowDiscountedPrice
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkShowDiscountedPrice;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkShowDiscountedPrice_CheckedChanged;
			if (_chkShowDiscountedPrice != null)
			{
				_chkShowDiscountedPrice.CheckedChanged -= value2;
			}
			_chkShowDiscountedPrice = value;
			if (_chkShowDiscountedPrice != null)
			{
				_chkShowDiscountedPrice.CheckedChanged += value2;
			}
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

	public frmPhysicalAuditSearch()
	{
		base.Resize += frmPhysicalAuditSearch_Resize;
		base.Load += frmPhysicalAuditSearch_Load;
		base.KeyDown += frmPhysicalAuditSearch_KeyDown;
		__ENCAddToList(this);
		blnImplementPhysicalAudit = false;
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
		this.TabCity = new System.Windows.Forms.TabControl();
		this.TabPgCity = new System.Windows.Forms.TabPage();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.grpBoxSearchCriteria = new System.Windows.Forms.GroupBox();
		this.chkShowDiscountedPrice = new System.Windows.Forms.CheckBox();
		this.lblProductCode = new System.Windows.Forms.Label();
		this.UiCtrlProductCode1 = new Candela.uiCtrlProductCode();
		this.chkProductGroup = new System.Windows.Forms.CheckBox();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.chkShowDetail = new System.Windows.Forms.CheckBox();
		this.grdSearchCriteria = new Janus.Windows.GridEX.GridEX();
		this.cboFilter = new System.Windows.Forms.ComboBox();
		this.grpBoxViewOptions = new System.Windows.Forms.GroupBox();
		this.optBoth = new System.Windows.Forms.RadioButton();
		this.optCost = new System.Windows.Forms.RadioButton();
		this.optRetail = new System.Windows.Forms.RadioButton();
		this.optNone = new System.Windows.Forms.RadioButton();
		this.grpBoxOtherOptions = new System.Windows.Forms.GroupBox();
		this.optAll = new System.Windows.Forms.RadioButton();
		this.optOther = new System.Windows.Forms.RadioButton();
		this.optPhysicalAuditItems = new System.Windows.Forms.RadioButton();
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
		this.TabCity.SuspendLayout();
		this.TabPgCity.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.grpBoxSearchCriteria.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.grdSearchCriteria).BeginInit();
		this.grpBoxViewOptions.SuspendLayout();
		this.grpBoxOtherOptions.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.SuspendLayout();
		this.TabCity.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.TabCity.Controls.Add(this.TabPgCity);
		System.Windows.Forms.TabControl tabCity = this.TabCity;
		System.Drawing.Point location = new System.Drawing.Point(0, 0);
		tabCity.Location = location;
		System.Windows.Forms.TabControl tabCity2 = this.TabCity;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		tabCity2.Margin = margin;
		this.TabCity.Name = "TabCity";
		System.Windows.Forms.TabControl tabCity3 = this.TabCity;
		location = new System.Drawing.Point(0, 0);
		tabCity3.Padding = location;
		this.TabCity.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabCity4 = this.TabCity;
		System.Drawing.Size size = new System.Drawing.Size(1169, 688);
		tabCity4.Size = size;
		this.TabCity.TabIndex = 1;
		this.TabPgCity.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPgCity = this.TabPgCity;
		location = new System.Drawing.Point(4, 22);
		tabPgCity.Location = location;
		System.Windows.Forms.TabPage tabPgCity2 = this.TabPgCity;
		margin = new System.Windows.Forms.Padding(0);
		tabPgCity2.Margin = margin;
		this.TabPgCity.Name = "TabPgCity";
		System.Windows.Forms.TabPage tabPgCity3 = this.TabPgCity;
		size = new System.Drawing.Size(1161, 662);
		tabPgCity3.Size = size;
		this.TabPgCity.TabIndex = 0;
		this.TabPgCity.Text = "Physical Audit Search";
		this.TabPgCity.UseVisualStyleBackColor = true;
		this.GroupBox1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox1.Controls.Add(this.grpBoxSearchCriteria);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		location = new System.Drawing.Point(9, 6);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		size = new System.Drawing.Size(1149, 653);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 1;
		this.GroupBox1.TabStop = false;
		this.grpBoxSearchCriteria.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grpBoxSearchCriteria.Controls.Add(this.chkShowDiscountedPrice);
		this.grpBoxSearchCriteria.Controls.Add(this.lblProductCode);
		this.grpBoxSearchCriteria.Controls.Add(this.UiCtrlProductCode1);
		this.grpBoxSearchCriteria.Controls.Add(this.chkProductGroup);
		this.grpBoxSearchCriteria.Controls.Add(this.grdAllRecords);
		this.grpBoxSearchCriteria.Controls.Add(this.UiCtrlGridBar1);
		this.grpBoxSearchCriteria.Controls.Add(this.chkShowDetail);
		this.grpBoxSearchCriteria.Controls.Add(this.grdSearchCriteria);
		this.grpBoxSearchCriteria.Controls.Add(this.cboFilter);
		this.grpBoxSearchCriteria.Controls.Add(this.grpBoxViewOptions);
		this.grpBoxSearchCriteria.Controls.Add(this.grpBoxOtherOptions);
		System.Windows.Forms.GroupBox groupBox3 = this.grpBoxSearchCriteria;
		location = new System.Drawing.Point(6, 11);
		groupBox3.Location = location;
		this.grpBoxSearchCriteria.Name = "grpBoxSearchCriteria";
		System.Windows.Forms.GroupBox groupBox4 = this.grpBoxSearchCriteria;
		size = new System.Drawing.Size(1137, 649);
		groupBox4.Size = size;
		this.grpBoxSearchCriteria.TabIndex = 3;
		this.grpBoxSearchCriteria.TabStop = false;
		this.grpBoxSearchCriteria.Text = "Search Criteria";
		this.chkShowDiscountedPrice.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkShowDiscountedPrice;
		location = new System.Drawing.Point(568, 43);
		checkBox.Location = location;
		this.chkShowDiscountedPrice.Name = "chkShowDiscountedPrice";
		System.Windows.Forms.CheckBox checkBox2 = this.chkShowDiscountedPrice;
		size = new System.Drawing.Size(137, 17);
		checkBox2.Size = size;
		this.chkShowDiscountedPrice.TabIndex = 31;
		this.chkShowDiscountedPrice.Text = "Show Discounted Price";
		this.chkShowDiscountedPrice.UseVisualStyleBackColor = true;
		System.Windows.Forms.Label label = this.lblProductCode;
		location = new System.Drawing.Point(245, 46);
		label.Location = location;
		this.lblProductCode.Name = "lblProductCode";
		System.Windows.Forms.Label label2 = this.lblProductCode;
		size = new System.Drawing.Size(49, 12);
		label2.Size = size;
		this.lblProductCode.TabIndex = 0;
		this.lblProductCode.Text = "Product";
		this.UiCtrlProductCode1.AllowHold = false;
		this.UiCtrlProductCode1.AllowiWeightBarCodeScanning = false;
		this.UiCtrlProductCode1.ApplyLineItemFilter = false;
		this.UiCtrlProductCode1.BarcodeType = "";
		this.UiCtrlProductCode1.batchNo = "";
		this.UiCtrlProductCode1.ClearAfterSelection = true;
		this.UiCtrlProductCode1.CombinitionCode = "";
		this.UiCtrlProductCode1.CombinitionID = 0;
		this.UiCtrlProductCode1.CombinitionName = "";
		this.UiCtrlProductCode1.CompleteLengthWhenEmpty = true;
		this.UiCtrlProductCode1.ConFactor = 1.0;
		this.UiCtrlProductCode1.CostPrice = 0.0;
		this.UiCtrlProductCode1.CustomerBarCodeEnabled = false;
		this.UiCtrlProductCode1.EditMask = null;
		this.UiCtrlProductCode1.EnableMissedSale = false;
		this.UiCtrlProductCode1.EnableProductCodeSecurity = false;
		this.UiCtrlProductCode1.FilterByLineItemCombo = null;
		this.UiCtrlProductCode1.HSCode = "";
		this.UiCtrlProductCode1.IsLoyaltyClubItem = false;
		this.UiCtrlProductCode1.IsNestedBarcode = false;
		this.UiCtrlProductCode1.IsNewRecord = false;
		this.UiCtrlProductCode1.IsOneLoadLineItem = false;
		this.UiCtrlProductCode1.IsWeightedBarcode = false;
		this.UiCtrlProductCode1.KeepFocus = false;
		this.UiCtrlProductCode1.LastKeyPressed = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.LastSelectedLineItem = null;
		this.UiCtrlProductCode1.LineItemID = 0;
		this.UiCtrlProductCode1.LineItemName = "";
		Candela.uiCtrlProductCode uiCtrlProductCode2 = this.UiCtrlProductCode1;
		location = new System.Drawing.Point(300, 41);
		uiCtrlProductCode2.Location = location;
		this.UiCtrlProductCode1.Name = "UiCtrlProductCode1";
		this.UiCtrlProductCode1.NestedBarcodeID = 0L;
		this.UiCtrlProductCode1.NestedBarcodePackQty = 0.0;
		this.UiCtrlProductCode1.NewMode = false;
		this.UiCtrlProductCode1.NotForDiscount = false;
		this.UiCtrlProductCode1.Price = 0.0;
		this.UiCtrlProductCode1.ProdControl = null;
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
		this.UiCtrlProductCode1.RRP = 0.0;
		this.UiCtrlProductCode1.ScanningMode = Candela.uiCtrlProductCode.BarCodeStyles.StandardBarCode;
		this.UiCtrlProductCode1.SessionQty = 0.0;
		Candela.uiCtrlProductCode uiCtrlProductCode3 = this.UiCtrlProductCode1;
		size = new System.Drawing.Size(153, 20);
		uiCtrlProductCode3.Size = size;
		this.UiCtrlProductCode1.SizeCode = "";
		this.UiCtrlProductCode1.SizeID = 0;
		this.UiCtrlProductCode1.SizeName = "";
		this.UiCtrlProductCode1.SKUHelpKey = System.Windows.Forms.Keys.F1;
		this.UiCtrlProductCode1.SKUHelpKeyWithNestedBarcodes = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.SKUHelpKeyWithPackQty = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.SKUShopWiseHelpKey = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.SKUShopWiseHelpKeyWithQty = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.Stock = 0.0;
		this.UiCtrlProductCode1.SupplierID = "";
		this.UiCtrlProductCode1.TabIndex = 28;
		this.UiCtrlProductCode1.Tag = "IsRequired";
		this.UiCtrlProductCode1.Tax_at_Retail_Price = false;
		this.UiCtrlProductCode1.Unit = "";
		this.UiCtrlProductCode1.UsingForSessions = false;
		this.UiCtrlProductCode1.VAT = 0.0;
		this.UiCtrlProductCode1.VatType = "";
		this.UiCtrlProductCode1.VatValue = 0.0;
		this.UiCtrlProductCode1.WhichKeyPressed = System.Windows.Forms.Keys.None;
		this.chkProductGroup.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.chkProductGroup.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox3 = this.chkProductGroup;
		location = new System.Drawing.Point(1020, 41);
		checkBox3.Location = location;
		this.chkProductGroup.Name = "chkProductGroup";
		System.Windows.Forms.CheckBox checkBox4 = this.chkProductGroup;
		size = new System.Drawing.Size(111, 17);
		checkBox4.Size = size;
		this.chkProductGroup.TabIndex = 14;
		this.chkProductGroup.Text = "Attribute Grouping";
		this.chkProductGroup.UseVisualStyleBackColor = true;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(248, 67);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(890, 362);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 6;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.UiCtrlGridBar1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(248, 10);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(883, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 3;
		this.UiCtrlGridBar1.TabStop = false;
		this.chkShowDetail.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox5 = this.chkShowDetail;
		location = new System.Drawing.Point(459, 43);
		checkBox5.Location = location;
		this.chkShowDetail.Name = "chkShowDetail";
		System.Windows.Forms.CheckBox checkBox6 = this.chkShowDetail;
		size = new System.Drawing.Size(83, 17);
		checkBox6.Size = size;
		this.chkShowDetail.TabIndex = 30;
		this.chkShowDetail.Text = "Show Detail";
		this.chkShowDetail.UseVisualStyleBackColor = true;
		this.grdSearchCriteria.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdSearchCriteria.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdSearchCriteria.EmptyRows = true;
		this.grdSearchCriteria.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdSearchCriteria.GroupByBoxVisible = false;
		this.grdSearchCriteria.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX3 = this.grdSearchCriteria;
		location = new System.Drawing.Point(9, 20);
		gridEX3.Location = location;
		this.grdSearchCriteria.Name = "grdSearchCriteria";
		this.grdSearchCriteria.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX4 = this.grdSearchCriteria;
		size = new System.Drawing.Size(218, 260);
		gridEX4.Size = size;
		this.grdSearchCriteria.TabIndex = 5;
		this.grdSearchCriteria.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdSearchCriteria.Tag = "NotSearchScreen";
		this.grdSearchCriteria.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.cboFilter.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.cboFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cboFilter.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cboFilter;
		location = new System.Drawing.Point(893, 39);
		comboBox.Location = location;
		this.cboFilter.Name = "cboFilter";
		System.Windows.Forms.ComboBox comboBox2 = this.cboFilter;
		size = new System.Drawing.Size(121, 21);
		comboBox2.Size = size;
		this.cboFilter.TabIndex = 29;
		this.grpBoxViewOptions.Controls.Add(this.optBoth);
		this.grpBoxViewOptions.Controls.Add(this.optCost);
		this.grpBoxViewOptions.Controls.Add(this.optRetail);
		this.grpBoxViewOptions.Controls.Add(this.optNone);
		System.Windows.Forms.GroupBox groupBox5 = this.grpBoxViewOptions;
		location = new System.Drawing.Point(9, 286);
		groupBox5.Location = location;
		this.grpBoxViewOptions.Name = "grpBoxViewOptions";
		System.Windows.Forms.GroupBox groupBox6 = this.grpBoxViewOptions;
		size = new System.Drawing.Size(219, 122);
		groupBox6.Size = size;
		this.grpBoxViewOptions.TabIndex = 6;
		this.grpBoxViewOptions.TabStop = false;
		this.grpBoxViewOptions.Text = "View Price Options";
		this.optBoth.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton = this.optBoth;
		location = new System.Drawing.Point(12, 88);
		radioButton.Location = location;
		this.optBoth.Name = "optBoth";
		System.Windows.Forms.RadioButton radioButton2 = this.optBoth;
		size = new System.Drawing.Size(47, 17);
		radioButton2.Size = size;
		this.optBoth.TabIndex = 3;
		this.optBoth.TabStop = true;
		this.optBoth.Text = "Both";
		this.optBoth.UseVisualStyleBackColor = true;
		this.optCost.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton3 = this.optCost;
		location = new System.Drawing.Point(12, 65);
		radioButton3.Location = location;
		this.optCost.Name = "optCost";
		System.Windows.Forms.RadioButton radioButton4 = this.optCost;
		size = new System.Drawing.Size(46, 17);
		radioButton4.Size = size;
		this.optCost.TabIndex = 2;
		this.optCost.TabStop = true;
		this.optCost.Text = "Cost";
		this.optCost.UseVisualStyleBackColor = true;
		this.optRetail.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton5 = this.optRetail;
		location = new System.Drawing.Point(12, 42);
		radioButton5.Location = location;
		this.optRetail.Name = "optRetail";
		System.Windows.Forms.RadioButton radioButton6 = this.optRetail;
		size = new System.Drawing.Size(52, 17);
		radioButton6.Size = size;
		this.optRetail.TabIndex = 1;
		this.optRetail.TabStop = true;
		this.optRetail.Text = "Retail";
		this.optRetail.UseVisualStyleBackColor = true;
		this.optNone.AutoSize = true;
		this.optNone.Checked = true;
		System.Windows.Forms.RadioButton radioButton7 = this.optNone;
		location = new System.Drawing.Point(12, 20);
		radioButton7.Location = location;
		this.optNone.Name = "optNone";
		System.Windows.Forms.RadioButton radioButton8 = this.optNone;
		size = new System.Drawing.Size(51, 17);
		radioButton8.Size = size;
		this.optNone.TabIndex = 0;
		this.optNone.TabStop = true;
		this.optNone.Text = "None";
		this.optNone.UseVisualStyleBackColor = true;
		this.grpBoxOtherOptions.Controls.Add(this.optAll);
		this.grpBoxOtherOptions.Controls.Add(this.optOther);
		this.grpBoxOtherOptions.Controls.Add(this.optPhysicalAuditItems);
		System.Windows.Forms.GroupBox groupBox7 = this.grpBoxOtherOptions;
		location = new System.Drawing.Point(9, 413);
		groupBox7.Location = location;
		this.grpBoxOtherOptions.Name = "grpBoxOtherOptions";
		System.Windows.Forms.GroupBox groupBox8 = this.grpBoxOtherOptions;
		size = new System.Drawing.Size(218, 88);
		groupBox8.Size = size;
		this.grpBoxOtherOptions.TabIndex = 7;
		this.grpBoxOtherOptions.TabStop = false;
		this.grpBoxOtherOptions.Text = "Item View Options";
		this.optAll.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton9 = this.optAll;
		location = new System.Drawing.Point(12, 42);
		radioButton9.Location = location;
		this.optAll.Name = "optAll";
		System.Windows.Forms.RadioButton radioButton10 = this.optAll;
		size = new System.Drawing.Size(36, 17);
		radioButton10.Size = size;
		this.optAll.TabIndex = 3;
		this.optAll.TabStop = true;
		this.optAll.Text = "All";
		this.optAll.UseVisualStyleBackColor = true;
		this.optOther.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton11 = this.optOther;
		location = new System.Drawing.Point(12, 65);
		radioButton11.Location = location;
		this.optOther.Name = "optOther";
		System.Windows.Forms.RadioButton radioButton12 = this.optOther;
		size = new System.Drawing.Size(51, 17);
		radioButton12.Size = size;
		this.optOther.TabIndex = 2;
		this.optOther.TabStop = true;
		this.optOther.Text = "Other";
		this.optOther.UseVisualStyleBackColor = true;
		this.optPhysicalAuditItems.AutoSize = true;
		this.optPhysicalAuditItems.Checked = true;
		System.Windows.Forms.RadioButton radioButton13 = this.optPhysicalAuditItems;
		location = new System.Drawing.Point(12, 19);
		radioButton13.Location = location;
		this.optPhysicalAuditItems.Name = "optPhysicalAuditItems";
		System.Windows.Forms.RadioButton radioButton14 = this.optPhysicalAuditItems;
		size = new System.Drawing.Size(119, 17);
		radioButton14.Size = size;
		this.optPhysicalAuditItems.TabIndex = 1;
		this.optPhysicalAuditItems.TabStop = true;
		this.optPhysicalAuditItems.Text = "Physical Audit Items";
		this.optPhysicalAuditItems.UseVisualStyleBackColor = true;
		this.Panel1.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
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
		location = new System.Drawing.Point(0, 688);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		size = new System.Drawing.Size(1171, 52);
		panel3.Size = size;
		this.Panel1.TabIndex = 5;
		this.btnExit.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button = this.btnExit;
		location = new System.Drawing.Point(1106, 0);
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
		this.btnCancel.Anchor = System.Windows.Forms.AnchorStyles.Top;
		System.Windows.Forms.Button button5 = this.btnCancel;
		location = new System.Drawing.Point(635, 0);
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
		this.btnDelete.Anchor = System.Windows.Forms.AnchorStyles.Top;
		System.Windows.Forms.Button button9 = this.btnDelete;
		location = new System.Drawing.Point(581, 0);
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
		this.btnUpdate.Anchor = System.Windows.Forms.AnchorStyles.Top;
		System.Windows.Forms.Button button13 = this.btnUpdate;
		location = new System.Drawing.Point(527, 0);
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
		this.btnSave.Anchor = System.Windows.Forms.AnchorStyles.Top;
		System.Windows.Forms.Button button17 = this.btnSave;
		location = new System.Drawing.Point(473, 0);
		button17.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button18 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button18.Size = size;
		this.btnSave.TabIndex = 5;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		this.btnNew.Anchor = System.Windows.Forms.AnchorStyles.Top;
		System.Windows.Forms.Button button19 = this.btnNew;
		location = new System.Drawing.Point(419, 0);
		button19.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button20 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button20.Size = size;
		this.btnNew.TabIndex = 4;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		size = new System.Drawing.Size(1169, 744);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabCity);
		this.KeyPreview = true;
		this.Name = "frmPhysicalAuditSearch";
		this.ShowInTaskbar = false;
		this.Text = "Physical Audit Search";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.TabCity.ResumeLayout(false);
		this.TabPgCity.ResumeLayout(false);
		this.GroupBox1.ResumeLayout(false);
		this.grpBoxSearchCriteria.ResumeLayout(false);
		this.grpBoxSearchCriteria.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		((System.ComponentModel.ISupportInitialize)this.grdSearchCriteria).EndInit();
		this.grpBoxViewOptions.ResumeLayout(false);
		this.grpBoxViewOptions.PerformLayout();
		this.grpBoxOtherOptions.ResumeLayout(false);
		this.grpBoxOtherOptions.PerformLayout();
		this.Panel1.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		checked
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "Search Criteria", TextCompare: false) == 0)
			{
				grdSearchCriteria.RootTable.Columns[0].FormatString = "";
				grdSearchCriteria.RootTable.Columns[0].Visible = false;
				ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdSearchCriteria", grdSearchCriteria);
			}
			else
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "Search Results", TextCompare: false) != 0 || grdAllRecords.RootTable == null)
				{
					return;
				}
				grdAllRecords.RootTable.Columns[0].FormatString = "";
				grdAllRecords.RootTable.Columns[0].Visible = false;
				grdAllRecords.RootTable.Columns[1].FormatString = "";
				grdAllRecords.RootTable.Columns[1].Visible = false;
				grdAllRecords.RootTable.Columns[19].FormatString = "";
				grdAllRecords.RootTable.Columns[19].Visible = true;
				grdAllRecords.RootTable.Columns[18].FormatString = "";
				grdAllRecords.RootTable.Columns[18].Visible = false;
				grdAllRecords.RootTable.Columns[3].Width = 300;
				grdAllRecords.RootTable.Columns[6].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[6].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[8].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[8].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[9].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[9].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[10].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[10].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[11].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[11].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[12].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[12].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[13].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[13].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[14].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[14].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[15].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[15].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[7].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[7].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[6].HeaderAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[8].HeaderAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[9].HeaderAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[10].HeaderAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[11].HeaderAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[12].HeaderAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[13].HeaderAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[14].HeaderAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[15].HeaderAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[6].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[8].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[9].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[10].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[11].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[12].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[13].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[14].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[15].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[6].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[8].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[9].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[10].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[11].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[12].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[13].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[14].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[15].AggregateFunction = AggregateFunction.Sum;
				if (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 3)
				{
					if (Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("isShowSystemInv")))
					{
						grdAllRecords.RootTable.Columns[6].Visible = true;
						grdAllRecords.RootTable.Columns[13].Visible = true;
					}
					else
					{
						grdAllRecords.RootTable.Columns[6].Visible = false;
						grdAllRecords.RootTable.Columns[13].Visible = false;
					}
				}
				else
				{
					grdAllRecords.RootTable.Columns[6].Visible = true;
				}
				grdAllRecords.RootTable.Columns[16].Visible = false;
				if (Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("product_code_only")))
				{
					grdAllRecords.RootTable.Columns[4].Visible = false;
					grdAllRecords.RootTable.Columns[5].Visible = false;
				}
				ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdAllRecords", grdAllRecords);
				int num = grdAllRecords.RootTable.Columns.Count - 1;
				int num2 = 21;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					grdAllRecords.RootTable.Columns[num2].Visible = false;
					num2++;
				}
				if ((chkProductGroup.Checked && grdAllRecords.RowCount > 0) ? true : false)
				{
					if (Strings.Len(ModUtlVariables.gstrSelectedAttribute) > 0)
					{
						grdAllRecords.RootTable.Groups.Clear();
						string[] array = ModUtlVariables.gstrSelectedAttribute.Split(',');
						int num5 = array.Length - 1;
						int num6 = 0;
						while (true)
						{
							int num7 = num6;
							int num4 = num5;
							if (num7 <= num4)
							{
								GridEXGroup gridEXGroup = new GridEXGroup(grdAllRecords.RootTable.Columns[array[num6].ToString()]);
								gridEXGroup.GroupPrefix = string.Empty;
								grdAllRecords.RootTable.Groups.Add(gridEXGroup);
								grdAllRecords.RootTable.Columns[array[num6].ToString()].HideWhenGrouped = InheritableBoolean.True;
								num6++;
								continue;
							}
							break;
						}
					}
					else
					{
						grdAllRecords.RootTable.Groups.Clear();
					}
				}
				if (!ModUtlVariables.gObjUserInfo.IsCostUser)
				{
					grdAllRecords.RootTable.Columns[9].Visible = false;
					grdAllRecords.RootTable.Columns[12].Visible = false;
					grdAllRecords.RootTable.Columns[15].Visible = false;
				}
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
			btnNew.Enabled = false;
			btnSave.Enabled = false;
			btnUpdate.Enabled = false;
			btnDelete.Enabled = false;
			btnCancel.Enabled = false;
			SetNavigationButtons(global::Utility.Utility.EnumDataMode.Disabled);
			grdAllRecords.Enabled = true;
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
		cboFilter.Items.Add(ModUtlVariables.gstrComboZeroIndexString);
		cboFilter.Items.Add("Delete Empty Rows");
		cboFilter.Items.Add("Show Difference Only");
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
		try
		{
			DataTable dataTable = new DataTable();
			dataTable = new PhysicalAuditSearchDAL().FillSearchCriteria(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
			grdSearchCriteria.DataSource = dataTable;
			grdSearchCriteria.RetrieveStructure();
			grdSearchCriteria_SelectionChanged(grdSearchCriteria, null);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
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
		bool result = default(bool);
		return result;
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
		chkShowDetail.Checked = Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("Product_Detail"));
		chkShowDiscountedPrice.Visible = false;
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

	private void frmPhysicalAuditSearch_Resize(object sender, EventArgs e)
	{
	}

	private void frmPhysicalAuditSearch_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(global::Utility.Utility.EnumProjectForms.frmPhysicalAudit.ToString());
			dtMain = new DataTable();
			GetAllRecords();
			ReSetControls();
			FillCombos();
			ApplyGridSettings("Search Criteria");
			SetConfigurationBaseSetting();
			chkShowDetail_CheckedChanged(chkShowDetail, null);
			cboFilter.SelectedIndex = 0;
			grdSearchCriteria.SelectionChanged += grdSearchCriteria_SelectionChanged;
			grdAllRecords.SelectionChanged += grdAllRecords_SelectionChanged;
			ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
			UiCtrlProductCode1.txtProductCode.Mask = ModUtlGlobalFunctions.GetProductCodeMask();
			if (!ModUtlVariables.gObjUserInfo.IsCostUser)
			{
				optCost.Visible = false;
				optCost.Checked = false;
				optBoth.Visible = false;
				optBoth.Checked = false;
			}
			ModUtlVariables.gstrSelectedAttribute = "";
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void grdSearchCriteria_SelectionChanged(object sender, EventArgs e)
	{
		string strProductStatus = "";
		ModUtlVariables.gstrSelectedAttribute = "";
		try
		{
			if (grdSearchCriteria.RowCount == 0)
			{
				ReSetControls();
				return;
			}
			if (grdSearchCriteria.GetRow().RowType == RowType.TotalRow)
			{
				grdSearchCriteria.Row = checked(grdSearchCriteria.Row - 1);
				return;
			}
			if (optPhysicalAuditItems.Checked)
			{
				strProductStatus = "Physical Audit Items";
			}
			else if (optOther.Checked)
			{
				strProductStatus = "Other";
			}
			DataTable dataTable = new DataTable("SearchResults");
			dataTable.TableName = "SearchResults";
			PhysicalInventoryChecks physicalInventoryChecks = new PhysicalInventoryChecks();
			physicalInventoryChecks.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
			physicalInventoryChecks.PCheckID = Conversions.ToInteger(grdSearchCriteria.GetRow().Cells[0].Value);
			Cursor = Cursors.WaitCursor;
			dataTable = new PhysicalAuditSearchDAL().DisplaySearch(physicalInventoryChecks, strProductStatus);
			grdAllRecords.DataSource = dataTable;
			grdAllRecords.RetrieveStructure();
			ApplyGridSettings("Search Results");
			physicalInventoryChecks = null;
			dtMain = dataTable;
			UiCtrlGridBar1.txtGridTitle.Text = Strings.Format(RuntimeHelpers.GetObjectValue(grdSearchCriteria.GetValue(1)), "dd/MMM/yyyy") + " - " + grdSearchCriteria.GetValue(2).ToString();
			chkShowDiscountedPrice.Checked = false;
			optNone.Checked = true;
			optNone_Click(optNone, null);
			chkShowDetail_CheckedChanged(chkShowDetail, null);
			ModUtlVariables.gstrSelectedAttribute = "";
			if (cboFilter.Items.Count > 0)
			{
				cboFilter.SelectedIndex = 0;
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

	private void grdAllRecords_SelectionChanged(object sender, EventArgs e)
	{
		try
		{
			if (grdAllRecords.RowCount == 0)
			{
				ReSetControls();
			}
			else if (grdAllRecords.GetRow().RowType == RowType.TotalRow)
			{
				grdAllRecords.Row = checked(grdAllRecords.Row - 1);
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
			mobjModel = null;
		}
	}

	private void frmPhysicalAuditSearch_KeyDown(object sender, KeyEventArgs e)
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
			else if (!(e.Control & (e.KeyCode == Keys.E)) && (e.Control & (e.KeyCode == Keys.X)) && btnExit.Enabled)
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

	private void optNone_Click(object sender, EventArgs e)
	{
		try
		{
			RadioButton radioButton = (RadioButton)sender;
			switch (radioButton.Name)
			{
			case "optNone":
				chkShowDiscountedPrice.Visible = false;
				if (grdAllRecords.RecordCount == 0)
				{
					return;
				}
				grdAllRecords.RootTable.Columns[8].Visible = false;
				grdAllRecords.RootTable.Columns[9].Visible = false;
				grdAllRecords.RootTable.Columns[11].Visible = false;
				grdAllRecords.RootTable.Columns[12].Visible = false;
				grdAllRecords.RootTable.Columns[14].Visible = false;
				grdAllRecords.RootTable.Columns[15].Visible = false;
				break;
			case "optRetail":
				if (grdAllRecords.RecordCount == 0)
				{
					return;
				}
				chkShowDiscountedPrice.Visible = true;
				if (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 3)
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("isShowSystemInv").ToUpper(), "TRUE", TextCompare: false) == 0)
					{
						grdAllRecords.RootTable.Columns[14].Visible = true;
						grdAllRecords.RootTable.Columns[8].Visible = true;
					}
					else
					{
						grdAllRecords.RootTable.Columns[14].Visible = false;
						grdAllRecords.RootTable.Columns[8].Visible = false;
					}
				}
				else
				{
					grdAllRecords.RootTable.Columns[14].Visible = true;
					grdAllRecords.RootTable.Columns[8].Visible = true;
				}
				grdAllRecords.RootTable.Columns[11].Visible = true;
				grdAllRecords.RootTable.Columns[12].Visible = false;
				grdAllRecords.RootTable.Columns[15].Visible = false;
				grdAllRecords.RootTable.Columns[9].Visible = false;
				break;
			case "optCost":
				chkShowDiscountedPrice.Visible = false;
				if (grdAllRecords.RecordCount == 0)
				{
					return;
				}
				if (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 3)
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("isShowSystemInv").ToUpper(), "TRUE", TextCompare: false) == 0)
					{
						grdAllRecords.RootTable.Columns[15].Visible = true;
						grdAllRecords.RootTable.Columns[9].Visible = true;
					}
					else
					{
						grdAllRecords.RootTable.Columns[15].Visible = false;
						grdAllRecords.RootTable.Columns[9].Visible = false;
					}
				}
				else
				{
					grdAllRecords.RootTable.Columns[15].Visible = true;
					grdAllRecords.RootTable.Columns[9].Visible = true;
				}
				grdAllRecords.RootTable.Columns[14].Visible = false;
				grdAllRecords.RootTable.Columns[11].Visible = false;
				grdAllRecords.RootTable.Columns[8].Visible = false;
				grdAllRecords.RootTable.Columns[12].Visible = true;
				break;
			case "optBoth":
				if (grdAllRecords.RecordCount == 0)
				{
					return;
				}
				chkShowDiscountedPrice.Visible = true;
				if (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 3)
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("isShowSystemInv").ToUpper(), "TRUE", TextCompare: false) == 0)
					{
						grdAllRecords.RootTable.Columns[14].Visible = true;
						grdAllRecords.RootTable.Columns[8].Visible = true;
						grdAllRecords.RootTable.Columns[15].Visible = true;
						grdAllRecords.RootTable.Columns[9].Visible = true;
					}
					else
					{
						grdAllRecords.RootTable.Columns[14].Visible = false;
						grdAllRecords.RootTable.Columns[8].Visible = false;
						grdAllRecords.RootTable.Columns[15].Visible = false;
						grdAllRecords.RootTable.Columns[9].Visible = false;
					}
				}
				else
				{
					grdAllRecords.RootTable.Columns[14].Visible = true;
					grdAllRecords.RootTable.Columns[8].Visible = true;
					grdAllRecords.RootTable.Columns[15].Visible = true;
					grdAllRecords.RootTable.Columns[9].Visible = true;
				}
				grdAllRecords.RootTable.Columns[11].Visible = true;
				grdAllRecords.RootTable.Columns[12].Visible = true;
				break;
			case "optPhysicalAuditItems":
			{
				PhysicalInventoryChecks physicalInventoryChecks3 = new PhysicalInventoryChecks();
				physicalInventoryChecks3.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
				if (grdSearchCriteria.RowCount > 0)
				{
					physicalInventoryChecks3.PCheckID = Conversions.ToInteger(grdSearchCriteria.GetRow().Cells[0].Value);
				}
				DataTable dataTable3 = new DataTable();
				physicalInventoryChecks3.CheckDate = Conversions.ToDate(grdSearchCriteria.GetRow().Cells[1].Value);
				dataTable3 = (chkShowDiscountedPrice.Checked ? new PhysicalAuditSearchDAL().DisplaySearchDiscountedPrice(physicalInventoryChecks3, "Physical Audit Items") : new PhysicalAuditSearchDAL().DisplaySearch(physicalInventoryChecks3, "Physical Audit Items"));
				if (Strings.Len(ModUtlVariables.gstrSelectedAttribute) > 0)
				{
					dataTable3 = ModUtlGlobalFunctions.MergeProductAttribute(dataTable3, "Product_Item_ID", ModUtlVariables.gstrSelectedAttribute);
				}
				grdAllRecords.DataSource = dataTable3;
				grdAllRecords.RetrieveStructure();
				ApplyGridSettings("Search Results");
				physicalInventoryChecks3 = null;
				if (optNone.Checked)
				{
					optNone_Click(optNone, null);
				}
				if (optRetail.Checked)
				{
					optNone_Click(optRetail, null);
				}
				if (optCost.Checked)
				{
					optNone_Click(optCost, null);
				}
				if (optBoth.Checked)
				{
					optNone_Click(optBoth, null);
				}
				break;
			}
			case "optOther":
			{
				PhysicalInventoryChecks physicalInventoryChecks2 = new PhysicalInventoryChecks();
				physicalInventoryChecks2.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
				if (grdSearchCriteria.RowCount > 0)
				{
					physicalInventoryChecks2.PCheckID = Conversions.ToInteger(grdSearchCriteria.GetRow().Cells[0].Value);
				}
				DataTable dataTable2 = new DataTable();
				physicalInventoryChecks2.CheckDate = Conversions.ToDate(grdSearchCriteria.GetRow().Cells[1].Value);
				dataTable2 = (chkShowDiscountedPrice.Checked ? new PhysicalAuditSearchDAL().DisplaySearchDiscountedPrice(physicalInventoryChecks2, "Other") : new PhysicalAuditSearchDAL().DisplaySearch(physicalInventoryChecks2, "Other"));
				if (Strings.Len(ModUtlVariables.gstrSelectedAttribute) > 0)
				{
					dataTable2 = ModUtlGlobalFunctions.MergeProductAttribute(dataTable2, "Product_Item_ID", ModUtlVariables.gstrSelectedAttribute);
				}
				if (dataTable2.Rows.Count != 0)
				{
					grdAllRecords.DataSource = dataTable2;
					grdAllRecords.RetrieveStructure();
					ApplyGridSettings("Search Results");
				}
				physicalInventoryChecks2 = null;
				chkShowDetail_CheckedChanged(chkShowDetail, null);
				if (optNone.Checked)
				{
					optNone_Click(optNone, null);
					return;
				}
				if (optRetail.Checked)
				{
					optNone_Click(optRetail, null);
					return;
				}
				if (optCost.Checked)
				{
					optNone_Click(optCost, null);
					return;
				}
				if (optBoth.Checked)
				{
					optNone_Click(optBoth, null);
					return;
				}
				break;
			}
			case "optAll":
			{
				PhysicalInventoryChecks physicalInventoryChecks = new PhysicalInventoryChecks();
				physicalInventoryChecks.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
				if (grdSearchCriteria.RowCount > 0)
				{
					physicalInventoryChecks.PCheckID = Conversions.ToInteger(grdSearchCriteria.GetRow().Cells[0].Value);
				}
				DataTable dataTable = new DataTable();
				physicalInventoryChecks.CheckDate = Conversions.ToDate(grdSearchCriteria.GetRow().Cells[1].Value);
				dataTable = (chkShowDiscountedPrice.Checked ? new PhysicalAuditSearchDAL().DisplaySearchDiscountedPrice(physicalInventoryChecks, "") : new PhysicalAuditSearchDAL().DisplaySearch(physicalInventoryChecks, ""));
				if (Strings.Len(ModUtlVariables.gstrSelectedAttribute) > 0)
				{
					dataTable = ModUtlGlobalFunctions.MergeProductAttribute(dataTable, "Product_Item_ID", ModUtlVariables.gstrSelectedAttribute);
				}
				if (dataTable.Rows.Count != 0)
				{
					grdAllRecords.DataSource = dataTable;
					grdAllRecords.RetrieveStructure();
					ApplyGridSettings("Search Results");
				}
				physicalInventoryChecks = null;
				if (optNone.Checked)
				{
					optNone_Click(optNone, null);
					return;
				}
				if (optRetail.Checked)
				{
					optNone_Click(optRetail, null);
					return;
				}
				if (optCost.Checked)
				{
					optNone_Click(optCost, null);
					return;
				}
				if (optBoth.Checked)
				{
					optNone_Click(optBoth, null);
					return;
				}
				break;
			}
			}
			chkShowDetail_CheckedChanged(chkShowDetail, null);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void chkShowDetail_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (grdAllRecords.RecordCount != 0)
			{
				grdAllRecords.RootTable.Columns[3].Visible = chkShowDetail.Checked;
				if (!Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("product_code_only")))
				{
					grdAllRecords.RootTable.Columns[4].Visible = chkShowDetail.Checked;
					grdAllRecords.RootTable.Columns[5].Visible = chkShowDetail.Checked;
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

	private void cboFilter_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (dtMain.Rows.Count != 0)
		{
			DataTable dataTable = new DataTable("SearchResults");
			dataTable = dtMain.Copy();
			DataView dataView = ((cboFilter.SelectedIndex == 1) ? global::Utility.Utility.GetFilterDataFromDataTable(dataTable, "[System Qty] <> 0 or [Physical Qty] <> 0") : ((cboFilter.SelectedIndex != 2) ? global::Utility.Utility.GetFilterDataFromDataTable(dataTable, " ") : global::Utility.Utility.GetFilterDataFromDataTable(dataTable, "Diff <> 0")));
			grdAllRecords.DataSource = dataView.ToTable();
			grdAllRecords.Refetch();
			grdAllRecords.RetrieveStructure();
			ApplyGridSettings("Search Results");
			optNone.Checked = true;
			optNone_Click(optNone, null);
		}
	}

	private void UiCtrlProductCode1_GetProduct(uiCtrlProductCode sender)
	{
		try
		{
			GridEXRow[] rows = grdAllRecords.GetRows();
			foreach (GridEXRow gridEXRow in rows)
			{
				if (!UiCtrlProductCode1.ProductCode.Contains("-"))
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(gridEXRow.Cells[2].Value, UiCtrlProductCode1.ProductCode + "-999-999", TextCompare: false))
					{
						grdAllRecords.Row = gridEXRow.RowIndex;
						return;
					}
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(gridEXRow.Cells[2].Value, UiCtrlProductCode1.ProductCode, TextCompare: false))
				{
					grdAllRecords.Row = gridEXRow.RowIndex;
					return;
				}
			}
			ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgProductNotFound"));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void chkProductGroup_Click(object sender, EventArgs e)
	{
		try
		{
			if ((chkProductGroup.Checked && grdAllRecords.RowCount > 0) ? true : false)
			{
				frmAttributeSelection frmAttributeSelection2 = new frmAttributeSelection();
				frmAttributeSelection2.ShowInTaskbar = false;
				ModUtlGlobalFunctions.ApplyStyleSheet(frmAttributeSelection2, Name);
				frmAttributeSelection2.ShowDialog();
				DataTable dataTable = (DataTable)grdAllRecords.DataSource;
				if (grdAllRecords.RowCount > 0 && Strings.Len(ModUtlVariables.gstrSelectedAttribute) > 0)
				{
					dataTable = ModUtlGlobalFunctions.MergeProductAttribute(dataTable, "Product_Item_ID", ModUtlVariables.gstrSelectedAttribute);
				}
				grdAllRecords.DataSource = dataTable;
				grdAllRecords.RetrieveStructure();
			}
			else
			{
				ModUtlVariables.gstrSelectedAttribute = "";
			}
			if (optNone.Checked)
			{
				optNone_Click(optNone, null);
			}
			if (optRetail.Checked)
			{
				optNone_Click(optRetail, null);
			}
			if (optCost.Checked)
			{
				optNone_Click(optCost, null);
			}
			if (optBoth.Checked)
			{
				optNone_Click(optBoth, null);
			}
			ApplyGridSettings("Search Results");
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void chkShowDiscountedPrice_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (grdAllRecords.RecordCount == 0)
			{
				return;
			}
			if (optNone.Checked | optCost.Checked)
			{
				if (chkShowDiscountedPrice.Checked)
				{
					ModUtlGlobalFunctions.ShowInformationMessage("Please select price option to view the discounted price (either 'Retail' or 'Both'). Currently no price option is selected");
					chkShowDiscountedPrice.Checked = false;
				}
				return;
			}
			PhysicalInventoryChecks physicalInventoryChecks = new PhysicalInventoryChecks();
			physicalInventoryChecks.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
			physicalInventoryChecks.PCheckID = Conversions.ToInteger(grdSearchCriteria.GetRow().Cells[0].Value);
			string strProductStatus = "";
			Cursor = Cursors.WaitCursor;
			if (optPhysicalAuditItems.Checked)
			{
				strProductStatus = "Physical Audit Items";
			}
			else if (optOther.Checked)
			{
				strProductStatus = "Other";
			}
			DataTable dataTable = new DataTable("SearchResults");
			dataTable.TableName = "SearchResults";
			physicalInventoryChecks.CheckDate = Conversions.ToDate(grdSearchCriteria.GetRow().Cells[1].Value);
			dataTable = (chkShowDiscountedPrice.Checked ? new PhysicalAuditSearchDAL().DisplaySearchDiscountedPrice(physicalInventoryChecks, strProductStatus) : new PhysicalAuditSearchDAL().DisplaySearch(physicalInventoryChecks, strProductStatus));
			grdAllRecords.DataSource = dataTable;
			grdAllRecords.RetrieveStructure();
			ApplyGridSettings("Search Results");
			if (optRetail.Checked)
			{
				optNone_Click(optRetail, null);
			}
			if (optBoth.Checked)
			{
				optNone_Click(optBoth, null);
			}
			chkShowDetail_CheckedChanged(chkShowDetail, null);
			physicalInventoryChecks = null;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
		finally
		{
			Cursor = Cursors.Arrow;
		}
	}
}
