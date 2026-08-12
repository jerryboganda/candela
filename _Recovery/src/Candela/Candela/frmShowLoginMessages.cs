using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Candela.My;
using Microsoft.VisualBasic.CompilerServices;

namespace Candela;

[DesignerGenerated]
public class frmShowLoginMessages : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("txtMessages")]
	private TextBox _txtMessages;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	internal virtual TextBox txtMessages
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtMessages;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtMessages_DoubleClick;
			if (_txtMessages != null)
			{
				_txtMessages.DoubleClick -= value2;
			}
			_txtMessages = value;
			if (_txtMessages != null)
			{
				_txtMessages.DoubleClick += value2;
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
			EventHandler value2 = Label1_Click;
			if (_Label1 != null)
			{
				_Label1.Click -= value2;
			}
			_Label1 = value;
			if (_Label1 != null)
			{
				_Label1.Click += value2;
			}
		}
	}

	[DebuggerNonUserCode]
	public frmShowLoginMessages()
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
		if ((disposing && components != null) ? true : false)
		{
			components.Dispose();
		}
		base.Dispose(disposing);
	}

	[System.Diagnostics.DebuggerStepThrough]
	private void InitializeComponent()
	{
		this.txtMessages = new System.Windows.Forms.TextBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.SuspendLayout();
		this.txtMessages.BackColor = System.Drawing.Color.PaleGoldenrod;
		this.txtMessages.BorderStyle = System.Windows.Forms.BorderStyle.None;
		this.txtMessages.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox = this.txtMessages;
		System.Drawing.Point location = new System.Drawing.Point(12, 30);
		textBox.Location = location;
		this.txtMessages.Multiline = true;
		this.txtMessages.Name = "txtMessages";
		this.txtMessages.ReadOnly = true;
		System.Windows.Forms.TextBox textBox2 = this.txtMessages;
		System.Drawing.Size size = new System.Drawing.Size(268, 224);
		textBox2.Size = size;
		this.txtMessages.TabIndex = 0;
		this.Label1.AutoSize = true;
		this.Label1.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label1.ForeColor = System.Drawing.Color.DarkRed;
		System.Windows.Forms.Label label = this.Label1;
		location = new System.Drawing.Point(240, 11);
		label.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label2 = this.Label1;
		size = new System.Drawing.Size(42, 13);
		label2.Size = size;
		this.Label1.TabIndex = 1;
		this.Label1.Text = "Close";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.Color.LemonChiffon;
		size = new System.Drawing.Size(292, 266);
		this.ClientSize = size;
		this.ControlBox = false;
		this.Controls.Add(this.Label1);
		this.Controls.Add(this.txtMessages);
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmShowLoginMessages";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void Label1_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void txtMessages_DoubleClick(object sender, EventArgs e)
	{
		try
		{
			MDIParent1 mDIParent = (MDIParent1)MdiParent;
			mDIParent.ShopMessagesToolStripMenuItem_Click(null, null);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MyProject.Forms.MDIParent1.Cursor = Cursors.Default;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		finally
		{
		}
	}
}
