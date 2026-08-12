using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Candela.My;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Candela;

[DesignerGenerated]
public class frmSTRLoaderByGRN : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("dtpTo")]
	private DateTimePicker _dtpTo;

	[AccessedThroughProperty("dtpFrom")]
	private DateTimePicker _dtpFrom;

	[AccessedThroughProperty("btnFilter")]
	private Button _btnFilter;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("btnClose")]
	private Button _btnClose;

	[AccessedThroughProperty("btnOK")]
	private Button _btnOK;

	private int intShopID;

	private string strShopName;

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

	internal virtual DateTimePicker dtpTo
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpTo = value;
		}
	}

	internal virtual DateTimePicker dtpFrom
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpFrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpFrom = value;
		}
	}

	internal virtual Button btnFilter
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnFilter;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnFilter_Click;
			if (_btnFilter != null)
			{
				_btnFilter.Click -= value2;
			}
			_btnFilter = value;
			if (_btnFilter != null)
			{
				_btnFilter.Click += value2;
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
			RowActionEventHandler value2 = grdAllRecords_RowDoubleClick;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.RowDoubleClick -= value2;
			}
			_grdAllRecords = value;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.RowDoubleClick += value2;
			}
		}
	}

	internal virtual Button btnClose
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnClose;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnClose_Click;
			if (_btnClose != null)
			{
				_btnClose.Click -= value2;
			}
			_btnClose = value;
			if (_btnClose != null)
			{
				_btnClose.Click += value2;
			}
		}
	}

	internal virtual Button btnOK
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnOK;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnOK_Click;
			if (_btnOK != null)
			{
				_btnOK.Click -= value2;
			}
			_btnOK = value;
			if (_btnOK != null)
			{
				_btnOK.Click += value2;
			}
		}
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
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.btnClose = new System.Windows.Forms.Button();
		this.btnOK = new System.Windows.Forms.Button();
		this.btnFilter = new System.Windows.Forms.Button();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.Label2 = new System.Windows.Forms.Label();
		this.Label1 = new System.Windows.Forms.Label();
		this.dtpTo = new System.Windows.Forms.DateTimePicker();
		this.dtpFrom = new System.Windows.Forms.DateTimePicker();
		this.GroupBox1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.SuspendLayout();
		this.GroupBox1.Controls.Add(this.btnClose);
		this.GroupBox1.Controls.Add(this.btnOK);
		this.GroupBox1.Controls.Add(this.btnFilter);
		this.GroupBox1.Controls.Add(this.grdAllRecords);
		this.GroupBox1.Controls.Add(this.Label2);
		this.GroupBox1.Controls.Add(this.Label1);
		this.GroupBox1.Controls.Add(this.dtpTo);
		this.GroupBox1.Controls.Add(this.dtpFrom);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		System.Drawing.Point location = new System.Drawing.Point(13, 13);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		System.Drawing.Size size = new System.Drawing.Size(717, 515);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 0;
		this.GroupBox1.TabStop = false;
		this.GroupBox1.Text = "STR Loader By GRN";
		System.Windows.Forms.Button button = this.btnClose;
		location = new System.Drawing.Point(358, 486);
		button.Location = location;
		this.btnClose.Name = "btnClose";
		System.Windows.Forms.Button button2 = this.btnClose;
		size = new System.Drawing.Size(75, 23);
		button2.Size = size;
		this.btnClose.TabIndex = 10;
		this.btnClose.Text = "Close";
		this.btnClose.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button3 = this.btnOK;
		location = new System.Drawing.Point(264, 486);
		button3.Location = location;
		this.btnOK.Name = "btnOK";
		System.Windows.Forms.Button button4 = this.btnOK;
		size = new System.Drawing.Size(75, 23);
		button4.Size = size;
		this.btnOK.TabIndex = 9;
		this.btnOK.Text = "OK";
		this.btnOK.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button5 = this.btnFilter;
		location = new System.Drawing.Point(521, 40);
		button5.Location = location;
		this.btnFilter.Name = "btnFilter";
		System.Windows.Forms.Button button6 = this.btnFilter;
		size = new System.Drawing.Size(75, 23);
		button6.Size = size;
		this.btnFilter.TabIndex = 8;
		this.btnFilter.Text = "Search";
		this.btnFilter.UseVisualStyleBackColor = true;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.EmptyRows = true;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(14, 78);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(679, 406);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 7;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label = this.Label2;
		location = new System.Drawing.Point(302, 44);
		label.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label2 = this.Label2;
		size = new System.Drawing.Size(26, 13);
		label2.Size = size;
		this.Label2.TabIndex = 3;
		this.Label2.Text = "To :";
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label1;
		location = new System.Drawing.Point(92, 44);
		label3.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label4 = this.Label1;
		size = new System.Drawing.Size(36, 13);
		label4.Size = size;
		this.Label1.TabIndex = 2;
		this.Label1.Text = "From :";
		this.dtpTo.CustomFormat = "dd/MMM/yyyy";
		this.dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpTo;
		location = new System.Drawing.Point(378, 44);
		dateTimePicker.Location = location;
		this.dtpTo.Name = "dtpTo";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpTo;
		size = new System.Drawing.Size(113, 20);
		dateTimePicker2.Size = size;
		this.dtpTo.TabIndex = 1;
		this.dtpFrom.CustomFormat = "dd/MMM/yyyy";
		this.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpFrom;
		location = new System.Drawing.Point(157, 40);
		dateTimePicker3.Location = location;
		this.dtpFrom.Name = "dtpFrom";
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtpFrom;
		size = new System.Drawing.Size(113, 20);
		dateTimePicker4.Size = size;
		this.dtpFrom.TabIndex = 0;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(742, 540);
		this.ClientSize = size;
		this.Controls.Add(this.GroupBox1);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmSTRLoaderByGRN";
		this.ShowInTaskbar = false;
		this.Text = "STR Loader By GRN";
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.ResumeLayout(false);
	}

	public frmSTRLoaderByGRN()
	{
		base.Load += frmSTRLoaderByGRN_Load;
		__ENCAddToList(this);
		InitializeComponent();
		grdAllRecords.ColumnButtonClick += grdAllRecords_ColumnButtonClick;
	}

	public frmSTRLoaderByGRN(object ShopID, object ShopName)
		: this()
	{
		intShopID = Conversions.ToInteger(ShopID);
		strShopName = Conversions.ToString(ShopName);
	}

	private void ResetControls()
	{
		dtpTo.Value = DateAndTime.Now;
		dtpFrom.Value = DateAndTime.DateAdd(DateInterval.Day, -7.0, dtpTo.Value);
	}

	private void FillGrid()
	{
		string text = "SELECT distinct convert(datetime ,  left(dbo.tblProductionInventory.transaction_date , 11))   AS [GRN Date],  dbo.tblProductionInventory.Batch_No AS [Batch No], dbo.tblSupplierInvoice.invoice_no AS [Invoice No], dbo.tblDefSuppliers.field_name AS Supplier    FROM         dbo.tblProductionInventory INNER JOIN  dbo.tblSupplierInvoice ON dbo.tblProductionInventory.shop_id = dbo.tblSupplierInvoice.shop_id AND  dbo.tblProductionInventory.Batch_No = dbo.tblSupplierInvoice.batch_no INNER JOIN  dbo.tblDefSuppliers ON dbo.tblSupplierInvoice.supplier_id = dbo.tblDefSuppliers.supplier_id  where convert(datetime ,  left(dbo.tblProductionInventory.transaction_date , 11)) between  '" + Strings.Format(dtpFrom.Value, "yyyy-MM-dd") + "' and '" + Strings.Format(dtpTo.Value, "yyyy-MM-dd") + "'  and dbo.tblSupplierInvoice.shop_id = " + Conversions.ToString(intShopID);
		text += " and Invoice_no <> 'ClosingInv' AND (tblProductionInventory.batch_type <> N'Return')";
		DataTable dataTable = new DALReports().GetDataTable(text);
		dataTable.Columns.Add("Print", typeof(string));
		foreach (DataRow row in dataTable.Rows)
		{
			row["Print"] = "Print";
		}
		grdAllRecords.DataSource = dataTable;
		grdAllRecords.RetrieveStructure();
		grdAllRecords.RootTable.Columns[1].FormatString = "";
		grdAllRecords.RootTable.Columns[0].FormatString = "dd/MMM/yyyy";
		GridEXColumn gridEXColumn = grdAllRecords.RootTable.Columns["Print"];
		gridEXColumn.Selectable = true;
		gridEXColumn.ButtonStyle = ButtonStyle.ButtonCell;
		gridEXColumn.ButtonDisplayMode = CellButtonDisplayMode.Always;
		gridEXColumn.Visible = true;
		gridEXColumn.Width = 120;
		GridEXRow[] rows = grdAllRecords.GetRows();
		foreach (GridEXRow gridEXRow in rows)
		{
			if (gridEXRow.DataRow != null)
			{
				gridEXRow.Cells["Print"].FormatStyle = new GridEXFormatStyle();
				gridEXRow.Cells["Print"].FormatStyle.BackColor = Color.LightBlue;
			}
		}
		grdAllRecords.Font = new Font("Microsoft Sans Serif", 10f, FontStyle.Regular, GraphicsUnit.Point, 0);
		grdAllRecords.RootTable.RowHeight = 40;
		grdAllRecords.HeaderFormatStyle.FontSize = 13f;
	}

	private void grdAllRecords_ColumnButtonClick(object sender, ColumnActionEventArgs e)
	{
		if (Operators.CompareString(e.Column.Key, "Print", TextCompare: false) != 0)
		{
			return;
		}
		GridEXRow row = grdAllRecords.GetRow();
		if ((row != null && row.DataRow != null) ? true : false)
		{
			int num = Convert.ToInt32(RuntimeHelpers.GetObjectValue(row.Cells["Batch No"].Value));
			string value = row.Cells["Invoice No"].Value.ToString();
			DateTime dateTime = Convert.ToDateTime(RuntimeHelpers.GetObjectValue(row.Cells["GRN Date"].Value));
			string value2 = row.Cells["Supplier"].Value.ToString();
			string value3 = MyProject.Forms.frmMasterSTROneToOne.cboFromShop.Text.Split(']')[1].Trim();
			Hashtable hashtable = new Hashtable();
			hashtable.Add("ReportPath", "\\Stock Reports\\STRReportGRN.rdlc");
			hashtable.Add("BatchNo", num);
			hashtable.Add("InvoiceNo", value);
			hashtable.Add("shopId", intShopID);
			hashtable.Add("ShopName", value3);
			hashtable.Add("UserName", ModUtlVariables.gObjUserInfo.UserName);
			hashtable.Add("GRNDate", dateTime.ToString("dd/MMM/yyyy"));
			hashtable.Add("Supplier", value2);
			if (string.IsNullOrEmpty(ModUtlVariables.gObjUserInfo.ShopInfo.shopAddress))
			{
				hashtable.Add("ShopAddress", " ");
			}
			else
			{
				hashtable.Add("ShopAddress", ModUtlVariables.gObjUserInfo.ShopInfo.shopAddress);
			}
			ReportViewerFor2005 reportViewerFor = new ReportViewerFor2005();
			reportViewerFor.Print = false;
			reportViewerFor.paramlist = hashtable;
			reportViewerFor.InvoiceType = "STRReportGRN";
			reportViewerFor.ShowDialog();
			reportViewerFor.HideDetail = false;
			reportViewerFor.Dispose();
		}
	}

	private DataTable GetProductList()
	{
		if (grdAllRecords.RowCount > 0)
		{
			int num = Conversions.ToInteger(grdAllRecords.GetRow().Cells[1].Value);
			string strSql = "SELECT     NULL AS [sr no], '' AS product_pic, Prod.Product_code PrdCode, Prod.item_name PrdName, Prod_Inv.Product_Item_ID [PrdItemID], Sizes.field_code AS [sizecode],  Sizes.field_name AS [sizename], Prd_Item.Size_ID sizeid, Prd_Item.Combinition_id colorid, Color.field_code AS [colorcode], Color.field_name AS [colorname], convert(money,0)  AS [Source Qty], Prod_Inv.transfer_quantity AS [" + strShopName + "], null as [" + strShopName + "-Prev Bal],  Prod_Inv.transfer_quantity AS [Total Order Qty], convert(money,0) AS [Src.Bal Qty], Convert(varchar, Prod_Inv.Batch_No) AS [Batch No]  FROM         tblProductionInventory AS Prod_Inv INNER JOIN  tblProductItem AS Prd_Item ON Prod_Inv.Product_Item_ID = Prd_Item.Product_Item_ID INNER JOIN  tblDefProducts AS Prod ON Prd_Item.Product_ID = Prod.product_id INNER JOIN  tblDefSizes AS Sizes ON Prd_Item.Size_ID = Sizes.size_id INNER JOIN  tblDefCombinitions AS Color ON Prd_Item.Combinition_id = Color.combinition_id  Where Prod_Inv.Batch_No = " + Conversions.ToString(num) + " and Prod_Inv.Shop_ID = " + Conversions.ToString(intShopID) + " and Prod_Inv.batch_type <> 'Return'";
			return new DALReports().GetDataTable(strSql);
		}
		return null;
	}

	private void frmSTRLoaderByGRN_Load(object sender, EventArgs e)
	{
		try
		{
			Icon = Icon.FromHandle(((Bitmap)ModUtlVariables.gobjMyImageListForOperationBar.Images["Candela2"]).GetHicon());
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
		ResetControls();
		FillGrid();
	}

	private void btnFilter_Click(object sender, EventArgs e)
	{
		FillGrid();
	}

	private void grdAllRecords_RowDoubleClick(object sender, RowActionEventArgs e)
	{
		DataTable productList = GetProductList();
		Tag = productList;
		DialogResult = DialogResult.OK;
	}

	private void btnOK_Click(object sender, EventArgs e)
	{
		DataTable productList = GetProductList();
		Tag = productList;
		DialogResult = DialogResult.OK;
	}

	private void btnClose_Click(object sender, EventArgs e)
	{
		DialogResult = DialogResult.Cancel;
	}
}
