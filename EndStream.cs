using System;
using System.Globalization;
using System.Threading;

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
		
		if(remainingTime.TotalSeconds <= 60 && remainingTime.TotalSeconds >= 30){
			CPH.TwitchAnnounce($"A live encerrará em {remainingTime:ss} segundos", false, "orange", false);
		}

		if (remainingTime <= TimeSpan.Zero)
		{
			string configFinalScene = CPH.GetGlobalVar<string>("configFinalScene", true);

			if (string.IsNullOrWhiteSpace(configFinalScene))
				configFinalScene = "Tela Final";
				
			CPH.SetGlobalVar("endTime", "", false);
			CPH.TwitchAnnounce("Live Encerrada! Até a próxima!!", false, "orange", false);
			CPH.ObsSetScene(configFinalScene, 0);
			Thread.Sleep(30);
			CPH.ObsStopStreaming(0);
		}

		return true;
	}
}
