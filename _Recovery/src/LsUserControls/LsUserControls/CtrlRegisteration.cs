using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using AEJ1l2HXek8M6gJJN1;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using MySql.Data.MySqlClient;
using MySql.Data.Types;
using Utility;
using zNiI4E5BCtDIeX2ZOu;

namespace LsUserControls;

[DesignerGenerated]
public class CtrlRegisteration : UserControl
{
	public enum EnumLicenseModel
	{
		Standard,
		Subscription
	}

	public enum EnumKeyStatus
	{
		Disable,
		Issued,
		Register,
		Active,
		Activated
	}

	private static ArrayList __ENCList;

	private IContainer components;

	[AccessedThroughProperty("ProgressBar")]
	private ProgressBar _ProgressBar;

	[AccessedThroughProperty("Label")]
	private Label _Label;

	[AccessedThroughProperty("EventLog1")]
	private EventLog _EventLog1;

	[AccessedThroughProperty("KeyTextBox")]
	private TextBox _KeyTextBox;

	private MySqlConnection cn;

	private MySqlDataAdapter Adp;

	private DataTable dt;

	private bool Loaded;

	private string _FingerPrintSent;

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

	internal virtual ProgressBar ProgressBar
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[DebuggerNonUserCode]
		get
		{
			return _ProgressBar;
		}
		[MethodImpl(MethodImplOptions.Synchronized | MethodImplOptions.NoInlining)]
		[DebuggerNonUserCode]
		set
		{
			_ProgressBar = value;
		}
	}

	internal virtual Label Label
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[DebuggerNonUserCode]
		get
		{
			return _Label;
		}
		[MethodImpl(MethodImplOptions.Synchronized | MethodImplOptions.NoInlining)]
		[DebuggerNonUserCode]
		set
		{
			if (_Label != null)
			{
				_Label.TextChanged -= Label_TextChanged;
			}
			_Label = value;
			if (_Label != null)
			{
				_Label.TextChanged += Label_TextChanged;
			}
		}
	}

	internal virtual EventLog EventLog1
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[DebuggerNonUserCode]
		get
		{
			return _EventLog1;
		}
		[MethodImpl(MethodImplOptions.Synchronized | MethodImplOptions.NoInlining)]
		[DebuggerNonUserCode]
		set
		{
			_EventLog1 = value;
		}
	}

	protected virtual TextBox KeyTextBox
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[DebuggerNonUserCode]
		get
		{
			return _KeyTextBox;
		}
		[MethodImpl(MethodImplOptions.Synchronized | MethodImplOptions.NoInlining)]
		[DebuggerNonUserCode]
		set
		{
			_KeyTextBox = value;
		}
	}

	public string LoyaltyEnable
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return _LoyaltyEnable;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			_LoyaltyEnable = value;
		}
	}

	public string AutoInvEnable
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return _AutoInvEnable;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			_AutoInvEnable = value;
		}
	}

	public string EConnect
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return _EConnect;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			_EConnect = value;
		}
	}

	public string HomeDelivery
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return _HomeDelivery;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			_HomeDelivery = value;
		}
	}

	public string RestaurantVersion
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return _RestaurantVersion;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			_RestaurantVersion = value;
		}
	}

	public string LicenseModel
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return _LicenseModel;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			_LicenseModel = value;
		}
	}

	public DateTime SubscriptionExpiry
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return _SubscriptionExipiry;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			_SubscriptionExipiry = value;
		}
	}

	public DateTime ExpiryDate
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return _ExpiryDate;
		}
	}

	public string KeyStatus
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return _KeyStatus;
		}
	}

	public string FingerPrintSent
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return _FingerPrintSent;
		}
	}

	public string LicenseType
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return _LicenseType;
		}
	}

	public int ShopLicense
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return _ShopLicense;
		}
	}

	public int PosAllowed
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return _PosAllowed;
		}
	}

	public int RShopAllowed
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return _RShopAllowed;
		}
	}

	public string key
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return KeyTextBox.Text.Trim();
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			KeyTextBox.Text = value;
		}
	}

	public bool IntegratedGL
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return _IntegratedGL;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			_IntegratedGL = value;
		}
	}

	public int OfflinePOS
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return _OfflinePOS;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			_OfflinePOS = value;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[DebuggerNonUserCode]
	static CtrlRegisteration()
	{
		i8QO9lNqVxxLTYJrQy.otENwvGzqd1WB();
		__ENCList = new ArrayList();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public CtrlRegisteration()
	{
		i8QO9lNqVxxLTYJrQy.otENwvGzqd1WB();
		base.Load += UserControl1_Load;
		__ENCList.Add(new WeakReference(this));
		cn = new MySqlConnection(JvcPLNnlO0s99rHu6y.HoWxXgoKb(116));
		Adp = new MySqlDataAdapter();
		dt = new DataTable();
		Loaded = false;
		_FingerPrintSent = string.Empty;
		_LicenseType = string.Empty;
		_ShopLicense = 0;
		_PosAllowed = 0;
		_RShopAllowed = 0;
		_KeyStatus = Conversions.ToString(0);
		_LoyaltyEnable = "";
		_AutoInvEnable = "";
		_EConnect = "";
		_HomeDelivery = "";
		_RestaurantVersion = "";
		InitializeComponent();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[DebuggerNonUserCode]
	protected override void Dispose(bool disposing)
	{
		if ((disposing && components != null) ? true : false)
		{
			components.Dispose();
		}
		base.Dispose(disposing);
	}

	[System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
	[System.Diagnostics.DebuggerStepThrough]
	private void InitializeComponent()
	{
		this.ProgressBar = new System.Windows.Forms.ProgressBar();
		this.Label = new System.Windows.Forms.Label();
		this.KeyTextBox = new System.Windows.Forms.TextBox();
		this.EventLog1 = new System.Diagnostics.EventLog();
		((System.ComponentModel.ISupportInitialize)this.EventLog1).BeginInit();
		this.SuspendLayout();
		this.ProgressBar.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.ProgressBar progressBar = this.ProgressBar;
		System.Drawing.Point location = new System.Drawing.Point(3, 20);
		progressBar.Location = location;
		this.ProgressBar.Name = zNiI4E5BCtDIeX2ZOu.JvcPLNnlO0s99rHu6y.HoWxXgoKb(454);
		System.Windows.Forms.ProgressBar progressBar2 = this.ProgressBar;
		System.Drawing.Size size = new System.Drawing.Size(411, 33);
		progressBar2.Size = size;
		this.ProgressBar.Style = System.Windows.Forms.ProgressBarStyle.Marquee;
		this.ProgressBar.TabIndex = 6;
		this.ProgressBar.Visible = false;
		this.Label.AccessibleDescription = zNiI4E5BCtDIeX2ZOu.JvcPLNnlO0s99rHu6y.HoWxXgoKb(480);
		this.Label.AutoSize = true;
		this.Label.Font = new System.Drawing.Font(zNiI4E5BCtDIeX2ZOu.JvcPLNnlO0s99rHu6y.HoWxXgoKb(494), 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label = this.Label;
		location = new System.Drawing.Point(3, 4);
		label.Location = location;
		this.Label.Name = zNiI4E5BCtDIeX2ZOu.JvcPLNnlO0s99rHu6y.HoWxXgoKb(512);
		System.Windows.Forms.Label label2 = this.Label;
		size = new System.Drawing.Size(278, 13);
		label2.Size = size;
		this.Label.TabIndex = 5;
		this.Label.Text = zNiI4E5BCtDIeX2ZOu.JvcPLNnlO0s99rHu6y.HoWxXgoKb(526);
		this.KeyTextBox.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.KeyTextBox.Font = new System.Drawing.Font(zNiI4E5BCtDIeX2ZOu.JvcPLNnlO0s99rHu6y.HoWxXgoKb(494), 14.25f, System.Drawing.FontStyle.Bold);
		System.Windows.Forms.TextBox keyTextBox = this.KeyTextBox;
		location = new System.Drawing.Point(3, 23);
		keyTextBox.Location = location;
		this.KeyTextBox.Multiline = true;
		this.KeyTextBox.Name = zNiI4E5BCtDIeX2ZOu.JvcPLNnlO0s99rHu6y.HoWxXgoKb(608);
		System.Windows.Forms.TextBox keyTextBox2 = this.KeyTextBox;
		size = new System.Drawing.Size(411, 30);
		keyTextBox2.Size = size;
		this.KeyTextBox.TabIndex = 4;
		this.EventLog1.SynchronizingObject = this;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.Controls.Add(this.Label);
		this.Controls.Add(this.ProgressBar);
		this.Controls.Add(this.KeyTextBox);
		this.Name = zNiI4E5BCtDIeX2ZOu.JvcPLNnlO0s99rHu6y.HoWxXgoKb(632);
		size = new System.Drawing.Size(416, 57);
		this.Size = size;
		((System.ComponentModel.ISupportInitialize)this.EventLog1).EndInit();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool RegisterProduct(string FingerPrints)
	{
		bool result;
		try
		{
			ProgressBar.Visible = true;
			Label.Text = JvcPLNnlO0s99rHu6y.HoWxXgoKb(670);
			Application.DoEvents();
			if (!ValidateHardware(FingerPrints))
			{
				Label.Text = JvcPLNnlO0s99rHu6y.HoWxXgoKb(754);
				Application.DoEvents();
				ProgressBar.Visible = false;
				Interaction.MsgBox(JvcPLNnlO0s99rHu6y.HoWxXgoKb(808), MsgBoxStyle.Critical, JvcPLNnlO0s99rHu6y.HoWxXgoKb(946));
				result = false;
			}
			else
			{
				ProgressBar.Visible = true;
				Label.Text = JvcPLNnlO0s99rHu6y.HoWxXgoKb(968);
				Application.DoEvents();
				dt.Clear();
				Application.DoEvents();
				string selectCommandText = JvcPLNnlO0s99rHu6y.HoWxXgoKb(1042) + KeyTextBox.Text + JvcPLNnlO0s99rHu6y.HoWxXgoKb(1142);
				Adp = new MySqlDataAdapter(selectCommandText, cn.ConnectionString);
				Application.DoEvents();
				Adp.Fill(dt);
				Label.Text = JvcPLNnlO0s99rHu6y.HoWxXgoKb(1148);
				Application.DoEvents();
				if (dt.Rows.Count <= 0)
				{
					Label.Text = JvcPLNnlO0s99rHu6y.HoWxXgoKb(1204);
					Application.DoEvents();
					ProgressBar.Visible = false;
					Interaction.MsgBox(JvcPLNnlO0s99rHu6y.HoWxXgoKb(1260), MsgBoxStyle.Critical, JvcPLNnlO0s99rHu6y.HoWxXgoKb(1302));
					result = false;
				}
				else
				{
					Label.Text = JvcPLNnlO0s99rHu6y.HoWxXgoKb(1356);
					Application.DoEvents();
					_KeyStatus = dt.Rows[0][JvcPLNnlO0s99rHu6y.HoWxXgoKb(1456)].ToString();
					if (Operators.CompareString(_KeyStatus, EnumKeyStatus.Disable.ToString(), TextCompare: false) == 0)
					{
						Label.Text = JvcPLNnlO0s99rHu6y.HoWxXgoKb(1472);
						Application.DoEvents();
						ProgressBar.Visible = false;
						Interaction.MsgBox(JvcPLNnlO0s99rHu6y.HoWxXgoKb(1260), MsgBoxStyle.Critical, JvcPLNnlO0s99rHu6y.HoWxXgoKb(1302));
						result = false;
					}
					else if (Operators.CompareString(_KeyStatus, EnumKeyStatus.Issued.ToString(), TextCompare: false) == 0)
					{
						Label.Text = JvcPLNnlO0s99rHu6y.HoWxXgoKb(1534);
						Application.DoEvents();
						GetActivationInformation(FingerPrints);
						if (Conversions.ToDouble(dt.Rows[0][JvcPLNnlO0s99rHu6y.HoWxXgoKb(1612)].ToString()) == 1.0)
						{
							if (!RegisterKey(FingerPrints, GetProductKey(FingerPrints)))
							{
								Interaction.MsgBox(JvcPLNnlO0s99rHu6y.HoWxXgoKb(1832), MsgBoxStyle.Critical, JvcPLNnlO0s99rHu6y.HoWxXgoKb(1302));
								goto IL_0766;
							}
							GetActivationInformation(FingerPrints);
							_KeyStatus = JvcPLNnlO0s99rHu6y.HoWxXgoKb(1652);
							_FingerPrintSent = GetProductKey(FingerPrints);
							Interaction.MsgBox(JvcPLNnlO0s99rHu6y.HoWxXgoKb(1674), MsgBoxStyle.Information, JvcPLNnlO0s99rHu6y.HoWxXgoKb(1302));
							result = true;
						}
						else
						{
							if (!RegisterKey(FingerPrints))
							{
								Interaction.MsgBox(JvcPLNnlO0s99rHu6y.HoWxXgoKb(2198), MsgBoxStyle.Critical, JvcPLNnlO0s99rHu6y.HoWxXgoKb(1302));
								goto IL_0766;
							}
							Interaction.MsgBox(JvcPLNnlO0s99rHu6y.HoWxXgoKb(1918), MsgBoxStyle.Information, JvcPLNnlO0s99rHu6y.HoWxXgoKb(1302));
							result = true;
						}
					}
					else if (Operators.CompareString(_KeyStatus, EnumKeyStatus.Register.ToString(), TextCompare: false) == 0)
					{
						Label.Text = JvcPLNnlO0s99rHu6y.HoWxXgoKb(2290);
						Application.DoEvents();
						if (CompareFingerPrints(dt.Rows[0][JvcPLNnlO0s99rHu6y.HoWxXgoKb(2382)].ToString(), FingerPrints.ToString()))
						{
							Interaction.MsgBox(JvcPLNnlO0s99rHu6y.HoWxXgoKb(1260), MsgBoxStyle.Critical, JvcPLNnlO0s99rHu6y.HoWxXgoKb(1302));
							result = false;
						}
						else
						{
							Label.Text = JvcPLNnlO0s99rHu6y.HoWxXgoKb(2426);
							Application.DoEvents();
							GetActivationInformation(FingerPrints);
							Interaction.MsgBox(JvcPLNnlO0s99rHu6y.HoWxXgoKb(2538), MsgBoxStyle.Information, JvcPLNnlO0s99rHu6y.HoWxXgoKb(1302));
							result = true;
						}
					}
					else if (Operators.CompareString(_KeyStatus, EnumKeyStatus.Active.ToString(), TextCompare: false) == 0)
					{
						Label.Text = JvcPLNnlO0s99rHu6y.HoWxXgoKb(2290);
						Application.DoEvents();
						if (Operators.CompareString(dt.Rows[0][JvcPLNnlO0s99rHu6y.HoWxXgoKb(2382)].ToString().Trim(), FingerPrints.ToString().Trim(), TextCompare: false) != 0)
						{
							Label.Text = JvcPLNnlO0s99rHu6y.HoWxXgoKb(2706);
							Interaction.MsgBox(JvcPLNnlO0s99rHu6y.HoWxXgoKb(1260), MsgBoxStyle.Critical, JvcPLNnlO0s99rHu6y.HoWxXgoKb(1302));
							result = false;
						}
						else
						{
							Label.Text = JvcPLNnlO0s99rHu6y.HoWxXgoKb(2826);
							Application.DoEvents();
							Label.Text = JvcPLNnlO0s99rHu6y.HoWxXgoKb(2426);
							Application.DoEvents();
							if (dt.Rows[0][JvcPLNnlO0s99rHu6y.HoWxXgoKb(2906)].ToString().Length <= 0)
							{
								Interaction.MsgBox(JvcPLNnlO0s99rHu6y.HoWxXgoKb(2942), MsgBoxStyle.Information, JvcPLNnlO0s99rHu6y.HoWxXgoKb(1302));
								result = false;
							}
							else
							{
								Label.Text = JvcPLNnlO0s99rHu6y.HoWxXgoKb(3110);
								Application.DoEvents();
								GetActivationInformation(FingerPrints);
								if (!ActivateKey())
								{
									Interaction.MsgBox(JvcPLNnlO0s99rHu6y.HoWxXgoKb(1832), MsgBoxStyle.Critical, JvcPLNnlO0s99rHu6y.HoWxXgoKb(1302));
									goto IL_0766;
								}
								Interaction.MsgBox(JvcPLNnlO0s99rHu6y.HoWxXgoKb(1674), MsgBoxStyle.Information, JvcPLNnlO0s99rHu6y.HoWxXgoKb(1302));
								result = true;
							}
						}
					}
					else
					{
						if (Operators.CompareString(_KeyStatus, EnumKeyStatus.Activated.ToString(), TextCompare: false) != 0)
						{
							goto IL_0766;
						}
						Label.Text = JvcPLNnlO0s99rHu6y.HoWxXgoKb(2290);
						Application.DoEvents();
						if (!CompareFingerPrints(dt.Rows[0][JvcPLNnlO0s99rHu6y.HoWxXgoKb(2382)].ToString(), FingerPrints.ToString()))
						{
							Interaction.MsgBox(JvcPLNnlO0s99rHu6y.HoWxXgoKb(1260), MsgBoxStyle.Critical, JvcPLNnlO0s99rHu6y.HoWxXgoKb(1302));
							result = false;
						}
						else
						{
							Label.Text = JvcPLNnlO0s99rHu6y.HoWxXgoKb(3212);
							Application.DoEvents();
							GetActivationInformation(FingerPrints);
							Interaction.MsgBox(JvcPLNnlO0s99rHu6y.HoWxXgoKb(1674), MsgBoxStyle.Information, JvcPLNnlO0s99rHu6y.HoWxXgoKb(1302));
							result = true;
						}
					}
				}
			}
			goto end_IL_0006;
			IL_0766:
			result = true;
			end_IL_0006:;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Interaction.MsgBox(ex2.Message, MsgBoxStyle.Critical, JvcPLNnlO0s99rHu6y.HoWxXgoKb(1302));
			result = false;
			ProjectData.ClearProjectError();
		}
		finally
		{
			ProgressBar.Visible = false;
			Label.Text = JvcPLNnlO0s99rHu6y.HoWxXgoKb(526);
		}
		return result;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool CancelRegisteration()
	{
		bool result;
		try
		{
			ProgressBar.Visible = false;
			Label.Text = JvcPLNnlO0s99rHu6y.HoWxXgoKb(526);
			result = true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			result = false;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private bool GetActivationInformation(string FingerPrint)
	{
		checked
		{
			try
			{
				_LicenseType = dt.Rows[0][JvcPLNnlO0s99rHu6y.HoWxXgoKb(3280)].ToString();
				_ShopLicense = (int)Math.Round(Conversion.Val(dt.Rows[0][JvcPLNnlO0s99rHu6y.HoWxXgoKb(3306)].ToString()));
				_PosAllowed = (int)Math.Round(Conversion.Val(dt.Rows[0][JvcPLNnlO0s99rHu6y.HoWxXgoKb(3332)].ToString()));
				_RShopAllowed = (int)Math.Round(Conversion.Val(dt.Rows[0][JvcPLNnlO0s99rHu6y.HoWxXgoKb(3356)].ToString()));
				_FingerPrintSent = dt.Rows[0][JvcPLNnlO0s99rHu6y.HoWxXgoKb(2906)].ToString();
				_LoyaltyEnable = dt.Rows[0][JvcPLNnlO0s99rHu6y.HoWxXgoKb(3386)].ToString();
				_AutoInvEnable = dt.Rows[0][JvcPLNnlO0s99rHu6y.HoWxXgoKb(3422)].ToString();
				_EConnect = dt.Rows[0][JvcPLNnlO0s99rHu6y.HoWxXgoKb(3472)].ToString();
				_HomeDelivery = dt.Rows[0][JvcPLNnlO0s99rHu6y.HoWxXgoKb(3506)].ToString();
				_RestaurantVersion = dt.Rows[0][JvcPLNnlO0s99rHu6y.HoWxXgoKb(3546)].ToString();
				MySqlDateTime mySqlDateTime = default(MySqlDateTime);
				try
				{
					object obj = dt.Rows[0][JvcPLNnlO0s99rHu6y.HoWxXgoKb(3582)];
					_ExpiryDate = ((obj != null) ? ((MySqlDateTime)obj) : mySqlDateTime).Value;
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					ref DateTime expiryDate = ref _ExpiryDate;
					expiryDate = new DateTime(2011, 3, 31);
					ProjectData.ClearProjectError();
				}
				_OfflinePOS = (int)Math.Round(Conversion.Val(dt.Rows[0][JvcPLNnlO0s99rHu6y.HoWxXgoKb(3622)].ToString()));
				_IntegratedGL = Conversion.Val(dt.Rows[0][JvcPLNnlO0s99rHu6y.HoWxXgoKb(3646)].ToString()) != 0.0;
				_LicenseModel = dt.Rows[0][JvcPLNnlO0s99rHu6y.HoWxXgoKb(3674)].ToString();
				try
				{
					object obj2 = dt.Rows[0][JvcPLNnlO0s99rHu6y.HoWxXgoKb(3702)];
					_SubscriptionExipiry = ((obj2 != null) ? ((MySqlDateTime)obj2) : mySqlDateTime).Value;
				}
				catch (Exception ex3)
				{
					ProjectData.SetProjectError(ex3);
					Exception ex4 = ex3;
					_SubscriptionExipiry = DateTime.Now.Date;
					ProjectData.ClearProjectError();
				}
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
			bool result = default(bool);
			return result;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private bool RegisterKey(string FingerPrint)
	{
		try
		{
			Label.Text = JvcPLNnlO0s99rHu6y.HoWxXgoKb(3736);
			string commandText = JvcPLNnlO0s99rHu6y.HoWxXgoKb(3888) + FingerPrint + JvcPLNnlO0s99rHu6y.HoWxXgoKb(3988) + EnumKeyStatus.Register.ToString() + JvcPLNnlO0s99rHu6y.HoWxXgoKb(4014) + KeyTextBox.Text + JvcPLNnlO0s99rHu6y.HoWxXgoKb(1142);
			MySqlCommand mySqlCommand = new MySqlCommand();
			mySqlCommand.CommandText = commandText;
			mySqlCommand.Connection = cn;
			cn.Open();
			mySqlCommand.ExecuteNonQuery();
			if (cn.State == ConnectionState.Open)
			{
				cn.Close();
			}
			return true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			if (cn.State == ConnectionState.Open)
			{
				cn.Close();
			}
			throw ex2;
		}
		finally
		{
			if (cn.State == ConnectionState.Open)
			{
				cn.Close();
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private bool RegisterKey(string FingerPrint, string FingerPrintSent)
	{
		try
		{
			Label.Text = JvcPLNnlO0s99rHu6y.HoWxXgoKb(4134);
			string commandText = JvcPLNnlO0s99rHu6y.HoWxXgoKb(3888) + FingerPrint + JvcPLNnlO0s99rHu6y.HoWxXgoKb(4286) + FingerPrintSent + JvcPLNnlO0s99rHu6y.HoWxXgoKb(3988) + EnumKeyStatus.Activated.ToString() + JvcPLNnlO0s99rHu6y.HoWxXgoKb(4332) + KeyTextBox.Text + JvcPLNnlO0s99rHu6y.HoWxXgoKb(1142);
			MySqlCommand mySqlCommand = new MySqlCommand();
			mySqlCommand.CommandText = commandText;
			mySqlCommand.Connection = cn;
			cn.Open();
			mySqlCommand.ExecuteNonQuery();
			if (cn.State == ConnectionState.Open)
			{
				cn.Close();
			}
			return true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			if (cn.State == ConnectionState.Open)
			{
				cn.Close();
			}
			throw ex2;
		}
		finally
		{
			if (cn.State == ConnectionState.Open)
			{
				cn.Close();
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private bool ActivateKey()
	{
		try
		{
			Label.Text = JvcPLNnlO0s99rHu6y.HoWxXgoKb(4528);
			string commandText = JvcPLNnlO0s99rHu6y.HoWxXgoKb(4600) + EnumKeyStatus.Activated.ToString() + JvcPLNnlO0s99rHu6y.HoWxXgoKb(4674) + KeyTextBox.Text + JvcPLNnlO0s99rHu6y.HoWxXgoKb(1142);
			MySqlCommand mySqlCommand = new MySqlCommand();
			mySqlCommand.CommandText = commandText;
			mySqlCommand.Connection = cn;
			cn.Open();
			mySqlCommand.ExecuteNonQuery();
			if (cn.State == ConnectionState.Open)
			{
				cn.Close();
			}
			return true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			if (cn.State == ConnectionState.Open)
			{
				cn.Close();
			}
			throw ex2;
		}
		finally
		{
			if (cn.State == ConnectionState.Open)
			{
				cn.Close();
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private bool CompareFingerPrints(string ServerValue, string LocalValue)
	{
		if (ValidateKeys(ServerValue, LocalValue))
		{
			return true;
		}
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void UserControl1_Load(object sender, EventArgs e)
	{
		if (!EventLog.SourceExists(JvcPLNnlO0s99rHu6y.HoWxXgoKb(4788)))
		{
			EventLog.CreateEventSource(JvcPLNnlO0s99rHu6y.HoWxXgoKb(4788), JvcPLNnlO0s99rHu6y.HoWxXgoKb(4838));
		}
		EventLog1.Source = JvcPLNnlO0s99rHu6y.HoWxXgoKb(4788);
		EventLog1.Log = JvcPLNnlO0s99rHu6y.HoWxXgoKb(4838);
		ProgressBar.Visible = false;
		Label.Text = JvcPLNnlO0s99rHu6y.HoWxXgoKb(526);
		Loaded = true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private bool ValidateHardware(string strFingerPrint)
	{
		int num = 0;
		int num2 = 0;
		checked
		{
			try
			{
				string expression = global::Utility.Utility.SymmetricEncryption.Decrypt(strFingerPrint, JvcPLNnlO0s99rHu6y.HoWxXgoKb(4868));
				string[] array = Strings.Split(expression, JvcPLNnlO0s99rHu6y.HoWxXgoKb(4874));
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
						if (array[num3].ToString().Trim().Replace(JvcPLNnlO0s99rHu6y.HoWxXgoKb(4880), "")
							.Replace(JvcPLNnlO0s99rHu6y.HoWxXgoKb(4886), "")
							.Replace(JvcPLNnlO0s99rHu6y.HoWxXgoKb(4892), "")
							.Length > 1)
						{
							num++;
						}
						break;
					case 1:
						if (array[num3].ToString().Trim().Replace(JvcPLNnlO0s99rHu6y.HoWxXgoKb(4880), "")
							.Replace(JvcPLNnlO0s99rHu6y.HoWxXgoKb(4886), "")
							.Replace(JvcPLNnlO0s99rHu6y.HoWxXgoKb(4892), "")
							.Length > 1)
						{
							num++;
						}
						break;
					case 2:
						if (array[num3].ToString().Trim().Replace(JvcPLNnlO0s99rHu6y.HoWxXgoKb(4880), "")
							.Replace(JvcPLNnlO0s99rHu6y.HoWxXgoKb(4886), "")
							.Replace(JvcPLNnlO0s99rHu6y.HoWxXgoKb(4892), "")
							.Length > 1)
						{
							num2++;
						}
						break;
					case 3:
						if (array[num3].ToString().Trim().Replace(JvcPLNnlO0s99rHu6y.HoWxXgoKb(4880), "")
							.Replace(JvcPLNnlO0s99rHu6y.HoWxXgoKb(4886), "")
							.Replace(JvcPLNnlO0s99rHu6y.HoWxXgoKb(4892), "")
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

	[MethodImpl(MethodImplOptions.NoInlining)]
	public string GetProductKey(string strFingerPrint)
	{
		try
		{
			string expression = global::Utility.Utility.SymmetricEncryption.Decrypt(strFingerPrint, JvcPLNnlO0s99rHu6y.HoWxXgoKb(4868));
			string[] array = Strings.Split(expression, JvcPLNnlO0s99rHu6y.HoWxXgoKb(4874));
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
					if (Operators.CompareString(array[num].Trim(), "", TextCompare: false) != 0)
					{
						text4 = global::Utility.Utility.SymmetricEncryption.Encrypt(array[num].Trim(), JvcPLNnlO0s99rHu6y.HoWxXgoKb(4868));
					}
					break;
				case 1:
					if (Operators.CompareString(array[num].Trim(), "", TextCompare: false) != 0)
					{
						text2 = global::Utility.Utility.SymmetricEncryption.Encrypt(array[num].Trim(), JvcPLNnlO0s99rHu6y.HoWxXgoKb(4868));
					}
					break;
				case 2:
					if (Operators.CompareString(array[num].Trim(), "", TextCompare: false) != 0)
					{
						text3 = global::Utility.Utility.SymmetricEncryption.Encrypt(array[num].Trim(), JvcPLNnlO0s99rHu6y.HoWxXgoKb(4868));
					}
					break;
				case 3:
					if (Operators.CompareString(array[num].Trim(), "", TextCompare: false) != 0)
					{
						text = global::Utility.Utility.SymmetricEncryption.Encrypt(array[num].Trim(), JvcPLNnlO0s99rHu6y.HoWxXgoKb(4868));
					}
					break;
				}
				num = checked(num + 1);
			}
			return text4 + JvcPLNnlO0s99rHu6y.HoWxXgoKb(4898) + text2 + JvcPLNnlO0s99rHu6y.HoWxXgoKb(4898) + text3 + JvcPLNnlO0s99rHu6y.HoWxXgoKb(4898) + text;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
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
				string[] array = Strings.Split(global::Utility.Utility.SymmetricEncryption.Decrypt(strFingerPrint, JvcPLNnlO0s99rHu6y.HoWxXgoKb(4868)), JvcPLNnlO0s99rHu6y.HoWxXgoKb(4874));
				array[0] = array[0].ToString().Trim();
				array[1] = array[1].ToString().Trim();
				array[2] = array[2].ToString().Trim();
				array[3] = array[3].ToString().Trim();
				string[] array2 = Strings.Split(global::Utility.Utility.SymmetricEncryption.Decrypt(strRegistrationKey, JvcPLNnlO0s99rHu6y.HoWxXgoKb(4868)), JvcPLNnlO0s99rHu6y.HoWxXgoKb(4874));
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
						if ((array[num4].ToString().Trim().Replace(JvcPLNnlO0s99rHu6y.HoWxXgoKb(4886), "")
							.Length > 1 && Operators.CompareString(array[num4].ToString().Trim().Replace(JvcPLNnlO0s99rHu6y.HoWxXgoKb(4886), ""), array2[num8].ToString().Trim().Replace(JvcPLNnlO0s99rHu6y.HoWxXgoKb(4886), ""), TextCompare: false) == 0) ? true : false)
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

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void Label_TextChanged(object sender, EventArgs e)
	{
		if (Loaded)
		{
			EventLog1.WriteEntry(Label.Text);
		}
	}
}
