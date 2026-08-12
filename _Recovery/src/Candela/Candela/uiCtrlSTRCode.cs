using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Candela;

[DesignerGenerated]
public class uiCtrlSTRCode : UserControl
{
	public delegate void KeyDownEventHandler(object sender, KeyEventArgs e);

	public delegate void STR(uiCtrlSTRCode sender);

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("txtSTRCode")]
	private MaskedTextBox _txtSTRCode;

	[AccessedThroughProperty("btnHelp")]
	private Button _btnHelp;

	[AccessedThroughProperty("ImageList1")]
	private ImageList _ImageList1;

	private string _text;

	private string _Tag;

	private string _STRNo;

	private int _ShopID;

	internal virtual MaskedTextBox txtSTRCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSTRCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			CancelEventHandler value2 = txtCustomerCode_Validating;
			KeyEventHandler value3 = txtSTRCode_KeyUp;
			KeyPressEventHandler value4 = txtSTRCode_KeyPress;
			EventHandler value5 = txtCustomerCode_Resize;
			KeyEventHandler value6 = txtCustomerCode_KeyDown;
			if (_txtSTRCode != null)
			{
				_txtSTRCode.Validating -= value2;
				_txtSTRCode.KeyUp -= value3;
				_txtSTRCode.KeyPress -= value4;
				_txtSTRCode.Resize -= value5;
				_txtSTRCode.KeyDown -= value6;
			}
			_txtSTRCode = value;
			if (_txtSTRCode != null)
			{
				_txtSTRCode.Validating += value2;
				_txtSTRCode.KeyUp += value3;
				_txtSTRCode.KeyPress += value4;
				_txtSTRCode.Resize += value5;
				_txtSTRCode.KeyDown += value6;
			}
		}
	}

	internal virtual Button btnHelp
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnHelp;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnHelp_Click;
			if (_btnHelp != null)
			{
				_btnHelp.Click -= value2;
			}
			_btnHelp = value;
			if (_btnHelp != null)
			{
				_btnHelp.Click += value2;
			}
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

	public override string Text
	{
		get
		{
			return _text;
		}
		set
		{
			_text = value;
			txtSTRCode.Text = value;
		}
	}

	public new string Tag
	{
		get
		{
			return _Tag;
		}
		set
		{
			_Tag = value;
			txtSTRCode.Tag = value;
		}
	}

	public string STRNo
	{
		get
		{
			return _STRNo;
		}
		set
		{
			_STRNo = value;
		}
	}

	public object ShopID
	{
		set
		{
			_ShopID = Conversions.ToInteger(value);
		}
	}

	[method: DebuggerNonUserCode]
	public new event KeyDownEventHandler KeyDown;

	[method: DebuggerNonUserCode]
	public event STR GetSTR;

	public uiCtrlSTRCode()
	{
		__ENCAddToList(this);
		_text = string.Empty;
		_STRNo = string.Empty;
		_ShopID = 0;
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
		this.components = new System.ComponentModel.Container();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.uiCtrlSTRCode));
		this.txtSTRCode = new System.Windows.Forms.MaskedTextBox();
		this.btnHelp = new System.Windows.Forms.Button();
		this.ImageList1 = new System.Windows.Forms.ImageList(this.components);
		this.SuspendLayout();
		this.txtSTRCode.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.MaskedTextBox maskedTextBox = this.txtSTRCode;
		System.Drawing.Point location = new System.Drawing.Point(0, 0);
		maskedTextBox.Location = location;
		this.txtSTRCode.Name = "txtSTRCode";
		System.Windows.Forms.MaskedTextBox maskedTextBox2 = this.txtSTRCode;
		System.Drawing.Size size = new System.Drawing.Size(143, 20);
		maskedTextBox2.Size = size;
		this.txtSTRCode.TabIndex = 16;
		this.btnHelp.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.btnHelp.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnHelp.ImageKey = "Help.ico";
		this.btnHelp.ImageList = this.ImageList1;
		System.Windows.Forms.Button button = this.btnHelp;
		location = new System.Drawing.Point(143, 0);
		button.Location = location;
		this.btnHelp.Name = "btnHelp";
		System.Windows.Forms.Button button2 = this.btnHelp;
		size = new System.Drawing.Size(20, 20);
		button2.Size = size;
		this.btnHelp.TabIndex = 15;
		this.btnHelp.TabStop = false;
		this.btnHelp.Tag = "HideText";
		this.btnHelp.Text = " F";
		this.btnHelp.UseVisualStyleBackColor = true;
		this.ImageList1.ImageStream = (System.Windows.Forms.ImageListStreamer)resources.GetObject("ImageList1.ImageStream");
		this.ImageList1.TransparentColor = System.Drawing.Color.Transparent;
		this.ImageList1.Images.SetKeyName(0, "helpSmall.ico");
		this.ImageList1.Images.SetKeyName(1, "Help.ico");
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.Controls.Add(this.txtSTRCode);
		this.Controls.Add(this.btnHelp);
		this.Name = "uiCtrlSTRCode";
		size = new System.Drawing.Size(163, 20);
		this.Size = size;
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void ShowHelp()
	{
		frmSTRHelp frmSTRHelp2 = new frmSTRHelp();
		frmSTRHelp2.ShowInTaskbar = false;
		ModUtlGlobalFunctions.ApplyStyleSheet(frmSTRHelp2, frmSTRHelp2.Name);
		frmSTRHelp2.ShopID = _ShopID;
		frmSTRHelp2.ShowDialog();
		if (frmSTRHelp2.Tag != null)
		{
			Text = Conversions.ToString(((GridEXRow)frmSTRHelp2.Tag).Cells["STR No"].Value);
			STRNo = Conversions.ToString(((GridEXRow)frmSTRHelp2.Tag).Cells["STR No"].Value);
			GetSTR?.Invoke(this);
			KeyEventArgs e = new KeyEventArgs(Keys.Return);
			KeyDown?.Invoke(txtSTRCode, e);
		}
	}

	private void txtCustomerCode_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.F1)
		{
			ShowHelp();
		}
		else if (e.KeyCode == Keys.Return)
		{
			KeyDown?.Invoke(RuntimeHelpers.GetObjectValue(sender), e);
		}
	}

	private void txtSTRCode_KeyPress(object sender, KeyPressEventArgs e)
	{
	}

	private void txtSTRCode_KeyUp(object sender, KeyEventArgs e)
	{
		if (!Versioned.IsNumeric(txtSTRCode.Text.Trim()))
		{
			txtSTRCode.Text = "";
		}
	}

	private void txtCustomerCode_Resize(object sender, EventArgs e)
	{
		Height = txtSTRCode.Size.Height;
	}

	private void txtCustomerCode_Validating(object sender, CancelEventArgs e)
	{
		if (Operators.CompareString(Text.Trim(), txtSTRCode.Text.Trim(), TextCompare: false) == 0)
		{
			return;
		}
		DataTable dataTable = new DataTable();
		string strSql = "SELECT     str_number as [STR No], receive_date as [Receive Date], str_status as [STR Status] From tblStrs Where (tblStrs.receive_shop_id in (" + Conversions.ToString(_ShopID) + "  )) ";
		dataTable = new DALReports().GetDataTable(strSql);
		if (dataTable.Rows.Count <= 0)
		{
			STRNo = Conversions.ToString(0);
			Text = "";
			txtSTRCode.Focus();
		}
		else
		{
			DataView defaultView = dataTable.DefaultView;
			defaultView.RowFilter = "[STR No] = '" + Conversions.ToString(Conversion.Val(txtSTRCode.Text.Trim())) + "'";
			if (defaultView.Count > 0)
			{
				Text = Conversions.ToString(defaultView[0]["STR No"]);
				STRNo = Conversions.ToString(defaultView[0]["STR No"]);
			}
			else
			{
				STRNo = "";
				Text = "";
				txtSTRCode.Focus();
			}
		}
		GetSTR?.Invoke(this);
	}

	private void btnHelp_Click(object sender, EventArgs e)
	{
		try
		{
			txtCustomerCode_KeyDown(Keys.F1, new KeyEventArgs(Keys.F1));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	public new void Focus()
	{
		txtSTRCode.Focus();
	}
}
