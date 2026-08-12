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
public class frmDiscuntedItemsPopup : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("txtNonDiscountedItemsTotal")]
	private TextBox _txtNonDiscountedItemsTotal;

	[AccessedThroughProperty("txtDiscountedItemsTotal")]
	private TextBox _txtDiscountedItemsTotal;

	[AccessedThroughProperty("lblNonDiscountedItems")]
	private Label _lblNonDiscountedItems;

	[AccessedThroughProperty("lblDiscountedItems")]
	private Label _lblDiscountedItems;

	[AccessedThroughProperty("BtnTouch_Exit")]
	private Button _BtnTouch_Exit;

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

	internal virtual TextBox txtNonDiscountedItemsTotal
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtNonDiscountedItemsTotal;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtNonDiscountedItemsTotal = value;
		}
	}

	internal virtual TextBox txtDiscountedItemsTotal
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtDiscountedItemsTotal;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtDiscountedItemsTotal = value;
		}
	}

	internal virtual Label lblNonDiscountedItems
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblNonDiscountedItems;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblNonDiscountedItems = value;
		}
	}

	internal virtual Label lblDiscountedItems
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblDiscountedItems;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblDiscountedItems = value;
		}
	}

	internal virtual Button BtnTouch_Exit
	{
		[DebuggerNonUserCode]
		get
		{
			return _BtnTouch_Exit;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = BtnTouch_Exit_Click;
			if (_BtnTouch_Exit != null)
			{
				_BtnTouch_Exit.Click -= value2;
			}
			_BtnTouch_Exit = value;
			if (_BtnTouch_Exit != null)
			{
				_BtnTouch_Exit.Click += value2;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.frmDiscuntedItemsPopup));
		this.Panel1 = new System.Windows.Forms.Panel();
		this.txtNonDiscountedItemsTotal = new System.Windows.Forms.TextBox();
		this.txtDiscountedItemsTotal = new System.Windows.Forms.TextBox();
		this.lblNonDiscountedItems = new System.Windows.Forms.Label();
		this.lblDiscountedItems = new System.Windows.Forms.Label();
		this.BtnTouch_Exit = new System.Windows.Forms.Button();
		this.Panel1.SuspendLayout();
		this.SuspendLayout();
		this.Panel1.BackColor = System.Drawing.Color.Transparent;
		this.Panel1.Controls.Add(this.BtnTouch_Exit);
		this.Panel1.Controls.Add(this.txtNonDiscountedItemsTotal);
		this.Panel1.Controls.Add(this.txtDiscountedItemsTotal);
		this.Panel1.Controls.Add(this.lblNonDiscountedItems);
		this.Panel1.Controls.Add(this.lblDiscountedItems);
		System.Windows.Forms.Panel panel = this.Panel1;
		System.Drawing.Point location = new System.Drawing.Point(1, 3);
		panel.Location = location;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel2 = this.Panel1;
		System.Drawing.Size size = new System.Drawing.Size(358, 182);
		panel2.Size = size;
		this.Panel1.TabIndex = 0;
		this.txtNonDiscountedItemsTotal.Font = new System.Drawing.Font("Tahoma", 17f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox = this.txtNonDiscountedItemsTotal;
		location = new System.Drawing.Point(168, 118);
		textBox.Location = location;
		this.txtNonDiscountedItemsTotal.Name = "txtNonDiscountedItemsTotal";
		this.txtNonDiscountedItemsTotal.ReadOnly = true;
		System.Windows.Forms.TextBox textBox2 = this.txtNonDiscountedItemsTotal;
		size = new System.Drawing.Size(182, 35);
		textBox2.Size = size;
		this.txtNonDiscountedItemsTotal.TabIndex = 1;
		this.txtDiscountedItemsTotal.Font = new System.Drawing.Font("Tahoma", 17f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox3 = this.txtDiscountedItemsTotal;
		location = new System.Drawing.Point(168, 69);
		textBox3.Location = location;
		this.txtDiscountedItemsTotal.Name = "txtDiscountedItemsTotal";
		this.txtDiscountedItemsTotal.ReadOnly = true;
		System.Windows.Forms.TextBox textBox4 = this.txtDiscountedItemsTotal;
		size = new System.Drawing.Size(182, 35);
		textBox4.Size = size;
		this.txtDiscountedItemsTotal.TabIndex = 0;
		this.lblNonDiscountedItems.AutoSize = true;
		this.lblNonDiscountedItems.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label = this.lblNonDiscountedItems;
		location = new System.Drawing.Point(20, 130);
		label.Location = location;
		this.lblNonDiscountedItems.Name = "lblNonDiscountedItems";
		System.Windows.Forms.Label label2 = this.lblNonDiscountedItems;
		size = new System.Drawing.Size(143, 13);
		label2.Size = size;
		this.lblNonDiscountedItems.TabIndex = 1;
		this.lblNonDiscountedItems.Text = "Non Discounted Items Total:";
		this.lblDiscountedItems.AutoSize = true;
		this.lblDiscountedItems.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label3 = this.lblDiscountedItems;
		location = new System.Drawing.Point(20, 83);
		label3.Location = location;
		this.lblDiscountedItems.Name = "lblDiscountedItems";
		System.Windows.Forms.Label label4 = this.lblDiscountedItems;
		size = new System.Drawing.Size(121, 13);
		label4.Size = size;
		this.lblDiscountedItems.TabIndex = 0;
		this.lblDiscountedItems.Text = "Discounted Items Total:";
		this.BtnTouch_Exit.BackColor = System.Drawing.SystemColors.Highlight;
		System.Windows.Forms.Button btnTouch_Exit = this.BtnTouch_Exit;
		location = new System.Drawing.Point(289, 9);
		btnTouch_Exit.Location = location;
		this.BtnTouch_Exit.Name = "BtnTouch_Exit";
		System.Windows.Forms.Button btnTouch_Exit2 = this.BtnTouch_Exit;
		size = new System.Drawing.Size(57, 44);
		btnTouch_Exit2.Size = size;
		this.BtnTouch_Exit.TabIndex = 1;
		this.BtnTouch_Exit.UseVisualStyleBackColor = false;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(359, 185);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmDiscuntedItemsPopup";
		this.ShowInTaskbar = false;
		this.Panel1.ResumeLayout(false);
		this.Panel1.PerformLayout();
		this.ResumeLayout(false);
	}

	public frmDiscuntedItemsPopup(double discountedItemsTotal, double nonDiscountedItemsTotal)
	{
		base.KeyDown += frmDiscuntedItemsPopup_KeyDown;
		base.Load += frmDiscuntedItemsPopup_Load;
		__ENCAddToList(this);
		try
		{
			InitializeComponent();
			txtDiscountedItemsTotal.Text = discountedItemsTotal.ToString();
			txtNonDiscountedItemsTotal.Text = nonDiscountedItemsTotal.ToString();
			Text = "Discounted / Non Discounted Items Total";
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmDiscuntedItemsPopup_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if ((e.KeyCode == Keys.Return) | (e.KeyCode == Keys.Escape))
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

	private void frmDiscuntedItemsPopup_Load(object sender, EventArgs e)
	{
		try
		{
			BtnTouch_Exit.Image = Image.FromFile(Application.StartupPath + "\\Images\\exit.jpg");
			txtDiscountedItemsTotal.Font = new Font("Microsoft Sans Serif", 17f, FontStyle.Regular, GraphicsUnit.Point, 0);
			txtNonDiscountedItemsTotal.Font = new Font("Microsoft Sans Serif", 17f, FontStyle.Regular, GraphicsUnit.Point, 0);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void BtnTouch_Exit_Click(object sender, EventArgs e)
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
