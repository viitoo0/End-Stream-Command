using System;

public class CPHInline
{
	public bool Execute()
	{
		DateTime currentTime = DateTime.Now;
		string endTime = CPH.GetGlobalVar<string>("endTime", false);
		
		if(string.IsNullOrWhiteSpace(endTime)){
			return true;
		}

		if (!DateTime.TryParse(endTime, out DateTime parsedTime)) {
			return true;
		}
		
		var remainingTime = parsedTime - currentTime;

        if (remainingTime <= TimeSpan.Zero)
            return true;

        CPH.ObsSetGdiText("Cena Contador", "Contador", remainingTime.ToString(@"hh\:mm\:ss"), 0);
		return true;
	}
}
