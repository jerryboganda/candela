using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmUnitDiscountPercentage : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("txtPercentage")]
	private TextBox _txtPercentage;

	[AccessedThroughProperty("lblUnitDiscount")]
	private Label _lblUnitDiscount;

	public double dblNetGrossTotal;

	public double Rate;

	private double _DiscountAmount;

	internal virtual TextBox txtPercentage
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPercentage;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtPercentage = value;
		}
	}

	internal virtual Label lblUnitDiscount
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblUnitDiscount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblUnitDiscount = value;
		}
	}

	public double DiscountAmount => _DiscountAmount;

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
		this.txtPercentage = new System.Windows.Forms.TextBox();
		this.lblUnitDiscount = new System.Windows.Forms.Label();
		this.SuspendLayout();
		this.txtPercentage.Font = new System.Drawing.Font("Microsoft Sans Serif", 15f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox = this.txtPercentage;
		System.Drawing.Point location = new System.Drawing.Point(150, 7);
		textBox.Location = location;
		this.txtPercentage.MaxLength = 6;
		this.txtPercentage.Name = "txtPercentage";
		System.Windows.Forms.TextBox textBox2 = this.txtPercentage;
		System.Drawing.Size size = new System.Drawing.Size(43, 30);
		textBox2.Size = size;
		this.txtPercentage.TabIndex = 12;
		this.txtPercentage.Tag = "";
		this.txtPercentage.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.lblUnitDiscount.BackColor = System.Drawing.Color.Transparent;
		this.lblUnitDiscount.Font = new System.Drawing.Font("Microsoft Sans Serif", 15f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblUnitDiscount.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.Label label = this.lblUnitDiscount;
		location = new System.Drawing.Point(2, 9);
		label.Location = location;
		this.lblUnitDiscount.Name = "lblUnitDiscount";
		System.Windows.Forms.Label label2 = this.lblUnitDiscount;
		size = new System.Drawing.Size(150, 28);
		label2.Size = size;
		this.lblUnitDiscount.TabIndex = 11;
		this.lblUnitDiscount.Text = "Discount (%)";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.Color.Gray;
		size = new System.Drawing.Size(195, 42);
		this.ClientSize = size;
		this.Controls.Add(this.txtPercentage);
		this.Controls.Add(this.lblUnitDiscount);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmUnitDiscountPercentage";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void frmUnitDiscountPercentage_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (Versioned.IsNumeric(txtPercentage.Text) && Conversions.ToDouble(txtPercentage.Text) < 0.0)
			{
				txtPercentage.Text = "";
			}
			else if (e.KeyCode == Keys.Return)
			{
				if (!Versioned.IsNumeric(txtPercentage.Text))
				{
					txtPercentage.Text = "";
				}
				else if (!ModUtlVariables.gObjUserInfo.ApplyOpenAdjustment)
				{
					if ((Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("UnitDiscountLimit").ToString(), "", TextCompare: false) != 0 && Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("UnitDiscountLimit").ToString(), "0", TextCompare: false) != 0) ? true : false)
					{
						if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ProductDiscountMode"), "Value", TextCompare: false) == 0)
						{
							if (Conversion.Val(txtPercentage.Text.Replace(",", "")) > Conversion.Val(global::Utility.Utility.GetSystemConfigurationValue("UnitDiscountLimit")))
							{
								ModUtlGlobalFunctions.ShowErrorMessage("You're not allowed to enter the product discount more than the limit.");
								_DiscountAmount = 0.0;
							}
							else
							{
								_DiscountAmount = Conversion.Val(txtPercentage.Text.Replace(",", ""));
								Close();
							}
						}
						else if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ProductDiscountMode"), "Percent", TextCompare: false) == 0)
						{
							double num = Rate * Convert.ToDouble(global::Utility.Utility.GetSystemConfigurationValue("UnitDiscountLimit")) / 100.0;
							if (Conversion.Val(txtPercentage.Text.Replace(",", "")) > num)
							{
								ModUtlGlobalFunctions.ShowErrorMessage("You're not allowed to enter the product discount more than the limit.");
								_DiscountAmount = 0.0;
							}
							else
							{
								_DiscountAmount = Conversion.Val(txtPercentage.Text.Replace(",", ""));
								Close();
							}
						}
						else if (!(Conversion.Val(txtPercentage.Text.Trim()) <= 0.0))
						{
						}
					}
					else
					{
						_DiscountAmount = Conversion.Val(txtPercentage.Text.Replace(",", ""));
						Close();
					}
				}
				else
				{
					_DiscountAmount = Conversion.Val(txtPercentage.Text.Replace(",", ""));
					Close();
				}
			}
			else if (e.KeyCode == Keys.Escape)
			{
				_DiscountAmount = 0.0;
				Close();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void frmUnitDiscountPercentage_KeyPress(object sender, KeyPressEventArgs e)
	{
	}

	public frmUnitDiscountPercentage()
	{
		base.KeyDown += frmUnitDiscountPercentage_KeyDown;
		base.KeyPress += frmUnitDiscountPercentage_KeyPress;
		base.Load += frmUnitDiscountPercentage_Load;
		__ENCAddToList(this);
		dblNetGrossTotal = 0.0;
		Rate = 0.0;
		InitializeComponent();
	}

	private void frmUnitDiscountPercentage_Load(object sender, EventArgs e)
	{
		try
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
			if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ProductDiscountMode"), "Value", TextCompare: false) != 0)
			{
				lblUnitDiscount.Text = "Discount (Value)";
			}
			txtPercentage.Text = Strings.Format(Math.Round(0m, global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
			txtPercentage.Focus();
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ProjectData.ClearProjectError();
		}
	}
}
