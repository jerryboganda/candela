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
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmOverRidePinCode : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("txtLoginID")]
	private TextBox _txtLoginID;

	[AccessedThroughProperty("lblLoginID")]
	private Label _lblLoginID;

	[AccessedThroughProperty("txtLoginPassword")]
	private TextBox _txtLoginPassword;

	[AccessedThroughProperty("lblPassword")]
	private Label _lblPassword;

	[AccessedThroughProperty("btn_Ok")]
	private Button _btn_Ok;

	[AccessedThroughProperty("btnClose")]
	private Button _btnClose;

	private bool _AllowOverRide;

	private string _Memberid;

	private string _membershopid;

	private string _CustomerPhoneMobile;

	private string _memberCode;

	private string _membername;

	private string _PreviousPinCode;

	internal virtual TextBox txtLoginID
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtLoginID;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtLoginID = value;
		}
	}

	internal virtual Label lblLoginID
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblLoginID;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblLoginID = value;
		}
	}

	internal virtual TextBox txtLoginPassword
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtLoginPassword;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtLoginPassword = value;
		}
	}

	internal virtual Label lblPassword
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblPassword;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblPassword = value;
		}
	}

	internal virtual Button btn_Ok
	{
		[DebuggerNonUserCode]
		get
		{
			return _btn_Ok;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btn_Ok_Click;
			if (_btn_Ok != null)
			{
				_btn_Ok.Click -= value2;
			}
			_btn_Ok = value;
			if (_btn_Ok != null)
			{
				_btn_Ok.Click += value2;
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
			EventHandler value2 = btnExit_Click;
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

	public bool AllowOverRide
	{
		get
		{
			return _AllowOverRide;
		}
		set
		{
			_AllowOverRide = value;
		}
	}

	public string Memberid
	{
		get
		{
			return _Memberid;
		}
		set
		{
			_Memberid = value;
		}
	}

	public string Membershopid
	{
		get
		{
			return _membershopid;
		}
		set
		{
			_membershopid = value;
		}
	}

	public string CustomerPhoneMobile
	{
		get
		{
			return _CustomerPhoneMobile;
		}
		set
		{
			_CustomerPhoneMobile = value;
		}
	}

	public string MemberCode
	{
		get
		{
			return _memberCode;
		}
		set
		{
			_memberCode = value;
		}
	}

	public string Membername
	{
		get
		{
			return _membername;
		}
		set
		{
			_membername = value;
		}
	}

	public string PreviousPinCode
	{
		get
		{
			return _PreviousPinCode;
		}
		set
		{
			_PreviousPinCode = value;
		}
	}

	[DebuggerNonUserCode]
	public frmOverRidePinCode()
	{
		base.Load += frmOverRidePinCode_Load;
		base.KeyDown += frmOverRidePinCode_KeyDown;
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
		this.txtLoginID = new System.Windows.Forms.TextBox();
		this.lblLoginID = new System.Windows.Forms.Label();
		this.txtLoginPassword = new System.Windows.Forms.TextBox();
		this.lblPassword = new System.Windows.Forms.Label();
		this.btn_Ok = new System.Windows.Forms.Button();
		this.btnClose = new System.Windows.Forms.Button();
		this.SuspendLayout();
		System.Windows.Forms.TextBox textBox = this.txtLoginID;
		System.Drawing.Point location = new System.Drawing.Point(103, 10);
		textBox.Location = location;
		this.txtLoginID.Name = "txtLoginID";
		System.Windows.Forms.TextBox textBox2 = this.txtLoginID;
		System.Drawing.Size size = new System.Drawing.Size(166, 20);
		textBox2.Size = size;
		this.txtLoginID.TabIndex = 6;
		this.lblLoginID.BackColor = System.Drawing.Color.Transparent;
		this.lblLoginID.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblLoginID.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.Label label = this.lblLoginID;
		location = new System.Drawing.Point(16, 13);
		label.Location = location;
		this.lblLoginID.Name = "lblLoginID";
		System.Windows.Forms.Label label2 = this.lblLoginID;
		size = new System.Drawing.Size(81, 15);
		label2.Size = size;
		this.lblLoginID.TabIndex = 5;
		this.lblLoginID.Text = "User ID";
		System.Windows.Forms.TextBox textBox3 = this.txtLoginPassword;
		location = new System.Drawing.Point(103, 36);
		textBox3.Location = location;
		this.txtLoginPassword.Name = "txtLoginPassword";
		this.txtLoginPassword.PasswordChar = '*';
		System.Windows.Forms.TextBox textBox4 = this.txtLoginPassword;
		size = new System.Drawing.Size(166, 20);
		textBox4.Size = size;
		this.txtLoginPassword.TabIndex = 8;
		this.lblPassword.BackColor = System.Drawing.Color.Transparent;
		this.lblPassword.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblPassword.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.Label label3 = this.lblPassword;
		location = new System.Drawing.Point(16, 37);
		label3.Location = location;
		this.lblPassword.Name = "lblPassword";
		System.Windows.Forms.Label label4 = this.lblPassword;
		size = new System.Drawing.Size(81, 15);
		label4.Size = size;
		this.lblPassword.TabIndex = 7;
		this.lblPassword.Text = "Password";
		this.btn_Ok.BackColor = System.Drawing.Color.Silver;
		this.btn_Ok.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button = this.btn_Ok;
		location = new System.Drawing.Point(139, 64);
		button.Location = location;
		this.btn_Ok.Name = "btn_Ok";
		System.Windows.Forms.Button button2 = this.btn_Ok;
		size = new System.Drawing.Size(63, 24);
		button2.Size = size;
		this.btn_Ok.TabIndex = 9;
		this.btn_Ok.Text = "Ok";
		this.btn_Ok.UseVisualStyleBackColor = false;
		this.btnClose.BackColor = System.Drawing.Color.Silver;
		this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button3 = this.btnClose;
		location = new System.Drawing.Point(207, 64);
		button3.Location = location;
		this.btnClose.Name = "btnClose";
		System.Windows.Forms.Button button4 = this.btnClose;
		size = new System.Drawing.Size(63, 24);
		button4.Size = size;
		this.btnClose.TabIndex = 10;
		this.btnClose.Text = "Cancel";
		this.btnClose.UseVisualStyleBackColor = false;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(284, 97);
		this.ClientSize = size;
		this.ControlBox = false;
		this.Controls.Add(this.btnClose);
		this.Controls.Add(this.txtLoginID);
		this.Controls.Add(this.lblLoginID);
		this.Controls.Add(this.txtLoginPassword);
		this.Controls.Add(this.lblPassword);
		this.Controls.Add(this.btn_Ok);
		this.KeyPreview = true;
		this.Name = "frmOverRidePinCode";
		this.Text = "Override Pin Code";
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void btnExit_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void btn_Ok_Click(object sender, EventArgs e)
	{
		try
		{
			SecurityUser securityUser = new SecurityUser();
			SecurityUserDAL securityUserDAL = new SecurityUserDAL();
			securityUser = securityUserDAL.FindValidUser(txtLoginID.Text, txtLoginPassword.Text);
			if (securityUser.GroupInfo.GroupID <= 0)
			{
				return;
			}
			string strSql = "Select * from tblsecuritycontrolRight   where controlID = (SELECT controlID FROM tblSecurityFormControl where ControlName = 'OverridePinCode')  and GroupID =  " + Conversions.ToString(securityUser.GroupInfo.GroupID) + "  ";
			DataTable dataTable = new DALReports().GetDataTable(strSql);
			if (dataTable.Rows.Count > 0)
			{
				try
				{
					if (!ModUtlVariables.gObjUserInfo.ShopInfo.IsReplicatedShop | (Conversions.ToDouble(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f")) == 1.0))
					{
						AllowOverRide = true;
						Close();
					}
					else
					{
						AllowOverRide = true;
						string nicNo = Conversions.ToString(Conversions.ToInteger(Memberid + Membershopid));
						string randomString = new CardActivationDAL().GetRandomString(nicNo);
						Service service = new Service();
						object obj = service.UpdatePinCode(Conversions.ToInteger(Memberid), Conversions.ToInteger(Membershopid), Membername, MemberCode, randomString, ModUtlVariables.gObjUserInfo.ShopInfo.ShopName, CustomerPhoneMobile, IsCallFromChangePinCode: false);
						Close();
					}
					return;
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					AllowOverRide = true;
					Close();
					ProjectData.ClearProjectError();
					return;
				}
			}
			MessageBox.Show("You do not have rights to override pin code.", "Override Pin Code", MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmOverRidePinCode_Load(object sender, EventArgs e)
	{
		AllowOverRide = false;
	}

	private void frmOverRidePinCode_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.KeyCode == Keys.Return)
			{
				btn_Ok.PerformClick();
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
