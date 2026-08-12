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
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmRegionWiseDefltSupp : Form, IGeneral
{
	private enum EnumAllRecords
	{
		ProductID,
		PrdCode,
		PrdName,
		Delete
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

	[AccessedThroughProperty("TabCity")]
	private TabControl _TabCity;

	[AccessedThroughProperty("TabPgCity")]
	private TabPage _TabPgCity;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("GroupBox5")]
	private GroupBox _GroupBox5;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("cboSupplier")]
	private ComboBox _cboSupplier;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("cboRegion")]
	private ComboBox _cboRegion;

	[AccessedThroughProperty("uiCtrlProductCode")]
	private uiCtrlProductCode _uiCtrlProductCode;

	[AccessedThroughProperty("chkHoldProduct")]
	private CheckBox _chkHoldProduct;

	[AccessedThroughProperty("btnCriteriaLoader")]
	private Button _btnCriteriaLoader;

	[AccessedThroughProperty("grpSearchLoader")]
	private GroupBox _grpSearchLoader;

	[AccessedThroughProperty("btnCancelSearch")]
	private Button _btnCancelSearch;

	[AccessedThroughProperty("btnExecute")]
	private Button _btnExecute;

	[AccessedThroughProperty("UiCtrlReportCriteria1")]
	private uiCtrlReportCriteria _UiCtrlReportCriteria1;

	[AccessedThroughProperty("chkOverwriteDefaultSupplier")]
	private CheckBox _chkOverwriteDefaultSupplier;

	private NameValueCollection mobjControlList;

	private DataTable dtProductHelp;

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
			EventHandler value2 = btnExit_Click;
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
			_btnCancel = value;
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
			_btnDelete = value;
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
			_btnUpdate = value;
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
			ColumnActionEventHandler value2 = grdAllRecords_ColumnButtonClick;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.ColumnButtonClick -= value2;
			}
			_grdAllRecords = value;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.ColumnButtonClick += value2;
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

	internal virtual GroupBox GroupBox5
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox5 = value;
		}
	}

	internal virtual GroupBox GroupBox4
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox4 = value;
		}
	}

	internal virtual ComboBox cboSupplier
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboSupplier;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cboSupplier_SelectedIndexChanged;
			if (_cboSupplier != null)
			{
				_cboSupplier.SelectedIndexChanged -= value2;
			}
			_cboSupplier = value;
			if (_cboSupplier != null)
			{
				_cboSupplier.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual GroupBox GroupBox3
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox3 = value;
		}
	}

	internal virtual ComboBox cboRegion
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboRegion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cboRegion_SelectedIndexChanged;
			if (_cboRegion != null)
			{
				_cboRegion.SelectedIndexChanged -= value2;
			}
			_cboRegion = value;
			if (_cboRegion != null)
			{
				_cboRegion.SelectedIndexChanged += value2;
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
			uiCtrlProductCode.Product obj = uiCtrlProductCode_GetProduct;
			if (_uiCtrlProductCode != null)
			{
				_uiCtrlProductCode.GetProduct -= obj;
			}
			_uiCtrlProductCode = value;
			if (_uiCtrlProductCode != null)
			{
				_uiCtrlProductCode.GetProduct += obj;
			}
		}
	}

	internal virtual CheckBox chkHoldProduct
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkHoldProduct;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkHoldProduct_CheckedChanged;
			if (_chkHoldProduct != null)
			{
				_chkHoldProduct.CheckedChanged -= value2;
			}
			_chkHoldProduct = value;
			if (_chkHoldProduct != null)
			{
				_chkHoldProduct.CheckedChanged += value2;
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

	internal virtual CheckBox chkOverwriteDefaultSupplier
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkOverwriteDefaultSupplier;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkOverwriteDefaultSupplier = value;
		}
	}

	public frmRegionWiseDefltSupp()
	{
		base.KeyDown += frmRegionWiseDefltSupp_KeyDown;
		base.Load += frmRegionWiseDefltSupp_Load;
		__ENCAddToList(this);
		dtProductHelp = new DataTable();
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.frmRegionWiseDefltSupp));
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
		this.TabCity = new System.Windows.Forms.TabControl();
		this.TabPgCity = new System.Windows.Forms.TabPage();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.grpSearchLoader = new System.Windows.Forms.GroupBox();
		this.btnCancelSearch = new System.Windows.Forms.Button();
		this.btnExecute = new System.Windows.Forms.Button();
		this.UiCtrlReportCriteria1 = new Candela.uiCtrlReportCriteria();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.btnCriteriaLoader = new System.Windows.Forms.Button();
		this.chkHoldProduct = new System.Windows.Forms.CheckBox();
		this.GroupBox5 = new System.Windows.Forms.GroupBox();
		this.uiCtrlProductCode = new Candela.uiCtrlProductCode();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.cboSupplier = new System.Windows.Forms.ComboBox();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.cboRegion = new System.Windows.Forms.ComboBox();
		this.chkOverwriteDefaultSupplier = new System.Windows.Forms.CheckBox();
		this.Panel1.SuspendLayout();
		this.TabCity.SuspendLayout();
		this.TabPgCity.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		this.grpSearchLoader.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.GroupBox1.SuspendLayout();
		this.GroupBox5.SuspendLayout();
		this.GroupBox4.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.SuspendLayout();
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
		this.Panel1.Dock = System.Windows.Forms.DockStyle.Bottom;
		System.Windows.Forms.Panel panel = this.Panel1;
		System.Drawing.Point location = new System.Drawing.Point(0, 683);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		System.Drawing.Size size = new System.Drawing.Size(1028, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 6;
		this.btnExit.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button = this.btnExit;
		location = new System.Drawing.Point(969, 0);
		button.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button2 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button2.Size = size;
		this.btnExit.TabIndex = 9;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		this.btnFirst.Enabled = false;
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
		this.btnCancel.Enabled = false;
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
		this.btnPrevious.Enabled = false;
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
		this.btnDelete.Enabled = false;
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
		this.btnNext.Enabled = false;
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
		this.btnUpdate.Enabled = false;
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
		this.btnLast.Enabled = false;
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
		this.TabCity.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.TabCity.Controls.Add(this.TabPgCity);
		System.Windows.Forms.TabControl tabCity = this.TabCity;
		location = new System.Drawing.Point(1, 2);
		tabCity.Location = location;
		System.Windows.Forms.TabControl tabCity2 = this.TabCity;
		margin = new System.Windows.Forms.Padding(0);
		tabCity2.Margin = margin;
		this.TabCity.Name = "TabCity";
		System.Windows.Forms.TabControl tabCity3 = this.TabCity;
		location = new System.Drawing.Point(0, 0);
		tabCity3.Padding = location;
		this.TabCity.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabCity4 = this.TabCity;
		size = new System.Drawing.Size(1028, 679);
		tabCity4.Size = size;
		this.TabCity.TabIndex = 5;
		this.TabPgCity.Controls.Add(this.GroupBox2);
		this.TabPgCity.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPgCity = this.TabPgCity;
		location = new System.Drawing.Point(4, 22);
		tabPgCity.Location = location;
		System.Windows.Forms.TabPage tabPgCity2 = this.TabPgCity;
		margin = new System.Windows.Forms.Padding(0);
		tabPgCity2.Margin = margin;
		this.TabPgCity.Name = "TabPgCity";
		System.Windows.Forms.TabPage tabPgCity3 = this.TabPgCity;
		size = new System.Drawing.Size(1020, 653);
		tabPgCity3.Size = size;
		this.TabPgCity.TabIndex = 0;
		this.TabPgCity.Text = "Region Wise Default Supplier";
		this.TabPgCity.UseVisualStyleBackColor = true;
		this.GroupBox2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox2.Controls.Add(this.grpSearchLoader);
		this.GroupBox2.Controls.Add(this.grdAllRecords);
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox2;
		location = new System.Drawing.Point(4, 134);
		groupBox.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox2;
		size = new System.Drawing.Size(1011, 520);
		groupBox2.Size = size;
		this.GroupBox2.TabIndex = 9;
		this.GroupBox2.TabStop = false;
		this.grpSearchLoader.Controls.Add(this.btnCancelSearch);
		this.grpSearchLoader.Controls.Add(this.btnExecute);
		this.grpSearchLoader.Controls.Add(this.UiCtrlReportCriteria1);
		System.Windows.Forms.GroupBox groupBox3 = this.grpSearchLoader;
		location = new System.Drawing.Point(128, 0);
		groupBox3.Location = location;
		this.grpSearchLoader.Name = "grpSearchLoader";
		System.Windows.Forms.GroupBox groupBox4 = this.grpSearchLoader;
		size = new System.Drawing.Size(759, 335);
		groupBox4.Size = size;
		this.grpSearchLoader.TabIndex = 29;
		this.grpSearchLoader.TabStop = false;
		this.grpSearchLoader.Visible = false;
		System.Windows.Forms.Button button21 = this.btnCancelSearch;
		location = new System.Drawing.Point(709, 15);
		button21.Location = location;
		this.btnCancelSearch.Name = "btnCancelSearch";
		System.Windows.Forms.Button button22 = this.btnCancelSearch;
		size = new System.Drawing.Size(48, 48);
		button22.Size = size;
		this.btnCancelSearch.TabIndex = 10;
		this.btnCancelSearch.Tag = "HideText";
		this.btnCancelSearch.Text = " ";
		this.btnCancelSearch.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button23 = this.btnExecute;
		location = new System.Drawing.Point(474, 15);
		button23.Location = location;
		this.btnExecute.Name = "btnExecute";
		System.Windows.Forms.Button button24 = this.btnExecute;
		size = new System.Drawing.Size(48, 48);
		button24.Size = size;
		this.btnExecute.TabIndex = 9;
		this.btnExecute.Tag = "HideText";
		this.btnExecute.Text = " ";
		this.btnExecute.UseVisualStyleBackColor = true;
		this.UiCtrlReportCriteria1.BackColor = System.Drawing.Color.Transparent;
		this.UiCtrlReportCriteria1.Dock = System.Windows.Forms.DockStyle.Fill;
		this.UiCtrlReportCriteria1.EnableSizeAndColor = true;
		Candela.uiCtrlReportCriteria uiCtrlReportCriteria2 = this.UiCtrlReportCriteria1;
		location = new System.Drawing.Point(3, 16);
		uiCtrlReportCriteria2.Location = location;
		this.UiCtrlReportCriteria1.Name = "UiCtrlReportCriteria1";
		Candela.uiCtrlReportCriteria uiCtrlReportCriteria3 = this.UiCtrlReportCriteria1;
		size = new System.Drawing.Size(753, 316);
		uiCtrlReportCriteria3.Size = size;
		this.UiCtrlReportCriteria1.TabIndex = 0;
		this.UiCtrlReportCriteria1.WhereString = " AND tblDefProductPrice.end_date Is Null\r\n";
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(6, 40);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(999, 476);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 4;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.UiCtrlGridBar1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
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
		this.GroupBox1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox1.Controls.Add(this.chkOverwriteDefaultSupplier);
		this.GroupBox1.Controls.Add(this.btnCriteriaLoader);
		this.GroupBox1.Controls.Add(this.chkHoldProduct);
		this.GroupBox1.Controls.Add(this.GroupBox5);
		this.GroupBox1.Controls.Add(this.GroupBox4);
		this.GroupBox1.Controls.Add(this.GroupBox3);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox1;
		location = new System.Drawing.Point(4, 6);
		groupBox5.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox1;
		size = new System.Drawing.Size(1010, 122);
		groupBox6.Size = size;
		this.GroupBox1.TabIndex = 1;
		this.GroupBox1.TabStop = false;
		this.btnCriteriaLoader.Image = (System.Drawing.Image)resources.GetObject("btnCriteriaLoader.Image");
		System.Windows.Forms.Button button25 = this.btnCriteriaLoader;
		location = new System.Drawing.Point(369, 88);
		button25.Location = location;
		this.btnCriteriaLoader.Name = "btnCriteriaLoader";
		System.Windows.Forms.Button button26 = this.btnCriteriaLoader;
		size = new System.Drawing.Size(36, 30);
		button26.Size = size;
		this.btnCriteriaLoader.TabIndex = 28;
		this.btnCriteriaLoader.Tag = "HideText";
		this.btnCriteriaLoader.UseVisualStyleBackColor = true;
		this.chkHoldProduct.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkHoldProduct;
		location = new System.Drawing.Point(250, 96);
		checkBox.Location = location;
		this.chkHoldProduct.Name = "chkHoldProduct";
		System.Windows.Forms.CheckBox checkBox2 = this.chkHoldProduct;
		size = new System.Drawing.Size(113, 17);
		checkBox2.Size = size;
		this.chkHoldProduct.TabIndex = 27;
		this.chkHoldProduct.Text = "Hold Product Help";
		this.chkHoldProduct.UseVisualStyleBackColor = true;
		this.GroupBox5.Controls.Add(this.uiCtrlProductCode);
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox5;
		location = new System.Drawing.Point(7, 77);
		groupBox7.Location = location;
		this.GroupBox5.Name = "GroupBox5";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox5;
		size = new System.Drawing.Size(226, 47);
		groupBox8.Size = size;
		this.GroupBox5.TabIndex = 26;
		this.GroupBox5.TabStop = false;
		this.GroupBox5.Text = "Product";
		this.uiCtrlProductCode.AllowHold = false;
		this.uiCtrlProductCode.AllowiWeightBarCodeScanning = false;
		this.uiCtrlProductCode.ApplyLineItemFilter = false;
		this.uiCtrlProductCode.BarcodeType = "";
		this.uiCtrlProductCode.batchNo = "";
		this.uiCtrlProductCode.ClearAfterSelection = true;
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
		location = new System.Drawing.Point(6, 19);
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
		this.uiCtrlProductCode.ScanningMode = Candela.uiCtrlProductCode.BarCodeStyles.StandardBarCode;
		this.uiCtrlProductCode.SessionQty = 0.0;
		Candela.uiCtrlProductCode obj2 = this.uiCtrlProductCode;
		size = new System.Drawing.Size(200, 20);
		obj2.Size = size;
		this.uiCtrlProductCode.SizeCode = "";
		this.uiCtrlProductCode.SizeID = 0;
		this.uiCtrlProductCode.SizeName = "";
		this.uiCtrlProductCode.SKUHelpKey = System.Windows.Forms.Keys.F1;
		this.uiCtrlProductCode.SKUHelpKeyWithNestedBarcodes = System.Windows.Forms.Keys.None;
		this.uiCtrlProductCode.SKUHelpKeyWithPackQty = System.Windows.Forms.Keys.None;
		this.uiCtrlProductCode.SKUShopWiseHelpKey = System.Windows.Forms.Keys.None;
		this.uiCtrlProductCode.SKUShopWiseHelpKeyWithQty = System.Windows.Forms.Keys.F6;
		this.uiCtrlProductCode.Stock = 0.0;
		this.uiCtrlProductCode.SupplierID = "";
		this.uiCtrlProductCode.TabIndex = 1;
		this.uiCtrlProductCode.Tag = null;
		this.uiCtrlProductCode.UsingForSessions = false;
		this.uiCtrlProductCode.VAT = 0.0;
		this.uiCtrlProductCode.VatType = "";
		this.uiCtrlProductCode.VatValue = 0.0;
		this.uiCtrlProductCode.WhichKeyPressed = System.Windows.Forms.Keys.None;
		this.GroupBox4.Controls.Add(this.cboSupplier);
		System.Windows.Forms.GroupBox groupBox9 = this.GroupBox4;
		location = new System.Drawing.Point(250, 18);
		groupBox9.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox10 = this.GroupBox4;
		size = new System.Drawing.Size(664, 52);
		groupBox10.Size = size;
		this.GroupBox4.TabIndex = 25;
		this.GroupBox4.TabStop = false;
		this.GroupBox4.Text = "Supplier";
		this.cboSupplier.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this.cboSupplier.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
		this.cboSupplier.DropDownWidth = 201;
		this.cboSupplier.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cboSupplier;
		location = new System.Drawing.Point(6, 19);
		comboBox.Location = location;
		this.cboSupplier.Name = "cboSupplier";
		System.Windows.Forms.ComboBox comboBox2 = this.cboSupplier;
		size = new System.Drawing.Size(652, 21);
		comboBox2.Size = size;
		this.cboSupplier.TabIndex = 20;
		this.GroupBox3.Controls.Add(this.cboRegion);
		System.Windows.Forms.GroupBox groupBox11 = this.GroupBox3;
		location = new System.Drawing.Point(6, 18);
		groupBox11.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox12 = this.GroupBox3;
		size = new System.Drawing.Size(227, 52);
		groupBox12.Size = size;
		this.GroupBox3.TabIndex = 24;
		this.GroupBox3.TabStop = false;
		this.GroupBox3.Text = "Region";
		this.cboRegion.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this.cboRegion.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
		this.cboRegion.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox3 = this.cboRegion;
		location = new System.Drawing.Point(6, 19);
		comboBox3.Location = location;
		this.cboRegion.Name = "cboRegion";
		System.Windows.Forms.ComboBox comboBox4 = this.cboRegion;
		size = new System.Drawing.Size(201, 21);
		comboBox4.Size = size;
		this.cboRegion.TabIndex = 20;
		this.chkOverwriteDefaultSupplier.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox3 = this.chkOverwriteDefaultSupplier;
		location = new System.Drawing.Point(439, 96);
		checkBox3.Location = location;
		this.chkOverwriteDefaultSupplier.Name = "chkOverwriteDefaultSupplier";
		System.Windows.Forms.CheckBox checkBox4 = this.chkOverwriteDefaultSupplier;
		size = new System.Drawing.Size(145, 17);
		checkBox4.Size = size;
		this.chkOverwriteDefaultSupplier.TabIndex = 29;
		this.chkOverwriteDefaultSupplier.Text = "Overwrite default supplier";
		this.chkOverwriteDefaultSupplier.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1028, 733);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabCity);
		this.KeyPreview = true;
		this.Name = "frmRegionWiseDefltSupp";
		this.Text = "Region Wise Default Supplier";
		this.Panel1.ResumeLayout(false);
		this.TabCity.ResumeLayout(false);
		this.TabPgCity.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		this.grpSearchLoader.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.GroupBox5.ResumeLayout(false);
		this.GroupBox4.ResumeLayout(false);
		this.GroupBox3.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	private void btnExit_Click(object sender, EventArgs e)
	{
		Close();
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			grdAllRecords.RootTable.Columns[0].Visible = false;
			grdAllRecords.RootTable.Columns[3].ButtonStyle = ButtonStyle.ButtonCell;
			grdAllRecords.RootTable.Columns[3].ButtonText = "Delete";
			grdAllRecords.RootTable.Columns[3].HeaderAlignment = TextAlignment.Center;
			grdAllRecords.RootTable.Columns[3].TextAlignment = TextAlignment.Center;
			grdAllRecords.RootTable.Columns[3].Width = 70;
			grdAllRecords.RootTable.Columns[3].Selectable = true;
			grdAllRecords.RootTable.Columns[3].ButtonDisplayMode = CellButtonDisplayMode.Always;
			grdAllRecords.RootTable.Columns[1].Caption = "Product Code";
			grdAllRecords.RootTable.Columns[1].Width = 200;
			grdAllRecords.RootTable.Columns[2].Caption = "Product Name";
			grdAllRecords.RootTable.Columns[2].Width = 200;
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
			if (mobjControlList["btnSave"] == null)
			{
				btnSave.Enabled = false;
			}
			else
			{
				btnSave.Enabled = true;
			}
			if (mobjControlList["btnPrint"] == null)
			{
				UiCtrlGridBar1.btnPrint.Enabled = false;
			}
			else
			{
				UiCtrlGridBar1.btnPrint.Enabled = true;
			}
			if (mobjControlList["btnExport"] == null)
			{
				UiCtrlGridBar1.btnExport.Enabled = false;
				UiCtrlGridBar1.btnCSV.Enabled = false;
			}
			else
			{
				UiCtrlGridBar1.btnExport.Enabled = true;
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
			DataTable all = new SupplierDAL().GetAll("DeActive");
			DataRow dataRow = all.NewRow();
			dataRow["Supplier ID"] = 0;
			dataRow["Supplier Name"] = ModUtlVariables.gstrComboZeroIndexString;
			all.Rows.InsertAt(dataRow, 0);
			cboSupplier.DisplayMember = "Supplier Name";
			cboSupplier.ValueMember = "Supplier ID";
			cboSupplier.DataSource = all;
			DataTable all2 = new ShopTypeDAL().GetAll();
			DataRow dataRow2 = all2.NewRow();
			dataRow2["Shop Type ID"] = 0;
			dataRow2["Type Name"] = ModUtlVariables.gstrComboZeroIndexString;
			all2.Rows.InsertAt(dataRow2, 0);
			cboRegion.DisplayMember = "Type Name";
			cboRegion.ValueMember = "Shop Type ID";
			cboRegion.DataSource = all2;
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
			RegionWiseDefltSupp regionWiseDefltSupp = new RegionWiseDefltSupp();
			DataTable dataTable = (DataTable)regionWiseDefltSupp.SelectProductsAgainstSupp(Conversions.ToInteger(cboRegion.SelectedValue), Conversions.ToInteger(cboSupplier.SelectedValue));
			if (dataTable.Rows.Count > 0)
			{
				grdAllRecords.DataSource = dataTable;
				grdAllRecords.RetrieveStructure();
				ApplyGridSettings();
			}
			else
			{
				grdAllRecords.DataSource = null;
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

	private void frmRegionWiseDefltSupp_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.Control & (e.KeyCode == Keys.S))
			{
				if (btnSave.Enabled)
				{
					btnSave.PerformClick();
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
					btnNew.PerformClick();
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

	private void frmRegionWiseDefltSupp_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			FillCombos();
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
			chkHoldProduct.Checked = result;
			btnCriteriaLoader.ImageList = ModUtlVariables.gobjMyImageListForOperationBar;
			btnCriteriaLoader.ImageKey = "OpenPopUP";
			btnExecute.ImageList = ModUtlVariables.gobjMyImageListForOperationBar;
			btnExecute.ImageKey = "Eexecute";
			btnCancelSearch.ImageList = ModUtlVariables.gobjMyImageListForOperationBar;
			btnCancelSearch.ImageKey = "Exit";
			ApplySecurity(global::Utility.Utility.EnumDataMode.New);
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void GetProductHelp()
	{
		dtProductHelp = (DataTable)grdAllRecords.DataSource;
		if (dtProductHelp == null)
		{
			dtProductHelp = new DataTable();
		}
		if (dtProductHelp.Columns.Count <= 0)
		{
			DataColumn column = new DataColumn("PrdItemID", typeof(string));
			dtProductHelp.Columns.Add(column);
			DataColumn column2 = new DataColumn("PrdCode", typeof(string));
			dtProductHelp.Columns.Add(column2);
			DataColumn column3 = new DataColumn("PrdName", typeof(string));
			dtProductHelp.Columns.Add(column3);
			DataColumn column4 = new DataColumn("Delete", typeof(string));
			dtProductHelp.Columns.Add(column4);
		}
		DataRow[] array = dtProductHelp.Select("prdItemID=" + Conversions.ToString(uiCtrlProductCode.ProductItemID) + "");
		int count = dtProductHelp.Rows.Count;
		double num = Math.Round(0.0, global::Utility.Utility.gintQtyRound);
		if (array.Length > 0)
		{
			ModUtlGlobalFunctions.ShowInformationMessage("Product is already loaded.");
			return;
		}
		DataRow dataRow = dtProductHelp.NewRow();
		dataRow["PrdName"] = uiCtrlProductCode.ProductName;
		dataRow["PrdItemID"] = uiCtrlProductCode.ProductItemID;
		dataRow["PrdCode"] = uiCtrlProductCode.ProductCode;
		dtProductHelp.Rows.InsertAt(dataRow, 0);
		grdAllRecords.DataSource = null;
		grdAllRecords.DataSource = dtProductHelp;
		grdAllRecords.RetrieveStructure();
		ApplyGridSettings();
	}

	private void uiCtrlProductCode_GetProduct(uiCtrlProductCode sender)
	{
		try
		{
			if (Operators.ConditionalCompareObjectEqual(cboRegion.SelectedValue, 0, TextCompare: false))
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gmsgValidRegion"));
			}
			else if (Operators.ConditionalCompareObjectEqual(cboSupplier.SelectedValue, 0, TextCompare: false))
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gmsgValidSupplier"));
			}
			else if (!chkOverwriteDefaultSupplier.Checked)
			{
				if (new RegionWiseDefltSupp().isValidProduct(Conversions.ToInteger(cboRegion.SelectedValue), uiCtrlProductCode.ProductItemID, Conversions.ToInteger(cboSupplier.SelectedValue)))
				{
					GetProductHelp();
				}
				else
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gmsgValidateDefltSupp"));
				}
			}
			else
			{
				GetProductHelp();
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

	private void cboSupplier_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			dtProductHelp = null;
			if (Operators.ConditionalCompareObjectGreater(cboSupplier.SelectedValue, 0, TextCompare: false))
			{
				GetAllRecords();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void cboRegion_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			ShowRegionSuppliers(Conversions.ToInteger(cboRegion.SelectedValue));
			dtProductHelp = null;
			if (Operators.ConditionalCompareObjectGreater(cboRegion.SelectedValue, 0, TextCompare: false))
			{
				if (Operators.ConditionalCompareObjectGreater(cboSupplier.SelectedValue, 0, TextCompare: false))
				{
					GetAllRecords();
				}
				else
				{
					grdAllRecords.DataSource = null;
				}
			}
			else
			{
				cboSupplier.SelectedValue = 0;
				grdAllRecords.DataSource = null;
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

	private void btnNew_Click(object sender, EventArgs e)
	{
		try
		{
			cboRegion.SelectedValue = 0;
			cboSupplier.SelectedValue = 0;
			dtProductHelp = null;
			grdAllRecords.DataSource = null;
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
			grdAllRecords.UpdateData();
			DataTable dataTable = (DataTable)grdAllRecords.DataSource;
			DialogResult dialogResult = DialogResult.Yes;
			if (dataTable == null)
			{
				ModUtlGlobalFunctions.ShowValidationMessage("Please select any product");
				return;
			}
			if (ModUtlVariables.gblnShowSaveConfirmationMessages)
			{
				dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgSave"), MessageBoxDefaultButton.Button1);
			}
			if (dialogResult == DialogResult.Yes && new RegionWiseDefltSupp().Add(Conversions.ToInteger(cboRegion.SelectedValue), Conversions.ToInteger(cboSupplier.SelectedValue), dataTable, ModUtlVariables.gObjUserInfo.UserID))
			{
				GetAllRecords();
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

	private void grdAllRecords_ColumnButtonClick(object sender, ColumnActionEventArgs e)
	{
		try
		{
			grdAllRecords.AllowDelete = InheritableBoolean.True;
			grdAllRecords.Delete();
			grdAllRecords.Update();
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

	private void chkHoldProduct_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			uiCtrlProductCode.AllowHold = chkHoldProduct.Checked;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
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

	private void btnExecute_Click(object sender, EventArgs e)
	{
		try
		{
			if (Operators.ConditionalCompareObjectEqual(cboRegion.SelectedValue, 0, TextCompare: false))
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gmsgValidRegion"));
				return;
			}
			if (Operators.ConditionalCompareObjectEqual(cboSupplier.SelectedValue, 0, TextCompare: false))
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gmsgValidSupplier"));
				return;
			}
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
			string strSql = "SELECT     tblProductItem.product_item_id as prdItemId,case when tbldeflineitems.isassortmentenabled=1 then dbo.tblDefProducts.Product_number + '-' + dbo.tblDefSizes.field_code + '-' + dbo.tblDefCombinitions.field_code else tblDefProducts.Product_number end as PrdCode,tblDefProducts.item_name as PrdName,'' as [Delete]   FROM         tblDefProducts INNER JOIN  tblProductItem ON tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN  tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id  INNER JOIN    dbo.tblDefCombinitions ON dbo.tblProductItem.Combinition_id = dbo.tblDefCombinitions.combinition_id INNER JOIN    dbo.tblDefSizes ON dbo.tblProductItem.Size_ID = dbo.tblDefSizes.size_id  inner join tbldeflineitems on tbldeflineitems.line_item_id=tbldefproducts.line_item_id  Where " + UiCtrlReportCriteria1.WhereString + " and tblDefProducts.status = 1 ";
			Application.DoEvents();
			Application.DoEvents();
			DataTable dataTable = new DAL.DALReports().GetDataTable(strSql);
			if (dataTable.Rows.Count == 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage("No data found");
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

	private void IsValidProduct(DataTable dt)
	{
		checked
		{
			try
			{
				if (File.Exists(ModUtlVariables.gstrReportPath + "/..\\NotLoadedProductsForDefaultSupplier.txt"))
				{
					File.Delete(ModUtlVariables.gstrReportPath + "/..\\NotLoadedProductsForDefaultSupplier.txt");
				}
				FileStream fileStream = new FileStream(ModUtlVariables.gstrReportPath + "/..\\NotLoadedProductsForDefaultSupplier.txt", FileMode.Create, FileAccess.ReadWrite);
				fileStream.Flush();
				fileStream.Close();
				fileStream.Dispose();
				int num = 0;
				DataTable dataTable = (DataTable)grdAllRecords.DataSource;
				if (dataTable == null)
				{
					dataTable = new DataTable();
					DataColumn column = new DataColumn("PrdItemID", typeof(string));
					dataTable.Columns.Add(column);
					DataColumn column2 = new DataColumn("PrdCode", typeof(string));
					dataTable.Columns.Add(column2);
					DataColumn column3 = new DataColumn("PrdName", typeof(string));
					dataTable.Columns.Add(column3);
					DataColumn column4 = new DataColumn("Delete", typeof(string));
					dataTable.Columns.Add(column4);
				}
				int num2 = dt.Rows.Count - 1;
				int num3 = 0;
				while (true)
				{
					int num4 = num3;
					int num5 = num2;
					if (num4 > num5)
					{
						break;
					}
					if (dataTable != null && dataTable.Rows.Count > 0)
					{
						DataRow[] array = dataTable.Select(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("PrdItemID=", dt.Rows[num3][0]), "")));
						if (array.Length > 0)
						{
							goto IL_033d;
						}
					}
					if (!chkOverwriteDefaultSupplier.Checked)
					{
						if (new RegionWiseDefltSupp().isValidProduct(Conversions.ToInteger(cboRegion.SelectedValue), Conversions.ToInteger(dt.Rows[num3][0]), Conversions.ToInteger(cboSupplier.SelectedValue)))
						{
							DataRow dataRow = dataTable.NewRow();
							dataRow["PrdName"] = RuntimeHelpers.GetObjectValue(dt.Rows[num3][2]);
							dataRow["PrdItemID"] = RuntimeHelpers.GetObjectValue(dt.Rows[num3][0]);
							dataRow["PrdCode"] = RuntimeHelpers.GetObjectValue(dt.Rows[num3][1]);
							dataTable.Rows.Add(dataRow);
						}
						else
						{
							num++;
							WriteFile(ModUtlVariables.gstrReportPath + "/..\\NotLoadedProductsForDefaultSupplier.txt", Conversions.ToString(dt.Rows[num3][1]));
						}
					}
					else
					{
						DataRow dataRow2 = dataTable.NewRow();
						dataRow2["PrdName"] = RuntimeHelpers.GetObjectValue(dt.Rows[num3][2]);
						dataRow2["PrdItemID"] = RuntimeHelpers.GetObjectValue(dt.Rows[num3][0]);
						dataRow2["PrdCode"] = RuntimeHelpers.GetObjectValue(dt.Rows[num3][1]);
						dataTable.Rows.Add(dataRow2);
					}
					goto IL_033d;
					IL_033d:
					num3++;
				}
				grdAllRecords.DataSource = null;
				grdAllRecords.DataSource = dataTable;
				grdAllRecords.RetrieveStructure();
				ApplyGridSettings();
				if (num > 0)
				{
					ModUtlGlobalFunctions.ShowInformationMessage("Some of the products have not been loaded because their default suppliers have already been mapped.You can see log at " + ModUtlVariables.gstrReportPath + "/..\\NotLoadedProductsForDefaultSupplier.txt");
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

	public void WriteFile(string path, string prdCode)
	{
		try
		{
			StreamWriter streamWriter = File.AppendText(ModUtlVariables.gstrReportPath + "/..\\NotLoadedProductsForDefaultSupplier.txt");
			streamWriter.WriteLine("Product Code = '" + prdCode + "'");
			streamWriter.Flush();
			streamWriter.Close();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void ShowRegionSuppliers(int RegionID)
	{
		try
		{
			string strSql = " select supplier_id as [Supplier ID],field_name as [Supplier Name]    from tbldefsuppliers  where Supp_Region=" + Conversions.ToString(RegionID) + " Order By field_name ";
			DataTable dataTable = new DALReports().GetDataTable(strSql);
			DataRow dataRow = dataTable.NewRow();
			dataRow["Supplier ID"] = 0;
			dataRow["Supplier Name"] = ModUtlVariables.gstrComboZeroIndexString;
			dataTable.Rows.InsertAt(dataRow, 0);
			cboSupplier.DisplayMember = "Supplier Name";
			cboSupplier.ValueMember = "Supplier ID";
			cboSupplier.DataSource = dataTable;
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
