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
public class frmProgressbar : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("PictureBox1")]
	private PictureBox _PictureBox1;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("lblClose")]
	private Label _lblClose;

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

	internal virtual Label lblClose
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblClose;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = lblClose_MouseLeave;
			EventHandler value3 = lblClose_MouseHover;
			EventHandler value4 = lblClose_Click;
			if (_lblClose != null)
			{
				_lblClose.MouseLeave -= value2;
				_lblClose.MouseHover -= value3;
				_lblClose.Click -= value4;
			}
			_lblClose = value;
			if (_lblClose != null)
			{
				_lblClose.MouseLeave += value2;
				_lblClose.MouseHover += value3;
				_lblClose.Click += value4;
			}
		}
	}

	public string ProgressText
	{
		get
		{
			return Label3.Text;
		}
		set
		{
			Label3.Text = value;
		}
	}

	[DebuggerNonUserCode]
	public frmProgressbar()
	{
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.frmProgressbar));
		this.PictureBox1 = new System.Windows.Forms.PictureBox();
		this.Label3 = new System.Windows.Forms.Label();
		this.lblClose = new System.Windows.Forms.Label();
		((System.ComponentModel.ISupportInitialize)this.PictureBox1).BeginInit();
		this.SuspendLayout();
		this.PictureBox1.Image = (System.Drawing.Image)resources.GetObject("PictureBox1.Image");
		System.Windows.Forms.PictureBox pictureBox = this.PictureBox1;
		System.Drawing.Point location = new System.Drawing.Point(12, 36);
		pictureBox.Location = location;
		this.PictureBox1.Name = "PictureBox1";
		System.Windows.Forms.PictureBox pictureBox2 = this.PictureBox1;
		System.Drawing.Size size = new System.Drawing.Size(351, 14);
		pictureBox2.Size = size;
		this.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this.PictureBox1.TabIndex = 0;
		this.PictureBox1.TabStop = false;
		this.Label3.AutoSize = true;
		this.Label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label3.ForeColor = System.Drawing.SystemColors.Desktop;
		System.Windows.Forms.Label label = this.Label3;
		location = new System.Drawing.Point(12, 9);
		label.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label2 = this.Label3;
		size = new System.Drawing.Size(282, 24);
		label2.Size = size;
		this.Label3.TabIndex = 10;
		this.Label3.Text = "Gathering Information............";
		this.lblClose.AutoSize = true;
		this.lblClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label3 = this.lblClose;
		location = new System.Drawing.Point(357, 4);
		label3.Location = location;
		this.lblClose.Name = "lblClose";
		System.Windows.Forms.Label label4 = this.lblClose;
		size = new System.Drawing.Size(16, 15);
		label4.Size = size;
		this.lblClose.TabIndex = 11;
		this.lblClose.Text = "X";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(377, 68);
		this.ClientSize = size;
		this.ControlBox = false;
		this.Controls.Add(this.lblClose);
		this.Controls.Add(this.Label3);
		this.Controls.Add(this.PictureBox1);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		this.Name = "frmProgressbar";
		this.Text = "frmProgressbar";
		((System.ComponentModel.ISupportInitialize)this.PictureBox1).EndInit();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void lblClose_Click(object sender, EventArgs e)
	{
		Cursor = Cursors.Arrow;
		Close();
	}

	private void lblClose_MouseHover(object sender, EventArgs e)
	{
		lblClose.BackColor = Color.Blue;
	}

	private void lblClose_MouseLeave(object sender, EventArgs e)
	{
		lblClose.BackColor = Color.Transparent;
	}
}
