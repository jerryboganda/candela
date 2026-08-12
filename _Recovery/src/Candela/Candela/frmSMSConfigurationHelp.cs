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
public class frmSMSConfigurationHelp : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("txtConfiguration")]
	private RichTextBox _txtConfiguration;

	[AccessedThroughProperty("lblConfiguration")]
	private Label _lblConfiguration;

	[AccessedThroughProperty("RichTextBox1")]
	private RichTextBox _RichTextBox1;

	[AccessedThroughProperty("lbltextFormation")]
	private Label _lbltextFormation;

	internal virtual RichTextBox txtConfiguration
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtConfiguration;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtConfiguration = value;
		}
	}

	internal virtual Label lblConfiguration
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblConfiguration;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblConfiguration = value;
		}
	}

	internal virtual RichTextBox RichTextBox1
	{
		[DebuggerNonUserCode]
		get
		{
			return _RichTextBox1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RichTextBox1 = value;
		}
	}

	internal virtual Label lbltextFormation
	{
		[DebuggerNonUserCode]
		get
		{
			return _lbltextFormation;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lbltextFormation = value;
		}
	}

	[DebuggerNonUserCode]
	public frmSMSConfigurationHelp()
	{
		base.KeyDown += frmSMSConfigurationHelp_KeyDown;
		base.Load += frmSMSConfigurationHelp_Load;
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
		if ((disposing && components != null) ? true : false)
		{
			components.Dispose();
		}
		base.Dispose(disposing);
	}

	[System.Diagnostics.DebuggerStepThrough]
	private void InitializeComponent()
	{
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.frmSMSConfigurationHelp));
		this.txtConfiguration = new System.Windows.Forms.RichTextBox();
		this.lblConfiguration = new System.Windows.Forms.Label();
		this.RichTextBox1 = new System.Windows.Forms.RichTextBox();
		this.lbltextFormation = new System.Windows.Forms.Label();
		this.SuspendLayout();
		this.txtConfiguration.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.RichTextBox richTextBox = this.txtConfiguration;
		System.Drawing.Point location = new System.Drawing.Point(12, 41);
		richTextBox.Location = location;
		this.txtConfiguration.Name = "txtConfiguration";
		this.txtConfiguration.ReadOnly = true;
		System.Windows.Forms.RichTextBox richTextBox2 = this.txtConfiguration;
		System.Drawing.Size size = new System.Drawing.Size(513, 173);
		richTextBox2.Size = size;
		this.txtConfiguration.TabIndex = 0;
		this.txtConfiguration.Text = resources.GetString("txtConfiguration.Text");
		this.lblConfiguration.AutoSize = true;
		this.lblConfiguration.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label = this.lblConfiguration;
		location = new System.Drawing.Point(15, 25);
		label.Location = location;
		this.lblConfiguration.Name = "lblConfiguration";
		System.Windows.Forms.Label label2 = this.lblConfiguration;
		size = new System.Drawing.Size(216, 15);
		label2.Size = size;
		this.lblConfiguration.TabIndex = 1;
		this.lblConfiguration.Text = "How to configure the SMS functionality";
		System.Windows.Forms.RichTextBox richTextBox3 = this.RichTextBox1;
		location = new System.Drawing.Point(11, 245);
		richTextBox3.Location = location;
		this.RichTextBox1.Name = "RichTextBox1";
		this.RichTextBox1.ReadOnly = true;
		System.Windows.Forms.RichTextBox richTextBox4 = this.RichTextBox1;
		size = new System.Drawing.Size(513, 152);
		richTextBox4.Size = size;
		this.RichTextBox1.TabIndex = 2;
		this.RichTextBox1.Text = resources.GetString("RichTextBox1.Text");
		this.lbltextFormation.AutoSize = true;
		this.lbltextFormation.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label3 = this.lbltextFormation;
		location = new System.Drawing.Point(14, 225);
		label3.Location = location;
		this.lbltextFormation.Name = "lbltextFormation";
		System.Windows.Forms.Label label4 = this.lbltextFormation;
		size = new System.Drawing.Size(152, 15);
		label4.Size = size;
		this.lbltextFormation.TabIndex = 3;
		this.lbltextFormation.Text = "Message String Formation";
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		size = new System.Drawing.Size(537, 418);
		this.ClientSize = size;
		this.Controls.Add(this.lbltextFormation);
		this.Controls.Add(this.RichTextBox1);
		this.Controls.Add(this.lblConfiguration);
		this.Controls.Add(this.txtConfiguration);
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmSMSConfigurationHelp";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "SMS Configuration Help";
		this.TopMost = true;
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void frmSMSConfigurationHelp_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Escape)
		{
			Close();
		}
	}

	private void frmSMSConfigurationHelp_Load(object sender, EventArgs e)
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
	}
}
