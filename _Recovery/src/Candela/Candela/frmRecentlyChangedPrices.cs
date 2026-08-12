using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using DAL;
using Microsoft.VisualBasic.CompilerServices;

namespace Candela;

[DesignerGenerated]
public class frmRecentlyChangedPrices : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("cmbPrices")]
	private ComboBox _cmbPrices;

	[AccessedThroughProperty("btnLoadPrice")]
	private Button _btnLoadPrice;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	internal virtual ComboBox cmbPrices
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbPrices;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbPrices = value;
		}
	}

	internal virtual Button btnLoadPrice
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnLoadPrice;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnLoadPrice_Click;
			if (_btnLoadPrice != null)
			{
				_btnLoadPrice.Click -= value2;
			}
			_btnLoadPrice = value;
			if (_btnLoadPrice != null)
			{
				_btnLoadPrice.Click += value2;
			}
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

	public int ProductItemId
	{
		[DebuggerNonUserCode]
		get;
		[DebuggerNonUserCode]
		set;
	}

	public int PriceChangeDaysForIntimation
	{
		[DebuggerNonUserCode]
		get;
		[DebuggerNonUserCode]
		set;
	}

	[DebuggerNonUserCode]
	public frmRecentlyChangedPrices()
	{
		base.Load += frmRecentlyChangedPrices_Load;
		base.KeyDown += frmRecentlyChangedPrices_KeyDown;
		__ENCAddToList(this);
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.frmRecentlyChangedPrices));
		this.cmbPrices = new System.Windows.Forms.ComboBox();
		this.btnLoadPrice = new System.Windows.Forms.Button();
		this.Label2 = new System.Windows.Forms.Label();
		this.SuspendLayout();
		this.cmbPrices.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbPrices.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.cmbPrices.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cmbPrices;
		System.Drawing.Point location = new System.Drawing.Point(80, 29);
		comboBox.Location = location;
		this.cmbPrices.Name = "cmbPrices";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbPrices;
		System.Drawing.Size size = new System.Drawing.Size(193, 24);
		comboBox2.Size = size;
		this.cmbPrices.TabIndex = 0;
		System.Windows.Forms.Button button = this.btnLoadPrice;
		location = new System.Drawing.Point(290, 29);
		button.Location = location;
		this.btnLoadPrice.Name = "btnLoadPrice";
		System.Windows.Forms.Button button2 = this.btnLoadPrice;
		size = new System.Drawing.Size(75, 23);
		button2.Size = size;
		this.btnLoadPrice.TabIndex = 1;
		this.btnLoadPrice.Text = "Load Price";
		this.btnLoadPrice.UseVisualStyleBackColor = true;
		this.Label2.AutoSize = true;
		this.Label2.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Label label = this.Label2;
		location = new System.Drawing.Point(22, 34);
		label.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label2 = this.Label2;
		size = new System.Drawing.Size(53, 13);
		label2.Size = size;
		this.Label2.TabIndex = 3;
		this.Label2.Text = "Unit Price";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(385, 109);
		this.ClientSize = size;
		this.Controls.Add(this.Label2);
		this.Controls.Add(this.btnLoadPrice);
		this.Controls.Add(this.cmbPrices);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmRecentlyChangedPrices";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Recently Changed Prices";
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void frmRecentlyChangedPrices_Load(object sender, EventArgs e)
	{
		try
		{
			DataTable dataTable = new DataTable();
			dataTable = SaleAndReturnDAL.PriceChangedData(ProductItemId, PriceChangeDaysForIntimation);
			DataRow dataRow = dataTable.NewRow();
			cmbPrices.DisplayMember = "product_price";
			cmbPrices.ValueMember = "product_price";
			cmbPrices.DataSource = dataTable;
			cmbPrices.SelectedIndex = 0;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnLoadPrice_Click(object sender, EventArgs e)
	{
		try
		{
			Tag = RuntimeHelpers.GetObjectValue(cmbPrices.SelectedValue);
			DialogResult = DialogResult.OK;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmRecentlyChangedPrices_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.KeyCode == Keys.Return)
			{
				btnLoadPrice.PerformClick();
			}
			else if (e.KeyCode == Keys.Escape)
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
}
