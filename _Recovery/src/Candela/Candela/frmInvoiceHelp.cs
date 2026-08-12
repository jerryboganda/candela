using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmInvoiceHelp : Form
{
	public enum EnumGridHelp
	{
		InvoiceID,
		InvoiceNo,
		InvoiceAmount,
		InvoiceDate,
		ShopID,
		AjustmentAmount,
		ShopName
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("grdHelp")]
	private GridEX _grdHelp;

	[AccessedThroughProperty("chkAfterClosing")]
	private CheckBox _chkAfterClosing;

	private int _FilterByShopID;

	private int _FilterBySupplierID;

	private DateTime _LastClosingDate;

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

	internal virtual GridEX grdHelp
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdHelp;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = grdHelp_SelectionChanged;
			EventHandler value3 = grdHelp_DoubleClick;
			if (_grdHelp != null)
			{
				_grdHelp.SelectionChanged -= value2;
				_grdHelp.DoubleClick -= value3;
			}
			_grdHelp = value;
			if (_grdHelp != null)
			{
				_grdHelp.SelectionChanged += value2;
				_grdHelp.DoubleClick += value3;
			}
		}
	}

	internal virtual CheckBox chkAfterClosing
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkAfterClosing;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkAfterClosing_CheckedChanged;
			if (_chkAfterClosing != null)
			{
				_chkAfterClosing.CheckedChanged -= value2;
			}
			_chkAfterClosing = value;
			if (_chkAfterClosing != null)
			{
				_chkAfterClosing.CheckedChanged += value2;
			}
		}
	}

	public int FilterByShopID
	{
		get
		{
			return _FilterByShopID;
		}
		set
		{
			_FilterByShopID = value;
		}
	}

	public int FilterBySupplierID
	{
		get
		{
			return _FilterBySupplierID;
		}
		set
		{
			_FilterBySupplierID = value;
		}
	}

	public DateTime LastClosingDate
	{
		get
		{
			return _LastClosingDate;
		}
		set
		{
			_LastClosingDate = value;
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
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.chkAfterClosing = new System.Windows.Forms.CheckBox();
		this.grdHelp = new Janus.Windows.GridEX.GridEX();
		this.GroupBox1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdHelp).BeginInit();
		this.SuspendLayout();
		this.GroupBox1.Controls.Add(this.chkAfterClosing);
		this.GroupBox1.Controls.Add(this.grdHelp);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		System.Drawing.Point location = new System.Drawing.Point(6, 6);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		System.Drawing.Size size = new System.Drawing.Size(401, 280);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 0;
		this.GroupBox1.TabStop = false;
		this.chkAfterClosing.AutoSize = true;
		this.chkAfterClosing.Checked = true;
		this.chkAfterClosing.CheckState = System.Windows.Forms.CheckState.Checked;
		System.Windows.Forms.CheckBox checkBox = this.chkAfterClosing;
		location = new System.Drawing.Point(15, -1);
		checkBox.Location = location;
		this.chkAfterClosing.Name = "chkAfterClosing";
		System.Windows.Forms.CheckBox checkBox2 = this.chkAfterClosing;
		size = new System.Drawing.Size(183, 17);
		checkBox2.Size = size;
		this.chkAfterClosing.TabIndex = 7;
		this.chkAfterClosing.Text = "Display Invoice After Last Closing";
		this.chkAfterClosing.UseVisualStyleBackColor = true;
		this.grdHelp.AllowCardSizing = false;
		this.grdHelp.AllowColumnDrag = false;
		this.grdHelp.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdHelp.AlternatingColors = true;
		this.grdHelp.ControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdHelp.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdHelp.EnterKeyBehavior = Janus.Windows.GridEX.EnterKeyBehavior.None;
		this.grdHelp.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdHelp.GroupByBoxVisible = false;
		this.grdHelp.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdHelp;
		location = new System.Drawing.Point(6, 18);
		gridEX.Location = location;
		this.grdHelp.Name = "grdHelp";
		this.grdHelp.RecordNavigator = true;
		this.grdHelp.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdHelp;
		size = new System.Drawing.Size(389, 256);
		gridEX2.Size = size;
		this.grdHelp.TabIndex = 6;
		this.grdHelp.VisualStyle = Janus.Windows.GridEX.VisualStyle.Office2003;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(415, 290);
		this.ClientSize = size;
		this.Controls.Add(this.GroupBox1);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmInvoiceHelp";
		this.Text = "Invoice Help";
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.grdHelp).EndInit();
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		checked
		{
			try
			{
				grdHelp.AutomaticSort = false;
				grdHelp.RootTable.Columns[0].Visible = false;
				grdHelp.RootTable.Columns[4].Visible = false;
				foreach (GridEXColumn column in grdHelp.RootTable.Columns)
				{
					column.FormatString = string.Empty;
				}
				grdHelp.TotalRow = InheritableBoolean.True;
				int num = grdHelp.RootTable.Columns.Count - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					if (grdHelp.RootTable.Columns[num2].Visible)
					{
						grdHelp.RootTable.Columns[num2].AutoSize();
					}
					num2++;
				}
				grdHelp.RootTable.Columns[5].AggregateFunction = AggregateFunction.Sum;
				grdHelp.RootTable.Columns[5].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdHelp.RootTable.Columns[5].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdHelp.RootTable.Columns[2].AggregateFunction = AggregateFunction.Sum;
				grdHelp.RootTable.Columns[2].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdHelp.RootTable.Columns[2].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdHelp.RootTable.Columns[6].Visible = true;
				grdHelp.RootTable.Columns[5].Visible = false;
				grdHelp.AutomaticSort = true;
				ModUtlGlobalFunctions.ApplyGridCaptions(Name, grdHelp.Name, grdHelp);
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
		}
	}

	public frmInvoiceHelp()
	{
		base.KeyDown += frmInvoiceHelp_KeyDown;
		base.Load += frmCustomerHelp_Load;
		__ENCAddToList(this);
		_FilterByShopID = 0;
		_FilterBySupplierID = 0;
		InitializeComponent();
	}

	private void frmCustomerHelp_Load(object sender, EventArgs e)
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
		grdHelp.TotalRow = InheritableBoolean.False;
		grdHelp.DataSource = null;
		grdHelp.ClearStructure();
		grdHelp.Refresh();
		string text = "select invoice_id as [Invoice ID], invoice_no as [Invoice No], invoice_amount + isnull(adjustment_amount,0) + isnull(sales_tax,0) + isnull(loadingexp,0) + isnull(Freightexp,0) + isnull(OtherExp,0) as [Total Amount],   invoice_date as [Invoice Date], tblSupplierInvoice.shop_id as [Shop ID],adjustment_amount as [Adjustment Amount],tbldefshops.shop_name As [Shop Name] from tblSupplierInvoice inner join tblDefShops on tblDefShops.shop_id = tblSupplierInvoice.shop_id    where supplier_id = '" + Conversions.ToString(_FilterBySupplierID) + "' and payment_mode = '" + global::Utility.Utility.EnumSaleTransactionType.Credit.ToString() + "'";
		if (chkAfterClosing.Checked && DateTime.Compare(_LastClosingDate, Conversions.ToDate("12:00:00 AM")) != 0)
		{
			text = text + " AND (invoice_date > '" + _LastClosingDate.ToString("yyyy-MM-dd") + "')";
		}
		text += " order by invoice_date asc";
		DataTable dataTable = new DALReports().GetDataTable(text);
		grdHelp.DataSource = dataTable;
		grdHelp.RetrieveStructure();
		ApplyGridSettings();
		dataTable = null;
	}

	private void grdHelp_DoubleClick(object sender, EventArgs e)
	{
		Tag = grdHelp.GetRow();
		Close();
	}

	private void grdHelp_KeyUp(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			Tag = grdHelp.GetRow();
			Close();
		}
	}

	private void chkAfterClosing_CheckedChanged(object sender, EventArgs e)
	{
		frmCustomerHelp_Load(RuntimeHelpers.GetObjectValue(sender), e);
	}

	private void frmInvoiceHelp_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.KeyCode == Keys.Escape)
			{
				Close();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void grdHelp_SelectionChanged(object sender, EventArgs e)
	{
		try
		{
			if (grdHelp.RecordCount > 0 && grdHelp.GetRow().RowType == RowType.TotalRow)
			{
				grdHelp.MoveLast();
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
