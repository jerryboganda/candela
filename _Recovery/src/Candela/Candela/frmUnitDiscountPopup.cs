using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Candela.My;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmUnitDiscountPopup : Form
{
	private enum EnumProductSearch
	{
		SINGLEPRODUCT,
		MULTIPLEPRODUCT
	}

	private enum EnumDiscountValue : short
	{
		Flat_Price,
		Flat_Discount,
		Percentage,
		Qty_Disc_Percentage,
		Value_Discount,
		Unit_Discount,
		Qty_Disc_Value,
		Buy_X_Get_Y_Free,
		Buy_2_Get_1_Free
	}

	private enum EnumGridProductList
	{
		LineItem,
		Checked,
		ProductID,
		ProductNumber,
		ProductName,
		Discount,
		DiscountType,
		SelectProductItemID,
		size,
		Combination,
		ProductItemId,
		Action,
		DiscountProductID,
		DiscountCategory,
		RetailPrice,
		IsNegativePrice
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("tabDiscPopup")]
	private TabControl _tabDiscPopup;

	[AccessedThroughProperty("TabPage1")]
	private TabPage _TabPage1;

	[AccessedThroughProperty("btnProductCancel")]
	private Button _btnProductCancel;

	[AccessedThroughProperty("grpProdCtrlContainer")]
	private GroupBox _grpProdCtrlContainer;

	[AccessedThroughProperty("txtQtyOfX")]
	private TextBox _txtQtyOfX;

	[AccessedThroughProperty("lblXQty")]
	private Label _lblXQty;

	[AccessedThroughProperty("ctrlProductSelectionX")]
	private uiCtrlReportCriteria _ctrlProductSelectionX;

	[AccessedThroughProperty("btnProductExecuteX")]
	private Button _btnProductExecuteX;

	[AccessedThroughProperty("tbpgXData")]
	private TabPage _tbpgXData;

	[AccessedThroughProperty("chkSelectAllProdinGridX")]
	private CheckBox _chkSelectAllProdinGridX;

	[AccessedThroughProperty("Button1")]
	private Button _Button1;

	[AccessedThroughProperty("grdProductsX")]
	private GridEX _grdProductsX;

	[AccessedThroughProperty("UiCtrlGridBar3")]
	private uiCtrlGridBar _UiCtrlGridBar3;

	[AccessedThroughProperty("btnSKULoader")]
	private Button _btnSKULoader;

	[AccessedThroughProperty("OpenFileDialog1")]
	private OpenFileDialog _OpenFileDialog1;

	private ReportTemplate objModelX;

	private ReportTemplate objModelY;

	private ReportTemplate objModelReportTemp;

	private int _intPKDiscountId;

	private bool _blnProductsRefershed;

	internal virtual TabControl tabDiscPopup
	{
		[DebuggerNonUserCode]
		get
		{
			return _tabDiscPopup;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			TabControlCancelEventHandler value2 = tabDiscPopup_Selecting;
			if (_tabDiscPopup != null)
			{
				_tabDiscPopup.Selecting -= value2;
			}
			_tabDiscPopup = value;
			if (_tabDiscPopup != null)
			{
				_tabDiscPopup.Selecting += value2;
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

	internal virtual Button btnProductCancel
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnProductCancel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnProductCancel_Click;
			if (_btnProductCancel != null)
			{
				_btnProductCancel.Click -= value2;
			}
			_btnProductCancel = value;
			if (_btnProductCancel != null)
			{
				_btnProductCancel.Click += value2;
			}
		}
	}

	internal virtual GroupBox grpProdCtrlContainer
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpProdCtrlContainer;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpProdCtrlContainer = value;
		}
	}

	internal virtual TextBox txtQtyOfX
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtQtyOfX;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtQtyOfX_TextChanged;
			if (_txtQtyOfX != null)
			{
				_txtQtyOfX.TextChanged -= value2;
			}
			_txtQtyOfX = value;
			if (_txtQtyOfX != null)
			{
				_txtQtyOfX.TextChanged += value2;
			}
		}
	}

	internal virtual Label lblXQty
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblXQty;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblXQty = value;
		}
	}

	internal virtual uiCtrlReportCriteria ctrlProductSelectionX
	{
		[DebuggerNonUserCode]
		get
		{
			return _ctrlProductSelectionX;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ctrlProductSelectionX = value;
		}
	}

	internal virtual Button btnProductExecuteX
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnProductExecuteX;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnProductExecute_Click;
			if (_btnProductExecuteX != null)
			{
				_btnProductExecuteX.Click -= value2;
			}
			_btnProductExecuteX = value;
			if (_btnProductExecuteX != null)
			{
				_btnProductExecuteX.Click += value2;
			}
		}
	}

	internal virtual TabPage tbpgXData
	{
		[DebuggerNonUserCode]
		get
		{
			return _tbpgXData;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_tbpgXData = value;
		}
	}

	internal virtual CheckBox chkSelectAllProdinGridX
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkSelectAllProdinGridX;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkSelectAllProdinGridX_CheckedChanged;
			if (_chkSelectAllProdinGridX != null)
			{
				_chkSelectAllProdinGridX.CheckedChanged -= value2;
			}
			_chkSelectAllProdinGridX = value;
			if (_chkSelectAllProdinGridX != null)
			{
				_chkSelectAllProdinGridX.CheckedChanged += value2;
			}
		}
	}

	internal virtual Button Button1
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Button1_Click;
			if (_Button1 != null)
			{
				_Button1.Click -= value2;
			}
			_Button1 = value;
			if (_Button1 != null)
			{
				_Button1.Click += value2;
			}
		}
	}

	internal virtual GridEX grdProductsX
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdProductsX;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grdProductsX = value;
		}
	}

	internal virtual uiCtrlGridBar UiCtrlGridBar3
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlGridBar3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UiCtrlGridBar3 = value;
		}
	}

	internal virtual Button btnSKULoader
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSKULoader;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSKULoader_Click;
			if (_btnSKULoader != null)
			{
				_btnSKULoader.Click -= value2;
			}
			_btnSKULoader = value;
			if (_btnSKULoader != null)
			{
				_btnSKULoader.Click += value2;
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

	public bool blnProductsRefershed
	{
		get
		{
			return _blnProductsRefershed;
		}
		set
		{
			_blnProductsRefershed = value;
		}
	}

	public frmUnitDiscountPopup()
	{
		base.FormClosing += frmDiscountPopup_FormClosing;
		base.Load += frmDiscountPopup_Load;
		__ENCAddToList(this);
		_intPKDiscountId = 0;
		_blnProductsRefershed = false;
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
		this.tabDiscPopup = new System.Windows.Forms.TabControl();
		this.TabPage1 = new System.Windows.Forms.TabPage();
		this.btnProductCancel = new System.Windows.Forms.Button();
		this.grpProdCtrlContainer = new System.Windows.Forms.GroupBox();
		this.txtQtyOfX = new System.Windows.Forms.TextBox();
		this.lblXQty = new System.Windows.Forms.Label();
		this.ctrlProductSelectionX = new Candela.uiCtrlReportCriteria();
		this.btnProductExecuteX = new System.Windows.Forms.Button();
		this.tbpgXData = new System.Windows.Forms.TabPage();
		this.btnSKULoader = new System.Windows.Forms.Button();
		this.chkSelectAllProdinGridX = new System.Windows.Forms.CheckBox();
		this.Button1 = new System.Windows.Forms.Button();
		this.grdProductsX = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar3 = new Candela.uiCtrlGridBar();
		this.OpenFileDialog1 = new System.Windows.Forms.OpenFileDialog();
		this.tabDiscPopup.SuspendLayout();
		this.TabPage1.SuspendLayout();
		this.grpProdCtrlContainer.SuspendLayout();
		this.tbpgXData.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdProductsX).BeginInit();
		this.SuspendLayout();
		this.tabDiscPopup.Controls.Add(this.TabPage1);
		this.tabDiscPopup.Controls.Add(this.tbpgXData);
		System.Windows.Forms.TabControl tabControl = this.tabDiscPopup;
		System.Drawing.Point location = new System.Drawing.Point(2, -1);
		tabControl.Location = location;
		this.tabDiscPopup.Name = "tabDiscPopup";
		this.tabDiscPopup.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabControl2 = this.tabDiscPopup;
		System.Drawing.Size size = new System.Drawing.Size(830, 549);
		tabControl2.Size = size;
		this.tabDiscPopup.TabIndex = 1;
		this.TabPage1.Controls.Add(this.btnProductCancel);
		this.TabPage1.Controls.Add(this.grpProdCtrlContainer);
		this.TabPage1.Controls.Add(this.btnProductExecuteX);
		System.Windows.Forms.TabPage tabPage = this.TabPage1;
		location = new System.Drawing.Point(4, 22);
		tabPage.Location = location;
		this.TabPage1.Name = "TabPage1";
		System.Windows.Forms.TabPage tabPage2 = this.TabPage1;
		System.Windows.Forms.Padding padding = new System.Windows.Forms.Padding(3);
		tabPage2.Padding = padding;
		System.Windows.Forms.TabPage tabPage3 = this.TabPage1;
		size = new System.Drawing.Size(822, 523);
		tabPage3.Size = size;
		this.TabPage1.TabIndex = 0;
		this.TabPage1.Text = "Product Criteria";
		this.TabPage1.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button = this.btnProductCancel;
		location = new System.Drawing.Point(727, 481);
		button.Location = location;
		this.btnProductCancel.Name = "btnProductCancel";
		System.Windows.Forms.Button button2 = this.btnProductCancel;
		size = new System.Drawing.Size(85, 24);
		button2.Size = size;
		this.btnProductCancel.TabIndex = 3;
		this.btnProductCancel.Tag = "";
		this.btnProductCancel.Text = "Close";
		this.btnProductCancel.UseVisualStyleBackColor = true;
		this.grpProdCtrlContainer.Controls.Add(this.txtQtyOfX);
		this.grpProdCtrlContainer.Controls.Add(this.lblXQty);
		this.grpProdCtrlContainer.Controls.Add(this.ctrlProductSelectionX);
		System.Windows.Forms.GroupBox groupBox = this.grpProdCtrlContainer;
		location = new System.Drawing.Point(8, 5);
		groupBox.Location = location;
		this.grpProdCtrlContainer.Name = "grpProdCtrlContainer";
		System.Windows.Forms.GroupBox groupBox2 = this.grpProdCtrlContainer;
		size = new System.Drawing.Size(807, 466);
		groupBox2.Size = size;
		this.grpProdCtrlContainer.TabIndex = 0;
		this.grpProdCtrlContainer.TabStop = false;
		this.grpProdCtrlContainer.Text = "Discount Configuration For Buy 1 Get 1 Free";
		System.Windows.Forms.TextBox textBox = this.txtQtyOfX;
		location = new System.Drawing.Point(656, 24);
		textBox.Location = location;
		this.txtQtyOfX.Name = "txtQtyOfX";
		System.Windows.Forms.TextBox textBox2 = this.txtQtyOfX;
		size = new System.Drawing.Size(99, 20);
		textBox2.Size = size;
		this.txtQtyOfX.TabIndex = 35;
		this.txtQtyOfX.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.lblXQty.AutoSize = true;
		System.Windows.Forms.Label label = this.lblXQty;
		location = new System.Drawing.Point(600, 27);
		label.Location = location;
		this.lblXQty.Name = "lblXQty";
		System.Windows.Forms.Label label2 = this.lblXQty;
		size = new System.Drawing.Size(34, 13);
		label2.Size = size;
		this.lblXQty.TabIndex = 34;
		this.lblXQty.Text = "Units:";
		this.ctrlProductSelectionX.BackColor = System.Drawing.SystemColors.Control;
		this.ctrlProductSelectionX.EnableSizeAndColor = true;
		this.ctrlProductSelectionX.IsServiceLineItem = false;
		Candela.uiCtrlReportCriteria obj = this.ctrlProductSelectionX;
		location = new System.Drawing.Point(4, 14);
		obj.Location = location;
		this.ctrlProductSelectionX.Name = "ctrlProductSelectionX";
		this.ctrlProductSelectionX.SelectedProduct = "";
		Candela.uiCtrlReportCriteria obj2 = this.ctrlProductSelectionX;
		size = new System.Drawing.Size(798, 447);
		obj2.Size = size;
		this.ctrlProductSelectionX.TabIndex = 0;
		this.ctrlProductSelectionX.WhereString = " AND tblDefProductPrice.end_date Is Null\r\n";
		System.Windows.Forms.Button button3 = this.btnProductExecuteX;
		location = new System.Drawing.Point(625, 480);
		button3.Location = location;
		this.btnProductExecuteX.Name = "btnProductExecuteX";
		System.Windows.Forms.Button button4 = this.btnProductExecuteX;
		size = new System.Drawing.Size(87, 24);
		button4.Size = size;
		this.btnProductExecuteX.TabIndex = 1;
		this.btnProductExecuteX.Tag = "";
		this.btnProductExecuteX.Text = "Execute";
		this.btnProductExecuteX.UseVisualStyleBackColor = true;
		this.tbpgXData.Controls.Add(this.btnSKULoader);
		this.tbpgXData.Controls.Add(this.chkSelectAllProdinGridX);
		this.tbpgXData.Controls.Add(this.Button1);
		this.tbpgXData.Controls.Add(this.grdProductsX);
		this.tbpgXData.Controls.Add(this.UiCtrlGridBar3);
		System.Windows.Forms.TabPage tabPage4 = this.tbpgXData;
		location = new System.Drawing.Point(4, 22);
		tabPage4.Location = location;
		this.tbpgXData.Name = "tbpgXData";
		System.Windows.Forms.TabPage tabPage5 = this.tbpgXData;
		padding = new System.Windows.Forms.Padding(3);
		tabPage5.Padding = padding;
		System.Windows.Forms.TabPage tabPage6 = this.tbpgXData;
		size = new System.Drawing.Size(822, 523);
		tabPage6.Size = size;
		this.tbpgXData.TabIndex = 2;
		this.tbpgXData.Text = "Selected Products";
		this.tbpgXData.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button5 = this.btnSKULoader;
		location = new System.Drawing.Point(600, 45);
		button5.Location = location;
		this.btnSKULoader.Name = "btnSKULoader";
		System.Windows.Forms.Button button6 = this.btnSKULoader;
		size = new System.Drawing.Size(73, 22);
		button6.Size = size;
		this.btnSKULoader.TabIndex = 43;
		this.btnSKULoader.Text = "SKU Loader";
		this.btnSKULoader.UseVisualStyleBackColor = true;
		this.chkSelectAllProdinGridX.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkSelectAllProdinGridX;
		location = new System.Drawing.Point(148, 50);
		checkBox.Location = location;
		this.chkSelectAllProdinGridX.Name = "chkSelectAllProdinGridX";
		System.Windows.Forms.CheckBox checkBox2 = this.chkSelectAllProdinGridX;
		size = new System.Drawing.Size(37, 17);
		checkBox2.Size = size;
		this.chkSelectAllProdinGridX.TabIndex = 41;
		this.chkSelectAllProdinGridX.Text = "All";
		this.chkSelectAllProdinGridX.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button7 = this.Button1;
		location = new System.Drawing.Point(730, 493);
		button7.Location = location;
		this.Button1.Name = "Button1";
		System.Windows.Forms.Button button8 = this.Button1;
		size = new System.Drawing.Size(83, 24);
		button8.Size = size;
		this.Button1.TabIndex = 37;
		this.Button1.Tag = "";
		this.Button1.Text = "Close";
		this.Button1.UseVisualStyleBackColor = true;
		this.grdProductsX.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdProductsX.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdProductsX.EmptyRows = true;
		this.grdProductsX.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdProductsX.GroupByBoxVisible = false;
		this.grdProductsX.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdProductsX;
		location = new System.Drawing.Point(5, 69);
		gridEX.Location = location;
		this.grdProductsX.Name = "grdProductsX";
		this.grdProductsX.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdProductsX;
		size = new System.Drawing.Size(808, 417);
		gridEX2.Size = size;
		this.grdProductsX.TabIndex = 30;
		this.grdProductsX.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdProductsX.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar3;
		location = new System.Drawing.Point(4, 9);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar3.MyGrid = this.grdProductsX;
		this.UiCtrlGridBar3.Name = "UiCtrlGridBar3";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar3;
		size = new System.Drawing.Size(797, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar3.TabIndex = 6;
		this.UiCtrlGridBar3.TabStop = false;
		this.OpenFileDialog1.FileName = "OpenFileDialog1";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(831, 549);
		this.ClientSize = size;
		this.ControlBox = false;
		this.Controls.Add(this.tabDiscPopup);
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmUnitDiscountPopup";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Buy 1 Get 1 Free";
		this.tabDiscPopup.ResumeLayout(false);
		this.TabPage1.ResumeLayout(false);
		this.grpProdCtrlContainer.ResumeLayout(false);
		this.grpProdCtrlContainer.PerformLayout();
		this.tbpgXData.ResumeLayout(false);
		this.tbpgXData.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.grdProductsX).EndInit();
		this.ResumeLayout(false);
	}

	private void frmDiscountPopup_FormClosing(object sender, FormClosingEventArgs e)
	{
		try
		{
			if (grdProductsX.DataSource != null)
			{
				MyProject.Forms.frmDiscounts.DtProductsX = (DataTable)grdProductsX.DataSource;
			}
			if (MyProject.Forms.frmDiscounts.DtProductsX != null && MyProject.Forms.frmDiscounts.DtProductsX.Rows.Count == 0 && ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNMissingXProdClosing"), MessageBoxDefaultButton.Button1) == DialogResult.No)
			{
				e.Cancel = true;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmDiscountPopup_Load(object sender, EventArgs e)
	{
		try
		{
			ModUtlGlobalFunctions.ShowProgressBar("Please wait loading....", this);
			ctrlProductSelectionX.ConfigureControl();
			ctrlProductSelectionX.lblProductRange.Visible = false;
			ctrlProductSelectionX.txtProductTo.Visible = false;
			ctrlProductSelectionX.txtProductFrom.Visible = false;
			ctrlProductSelectionX.lblSeparator.Visible = false;
			ctrlProductSelectionX.BackColor = grpProdCtrlContainer.BackColor;
			Left = 280;
			LoadTemplateX();
			PoulateProducts();
			txtQtyOfX.Focus();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
		finally
		{
			ModUtlGlobalFunctions.EndProgressBar();
		}
	}

	private void btnProductCancel_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void btnProductExecute_Click(object sender, EventArgs e)
	{
		try
		{
			if (txtQtyOfX.Text.Trim().Length == 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNMissingXQty"));
				return;
			}
			if ((((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ctrlProductSelectionX.lstCategory.SelectedItems.Trim(), string.Empty, TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ctrlProductSelectionX.lstCategory.SelectedItems.Trim(), "", TextCompare: false) == 0)) && ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ctrlProductSelectionX.lstLineItems.SelectedItems.Trim(), string.Empty, TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ctrlProductSelectionX.lstLineItems.SelectedItems.Trim(), "", TextCompare: false) == 0)) && ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ctrlProductSelectionX.lstProductGroup.SelectedItems.Trim(), string.Empty, TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ctrlProductSelectionX.lstProductGroup.SelectedItems.Trim(), "", TextCompare: false) == 0)) && ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ctrlProductSelectionX.lstProductVar1.SelectedItems.Trim(), string.Empty, TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ctrlProductSelectionX.lstProductVar1.SelectedItems.Trim(), "", TextCompare: false) == 0)) && ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ctrlProductSelectionX.lstProductVar4.SelectedItems.Trim(), string.Empty, TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ctrlProductSelectionX.lstProductVar4.SelectedItems.Trim(), "", TextCompare: false) == 0))) ? true : false)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNMissingXProd"));
				return;
			}
			ModUtlGlobalFunctions.ShowProgressBar(ModUtlGlobalFunctions.GetMessageString("gMsgAddingSelectedProd"), this);
			Application.DoEvents();
			if (grdProductsX.RecordCount > 0)
			{
				AppendProductXListToGrid(EnumProductSearch.MULTIPLEPRODUCT);
			}
			else
			{
				GetProductXList(EnumProductSearch.MULTIPLEPRODUCT);
			}
			Application.DoEvents();
			blnProductsRefershed = true;
			tabDiscPopup.SelectTab(1);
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

	private void tabDiscPopup_Selecting(object sender, TabControlCancelEventArgs e)
	{
		if (e.TabPageIndex != 1)
		{
			return;
		}
		if (grdProductsX.RecordCount > 0)
		{
			btnSKULoader.Enabled = false;
		}
		if ((txtQtyOfX.Text.Trim().Length == 0 || !Versioned.IsNumeric(txtQtyOfX.Text.Trim()) || Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtQtyOfX.Text.Trim(), "0", TextCompare: false) == 0) ? true : false)
		{
			if (!Versioned.IsNumeric(txtQtyOfX.Text.Trim()))
			{
				txtQtyOfX.Clear();
			}
			ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNMissingXQty"));
			e.Cancel = true;
			txtQtyOfX.Focus();
		}
	}

	private void Button1_Click(object sender, EventArgs e)
	{
		Close();
	}

	public Hashtable ManageTemplate(Control FormName, Hashtable HT)
	{
		try
		{
			foreach (Control control in FormName.Controls)
			{
				if (control is uiCtrlReportCriteria || control is uiCtrlReportTemplate || control is uiCtrlGridBar || 1 == 0)
				{
					continue;
				}
				if (control.HasChildren)
				{
					ManageTemplate(control, HT);
				}
				if (control is RadioButton)
				{
					RadioButton radioButton = (RadioButton)control;
					if (!HT.Contains(radioButton.Name))
					{
						HT.Add(radioButton.Name, radioButton.Checked);
					}
				}
				if (control is CheckBox)
				{
					CheckBox checkBox = (CheckBox)control;
					if (!HT.ContainsKey(checkBox.Name))
					{
						HT.Add(checkBox.Name, checkBox.Checked);
					}
				}
				if (control is ComboBox)
				{
					ComboBox comboBox = (ComboBox)control;
					if (!HT.Contains(comboBox.Name))
					{
						HT.Add(control.Name, RuntimeHelpers.GetObjectValue(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(comboBox.AccessibleDescription, "Text", TextCompare: false) == 0, comboBox.Text, RuntimeHelpers.GetObjectValue(comboBox.SelectedValue))));
					}
				}
				if (((control is TextBox) | (control is MaskedTextBox)) && !HT.Contains(control.Name))
				{
					HT.Add(control.Name, control.Text.Trim());
				}
				if (control is uiListControl)
				{
					uiListControl uiListControl2 = (uiListControl)control;
					if (!HT.Contains(uiListControl2.Name))
					{
						HT.Add(control.Name, uiListControl2.SelectedIDs);
					}
				}
				if (control is uiCtrlProductCode)
				{
					uiCtrlProductCode uiCtrlProductCode2 = (uiCtrlProductCode)control;
					if (!HT.ContainsKey(uiCtrlProductCode2.Name))
					{
						HT.Add(control.Name, uiCtrlProductCode2.ProductCode);
					}
				}
				if (control is uiCtrlCustomerCode)
				{
					uiCtrlCustomerCode uiCtrlCustomerCode2 = (uiCtrlCustomerCode)control;
					if (!HT.ContainsKey(uiCtrlCustomerCode2.Name))
					{
						HT.Add(control.Name, uiCtrlCustomerCode2.txtCustomerCode.Text);
					}
				}
				if (control is uiCtrlInvoiceCode)
				{
					uiCtrlInvoiceCode uiCtrlInvoiceCode2 = (uiCtrlInvoiceCode)control;
					if (!HT.ContainsKey(uiCtrlInvoiceCode2.Name))
					{
						HT.Add(control.Name, uiCtrlInvoiceCode2.txtInvoiceCode.Text);
					}
				}
				if (control is uiCtrlEmployeeCode)
				{
					uiCtrlEmployeeCode uiCtrlEmployeeCode2 = (uiCtrlEmployeeCode)control;
					if (!HT.ContainsKey(uiCtrlEmployeeCode2.Name))
					{
						HT.Add(control.Name, uiCtrlEmployeeCode2.txtEmployeeCode.Text);
					}
				}
				if (control is uiCtrlGLAccount)
				{
					uiCtrlGLAccount uiCtrlGLAccount2 = (uiCtrlGLAccount)control;
					if (!HT.ContainsKey(uiCtrlGLAccount2.Name))
					{
						HT.Add(control.Name, uiCtrlGLAccount2.txtACCode.Text);
					}
				}
				if (control is DateTimePicker)
				{
					DateTimePicker dateTimePicker = (DateTimePicker)control;
					if (!HT.Contains(dateTimePicker.Name))
					{
						HT.Add(dateTimePicker.Name, dateTimePicker.Value);
					}
				}
				if (control is ListBox)
				{
					ListBox listBox = (ListBox)control;
					if (!HT.Contains(listBox.Name))
					{
						HT.Add(listBox.Name, GetSelectedIDs(listBox));
					}
				}
			}
			return HT;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void AppendProductXListToGrid(EnumProductSearch ProductSearch, string WhereClause = "")
	{
		string empty = string.Empty;
		checked
		{
			try
			{
				string text = default(string);
				switch (ProductSearch)
				{
				case EnumProductSearch.SINGLEPRODUCT:
					text = " Where " + WhereClause;
					text += " AND tblDefProducts.status = 1";
					break;
				case EnumProductSearch.MULTIPLEPRODUCT:
					text = " Where " + ctrlProductSelectionX.WhereString;
					text += " AND tblDefProducts.status = 1";
					break;
				}
				string discType = Conversions.ToString(9);
				DataTable dataTable = new DataTable();
				dataTable = (DataTable)grdProductsX.DataSource;
				long discValue = default(long);
				DataTable productListToAppend = new DiscountDAL().GetProductListToAppend(intPKDiscountId, discType, discValue, text);
				if (productListToAppend.Rows.Count == 0)
				{
					ModUtlGlobalFunctions.ShowErrorMessage("Please select Line Item");
					return;
				}
				int num = productListToAppend.Rows.Count - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					DataRow dataRow = dataTable.Rows.Find(productListToAppend.Rows[num2]["Product Item Id"].ToString());
					if (dataRow == null)
					{
						dataRow = dataTable.NewRow();
						dataRow["Line Item"] = productListToAppend.Rows[num2]["Line Item"].ToString();
						dataRow["SelectMe"] = true;
						dataRow["Product ID"] = productListToAppend.Rows[num2]["Product ID"].ToString();
						dataRow["Product Number"] = productListToAppend.Rows[num2]["Product Number"].ToString();
						dataRow["Product Name"] = productListToAppend.Rows[num2]["Product Name"].ToString();
						dataRow["Discount"] = 100;
						dataRow["Discount Type"] = 9;
						dataRow["Select Product ItemID"] = RuntimeHelpers.GetObjectValue(Interaction.IIf((productListToAppend.Rows[num2]["Select Product ItemID"].ToString().Length == 0) | Information.IsDBNull(RuntimeHelpers.GetObjectValue(productListToAppend.Rows[num2]["Select Product ItemID"])), 0, productListToAppend.Rows[num2]["Select Product ItemID"].ToString()));
						dataRow["size"] = productListToAppend.Rows[num2]["size"].ToString();
						dataRow["Combination"] = productListToAppend.Rows[num2]["Combination"].ToString();
						dataRow["Product Item Id"] = productListToAppend.Rows[num2]["Product Item Id"].ToString();
						dataRow["Action"] = productListToAppend.Rows[num2]["Action"].ToString();
						dataRow["Discount Product ID"] = RuntimeHelpers.GetObjectValue(Interaction.IIf((productListToAppend.Rows[num2]["Discount Product ID"].ToString().Length == 0) | Information.IsDBNull(RuntimeHelpers.GetObjectValue(productListToAppend.Rows[num2]["Discount Product ID"])), 0, productListToAppend.Rows[num2]["Discount Product ID"].ToString()));
						dataTable.Rows.Add(dataRow);
					}
					num2++;
				}
				grdProductsX.Refetch();
				ApplyProductXGridSettings();
				Application.DoEvents();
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

	private void GetProductXList(EnumProductSearch ProductSearch, string WhereClause = "")
	{
		string whereClause = string.Empty;
		checked
		{
			try
			{
				switch (ProductSearch)
				{
				case EnumProductSearch.SINGLEPRODUCT:
					whereClause = WhereClause;
					whereClause += " AND tblDefProducts.status = 1";
					break;
				case EnumProductSearch.MULTIPLEPRODUCT:
					whereClause = ctrlProductSelectionX.WhereString;
					whereClause += " AND tblDefProducts.status = 1";
					break;
				}
				DataTable productList = new DiscountDAL().GetProductList(intPKDiscountId, funFilterReserveText(EnumDiscountValue.Buy_X_Get_Y_Free.ToString()).ToString(), 0L, whereClause, "N");
				if (productList.Rows.Count > 0)
				{
					int num = 0;
					int num2 = productList.Rows.Count - 1;
					num = 0;
					while (true)
					{
						int num3 = num;
						int num4 = num2;
						if (num3 > num4)
						{
							break;
						}
						productList.Rows[num]["Discount"] = 100;
						productList.Rows[num]["SelectMe"] = true;
						productList.Rows[num]["Discount Type"] = 9;
						num++;
					}
				}
				if (productList.Rows.Count > 0)
				{
					UniqueConstraint constraint = new UniqueConstraint("ProditemID", productList.Columns[10], isPrimaryKey: true);
					productList.Constraints.Add(constraint);
				}
				grdProductsX.DataSource = productList;
				grdProductsX.RetrieveStructure();
				Application.DoEvents();
				ApplyProductXGridSettings();
				Application.DoEvents();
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

	public void ApplyProductXGridSettings()
	{
		try
		{
			grdProductsX.RootTable.Columns[5].FormatString = "";
			grdProductsX.RootTable.Columns[10].FormatString = "";
			if (Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("product_code_only")))
			{
				grdProductsX.RootTable.Columns[8].Visible = false;
				grdProductsX.RootTable.Columns[9].Visible = false;
			}
			grdProductsX.RootTable.Columns[5].Visible = false;
			grdProductsX.RootTable.Columns[2].Visible = false;
			grdProductsX.RootTable.Columns[7].Visible = false;
			grdProductsX.RootTable.Columns[10].Visible = false;
			grdProductsX.RootTable.Columns[12].Visible = false;
			grdProductsX.RootTable.Columns[11].Visible = false;
			grdProductsX.RootTable.Columns[10].Visible = false;
			grdProductsX.RootTable.Columns[12].Visible = false;
			grdProductsX.RootTable.Columns[0].Width = 100;
			grdProductsX.RootTable.Columns[4].Width = 200;
			grdProductsX.RootTable.Columns[1].Width = 40;
			grdProductsX.RootTable.Columns[3].Width = 100;
			grdProductsX.RootTable.Columns[5].Width = 60;
			grdProductsX.RootTable.Columns[6].Width = 110;
			grdProductsX.RootTable.Columns[8].Width = 60;
			grdProductsX.RootTable.Columns[9].Width = 80;
			grdProductsX.RootTable.Columns[1].Caption = "";
			grdProductsX.AllowEdit = InheritableBoolean.True;
			grdProductsX.RootTable.Columns[1].EditType = EditType.CheckBox;
			grdProductsX.RootTable.Columns[0].EditType = EditType.NoEdit;
			grdProductsX.RootTable.Columns[4].EditType = EditType.NoEdit;
			grdProductsX.RootTable.Columns[3].EditType = EditType.NoEdit;
			grdProductsX.RootTable.Columns[8].EditType = EditType.NoEdit;
			grdProductsX.RootTable.Columns[9].EditType = EditType.NoEdit;
			if (grdProductsX.RootTable.Columns.Count == 14)
			{
				grdProductsX.RootTable.Columns[13].Visible = false;
			}
			grdProductsX.RootTable.Columns[6].EditType = EditType.DropDownList;
			grdProductsX.RootTable.Columns[6].HasValueList = true;
			grdProductsX.RootTable.Columns[6].EditType = EditType.NoEdit;
			DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetDiscTypeList.ToString()], "");
			grdProductsX.RootTable.Columns[6].ValueList.PopulateValueList(filterDataFromDataTable, "Discount Type ID", "Discount Type Name");
			grdProductsX.RootTable.Columns[5].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
			grdProductsX.RootTable.Columns[0].FilterEditType = FilterEditType.TextBox;
			grdProductsX.RootTable.Columns[4].FilterEditType = FilterEditType.TextBox;
			grdProductsX.RootTable.Columns[3].FilterEditType = FilterEditType.TextBox;
			grdProductsX.RootTable.Columns[8].FilterEditType = FilterEditType.TextBox;
			grdProductsX.RootTable.Columns[9].FilterEditType = FilterEditType.TextBox;
			grdProductsX.RootTable.Columns[1].FilterEditType = FilterEditType.NoEdit;
			grdProductsX.RootTable.Columns[5].EditType = EditType.NoEdit;
			grdProductsX.RootTable.Columns[13].Visible = false;
			grdProductsX.RootTable.Columns[15].Visible = false;
			grdProductsX.RootTable.Columns[14].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdProductsX.RootTable.Columns[14].EditType = EditType.NoEdit;
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, grdProductsX.Name, grdProductsX);
			grdProductsX.TotalRow = InheritableBoolean.False;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private string funFilterReserveText(string Txt)
	{
		string text = default(string);
		try
		{
			text = Strings.Replace(Txt, "_", " ", 1, -1, CompareMethod.Text);
			text = text;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		return text;
	}

	private void FillModal()
	{
		try
		{
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private string GetSelectedIDs(ListBox lst)
	{
		try
		{
			string text = string.Empty;
			foreach (object selectedItem in lst.SelectedItems)
			{
				object objectValue = RuntimeHelpers.GetObjectValue(selectedItem);
				if (objectValue is DataRowView)
				{
					DataRowView dataRowView = (DataRowView)objectValue;
					text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text, Interaction.IIf(text.Length > 0, ",", "")), dataRowView.Row[dataRowView.Row.Table.Columns[lst.ValueMember].ColumnName]));
				}
				else if (objectValue is string)
				{
					string right = Conversions.ToString(objectValue);
					text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text, Interaction.IIf(text.Length > 0, ",", "")), right));
				}
			}
			return text;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void LoadTemplateX()
	{
		try
		{
			if (intPKDiscountId == 0)
			{
				return;
			}
			string empty = string.Empty;
			empty = "Select * From tblDiscountTemplateMain Where discount_id = " + Conversions.ToString(intPKDiscountId) + " and Report_Reference='X'";
			DataTable dataTable = new DALReports().GetDataTable(empty);
			if ((ctrlProductSelectionX != null && dataTable.Rows.Count != 0) ? true : false)
			{
				ctrlProductSelectionX.lstLineItems.SelectItemsByIDs(Conversions.ToString(dataTable.Rows[0]["LINE_ITEM"]));
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataTable.Rows[0]["BASIC_ADVANCE_QUERY_TYPE_FLAG"], 0, TextCompare: false))
				{
					ctrlProductSelectionX.lstCategory.SelectItemsByIDs(Conversions.ToString(dataTable.Rows[0]["CATEGORY"]));
					ctrlProductSelectionX.lstProductGroup.SelectItemsByIDs(Conversions.ToString(dataTable.Rows[0]["GROUPS"]));
					ctrlProductSelectionX.lstProductVar4.SelectItemsByIDs(Conversions.ToString(dataTable.Rows[0]["PRODUCT_BASE_ATTRIBUTE_1"]));
					ctrlProductSelectionX.lstProductVar1.SelectItemsByIDs(Conversions.ToString(dataTable.Rows[0]["PRODUCT_BASE_ATTRIBUTE_2"]));
					ctrlProductSelectionX.tbProductAttributes.SelectedTab = ctrlProductSelectionX.TabPgBasic;
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataTable.Rows[0]["BASIC_ADVANCE_QUERY_TYPE_FLAG"], 1, TextCompare: false))
				{
					ctrlProductSelectionX.tbProductAttributes.SelectedTab = ctrlProductSelectionX.TabPgAdvance;
					ctrlProductSelectionX.txtComments.Text = Conversions.ToString(dataTable.Rows[0]["ADVANCE_COMMENTS"]);
					ctrlProductSelectionX.WhereString = Conversions.ToString(dataTable.Rows[0]["ADVANCE_QUERY"]);
				}
				else
				{
					ctrlProductSelectionX.tbProductAttributes.SelectedTab = ctrlProductSelectionX.tabpgSelectedProducts;
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void PoulateProducts()
	{
		try
		{
			grdProductsX.DataSource = null;
			DataTable dataTable = new DiscountDAL().ReadProductListForXandY(intPKDiscountId, "N");
			if (grdProductsX.RecordCount < 1)
			{
				UniqueConstraint constraint = new UniqueConstraint("ProditemID", dataTable.Columns[10], isPrimaryKey: true);
				dataTable.Constraints.Add(constraint);
				grdProductsX.DataSource = dataTable;
				grdProductsX.RetrieveStructure();
				ApplyProductXGridSettings();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void chkSelectAllProdinGridX_CheckedChanged(object sender, EventArgs e)
	{
		Cursor = Cursors.WaitCursor;
		Application.DoEvents();
		ModUtlGlobalFunctions.ShowProgressBar("Please wait.....", this);
		try
		{
			if (grdProductsX.RowCount == 0)
			{
				return;
			}
			DataTable dataTable = new DataTable();
			dataTable = (DataTable)grdProductsX.DataSource;
			if (!chkSelectAllProdinGridX.Checked)
			{
				foreach (DataRow row in dataTable.Rows)
				{
					row["SelectMe"] = false;
				}
			}
			else
			{
				foreach (DataRow row2 in dataTable.Rows)
				{
					row2["SelectMe"] = true;
				}
			}
			grdProductsX.Refetch();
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
			Cursor = Cursors.Default;
		}
	}

	private void btnSKULoader_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				if (OpenFileDialog1.ShowDialog() != DialogResult.OK)
				{
					return;
				}
				DataTable dataTable = LoadItemsFromFile_Fast(OpenFileDialog1.FileName);
				DataTable dataTable2 = new DataTable();
				if (dataTable2.Columns.Count <= 0)
				{
					DataColumn dataColumn = new DataColumn();
					dataColumn.DataType = typeof(string);
					if (!dataTable2.Columns.Contains("Line Item"))
					{
						dataColumn.ColumnName = "Line Item";
						dataTable2.Columns.Add(dataColumn);
					}
					DataColumn dataColumn2 = new DataColumn();
					dataColumn2.DataType = typeof(bool);
					if (!dataTable2.Columns.Contains("SelectMe"))
					{
						dataColumn2.ColumnName = "SelectMe";
						dataTable2.Columns.Add(dataColumn2);
					}
					DataColumn column = new DataColumn("Product ID", typeof(int));
					dataTable2.Columns.Add(column);
					DataColumn column2 = new DataColumn("Product Number", typeof(string));
					dataTable2.Columns.Add(column2);
					DataColumn column3 = new DataColumn("Product Name", typeof(string));
					dataTable2.Columns.Add(column3);
					DataColumn column4 = new DataColumn("Discount", typeof(double));
					dataTable2.Columns.Add(column4);
					DataColumn column5 = new DataColumn("Discount Type", typeof(string));
					dataTable2.Columns.Add(column5);
					DataColumn column6 = new DataColumn("Select Product ItemID", typeof(int));
					dataTable2.Columns.Add(column6);
					DataColumn column7 = new DataColumn("size", typeof(string));
					dataTable2.Columns.Add(column7);
					DataColumn column8 = new DataColumn("Combination", typeof(string));
					dataTable2.Columns.Add(column8);
					DataColumn column9 = new DataColumn("Product Item Id", typeof(int));
					dataTable2.Columns.Add(column9);
					DataColumn column10 = new DataColumn("Action", typeof(string));
					dataTable2.Columns.Add(column10);
					DataColumn column11 = new DataColumn("Discount Product ID", typeof(int));
					dataTable2.Columns.Add(column11);
					DataColumn column12 = new DataColumn("DiscountCategory", typeof(string));
					dataTable2.Columns.Add(column12);
					DataColumn column13 = new DataColumn("RetailPrice", typeof(double));
					dataTable2.Columns.Add(column13);
					DataColumn column14 = new DataColumn("IsNegativePrice", typeof(int));
					dataTable2.Columns.Add(column14);
				}
				ModUtlGlobalFunctions.EndProgressBar();
				ModUtlGlobalFunctions.ShowProgressBar(ModUtlGlobalFunctions.GetMessageString("gMsgAddingProdInGrid"), this);
				Application.DoEvents();
				DataTable dataTable3 = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSKUList.ToString()]).Copy();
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
					LineItemDAL lineItemDAL = new LineItemDAL();
					DataRow[] array = dataTable3.Select("[Product Item ID] = " + dataTable.Rows[num2]["Product_Item_Id"].ToString());
					if (array != null && array.Length > 0)
					{
						DataRow[] array2 = array;
						foreach (DataRow dataRow in array2)
						{
							if (dataRow != null)
							{
								DataRow dataRow2 = dataTable2.NewRow();
								dataRow2["Line Item"] = RuntimeHelpers.GetObjectValue(GetLineItemName(Conversions.ToInteger(dataRow["Line Item ID"].ToString()))[0]);
								dataRow2["SelectMe"] = true;
								dataRow2["Product ID"] = dataRow["Product ID"].ToString();
								dataRow2["Product Number"] = dataRow["Product Code"].ToString();
								dataRow2["Product Name"] = dataRow["Product Name"].ToString();
								dataRow2["Discount"] = Conversion.Val(RuntimeHelpers.GetObjectValue(dataTable.Rows[num2]["Quantity"]));
								dataRow2["Discount Type"] = 9;
								dataRow2["Select Product ItemID"] = 0;
								dataRow2["size"] = dataRow["size"].ToString();
								dataRow2["Combination"] = dataRow["Combinition"].ToString();
								dataRow2["Product Item Id"] = dataRow["Product Item Id"].ToString();
								dataRow2["Action"] = "";
								dataRow2["Discount Product ID"] = 0;
								dataRow2["DiscountCategory"] = "N";
								dataRow2["RetailPrice"] = RuntimeHelpers.GetObjectValue(dataRow["Price"]);
								dataTable2.Rows.Add(dataRow2);
								dataTable2.Columns["IsNegativePrice"].Expression = "Iif(isnull([RetailPrice],0) - isnull([Discount],0)<0,1,0) ";
							}
						}
					}
					num2++;
				}
				dataTable2 = RemoveDuplicateRows(dataTable2, "Product Number");
				grdProductsX.DataSource = dataTable2;
				grdProductsX.RetrieveStructure();
				ApplyProductXGridSettings();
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
	}

	public DataTable LoadItemsFromFile_Fast(string strPath)
	{
		int num = 0;
		checked
		{
			try
			{
				string text = "Following products are not defined in system...\r\n\r\n";
				DataTable dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSKUList.ToString()]).Copy();
				bool flag = false;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("RFIDEnabled").Trim().ToUpper(), "TRUE", TextCompare: false) == 0)
				{
					string strSql = "Select isnull(RFIDShop,0) RFIDShop from tblDefShops where shop_id =" + Conversions.ToString(global::Utility.Utility.gintShopIDforDAL) + "";
					DataRow dataRow = new DALReports().ReturnDataRow(strSql);
					if (dataRow != null)
					{
						flag = Convert.ToBoolean(RuntimeHelpers.GetObjectValue(dataRow["RFIDShop"]));
					}
					if (flag)
					{
						DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable, "Isnull(RFIDProduct,0) = 0 ");
						dataTable = filterDataFromDataTable.ToTable();
					}
				}
				UniqueConstraint constraint = new UniqueConstraint("Product Code", dataTable.Columns["Product Code"], isPrimaryKey: true);
				dataTable.Constraints.Add(constraint);
				string[] array = new string[4];
				DataTable dataTable2 = new DataTable();
				DataColumn column = new DataColumn("Product_Item_Id");
				DataColumn column2 = new DataColumn("ProductCode");
				DataColumn column3 = new DataColumn("ProductName");
				DataColumn column4 = new DataColumn("Quantity", typeof(double));
				DataColumn column5 = new DataColumn("Cost", typeof(double));
				dataTable2.Columns.Add(column);
				dataTable2.Columns.Add(column2);
				dataTable2.Columns.Add(column3);
				dataTable2.Columns.Add(column4);
				dataTable2.Columns.Add(column5);
				string[] array2 = File.ReadAllLines(strPath);
				Application.DoEvents();
				Application.DoEvents();
				int num2 = array2.Length - 1;
				int num3 = 0;
				while (true)
				{
					int num4 = num3;
					int num5 = num2;
					if (num4 > num5)
					{
						break;
					}
					Application.DoEvents();
					Application.DoEvents();
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(array2[num3], "", TextCompare: false) != 0)
					{
						string[] array3 = array2[num3].Split(',');
						if (array3.Length >= 1)
						{
							if (array3[0].Contains("-"))
							{
								array = array3[0].Split('-');
							}
							else
							{
								try
								{
									Array.Resize(ref array, 3);
									array[0] = array3[0];
									array[1] = "999";
									array[2] = "999";
								}
								catch (Exception ex)
								{
									ProjectData.SetProjectError(ex);
									Exception ex2 = ex;
									text = text + Environment.NewLine + array3[0] + Environment.NewLine;
									ProjectData.ClearProjectError();
									goto IL_0521;
								}
							}
							DataRow dataRow2 = dataTable2.NewRow();
							if (array3[0].Contains("="))
							{
								array3[0] = array3[0].Remove(array3[0].IndexOf("="));
							}
							DataRow dataRow3 = dataTable.Rows.Find(array3[0]);
							if (dataRow3 == null)
							{
								DataRow[] array4;
								try
								{
									array4 = dataTable.Select("[Customer SKU Code]='" + array3[0] + "'");
								}
								catch (Exception ex3)
								{
									ProjectData.SetProjectError(ex3);
									Exception ex4 = ex3;
									text = text + Environment.NewLine + array3[0] + Environment.NewLine;
									ProjectData.ClearProjectError();
									goto IL_0521;
								}
								if (array4.Length == 0)
								{
									array4 = dataTable.Select("[Customer SKU Code 2]='" + array3[0] + "'");
									if (array4.Length == 0)
									{
										array4 = dataTable.Select("[Customer SKU Code 3]='" + array3[0] + "'");
									}
									if (array4.Length == 0)
									{
										array4 = dataTable.Select("[Customer SKU Code 4]='" + array3[0] + "'");
									}
									if (array4.Length == 0)
									{
										array4 = dataTable.Select("[Customer SKU Code 5]='" + array3[0] + "'");
									}
								}
								if (array4.Length != 0)
								{
									dataRow3 = array4[0];
								}
							}
							if (dataRow3 != null)
							{
								dataRow2["Product_Item_Id"] = RuntimeHelpers.GetObjectValue(dataRow3["Product Item ID"]);
								dataRow2["ProductCode"] = RuntimeHelpers.GetObjectValue(dataRow3["Product Code"]);
								dataRow2["ProductName"] = RuntimeHelpers.GetObjectValue(dataRow3["Product Name"]);
								dataRow2["Quantity"] = Conversion.Val("100");
								try
								{
									if (array3.Length == 3 && Versioned.IsNumeric(array3[2]))
									{
										dataRow2["Cost"] = Conversion.Val(array3[2]);
									}
								}
								catch (Exception ex5)
								{
									ProjectData.SetProjectError(ex5);
									Exception ex6 = ex5;
									ProjectData.ClearProjectError();
								}
								dataTable2.Rows.Add(dataRow2);
								num = num3;
							}
							else
							{
								text = text + Environment.NewLine + array3[0] + Environment.NewLine;
							}
						}
					}
					goto IL_0521;
					IL_0521:
					num3++;
				}
				Application.DoEvents();
				Application.DoEvents();
				return dataTable2;
			}
			catch (Exception ex7)
			{
				ProjectData.SetProjectError(ex7);
				Exception ex8 = ex7;
				throw ex8;
			}
			finally
			{
			}
		}
	}

	public DataTable RemoveDuplicateRows(DataTable dTable, string colName)
	{
		Hashtable hashtable = new Hashtable();
		ArrayList arrayList = new ArrayList();
		foreach (DataRow row2 in dTable.Rows)
		{
			if (hashtable.Contains(RuntimeHelpers.GetObjectValue(row2[colName])))
			{
				arrayList.Add(row2);
			}
			else
			{
				hashtable.Add(RuntimeHelpers.GetObjectValue(row2[colName]), string.Empty);
			}
		}
		foreach (DataRow item in arrayList)
		{
			dTable.Rows.Remove(item);
		}
		return dTable;
	}

	private DataRow GetLineItemName(int Id)
	{
		DataRow result = default(DataRow);
		try
		{
			string strSql = "Select field_name as [Line Item Name] from tblDefLineItems where line_item_id = " + Conversions.ToString(Id);
			DataRow dataRow = new DALReports().ReturnDataRow(strSql);
			if (dataRow != null)
			{
				result = dataRow;
				return result;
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

	private void txtQtyOfX_TextChanged(object sender, EventArgs e)
	{
	}
}
