using System;
using System.Globalization;

public class CPHInline
{
	public bool Execute()
	{
		DateTime currentTime = DateTime.Now;
		CPH.TryGetArg("rawInput", out string rawInput);
		rawInput = rawInput.Substring(10).Trim();
		
		if(string.IsNullOrWhiteSpace(rawInput)){
			CPH.SendMessage("Está faltando o horário");
			return true;
		}
			
		if(!DateTime.TryParseExact(rawInput, "HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime parsedTime)){
			CPH.SendMessage("Formato do horário inválido, use HH:mm");
			return true;
		}
		
		var time = new DateTime(currentTime.Year, currentTime.Month, currentTime.Day, parsedTime.Hour, parsedTime.Minute, 0);
 
		if(time <= currentTime){
			time = time.AddDays(1);
		}

		CPH.SetGlobalVar("endTime", time.ToString(), false);
		CPH.SendMessage("Horário de encerramento definido para " + time.ToString(@"dd/MM/yyyy HH:mm"), true);

		return true;
	}
}
