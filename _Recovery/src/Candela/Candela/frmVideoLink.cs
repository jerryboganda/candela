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
public class frmVideoLink : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("WB")]
	private WebBrowser _WB;

	public string VideoLink;

	internal virtual WebBrowser WB
	{
		[DebuggerNonUserCode]
		get
		{
			return _WB;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_WB = value;
		}
	}

	public frmVideoLink()
	{
		base.FormClosing += frmVideoLink_FormClosing;
		base.Load += frmVideoLink_Load;
		__ENCAddToList(this);
		VideoLink = "";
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.frmVideoLink));
		this.WB = new System.Windows.Forms.WebBrowser();
		this.SuspendLayout();
		this.WB.Dock = System.Windows.Forms.DockStyle.Fill;
		System.Windows.Forms.WebBrowser wB = this.WB;
		System.Drawing.Point location = new System.Drawing.Point(0, 0);
		wB.Location = location;
		System.Windows.Forms.WebBrowser wB2 = this.WB;
		System.Drawing.Size minimumSize = new System.Drawing.Size(20, 20);
		wB2.MinimumSize = minimumSize;
		this.WB.Name = "WB";
		System.Windows.Forms.WebBrowser wB3 = this.WB;
		minimumSize = new System.Drawing.Size(943, 517);
		wB3.Size = minimumSize;
		this.WB.TabIndex = 0;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		minimumSize = new System.Drawing.Size(943, 517);
		this.ClientSize = minimumSize;
		this.Controls.Add(this.WB);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmVideoLink";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Candela Video";
		this.ResumeLayout(false);
	}

	private void frmVideoLink_FormClosing(object sender, FormClosingEventArgs e)
	{
		VideoLink = "";
	}

	private void frmVideoLink_Load(object sender, EventArgs e)
	{
		if (Operators.CompareString(VideoLink, "", TextCompare: false) != 0)
		{
			string text = "<html><head>";
			text += "<meta content='IE=Edge' http-equiv='X-UA-Compatible'/>";
			text += "<iframe id='video' src= 'https://www.youtube.com/embed/{0}?autoplay=1' width='914' height='490' frameborder='0' allowfullscreen></iframe>";
			text += "</body></html>";
			WB.DocumentText = string.Format(text, VideoLink.ToString().Split('=')[1]);
		}
	}
}
