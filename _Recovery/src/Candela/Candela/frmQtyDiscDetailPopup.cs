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
public class frmQtyDiscDetailPopup : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("qtyRemaining")]
	private TextBox _qtyRemaining;

	[AccessedThroughProperty("qtyAvailed")]
	private TextBox _qtyAvailed;

	[AccessedThroughProperty("qtyDefined")]
	private TextBox _qtyDefined;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("lblPurLimit")]
	private Label _lblPurLimit;

	[AccessedThroughProperty("txtTotalPur")]
	private TextBox _txtTotalPur;

	[AccessedThroughProperty("lblTotalPurc")]
	private Label _lblTotalPurc;

	[AccessedThroughProperty("txtPurlimit")]
	private TextBox _txtPurlimit;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("lblRemaining")]
	private Label _lblRemaining;

	[AccessedThroughProperty("lblDiscPer")]
	private Label _lblDiscPer;

	[AccessedThroughProperty("txtDiscPer")]
	private TextBox _txtDiscPer;

	[AccessedThroughProperty("txtDiscountPer")]
	private TextBox _txtDiscountPer;

	[AccessedThroughProperty("TextBox1")]
	private TextBox _TextBox1;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	internal virtual TextBox qtyRemaining
	{
		[DebuggerNonUserCode]
		get
		{
			return _qtyRemaining;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_qtyRemaining = value;
		}
	}

	internal virtual TextBox qtyAvailed
	{
		[DebuggerNonUserCode]
		get
		{
			return _qtyAvailed;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_qtyAvailed = value;
		}
	}

	internal virtual TextBox qtyDefined
	{
		[DebuggerNonUserCode]
		get
		{
			return _qtyDefined;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_qtyDefined = value;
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

	internal virtual GroupBox GroupBox1
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox1 = value;
		}
	}

	internal virtual Label lblPurLimit
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblPurLimit;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblPurLimit = value;
		}
	}

	internal virtual TextBox txtTotalPur
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtTotalPur;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtTotalPur = value;
		}
	}

	internal virtual Label lblTotalPurc
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblTotalPurc;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblTotalPurc = value;
		}
	}

	internal virtual TextBox txtPurlimit
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPurlimit;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtPurlimit = value;
		}
	}

	internal virtual GroupBox GroupBox2
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox2 = value;
		}
	}

	internal virtual Label lblRemaining
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblRemaining;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblRemaining = value;
		}
	}

	internal virtual Label lblDiscPer
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblDiscPer;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblDiscPer = value;
		}
	}

	internal virtual TextBox txtDiscPer
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtDiscPer;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtDiscPer = value;
		}
	}

	internal virtual TextBox txtDiscountPer
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtDiscountPer;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtDiscountPer = value;
		}
	}

	internal virtual TextBox TextBox1
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TextBox1 = value;
		}
	}

	internal virtual Label Label4
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label4 = value;
		}
	}

	internal virtual GroupBox GroupBox3
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox3 = value;
		}
	}

	[DebuggerNonUserCode]
	public frmQtyDiscDetailPopup()
	{
		base.KeyDown += frmQtyDiscDetailPopup_KeyDown;
		base.Load += frmQtyDiscDetailPopup_Load;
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
		this.qtyDefined = new System.Windows.Forms.TextBox();
		this.qtyAvailed = new System.Windows.Forms.TextBox();
		this.qtyRemaining = new System.Windows.Forms.TextBox();
		this.Label3 = new System.Windows.Forms.Label();
		this.Label2 = new System.Windows.Forms.Label();
		this.Label1 = new System.Windows.Forms.Label();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.lblPurLimit = new System.Windows.Forms.Label();
		this.txtTotalPur = new System.Windows.Forms.TextBox();
		this.lblTotalPurc = new System.Windows.Forms.Label();
		this.txtPurlimit = new System.Windows.Forms.TextBox();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.TextBox1 = new System.Windows.Forms.TextBox();
		this.lblDiscPer = new System.Windows.Forms.Label();
		this.txtDiscPer = new System.Windows.Forms.TextBox();
		this.lblRemaining = new System.Windows.Forms.Label();
		this.txtDiscountPer = new System.Windows.Forms.TextBox();
		this.Label4 = new System.Windows.Forms.Label();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.GroupBox1.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.SuspendLayout();
		this.qtyDefined.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox = this.qtyDefined;
		System.Drawing.Point location = new System.Drawing.Point(107, 13);
		textBox.Location = location;
		this.qtyDefined.Name = "qtyDefined";
		this.qtyDefined.ReadOnly = true;
		System.Windows.Forms.TextBox textBox2 = this.qtyDefined;
		System.Drawing.Size size = new System.Drawing.Size(114, 20);
		textBox2.Size = size;
		this.qtyDefined.TabIndex = 3;
		this.qtyDefined.TabStop = false;
		this.qtyDefined.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.qtyAvailed.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox3 = this.qtyAvailed;
		location = new System.Drawing.Point(107, 45);
		textBox3.Location = location;
		this.qtyAvailed.Name = "qtyAvailed";
		this.qtyAvailed.ReadOnly = true;
		System.Windows.Forms.TextBox textBox4 = this.qtyAvailed;
		size = new System.Drawing.Size(115, 20);
		textBox4.Size = size;
		this.qtyAvailed.TabIndex = 4;
		this.qtyAvailed.TabStop = false;
		this.qtyAvailed.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.qtyRemaining.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox5 = this.qtyRemaining;
		location = new System.Drawing.Point(107, 79);
		textBox5.Location = location;
		this.qtyRemaining.Name = "qtyRemaining";
		this.qtyRemaining.ReadOnly = true;
		System.Windows.Forms.TextBox textBox6 = this.qtyRemaining;
		size = new System.Drawing.Size(115, 20);
		textBox6.Size = size;
		this.qtyRemaining.TabIndex = 5;
		this.qtyRemaining.TabStop = false;
		this.qtyRemaining.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.Label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label = this.Label3;
		location = new System.Drawing.Point(6, 82);
		label.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label2 = this.Label3;
		size = new System.Drawing.Size(100, 23);
		label2.Size = size;
		this.Label3.TabIndex = 2;
		this.Label3.Text = "Remaining Qty";
		this.Label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label3 = this.Label2;
		location = new System.Drawing.Point(6, 48);
		label3.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label4 = this.Label2;
		size = new System.Drawing.Size(100, 23);
		label4.Size = size;
		this.Label2.TabIndex = 1;
		this.Label2.Text = "Availed Qty";
		this.Label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label5 = this.Label1;
		location = new System.Drawing.Point(6, 16);
		label5.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label6 = this.Label1;
		size = new System.Drawing.Size(100, 23);
		label6.Size = size;
		this.Label1.TabIndex = 0;
		this.Label1.Text = "Allowed Qty";
		this.GroupBox1.Controls.Add(this.Label1);
		this.GroupBox1.Controls.Add(this.qtyRemaining);
		this.GroupBox1.Controls.Add(this.qtyAvailed);
		this.GroupBox1.Controls.Add(this.Label3);
		this.GroupBox1.Controls.Add(this.qtyDefined);
		this.GroupBox1.Controls.Add(this.Label2);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		location = new System.Drawing.Point(12, 54);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		size = new System.Drawing.Size(246, 118);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 6;
		this.GroupBox1.TabStop = false;
		this.lblPurLimit.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label7 = this.lblPurLimit;
		location = new System.Drawing.Point(9, 16);
		label7.Location = location;
		this.lblPurLimit.Name = "lblPurLimit";
		System.Windows.Forms.Label label8 = this.lblPurLimit;
		size = new System.Drawing.Size(86, 23);
		label8.Size = size;
		this.lblPurLimit.TabIndex = 6;
		this.lblPurLimit.Text = "Purchase Limit";
		this.txtTotalPur.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox7 = this.txtTotalPur;
		location = new System.Drawing.Point(107, 46);
		textBox7.Location = location;
		this.txtTotalPur.Name = "txtTotalPur";
		this.txtTotalPur.ReadOnly = true;
		System.Windows.Forms.TextBox textBox8 = this.txtTotalPur;
		size = new System.Drawing.Size(115, 20);
		textBox8.Size = size;
		this.txtTotalPur.TabIndex = 11;
		this.txtTotalPur.TabStop = false;
		this.txtTotalPur.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.lblTotalPurc.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label9 = this.lblTotalPurc;
		location = new System.Drawing.Point(5, 45);
		label9.Location = location;
		this.lblTotalPurc.Name = "lblTotalPurc";
		System.Windows.Forms.Label label10 = this.lblTotalPurc;
		size = new System.Drawing.Size(97, 23);
		label10.Size = size;
		this.lblTotalPurc.TabIndex = 8;
		this.lblTotalPurc.Text = " Total Purchased";
		this.txtPurlimit.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox9 = this.txtPurlimit;
		location = new System.Drawing.Point(107, 13);
		textBox9.Location = location;
		this.txtPurlimit.Name = "txtPurlimit";
		this.txtPurlimit.ReadOnly = true;
		System.Windows.Forms.TextBox textBox10 = this.txtPurlimit;
		size = new System.Drawing.Size(114, 20);
		textBox10.Size = size;
		this.txtPurlimit.TabIndex = 9;
		this.txtPurlimit.TabStop = false;
		this.txtPurlimit.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.GroupBox2.Controls.Add(this.TextBox1);
		this.GroupBox2.Controls.Add(this.lblDiscPer);
		this.GroupBox2.Controls.Add(this.txtDiscPer);
		this.GroupBox2.Controls.Add(this.lblRemaining);
		this.GroupBox2.Controls.Add(this.lblPurLimit);
		this.GroupBox2.Controls.Add(this.txtTotalPur);
		this.GroupBox2.Controls.Add(this.txtPurlimit);
		this.GroupBox2.Controls.Add(this.lblTotalPurc);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox2;
		location = new System.Drawing.Point(264, 54);
		groupBox3.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox2;
		size = new System.Drawing.Size(246, 118);
		groupBox4.Size = size;
		this.GroupBox2.TabIndex = 7;
		this.GroupBox2.TabStop = false;
		this.TextBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox11 = this.TextBox1;
		location = new System.Drawing.Point(107, 79);
		textBox11.Location = location;
		this.TextBox1.Name = "TextBox1";
		this.TextBox1.ReadOnly = true;
		System.Windows.Forms.TextBox textBox12 = this.TextBox1;
		size = new System.Drawing.Size(115, 20);
		textBox12.Size = size;
		this.TextBox1.TabIndex = 18;
		this.TextBox1.TabStop = false;
		this.TextBox1.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.lblDiscPer.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label11 = this.lblDiscPer;
		location = new System.Drawing.Point(257, 16);
		label11.Location = location;
		this.lblDiscPer.Name = "lblDiscPer";
		System.Windows.Forms.Label label12 = this.lblDiscPer;
		size = new System.Drawing.Size(100, 23);
		label12.Size = size;
		this.lblDiscPer.TabIndex = 16;
		this.lblDiscPer.Text = " Discount %";
		this.lblDiscPer.Visible = false;
		this.txtDiscPer.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox13 = this.txtDiscPer;
		location = new System.Drawing.Point(358, 13);
		textBox13.Location = location;
		this.txtDiscPer.Name = "txtDiscPer";
		this.txtDiscPer.ReadOnly = true;
		System.Windows.Forms.TextBox textBox14 = this.txtDiscPer;
		size = new System.Drawing.Size(115, 20);
		textBox14.Size = size;
		this.txtDiscPer.TabIndex = 17;
		this.txtDiscPer.TabStop = false;
		this.txtDiscPer.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.txtDiscPer.Visible = false;
		this.lblRemaining.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label13 = this.lblRemaining;
		location = new System.Drawing.Point(8, 76);
		label13.Location = location;
		this.lblRemaining.Name = "lblRemaining";
		System.Windows.Forms.Label label14 = this.lblRemaining;
		size = new System.Drawing.Size(84, 23);
		label14.Size = size;
		this.lblRemaining.TabIndex = 14;
		this.lblRemaining.Text = "Remaining";
		this.txtDiscountPer.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox15 = this.txtDiscountPer;
		location = new System.Drawing.Point(251, 9);
		textBox15.Location = location;
		this.txtDiscountPer.Name = "txtDiscountPer";
		this.txtDiscountPer.ReadOnly = true;
		System.Windows.Forms.TextBox textBox16 = this.txtDiscountPer;
		size = new System.Drawing.Size(114, 20);
		textBox16.Size = size;
		this.txtDiscountPer.TabIndex = 9;
		this.txtDiscountPer.TabStop = false;
		this.txtDiscountPer.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.Label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label15 = this.Label4;
		location = new System.Drawing.Point(183, 12);
		label15.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label16 = this.Label4;
		size = new System.Drawing.Size(62, 17);
		label16.Size = size;
		this.Label4.TabIndex = 10;
		this.Label4.Text = "Discount %";
		this.GroupBox3.Controls.Add(this.Label4);
		this.GroupBox3.Controls.Add(this.txtDiscountPer);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox3;
		location = new System.Drawing.Point(13, 13);
		groupBox5.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox3;
		size = new System.Drawing.Size(497, 35);
		groupBox6.Size = size;
		this.GroupBox3.TabIndex = 11;
		this.GroupBox3.TabStop = false;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.AutoValidate = System.Windows.Forms.AutoValidate.EnablePreventFocusChange;
		size = new System.Drawing.Size(519, 188);
		this.ClientSize = size;
		this.Controls.Add(this.GroupBox3);
		this.Controls.Add(this.GroupBox2);
		this.Controls.Add(this.GroupBox1);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmQtyDiscDetailPopup";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Customer Discount Details";
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox2.PerformLayout();
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox3.PerformLayout();
		this.ResumeLayout(false);
	}

	private void frmQtyDiscDetailPopup_Load(object sender, EventArgs e)
	{
		try
		{
			Icon = Icon.FromHandle(((Bitmap)ModUtlVariables.gobjMyImageListForOperationBar.Images["Candela2"]).GetHicon());
			qtyDefined.Text = Conversions.ToString(Math.Round(Conversions.ToDouble(qtyDefined.Text), 0));
			qtyAvailed.Text = Conversions.ToString(Math.Round(Conversions.ToDouble(qtyAvailed.Text), 0));
			qtyRemaining.Text = Conversions.ToString(Math.Round(Conversions.ToDouble(qtyRemaining.Text), 0));
			txtDiscPer.Text = Conversions.ToString(Math.Round(Conversions.ToDouble(txtDiscPer.Text), 0));
			txtPurlimit.Text = Conversions.ToString(Math.Round(Conversions.ToDouble(txtPurlimit.Text), 0));
			txtTotalPur.Text = Conversions.ToString(Math.Round(Conversions.ToDouble(txtTotalPur.Text), 0));
			qtyAvailed.Enabled = false;
			qtyDefined.Enabled = false;
			qtyRemaining.Enabled = false;
			txtDiscountPer.Enabled = false;
			txtDiscPer.Enabled = false;
			txtPurlimit.Enabled = false;
			txtTotalPur.Enabled = false;
			TextBox1.Text = Conversions.ToString(Math.Round(Conversions.ToDouble(TextBox1.Text), 0));
			TextBox1.Enabled = false;
			Text = "Customer Discount Details";
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmQtyDiscDetailPopup_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.KeyCode == Keys.Escape)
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

	private void btnExit_Click(object sender, EventArgs e)
	{
		try
		{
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
}
