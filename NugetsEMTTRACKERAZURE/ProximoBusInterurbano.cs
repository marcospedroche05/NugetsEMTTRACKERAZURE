namespace NugetsEMTTRACKERAZURE
{
    public class ProximoBusInterurbano
    {
        public string Linea { get; set; }
        public string Destino { get; set; }
        public string HoraLlegada { get; set; }
        public string MinutosRestantes
        {
            get
            {
                try
                {
                    string horaLimpia = HoraLlegada;
                    int horasExtra = 0;
                    var partes = HoraLlegada.Split(':');
                    int h = int.Parse(partes[0]);

                    if (h >= 24)
                    {
                        horasExtra = h / 24;
                        horaLimpia = (h % 24).ToString("D2") + ":" + partes[1] + ":" + partes[2];
                    }

                    TimeSpan horaBus = TimeSpan.Parse(horaLimpia).Add(TimeSpan.FromDays(horasExtra));
                    TimeSpan ahora = DateTime.Now.TimeOfDay;

                    double diferenciaMinutos = (horaBus - ahora).TotalMinutes;

                    if (diferenciaMinutos < -2) return "Ya pasó";
                    if (diferenciaMinutos <= 0) return "Pasando...";
                    if (diferenciaMinutos < 1) return "Inminente";

                    return $"{(int)diferenciaMinutos} min";
                }
                catch
                {
                    return "--";
                }
            }
        }
    }
}
