using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class uiCtrlInvoiceCode : UserControl
{
	public delegate void Invoice(uiCtrlInvoiceCode sender);

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("ImageList1")]
	private ImageList _ImageList1;

	[AccessedThroughProperty("txtInvoiceCode")]
	private MaskedTextBox _txtInvoiceCode;

	[AccessedThroughProperty("btnHelp")]
	private Button _btnHelp;

	private string _text;

	private string _Tag;

	private int _ShopID;

	private int _InvoiceID;

	private string _InvoiceCode;

	private double _AdjustmentAmount;

	private int _FilterByShopID;

	private int _FilterBySupplierID;

	private DateTime _LastClosingDate;

	private double _InvoiceAmount;

	internal virtual ImageList ImageList1
	{
		[DebuggerNonUserCode]
		get
		{
			return _ImageList1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ImageList1 = value;
		}
	}

	internal virtual MaskedTextBox txtInvoiceCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtInvoiceCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtCustomerCode_Resize;
			KeyEventHandler value3 = txtCustomerCode_KeyDown;
			CancelEventHandler value4 = txtCustomerCode_Validating;
			if (_txtInvoiceCode != null)
			{
				_txtInvoiceCode.Resize -= value2;
				_txtInvoiceCode.KeyDown -= value3;
				_txtInvoiceCode.Validating -= value4;
			}
			_txtInvoiceCode = value;
			if (_txtInvoiceCode != null)
			{
				_txtInvoiceCode.Resize += value2;
				_txtInvoiceCode.KeyDown += value3;
				_txtInvoiceCode.Validating += value4;
			}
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

	public override string Text
	{
		get
		{
			return _text;
		}
		set
		{
			_text = value;
			txtInvoiceCode.Text = value;
		}
	}

	public new string Tag
	{
		get
		{
			return _Tag;
		}
		set
		{
			_Tag = value;
			txtInvoiceCode.Tag = value;
		}
	}

	public int ShopID
	{
		get
		{
			return _ShopID;
		}
		set
		{
			_ShopID = value;
		}
	}

	public int InvoiceID
	{
		get
		{
			return _InvoiceID;
		}
		set
		{
			_InvoiceID = value;
		}
	}

	public string InvoiceCode
	{
		get
		{
			return _InvoiceCode;
		}
		set
		{
			_InvoiceCode = value;
		}
	}

	public double AdjustmentAmount
	{
		get
		{
			return _AdjustmentAmount;
		}
		set
		{
			_AdjustmentAmount = value;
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

	public double InvoiceAmount
	{
		get
		{
			return _InvoiceAmount;
		}
		set
		{
			_InvoiceAmount = value;
		}
	}

	[method: DebuggerNonUserCode]
	public event Invoice GetInvoice;

	public uiCtrlInvoiceCode()
	{
		__ENCAddToList(this);
		_text = string.Empty;
		_ShopID = 0;
		_InvoiceID = 0;
		_InvoiceCode = string.Empty;
		_AdjustmentAmount = 0.0;
		_FilterByShopID = 0;
		_FilterBySupplierID = 0;
		_InvoiceAmount = 0.0;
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
		this.components = new System.ComponentModel.Container();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.uiCtrlInvoiceCode));
		this.ImageList1 = new System.Windows.Forms.ImageList(this.components);
		this.txtInvoiceCode = new System.Windows.Forms.MaskedTextBox();
		this.btnHelp = new System.Windows.Forms.Button();
		this.SuspendLayout();
		this.ImageList1.ImageStream = (System.Windows.Forms.ImageListStreamer)resources.GetObject("ImageList1.ImageStream");
		this.ImageList1.TransparentColor = System.Drawing.Color.Transparent;
		this.ImageList1.Images.SetKeyName(0, "helpSmall.ico");
		this.ImageList1.Images.SetKeyName(1, "Help.ico");
		this.txtInvoiceCode.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.MaskedTextBox maskedTextBox = this.txtInvoiceCode;
		System.Drawing.Point location = new System.Drawing.Point(0, 0);
		maskedTextBox.Location = location;
		this.txtInvoiceCode.Name = "txtInvoiceCode";
		System.Windows.Forms.MaskedTextBox maskedTextBox2 = this.txtInvoiceCode;
		System.Drawing.Size size = new System.Drawing.Size(143, 20);
		maskedTextBox2.Size = size;
		this.txtInvoiceCode.TabIndex = 14;
		this.btnHelp.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.btnHelp.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnHelp.ImageKey = "Help.ico";
		this.btnHelp.ImageList = this.ImageList1;
		System.Windows.Forms.Button button = this.btnHelp;
		location = new System.Drawing.Point(143, 0);
		button.Location = location;
		this.btnHelp.Name = "btnHelp";
		System.Windows.Forms.Button button2 = this.btnHelp;
		size = new System.Drawing.Size(20, 20);
		button2.Size = size;
		this.btnHelp.TabIndex = 13;
		this.btnHelp.TabStop = false;
		this.btnHelp.Tag = "HideText";
		this.btnHelp.Text = " F";
		this.btnHelp.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.Controls.Add(this.txtInvoiceCode);
		this.Controls.Add(this.btnHelp);
		this.Name = "uiCtrlInvoiceCode";
		size = new System.Drawing.Size(163, 20);
		this.Size = size;
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void ShowHelp()
	{
		frmInvoiceHelp frmInvoiceHelp2 = new frmInvoiceHelp();
		frmInvoiceHelp2.ShowInTaskbar = false;
		ModUtlGlobalFunctions.ApplyStyleSheet(frmInvoiceHelp2, frmInvoiceHelp2.Name);
		frmInvoiceHelp2.FilterByShopID = _FilterByShopID;
		frmInvoiceHelp2.FilterBySupplierID = _FilterBySupplierID;
		frmInvoiceHelp2.LastClosingDate = _LastClosingDate;
		frmInvoiceHelp2.ShowDialog();
		if (frmInvoiceHelp2.Tag != null)
		{
			Text = Conversions.ToString(((GridEXRow)frmInvoiceHelp2.Tag).Cells["Invoice No"].Value);
			InvoiceID = Conversions.ToInteger(((GridEXRow)frmInvoiceHelp2.Tag).Cells["Invoice ID"].Value);
			InvoiceCode = Conversions.ToString(((GridEXRow)frmInvoiceHelp2.Tag).Cells["Invoice No"].Value);
			AdjustmentAmount = Conversions.ToDouble(((GridEXRow)frmInvoiceHelp2.Tag).Cells["Adjustment Amount"].Value);
			InvoiceAmount = Conversions.ToDouble(((GridEXRow)frmInvoiceHelp2.Tag).Cells["Total Amount"].Value);
			ShopID = Conversions.ToInteger(((GridEXRow)frmInvoiceHelp2.Tag).Cells["Shop Id"].Value);
			GetInvoice?.Invoke(this);
		}
	}

	private void txtCustomerCode_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.F1)
		{
			ShowHelp();
		}
	}

	private void txtCustomerCode_Resize(object sender, EventArgs e)
	{
		Height = txtInvoiceCode.Size.Height;
	}

	private void txtCustomerCode_Validating(object sender, CancelEventArgs e)
	{
		if (Operators.CompareString(Text.Trim(), txtInvoiceCode.Text.Trim(), TextCompare: false) == 0)
		{
			return;
		}
		DataTable dataTable = new DataTable();
		string strSql = "select invoice_id as [Invoice ID], invoice_no as [Invoice No], invoice_amount as [Invoice Amount],invoice_date as [Invoice Date], tblSupplierInvoice.shop_id as [Shop Id],adjustment_amount as [Adjustment Amount],tbldefshops.shop_name As [Shop Name] from tblSupplierInvoice inner join tblDefShops On tblDefShops.shop_id = tblSupplierInvoice.shop_id where supplier_id = '" + Conversions.ToString(_FilterBySupplierID) + "' and payment_mode = '" + global::Utility.Utility.EnumSaleTransactionType.Credit.ToString() + "' AND (invoice_date > CONVERT(DATETIME, '" + Conversions.ToString(_LastClosingDate) + "', 102))";
		dataTable = new DALReports().GetDataTable(strSql);
		if (dataTable.Rows.Count <= 0)
		{
			InvoiceID = 0;
			Text = "";
			InvoiceCode = "";
			_AdjustmentAmount = 0.0;
			_InvoiceAmount = 0.0;
			ShopID = 0;
			txtInvoiceCode.Focus();
		}
		else
		{
			DataView defaultView = dataTable.DefaultView;
			defaultView.RowFilter = "[Invoice No] = '" + txtInvoiceCode.Text.Trim() + "'";
			if (defaultView.Count > 0)
			{
				Text = Conversions.ToString(defaultView[0]["Invoice No"]);
				InvoiceID = Conversions.ToInteger(defaultView[0]["Invoice ID"]);
				InvoiceCode = Conversions.ToString(defaultView[0]["Invoice No"]);
				AdjustmentAmount = Conversions.ToDouble(defaultView[0]["Adjustment Amount"]);
				InvoiceAmount = Conversions.ToDouble(defaultView[0]["Invoice Amount"]);
				ShopID = Conversions.ToInteger(defaultView[0]["Shop Id"]);
			}
			else
			{
				InvoiceID = 0;
				Text = "";
				InvoiceCode = "";
				_AdjustmentAmount = 0.0;
				_InvoiceAmount = 0.0;
				txtInvoiceCode.Focus();
				ShopID = 0;
			}
		}
		GetInvoice?.Invoke(this);
	}

	private void btnHelp_Click(object sender, EventArgs e)
	{
		try
		{
			txtCustomerCode_KeyDown(Keys.F1, new KeyEventArgs(Keys.F1));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	public new void Focus()
	{
		txtInvoiceCode.Focus();
	}
}
