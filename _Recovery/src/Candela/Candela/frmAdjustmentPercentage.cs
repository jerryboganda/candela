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
public class frmAdjustmentPercentage : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("txtPercentage")]
	private TextBox _txtPercentage;

	[AccessedThroughProperty("lblAdjustment")]
	private Label _lblAdjustment;

	public double dblNetGrossTotal;

	private double _AdjustmentAmount;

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

	internal virtual Label lblAdjustment
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblAdjustment;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblAdjustment = value;
		}
	}

	public double AdjustmentAmount => _AdjustmentAmount;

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
		this.lblAdjustment = new System.Windows.Forms.Label();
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
		this.lblAdjustment.BackColor = System.Drawing.Color.Transparent;
		this.lblAdjustment.Font = new System.Drawing.Font("Microsoft Sans Serif", 15f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblAdjustment.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.Label label = this.lblAdjustment;
		location = new System.Drawing.Point(2, 9);
		label.Location = location;
		this.lblAdjustment.Name = "lblAdjustment";
		System.Windows.Forms.Label label2 = this.lblAdjustment;
		size = new System.Drawing.Size(150, 28);
		label2.Size = size;
		this.lblAdjustment.TabIndex = 11;
		this.lblAdjustment.Text = "Ad&justment (%)";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.Color.Gray;
		size = new System.Drawing.Size(195, 42);
		this.ClientSize = size;
		this.Controls.Add(this.txtPercentage);
		this.Controls.Add(this.lblAdjustment);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmAdjustmentPercentage";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void frmAdjustmentPercentage_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (Versioned.IsNumeric(txtPercentage.Text) && ((Conversions.ToDouble(txtPercentage.Text) > 100.0) | (Conversions.ToDouble(txtPercentage.Text) < 0.0)))
			{
				txtPercentage.Text = "";
			}
			if (e.KeyCode == Keys.Return)
			{
				if (!ModUtlVariables.gObjUserInfo.ApplyOpenAdjustment)
				{
					if (!ModUtlVariables.gObjUserInfo.ApplyAdjustment)
					{
						ModUtlGlobalFunctions.ShowErrorMessage("Current user is not allowed for adjustment.");
						_AdjustmentAmount = 0.0;
						Close();
						return;
					}
					if (Conversion.Val(txtPercentage.Text.Replace(",", "")) > Conversion.Val(global::Utility.Utility.GetSystemConfigurationValue("AdjustmentLimit")))
					{
						ModUtlGlobalFunctions.ShowErrorMessage("Current user is allowed for limited adjustment.");
						_AdjustmentAmount = 0.0;
						Close();
						return;
					}
				}
				if (!(Conversion.Val(txtPercentage.Text.Trim()) <= 0.0))
				{
					double num = Conversion.Val(txtPercentage.Text.Trim());
					_AdjustmentAmount = dblNetGrossTotal * (num / 100.0) * -1.0;
					Close();
				}
			}
			else if (e.KeyCode == Keys.Escape)
			{
				_AdjustmentAmount = 0.0;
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

	private void frmAdjustmentPercentage_KeyPress(object sender, KeyPressEventArgs e)
	{
	}

	public frmAdjustmentPercentage()
	{
		base.Load += frmAdjustmentPercentage_Load;
		base.KeyDown += frmAdjustmentPercentage_KeyDown;
		base.KeyPress += frmAdjustmentPercentage_KeyPress;
		__ENCAddToList(this);
		dblNetGrossTotal = 0.0;
		InitializeComponent();
	}

	private void frmAdjustmentPercentage_Load(object sender, EventArgs e)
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
			txtPercentage.Text = Strings.Format(Math.Round(Conversion.Val(global::Utility.Utility.GetSystemConfigurationValue("AdjustmentLimit")), 2), "##0." + new string('0', 2));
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
