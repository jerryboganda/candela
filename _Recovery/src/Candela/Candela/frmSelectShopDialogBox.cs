using System;
using System.Collections.Generic;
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
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmSelectShopDialogBox : Form
{
	public enum GridShopList
	{
		Checked,
		ShopID,
		ShopCode,
		ShopName,
		CurrencyName
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TableLayoutPanel1")]
	private TableLayoutPanel _TableLayoutPanel1;

	[AccessedThroughProperty("OK_Button")]
	private Button _OK_Button;

	[AccessedThroughProperty("Cancel_Button")]
	private Button _Cancel_Button;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("grdAllShops")]
	private GridEX _grdAllShops;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	private string ShopID;

	public int Shop_ID;

	public double ShopBaseCurrency;

	public string ShopCurrencySymbol;

	internal virtual TableLayoutPanel TableLayoutPanel1
	{
		[DebuggerNonUserCode]
		get
		{
			return _TableLayoutPanel1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TableLayoutPanel1 = value;
		}
	}

	internal virtual Button OK_Button
	{
		[DebuggerNonUserCode]
		get
		{
			return _OK_Button;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = OK_Button_Click;
			if (_OK_Button != null)
			{
				_OK_Button.Click -= value2;
			}
			_OK_Button = value;
			if (_OK_Button != null)
			{
				_OK_Button.Click += value2;
			}
		}
	}

	internal virtual Button Cancel_Button
	{
		[DebuggerNonUserCode]
		get
		{
			return _Cancel_Button;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Cancel_Button_Click;
			if (_Cancel_Button != null)
			{
				_Cancel_Button.Click -= value2;
			}
			_Cancel_Button = value;
			if (_Cancel_Button != null)
			{
				_Cancel_Button.Click += value2;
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

	internal virtual GridEX grdAllShops
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdAllShops;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grdAllShops = value;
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

	public frmSelectShopDialogBox()
	{
		base.Load += frmSelectShopDialogBox_Load;
		__ENCAddToList(this);
		ShopID = string.Empty;
		Shop_ID = 0;
		ShopBaseCurrency = 1.0;
		ShopCurrencySymbol = "Rs";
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
		this.TableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
		this.OK_Button = new System.Windows.Forms.Button();
		this.Cancel_Button = new System.Windows.Forms.Button();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.grdAllShops = new Janus.Windows.GridEX.GridEX();
		this.Label1 = new System.Windows.Forms.Label();
		this.TableLayoutPanel1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.grdAllShops).BeginInit();
		this.SuspendLayout();
		this.TableLayoutPanel1.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.TableLayoutPanel1.ColumnCount = 2;
		this.TableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50f));
		this.TableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50f));
		this.TableLayoutPanel1.Controls.Add(this.OK_Button, 0, 0);
		this.TableLayoutPanel1.Controls.Add(this.Cancel_Button, 1, 0);
		System.Windows.Forms.TableLayoutPanel tableLayoutPanel = this.TableLayoutPanel1;
		System.Drawing.Point location = new System.Drawing.Point(277, 218);
		tableLayoutPanel.Location = location;
		this.TableLayoutPanel1.Name = "TableLayoutPanel1";
		this.TableLayoutPanel1.RowCount = 1;
		this.TableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50f));
		System.Windows.Forms.TableLayoutPanel tableLayoutPanel2 = this.TableLayoutPanel1;
		System.Drawing.Size size = new System.Drawing.Size(146, 29);
		tableLayoutPanel2.Size = size;
		this.TableLayoutPanel1.TabIndex = 0;
		this.OK_Button.Anchor = System.Windows.Forms.AnchorStyles.None;
		System.Windows.Forms.Button oK_Button = this.OK_Button;
		location = new System.Drawing.Point(3, 3);
		oK_Button.Location = location;
		this.OK_Button.Name = "OK_Button";
		System.Windows.Forms.Button oK_Button2 = this.OK_Button;
		size = new System.Drawing.Size(67, 23);
		oK_Button2.Size = size;
		this.OK_Button.TabIndex = 0;
		this.OK_Button.Text = "OK";
		this.Cancel_Button.Anchor = System.Windows.Forms.AnchorStyles.None;
		this.Cancel_Button.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		System.Windows.Forms.Button cancel_Button = this.Cancel_Button;
		location = new System.Drawing.Point(76, 3);
		cancel_Button.Location = location;
		this.Cancel_Button.Name = "Cancel_Button";
		System.Windows.Forms.Button cancel_Button2 = this.Cancel_Button;
		size = new System.Drawing.Size(67, 23);
		cancel_Button2.Size = size;
		this.Cancel_Button.TabIndex = 1;
		this.Cancel_Button.Text = "Cancel";
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(0, 0);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(400, 376);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 0;
		this.grdAllShops.AutomaticSort = false;
		this.grdAllShops.EmptyRows = true;
		this.grdAllShops.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdAllShops.GroupByBoxVisible = false;
		this.grdAllShops.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX3 = this.grdAllShops;
		location = new System.Drawing.Point(2, 39);
		gridEX3.Location = location;
		this.grdAllShops.Name = "grdAllShops";
		this.grdAllShops.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX4 = this.grdAllShops;
		size = new System.Drawing.Size(429, 172);
		gridEX4.Size = size;
		this.grdAllShops.TabIndex = 43;
		this.grdAllShops.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllShops.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label = this.Label1;
		location = new System.Drawing.Point(12, 9);
		label.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label2 = this.Label1;
		size = new System.Drawing.Size(161, 13);
		label2.Size = size;
		this.Label1.TabIndex = 44;
		this.Label1.Text = "Select Shop for Barcode Printing";
		this.AcceptButton = this.OK_Button;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.CancelButton = this.Cancel_Button;
		size = new System.Drawing.Size(435, 259);
		this.ClientSize = size;
		this.Controls.Add(this.Label1);
		this.Controls.Add(this.grdAllShops);
		this.Controls.Add(this.TableLayoutPanel1);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmSelectShopDialogBox";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Select Shop for BarCode Printing";
		this.TableLayoutPanel1.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		((System.ComponentModel.ISupportInitialize)this.grdAllShops).EndInit();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void OK_Button_Click(object sender, EventArgs e)
	{
		try
		{
			ShopID = string.Empty;
			ShopCurrencySymbol = string.Empty;
			DialogResult = DialogResult.OK;
			GridEXRow[] rows = grdAllShops.GetRows();
			foreach (GridEXRow gridEXRow in rows)
			{
				if (Operators.ConditionalCompareObjectEqual(gridEXRow.Cells[0].Value, "True", TextCompare: false))
				{
					ShopID = ShopID + "," + gridEXRow.Cells[1].Value.ToString();
				}
			}
			ShopID = Strings.Mid(ShopID, 2, ShopID.Length);
			if (Operators.CompareString(ShopID, string.Empty, TextCompare: false) != 0)
			{
				if (IsValidate(ShopID))
				{
					int shop_ID = Conversions.ToInteger(ShopID.Substring(0, 1));
					ShopCurrencySymbol = new MultiCurrencyDAL().GetCurrencySymbol(ShopID);
					ShopBaseCurrency = new ProductBarcodesDAL().GetShopBaseCurrency(shop_ID);
					Shop_ID = shop_ID;
					Close();
				}
				else
				{
					ShopCurrencySymbol = "Rs";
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

	private void Cancel_Button_Click(object sender, EventArgs e)
	{
		DialogResult = DialogResult.Cancel;
		ShopBaseCurrency = 1.0;
		ShopCurrencySymbol = "Rs";
		Close();
	}

	private void frmSelectShopDialogBox_Load(object sender, EventArgs e)
	{
		try
		{
			ModUtlGlobalFunctions.ApplyStyleSheet(this, Name);
			FillGrid();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void FillGrid()
	{
		try
		{
			string empty = string.Empty;
			DataTable dataTable = new DataTable();
			empty = "SELECT  Convert(bit,0) as checked,tblDefShops.Shop_ID,tblDefShops.Shop_Code,tblDefShops.Shop_Name,tblDefCurrency.Currency_Symbol FROM tblDefCurrency INNER JOIN tblShopConfiguration ON tblDefCurrency.Currency_id = tblShopConfiguration.config_value inner join tblDefShops on tblShopConfiguration.Shop_id = tblDefShops.Shop_id WHERE  tblShopConfiguration.config_name = 'Shop_Default_Currency' ";
			dataTable = new DALReports().GetDataTable(empty);
			DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable, "Currency_Symbol <> 'Rs'");
			grdAllShops.DataSource = filterDataFromDataTable;
			grdAllShops.RetrieveStructure();
			ApplyGridSetting();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void ApplyGridSetting()
	{
		try
		{
			grdAllShops.RootTable.Columns[1].Visible = false;
			grdAllShops.RootTable.Columns[0].Width = 50;
			grdAllShops.RootTable.Columns[2].Width = 100;
			grdAllShops.RootTable.Columns[3].Width = 150;
			grdAllShops.RootTable.Columns[4].Width = 100;
			grdAllShops.RootTable.Columns[0].Caption = "";
			grdAllShops.AllowEdit = InheritableBoolean.True;
			grdAllShops.RootTable.Columns[0].EditType = EditType.CheckBox;
			grdAllShops.RootTable.Columns[2].EditType = EditType.NoEdit;
			grdAllShops.RootTable.Columns[3].EditType = EditType.NoEdit;
			grdAllShops.RootTable.Columns[4].EditType = EditType.NoEdit;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private bool IsValidate(string ShopID)
	{
		bool result = default(bool);
		try
		{
			DataTable dataTable = new DataTable();
			object obj = "select distinct config_value from tblShopConfiguration where config_name like 'Shop_Default_Currency' and shop_id IN (" + ShopID + ")";
			dataTable = new DAL.DALReports().GetDataTable(Conversions.ToString(obj));
			if (dataTable.Rows.Count > 1)
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgshophasDiffCurrencies"));
				result = false;
				return result;
			}
			if ((dataTable == null) | (dataTable.Rows.Count == 1))
			{
				dataTable = null;
				obj = string.Empty;
				obj = "SELECT shop_id from tblDefShops where shop_id in (" + ShopID + ") EXCEPT SELECT shop_id from tblShopConfiguration where config_name = 'Shop_Default_Currency' and shop_id in (" + ShopID + ") ";
				dataTable = new DAL.DALReports().GetDataTable(Conversions.ToString(obj));
				if (dataTable.Rows.Count > 0)
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgshophasDiffCurrencies"));
					result = false;
					return result;
				}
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
}
