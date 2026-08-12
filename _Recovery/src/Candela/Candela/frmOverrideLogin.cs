using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using DAL;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmOverrideLogin : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("btn_Ok")]
	private Button _btn_Ok;

	[AccessedThroughProperty("txtLoginID")]
	private TextBox _txtLoginID;

	[AccessedThroughProperty("lblLoginID")]
	private Label _lblLoginID;

	[AccessedThroughProperty("txtLoginPassword")]
	private TextBox _txtLoginPassword;

	[AccessedThroughProperty("lblPassword")]
	private Label _lblPassword;

	[AccessedThroughProperty("btnQuickLogin")]
	private Button _btnQuickLogin;

	[AccessedThroughProperty("lblSwapCard")]
	private Label _lblSwapCard;

	[AccessedThroughProperty("BtnExitHelp")]
	private Button _BtnExitHelp;

	[AccessedThroughProperty("BtnOSK")]
	private Button _BtnOSK;

	private SecurityUser _SuperUser;

	private Process OSK;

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

	internal virtual Button btnQuickLogin
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnQuickLogin;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnQuickLogin_Click;
			if (_btnQuickLogin != null)
			{
				_btnQuickLogin.Click -= value2;
			}
			_btnQuickLogin = value;
			if (_btnQuickLogin != null)
			{
				_btnQuickLogin.Click += value2;
			}
		}
	}

	internal virtual Label lblSwapCard
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblSwapCard;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblSwapCard = value;
		}
	}

	internal virtual Button BtnExitHelp
	{
		[DebuggerNonUserCode]
		get
		{
			return _BtnExitHelp;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = BtnExitHelp_Click;
			if (_BtnExitHelp != null)
			{
				_BtnExitHelp.Click -= value2;
			}
			_BtnExitHelp = value;
			if (_BtnExitHelp != null)
			{
				_BtnExitHelp.Click += value2;
			}
		}
	}

	internal virtual Button BtnOSK
	{
		[DebuggerNonUserCode]
		get
		{
			return _BtnOSK;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = BtnOSK_Click;
			if (_BtnOSK != null)
			{
				_BtnOSK.Click -= value2;
			}
			_BtnOSK = value;
			if (_BtnOSK != null)
			{
				_BtnOSK.Click += value2;
			}
		}
	}

	public SecurityUser SuperUser
	{
		get
		{
			return _SuperUser;
		}
		set
		{
			_SuperUser = value;
		}
	}

	[DebuggerNonUserCode]
	public frmOverrideLogin()
	{
		base.FormClosing += frmOverrideLogin_FormClosing;
		base.KeyDown += frmOverrideLogin_KeyDown;
		base.Load += frmOverrideLogin_Load;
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
		if ((disposing && components != null) ? true : false)
		{
			components.Dispose();
		}
		base.Dispose(disposing);
	}

	[System.Diagnostics.DebuggerStepThrough]
	private void InitializeComponent()
	{
		this.btn_Ok = new System.Windows.Forms.Button();
		this.txtLoginID = new System.Windows.Forms.TextBox();
		this.lblLoginID = new System.Windows.Forms.Label();
		this.txtLoginPassword = new System.Windows.Forms.TextBox();
		this.lblPassword = new System.Windows.Forms.Label();
		this.btnQuickLogin = new System.Windows.Forms.Button();
		this.lblSwapCard = new System.Windows.Forms.Label();
		this.BtnExitHelp = new System.Windows.Forms.Button();
		this.BtnOSK = new System.Windows.Forms.Button();
		this.SuspendLayout();
		System.Windows.Forms.Button button = this.btn_Ok;
		System.Drawing.Point location = new System.Drawing.Point(209, 165);
		button.Location = location;
		this.btn_Ok.Name = "btn_Ok";
		System.Windows.Forms.Button button2 = this.btn_Ok;
		System.Drawing.Size size = new System.Drawing.Size(124, 41);
		button2.Size = size;
		this.btn_Ok.TabIndex = 4;
		this.btn_Ok.Text = "Ok";
		this.btn_Ok.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox = this.txtLoginID;
		location = new System.Drawing.Point(116, 87);
		textBox.Location = location;
		this.txtLoginID.Name = "txtLoginID";
		System.Windows.Forms.TextBox textBox2 = this.txtLoginID;
		size = new System.Drawing.Size(217, 20);
		textBox2.Size = size;
		this.txtLoginID.TabIndex = 1;
		this.lblLoginID.BackColor = System.Drawing.Color.Transparent;
		this.lblLoginID.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblLoginID.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.Label label = this.lblLoginID;
		location = new System.Drawing.Point(29, 90);
		label.Location = location;
		this.lblLoginID.Name = "lblLoginID";
		System.Windows.Forms.Label label2 = this.lblLoginID;
		size = new System.Drawing.Size(132, 15);
		label2.Size = size;
		this.lblLoginID.TabIndex = 0;
		this.lblLoginID.Text = "Login ID";
		System.Windows.Forms.TextBox textBox3 = this.txtLoginPassword;
		location = new System.Drawing.Point(116, 113);
		textBox3.Location = location;
		this.txtLoginPassword.Name = "txtLoginPassword";
		this.txtLoginPassword.PasswordChar = '*';
		System.Windows.Forms.TextBox textBox4 = this.txtLoginPassword;
		size = new System.Drawing.Size(217, 20);
		textBox4.Size = size;
		this.txtLoginPassword.TabIndex = 3;
		this.lblPassword.BackColor = System.Drawing.Color.Transparent;
		this.lblPassword.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblPassword.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.Label label3 = this.lblPassword;
		location = new System.Drawing.Point(29, 114);
		label3.Location = location;
		this.lblPassword.Name = "lblPassword";
		System.Windows.Forms.Label label4 = this.lblPassword;
		size = new System.Drawing.Size(132, 15);
		label4.Size = size;
		this.lblPassword.TabIndex = 2;
		this.lblPassword.Text = "Password";
		System.Windows.Forms.Button button3 = this.btnQuickLogin;
		location = new System.Drawing.Point(31, 166);
		button3.Location = location;
		this.btnQuickLogin.Name = "btnQuickLogin";
		System.Windows.Forms.Button button4 = this.btnQuickLogin;
		size = new System.Drawing.Size(138, 38);
		button4.Size = size;
		this.btnQuickLogin.TabIndex = 5;
		this.btnQuickLogin.Text = "Quick Login";
		this.btnQuickLogin.UseVisualStyleBackColor = true;
		this.lblSwapCard.BackColor = System.Drawing.Color.Transparent;
		this.lblSwapCard.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblSwapCard.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.Label label5 = this.lblSwapCard;
		location = new System.Drawing.Point(92, 142);
		label5.Location = location;
		this.lblSwapCard.Name = "lblSwapCard";
		System.Windows.Forms.Label label6 = this.lblSwapCard;
		size = new System.Drawing.Size(190, 20);
		label6.Size = size;
		this.lblSwapCard.TabIndex = 9;
		this.lblSwapCard.Text = "Scan/Swipe your Secuirty Card";
		this.lblSwapCard.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.lblSwapCard.Visible = false;
		System.Windows.Forms.Button btnExitHelp = this.BtnExitHelp;
		location = new System.Drawing.Point(267, 12);
		btnExitHelp.Location = location;
		this.BtnExitHelp.Name = "BtnExitHelp";
		System.Windows.Forms.Button btnExitHelp2 = this.BtnExitHelp;
		size = new System.Drawing.Size(66, 50);
		btnExitHelp2.Size = size;
		this.BtnExitHelp.TabIndex = 10;
		this.BtnExitHelp.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button btnOSK = this.BtnOSK;
		location = new System.Drawing.Point(69, 12);
		btnOSK.Location = location;
		this.BtnOSK.Name = "BtnOSK";
		System.Windows.Forms.Button btnOSK2 = this.BtnOSK;
		size = new System.Drawing.Size(178, 49);
		btnOSK2.Size = size;
		this.BtnOSK.TabIndex = 11;
		this.BtnOSK.UseVisualStyleBackColor = true;
		this.AcceptButton = this.btn_Ok;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(361, 222);
		this.ClientSize = size;
		this.ControlBox = false;
		this.Controls.Add(this.BtnOSK);
		this.Controls.Add(this.BtnExitHelp);
		this.Controls.Add(this.lblSwapCard);
		this.Controls.Add(this.btnQuickLogin);
		this.Controls.Add(this.txtLoginID);
		this.Controls.Add(this.lblLoginID);
		this.Controls.Add(this.txtLoginPassword);
		this.Controls.Add(this.lblPassword);
		this.Controls.Add(this.btn_Ok);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.Name = "frmOverrideLogin";
		this.Text = "Override Login";
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void btn_Cancel_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void btn_Ok_Click(object sender, EventArgs e)
	{
		try
		{
			if (LoginUser())
			{
				DialogResult = DialogResult.OK;
			}
			else
			{
				DialogResult = DialogResult.Cancel;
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

	private bool LoginUser()
	{
		try
		{
			SecurityUserDAL securityUserDAL = new SecurityUserDAL();
			string strUserLoginID = string.Empty;
			string strUserLoginPassword = string.Empty;
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(btnQuickLogin.Tag, "Back", TextCompare: false))
			{
				txtLoginID.ReadOnly = true;
				string empty = string.Empty;
				empty = txtLoginID.Text;
				try
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtLoginID.Text, string.Empty, TextCompare: false) != 0)
					{
						strUserLoginID = empty.Split('=')[0];
						strUserLoginPassword = empty.Split('=')[1];
					}
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					strUserLoginPassword = "";
					ProjectData.ClearProjectError();
				}
			}
			else
			{
				strUserLoginID = txtLoginID.Text;
				strUserLoginPassword = txtLoginPassword.Text;
			}
			_SuperUser = securityUserDAL.FindValidUser(strUserLoginID, strUserLoginPassword);
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtLoginID.Text.Trim().ToUpper(), ModUtlVariables.gObjUserInfo.LoginID.ToUpper(), TextCompare: false) == 0)
			{
				return false;
			}
			string left = global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f");
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "1", TextCompare: false) != 0)
			{
				if ((_SuperUser.ShopInfo.ShopID == ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) & (_SuperUser.GroupInfo.GroupType == ModUtlVariables.gObjUserInfo.GroupInfo.GroupType))
				{
					return true;
				}
				throw new Exception("Could not login because the user belongs to a different Group/Shop.");
			}
			if (_SuperUser.ShopInfo.ShopID <= 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f").ToString(), "1", TextCompare: false) == 0)
			{
				_SuperUser.ShopInfo.ShopID = checked((int)Math.Round(Conversion.Val(new ShopDAL().GetAll().Rows[0][0].ToString())));
			}
			return true;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex4.Message, "Login ID not found.", TextCompare: false) == 0)
			{
				txtLoginID.ReadOnly = false;
				txtLoginID.Focus();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex4.Message, "Invalid Password.", TextCompare: false) == 0)
			{
				txtLoginPassword.Focus();
			}
			throw ex4;
		}
		finally
		{
			SecurityUserDAL securityUserDAL = null;
		}
	}

	private void frmOverrideLogin_FormClosing(object sender, FormClosingEventArgs e)
	{
	}

	private void frmOverrideLogin_KeyDown(object sender, KeyEventArgs e)
	{
		if ((e.Modifiers == Keys.Alt) & (e.KeyCode == Keys.F4))
		{
			e.Handled = true;
		}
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
		else if (e.KeyCode != Keys.Escape)
		{
		}
	}

	private void btnQuickLogin_Click(object sender, EventArgs e)
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(btnQuickLogin.Tag, "Back", TextCompare: false))
			{
				txtLoginID.Text = "";
				txtLoginPassword.Text = "";
				txtLoginID.PasswordChar = '\0';
				lblPassword.Visible = true;
				txtLoginPassword.Visible = true;
				txtLoginID.Focus();
				btnQuickLogin.Tag = "";
				btnQuickLogin.Text = "";
				btnQuickLogin.Text = "Quick Login";
				lblLoginID.Text = "";
				lblLoginID.Text = "User ID";
				lblSwapCard.Visible = false;
			}
			else
			{
				txtLoginID.Text = "";
				txtLoginPassword.Text = "";
				txtLoginID.PasswordChar = '*';
				lblPassword.Visible = false;
				txtLoginPassword.Visible = false;
				txtLoginID.Focus();
				btnQuickLogin.Tag = "Back";
				btnQuickLogin.Text = "";
				btnQuickLogin.Text = "Back";
				lblSwapCard.Visible = true;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void BtnExitHelp_Click(object sender, EventArgs e)
	{
		try
		{
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void BtnOSK_Click(object sender, EventArgs e)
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
			txtLoginID.Focus();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmOverrideLogin_Load(object sender, EventArgs e)
	{
		BtnExitHelp.Image = Image.FromFile(Application.StartupPath + "\\Images\\exit.jpg");
		BtnOSK.Image = Image.FromFile(Application.StartupPath + "\\Images\\keyboard.jpg");
	}
}
