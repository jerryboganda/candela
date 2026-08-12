using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Candela.Online_Activation;
using DAL;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmProductRegisteration : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("OK_Button")]
	private Button _OK_Button;

	[AccessedThroughProperty("Cancel_Button")]
	private Button _Cancel_Button;

	[AccessedThroughProperty("grpLiceseInfo")]
	private GroupBox _grpLiceseInfo;

	[AccessedThroughProperty("txtType")]
	private TextBox _txtType;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("lblShop")]
	private Label _lblShop;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("txtRShops")]
	private TextBox _txtRShops;

	[AccessedThroughProperty("txtPos")]
	private TextBox _txtPos;

	[AccessedThroughProperty("txtShops")]
	private TextBox _txtShops;

	[AccessedThroughProperty("txtOfflinePOS")]
	private TextBox _txtOfflinePOS;

	[AccessedThroughProperty("lblGLIntegrationLicense")]
	private Label _lblGLIntegrationLicense;

	[AccessedThroughProperty("lblOfflinePOS")]
	private Label _lblOfflinePOS;

	[AccessedThroughProperty("chkGLIntegration")]
	private CheckBox _chkGLIntegration;

	[AccessedThroughProperty("lblSubscrtionExpDate")]
	private Label _lblSubscrtionExpDate;

	[AccessedThroughProperty("txtSubscriptionExpDate")]
	private TextBox _txtSubscriptionExpDate;

	[AccessedThroughProperty("LblStatus")]
	private Label _LblStatus;

	[AccessedThroughProperty("txtProductKey")]
	private TextBox _txtProductKey;

	[AccessedThroughProperty("PB")]
	private ProgressBar _PB;

	[AccessedThroughProperty("btnAPI")]
	private Button _btnAPI;

	private string _LicenseType;

	private int _ShopLicense;

	private int _PosAllowed;

	private int _RShopAllowed;

	private string _KeyStatus;

	private DateTime _ExpiryDate;

	private string _LicenseModel;

	private string _LoyaltyEnable;

	private string _AutoInvEnable;

	private string _EConnect;

	private string _HomeDelivery;

	private string _RestaurantVersion;

	private DateTime _SubscriptionExipiry;

	private bool _IntegratedGL;

	private int _OfflinePOS;

	private bool _vardirectRegistration;

	private string _FingerPrintsReceived;

	private string _FingerPrintSent;

	private string _BISubscription;

	private string _BIExpiry;

	private string _ERPEncryption;

	private int _AppID;

	private string _AppKey;

	private string _AppLicense;

	private DateTime _EConnectAPIExpiry;

	private DateTime _BIAPIExpiry;

	private string _POSBaseLineItem;

	private string _ShopifyEnable;

	private DateTime _ShopifyDate;

	private string _HankersEnable;

	private string _AvgSalesBaseInv;

	private string _CompanyName;

	private string _FBR;

	private string _Tablet;

	internal virtual Button OK_Button
	{
		[DebuggerNonUserCode]
		get
		{
			return _OK_Button;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = OK_Button_Click;
			if (_OK_Button != null)
			{
				_OK_Button.Click -= value2;
			}
			_OK_Button = value;
			if (_OK_Button != null)
			{
				_OK_Button.Click += value2;
			}
		}
	}

	internal virtual Button Cancel_Button
	{
		[DebuggerNonUserCode]
		get
		{
			return _Cancel_Button;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Cancel_Button_Click;
			if (_Cancel_Button != null)
			{
				_Cancel_Button.Click -= value2;
			}
			_Cancel_Button = value;
			if (_Cancel_Button != null)
			{
				_Cancel_Button.Click += value2;
			}
		}
	}

	internal virtual GroupBox grpLiceseInfo
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpLiceseInfo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpLiceseInfo = value;
		}
	}

	internal virtual TextBox txtType
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtType = value;
		}
	}

	internal virtual Label Label3
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label3 = value;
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

	internal virtual Label lblShop
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblShop;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblShop = value;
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

	internal virtual TextBox txtRShops
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRShops;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRShops = value;
		}
	}

	internal virtual TextBox txtPos
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPos;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtPos = value;
		}
	}

	internal virtual TextBox txtShops
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtShops;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtShops = value;
		}
	}

	internal virtual TextBox txtOfflinePOS
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtOfflinePOS;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtOfflinePOS = value;
		}
	}

	internal virtual Label lblGLIntegrationLicense
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblGLIntegrationLicense;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblGLIntegrationLicense = value;
		}
	}

	internal virtual Label lblOfflinePOS
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblOfflinePOS;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblOfflinePOS = value;
		}
	}

	internal virtual CheckBox chkGLIntegration
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkGLIntegration;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkGLIntegration = value;
		}
	}

	internal virtual Label lblSubscrtionExpDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblSubscrtionExpDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblSubscrtionExpDate = value;
		}
	}

	internal virtual TextBox txtSubscriptionExpDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSubscriptionExpDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtSubscriptionExpDate = value;
		}
	}

	internal virtual Label LblStatus
	{
		[DebuggerNonUserCode]
		get
		{
			return _LblStatus;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LblStatus = value;
		}
	}

	internal virtual TextBox txtProductKey
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtProductKey;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtProductKey = value;
		}
	}

	public virtual ProgressBar PB
	{
		[DebuggerNonUserCode]
		get
		{
			return _PB;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PB = value;
		}
	}

	internal virtual Button btnAPI
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnAPI;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnAPI_Click;
			if (_btnAPI != null)
			{
				_btnAPI.Click -= value2;
			}
			_btnAPI = value;
			if (_btnAPI != null)
			{
				_btnAPI.Click += value2;
			}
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
		if ((disposing && components != null) ? true : false)
		{
			components.Dispose();
		}
		base.Dispose(disposing);
	}

	[System.Diagnostics.DebuggerStepThrough]
	private void InitializeComponent()
	{
		this.OK_Button = new System.Windows.Forms.Button();
		this.Cancel_Button = new System.Windows.Forms.Button();
		this.grpLiceseInfo = new System.Windows.Forms.GroupBox();
		this.lblSubscrtionExpDate = new System.Windows.Forms.Label();
		this.txtSubscriptionExpDate = new System.Windows.Forms.TextBox();
		this.chkGLIntegration = new System.Windows.Forms.CheckBox();
		this.txtOfflinePOS = new System.Windows.Forms.TextBox();
		this.lblGLIntegrationLicense = new System.Windows.Forms.Label();
		this.lblOfflinePOS = new System.Windows.Forms.Label();
		this.txtRShops = new System.Windows.Forms.TextBox();
		this.txtPos = new System.Windows.Forms.TextBox();
		this.txtShops = new System.Windows.Forms.TextBox();
		this.txtType = new System.Windows.Forms.TextBox();
		this.Label3 = new System.Windows.Forms.Label();
		this.Label2 = new System.Windows.Forms.Label();
		this.lblShop = new System.Windows.Forms.Label();
		this.Label1 = new System.Windows.Forms.Label();
		this.LblStatus = new System.Windows.Forms.Label();
		this.txtProductKey = new System.Windows.Forms.TextBox();
		this.PB = new System.Windows.Forms.ProgressBar();
		this.btnAPI = new System.Windows.Forms.Button();
		this.grpLiceseInfo.SuspendLayout();
		this.SuspendLayout();
		System.Windows.Forms.Button oK_Button = this.OK_Button;
		System.Drawing.Point location = new System.Drawing.Point(376, 158);
		oK_Button.Location = location;
		this.OK_Button.Name = "OK_Button";
		System.Windows.Forms.Button oK_Button2 = this.OK_Button;
		System.Drawing.Size size = new System.Drawing.Size(78, 22);
		oK_Button2.Size = size;
		this.OK_Button.TabIndex = 0;
		this.OK_Button.Text = "Activate";
		this.Cancel_Button.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		System.Windows.Forms.Button cancel_Button = this.Cancel_Button;
		location = new System.Drawing.Point(460, 158);
		cancel_Button.Location = location;
		this.Cancel_Button.Name = "Cancel_Button";
		System.Windows.Forms.Button cancel_Button2 = this.Cancel_Button;
		size = new System.Drawing.Size(78, 22);
		cancel_Button2.Size = size;
		this.Cancel_Button.TabIndex = 1;
		this.Cancel_Button.Text = "Cancel";
		this.grpLiceseInfo.Controls.Add(this.lblSubscrtionExpDate);
		this.grpLiceseInfo.Controls.Add(this.txtSubscriptionExpDate);
		this.grpLiceseInfo.Controls.Add(this.chkGLIntegration);
		this.grpLiceseInfo.Controls.Add(this.txtOfflinePOS);
		this.grpLiceseInfo.Controls.Add(this.lblGLIntegrationLicense);
		this.grpLiceseInfo.Controls.Add(this.lblOfflinePOS);
		this.grpLiceseInfo.Controls.Add(this.txtRShops);
		this.grpLiceseInfo.Controls.Add(this.txtPos);
		this.grpLiceseInfo.Controls.Add(this.txtShops);
		this.grpLiceseInfo.Controls.Add(this.txtType);
		this.grpLiceseInfo.Controls.Add(this.Label3);
		this.grpLiceseInfo.Controls.Add(this.Label2);
		this.grpLiceseInfo.Controls.Add(this.lblShop);
		this.grpLiceseInfo.Controls.Add(this.Label1);
		System.Windows.Forms.GroupBox groupBox = this.grpLiceseInfo;
		location = new System.Drawing.Point(14, 71);
		groupBox.Location = location;
		this.grpLiceseInfo.Name = "grpLiceseInfo";
		System.Windows.Forms.GroupBox groupBox2 = this.grpLiceseInfo;
		size = new System.Drawing.Size(553, 70);
		groupBox2.Size = size;
		this.grpLiceseInfo.TabIndex = 2;
		this.grpLiceseInfo.TabStop = false;
		this.grpLiceseInfo.Text = "License Informations";
		this.grpLiceseInfo.Visible = false;
		this.lblSubscrtionExpDate.AutoSize = true;
		System.Windows.Forms.Label label = this.lblSubscrtionExpDate;
		location = new System.Drawing.Point(256, 45);
		label.Location = location;
		this.lblSubscrtionExpDate.Name = "lblSubscrtionExpDate";
		System.Windows.Forms.Label label2 = this.lblSubscrtionExpDate;
		size = new System.Drawing.Size(127, 13);
		label2.Size = size;
		this.lblSubscrtionExpDate.TabIndex = 10;
		this.lblSubscrtionExpDate.Text = "Subscrtion Exp Date:";
		System.Windows.Forms.TextBox textBox = this.txtSubscriptionExpDate;
		location = new System.Drawing.Point(395, 42);
		textBox.Location = location;
		this.txtSubscriptionExpDate.Name = "txtSubscriptionExpDate";
		this.txtSubscriptionExpDate.ReadOnly = true;
		System.Windows.Forms.TextBox textBox2 = this.txtSubscriptionExpDate;
		size = new System.Drawing.Size(112, 20);
		textBox2.Size = size;
		this.txtSubscriptionExpDate.TabIndex = 9;
		this.txtSubscriptionExpDate.Tag = "ReadOnly";
		this.txtSubscriptionExpDate.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.chkGLIntegration.AutoSize = true;
		this.chkGLIntegration.Enabled = false;
		System.Windows.Forms.CheckBox checkBox = this.chkGLIntegration;
		location = new System.Drawing.Point(225, 45);
		checkBox.Location = location;
		this.chkGLIntegration.Name = "chkGLIntegration";
		System.Windows.Forms.CheckBox checkBox2 = this.chkGLIntegration;
		size = new System.Drawing.Size(15, 14);
		checkBox2.Size = size;
		this.chkGLIntegration.TabIndex = 6;
		this.chkGLIntegration.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox3 = this.txtOfflinePOS;
		location = new System.Drawing.Point(83, 42);
		textBox3.Location = location;
		this.txtOfflinePOS.Name = "txtOfflinePOS";
		this.txtOfflinePOS.ReadOnly = true;
		System.Windows.Forms.TextBox textBox4 = this.txtOfflinePOS;
		size = new System.Drawing.Size(46, 20);
		textBox4.Size = size;
		this.txtOfflinePOS.TabIndex = 5;
		this.txtOfflinePOS.Tag = "ReadOnly";
		this.txtOfflinePOS.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.lblGLIntegrationLicense.AutoSize = true;
		System.Windows.Forms.Label label3 = this.lblGLIntegrationLicense;
		location = new System.Drawing.Point(132, 45);
		label3.Location = location;
		this.lblGLIntegrationLicense.Name = "lblGLIntegrationLicense";
		System.Windows.Forms.Label label4 = this.lblGLIntegrationLicense;
		size = new System.Drawing.Size(92, 13);
		label4.Size = size;
		this.lblGLIntegrationLicense.TabIndex = 2;
		this.lblGLIntegrationLicense.Text = "GL Integration:";
		this.lblOfflinePOS.AutoSize = true;
		System.Windows.Forms.Label label5 = this.lblOfflinePOS;
		location = new System.Drawing.Point(6, 45);
		label5.Location = location;
		this.lblOfflinePOS.Name = "lblOfflinePOS";
		System.Windows.Forms.Label label6 = this.lblOfflinePOS;
		size = new System.Drawing.Size(77, 13);
		label6.Size = size;
		this.lblOfflinePOS.TabIndex = 3;
		this.lblOfflinePOS.Text = "Offline POS:";
		System.Windows.Forms.TextBox textBox5 = this.txtRShops;
		location = new System.Drawing.Point(461, 16);
		textBox5.Location = location;
		this.txtRShops.Name = "txtRShops";
		this.txtRShops.ReadOnly = true;
		System.Windows.Forms.TextBox textBox6 = this.txtRShops;
		size = new System.Drawing.Size(46, 20);
		textBox6.Size = size;
		this.txtRShops.TabIndex = 1;
		this.txtRShops.Tag = "ReadOnly";
		this.txtRShops.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		System.Windows.Forms.TextBox textBox7 = this.txtPos;
		location = new System.Drawing.Point(343, 16);
		textBox7.Location = location;
		this.txtPos.Name = "txtPos";
		this.txtPos.ReadOnly = true;
		System.Windows.Forms.TextBox textBox8 = this.txtPos;
		size = new System.Drawing.Size(46, 20);
		textBox8.Size = size;
		this.txtPos.TabIndex = 1;
		this.txtPos.Tag = "ReadOnly";
		this.txtPos.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		System.Windows.Forms.TextBox textBox9 = this.txtShops;
		location = new System.Drawing.Point(249, 16);
		textBox9.Location = location;
		this.txtShops.Name = "txtShops";
		this.txtShops.ReadOnly = true;
		System.Windows.Forms.TextBox textBox10 = this.txtShops;
		size = new System.Drawing.Size(46, 20);
		textBox10.Size = size;
		this.txtShops.TabIndex = 1;
		this.txtShops.Tag = "ReadOnly";
		this.txtShops.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		System.Windows.Forms.TextBox textBox11 = this.txtType;
		location = new System.Drawing.Point(99, 16);
		textBox11.Location = location;
		this.txtType.Name = "txtType";
		this.txtType.ReadOnly = true;
		System.Windows.Forms.TextBox textBox12 = this.txtType;
		size = new System.Drawing.Size(92, 20);
		textBox12.Size = size;
		this.txtType.TabIndex = 1;
		this.txtType.Tag = "ReadOnly";
		this.txtType.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label7 = this.Label3;
		location = new System.Drawing.Point(395, 19);
		label7.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label8 = this.Label3;
		size = new System.Drawing.Size(59, 13);
		label8.Size = size;
		this.Label3.TabIndex = 0;
		this.Label3.Text = "R Shops:";
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label9 = this.Label2;
		location = new System.Drawing.Point(301, 19);
		label9.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label10 = this.Label2;
		size = new System.Drawing.Size(36, 13);
		label10.Size = size;
		this.Label2.TabIndex = 0;
		this.Label2.Text = "POS:";
		this.lblShop.AutoSize = true;
		System.Windows.Forms.Label label11 = this.lblShop;
		location = new System.Drawing.Point(197, 19);
		label11.Location = location;
		this.lblShop.Name = "lblShop";
		System.Windows.Forms.Label label12 = this.lblShop;
		size = new System.Drawing.Size(46, 13);
		label12.Size = size;
		this.lblShop.TabIndex = 0;
		this.lblShop.Text = "Shops:";
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label13 = this.Label1;
		location = new System.Drawing.Point(6, 19);
		label13.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label14 = this.Label1;
		size = new System.Drawing.Size(87, 13);
		label14.Size = size;
		this.Label1.TabIndex = 0;
		this.Label1.Text = "License Type:";
		this.LblStatus.AutoSize = true;
		System.Windows.Forms.Label lblStatus = this.LblStatus;
		location = new System.Drawing.Point(11, 9);
		lblStatus.Location = location;
		this.LblStatus.Name = "LblStatus";
		System.Windows.Forms.Label lblStatus2 = this.LblStatus;
		size = new System.Drawing.Size(240, 13);
		lblStatus2.Size = size;
		this.LblStatus.TabIndex = 3;
		this.LblStatus.Text = "Enter product key provided by Lumensoft";
		this.txtProductKey.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox13 = this.txtProductKey;
		location = new System.Drawing.Point(14, 34);
		textBox13.Location = location;
		this.txtProductKey.Multiline = true;
		this.txtProductKey.Name = "txtProductKey";
		System.Windows.Forms.TextBox textBox14 = this.txtProductKey;
		size = new System.Drawing.Size(507, 31);
		textBox14.Size = size;
		this.txtProductKey.TabIndex = 4;
		System.Windows.Forms.ProgressBar pB = this.PB;
		location = new System.Drawing.Point(14, 34);
		pB.Location = location;
		this.PB.MarqueeAnimationSpeed = 50;
		this.PB.Name = "PB";
		System.Windows.Forms.ProgressBar pB2 = this.PB;
		size = new System.Drawing.Size(507, 31);
		pB2.Size = size;
		this.PB.Style = System.Windows.Forms.ProgressBarStyle.Marquee;
		this.PB.TabIndex = 5;
		System.Windows.Forms.Button button = this.btnAPI;
		location = new System.Drawing.Point(253, 158);
		button.Location = location;
		this.btnAPI.Name = "btnAPI";
		System.Windows.Forms.Button button2 = this.btnAPI;
		size = new System.Drawing.Size(117, 22);
		button2.Size = size;
		this.btnAPI.TabIndex = 6;
		this.btnAPI.Text = "Activate API";
		this.btnAPI.UseVisualStyleBackColor = true;
		this.AcceptButton = this.OK_Button;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(7f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.CancelButton = this.Cancel_Button;
		size = new System.Drawing.Size(566, 186);
		this.ClientSize = size;
		this.Controls.Add(this.PB);
		this.Controls.Add(this.txtProductKey);
		this.Controls.Add(this.LblStatus);
		this.Controls.Add(this.btnAPI);
		this.Controls.Add(this.Cancel_Button);
		this.Controls.Add(this.OK_Button);
		this.Controls.Add(this.grpLiceseInfo);
		this.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmProductRegisteration";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Activate product online";
		this.grpLiceseInfo.ResumeLayout(false);
		this.grpLiceseInfo.PerformLayout();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private bool GetActivationInformation(string[] ProductKeyInfo)
	{
		try
		{
			_LicenseType = ProductKeyInfo[0];
			_ShopLicense = Conversions.ToInteger(ProductKeyInfo[1]);
			_PosAllowed = Conversions.ToInteger(ProductKeyInfo[2]);
			_RShopAllowed = Conversions.ToInteger(ProductKeyInfo[3]);
			try
			{
				_ExpiryDate = Conversions.ToDate(ProductKeyInfo[5]);
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ref DateTime expiryDate = ref _ExpiryDate;
				expiryDate = new DateTime(2011, 3, 31);
				ProjectData.ClearProjectError();
			}
			_LicenseModel = ProductKeyInfo[6];
			_LoyaltyEnable = ProductKeyInfo[7];
			_AutoInvEnable = ProductKeyInfo[8];
			_EConnect = ProductKeyInfo[9];
			_HomeDelivery = ProductKeyInfo[10];
			_RestaurantVersion = ProductKeyInfo[11];
			try
			{
				_SubscriptionExipiry = Conversions.ToDate(ProductKeyInfo[12]);
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				_SubscriptionExipiry = DateTime.Now.Date;
				ProjectData.ClearProjectError();
			}
			_IntegratedGL = Conversions.ToBoolean(ProductKeyInfo[13]);
			_OfflinePOS = Conversions.ToInteger(ProductKeyInfo[14]);
			_vardirectRegistration = Conversions.ToBoolean(ProductKeyInfo[15]);
			_FingerPrintsReceived = ProductKeyInfo[16];
			_FingerPrintSent = ProductKeyInfo[17];
			_BISubscription = ProductKeyInfo[18];
			_BIExpiry = ProductKeyInfo[19];
			_ERPEncryption = ProductKeyInfo[20];
			_AppID = Conversions.ToInteger(ProductKeyInfo[21]);
			_AppKey = ProductKeyInfo[22];
			_AppLicense = ProductKeyInfo[23];
			_EConnectAPIExpiry = Conversions.ToDate(ProductKeyInfo[24]);
			_BIAPIExpiry = Conversions.ToDate(ProductKeyInfo[25]);
			_CompanyName = ProductKeyInfo[26];
			_POSBaseLineItem = ProductKeyInfo[27];
			_ShopifyEnable = ProductKeyInfo[28];
			_ShopifyDate = Conversions.ToDate(ProductKeyInfo[29]);
			_HankersEnable = ProductKeyInfo[30];
			_AvgSalesBaseInv = ProductKeyInfo[31];
			_FBR = ProductKeyInfo[32];
			_Tablet = ProductKeyInfo[33];
			bool result = default(bool);
			return result;
		}
		catch (Exception ex5)
		{
			ProjectData.SetProjectError(ex5);
			Exception ex6 = ex5;
			throw ex6;
		}
		finally
		{
		}
	}

	private bool ValidateHardware(string strFingerPrint)
	{
		int num = 0;
		int num2 = 0;
		checked
		{
			try
			{
				string expression = global::Utility.Utility.SymmetricEncryption.Decrypt(strFingerPrint, "f");
				string[] array = Strings.Split(expression, ",");
				int lowerBound = array.GetLowerBound(0);
				int upperBound = array.GetUpperBound(0);
				int num3 = lowerBound;
				while (true)
				{
					int num4 = num3;
					int num5 = upperBound;
					if (num4 > num5)
					{
						break;
					}
					switch (num3)
					{
					case 0:
						if (array[num3].ToString().Trim().Replace(" ", "")
							.Replace("-", "")
							.Replace("0", "")
							.Length > 1)
						{
							num++;
						}
						break;
					case 1:
						if (array[num3].ToString().Trim().Replace(" ", "")
							.Replace("-", "")
							.Replace("0", "")
							.Length > 1)
						{
							num++;
						}
						break;
					case 2:
						if (array[num3].ToString().Trim().Replace(" ", "")
							.Replace("-", "")
							.Replace("0", "")
							.Length > 1)
						{
							num2++;
						}
						break;
					case 3:
						if (array[num3].ToString().Trim().Replace(" ", "")
							.Replace("-", "")
							.Replace("0", "")
							.Length > 1)
						{
							num2++;
						}
						break;
					}
					num3++;
				}
				if ((num > 0 && num2 > 0) ? true : false)
				{
					return true;
				}
				return false;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
		}
	}

	public string getFingerPrintsWithSystemSpecs(string strFingerPrint)
	{
		try
		{
			string expression = global::Utility.Utility.SymmetricEncryption.Decrypt(strFingerPrint, "f");
			string[] array = Strings.Split(expression, ",");
			int lowerBound = array.GetLowerBound(0);
			int upperBound = array.GetUpperBound(0);
			int num = lowerBound;
			string text4 = default(string);
			string text2 = default(string);
			string text3 = default(string);
			string text = default(string);
			while (true)
			{
				int num2 = num;
				int num3 = upperBound;
				if (num2 > num3)
				{
					break;
				}
				switch (num)
				{
				case 0:
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(array[num].Trim(), "", TextCompare: false) != 0)
					{
						text4 = global::Utility.Utility.SymmetricEncryption.Encrypt(array[num].Trim(), "f");
					}
					break;
				case 1:
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(array[num].Trim(), "", TextCompare: false) != 0)
					{
						text2 = global::Utility.Utility.SymmetricEncryption.Encrypt(array[num].Trim(), "f");
					}
					break;
				case 2:
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(array[num].Trim(), "", TextCompare: false) != 0)
					{
						text3 = global::Utility.Utility.SymmetricEncryption.Encrypt(array[num].Trim(), "f");
					}
					break;
				case 3:
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(array[num].Trim(), "", TextCompare: false) != 0)
					{
						text = global::Utility.Utility.SymmetricEncryption.Encrypt(array[num].Trim(), "f");
					}
					break;
				}
				num = checked(num + 1);
			}
			return text4 + "\r\n" + text2 + "\r\n" + text3 + "\r\n" + text;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public bool ValidateKeys(string strFingerPrint, string strRegistrationKey, string strOnlineKey = "", string LicenseExpirateDate = "")
	{
		checked
		{
			try
			{
				int num = 0;
				int num2 = 0;
				bool flag = false;
				bool flag2 = false;
				bool flag3 = false;
				string[] array = Strings.Split(global::Utility.Utility.SymmetricEncryption.Decrypt(strFingerPrint, "f"), ",");
				array[0] = array[0].ToString().Trim();
				array[1] = array[1].ToString().Trim();
				array[2] = array[2].ToString().Trim();
				array[3] = array[3].ToString().Trim();
				string[] array2 = Strings.Split(global::Utility.Utility.SymmetricEncryption.Decrypt(strRegistrationKey, "f"), ",");
				int num3 = array.Length - 1;
				int num4 = 0;
				while (true)
				{
					int num5 = num4;
					int num6 = num3;
					if (num5 > num6)
					{
						break;
					}
					int num7 = array2.Length - 1;
					int num8 = 0;
					while (true)
					{
						int num9 = num8;
						num6 = num7;
						if (num9 > num6)
						{
							break;
						}
						if ((array[num4].ToString().Trim().Replace("-", "")
							.Length > 1 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(array[num4].ToString().Trim().Replace("-", ""), array2[num8].ToString().Trim().Replace("-", ""), TextCompare: false) == 0) ? true : false)
						{
							if (num4 < 2)
							{
								num++;
							}
							else
							{
								num2++;
							}
							break;
						}
						num8++;
					}
					num4++;
				}
				if ((num >= 1 && num2 >= 1) ? true : false)
				{
					return true;
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
			bool result = default(bool);
			return result;
		}
	}

	private bool CompareFingerPrints(string ServerValue, string LocalValue)
	{
		bool result = default(bool);
		try
		{
			if (ValidateKeys(ServerValue, LocalValue))
			{
				result = true;
				return result;
			}
			result = false;
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public bool RegisterProduct(string FingerPrints)
	{
		bool result;
		try
		{
			PB.Visible = true;
			LblStatus.Text = "Checking hardware support please wait...";
			Application.DoEvents();
			if (!ValidateHardware(FingerPrints))
			{
				LblStatus.Text = "Hardware not supported...";
				Application.DoEvents();
				PB.Visible = false;
				Interaction.MsgBox("Hardware not supported...\nPlease contact Lumensoft for more details", MsgBoxStyle.Critical, "Lumensoft");
				result = false;
			}
			else
			{
				Application.DoEvents();
				Testing_Service testing_Service = new Testing_Service();
				DataTable keyData = testing_Service.getKeyData(txtProductKey.Text);
				string text = keyData.Rows[0].ItemArray[0].ToString();
				LblStatus.Text = "Verifying your product key";
				Application.DoEvents();
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, "", TextCompare: false) == 0)
				{
					LblStatus.Text = "Could not find product key";
					Application.DoEvents();
					PB.Visible = false;
					Interaction.MsgBox("Invalid key entered", MsgBoxStyle.Critical, "Lumensoft server response");
					result = false;
				}
				else
				{
					LblStatus.Text = "Product key found checking current status of key";
					Application.DoEvents();
					string[] array = Strings.Split(text, ",");
					_KeyStatus = array[4];
					GetActivationInformation(array);
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(_KeyStatus, "Disable", TextCompare: false) == 0)
					{
						LblStatus.Text = "Product key is not issued yet";
						Application.DoEvents();
						PB.Visible = false;
						Interaction.MsgBox("Invalid key entered", MsgBoxStyle.Critical, "Lumensoft server response");
						result = false;
					}
					else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(_KeyStatus, "Issued", TextCompare: false) == 0)
					{
						LblStatus.Text = "Registering product key on the server";
						Application.DoEvents();
						if (!testing_Service.ActivateAndRegisterKey(txtProductKey.Text, FingerPrints, getFingerPrintsWithSystemSpecs(FingerPrints)))
						{
							Interaction.MsgBox("Activation failed, please try again later", MsgBoxStyle.Critical, "Lumensoft server response");
							goto IL_04d4;
						}
						GetActivationInformation(array);
						_KeyStatus = "Activated";
						_FingerPrintSent = getFingerPrintsWithSystemSpecs(FingerPrints);
						Interaction.MsgBox("Your product is successfully activated\nThank you for using Lumensoft Products", MsgBoxStyle.Information, "Lumensoft server response");
						result = true;
					}
					else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(_KeyStatus, "Register", TextCompare: false) == 0)
					{
						LblStatus.Text = "System is validating your system information";
						Application.DoEvents();
						if (CompareFingerPrints(_FingerPrintsReceived, FingerPrints.ToString()))
						{
							Interaction.MsgBox("Invalid key entered", MsgBoxStyle.Critical, "Lumensoft server response");
							result = false;
						}
						else
						{
							LblStatus.Text = "System is verifying activation information from server";
							Application.DoEvents();
							GetActivationInformation(array);
							Interaction.MsgBox("Your product registeration is in process\nplease contact Lumensoft for more details", MsgBoxStyle.Information, "Lumensoft server response");
							result = true;
						}
					}
					else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(_KeyStatus, "Active", TextCompare: false) == 0)
					{
						LblStatus.Text = "System is validating your system information";
						Application.DoEvents();
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(_FingerPrintsReceived, FingerPrints.ToString().Trim(), TextCompare: false) != 0)
						{
							LblStatus.Text = "Hardware information did not match with server information";
							Interaction.MsgBox("Invalid key entered", MsgBoxStyle.Critical, "Lumensoft server response");
							result = false;
						}
						else
						{
							LblStatus.Text = "Product key authunticated successfully";
							Application.DoEvents();
							LblStatus.Text = "System is verifying activation information from server";
							Application.DoEvents();
							if (_FingerPrintSent.ToString().Length <= 0)
							{
								Interaction.MsgBox("Your product registeration is in process\nPlease contact Lumensoft for more details", MsgBoxStyle.Information, "Lumensoft server response");
								result = false;
							}
							else
							{
								LblStatus.Text = "System is collecting informations from the server";
								Application.DoEvents();
								if (!testing_Service.ActivateKey(txtProductKey.Text))
								{
									Interaction.MsgBox("Activation failed, please try again later", MsgBoxStyle.Critical, "Lumensoft server response");
									goto IL_04d4;
								}
								Interaction.MsgBox("Your product is successfully activated\nThank you for using Lumensoft Products", MsgBoxStyle.Information, "Lumensoft server response");
								result = true;
							}
						}
					}
					else
					{
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(_KeyStatus, "Activated", TextCompare: false) != 0)
						{
							goto IL_04d4;
						}
						LblStatus.Text = "System is validating your system information";
						Application.DoEvents();
						if (!CompareFingerPrints(_FingerPrintsReceived.ToString(), FingerPrints.ToString()))
						{
							Interaction.MsgBox("Invalid key entered", MsgBoxStyle.Critical, "Lumensoft server response");
							result = false;
						}
						else
						{
							LblStatus.Text = "Product key is already registerd";
							Application.DoEvents();
							Interaction.MsgBox("Your product is successfully activated\nThank you for using Lumensoft Products", MsgBoxStyle.Information, "Lumensoft server response");
							result = true;
						}
					}
				}
			}
			goto end_IL_0002;
			IL_04d4:
			result = true;
			end_IL_0002:;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Interaction.MsgBox(ex2.Message, MsgBoxStyle.Critical, "Lumensoft server response");
			result = false;
			ProjectData.ClearProjectError();
		}
		finally
		{
			PB.Visible = false;
			LblStatus.Text = "Enter product key provided by Lumensoft";
			Application.DoEvents();
		}
		return result;
	}

	private void OK_Button_Click(object sender, EventArgs e)
	{
		RegisterProductDAL registerProductDAL = new RegisterProductDAL();
		Testing_Service testing_Service = new Testing_Service();
		DataTable keyData = testing_Service.getKeyData(txtProductKey.Text);
		string text = keyData.Rows[0].ItemArray[0].ToString();
		string fingerPrint = new RegisterProductDAL().GetFingerPrint();
		if (!RegisterProduct(fingerPrint))
		{
			return;
		}
		txtType.Text = _LicenseType;
		txtPos.Text = Conversions.ToString(_PosAllowed);
		txtShops.Text = Conversions.ToString(_ShopLicense);
		txtRShops.Text = Conversions.ToString(_RShopAllowed);
		new SystemConfigurationDAL().UpdateRCMSKey("LicenseCompanyName", _CompanyName);
		new SystemConfigurationDAL().UpdateRCMSKey("44FB0CEF95ACBB3D7E240B9B48B8D2D4FBCF49C720CE402F82A694CBFF37D481", _LoyaltyEnable);
		new SystemConfigurationDAL().UpdateRCMSKey("ECE52DFD60871F3003E2F1B791352A25204EF229E36BBF31D67F888ED9BB147C", _AutoInvEnable);
		if (Conversions.ToDouble(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f")) != 3.0)
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(_LoyaltyEnable, "", TextCompare: false) == 0)
			{
				new SystemConfigurationDAL().UpdateRCMSKey("MemberClubPointSystemAvailable", "False");
			}
			else
			{
				object[] array = Strings.Split(global::Utility.Utility.SymmetricEncryption.Decrypt(_LoyaltyEnable, "f"), "-");
				string[] array2 = Strings.Split(global::Utility.Utility.GetSystemConfigurationValue("OnlineRegistrationKey"), "-");
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(array[0], "OfferValid", TextCompare: false))
				{
					new SystemConfigurationDAL().UpdateRCMSKey("MemberClubPointSystemAvailable", "True");
				}
				else
				{
					new SystemConfigurationDAL().UpdateRCMSKey("MemberClubPointSystemAvailable", "False");
				}
			}
		}
		string text2 = Strings.Right(_BISubscription, 5);
		string text3 = Strings.Right(txtProductKey.Text, 5);
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text4 = "Update tblrcmsconfiguration set config_value = encryptByPassPhrase('" + text2 + "','" + _BISubscription + "' )  where config_name = 'BISubscription'";
			SqlTransaction trans = sqlTransaction;
			string commandText = text4;
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected);
			ActivityLog activityLog = new ActivityLog();
			activityLog.SQLType = "Update";
			activityLog.TableName = "tblrcmsconfiguration";
			activityLog.SQL = text4;
			activityLog.ShopID = 0;
			UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
			sqlTransaction.Commit();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			sqlTransaction.Rollback();
			ProjectData.ClearProjectError();
		}
		finally
		{
			sqlConnection.Close();
		}
		try
		{
			_BIExpiry = _BIExpiry + "-" + text3;
			string text4 = "Update tblrcmsconfiguration set config_value = encryptByPassPhrase('" + text3 + "', '" + _BIExpiry + "')  where config_name = 'BIExpiry'";
			sqlConnection.Open();
			sqlTransaction = sqlConnection.BeginTransaction();
			SqlTransaction trans2 = sqlTransaction;
			string commandText2 = text4;
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(trans2, CommandType.Text, commandText2, null, ref RecrodAffected);
			ActivityLog activityLog2 = new ActivityLog();
			activityLog2.SQLType = "Update";
			activityLog2.TableName = "tblrcmsconfiguration";
			activityLog2.SQL = text4;
			activityLog2.ShopID = 0;
			UtilityDAL.BuildSQLLog(activityLog2, sqlTransaction);
			sqlTransaction.Commit();
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			sqlTransaction.Rollback();
			ProjectData.ClearProjectError();
		}
		finally
		{
			sqlConnection.Close();
		}
		string text5 = Strings.Right(_ERPEncryption, 5);
		SqlConnection sqlConnection2 = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection2.Open();
		SqlTransaction sqlTransaction2 = sqlConnection2.BeginTransaction();
		try
		{
			string text6 = "Update tblrcmsconfiguration set config_value = encryptByPassPhrase('" + text5 + "','" + _ERPEncryption + "' )  where config_name = 'SAPIntegration'";
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction2, CommandType.Text, text6, null, ref RecrodAffected);
			ActivityLog activityLog3 = new ActivityLog();
			activityLog3.SQLType = "Update";
			activityLog3.TableName = "tblrcmsconfiguration";
			activityLog3.SQL = text6;
			activityLog3.ShopID = 0;
			UtilityDAL.BuildSQLLog(activityLog3, sqlTransaction2);
			sqlTransaction2.Commit();
		}
		catch (Exception ex5)
		{
			ProjectData.SetProjectError(ex5);
			Exception ex6 = ex5;
			sqlTransaction2.Rollback();
			ProjectData.ClearProjectError();
		}
		finally
		{
			sqlConnection2.Close();
		}
		new SystemConfigurationDAL().UpdateRCMSKey("3FF26094E9D0E2C676615C96FC6E372E", global::Utility.Utility.SymmetricEncryption.Encrypt(Conversions.ToString(_AppID), "f"));
		new SystemConfigurationDAL().UpdateRCMSKey("9D5B14B75F29B8C7432010EAACA54433", global::Utility.Utility.SymmetricEncryption.Encrypt(_AppKey, "f"));
		new SystemConfigurationDAL().UpdateRCMSKey("C45893EEF9D70191EF363F944D0793E0", _AppLicense);
		new SystemConfigurationDAL().UpdateRCMSKey("9AAC8F86BE7163E4D21DAFA9A7E4AFB5ECFD0721A386870DF91E6391E8771F3E", global::Utility.Utility.SymmetricEncryption.Encrypt(Conversions.ToString(_EConnectAPIExpiry), "f"));
		new SystemConfigurationDAL().UpdateRCMSKey("E9D0A10DF57B85989AF8C708DA2AA5D2", global::Utility.Utility.SymmetricEncryption.Encrypt(Conversions.ToString(_BIAPIExpiry), "f"));
		new SystemConfigurationDAL().UpdateRCMSKey("0886B925CF1555059B3980631F6E4BA8", _EConnect);
		if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(_EConnect, "4A5D09ABBB68A0388624F4C5F8F05B6C", TextCompare: false) != 0)
		{
			new SystemConfigurationDAL().UpdateRCMSKey("Webstore_Data_Sync_Timer", "0");
		}
		new SystemConfigurationDAL().UpdateRCMSKey("HomeDeliveryModule", _HomeDelivery);
		new SystemConfigurationDAL().UpdateRCMSKey("6F5527660872411B4598F61684B13DA4FC48B688900169C4DF3FA75A34ABA191", _RestaurantVersion);
		bool flag = false;
		if (!string.IsNullOrEmpty(_RestaurantVersion) && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(_RestaurantVersion.Split('-')[0], "f").ToUpper(), "YES", TextCompare: false) == 0)
		{
			flag = true;
		}
		if (!flag)
		{
			new SystemConfigurationDAL().UpdateRCMSKey("Restaurant_Sales ", "False");
			SqlConnection sqlConnection3 = new SqlConnection(SQLHelper.CON_STR);
			sqlConnection3.Open();
			SqlTransaction sqlTransaction3 = sqlConnection3.BeginTransaction();
			try
			{
				string text7 = "UPDATE  tblShopConfiguration set   config_value = 'False'  WHERE config_name='Restaurant_Sales'";
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction3, CommandType.Text, text7, null, ref RecrodAffected);
				ActivityLog activityLog4 = new ActivityLog();
				activityLog4.SQLType = "Update";
				activityLog4.TableName = "tblShopConfiguration";
				activityLog4.SQL = text7;
				activityLog4.ShopID = 0;
				UtilityDAL.BuildSQLLog(activityLog4, sqlTransaction3);
				sqlTransaction3.Commit();
			}
			catch (Exception ex7)
			{
				ProjectData.SetProjectError(ex7);
				Exception ex8 = ex7;
				sqlTransaction3.Rollback();
				ProjectData.ClearProjectError();
			}
			finally
			{
				sqlConnection3.Close();
			}
		}
		txtOfflinePOS.Text = Conversions.ToString(_OfflinePOS);
		chkGLIntegration.Checked = _IntegratedGL;
		if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(_LicenseModel, "Standard", TextCompare: false) == 0)
		{
			lblSubscrtionExpDate.Visible = false;
			txtSubscriptionExpDate.Visible = false;
		}
		txtSubscriptionExpDate.Text = Conversions.ToString(_SubscriptionExipiry);
		grpLiceseInfo.Visible = true;
		if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(_KeyStatus, "Active", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(_KeyStatus, "Activated", TextCompare: false) == 0))
		{
			string strLicenseType;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(_LicenseType, "Personal", TextCompare: false) == 0)
			{
				strLicenseType = "1";
				bool flag2 = new SystemConfigurationDAL().UpdateRCMSKey("Candela Basic", "48A8190520F687F34AF9B03B66366C8B");
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(_LicenseType, "Professional", TextCompare: false) == 0)
			{
				strLicenseType = "2";
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(_LicenseType, "Enterprise", TextCompare: false) == 0)
			{
				strLicenseType = "3";
			}
			else
			{
				strLicenseType = "1";
				bool flag2 = new SystemConfigurationDAL().UpdateRCMSKey("Candela Basic", "4946C71E676CAD21F91278C06C9FDC7A");
			}
			string strDateKey = _SubscriptionExipiry.ToString("yyyy-MM-dd") + "|" + txtProductKey.Text;
			string strLicenseModel = _LicenseModel + "|" + txtProductKey.Text;
			bool flag3 = registerProductDAL.SetNoOfLicenses(_ShopLicense, _PosAllowed, _RShopAllowed, strLicenseType, _OfflinePOS, _IntegratedGL, strLicenseModel, strDateKey);
			registerProductDAL.RegisterProduct(fingerPrint, _FingerPrintSent, txtProductKey.Text, _ExpiryDate.ToString("yyyy-MM-dd"));
		}
		string str = global::Utility.Utility.SymmetricEncryption.Decrypt(_POSBaseLineItem, "f");
		if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Right(txtProductKey.Text, 5), Strings.Right(str, 5), TextCompare: false) == 0)
		{
			new SystemConfigurationDAL().UpdateRCMSKey("POSBaseLineItem", _POSBaseLineItem);
		}
		else
		{
			new SystemConfigurationDAL().UpdateRCMSKey("POSBaseLineItem", "");
		}
		try
		{
			string str2 = global::Utility.Utility.SymmetricEncryption.Decrypt(_ShopifyEnable, "f");
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Right(txtProductKey.Text, 5), Strings.Left(str2, 5), TextCompare: false) == 0)
			{
				new SystemConfigurationDAL().UpdateRCMSKey("IsEnabledShopifyIntegration", _ShopifyEnable);
			}
			else
			{
				new SystemConfigurationDAL().UpdateRCMSKey("IsEnabledShopifyIntegration", "");
			}
		}
		catch (Exception ex9)
		{
			ProjectData.SetProjectError(ex9);
			Exception ex10 = ex9;
			new SystemConfigurationDAL().UpdateRCMSKey("IsEnabledShopifyIntegration", "");
			ProjectData.ClearProjectError();
		}
		try
		{
			new SystemConfigurationDAL().UpdateRCMSKey("ShopifyDate", global::Utility.Utility.SymmetricEncryption.Encrypt(Conversions.ToString(_ShopifyDate), "f"));
		}
		catch (Exception ex11)
		{
			ProjectData.SetProjectError(ex11);
			Exception ex12 = ex11;
			ProjectData.ClearProjectError();
		}
		try
		{
			string str3 = global::Utility.Utility.SymmetricEncryption.Decrypt(_HankersEnable, "f");
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Right(txtProductKey.Text, 5), Strings.Right(str3, 5), TextCompare: false) == 0)
			{
				new SystemConfigurationDAL().UpdateRCMSKey("HankersIntegration", _HankersEnable);
			}
			else
			{
				new SystemConfigurationDAL().UpdateRCMSKey("HankersIntegration", "");
			}
		}
		catch (Exception ex13)
		{
			ProjectData.SetProjectError(ex13);
			Exception ex14 = ex13;
			new SystemConfigurationDAL().UpdateRCMSKey("HankersIntegration", "");
			ProjectData.ClearProjectError();
		}
		try
		{
			string str4 = global::Utility.Utility.SymmetricEncryption.Decrypt(_AvgSalesBaseInv, "f");
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Right(txtProductKey.Text, 5), Strings.Right(str4, 5), TextCompare: false) == 0)
			{
				new SystemConfigurationDAL().UpdateRCMSKey("AvgSalesBaseInv", _AvgSalesBaseInv);
			}
			else
			{
				new SystemConfigurationDAL().UpdateRCMSKey("AvgSalesBaseInv", "");
			}
		}
		catch (Exception ex15)
		{
			ProjectData.SetProjectError(ex15);
			Exception ex16 = ex15;
			new SystemConfigurationDAL().UpdateRCMSKey("AvgSalesBaseInv", "");
			ProjectData.ClearProjectError();
		}
		try
		{
			string str5 = global::Utility.Utility.SymmetricEncryption.Decrypt(_FBR, "f");
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Right(txtProductKey.Text, 5), Strings.Right(str5, 5), TextCompare: false) == 0)
			{
				new SystemConfigurationDAL().UpdateRCMSKey("FBRLicense", _FBR);
			}
			else
			{
				new SystemConfigurationDAL().UpdateRCMSKey("FBRLicense", "");
			}
		}
		catch (Exception ex17)
		{
			ProjectData.SetProjectError(ex17);
			Exception ex18 = ex17;
			new SystemConfigurationDAL().UpdateRCMSKey("FBRLicense", "");
			ProjectData.ClearProjectError();
		}
		try
		{
			string configValue = global::Utility.Utility.SymmetricEncryption.Encrypt(_Tablet, "f");
			new SystemConfigurationDAL().UpdateRCMSKey("AllowedTab", configValue);
		}
		catch (Exception ex19)
		{
			ProjectData.SetProjectError(ex19);
			Exception ex20 = ex19;
			new SystemConfigurationDAL().UpdateRCMSKey("AllowedTab", "");
			ProjectData.ClearProjectError();
		}
	}

	private void Cancel_Button_Click(object sender, EventArgs e)
	{
		PB.Visible = false;
		LblStatus.Text = "Enter product key provided by Lumensoft";
	}

	private void frmProductRegisteration_Load(object sender, EventArgs e)
	{
		try
		{
			PB.Visible = false;
			txtProductKey.Text = global::Utility.Utility.GetSystemConfigurationValue("OnlineRegistrationKey");
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	public frmProductRegisteration()
	{
		base.Load += frmProductRegisteration_Load;
		base.FormClosing += frmProductRegisteration_FormClosing;
		__ENCAddToList(this);
		_LicenseType = string.Empty;
		_ShopLicense = 0;
		_PosAllowed = 0;
		_RShopAllowed = 0;
		_KeyStatus = "Disable";
		_LoyaltyEnable = "";
		_AutoInvEnable = "";
		_EConnect = "";
		_HomeDelivery = "";
		_RestaurantVersion = "";
		_FingerPrintsReceived = "";
		_FingerPrintSent = string.Empty;
		_BISubscription = "";
		_ERPEncryption = "";
		_AppID = 0;
		_AppKey = "";
		_AppLicense = "";
		_POSBaseLineItem = "";
		_ShopifyEnable = "";
		_HankersEnable = "";
		_AvgSalesBaseInv = "";
		_CompanyName = "";
		_FBR = "";
		_Tablet = "";
		InitializeComponent();
	}

	private void frmProductRegisteration_FormClosing(object sender, FormClosingEventArgs e)
	{
		string[] array = global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("License_Model"), "f").Split('|');
		string[] array2 = global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Subscription_Expire_Date"), "f").Split('|');
		if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(array2[0].ToString(), "", TextCompare: false) != 0)
		{
			int days = DateTime.Parse(array2[0]).Subtract(DateTime.Now).Days;
			if (days >= 0)
			{
				ModUtlVariables.ActivateIt = true;
			}
			else
			{
				ModUtlVariables.ActivateIt = false;
			}
		}
	}

	private void btnAPI_Click(object sender, EventArgs e)
	{
		if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtProductKey.Text, "", TextCompare: false) == 0)
		{
			MessageBox.Show("Product key must be entered");
			return;
		}
		RegisterProductDAL registerProductDAL = new RegisterProductDAL();
		Testing_Service testing_Service = new Testing_Service();
		DataTable aPILicense = testing_Service.getAPILicense(txtProductKey.Text);
		string fingerPrint = new RegisterProductDAL().GetFingerPrint();
		checked
		{
			try
			{
				if (aPILicense != null)
				{
					if (aPILicense.Rows.Count > 0)
					{
						new SystemConfigurationDAL().ResetAPILicense();
						int num = aPILicense.Rows.Count - 1;
						int num2 = 0;
						while (true)
						{
							int num3 = num2;
							int num4 = num;
							if (num3 > num4)
							{
								break;
							}
							new SystemConfigurationDAL().UpdateAPILicense(Conversions.ToInteger(aPILicense.Rows[num2]["LicenseID"].ToString()), aPILicense.Rows[num2]["LicenseValue"].ToString(), aPILicense.Rows[num2]["LicenseDate"].ToString());
							num2++;
						}
						MessageBox.Show("Updated Successfully");
					}
					else
					{
						MessageBox.Show("No data found for update");
					}
				}
				else
				{
					MessageBox.Show("No data found for update");
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				MessageBox.Show(ex2.ToString());
				ProjectData.ClearProjectError();
			}
		}
	}
}
