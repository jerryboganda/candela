using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using DAL;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmCtrlScaneNonPaymentBill : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("ChkMailingStatus")]
	private CheckBox _ChkMailingStatus;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("btnExitHelp")]
	private Button _btnExitHelp;

	[AccessedThroughProperty("btnOSK")]
	private Button _btnOSK;

	[AccessedThroughProperty("txtBillRefNo")]
	private TextBox _txtBillRefNo;

	private bool KeepHold;

	private string BillRefID;

	private string _PosConnectionString;

	private bool blnEnterKeyPressed;

	private Process OSK;

	internal virtual CheckBox ChkMailingStatus
	{
		[DebuggerNonUserCode]
		get
		{
			return _ChkMailingStatus;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ChkMailingStatus = value;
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
			EventHandler value2 = txtBillRefNo_TextChanged;
			KeyEventHandler value3 = txtBillRefNo_KeyDown;
			if (_txtBillRefNo != null)
			{
				_txtBillRefNo.TextChanged -= value2;
				_txtBillRefNo.KeyDown -= value3;
			}
			_txtBillRefNo = value;
			if (_txtBillRefNo != null)
			{
				_txtBillRefNo.TextChanged += value2;
				_txtBillRefNo.KeyDown += value3;
			}
		}
	}

	public bool _KeepHold
	{
		get
		{
			return KeepHold;
		}
		set
		{
			KeepHold = value;
		}
	}

	public string _BillRefID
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

	public string PosConnectionString
	{
		get
		{
			return _PosConnectionString;
		}
		set
		{
			_PosConnectionString = value;
		}
	}

	public frmCtrlScaneNonPaymentBill()
	{
		base.FormClosing += frmCtrlScaneNonPaymentBill_FormClosing;
		base.Load += frmCtrlScaneNonPaymentBill_Load;
		__ENCAddToList(this);
		KeepHold = true;
		blnEnterKeyPressed = false;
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
		this.ChkMailingStatus = new System.Windows.Forms.CheckBox();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.Label1 = new System.Windows.Forms.Label();
		this.btnExitHelp = new System.Windows.Forms.Button();
		this.btnOSK = new System.Windows.Forms.Button();
		this.txtBillRefNo = new System.Windows.Forms.TextBox();
		this.Panel1.SuspendLayout();
		this.SuspendLayout();
		this.ChkMailingStatus.Appearance = System.Windows.Forms.Appearance.Button;
		this.ChkMailingStatus.Checked = true;
		this.ChkMailingStatus.CheckState = System.Windows.Forms.CheckState.Checked;
		System.Windows.Forms.CheckBox chkMailingStatus = this.ChkMailingStatus;
		System.Drawing.Point location = new System.Drawing.Point(-520, 138);
		chkMailingStatus.Location = location;
		this.ChkMailingStatus.Name = "ChkMailingStatus";
		System.Windows.Forms.CheckBox chkMailingStatus2 = this.ChkMailingStatus;
		System.Drawing.Size size = new System.Drawing.Size(40, 35);
		chkMailingStatus2.Size = size;
		this.ChkMailingStatus.TabIndex = 18;
		this.ChkMailingStatus.UseVisualStyleBackColor = true;
		this.Panel1.BackColor = System.Drawing.Color.LightSteelBlue;
		this.Panel1.Controls.Add(this.Label1);
		this.Panel1.Controls.Add(this.btnExitHelp);
		this.Panel1.Controls.Add(this.btnOSK);
		this.Panel1.Controls.Add(this.txtBillRefNo);
		System.Windows.Forms.Panel panel = this.Panel1;
		location = new System.Drawing.Point(4, 4);
		panel.Location = location;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel2 = this.Panel1;
		size = new System.Drawing.Size(262, 82);
		panel2.Size = size;
		this.Panel1.TabIndex = 0;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label = this.Label1;
		location = new System.Drawing.Point(8, 57);
		label.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label2 = this.Label1;
		size = new System.Drawing.Size(50, 13);
		label2.Size = size;
		this.Label1.TabIndex = 25;
		this.Label1.Text = "Bill Ref #";
		this.btnExitHelp.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button = this.btnExitHelp;
		location = new System.Drawing.Point(218, 4);
		button.Location = location;
		this.btnExitHelp.Name = "btnExitHelp";
		System.Windows.Forms.Button button2 = this.btnExitHelp;
		size = new System.Drawing.Size(40, 38);
		button2.Size = size;
		this.btnExitHelp.TabIndex = 2;
		this.btnExitHelp.UseVisualStyleBackColor = true;
		this.btnOSK.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button3 = this.btnOSK;
		location = new System.Drawing.Point(102, 4);
		button3.Location = location;
		this.btnOSK.Name = "btnOSK";
		System.Windows.Forms.Button button4 = this.btnOSK;
		size = new System.Drawing.Size(111, 38);
		button4.Size = size;
		this.btnOSK.TabIndex = 1;
		this.btnOSK.UseVisualStyleBackColor = true;
		this.txtBillRefNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 17f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox = this.txtBillRefNo;
		location = new System.Drawing.Point(67, 46);
		textBox.Location = location;
		this.txtBillRefNo.MaxLength = 10;
		this.txtBillRefNo.Name = "txtBillRefNo";
		System.Windows.Forms.TextBox textBox2 = this.txtBillRefNo;
		size = new System.Drawing.Size(191, 33);
		textBox2.Size = size;
		this.txtBillRefNo.TabIndex = 0;
		this.txtBillRefNo.Tag = "";
		this.txtBillRefNo.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.Color.Black;
		size = new System.Drawing.Size(271, 91);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.ChkMailingStatus);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmCtrlScaneNonPaymentBill";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Enter Bill Ref#";
		this.Panel1.ResumeLayout(false);
		this.Panel1.PerformLayout();
		this.ResumeLayout(false);
	}

	private void txtBillRefNo_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			if (!Versioned.IsNumeric(txtBillRefNo.Text.Replace("-", "")))
			{
				Interaction.MsgBox("Enter Number Only");
				txtBillRefNo.Text = "";
				return;
			}
			string[] array = txtBillRefNo.Text.Split('-');
			if (array.Length > 1)
			{
				_BillRefID = array[0];
				if (global::Utility.Utility.gblnIsOfflineTill)
				{
					SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder(SQLHelper.CON_STR);
					string empty = string.Empty;
					if (ConfigurationManager.AppSettings["ShopServerInfo"] == null)
					{
						empty = new OfflinePOSConfigDAL().GetShopServerInfo();
						string[] array2 = empty.Split(';');
						if (array2.Length == 2)
						{
							sqlConnectionStringBuilder.DataSource = array2[0];
							sqlConnectionStringBuilder.InitialCatalog = array2[1];
						}
					}
					else
					{
						string[] array3 = ConfigurationManager.AppSettings["ShopServerInfo"].Split(',');
						if (array3.Length == 2)
						{
							sqlConnectionStringBuilder.DataSource = array3[0];
							sqlConnectionStringBuilder.InitialCatalog = array3[1];
						}
						else
						{
							empty = new OfflinePOSConfigDAL().GetShopServerInfo();
							string[] array2 = empty.Split(';');
							if (array2.Length == 2)
							{
								sqlConnectionStringBuilder.DataSource = array2[0];
								sqlConnectionStringBuilder.InitialCatalog = array2[1];
							}
						}
					}
					_PosConnectionString = new OfflinePOSConfigDAL().GetPosConnectionForNpTill(array[1].ToString(), sqlConnectionStringBuilder.ConnectionString);
				}
				else
				{
					_PosConnectionString = new OfflinePOSConfigDAL().GetPosConnectionForNpTill(array[1].ToString());
				}
			}
			else
			{
				_BillRefID = txtBillRefNo.Text;
			}
			blnEnterKeyPressed = true;
			Close();
		}
		else
		{
			if (e.KeyCode != Keys.Escape)
			{
				return;
			}
			_BillRefID = "";
			_KeepHold = false;
			if (OSK != null)
			{
				if (!OSK.HasExited)
				{
					OSK.Kill();
				}
				else
				{
					Close();
				}
			}
			else
			{
				Close();
			}
		}
	}

	private void txtBillRefNo_TextChanged(object sender, EventArgs e)
	{
	}

	private void frmCtrlScaneNonPaymentBill_FormClosing(object sender, FormClosingEventArgs e)
	{
		if (!blnEnterKeyPressed)
		{
			_KeepHold = false;
		}
	}

	private void frmCtrlScaneNonPaymentBill_Load(object sender, EventArgs e)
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
		blnEnterKeyPressed = false;
		txtBillRefNo.Text = "";
		_BillRefID = "";
		_PosConnectionString = "";
		txtBillRefNo.Font = new Font("Microsoft Sans Serif", 17f, FontStyle.Regular, GraphicsUnit.Point, 0);
		btnExitHelp.Image = Image.FromFile(Application.StartupPath + "\\Images\\exit_popups.jpg");
		btnOSK.BackgroundImage = Image.FromFile(Application.StartupPath + "\\Images\\keyboard.jpg");
		btnOSK.BackgroundImageLayout = ImageLayout.Stretch;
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
			txtBillRefNo.Focus();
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
