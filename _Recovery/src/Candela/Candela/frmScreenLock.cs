using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using DAL;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmScreenLock : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("txtLoginPassword")]
	private TextBox _txtLoginPassword;

	[AccessedThroughProperty("lblPassword")]
	private Label _lblPassword;

	[AccessedThroughProperty("txtLoginID")]
	private TextBox _txtLoginID;

	[AccessedThroughProperty("lblLoginID")]
	private Label _lblLoginID;

	[AccessedThroughProperty("ImageList1")]
	private ImageList _ImageList1;

	[AccessedThroughProperty("btnLogin")]
	private Label _btnLogin;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	private bool IsManualClose;

	private Form frmLayer;

	private NameValueCollection mobjControlList;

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

	internal virtual Label btnLogin
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnLogin;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnLogin_Click;
			if (_btnLogin != null)
			{
				_btnLogin.Click -= value2;
			}
			_btnLogin = value;
			if (_btnLogin != null)
			{
				_btnLogin.Click += value2;
			}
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.frmScreenLock));
		this.txtLoginPassword = new System.Windows.Forms.TextBox();
		this.lblPassword = new System.Windows.Forms.Label();
		this.txtLoginID = new System.Windows.Forms.TextBox();
		this.lblLoginID = new System.Windows.Forms.Label();
		this.ImageList1 = new System.Windows.Forms.ImageList(this.components);
		this.btnLogin = new System.Windows.Forms.Label();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.Panel1.SuspendLayout();
		this.SuspendLayout();
		System.Windows.Forms.TextBox textBox = this.txtLoginPassword;
		System.Drawing.Point location = new System.Drawing.Point(113, 55);
		textBox.Location = location;
		this.txtLoginPassword.Name = "txtLoginPassword";
		this.txtLoginPassword.PasswordChar = '*';
		System.Windows.Forms.TextBox textBox2 = this.txtLoginPassword;
		System.Drawing.Size size = new System.Drawing.Size(98, 20);
		textBox2.Size = size;
		this.txtLoginPassword.TabIndex = 6;
		this.lblPassword.BackColor = System.Drawing.Color.Transparent;
		this.lblPassword.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblPassword.ForeColor = System.Drawing.Color.White;
		System.Windows.Forms.Label label = this.lblPassword;
		location = new System.Drawing.Point(26, 56);
		label.Location = location;
		this.lblPassword.Name = "lblPassword";
		System.Windows.Forms.Label label2 = this.lblPassword;
		size = new System.Drawing.Size(81, 15);
		label2.Size = size;
		this.lblPassword.TabIndex = 5;
		this.lblPassword.Text = "Password";
		System.Windows.Forms.TextBox textBox3 = this.txtLoginID;
		location = new System.Drawing.Point(113, 29);
		textBox3.Location = location;
		this.txtLoginID.Name = "txtLoginID";
		System.Windows.Forms.TextBox textBox4 = this.txtLoginID;
		size = new System.Drawing.Size(98, 20);
		textBox4.Size = size;
		this.txtLoginID.TabIndex = 4;
		this.txtLoginID.Text = "a";
		this.lblLoginID.BackColor = System.Drawing.Color.Transparent;
		this.lblLoginID.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblLoginID.ForeColor = System.Drawing.Color.White;
		System.Windows.Forms.Label label3 = this.lblLoginID;
		location = new System.Drawing.Point(26, 32);
		label3.Location = location;
		this.lblLoginID.Name = "lblLoginID";
		System.Windows.Forms.Label label4 = this.lblLoginID;
		size = new System.Drawing.Size(81, 15);
		label4.Size = size;
		this.lblLoginID.TabIndex = 3;
		this.lblLoginID.Text = "Login ID";
		this.ImageList1.ImageStream = (System.Windows.Forms.ImageListStreamer)resources.GetObject("ImageList1.ImageStream");
		this.ImageList1.TransparentColor = System.Drawing.Color.Transparent;
		this.ImageList1.Images.SetKeyName(0, "LockScreenBG.png");
		this.ImageList1.Images.SetKeyName(1, "UnlockScreen.ico");
		this.btnLogin.BackColor = System.Drawing.Color.Transparent;
		this.btnLogin.ImageIndex = 1;
		this.btnLogin.ImageList = this.ImageList1;
		System.Windows.Forms.Label label5 = this.btnLogin;
		location = new System.Drawing.Point(169, 78);
		label5.Location = location;
		this.btnLogin.Name = "btnLogin";
		System.Windows.Forms.Label label6 = this.btnLogin;
		size = new System.Drawing.Size(42, 43);
		label6.Size = size;
		this.btnLogin.TabIndex = 8;
		this.Panel1.BackgroundImage = (System.Drawing.Image)resources.GetObject("Panel1.BackgroundImage");
		this.Panel1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this.Panel1.Controls.Add(this.txtLoginID);
		this.Panel1.Controls.Add(this.btnLogin);
		this.Panel1.Controls.Add(this.lblLoginID);
		this.Panel1.Controls.Add(this.txtLoginPassword);
		this.Panel1.Controls.Add(this.lblPassword);
		this.Panel1.Dock = System.Windows.Forms.DockStyle.Fill;
		System.Windows.Forms.Panel panel = this.Panel1;
		location = new System.Drawing.Point(0, 0);
		panel.Location = location;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel2 = this.Panel1;
		size = new System.Drawing.Size(316, 216);
		panel2.Size = size;
		this.Panel1.TabIndex = 9;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
		size = new System.Drawing.Size(316, 216);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.DoubleBuffered = true;
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmScreenLock";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Login";
		this.TransparencyKey = System.Drawing.SystemColors.Control;
		this.Panel1.ResumeLayout(false);
		this.Panel1.PerformLayout();
		this.ResumeLayout(false);
	}

	private bool LoginUser()
	{
		try
		{
			SecurityUserDAL securityUserDAL = new SecurityUserDAL();
			string strUserLoginID = txtLoginID.Text;
			string strUserLoginPassword = txtLoginPassword.Text;
			SecurityUser securityUser = securityUserDAL.FindValidUser(strUserLoginID, strUserLoginPassword);
			int shopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
			string shopName = ModUtlVariables.gObjUserInfo.ShopInfo.ShopName;
			string shopCode = ModUtlVariables.gObjUserInfo.ShopInfo.ShopCode;
			string value = Conversions.ToString(ModUtlVariables.gObjUserInfo.GroupInfo.GroupType);
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f"), "1", TextCompare: false) == 0)
			{
				ModUtlVariables.gObjUserInfo = securityUser;
				ModUtlVariables.gObjUserInfo.ShopInfo.ShopID = shopID;
				ModUtlVariables.gObjUserInfo.ShopInfo.ShopName = shopName;
				ModUtlVariables.gObjUserInfo.ShopInfo.ShopCode = shopCode;
				ModUtlVariables.gObjUserInfo.GroupInfo.GroupType = Conversions.ToInteger(value);
				return true;
			}
			if (((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2)) && ((securityUser.GroupInfo.GroupType == 1) | (securityUser.GroupInfo.GroupType == 2)))
			{
				ModUtlVariables.gObjUserInfo = securityUser;
				ModUtlVariables.gObjUserInfo.ShopInfo.ShopID = shopID;
				ModUtlVariables.gObjUserInfo.ShopInfo.ShopName = shopName;
				ModUtlVariables.gObjUserInfo.ShopInfo.ShopCode = shopCode;
				ModUtlVariables.gObjUserInfo.GroupInfo.GroupType = Conversions.ToInteger(value);
				return true;
			}
			if ((securityUser.ShopInfo.ShopID == ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) & (securityUser.GroupInfo.GroupType == ModUtlVariables.gObjUserInfo.GroupInfo.GroupType))
			{
				ModUtlVariables.gObjUserInfo = securityUser;
				ModUtlVariables.gObjUserInfo.ShopInfo.ShopID = shopID;
				ModUtlVariables.gObjUserInfo.ShopInfo.ShopName = shopName;
				ModUtlVariables.gObjUserInfo.ShopInfo.ShopCode = shopCode;
				ModUtlVariables.gObjUserInfo.GroupInfo.GroupType = Conversions.ToInteger(value);
				return true;
			}
			throw new Exception("Application Can't be Unlocked because the User belongs to a different Group/Shop.");
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		finally
		{
			SecurityUserDAL securityUserDAL = null;
		}
	}

	private bool ValidateUser()
	{
		try
		{
			SecurityUserDAL securityUserDAL = new SecurityUserDAL();
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f"), "1", TextCompare: false) == 0)
			{
				return true;
			}
			string strUserLoginID = txtLoginID.Text;
			string strUserLoginPassword = txtLoginPassword.Text;
			SecurityUser securityUser = securityUserDAL.FindValidUser(strUserLoginID, strUserLoginPassword);
			int shopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
			string shopName = ModUtlVariables.gObjUserInfo.ShopInfo.ShopName;
			string shopCode = ModUtlVariables.gObjUserInfo.ShopInfo.ShopCode;
			if ((((securityUser.GroupInfo.GroupID == ModUtlVariables.gObjUserInfo.GroupInfo.GroupID && securityUser.ShopInfo.ShopID == ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) ? 1 : 0) | ((securityUser.GroupInfo.GroupID == ModUtlVariables.gObjUserInfo.GroupInfo.GroupID && securityUser.GroupInfo.GroupType == ModUtlVariables.gObjUserInfo.GroupInfo.GroupType) ? 1 : 0)) != 0)
			{
				ModUtlVariables.gObjUserInfo = securityUser;
				ModUtlVariables.gObjUserInfo.ShopInfo.ShopID = shopID;
				ModUtlVariables.gObjUserInfo.ShopInfo.ShopName = shopName;
				ModUtlVariables.gObjUserInfo.ShopInfo.ShopCode = shopCode;
				return true;
			}
			throw new Exception("Application Can't be Unlocked because the User belongs to a different Group/Shop.");
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		finally
		{
			SecurityUserDAL securityUserDAL = null;
		}
	}

	private void btnLogin_Click(object sender, EventArgs e)
	{
		try
		{
			Label label = (Label)sender;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(label.Name, btnLogin.Name, TextCompare: false) == 0)
			{
				if (LoginUser())
				{
					ModUtlGlobalFunctions.AddUserFormListToHashTable();
					IsManualClose = false;
					Close();
				}
				else
				{
					IsManualClose = true;
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex2.Message, ModUtlGlobalFunctions.GetMessageString("gMsgLoginInvalid"), TextCompare: false) == 0)
			{
				txtLoginID.Focus();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex2.Message, ModUtlGlobalFunctions.GetMessageString("gMsgInvalidPassword"), TextCompare: false) == 0)
			{
				txtLoginPassword.Focus();
			}
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmScreenLock_FormClosing(object sender, FormClosingEventArgs e)
	{
		if (IsManualClose)
		{
			e.Cancel = true;
			return;
		}
		frmLayer.Close();
		frmLayer = null;
	}

	public frmScreenLock()
	{
		base.FormClosing += frmScreenLock_FormClosing;
		base.Load += frmScreenLock_Load;
		base.Paint += frmScreenLock_Paint;
		base.KeyDown += frmScreenLock_KeyDown;
		__ENCAddToList(this);
		IsManualClose = true;
		frmLayer = new Form();
		frmLayer.Opacity = 0.7;
		frmLayer.ShowInTaskbar = false;
		frmLayer.BackColor = Color.Black;
		frmLayer.FormBorderStyle = FormBorderStyle.None;
		frmLayer.WindowState = FormWindowState.Maximized;
		frmLayer.MinimumSize = frmLayer.MaximumSize;
		frmLayer.Show();
		InitializeComponent();
		BackColor = Color.LightBlue;
		TransparencyKey = Color.LightBlue;
		Panel1.BackColor = Color.Transparent;
		Visible = true;
	}

	private void frmScreenLock_Load(object sender, EventArgs e)
	{
		try
		{
			txtLoginID.Text = ModUtlVariables.gObjUserInfo.LoginID;
			txtLoginPassword.Text = "";
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void frmScreenLock_Paint(object sender, PaintEventArgs e)
	{
		try
		{
			BackColor = Color.Black;
			TransparencyKey = Color.Black;
			Panel1.BackColor = Color.Transparent;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void frmScreenLock_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.KeyCode == Keys.Return)
			{
				btnLogin_Click(btnLogin, new EventArgs());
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
