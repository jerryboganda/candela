using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmCouponPopUp : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("txtScanCoupon")]
	private TextBox _txtScanCoupon;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("txtDiscLimit")]
	private TextBox _txtDiscLimit;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("txtAvailedDisc")]
	private TextBox _txtAvailedDisc;

	[AccessedThroughProperty("btnok")]
	private Button _btnok;

	[AccessedThroughProperty("btnExitHelp")]
	private Button _btnExitHelp;

	[AccessedThroughProperty("btnOSK")]
	private Button _btnOSK;

	private string _CouponStatus;

	private int _CouponID;

	private string _CouponNum;

	private decimal _DiscountLimit;

	private decimal _AvailedDiscoun;

	private DateTime _SaleDate;

	private bool _OKStatus;

	private bool _HankersIntegrationMode;

	private Process OSK;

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

	internal virtual TextBox txtScanCoupon
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtScanCoupon;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtScanCoupon_KeyDown;
			if (_txtScanCoupon != null)
			{
				_txtScanCoupon.KeyDown -= value2;
			}
			_txtScanCoupon = value;
			if (_txtScanCoupon != null)
			{
				_txtScanCoupon.KeyDown += value2;
			}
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

	internal virtual TextBox txtDiscLimit
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtDiscLimit;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtDiscLimit = value;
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

	internal virtual TextBox txtAvailedDisc
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtAvailedDisc;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtAvailedDisc = value;
		}
	}

	internal virtual Button btnok
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnok;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnok_Click;
			if (_btnok != null)
			{
				_btnok.Click -= value2;
			}
			_btnok = value;
			if (_btnok != null)
			{
				_btnok.Click += value2;
			}
		}
	}

	internal virtual Button btnExitHelp
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnExitHelp;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnExitHelp_Click;
			if (_btnExitHelp != null)
			{
				_btnExitHelp.Click -= value2;
			}
			_btnExitHelp = value;
			if (_btnExitHelp != null)
			{
				_btnExitHelp.Click += value2;
			}
		}
	}

	internal virtual Button btnOSK
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnOSK;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnOSK_Click;
			if (_btnOSK != null)
			{
				_btnOSK.Click -= value2;
			}
			_btnOSK = value;
			if (_btnOSK != null)
			{
				_btnOSK.Click += value2;
			}
		}
	}

	public string CouponStatus
	{
		get
		{
			return _CouponStatus;
		}
		set
		{
			_CouponStatus = value;
		}
	}

	public int CouponID
	{
		get
		{
			return _CouponID;
		}
		set
		{
			_CouponID = value;
		}
	}

	public string CouponNum
	{
		get
		{
			return _CouponNum;
		}
		set
		{
			_CouponNum = value;
		}
	}

	public decimal DiscountLimit
	{
		get
		{
			return _DiscountLimit;
		}
		set
		{
			_DiscountLimit = value;
		}
	}

	public decimal AvailedDiscount
	{
		get
		{
			return _AvailedDiscoun;
		}
		set
		{
			_AvailedDiscoun = value;
		}
	}

	public DateTime saleDate
	{
		get
		{
			return _SaleDate;
		}
		set
		{
			_SaleDate = value;
		}
	}

	public bool OKStatus
	{
		get
		{
			return _OKStatus;
		}
		set
		{
			_OKStatus = value;
		}
	}

	public bool HankersIntegrationMode
	{
		get
		{
			return _HankersIntegrationMode;
		}
		set
		{
			_HankersIntegrationMode = value;
		}
	}

	[DebuggerNonUserCode]
	public frmCouponPopUp()
	{
		base.Load += frmCouponPopUp_Load;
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
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.txtScanCoupon = new System.Windows.Forms.TextBox();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.txtDiscLimit = new System.Windows.Forms.TextBox();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.txtAvailedDisc = new System.Windows.Forms.TextBox();
		this.btnok = new System.Windows.Forms.Button();
		this.btnExitHelp = new System.Windows.Forms.Button();
		this.btnOSK = new System.Windows.Forms.Button();
		this.GroupBox1.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.SuspendLayout();
		this.GroupBox1.Controls.Add(this.txtScanCoupon);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		System.Drawing.Point location = new System.Drawing.Point(6, 113);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		System.Drawing.Size size = new System.Drawing.Size(331, 75);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 0;
		this.GroupBox1.TabStop = false;
		this.GroupBox1.Text = "Scan Coupon";
		this.txtScanCoupon.Font = new System.Drawing.Font("Microsoft Sans Serif", 17f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox = this.txtScanCoupon;
		location = new System.Drawing.Point(8, 19);
		textBox.Location = location;
		this.txtScanCoupon.MaxLength = 10;
		this.txtScanCoupon.Name = "txtScanCoupon";
		System.Windows.Forms.TextBox textBox2 = this.txtScanCoupon;
		size = new System.Drawing.Size(317, 33);
		textBox2.Size = size;
		this.txtScanCoupon.TabIndex = 0;
		this.GroupBox2.Controls.Add(this.txtDiscLimit);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox2;
		location = new System.Drawing.Point(6, 48);
		groupBox3.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox2;
		size = new System.Drawing.Size(160, 59);
		groupBox4.Size = size;
		this.GroupBox2.TabIndex = 1;
		this.GroupBox2.TabStop = false;
		this.GroupBox2.Text = "Discount Limit";
		this.txtDiscLimit.Enabled = false;
		this.txtDiscLimit.Font = new System.Drawing.Font("Microsoft Sans Serif", 17f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox3 = this.txtDiscLimit;
		location = new System.Drawing.Point(8, 19);
		textBox3.Location = location;
		this.txtDiscLimit.Name = "txtDiscLimit";
		this.txtDiscLimit.ReadOnly = true;
		System.Windows.Forms.TextBox textBox4 = this.txtDiscLimit;
		size = new System.Drawing.Size(146, 33);
		textBox4.Size = size;
		this.txtDiscLimit.TabIndex = 0;
		this.GroupBox3.Controls.Add(this.txtAvailedDisc);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox3;
		location = new System.Drawing.Point(172, 47);
		groupBox5.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox3;
		size = new System.Drawing.Size(165, 60);
		groupBox6.Size = size;
		this.GroupBox3.TabIndex = 2;
		this.GroupBox3.TabStop = false;
		this.GroupBox3.Text = "Availed Discount";
		this.txtAvailedDisc.Enabled = false;
		this.txtAvailedDisc.Font = new System.Drawing.Font("Microsoft Sans Serif", 17f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox5 = this.txtAvailedDisc;
		location = new System.Drawing.Point(6, 21);
		textBox5.Location = location;
		this.txtAvailedDisc.Name = "txtAvailedDisc";
		this.txtAvailedDisc.ReadOnly = true;
		System.Windows.Forms.TextBox textBox6 = this.txtAvailedDisc;
		size = new System.Drawing.Size(153, 33);
		textBox6.Size = size;
		this.txtAvailedDisc.TabIndex = 1;
		System.Windows.Forms.Button button = this.btnok;
		location = new System.Drawing.Point(280, 194);
		button.Location = location;
		this.btnok.Name = "btnok";
		System.Windows.Forms.Button button2 = this.btnok;
		size = new System.Drawing.Size(57, 47);
		button2.Size = size;
		this.btnok.TabIndex = 3;
		this.btnok.Text = "OK";
		this.btnok.UseVisualStyleBackColor = true;
		this.btnExitHelp.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button3 = this.btnExitHelp;
		location = new System.Drawing.Point(296, 3);
		button3.Location = location;
		this.btnExitHelp.Name = "btnExitHelp";
		System.Windows.Forms.Button button4 = this.btnExitHelp;
		size = new System.Drawing.Size(40, 38);
		button4.Size = size;
		this.btnExitHelp.TabIndex = 26;
		this.btnExitHelp.UseVisualStyleBackColor = true;
		this.btnOSK.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button5 = this.btnOSK;
		location = new System.Drawing.Point(180, 3);
		button5.Location = location;
		this.btnOSK.Name = "btnOSK";
		System.Windows.Forms.Button button6 = this.btnOSK;
		size = new System.Drawing.Size(111, 38);
		button6.Size = size;
		this.btnOSK.TabIndex = 25;
		this.btnOSK.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(349, 246);
		this.ClientSize = size;
		this.Controls.Add(this.btnExitHelp);
		this.Controls.Add(this.btnOSK);
		this.Controls.Add(this.btnok);
		this.Controls.Add(this.GroupBox3);
		this.Controls.Add(this.GroupBox2);
		this.Controls.Add(this.GroupBox1);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmCouponPopUp";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Scan Coupon";
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox2.PerformLayout();
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox3.PerformLayout();
		this.ResumeLayout(false);
	}

	private void btnok_Click(object sender, EventArgs e)
	{
		try
		{
			if (txtScanCoupon.Text.Length == 10)
			{
				string empty = string.Empty;
				empty = "select status,tblcouponDtl.CouponID,CouponNo,Disc_Amt_limit,ValidFrom,ValidTo from tblcouponDtl inner join tblcouponmaster on tblcouponmaster.couponID=tblcouponDtl.couponID where couponNo='" + txtScanCoupon.Text + "'";
				DataRow dataRow = new DALReports().ReturnDataRow(empty);
				if (dataRow != null)
				{
					if (Operators.CompareString(dataRow[0].ToString().ToUpper(), "ACTIVE", TextCompare: false) == 0)
					{
						if ((Operators.ConditionalCompareObjectGreaterEqual(saleDate.Date, dataRow[4], TextCompare: false) && Operators.ConditionalCompareObjectLessEqual(saleDate.Date, dataRow[5], TextCompare: false)) ? true : false)
						{
							CouponStatus = "Active";
							CouponID = Conversions.ToInteger(dataRow[1]);
							CouponNum = txtScanCoupon.Text;
							DiscountLimit = Conversions.ToDecimal(dataRow[3]);
							OKStatus = true;
							Close();
						}
						else if (Operators.ConditionalCompareObjectLess(saleDate.Date, dataRow[4], TextCompare: false))
						{
							ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gmsgInvalidCoupon"));
						}
						else
						{
							ModUtlGlobalFunctions.ShowErrorMessage("Coupon has been expired.");
						}
					}
					else if (Operators.CompareString(dataRow[0].ToString().ToUpper(), "USED", TextCompare: false) == 0)
					{
						ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gmsgUsedCoupon"));
					}
					else
					{
						ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gmsgInvalidCoupon"));
					}
				}
				else
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gmsgInvalidCoupon"));
				}
			}
			else
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gmsgInvalidCoupon"));
			}
			Close();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void txtScanCoupon_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (OSK != null)
			{
				if ((!OSK.HasExited && e.KeyCode == Keys.Escape) ? true : false)
				{
					try
					{
						OSK.Kill();
						OSK.Close();
						OSK = null;
					}
					catch (Exception ex)
					{
						ProjectData.SetProjectError(ex);
						Exception ex2 = ex;
						ProjectData.ClearProjectError();
					}
				}
			}
			else if (e.KeyCode == Keys.Escape)
			{
				Close();
			}
			if (e.KeyCode != Keys.Return)
			{
				return;
			}
			if (txtScanCoupon.Text.Length == 10)
			{
				string empty = string.Empty;
				empty = "select status,tblcouponDtl.CouponID,CouponNo,Disc_Amt_limit,ValidFrom,ValidTo from tblcouponDtl inner join tblcouponmaster on tblcouponmaster.couponID=tblcouponDtl.couponID where couponNo='" + txtScanCoupon.Text + "'";
				DataRow dataRow = new DALReports().ReturnDataRow(empty);
				if (dataRow != null)
				{
					if (Operators.CompareString(dataRow[0].ToString().ToUpper(), "ACTIVE", TextCompare: false) == 0)
					{
						if ((Operators.ConditionalCompareObjectGreaterEqual(saleDate.Date, dataRow[4], TextCompare: false) && Operators.ConditionalCompareObjectLessEqual(saleDate.Date, dataRow[5], TextCompare: false)) ? true : false)
						{
							CouponStatus = "Active";
							CouponID = Conversions.ToInteger(dataRow[1]);
							CouponNum = Conversions.ToString(dataRow[2]);
							DiscountLimit = Conversions.ToDecimal(dataRow[3]);
							TextBox textBox = txtDiscLimit;
							Type typeFromHandle = typeof(Math);
							object[] array = new object[2];
							DataRow dataRow2 = dataRow;
							int columnIndex = 3;
							array[0] = RuntimeHelpers.GetObjectValue(dataRow2[columnIndex]);
							array[1] = global::Utility.Utility.gintAmountRound;
							object[] array2 = array;
							bool[] array3 = new bool[2] { true, true };
							object obj = NewLateBinding.LateGet(null, typeFromHandle, "Round", array2, null, null, array3);
							if (array3[0])
							{
								dataRow2[columnIndex] = RuntimeHelpers.GetObjectValue(array2[0]);
							}
							if (array3[1])
							{
								global::Utility.Utility.gintAmountRound = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array2[1]), typeof(int));
							}
							textBox.Text = Conversions.ToString(obj);
						}
						else if (Operators.ConditionalCompareObjectLess(saleDate.Date, dataRow[4], TextCompare: false))
						{
							ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gmsgInvalidCoupon"));
						}
						else
						{
							ModUtlGlobalFunctions.ShowErrorMessage("Coupon has been expired.");
						}
					}
					else if (Operators.CompareString(dataRow[0].ToString().ToUpper(), "USED", TextCompare: false) == 0)
					{
						ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gmsgUsedCoupon"));
					}
					else
					{
						ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gmsgInvalidCoupon"));
					}
				}
				else
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gmsgInvalidCoupon"));
				}
			}
			else
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gmsgInvalidCoupon"));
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

	private void frmCouponPopUp_Load(object sender, EventArgs e)
	{
		try
		{
			if (HankersIntegrationMode)
			{
				btnok_Click(null, null);
			}
			Icon = Icon.FromHandle(((Bitmap)ModUtlVariables.gobjMyImageListForOperationBar.Images["Candela2"]).GetHicon());
			txtDiscLimit.Font = new Font("Microsoft Sans Serif", 17f, FontStyle.Regular, GraphicsUnit.Point, 0);
			txtAvailedDisc.Font = new Font("Microsoft Sans Serif", 17f, FontStyle.Regular, GraphicsUnit.Point, 0);
			txtScanCoupon.Font = new Font("Microsoft Sans Serif", 17f, FontStyle.Regular, GraphicsUnit.Point, 0);
			btnExitHelp.Image = Image.FromFile(Application.StartupPath + "\\Images\\exit_popups.jpg");
			btnOSK.BackgroundImage = Image.FromFile(Application.StartupPath + "\\Images\\keyboard.jpg");
			btnOSK.BackgroundImageLayout = ImageLayout.Stretch;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void btnExitHelp_Click(object sender, EventArgs e)
	{
		try
		{
			Close();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnOSK_Click(object sender, EventArgs e)
	{
		try
		{
			object obj = "C:\\Windows\\WinSxS\\amd64_microsoft-windows-osk_31bf3856ad364e35_10.0.15063.0_none_bbd0aca592bd6ae9\\osk.exe";
			object obj2 = "C:\\windows\\system32\\osk.exe";
			if (!File.Exists(Conversions.ToString(obj)))
			{
				obj = "C:\\Windows\\winsxs\\amd64_microsoft-windows-osk_31bf3856ad364e35_6.1.7600.16385_none_06b1c513739fb828\\osk.exe";
				if (!File.Exists(Conversions.ToString(obj)))
				{
					obj = "C:\\windows\\system32\\osk.exe";
				}
			}
			object objectValue = RuntimeHelpers.GetObjectValue(Environment.Is64BitOperatingSystem ? obj : obj2);
			Type typeFromHandle = typeof(Process);
			object[] array = new object[1] { RuntimeHelpers.GetObjectValue(objectValue) };
			bool[] array2 = new bool[1] { true };
			object obj3 = NewLateBinding.LateGet(null, typeFromHandle, "Start", array, null, null, array2);
			if (array2[0])
			{
				objectValue = RuntimeHelpers.GetObjectValue(array[0]);
			}
			OSK = (Process)obj3;
			txtScanCoupon.Focus();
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
