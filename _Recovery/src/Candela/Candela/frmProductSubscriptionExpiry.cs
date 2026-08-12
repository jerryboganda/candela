using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Candela.My.Resources;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmProductSubscriptionExpiry : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("btnClose")]
	private Button _btnClose;

	[AccessedThroughProperty("btnActivate")]
	private Button _btnActivate;

	[AccessedThroughProperty("btnContinue")]
	private Button _btnContinue;

	[AccessedThroughProperty("lblExpireDate")]
	private Label _lblExpireDate;

	[AccessedThroughProperty("PictureBox1")]
	private PictureBox _PictureBox1;

	private bool _EnableContinue;

	private string[] ExpireDate;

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
			EventHandler value2 = btnClose_Click;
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

	internal virtual Button btnActivate
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnActivate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnActivate_Click;
			if (_btnActivate != null)
			{
				_btnActivate.Click -= value2;
			}
			_btnActivate = value;
			if (_btnActivate != null)
			{
				_btnActivate.Click += value2;
			}
		}
	}

	internal virtual Button btnContinue
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnContinue;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnContinue_Click;
			if (_btnContinue != null)
			{
				_btnContinue.Click -= value2;
			}
			_btnContinue = value;
			if (_btnContinue != null)
			{
				_btnContinue.Click += value2;
			}
		}
	}

	internal virtual Label lblExpireDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblExpireDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblExpireDate = value;
		}
	}

	internal virtual PictureBox PictureBox1
	{
		[DebuggerNonUserCode]
		get
		{
			return _PictureBox1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PictureBox1 = value;
		}
	}

	public bool EnableContinue
	{
		get
		{
			return _EnableContinue;
		}
		set
		{
			_EnableContinue = value;
		}
	}

	public frmProductSubscriptionExpiry()
	{
		base.Activated += frmProductSubscriptionExpiry_Activated;
		base.Load += frmProductSubscriptionExpiry_Load;
		__ENCAddToList(this);
		_EnableContinue = false;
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
		this.btnClose = new System.Windows.Forms.Button();
		this.btnActivate = new System.Windows.Forms.Button();
		this.btnContinue = new System.Windows.Forms.Button();
		this.lblExpireDate = new System.Windows.Forms.Label();
		this.PictureBox1 = new System.Windows.Forms.PictureBox();
		((System.ComponentModel.ISupportInitialize)this.PictureBox1).BeginInit();
		this.SuspendLayout();
		System.Windows.Forms.Button button = this.btnClose;
		System.Drawing.Point location = new System.Drawing.Point(7, 408);
		button.Location = location;
		this.btnClose.Name = "btnClose";
		System.Windows.Forms.Button button2 = this.btnClose;
		System.Drawing.Size size = new System.Drawing.Size(103, 23);
		button2.Size = size;
		this.btnClose.TabIndex = 2;
		this.btnClose.Text = "Exit Candela";
		this.btnClose.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button3 = this.btnActivate;
		location = new System.Drawing.Point(116, 408);
		button3.Location = location;
		this.btnActivate.Name = "btnActivate";
		System.Windows.Forms.Button button4 = this.btnActivate;
		size = new System.Drawing.Size(103, 23);
		button4.Size = size;
		this.btnActivate.TabIndex = 0;
		this.btnActivate.Text = "Activate";
		this.btnActivate.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button5 = this.btnContinue;
		location = new System.Drawing.Point(225, 408);
		button5.Location = location;
		this.btnContinue.Name = "btnContinue";
		System.Windows.Forms.Button button6 = this.btnContinue;
		size = new System.Drawing.Size(103, 23);
		button6.Size = size;
		this.btnContinue.TabIndex = 1;
		this.btnContinue.Text = "Continue";
		this.btnContinue.UseVisualStyleBackColor = true;
		this.lblExpireDate.AutoSize = true;
		System.Windows.Forms.Label label = this.lblExpireDate;
		location = new System.Drawing.Point(10, 391);
		label.Location = location;
		this.lblExpireDate.Name = "lblExpireDate";
		System.Windows.Forms.Label label2 = this.lblExpireDate;
		size = new System.Drawing.Size(62, 13);
		label2.Size = size;
		this.lblExpireDate.TabIndex = 16;
		this.lblExpireDate.Text = "Expire Date";
		this.PictureBox1.Image = Candela.My.Resources.Resources.candela_subscribe_screen;
		System.Windows.Forms.PictureBox pictureBox = this.PictureBox1;
		location = new System.Drawing.Point(-5, -4);
		pictureBox.Location = location;
		this.PictureBox1.Name = "PictureBox1";
		System.Windows.Forms.PictureBox pictureBox2 = this.PictureBox1;
		size = new System.Drawing.Size(493, 391);
		pictureBox2.Size = size;
		this.PictureBox1.TabIndex = 17;
		this.PictureBox1.TabStop = false;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(482, 433);
		this.ClientSize = size;
		this.ControlBox = false;
		this.Controls.Add(this.PictureBox1);
		this.Controls.Add(this.lblExpireDate);
		this.Controls.Add(this.btnContinue);
		this.Controls.Add(this.btnActivate);
		this.Controls.Add(this.btnClose);
		this.Name = "frmProductSubscriptionExpiry";
		this.Text = "Register Product Candela";
		((System.ComponentModel.ISupportInitialize)this.PictureBox1).EndInit();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void frmProductSubscriptionExpiry_Load(object sender, EventArgs e)
	{
		ExpireDate = global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Subscription_Expire_Date"), "f").Split('|');
		lblExpireDate.Text = "Expire Date of Candela is : " + ExpireDate[0].ToString();
		if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("WL").ToLower(), "1", TextCompare: false) == 0)
		{
			PictureBox1.Image = Image.FromFile(Application.StartupPath + "\\Images\\Candela_Login_Screen.png");
			PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
			Text = "Register Product";
			btnClose.Text = "E&xit";
			lblExpireDate.Text = "Expire Date of POS : " + ExpireDate[0].ToString();
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
	private void btnClose_Click(object sender, EventArgs e)
	{
		ProjectData.EndApp();
	}

	private void btnActivate_Click(object sender, EventArgs e)
	{
		try
		{
			frmProductRegisteration frmProductRegisteration2 = new frmProductRegisteration();
			frmProductRegisteration2.ShowDialog();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnContinue_Click(object sender, EventArgs e)
	{
		try
		{
			int num = checked((int)DateAndTime.DateDiff(DateInterval.Day, DateAndTime.Now, Conversions.ToDate(ExpireDate[0].ToString())));
			if (num < 0)
			{
				global::Utility.Utility.IsTrialVersion = true;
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

	private void frmProductSubscriptionExpiry_Activated(object sender, EventArgs e)
	{
		if (ModUtlVariables.ActivateIt)
		{
			btnContinue.Enabled = true;
		}
		else
		{
			btnContinue.Enabled = false;
		}
	}
}
