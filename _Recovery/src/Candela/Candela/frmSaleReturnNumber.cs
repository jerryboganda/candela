using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Candela.HOWebService;
using DAL;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmSaleReturnNumber : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("txtBillRefNo")]
	private TextBox _txtBillRefNo;

	[AccessedThroughProperty("ddlShopReturn")]
	private ComboBox _ddlShopReturn;

	[AccessedThroughProperty("btnOk")]
	private Button _btnOk;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	private int BillRefID;

	public string CustomerNo;

	internal virtual TextBox txtBillRefNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtBillRefNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtBillRefNo_KeyDown;
			if (_txtBillRefNo != null)
			{
				_txtBillRefNo.KeyDown -= value2;
			}
			_txtBillRefNo = value;
			if (_txtBillRefNo != null)
			{
				_txtBillRefNo.KeyDown += value2;
			}
		}
	}

	public virtual ComboBox ddlShopReturn
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlShopReturn;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ddlShopReturn = value;
		}
	}

	internal virtual Button btnOk
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnOk;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnOk_Click;
			if (_btnOk != null)
			{
				_btnOk.Click -= value2;
			}
			_btnOk = value;
			if (_btnOk != null)
			{
				_btnOk.Click += value2;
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

	public int _BillRefID
	{
		get
		{
			return BillRefID;
		}
		set
		{
			BillRefID = value;
		}
	}

	public frmSaleReturnNumber()
	{
		base.FormClosing += frmSaleReturnNumber_close;
		base.Shown += frmSaleReturnNumber_shown;
		base.Load += frmSaleReturnNumber_Load;
		__ENCAddToList(this);
		CustomerNo = "";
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
		this.txtBillRefNo = new System.Windows.Forms.TextBox();
		this.ddlShopReturn = new System.Windows.Forms.ComboBox();
		this.btnOk = new System.Windows.Forms.Button();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.GroupBox3.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.SuspendLayout();
		this.txtBillRefNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 15f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox = this.txtBillRefNo;
		System.Drawing.Point location = new System.Drawing.Point(6, 18);
		textBox.Location = location;
		this.txtBillRefNo.MaxLength = 10;
		this.txtBillRefNo.Name = "txtBillRefNo";
		System.Windows.Forms.TextBox textBox2 = this.txtBillRefNo;
		System.Drawing.Size size = new System.Drawing.Size(177, 30);
		textBox2.Size = size;
		this.txtBillRefNo.TabIndex = 17;
		this.txtBillRefNo.Tag = "";
		this.txtBillRefNo.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.ddlShopReturn.DropDownHeight = 70;
		this.ddlShopReturn.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ddlShopReturn.FormattingEnabled = true;
		this.ddlShopReturn.IntegralHeight = false;
		System.Windows.Forms.ComboBox comboBox = this.ddlShopReturn;
		location = new System.Drawing.Point(6, 20);
		comboBox.Location = location;
		this.ddlShopReturn.Name = "ddlShopReturn";
		System.Windows.Forms.ComboBox comboBox2 = this.ddlShopReturn;
		size = new System.Drawing.Size(177, 21);
		comboBox2.Size = size;
		this.ddlShopReturn.TabIndex = 25;
		System.Windows.Forms.Button button = this.btnOk;
		location = new System.Drawing.Point(134, 128);
		button.Location = location;
		this.btnOk.Name = "btnOk";
		System.Windows.Forms.Button button2 = this.btnOk;
		size = new System.Drawing.Size(67, 31);
		button2.Size = size;
		this.btnOk.TabIndex = 35;
		this.btnOk.Text = "OK";
		this.btnOk.UseVisualStyleBackColor = true;
		this.GroupBox3.BackColor = System.Drawing.Color.AliceBlue;
		this.GroupBox3.Controls.Add(this.txtBillRefNo);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox3;
		location = new System.Drawing.Point(7, 12);
		groupBox.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox3;
		size = new System.Drawing.Size(189, 54);
		groupBox2.Size = size;
		this.GroupBox3.TabIndex = 61;
		this.GroupBox3.TabStop = false;
		this.GroupBox3.Text = "Enter returning receipt #";
		this.GroupBox1.BackColor = System.Drawing.Color.AliceBlue;
		this.GroupBox1.Controls.Add(this.ddlShopReturn);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox1;
		location = new System.Drawing.Point(7, 72);
		groupBox3.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox1;
		size = new System.Drawing.Size(189, 50);
		groupBox4.Size = size;
		this.GroupBox1.TabIndex = 62;
		this.GroupBox1.TabStop = false;
		this.GroupBox1.Text = "Search receipt in store below";
		this.AcceptButton = this.btnOk;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.Color.AliceBlue;
		size = new System.Drawing.Size(208, 159);
		this.ClientSize = size;
		this.Controls.Add(this.GroupBox1);
		this.Controls.Add(this.GroupBox3);
		this.Controls.Add(this.btnOk);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmSaleReturnNumber";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Candela";
		this.TopMost = true;
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox3.PerformLayout();
		this.GroupBox1.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	private void txtBillRefNo_KeyDown(object sender, KeyEventArgs e)
	{
		checked
		{
			try
			{
				if (e.KeyCode == Keys.Return)
				{
					if (!Versioned.IsNumeric(txtBillRefNo.Text))
					{
						Interaction.MsgBox("Enter Number Only");
						txtBillRefNo.Text = "";
					}
					else if (Conversions.ToBoolean(Operators.AndObject(ddlShopReturn.Visible, Operators.CompareObjectNotEqual(ddlShopReturn.SelectedValue, ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, TextCompare: false))))
					{
						Service service = new Service();
						if (service.IsValidInvoiceForReturn(Convert.ToInt32(RuntimeHelpers.GetObjectValue(ddlShopReturn.SelectedValue)), (int)Math.Round(Conversion.Val(txtBillRefNo.Text))))
						{
							CustomerNo = service.getCustomerAgainstInvoice(Convert.ToInt32(RuntimeHelpers.GetObjectValue(ddlShopReturn.SelectedValue)), (int)Math.Round(Conversion.Val(txtBillRefNo.Text)));
							_BillRefID = (int)Math.Round(Conversion.Val(txtBillRefNo.Text));
							FormClosing -= frmSaleReturnNumber_close;
							Close();
							FormClosing += frmSaleReturnNumber_close;
						}
						else
						{
							ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgReceiptNo1") + "\n" + ModUtlGlobalFunctions.GetMessageString("gMsgReceiptNo2"));
						}
					}
					else if (new SaleAndReturnDAL().IsValidInvoiceForReturn(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, (int)Math.Round(Conversion.Val(txtBillRefNo.Text))))
					{
						_BillRefID = (int)Math.Round(Conversion.Val(txtBillRefNo.Text));
						CustomerNo = new SaleAndReturnDAL().getCustomerAgainstInvoice(Convert.ToInt32(RuntimeHelpers.GetObjectValue(ddlShopReturn.SelectedValue)), (int)Math.Round(Conversion.Val(txtBillRefNo.Text)));
						FormClosing -= frmSaleReturnNumber_close;
						Close();
						FormClosing += frmSaleReturnNumber_close;
					}
					else if (ddlShopReturn.Visible)
					{
						ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgReceiptNo1") + "\n" + ModUtlGlobalFunctions.GetMessageString("gMsgReceiptNo2"));
					}
					else
					{
						ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgReceiptNo3") + "\n" + ModUtlGlobalFunctions.GetMessageString("gMsgReceiptNo4"));
					}
				}
				else if (e.KeyCode == Keys.Escape)
				{
					_BillRefID = 0;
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

	public void frmSaleReturnNumber_Load(object sender, EventArgs e)
	{
		try
		{
			BackColor = Color.FromArgb(168, 226, 238);
			GroupBox1.BackColor = Color.FromArgb(168, 226, 238);
			GroupBox3.BackColor = Color.FromArgb(168, 226, 238);
			Icon = Icon.FromHandle(((Bitmap)ModUtlVariables.gobjMyImageListForOperationBar.Images["Candela2"]).GetHicon());
			SaleAndReturnDAL saleAndReturnDAL = new SaleAndReturnDAL();
			DataTable dataTable = new DataTable();
			bool flag = Conversions.ToBoolean(Interaction.IIf(Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Apply_Disc_on_Return").ToUpper(), "TRUE", TextCompare: false) == 0, true, false));
			string value = global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f");
			if ((Conversions.ToDouble(value) != 1.0) & flag & (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType != 2) & (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType != 1) & !global::Utility.Utility.gblnIsOfflineTill)
			{
				GroupBox1.Visible = true;
				ddlShopReturn.Visible = true;
				Service service = new Service();
				dataTable = saleAndReturnDAL.GetShops();
				ddlShopReturn.DataSource = dataTable;
				ddlShopReturn.DisplayMember = "shop_name";
				ddlShopReturn.ValueMember = "shop_id";
				ddlShopReturn.SelectedValue = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
			}
			else
			{
				ddlShopReturn.SelectedValue = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
				GroupBox1.Visible = false;
				ddlShopReturn.Visible = false;
			}
			txtBillRefNo.SelectAll();
			CustomerNo = null;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Interaction.MsgBox(ex2.Message, MsgBoxStyle.Critical);
			ProjectData.ClearProjectError();
		}
	}

	private void frmSaleReturnNumber_close(object sender, EventArgs e)
	{
		try
		{
			_BillRefID = 0;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void frmSaleReturnNumber_shown(object sender, EventArgs e)
	{
		try
		{
			txtBillRefNo.Focus();
			txtBillRefNo.SelectAll();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void btnOk_Click(object sender, EventArgs e)
	{
		txtBillRefNo_KeyDown(null, new KeyEventArgs(Keys.Return));
	}
}
