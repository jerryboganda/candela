using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace Candela;

[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
public class CachedcrptPOSCashManagmentSkimmedDetail3inch : Component, ICachedReport
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[Browsable(false)]
	public virtual bool IsCacheable
	{
		get
		{
			return true;
		}
		set
		{
		}
	}

	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public virtual bool ShareDBLogonInfo
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[Browsable(false)]
	public virtual TimeSpan CacheTimeOut
	{
		get
		{
			return CachedReportConstants.DEFAULT_TIMEOUT;
		}
		set
		{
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

	public CachedcrptPOSCashManagmentSkimmedDetail3inch()
	{
		__ENCAddToList(this);
	}

	public virtual ReportDocument CreateReport()
	{
		crptPOSCashManagmentSkimmedDetail3inch crptPOSCashManagmentSkimmedDetail3inch2 = new crptPOSCashManagmentSkimmedDetail3inch();
		crptPOSCashManagmentSkimmedDetail3inch2.Site = Site;
		return crptPOSCashManagmentSkimmedDetail3inch2;
	}

	ReportDocument ICachedReport.CreateReport()
	{
		//ILSpy generated this explicit interface implementation from .override directive in CreateReport
		return this.CreateReport();
	}

	public virtual string GetCustomizedCacheKey(RequestContext request)
	{
		return null;
	}

	string ICachedReport.GetCustomizedCacheKey(RequestContext request)
	{
		//ILSpy generated this explicit interface implementation from .override directive in GetCustomizedCacheKey
		return this.GetCustomizedCacheKey(request);
	}
}
