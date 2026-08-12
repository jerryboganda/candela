using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Candela;

[DesignerGenerated]
public class frmFinjaCardParsing : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("txtFinjaCardNumber")]
	private TextBox _txtFinjaCardNumber;

	[AccessedThroughProperty("BtnOk")]
	private Button _BtnOk;

	[AccessedThroughProperty("BtnCancel")]
	private Button _BtnCancel;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	public string ParsecardNumber;

	internal virtual TextBox txtFinjaCardNumber
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtFinjaCardNumber;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtFinjaCardNumber = value;
		}
	}

	internal virtual Button BtnOk
	{
		[DebuggerNonUserCode]
		get
		{
			return _BtnOk;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = BtnOk_Click;
			if (_BtnOk != null)
			{
				_BtnOk.Click -= value2;
			}
			_BtnOk = value;
			if (_BtnOk != null)
			{
				_BtnOk.Click += value2;
			}
		}
	}

	internal virtual Button BtnCancel
	{
		[DebuggerNonUserCode]
		get
		{
			return _BtnCancel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = BtnCancel_Click;
			if (_BtnCancel != null)
			{
				_BtnCancel.Click -= value2;
			}
			_BtnCancel = value;
			if (_BtnCancel != null)
			{
				_BtnCancel.Click += value2;
			}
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

	public frmFinjaCardParsing()
	{
		base.Load += frmFinjaCardParsing_Load;
		base.KeyDown += frmFinjaCardParsing_KeyDown;
		__ENCAddToList(this);
		ParsecardNumber = "";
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
		this.txtFinjaCardNumber = new System.Windows.Forms.TextBox();
		this.BtnOk = new System.Windows.Forms.Button();
		this.BtnCancel = new System.Windows.Forms.Button();
		this.Label1 = new System.Windows.Forms.Label();
		this.SuspendLayout();
		System.Windows.Forms.TextBox textBox = this.txtFinjaCardNumber;
		System.Drawing.Point location = new System.Drawing.Point(121, 30);
		textBox.Location = location;
		this.txtFinjaCardNumber.Name = "txtFinjaCardNumber";
		System.Windows.Forms.TextBox textBox2 = this.txtFinjaCardNumber;
		System.Drawing.Size size = new System.Drawing.Size(317, 20);
		textBox2.Size = size;
		this.txtFinjaCardNumber.TabIndex = 0;
		System.Windows.Forms.Button btnOk = this.BtnOk;
		location = new System.Drawing.Point(363, 66);
		btnOk.Location = location;
		this.BtnOk.Name = "BtnOk";
		System.Windows.Forms.Button btnOk2 = this.BtnOk;
		size = new System.Drawing.Size(75, 23);
		btnOk2.Size = size;
		this.BtnOk.TabIndex = 1;
		this.BtnOk.Text = "Ok";
		this.BtnOk.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button btnCancel = this.BtnCancel;
		location = new System.Drawing.Point(282, 66);
		btnCancel.Location = location;
		this.BtnCancel.Name = "BtnCancel";
		System.Windows.Forms.Button btnCancel2 = this.BtnCancel;
		size = new System.Drawing.Size(75, 23);
		btnCancel2.Size = size;
		this.BtnCancel.TabIndex = 1;
		this.BtnCancel.Text = "Cancel";
		this.BtnCancel.UseVisualStyleBackColor = true;
		this.Label1.AutoSize = true;
		this.Label1.BackColor = System.Drawing.Color.Transparent;
		this.Label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label = this.Label1;
		location = new System.Drawing.Point(12, 33);
		label.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label2 = this.Label1;
		size = new System.Drawing.Size(97, 13);
		label2.Size = size;
		this.Label1.TabIndex = 2;
		this.Label1.Text = "Scan Finja Card";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(456, 107);
		this.ClientSize = size;
		this.Controls.Add(this.Label1);
		this.Controls.Add(this.BtnCancel);
		this.Controls.Add(this.BtnOk);
		this.Controls.Add(this.txtFinjaCardNumber);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmFinjaCardParsing";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Finja Card Scanning";
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void frmFinjaCardParsing_Load(object sender, EventArgs e)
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
		ActiveControl = txtFinjaCardNumber;
	}

	private void BtnOk_Click(object sender, EventArgs e)
	{
		try
		{
			object obj = txtFinjaCardNumber.Text;
			if (Operators.ConditionalCompareObjectEqual(obj, "", TextCompare: false))
			{
				ModUtlGlobalFunctions.ShowInformationMessage("Kindly scan Finja card to proceed.");
				return;
			}
			string text = Conversions.ToString(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(obj, null, "Split", new object[1] { '^' }, null, null, null), new object[1] { 0 }, null), null, "Substring", new object[2] { 2, 6 }, null, null, null));
			string text2 = Conversions.ToString(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(obj, null, "Split", new object[1] { '^' }, null, null, null), new object[1] { 0 }, null), null, "Substring", new object[2]
			{
				Operators.SubtractObject(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(obj, null, "Split", new object[1] { '^' }, null, null, null), new object[1] { 0 }, null), null, "Length", new object[0], null, null, null), 4),
				4
			}, null, null, null));
			ParsecardNumber = text + text2;
			Close();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage("Card is not valid. Kindly scan a valid card.");
			ProjectData.ClearProjectError();
		}
	}

	private void BtnCancel_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void frmFinjaCardParsing_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			BtnOk.PerformClick();
		}
		else if (e.KeyCode == Keys.Escape)
		{
			Close();
		}
	}
}
